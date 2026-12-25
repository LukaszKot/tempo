# ADR-0015: iPhone app: project, API client, sign-in gate and TestFlight

**Date**: 2026-12-25
**Status**: proposed
**Deciders**: Łukasz Kot (with Claude Code)
**Jira**: PA-178

## Context

ADR-0001 puts the iPhone client on SwiftUI with MSAL, installed from Xcode or through TestFlight internal testing. ADR-0009 registered it as the public client `tempo-ios`. PA-178 adds the first version: an app and a widget extension, sign-in, a call to `/api/v1/me`, CI, and TestFlight uploads.

These choices were still open:
- how the project and its dependencies are kept in the repo;
- how the Swift client stays in step with the API;
- when the app asks for sign-in;
- where the build gets its settings, given that the repo and its Actions logs are public;
- how CI signs and uploads.

## Decision

### Project
- **`ios/Tempo.xcodeproj` is committed.** Its targets are synchronized folders, so adding a file doesn't change the project. The targets are `Tempo`, `TempoWidgets` and `TempoTests`.
- **The minimum is iOS 27,** iPhone only, in Swift 6 mode. The app goes only to the owner's phone and invited testers.
- **Third-party packages are declared only in the local package `ios/TempoKit`,** pinned to exact versions, so Dependabot can update them from one manifest. It has two libraries: `TempoAPI` and `TempoAuth`. The widget extension uses neither.
- **SwiftUI conventions:** shared services go in the environment, tabs are an enum, and a screen gets a model only when it has logic worth testing.

### API client
- **Swift OpenAPI Generator** builds the client on every build from the committed `ios/TempoKit/Sources/TempoAPI/openapi.json`.
- **A test in `Tempo.IntegrationTests` compares that file with the document the API image serves,** ignoring `servers`, which depends on the host. The API workflow runs on every PR, so an API change can't merge without updating the file.
- **The API declares `application/json` as its only response type.** ASP.NET Core otherwise lists `text/plain` and `text/json` too, and the generated client would have to handle each one.

### Sign-in
- **The app is gated:** without an account it shows only the sign-in screen. The spec asks for this. The web app isn't gated yet (ADR-0009).
- **A cached account opens the app straight away,** even offline, because the app is local first. The app goes back to sign-in only when Entra asks for interaction or the API answers 401.
- **MSAL sits behind the `Authenticator` protocol,** so `AccountSession`, which holds the gate's rules, is tested with a fake.
- **Tokens are kept in the app's own keychain group,** not the group Microsoft apps share.
- **Sign-out also clears the browser session.** If that part fails or is cancelled, the account is still removed from the phone.

### Settings
- **`Config/Shared.xcconfig` includes the uncommitted `Config/Local.xcconfig`,** which holds the client ID, authority, scope, API URL and team ID. They reach the app through its Info.plist, and the app won't start without them.
- **CI writes the same file** from GitHub Variables and Secrets. PR builds use the placeholders in `Local.example.xcconfig` and get no secrets.

### CI and TestFlight
- **`ios.yml` builds and tests on GitHub's `xcode-27` runner,** which is free for public repos. PRs also make an unsigned Release archive, because Release compiles code that Debug doesn't.
- **Merges to `main` upload to TestFlight** with `xcodebuild` alone: a manually signed archive, then an export with an App Store Connect API key. Builds are marked for internal testing only.
- **The build number is the workflow's run number and attempt,** so a re-run gets a new one.

## Alternatives Considered

### Alternative 1: Generate the project with XcodeGen or Tuist
- **Pros**: a short, readable manifest instead of a project file.
- **Cons**: another tool to install and pin, locally and in CI.
- **Why not**: synchronized folders already remove most project-file changes.

### Alternative 2: Fetch the OpenAPI document at build time
- **Pros**: no committed copy.
- **Cons**: builds would need a running API, and a deployed API change could break an unrelated iPhone build.
- **Why not**: a committed file with a check gives repeatable builds and catches drift in the PR that causes it.

### Alternative 3: A hand-written client
- **Pros**: no generator, and one small endpoint today.
- **Cons**: every later ticket adds endpoints and types by hand, with nothing to catch mistakes.
- **Why not**: the settings, tags, Sessions and sync endpoints are all still to come.

### Alternative 4: fastlane for signing and upload
- **Pros**: well known, with helpers for certificates and TestFlight.
- **Cons**: a Ruby toolchain and its updates.
- **Why not**: `xcodebuild` covers the one path needed.

### Alternative 5: An Account row in Settings, with no gate
- **Pros**: matches the web app today.
- **Cons**: the gate would have to be added later anyway.
- **Why not**: the owner chose to follow the spec now.

## Consequences

### Positive
- Later iPhone tickets start from a tested gate, a typed client and a build on the phone after each merge.
- A change to the API's contract shows up in the PR that makes it.

### Negative
- An API contract change also needs a new `openapi.json`, which triggers an iOS build.
- The first clean build is slow, because the generator is compiled from source.
- The two clients differ until the web app is gated.

### Risks
- **Real sign-in isn't covered by CI,** because it needs a real account. It's checked by hand on a phone.
- **The TestFlight job runs only on `main`,** so a signing problem shows up after the merge.
- **The signing certificate and profiles expire around 2027-12-15.** Uploads fail until the secrets are replaced (PA-174).
- **The generator's OpenAPI 3.2 support is preliminary.** If it breaks on a later document, the API can serve 3.1 instead.
