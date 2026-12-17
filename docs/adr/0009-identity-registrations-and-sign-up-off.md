# ADR-0009: Identity: External ID app registrations in Terraform, sign-up off, JWT bearer API

**Date**: 2026-12-17
**Status**: accepted
**Deciders**: Łukasz Kot (with Claude Code)
**Jira**: PA-176

## Context

ADR-0001 says both clients sign in through the shared Entra External ID tenant (`platform` ADR-0002), with Apple or email and sign-up disabled, and that the API validates their access tokens. This ADR decides how.

Tempo needs three registrations in that tenant:
- the API, which exposes a scope;
- the React SPA;
- the iPhone app, a public client.

External ID shows sign-in pages only for apps linked to a user flow, so Tempo also needs one.

The spike PA-175 settled what Apple can do in this tenant:
- **The Apple provider already exists.** It's configured by hand, once for the whole tenant. Its Graph ID is a tenant-specific GUID, not a name like `EmailPassword-OAUTH`.
- **Sign-up off still lets Apple users in.** Existing Apple users sign in with a stable `oid` even with `isSignUpAllowed = false`.
- **A new Apple user can't be created up front.** Creating one needs the person's Apple user ID, which is only known after their first sign-in.
- **Apple and email+password can't share an account.** One person can't sign in with both. Linking them makes the email sign-in fail.

TaskHive solved the same registration problem in its ADR-0006 (PA-107), and this ADR follows it wherever nothing in Tempo differs.

## Decision

### Registrations are Terraform in `infra/main`

- **`infra/main/identity.tf`** holds the three applications, their service principals, the API scope and the user flow.
- **The `azuread` and `msgraph` providers** sign in to the External ID tenant as `tempo-github-actions-identity`. `azurerm` keeps the workforce identity.
- **`tempo-github-actions-identity`** lives in the External ID tenant. It was created by hand once, the same way as TaskHive's, and the steps are documented in `infra/README.md`. It has:
  - federated credentials for this repo's `main` and pull requests;
  - Graph application permissions with admin consent: `Application.ReadWrite.OwnedBy`, `Application.Read.All`, `DelegatedPermissionGrant.ReadWrite.All` and `EventListener.ReadWrite.All`.

| App | Type | Redirect URIs | Notes |
|---|---|---|---|
| `tempo-api` | Web API | none | Scope `access_as_user`, identifier URI `api://<client-id>` |
| `tempo-web` | SPA | `https://<Static Web App hostname>/`, `http://localhost:5173/` | Pre-authorised for the API scope |
| `tempo-ios` | Public client | `msauth.com.lukaszkot.tempo://auth` | Pre-authorised for the API scope |

- **All three request v2 access tokens.** TaskHive added this to its web and iOS registrations after the fact.
- **Consent is granted by Terraform**, because External ID users can't consent to apps themselves:
  - The web and iOS apps are pre-authorised for the API scope.
  - A grant for all users covers Graph `openid` and `offline_access`. It's an `msgraph_resource`, because azuread's grant resource needs `Directory.ReadWrite.All`.
- **PR preview environments have no sign-in.** SPA redirect URIs can't use wildcards.

### User flow: Apple and email, sign-up off

- **The flow `tempo`** is an `msgraph_resource`:
  - It's linked to `tempo-web` and `tempo-ios`.
  - It offers email with password, plus Apple.
  - It's created with `isSignUpAllowed = false`.
  - It isn't shared with any other app; TaskHive has its own flow in the same tenant.
- **Apple is referenced, not managed.** The provider holds the Apple `.p8` secret, is shared by the whole tenant and is renewed by hand every six months (PA-498). So Tempo only puts its ID in the flow, from the GitHub Secret `EXTERNAL_ID_APPLE_PROVIDER_ID`.
- **Onboarding a person:**
  - **Email:** the owner creates the user in the tenant, with an `emailAddress` identity and a password. This can be done in the portal or with Graph `POST /users`.
  - **Apple:**
    1. The owner sets `isSignUpAllowed = true` on the `tempo` flow.
    2. The person signs in with Apple once, which creates their account.
    3. The owner sets it back to `false`.

    The next `terraform apply` also resets it to `false`. The steps are in `infra/README.md`.
- **Each person uses Apple or email, not both.** PA-175 showed that a federated identity added to an email+password user breaks the email sign-in.

### The API validates JWTs itself

- **The API uses `Microsoft.AspNetCore.Authentication.JwtBearer`**, configured from the `Authentication` section:
  - `Authority` is `https://<tenant name>.ciamlogin.com/<tenant id>/v2.0`, and signing keys come from its OpenID metadata.
  - `Audience` is `tempo-api`'s client ID. Tokens for any other audience get 401.
  - Inbound claims aren't remapped.
- **Everything under `/api/v1`** requires an authenticated user with the `access_as_user` scope (403 without it). `/health` and the OpenAPI document stay anonymous.
- **The first endpoint is `GET /api/v1/me`.** It returns the caller's `oid`, name and email from the token.
- **Accounts are keyed on `oid`, never `sub`.** For Apple users, `sub` follows the Apple identity rather than the Entra user. With Hide My Email, the email is a private-relay address and the name can be `unknown`. Creating the Account record is PA-177.
- **CORS** allows the Static Web App's production origin and `http://localhost:5173`, from `Cors:AllowedOrigins`. The localhost origin matches the SPA's local redirect URI; every request still needs a valid token.
- **The tests** are in `Tempo.IntegrationTests`, as in TaskHive. Testcontainers starts `mock-oauth2-server` and the API image built from its Dockerfile on one Docker network, with the `Authentication__*` settings pointing at the mock issuer. They need no tenant. There's no SQL Server, because `/me` doesn't touch the database and the API starts without one.

### The web app signs in with MSAL

- **The app uses `@azure/msal-browser` and `@azure/msal-react`.**
  - The nav gets an account control: **Sign in**, which redirects with the API scope; then the user's name, read from `/api/v1/me`; and **Sign out**.
  - The shell isn't gated yet. Requiring sign-in comes with onboarding or the first account-scoped data.
- **Vitest comes back** for the config and the account control, as ADR-0008 planned for the first web logic. It runs with jsdom, with MSAL mocked.

### Configuration

| Value | Where it comes from |
|---|---|
| Tenant ID, authority | Platform outputs, copied to the GitHub Secrets `EXTERNAL_ID_TENANT_ID` and `EXTERNAL_ID_AUTHORITY` |
| Apple provider ID | The GitHub Secret `EXTERNAL_ID_APPLE_PROVIDER_ID` (PA-175) |
| CI identity's client ID | The GitHub Secret `EXTERNAL_ID_CI_CLIENT_ID` |
| API audience, CORS origin | Set on the container app by Terraform, from the resources it creates |
| SPA client ID, API scope, API URL | Terraform outputs, copied to the GitHub Variables `AUTH_WEB_CLIENT_ID`, `AUTH_API_SCOPE` and `API_BASE_URL` for the web build |

Following the rule in `terraform.yml` that identifiers in public logs are masked, the tenant ID, authority, Apple provider ID and CI identity's client ID are Secrets, and the matching Terraform variables are sensitive. The SPA client ID, API scope and API URL are Variables, and the client ID and scope outputs aren't sensitive: they come out of Terraform, and the web app's JavaScript carries them anyway.

## Alternatives Considered

### Alternative 1: Register the apps by hand
- **Pros**: no CI identity in the External ID tenant.
- **Cons**: changes aren't reviewed, and they drift from what the repo describes.
- **Why not**: the rest of Tempo's infrastructure is code, reviewed in PRs.

### Alternative 2: Platform's bootstrap creates the per-app CI identity
- **Pros**: the last manual step becomes code.
- **Cons**: a platform change and a local bootstrap apply signed in to both tenants, plus importing TaskHive's and meal-math's identities to stay consistent.
- **Why not**: the user chose TaskHive's approach for now.

### Alternative 3: Manage the Apple provider in Tempo's Terraform
- **Pros**: everything about Apple in one place.
- **Cons**: the `.p8` secret would go through Terraform state. Also, every app in the tenant shares the provider, and only one Apple provider is allowed per tenant.
- **Why not**: it isn't Tempo's to own (PA-175).

### Alternative 4: Pre-create Apple users through Graph
- **Pros**: sign-up stays off for good.
- **Cons**: it needs the person's Apple user ID, which only exists after their first sign-in.
- **Why not**: it can't be done without the sign-up window anyway.

### Alternative 5: Microsoft.Identity.Web
- **Pros**: less configuration for Entra tokens.
- **Cons**: an extra dependency for what JwtBearer does with two settings, and harder to point at a mock issuer.
- **Why not**: no feature it adds is needed.

## Consequences

### Positive
- Tempo's identity setup is reviewed in PRs and planned in CI.
- The API trusts only tokens issued for it, and tests check that against a real token issuer.
- Only accounts the owner lets in can sign in.

### Negative
- One manual step in the External ID tenant (the CI identity), plus Apple's provider and its renewal (PA-498).
- An Apple user's first sign-in needs the owner to open sign-up briefly.
- PR previews can't be signed into.
- The SPA client ID, API scope and API URL are copied from Terraform outputs to GitHub Variables after the first apply.

### Risks
- **Un-onboarded Apple users** see a raw AADSTS50020 page from the tenant, not a Tempo message. Acceptable while the owner onboards everyone personally.
- **Changing the linked apps.** The flow takes its linked apps at creation, so changing them later may replace the flow. Do that in its own PR.
- **`msgraph` is pre-1.0.** The flow is one generic `msgraph_resource`, so a breaking change is contained.
- **Referencing Apple inline at flow creation is untested.** PA-175 attached Apple to an existing flow with `$ref`. If the inline ID is rejected, attach it with an `msgraph_resource` on the `$ref` collection instead.
