# Infrastructure

There's one Terraform config, `main/`. It runs only in GitHub Actions (`.github/workflows/terraform.yml`):
- on pull requests that touch `infra/main/**`: `fmt -check`, `validate` and `plan`;
- on push to `main`: `apply`.

It's never initialised, planned or applied locally against real infrastructure.

This repo has no bootstrap. `platform`'s bootstrap creates the resource group `rg-tempo`, the `tempo` state container and the GitHub Actions OIDC identity (platform ADR-0007, PA-276). The identity has:
- Contributor and User Access Administrator on `rg-tempo`;
- Storage Blob Data Contributor on its own state container only;
- access to the shared Container Apps environment (PA-277).

CI signs in with OIDC and has no client secret. The azurerm provider and the azurerm backend request their own federated token (`ARM_USE_OIDC`), so the Terraform workflow has no `azure/login` step.

## GitHub Actions settings

This repo is public, and so are its Actions logs. Identifiers are therefore **Secrets**, which GitHub masks in logs. Plain resource names are **Variables**. No values are committed here.

Copy them from `platform/infra/bootstrap`'s outputs (`terraform output -json apps` for the per-app values) into **Settings → Secrets and variables → Actions**:

| Name | Kind | Platform output |
|---|---|---|
| `AZURE_CLIENT_ID` | Secret | `apps["tempo"].github_actions_client_id` |
| `AZURE_TENANT_ID` | Secret | `azure_tenant_id` |
| `AZURE_SUBSCRIPTION_ID` | Secret | `azure_subscription_id` |
| `TFSTATE_STORAGE_ACCOUNT` | Secret | `tfstate_storage_account_name` |
| `CONTAINER_APPS_ENVIRONMENT_ID` | Secret | `container_apps_environment_id` (platform `infra/main`, not bootstrap) |
| `SQL_SERVER_FQDN` | Secret | `sql_server_fqdn` (platform `infra/main`) |
| `TFSTATE_RESOURCE_GROUP` | Variable | `tfstate_resource_group_name` |
| `AZURE_RESOURCE_GROUP` | Variable | `apps["tempo"].resource_group_name` |
| `TFSTATE_CONTAINER` | Variable | `apps["tempo"].tfstate_container_name` |
| `SQL_DATABASE_NAME` | Variable | `tempo_database_name` (platform `infra/main`) |
| `EXTERNAL_ID_CI_CLIENT_ID` | Secret | None: `tempo-github-actions-identity`'s client ID, see [External ID tenant](#external-id-tenant) |
| `EXTERNAL_ID_APPLE_PROVIDER_ID` | Secret | None: the tenant's Apple identity provider ID (PA-175) |
| `EXTERNAL_ID_TENANT_ID` | Secret | `external_id_tenant_id` (platform `infra/main`) |
| `EXTERNAL_ID_AUTHORITY` | Secret | `external_id_authority` (platform `infra/main`) |
| `AUTH_WEB_CLIENT_ID` | Variable | This repo's `web_client_id` output, after its first apply |
| `AUTH_IOS_CLIENT_ID` | Variable | This repo's `ios_client_id` output, after its first apply |
| `AUTH_API_SCOPE` | Variable | This repo's `api_scope` output, after its first apply |
| `API_BASE_URL` | Variable | `https://` + this repo's `api_fqdn` output |

The tenant ID and authority are Secrets like the other identifiers. The web client ID, API scope and API URL are Variables, because they're Terraform outputs that the web app's JavaScript carries anyway (ADR-0009). The iOS client ID is a Variable for the same reason: the app binary carries it.

The workflow sets the state key, `main.tfstate`.

## `infra/main` outputs

| Output | What it is |
|---|---|
| `resource_group_location` | The location of `rg-tempo`. Nothing consumes it. It shows that CI can read the resource group. |
| `api_fqdn` | The API's public hostname. |
| `web_default_host_name` | The web app's default hostname on Static Web Apps. |
| `api_identity_client_id`, `migrations_identity_client_id` | Client IDs of the API and migrations managed identities. Sensitive. `platform` creates database users from them (PA-278). |
| `api_identity_principal_id`, `migrations_identity_principal_id` | Principal IDs of the same identities, for role assignments. Sensitive. |
| `api_client_id` | Client ID of `tempo-api` in the External ID tenant, the API's token audience. |
| `api_scope` | The scope the clients request, `api://<api client ID>/access_as_user`. |
| `web_client_id` | Client ID of `tempo-web`. |
| `ios_client_id` | Client ID of `tempo-ios`, for PA-178. |
| `service_bus_namespace` | Name of the Service Bus namespace, `sb-tempo-<suffix>`. |
| `service_bus_queue_name` | The integration events queue, `integration-events`. |

Non-sensitive outputs are visible in the `Terraform apply` step log of the merge-to-main run. Sensitive ones aren't, because the logs are public. To read an identity's client ID, use the portal or:

```sh
az identity show -g rg-tempo -n id-tempo-api --query clientId -o tsv
az identity show -g rg-tempo -n id-tempo-migrations --query clientId -o tsv
```

## Container apps

`container_apps.tf` puts two things into platform's shared environment, in West Europe:

- `ca-tempo-api`, the API container app. It scales to zero and runs under `id-tempo-api`.
- `caj-tempo-migrate`, a manually triggered Container Apps Job. It runs the migrations image (ADR-0002) under `id-tempo-migrations`.

Both get `ConnectionStrings__Tempo`, which points at `sqldb-tempo` on platform's shared SQL server. It uses `Authentication=Active Directory Managed Identity`, and `User Id` is the client ID of that resource's own identity. There's no SQL password. `platform` creates both database users (PA-278) and gives `id-tempo-migrations` `db_owner`. The first migration adds `id-tempo-api` to `db_datareader` and `db_datawriter` (ADR-0003).

The API also gets `Authentication__Authority`, `Authentication__Audience` (`tempo-api`'s client ID) and CORS origins (the Static Web App's production origin, plus `http://localhost:5173` for local development) from `identity.tf`, so it accepts only access tokens issued for it by the External ID tenant (ADR-0009).

The API also gets `ServiceBus__FullyQualifiedNamespace` and `ServiceBus__QueueName` from `service_bus.tf`, and `ServiceBus__ClientId`, the client ID of `id-tempo-api`, which the outbox publisher and the consumer sign in as (ADR-0011). It has two scale rules (ADR-0010):
- `http`: 10 concurrent requests. Container Apps drops its default HTTP rule once an app has any rule, so this one is explicit;
- `integration-events`: KEDA `azure-servicebus` on the queue, authenticated as `id-tempo-api`.

Terraform sets only the first image (`:latest`) and then ignores it. On every merge to `main`, the `deploy` job in `.github/workflows/api.yml`:
1. points the job at the new `sha-<short>` migrations image, starts it and waits for the execution to succeed. If it fails, the deploy stops and the old API revision keeps serving (ADR-0003). The job's output is in its execution logs, not in CI;
2. points the app at the new `sha-<short>` image;
3. checks that `/health` answers on the app's URL.

The first merge that changes both `infra/main` and the API can deploy before the Terraform apply has finished. If the migration step fails for that reason, re-run `deploy` once the apply is done.

Images are public GHCR packages, so no registry credentials are needed. A new GHCR package starts private, so make it public after its first push.

## Service Bus

`service_bus.tf` creates the namespace `sb-tempo-<random suffix>` on the Basic tier and one queue, `integration-events`, for module integration events (ADR-0010).

- **Access.** SAS is off (`local_auth_enabled = false`), so there are no keys or connection strings. `id-tempo-api` has three roles on the queue:
  - Azure Service Bus Data Sender, to publish from the outbox;
  - Azure Service Bus Data Receiver, to consume;
  - Azure Service Bus Data Owner, because the KEDA scale rule reads the queue's message count, and that needs Manage rights.
- **Resource provider.** The subscription must have `Microsoft.ServiceBus` registered. CI's identity is scoped to `rg-tempo` and can't register it. Check with `az provider show -n Microsoft.ServiceBus --query registrationState`.
- **Messages keep the API running.** A message in the queue wakes the API within about 30 seconds and keeps a replica running until the message is completed or dead-lettered. Remove a stuck message in the portal: open the namespace, then **Service Bus Explorer**, then **Receive** in receive-and-delete mode. That needs a data role on the queue for your own account.
- **Cost.** Basic has no base fee and costs $0.05 per million operations. Tempo's traffic is well under that.

## Static Web App

`static_web_app.tf` creates `stapp-tempo-web`, the web app's Static Web App (ADR-0007). It's on the Free tier, has preview environments on, and is in West Europe, because Static Web Apps only runs in a few regions.

`.github/workflows/web.yml` builds `web/` twice. There's no build on the Azure side.
- `build-test` builds with placeholder sign-in settings and runs lint, the unit tests and the Playwright smoke test against that build. It never deploys.
- `deploy` builds again with the real sign-in settings from the Variables above, then uploads `dist/`. If any of them is missing, it fails on `main`, and on a PR it writes a notice and skips the preview.
- On merge to `main` it deploys to production, at `https://<web_default_host_name>`.
- On a PR from this repo it deploys to a preview environment and comments its URL on the PR. Closing the PR removes the environment.
- Dependabot PRs and PRs from forks don't deploy.

The deployment token isn't stored anywhere. The deploy job signs in with the same OIDC identity as the other workflows and reads the token with `az staticwebapp secrets list`, then masks it in the log.

If `stapp-tempo-web` doesn't exist yet, the deploy job writes a notice and ends without failing. That happens on the PR that adds it (Terraform applies only on merge), and when a merge's web deploy finishes before the Terraform apply. Re-run the `deploy` job once the apply is done.

The Free tier allows 3 preview environments. If a PR was closed without the `close-preview` job running, delete its environment in the portal or with `az staticwebapp environment delete`.

## External ID tenant

`identity.tf` registers Tempo in platform's shared External ID tenant (ADR-0009):

- `tempo-api`, which exposes the scope `access_as_user`;
- `tempo-web`, the SPA, with redirect URIs for the Static Web App's production hostname and `http://localhost:5173/`;
- `tempo-ios`, a public client with `msauth.com.lukaszkot.tempo://auth`;
- the user flow `tempo`: email with password plus Apple, with sign-up off.

PR previews can't sign in, because SPA redirect URIs can't use wildcards.

The tenant is shared. TaskHive has its own apps and its own `taskhive` flow there; never change them from here. The Apple identity provider is configured by hand for the whole tenant (PA-175), and its client secret is renewed by hand every six months (PA-498).

### CI identity

The `azuread` and `msgraph` providers sign in to the tenant as `tempo-github-actions-identity`, not as the workforce identity above. It was created by hand once, as a tenant admin, the same way as TaskHive's:

1. Register the app `tempo-github-actions-identity` (single tenant, no redirect URI, no secret) and create its service principal.
2. Add two federated credentials (issuer `https://token.actions.githubusercontent.com`, audience `api://AzureADTokenExchange`):
   - `repo:LukaszKot@<owner id>/tempo@<repo id>:ref:refs/heads/main`
   - `repo:LukaszKot@<owner id>/tempo@<repo id>:pull_request`
3. Add these Microsoft Graph application permissions, then grant admin consent:
   - `Application.ReadWrite.OwnedBy`
   - `Application.Read.All`
   - `DelegatedPermissionGrant.ReadWrite.All`
   - `EventListener.ReadWrite.All`
4. Set its client ID as the `EXTERNAL_ID_CI_CLIENT_ID` secret, the Apple provider's ID as `EXTERNAL_ID_APPLE_PROVIDER_ID`, and platform's External ID outputs as the `EXTERNAL_ID_TENANT_ID` and `EXTERNAL_ID_AUTHORITY` secrets.

After the first apply, copy the `web_client_id` and `api_scope` outputs to `AUTH_WEB_CLIENT_ID` and `AUTH_API_SCOPE`, set `API_BASE_URL` to `https://<api_fqdn>`, and re-run the web workflow on `main`.

### Letting someone in

Sign-up is off, so only people the owner lets in can sign in. Each person uses either Apple or email, not both: PA-175 showed that adding an Apple identity to an email account breaks its email sign-in.

- **Email.** Create the user in the tenant, in the portal (**Users → New user → Create new external user**) or with Graph `POST /users` with an `emailAddress` identity and a password. Send them the password to change.
- **Apple.** Apple's user ID is only known after the first sign-in, so the account can't be created up front:
  1. Find the `tempo` flow's ID, then turn sign-up on:
     ```sh
     az rest --method PATCH --url "https://graph.microsoft.com/beta/identity/authenticationEventsFlows/<flow id>" \
       --body '{"@odata.type":"#microsoft.graph.externalUsersSelfServiceSignUpEventsFlow","onInteractiveAuthFlowStart":{"@odata.type":"#microsoft.graph.onInteractiveAuthFlowStartExternalUsersSelfServiceSignUp","isSignUpAllowed":true}}'
     ```
  2. The person signs in to Tempo with Apple once.
  3. Run the same call with `"isSignUpAllowed":false`. The next `terraform apply` would also set it back.

Run `az login --tenant <tenant id> --allow-no-subscriptions` first. Someone who isn't let in and signs in with Apple gets the tenant's AADSTS50020 error page.

For local sign-in, put the same values in `web/.env.local`, see `web/README.md`.
