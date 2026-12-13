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

The workflow sets the state key, `main.tfstate`.

## `infra/main` outputs

| Output | What it is |
|---|---|
| `resource_group_location` | The location of `rg-tempo`. Nothing consumes it. It shows that CI can read the resource group. |
| `api_fqdn` | The API's public hostname. |
| `web_default_host_name` | The web app's default hostname on Static Web Apps. |
| `api_identity_client_id`, `migrations_identity_client_id` | Client IDs of the API and migrations managed identities. Sensitive. `platform` creates database users from them (PA-278). |
| `api_identity_principal_id`, `migrations_identity_principal_id` | Principal IDs of the same identities, for role assignments. Sensitive. |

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

Terraform sets only the first image (`:latest`) and then ignores it. On every merge to `main`, the `deploy` job in `.github/workflows/api.yml`:
1. points the job at the new `sha-<short>` migrations image, starts it and waits for the execution to succeed. If it fails, the deploy stops and the old API revision keeps serving (ADR-0003). The job's output is in its execution logs, not in CI;
2. points the app at the new `sha-<short>` image;
3. checks that `/health` answers on the app's URL.

The first merge that changes both `infra/main` and the API can deploy before the Terraform apply has finished. If the migration step fails for that reason, re-run `deploy` once the apply is done.

Images are public GHCR packages, so no registry credentials are needed. A new GHCR package starts private, so make it public after its first push.

## Static Web App

`static_web_app.tf` creates `stapp-tempo-web`, the web app's Static Web App (ADR-0007). It's on the Free tier, has preview environments on, and is in West Europe, because Static Web Apps only runs in a few regions.

`.github/workflows/web.yml` builds and tests `web/` once, then uploads the built `dist/`. There's no build on the Azure side.
- On merge to `main` it deploys to production, at `https://<web_default_host_name>`.
- On a PR from this repo it deploys to a preview environment and comments its URL on the PR. Closing the PR removes the environment.
- Dependabot PRs and PRs from forks don't deploy.

The deployment token isn't stored anywhere. The deploy job signs in with the same OIDC identity as the other workflows and reads the token with `az staticwebapp secrets list`, then masks it in the log.

If `stapp-tempo-web` doesn't exist yet, the deploy job writes a notice and ends without failing. That happens on the PR that adds it (Terraform applies only on merge), and when a merge's web deploy finishes before the Terraform apply. Re-run the `deploy` job once the apply is done.

The Free tier allows 3 preview environments. If a PR was closed without the `close-preview` job running, delete its environment in the portal or with `az staticwebapp environment delete`.
