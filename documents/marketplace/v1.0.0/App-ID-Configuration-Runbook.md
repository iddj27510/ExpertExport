# Autodesk App ID configuration runbook

## Current state

`src/MainAddIn/AddInRuntime.cs` contains an empty App ID:

```csharp
const string appId = "";
```

This is intentional. It prevents fake entitlement claims before Autodesk assigns a real ID.

## When to configure the App ID

Only after all of the following are true:

- The publisher explicitly approves Autodesk submission.
- Autodesk accepts the listing and assigns the App ID.
- The App ID is copied from Publisher Corner and independently verified.
- The live test plan is ready.

## Configuration steps

1. Record the Autodesk-assigned App ID in the release evidence.
2. Back up `src/MainAddIn/AddInRuntime.cs`.
3. Replace only the empty `appId` value with the real ID.
4. Run the full build with warnings as errors.
5. Run all automated tests.
6. Run CI static and security validation.
7. Run documentation verification.
8. Commit with a message such as `Configure Autodesk App ID for entitlement checks`.
9. Build a new bundle and installers.
10. Record new hashes.
11. Install the store-downloaded build on the test machine.
12. Run the live entitlement test matrix.
13. Capture evidence and update `V1_RELEASE_READY` only if every blocker is closed.

## Forbidden shortcuts

- Do not use the sample App ID from Autodesk documentation.
- Do not disable TLS validation.
- Do not treat network failure as permanent Pro access.
- Do not claim live entitlement success without a real store user and subscription.
- Do not create a tag, GitHub release or repeat submission without explicit approval.

