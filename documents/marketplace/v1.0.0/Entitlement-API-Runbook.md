# Autodesk Entitlement API runbook

## Official API

- Base URL: `https://apps.autodesk.com`
- Endpoint: `webservices/checkentitlement`
- Method: `GET`
- Parameters: `userid` and `appid`
- Response fields: `UserId`, `AppId`, `IsValid`, `Message`

The `userid` is Autodesk's internal user ID, not the store username. For Inventor, the application obtains it through the unmanaged `AdWebServices` API and `GetUserId`.

The App ID is assigned by Autodesk after the app is submitted and remains the same for the life of the store listing.

## Current implementation safeguards

- HTTPS only.
- URL encoding for both parameters.
- Automatic redirects disabled.
- TLS certificate validation remains enabled.
- Response JSON is validated.
- Returned `UserId` and `AppId` must match the requested values.
- Transport/API failures are handled as open errors, not as false proof of a valid subscription.
- A persistent local lease provides limited offline fallback.
- Recheck interval: 1 day.
- Maximum offline period: 3 days.
- Negative cache: 1 hour.
- Active manual Pro license has priority over Autodesk entitlement.

## Live test prerequisites

1. Explicit publisher approval to submit the app to Autodesk.
2. Autodesk assigns the real App ID.
3. The App ID is configured in `AddInRuntime.cs`.
4. A new bundle/installer is built from that commit.
5. The app is downloaded from the Autodesk App Store by the test user.
6. The test user is signed in to Autodesk ID inside Inventor.
7. A valid Pro subscription is active for the negative/positive test cases as required.

## Live test cases

| Case | Expected result |
|---|---|
| Signed-in user with valid Pro entitlement | `IsValid=true`, matching user/app ID, Pro features unlocked |
| Signed-in user without entitlement | `IsValid=false`, Free tier remains active |
| Expired subscription | Entitlement no longer validates after Autodesk updates status |
| User ID mismatch in response | Response rejected |
| App ID mismatch in response | Response rejected |
| Malformed JSON | Safe failure, no Pro unlock |
| HTTP/network failure | Offline lease used only if still valid |
| Offline beyond lease expiry | Free tier |
| Manual Pro license active | Manual Pro remains active regardless of Autodesk status |
| App ID not configured | Honest status: `Autodesk App ID is not configured.` |

## Evidence to capture

- Requested user ID and App ID, with sensitive values redacted in shared evidence.
- Response `IsValid` and `Message`.
- Effective tier shown in the UI.
- Watch folder enabled/disabled state.
- Lease check/expiry timestamps.
- Offline fallback and expiry behavior.
- Build commit and bundle hash used for the test.

