# Autodesk Entitlement API - Phase 3a (v1.0.0)

## Decision

Expert Export Pro will use the official Autodesk App Store subscription and Entitlement API for Marketplace sales. Autodesk remains the merchant and subscription authority. The add-in will not create a parallel Stripe/PayPal subscription model for Marketplace customers.

Free remains available forever for individual users. Pro is required for implemented automation such as Watch folder. Monthly and yearly price types are configured in the Autodesk listing, not hardcoded in the add-in.

## Implemented in this phase

- HTTPS-only client for `https://apps.autodesk.com/webservices/checkentitlement`.
- Explicit app ID and timeout configuration.
- Response validation for user ID, app ID and JSON structure.
- Transport exception wrapping without disabling TLS certificate validation.
- Unit tests for valid, invalid, malformed, mismatched and failed entitlement responses.
- Test transport seam so automated tests do not contact Autodesk.

## Official references

- https://aps.autodesk.com/marketplace/publisher-center
- https://damassets.autodesk.net/content/dam/autodesk/www/adn/pdf/entitlement-api-for-desktop-apps.pdf
- https://damassets.autodesk.net/content/dam/autodesk/www/adn/pdf/selling-desktop-app-on-monthly-subscription.pdf

## Still required before live paid listing

1. Create the Autodesk listing and obtain the real app ID. The app ID is assigned by Autodesk after listing creation.
2. Select monthly/yearly subscription pricing in Publisher Center.
3. Retrieve the signed-in Inventor user ID through the documented `AdWebServices.GetUserId` path.
4. Add a persistent offline lease with a short recheck interval, as recommended by Autodesk.
5. Connect the entitlement result to the existing Free/Pro gate and License window.
6. Run a live test with an Autodesk test purchase/subscription, including renewal, expiry and cancellation.
7. Complete legal, tax, support and submission approval.

## Truth boundary

This phase does not claim that the Autodesk listing exists, that a paid subscription was purchased, or that a live entitlement call passed. It only adds and tests the official API client. No tag, GitHub release or Autodesk submission is created.

