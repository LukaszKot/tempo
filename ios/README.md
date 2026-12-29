# Tempo for iPhone

The SwiftUI app and its widget extension (ADR-0001, ADR-0015). It needs Xcode 27.3 and an iPhone on iOS 27 or later.

| Folder | Contents |
|---|---|
| `Tempo/` | The app |
| `TempoWidgets/` | The widget extension |
| `TempoTests/` | Tests, run in the app |
| `TempoKit/` | Local package: `TempoAPI` (generated API client) and `TempoAuth` (MSAL sign-in). All third-party packages are declared here. |
| `Config/` | Build settings, Info.plist files, entitlements and export options |

## Settings

The build reads its settings from `Config/Local.xcconfig`, which isn't committed. Create it before the first build:

```sh
cp Config/Local.example.xcconfig Config/Local.xcconfig
```

The placeholders are enough to build and run the tests. To sign in, fill in the real values:

| Setting | Value |
|---|---|
| `DEVELOPMENT_TEAM` | The `APPLE_TEAM_ID` GitHub Variable |
| `AUTH_CLIENT_ID` | The `AUTH_IOS_CLIENT_ID` GitHub Variable |
| `AUTH_AUTHORITY` | `https://lukaszkotplatform.ciamlogin.com/<tenant id>`, as in `web/.env.local` |
| `API_SCOPE` | The `AUTH_API_SCOPE` GitHub Variable |
| `API_BASE_URL` | The `API_BASE_URL` GitHub Variable |

An `.xcconfig` file treats `//` as the start of a comment, so write URLs as `https:/$(SLASH)host/path`.

## Install on your iPhone from Xcode

1. Fill in `Config/Local.xcconfig` as above.
2. In Xcode, open **Settings → Apple Accounts** and add the Apple ID that belongs to the developer team.
3. Connect the iPhone with a cable, unlock it and tap **Trust**.
4. On the iPhone, open **Settings → Privacy & Security → Developer Mode** and turn it on. The iPhone restarts; confirm when it asks. The option appears only after the iPhone has been connected to Xcode.
5. Open `Tempo.xcodeproj`. If Xcode says the `OpenAPIGenerator` plugin is disabled, choose **Trust & Enable**.
6. Select the **Tempo** scheme and your iPhone, then press **Run**. Xcode creates the development certificate and profiles the first time.

Only people the owner has let in can sign in. See "Letting someone in" in `infra/README.md`.

## Tests

```sh
xcodebuild test -project Tempo.xcodeproj -scheme Tempo \
  -destination 'platform=iOS Simulator,name=iPhone 18 Pro' \
  -skipPackagePluginValidation
```

They include the shared timer cases in `spec/timer-vectors/`.

The first build takes a few minutes, because it compiles the API client generator.

## API client

The client is generated on every build from `TempoKit/Sources/TempoAPI/openapi.json`. When the API's contract changes, a test in `api/tests/Tempo.IntegrationTests` fails until this file is updated. Run the API image from your branch, then from `ios/`:

```sh
docker build -t tempo-api -f ../api/src/Hosts/Tempo.Api/Dockerfile ../api
docker run --rm -d --name tempo-api -p 8080:8080 tempo-api
curl -s --retry 10 --retry-all-errors http://localhost:8080/openapi/v1.json \
  | jq 'del(.servers)' > TempoKit/Sources/TempoAPI/openapi.json
docker stop tempo-api
```

## TestFlight

Every merge to `main` that changes `ios/` uploads a build (`.github/workflows/ios.yml`). It goes to the internal testing group `Owner` once Apple has processed it. Install it with the TestFlight app.

The signing certificate and provisioning profiles expire around 2027-12-15. After renewing them, update the `APPLE_DIST_CERT_*` and `PROVISIONING_PROFILE_*` secrets.
