# Changelog

## [6.54.0](https://github.com/dodopayments/dodopayments-csharp/compare/v6.53.0...v6.54.0) (2027-01-02)


### Features

* **api:** list, attach and detach the customers of a discount, with Discounts.Customers ([d2b8473](https://github.com/dodopayments/dodopayments-csharp/commit/d2b8473bebe49d5160a8b716da25d56d0b9f0c87))
* **client:** DodoPaymentsApiException has Code, the error code of the API, for example NOT_FOUND. It is null when the response has none ([d2b8473](https://github.com/dodopayments/dodopayments-csharp/commit/d2b8473bebe49d5160a8b716da25d56d0b9f0c87))


### Bug Fixes

* **docs:** the samples in the README compile, and CI checks them. Projects for .NET Framework and .NET Standard need C# 9 or later ([d2b8473](https://github.com/dodopayments/dodopayments-csharp/commit/d2b8473bebe49d5160a8b716da25d56d0b9f0c87))

## [6.53.0](https://github.com/dodopayments/dodopayments-csharp/compare/v6.52.1...v6.53.0) (2027-01-02)


### Features

* **client:** API exceptions have the response headers in Headers, for example x-request-id ([07d01dd](https://github.com/dodopayments/dodopayments-csharp/commit/07d01dda3c6e9c69e40ae1624274d87fbf49cb44))
* **webhooks:** Webhooks.Unwrap verifies a webhook and returns its event. Webhooks.UnsafeUnwrap reads an event without the check. IWebhookService has these methods too ([07d01dd](https://github.com/dodopayments/dodopayments-csharp/commit/07d01dda3c6e9c69e40ae1624274d87fbf49cb44))


### Bug Fixes

* **client:** a successful response that is not valid JSON throws DodoPaymentsInvalidDataException, not JsonException ([07d01dd](https://github.com/dodopayments/dodopayments-csharp/commit/07d01dda3c6e9c69e40ae1624274d87fbf49cb44))
* **client:** a timeout is retried and throws DodoPaymentsIOException, not TaskCanceledException. A cancel by the caller still throws OperationCanceledException ([07d01dd](https://github.com/dodopayments/dodopayments-csharp/commit/07d01dda3c6e9c69e40ae1624274d87fbf49cb44))
* **client:** an HttpClient that you give to the client stays open when the client is disposed ([07d01dd](https://github.com/dodopayments/dodopayments-csharp/commit/07d01dda3c6e9c69e40ae1624274d87fbf49cb44))
* **client:** ClientOptions.ToString() no longer contains the API key and the webhook key ([07d01dd](https://github.com/dodopayments/dodopayments-csharp/commit/07d01dda3c6e9c69e40ae1624274d87fbf49cb44))
* **client:** escape the IDs in a path. If your code escapes IDs itself, remove that. An empty ID, "." and ".." throw DodoPaymentsInvalidDataException ([07d01dd](https://github.com/dodopayments/dodopayments-csharp/commit/07d01dda3c6e9c69e40ae1624274d87fbf49cb44))
* **client:** libraries for .NET Standard 2.0 that use the SDK work in .NET 8 and .NET 10 apps ([07d01dd](https://github.com/dodopayments/dodopayments-csharp/commit/07d01dda3c6e9c69e40ae1624274d87fbf49cb44))
* **client:** the invoice methods that need If-Match take the plain row version ([07d01dd](https://github.com/dodopayments/dodopayments-csharp/commit/07d01dda3c6e9c69e40ae1624274d87fbf49cb44))
* **client:** Timeout includes the response body. Set a longer Timeout for a slow download ([07d01dd](https://github.com/dodopayments/dodopayments-csharp/commit/07d01dda3c6e9c69e40ae1624274d87fbf49cb44))
* **client:** use a Retry-After header only from 0 to 60 seconds, and the normal back-off otherwise ([07d01dd](https://github.com/dodopayments/dodopayments-csharp/commit/07d01dda3c6e9c69e40ae1624274d87fbf49cb44))
* **client:** with workload identity, a request that is sent again after a 401 keeps its idempotency key ([07d01dd](https://github.com/dodopayments/dodopayments-csharp/commit/07d01dda3c6e9c69e40ae1624274d87fbf49cb44))
* **client:** workload identity retries a rate-limited token exchange, and works when the API key variable is set but empty ([07d01dd](https://github.com/dodopayments/dodopayments-csharp/commit/07d01dda3c6e9c69e40ae1624274d87fbf49cb44))

## [6.52.1](https://github.com/dodopayments/dodopayments-csharp/compare/v6.52.0...v6.52.1) (2027-01-01)


### Bug Fixes

* **deps:** update System.Collections.Immutable to 10.0.16 for .NET Standard 2.0 ([6a1e10e](https://github.com/dodopayments/dodopayments-csharp/commit/6a1e10e893bb69534152698a5de2cc9f84f48bc3))

## [6.52.0](https://github.com/dodopayments/dodopayments-csharp/compare/v6.51.0...v6.52.0) (2026-12-31)


### Features

* **api:** trial dates on subscriptions, dispute list filters and network details, Google Pay button style; sync spec to prod 1.129.15 ([970f8ec](https://github.com/dodopayments/dodopayments-csharp/commit/970f8ecb2c2006a369f3e9ad56bf99751610203b))

## [6.51.0](https://github.com/dodopayments/dodopayments-csharp/compare/v6.50.0...v6.51.0) (2026-12-31)


### Features

* **api:** dispute challenge, accept and evidences; stop auto-pagination from skipping the second page ([67ff233](https://github.com/dodopayments/dodopayments-csharp/commit/67ff2334fc3111fac7e4f8931bc33610b35c06bd))
* **api:** object change webhooks, payment cancel, discount reservations and session expire; sync spec to prod 1.128.19 ([34673c2](https://github.com/dodopayments/dodopayments-csharp/commit/34673c2660e6c4761aa363087807ce24ae896027))
* **api:** object change webhooks, payment cancel, discount reservations and session expire; sync spec to prod 1.128.19 ([018f919](https://github.com/dodopayments/dodopayments-csharp/commit/018f919627d6ac71915bc47159c164755e2a9515))

## [6.50.0](https://github.com/dodopayments/dodopayments-csharp/compare/v6.49.0...v6.50.0) (2026-12-21)


### Features

* **api:** list search, sort and filters, dispute and refund fees; sync spec to prod 1.128.10 ([#159](https://github.com/dodopayments/dodopayments-csharp/issues/159)) ([7e56528](https://github.com/dodopayments/dodopayments-csharp/commit/7e56528e701e91e9d96940f4ad8a08977312b913))

## [6.49.0](https://github.com/dodopayments/dodopayments-csharp/compare/v6.48.0...v6.49.0) (2026-12-18)


### Features

* **api:** credit auto top-up, manual entitlement grants and usage thresholds; sync spec to prod 1.128.8 ([#156](https://github.com/dodopayments/dodopayments-csharp/issues/156)) ([ef7801b](https://github.com/dodopayments/dodopayments-csharp/commit/ef7801b510ac90ee685d0cd155d8f9d0a24f227c))

## [6.48.0](https://github.com/dodopayments/dodopayments-csharp/compare/v6.47.0...v6.48.0) (2026-12-13)


### Features

* expose GET /me as client.me.retrieve() ([6be147c](https://github.com/dodopayments/dodopayments-csharp/commit/6be147cf2650b9ab3c35daf088e6d7d698e4191b))
* expose GET /me as client.me.retrieve() ([eaa32be](https://github.com/dodopayments/dodopayments-csharp/commit/eaa32beaad51e7fa1cfd7a7f9aef35fae7dc4b36))


### Bug Fixes

* **deps:** bump System.Text.Json to 10.0.16 (NU1903 high severity advisory) ([c11acaa](https://github.com/dodopayments/dodopayments-csharp/commit/c11acaac19b6ca0aceec61b30a4cc30bbfec207a))

## [6.47.0](https://github.com/dodopayments/dodopayments-csharp/compare/v6.46.0...v6.47.0) (2026-12-08)


### Features

* **api:** audit logs, catalog translations, brand policies and Ethoca refunds; list query filters sent as repeated keys ([23d871a](https://github.com/dodopayments/dodopayments-csharp/commit/23d871ac5ea9fee34511e162a629f13ea6e6ccb4))

## [6.46.0](https://github.com/dodopayments/dodopayments-csharp/compare/v6.45.0...v6.46.0) (2026-12-08)


### Features

* **client:** send an X-Idempotency-Key with each call that is not a GET ([8ca7dd5](https://github.com/dodopayments/dodopayments-csharp/commit/8ca7dd51a44bc097ccd529b3f65e64abc4330038))
* **client:** send an X-Idempotency-Key with each call that is not a GET ([f42089b](https://github.com/dodopayments/dodopayments-csharp/commit/f42089b24f48f3088f7ef25932adbd2f1de66d29))

## [6.45.0](https://github.com/dodopayments/dodopayments-csharp/compare/v6.44.0...v6.45.0) (2026-11-16)


### Features

* **api:** trial subscriptions and app installation settings; sync spec to prod 1.124.0 ([418b144](https://github.com/dodopayments/dodopayments-csharp/commit/418b1442a896835445b29d4a736b1395ff33a1f1))
* **api:** trial subscriptions and app installation settings; sync spec to prod 1.124.0 ([d0ddedc](https://github.com/dodopayments/dodopayments-csharp/commit/d0ddedcd9b85e69623892dc71eabbe2bc7b622c4))

## [6.44.0](https://github.com/dodopayments/dodopayments-csharp/compare/v6.43.0...v6.44.0) (2026-11-10)


### Features

* **api:** billing invoices and upcoming invoice; sync spec to prod 1.122.7 ([#131](https://github.com/dodopayments/dodopayments-csharp/issues/131)) ([c8a2dd8](https://github.com/dodopayments/dodopayments-csharp/commit/c8a2dd8b11cf4434f7441a66e59894c50fa2531e))

## [6.43.0](https://github.com/dodopayments/dodopayments-csharp/compare/v6.42.0...v6.43.0) (2026-10-28)


### Features

* **api:** regenerate SDK from latest OpenAPI spec ([9c1153c](https://github.com/dodopayments/dodopayments-csharp/commit/9c1153cc63fda2e72b0ce3439afd14ef84261d9b))
* **api:** regenerate SDK from latest OpenAPI spec ([07493fd](https://github.com/dodopayments/dodopayments-csharp/commit/07493fd4a8b065069188faf9c4658040da80fe8f))

## [6.42.0](https://github.com/dodopayments/dodopayments-csharp/compare/v6.41.0...v6.42.0) (2026-10-28)


### Features

* **api:** workload identity federation ([#126](https://github.com/dodopayments/dodopayments-csharp/issues/126)) ([a162ea1](https://github.com/dodopayments/dodopayments-csharp/commit/a162ea15b94b05e76f16e19832c7099d48c8fdb2))

## [6.41.0](https://github.com/dodopayments/dodopayments-csharp/compare/v6.40.0...v6.41.0) (2026-10-24)


### Features

* **api:** translations and locales, addon delete/unarchive, meter update, 3DS payment details ([1800bd5](https://github.com/dodopayments/dodopayments-csharp/commit/1800bd5e06b62ac8f9313579ded32ecad0817eee))
* **api:** translations and locales, addon delete/unarchive, meter update, 3DS payment details ([3a3a2e8](https://github.com/dodopayments/dodopayments-csharp/commit/3a3a2e89f61ed0d68dc738cc5bcf346ea33713fa))

## [6.40.0](https://github.com/dodopayments/dodopayments-csharp/compare/v6.39.0...v6.40.0) (2026-10-21)


### Features

* **api:** payment charge type, usage flag and card details, signed invoice link tokens ([93ef48f](https://github.com/dodopayments/dodopayments-csharp/commit/93ef48fc86f38e6cf4c88f1de5fdc11a1018e997))
* **api:** payment charge type, usage flag and card details, signed invoice link tokens ([d526df3](https://github.com/dodopayments/dodopayments-csharp/commit/d526df31b4b705d6c3508ab04cec6dae0d8db2be))

## [6.39.0](https://github.com/dodopayments/dodopayments-csharp/compare/v6.38.1...v6.39.0) (2026-10-14)


### Features

* **api:** payment service periods, retry attempts and subscription renewal payment_id ([8fe9605](https://github.com/dodopayments/dodopayments-csharp/commit/8fe9605a8b2bb025304b847c195f7377534f1828))
* **api:** payment service periods, retry attempts and subscription renewal payment_id ([543729c](https://github.com/dodopayments/dodopayments-csharp/commit/543729cebdb11ce0ad7e9eb8c4cf6977558d1428))

## [6.38.1](https://github.com/dodopayments/dodopayments-csharp/compare/v6.38.0...v6.38.1) (2026-10-09)


### Bug Fixes

* **deps:** upgrade SDK toolchains (pnpm, uv, TypeScript 7, Gradle 9, okhttp 5, zod 4) and stop cursor pagination on done ([62e5481](https://github.com/dodopayments/dodopayments-csharp/commit/62e54818319b986cc65637fa06b52895c97bd8a7))
* **deps:** upgrade SDK toolchains (pnpm, uv, TypeScript 7, Gradle 9, okhttp 5, zod 4) and stop cursor pagination on done ([fc9c0e9](https://github.com/dodopayments/dodopayments-csharp/commit/fc9c0e9c149837b93aacabe3ce9484b8f606094f))

## [6.38.0](https://github.com/dodopayments/dodopayments-csharp/compare/v6.37.0...v6.38.0) (2026-10-06)


### Features

* **api:** change-plan cancel_older_payment_link and return_url ([2e053e0](https://github.com/dodopayments/dodopayments-csharp/commit/2e053e025ffe329d1eb28dd292a8fb7cf742eb88))
* **api:** change-plan cancel_older_payment_link and return_url ([d6ed103](https://github.com/dodopayments/dodopayments-csharp/commit/d6ed103dd725acf70c3df68e10ebe2f6d722e097))

## [6.37.0](https://github.com/dodopayments/dodopayments-csharp/compare/v6.36.0...v6.37.0) (2026-10-05)


### Features

* **api:** refund network references and subscription cancelled_by ([4371a64](https://github.com/dodopayments/dodopayments-csharp/commit/4371a6412222b8576a02771b908ce3bfa3c667a8))
* **api:** refund network references and subscription cancelled_by ([6211fc5](https://github.com/dodopayments/dodopayments-csharp/commit/6211fc5aba02b9783ee2555e22549fec7f16e4d6))

## [6.36.0](https://github.com/dodopayments/dodopayments-csharp/compare/v6.35.0...v6.36.0) (2026-09-25)


### Features

* **api:** add moderation API and multi-subscription payments ([8983836](https://github.com/dodopayments/dodopayments-csharp/commit/8983836bccd12f810b90a6a432e91836c48c2225))
* **api:** add moderation API and multi-subscription payments ([0ecee58](https://github.com/dodopayments/dodopayments-csharp/commit/0ecee5827e56db9561823208f7127b1ba080d9af))

## [6.34.0](https://github.com/dodopayments/dodopayments-csharp/compare/v6.33.0...v6.34.0) (2026-09-10)


### Features

* **api:** add customer email logs ([6f5df88](https://github.com/dodopayments/dodopayments-csharp/commit/6f5df88a6729e796ec3c6c9056665c3172e473aa))
* **api:** add customer email logs ([9b1dcd4](https://github.com/dodopayments/dodopayments-csharp/commit/9b1dcd4663f92cbe286b0d73b5226aa8717afcd2))

## [6.32.0](https://github.com/dodopayments/dodopayments-csharp/compare/v6.31.0...v6.32.0) (2026-08-24)


### Features

* **api:** return checkout handles from subscription change-plan ([9d404a6](https://github.com/dodopayments/dodopayments-csharp/commit/9d404a61671bdba69f8df429ec1f1af7ccd45c53))
* **api:** return checkout handles from subscription change-plan ([ff93942](https://github.com/dodopayments/dodopayments-csharp/commit/ff939425b108999f77b52e2e8fd8e012816d4084))

## [6.30.0](https://github.com/dodopayments/dodopayments-csharp/compare/v6.29.0...v6.30.0) (2026-08-13)


### Features

* **api:** add subscription pause/unpause ([5b5b3f9](https://github.com/dodopayments/dodopayments-csharp/commit/5b5b3f95fcd472a5fc5012e7a6e6396fa0a451e8))
* **api:** add subscription pause/unpause ([c1a5c57](https://github.com/dodopayments/dodopayments-csharp/commit/c1a5c57b893e49e17ced1aa7ed60ca6a0e752237))

## [6.28.0](https://github.com/dodopayments/dodopayments-csharp/compare/v6.27.0...v6.28.0) (2026-07-31)


### Features

* **api:** add payout webhook events and remove payment failure_details ([fe2c0b1](https://github.com/dodopayments/dodopayments-csharp/commit/fe2c0b1b56f42f95b5c4da986715e68854c55328))
* **api:** add payout webhook events and remove payment failure_details ([1e49b88](https://github.com/dodopayments/dodopayments-csharp/commit/1e49b88728589893e8c42e64735541e435274c4e))

## [6.26.1](https://github.com/dodopayments/dodopayments-csharp/compare/v6.26.0...v6.26.1) (2026-07-09)


### Bug Fixes

* **api:** add subscription.update_payment_method webhook and payment-method fields ([117134d](https://github.com/dodopayments/dodopayments-csharp/commit/117134d08b17a83c4b333e0661119af706b76630))
* **api:** add subscription.update_payment_method webhook and payment-method fields ([8441e50](https://github.com/dodopayments/dodopayments-csharp/commit/8441e50ccd1e50ced9a13ab26705cb9b9e2a5f40))

## [6.25.0](https://github.com/dodopayments/dodopayments-csharp/compare/v6.24.1...v6.25.0) (2026-07-04)


### Features

* **api:** register Feature/FeatureType models and expose customer entitlement-grants list endpoint ([f332deb](https://github.com/dodopayments/dodopayments-csharp/commit/f332debcddd539f9623810977e12d79b456a7d40))
* **api:** register Feature/FeatureType models and expose customer entitlement-grants list endpoint ([4bb90ee](https://github.com/dodopayments/dodopayments-csharp/commit/4bb90ee3c59320fdd5c43bacabff9fcb9168eb63))

## [6.24.0](https://github.com/dodopayments/dodopayments-csharp/compare/v6.23.0...v6.24.0) (2026-06-23)


### Features

* **api:** regenerate SDK from latest OpenAPI spec ([7325137](https://github.com/dodopayments/dodopayments-csharp/commit/73251373021272d77f3436fe7ff2910299eb12d5))
* **api:** regenerate SDK from latest OpenAPI spec ([62581ad](https://github.com/dodopayments/dodopayments-csharp/commit/62581ad31aee4ca49978194aed5b02926a046e61))

## [6.23.0](https://github.com/dodopayments/dodopayments-csharp/compare/v6.22.0...v6.23.0) (2026-06-16)


### Features

* **api:** add tax_id_business_name and tax_id_format_name to CalculateSessionResponse ([235dd3a](https://github.com/dodopayments/dodopayments-csharp/commit/235dd3a83629199e47bd55934219aedb874fdd23))

## [6.21.0](https://github.com/dodopayments/dodopayments-csharp/compare/v6.20.0...v6.21.0) (2026-06-13)


### Features

* **spec:** update OpenAPI to 1.104.0 — product localized prices ([d03be25](https://github.com/dodopayments/dodopayments-csharp/commit/d03be2580b5302aed7db729cb1b699cae4894d7a))
* **spec:** update OpenAPI to 1.104.0 — product localized prices ([90b11f7](https://github.com/dodopayments/dodopayments-csharp/commit/90b11f76d4e9a7b3ecc8bc203c3a762625f3f9f1))
* **spec:** update OpenAPI to 1.104.0 — product localized prices ([#68](https://github.com/dodopayments/dodopayments-csharp/issues/68)) ([d03be25](https://github.com/dodopayments/dodopayments-csharp/commit/d03be2580b5302aed7db729cb1b699cae4894d7a))

## [6.19.2](https://github.com/dodopayments/dodopayments-csharp/compare/v6.19.1...v6.19.2) (2026-06-01)


### Bug Fixes

* **subscriptions:** C# custom code — BodyContent body-unwrap + TaxRate double ([5dc5755](https://github.com/dodopayments/dodopayments-csharp/commit/5dc575557e5dcc1449241232b7e052426bc4f466))

## 6.19.1 (2026-05-30)

Full Changelog: [v6.19.0...v6.19.1](https://github.com/dodopayments/dodopayments-csharp/compare/v6.19.0...v6.19.1)

### Bug Fixes

* **csharp:** resolve ambiguity in parsing query strings ([36e7918](https://github.com/dodopayments/dodopayments-csharp/commit/36e7918a392fa8a360637e2d574e654d2c2edea1))

## 6.19.0 (2026-05-21)

Full Changelog: [v6.18.1...v6.19.0](https://github.com/dodopayments/dodopayments-csharp/compare/v6.18.1...v6.19.0)

### Features

* **api:** fixed a breaking modal change ([e6909d6](https://github.com/dodopayments/dodopayments-csharp/commit/e6909d6aa8b8a705945f7b491ad3546cef1289af))
* **api:** stainless fixes ([271a972](https://github.com/dodopayments/dodopayments-csharp/commit/271a972d7df22673c9f904125cf23b2b28f72d18))
* **api:** updated openapi spec to v1.99.0 and added missing endpoints as well ([2b3d6d0](https://github.com/dodopayments/dodopayments-csharp/commit/2b3d6d04bb85314fbaf1857962bc3d158e7fb76d))

## 6.18.1 (2026-05-14)

Full Changelog: [v6.18.0...v6.18.1](https://github.com/dodopayments/dodopayments-csharp/compare/v6.18.0...v6.18.1)

### Features

* **api:** manual updates ([e67f31c](https://github.com/dodopayments/dodopayments-csharp/commit/e67f31cfba9276e857de55098d9aab7adbbec2c9))
* **api:** updated openapi spec to 1.98.0 ([be400a1](https://github.com/dodopayments/dodopayments-csharp/commit/be400a11415c44bbd1c9b2e54901e89bf4d2e860))
* **api:** updated openapi spec to v1.97.10 ([da79062](https://github.com/dodopayments/dodopayments-csharp/commit/da790621206aa9cad295113e823d2797b88dc210))


### Bug Fixes

* **internal:** disable default HttpClient timeout as we have our own ([c30d9a4](https://github.com/dodopayments/dodopayments-csharp/commit/c30d9a4a5124f6105c62f4fb4db10ac45ac67b01))

## 6.18.0 (2026-05-04)

Full Changelog: [v6.17.0...v6.18.0](https://github.com/dodopayments/dodopayments-csharp/compare/v6.17.0...v6.18.0)

### Features

* **api:** update openapi spec ([bb1424c](https://github.com/dodopayments/dodopayments-csharp/commit/bb1424c0cf0a11aa99beb13991c794265703fad0))

## 6.17.0 (2026-04-30)

Full Changelog: [v6.16.0...v6.17.0](https://github.com/dodopayments/dodopayments-csharp/compare/v6.16.0...v6.17.0)

### Features

* **api:** added more models to make the dx easy ([481d0bc](https://github.com/dodopayments/dodopayments-csharp/commit/481d0bc7d2d9d5a6c0bbddf5cd6dd71803703e07))
* **api:** updated openapi spec to v1.97.5 ([c6ff296](https://github.com/dodopayments/dodopayments-csharp/commit/c6ff296665fde9e7906aa45ef32362185dea9f4b))

## 6.16.0 (2026-04-28)

Full Changelog: [v6.15.1...v6.16.0](https://github.com/dodopayments/dodopayments-csharp/compare/v6.15.1...v6.16.0)

### Features

* support setting headers via env ([33f4c26](https://github.com/dodopayments/dodopayments-csharp/commit/33f4c26e323309fe594cc16d374b3f9eb21b4ce2))

## 6.15.1 (2026-04-18)

Full Changelog: [v6.15.0...v6.15.1](https://github.com/dodopayments/dodopayments-csharp/compare/v6.15.0...v6.15.1)

### Bug Fixes

* **tests:** round-trip urls correctly ([e207943](https://github.com/dodopayments/dodopayments-csharp/commit/e20794370c9fce37dac80e9a2afb339620605010))


### Chores

* **tests:** bump steady to v0.22.1 ([899fc2a](https://github.com/dodopayments/dodopayments-csharp/commit/899fc2aec64ab05c7d04d5251c1db67bfb2952f8))

## 6.15.0 (2026-04-14)

Full Changelog: [v6.14.0...v6.15.0](https://github.com/dodopayments/dodopayments-csharp/compare/v6.14.0...v6.15.0)

### Features

* **api:** update openapi spec to v1.95.3 ([b95bcb9](https://github.com/dodopayments/dodopayments-csharp/commit/b95bcb96797359f94c7d4123a8f21722fe2671e5))

## 6.14.0 (2026-04-08)

Full Changelog: [v6.13.0...v6.14.0](https://github.com/dodopayments/dodopayments-csharp/compare/v6.13.0...v6.14.0)

### Features

* **api:** updated openapi spec to v1.94.2 ([f8a549a](https://github.com/dodopayments/dodopayments-csharp/commit/f8a549a9a03a23c63512dcb89c94ac8dd96129a7))

## 6.13.0 (2026-04-01)

Full Changelog: [v6.12.1...v6.13.0](https://github.com/dodopayments/dodopayments-csharp/compare/v6.12.1...v6.13.0)

### Features

* **api:** updated openapi spec to v1.93.0 ([0c6d1f9](https://github.com/dodopayments/dodopayments-csharp/commit/0c6d1f9104ecaedff3645a84f38e1eb16c6fd5b2))
* **client:** enable gzip decompression ([73ee730](https://github.com/dodopayments/dodopayments-csharp/commit/73ee730370eae81662a2828189e7c7aec9a9cfd4))


### Bug Fixes

* **client:** allow cancelling when enumerating over an http response ([03b5291](https://github.com/dodopayments/dodopayments-csharp/commit/03b529122f8ebaa9576aed36a5d9a73de1fb4709))


### Chores

* **tests:** bump steady to v0.20.1 ([e3d5a25](https://github.com/dodopayments/dodopayments-csharp/commit/e3d5a25084a8227fb0098b288a10f5ff6ebc0324))
* **tests:** bump steady to v0.20.2 ([0ac9381](https://github.com/dodopayments/dodopayments-csharp/commit/0ac9381e14ea5bf8c5ba08101ad0cac98168bf79))

## 6.12.1 (2026-03-27)

Full Changelog: [v6.12.0...v6.12.1](https://github.com/dodopayments/dodopayments-csharp/compare/v6.12.0...v6.12.1)

### Chores

* **internal:** update multipart form array serialization ([9266cc0](https://github.com/dodopayments/dodopayments-csharp/commit/9266cc0852c5b6fcf6470594f1ab1e64bbf3a59c))

## 6.12.0 (2026-03-25)

Full Changelog: [v6.11.3...v6.12.0](https://github.com/dodopayments/dodopayments-csharp/compare/v6.11.3...v6.12.0)

### Features

* **api:** added cancel change plan endpoint ([6124cd3](https://github.com/dodopayments/dodopayments-csharp/commit/6124cd3440cb31017f0f1981979d89938b4855fa))
* **api:** manual updates ([f662312](https://github.com/dodopayments/dodopayments-csharp/commit/f662312b351b5f55a359597504b8040c583affb3))
* **api:** updated openapi spec to 1.92.1 ([7a2dd6d](https://github.com/dodopayments/dodopayments-csharp/commit/7a2dd6d13593741c43d38a5243c7d2e08abbdfe8))
* **api:** updated openapi spec to v1.92.3 ([c952461](https://github.com/dodopayments/dodopayments-csharp/commit/c9524614e21ca37ac07a9c95ab8cb9dcd08621b0))


### Chores

* **ci:** skip lint on metadata-only changes ([0597442](https://github.com/dodopayments/dodopayments-csharp/commit/0597442a062df6009ed8d9e07c4668246bb93355))
* **internal:** update gitignore ([607486a](https://github.com/dodopayments/dodopayments-csharp/commit/607486a0b0a03ff5577f3341bd865e1556bb695a))
* **tests:** bump steady to v0.19.6 ([621c97c](https://github.com/dodopayments/dodopayments-csharp/commit/621c97cf1f23b0cecb9749b234503efe4e5e5d0d))
* **tests:** bump steady to v0.19.7 ([6bfa02d](https://github.com/dodopayments/dodopayments-csharp/commit/6bfa02d1abdab6434e11f8ea08c58da86fb01c1c))

## 6.11.3 (2026-03-21)

Full Changelog: [v6.11.2...v6.11.3](https://github.com/dodopayments/dodopayments-csharp/compare/v6.11.2...v6.11.3)

### Bug Fixes

* **client:** handle path params correctly in `FromRawUnchecked` ([f45db85](https://github.com/dodopayments/dodopayments-csharp/commit/f45db859fb26e8a5c7a5e5213fea3c46960e86c5))
* **client:** handle root bodies in requests properly ([11b6e32](https://github.com/dodopayments/dodopayments-csharp/commit/11b6e325943092493ba4d42a5e3d64b13130b724))
* **docs:** make xml syntactically correct ([9ca4895](https://github.com/dodopayments/dodopayments-csharp/commit/9ca4895887d668c14783f0aa3fc7d8d6e1482c4f))
* **test:** resolve CI test failures for SubscriptionService ([762b353](https://github.com/dodopayments/dodopayments-csharp/commit/762b353d141ca884d192076ca227ce7efbf4763f))


### Chores

* **client:** update formatting ([028c7f3](https://github.com/dodopayments/dodopayments-csharp/commit/028c7f3233c39c76363a4f29c184d9790ec68578))
* **internal:** tweak CI branches ([c78ca69](https://github.com/dodopayments/dodopayments-csharp/commit/c78ca69dba835da7cdebcb4486f8105029f364f6))
* **tests:** bump steady to v0.19.4 ([4758500](https://github.com/dodopayments/dodopayments-csharp/commit/475850091beca887269dbe372bade8d935d652cf))
* **tests:** bump steady to v0.19.5 ([1186e8f](https://github.com/dodopayments/dodopayments-csharp/commit/1186e8f459c3a91f983db5efe5c668e35ed76db2))


### Refactors

* **tests:** switch from prism to steady ([a1a29f0](https://github.com/dodopayments/dodopayments-csharp/commit/a1a29f02f90109d7484af305507d161e15ccb9b6))

## 6.11.2 (2026-03-06)

Full Changelog: [v6.11.1...v6.11.2](https://github.com/dodopayments/dodopayments-csharp/compare/v6.11.1...v6.11.2)

### Chores

* **test:** do not count install time for mock server timeout ([62c7485](https://github.com/dodopayments/dodopayments-csharp/commit/62c74850649b83096289b51b2e55e9e2063255db))

## 6.11.1 (2026-03-05)

Full Changelog: [v6.11.0...v6.11.1](https://github.com/dodopayments/dodopayments-csharp/compare/v6.11.0...v6.11.1)

### Bug Fixes

* **build:** remove TargetFrameworks override that broke CI ([28de23f](https://github.com/dodopayments/dodopayments-csharp/commit/28de23f096e2484d0eefb0950912f0935a35fd52))
* **build:** resolve STAINLESS_FIXME placeholders breaking compilation ([b22fdce](https://github.com/dodopayments/dodopayments-csharp/commit/b22fdce5dfcf37a166a95ff25854adc9c1608b2a))

## 6.11.0 (2026-03-05)

Full Changelog: [v6.10.1...v6.11.0](https://github.com/dodopayments/dodopayments-csharp/compare/v6.10.1...v6.11.0)

### Features

* **api:** updated openapi spec to v1.87.0 ([47d7bf0](https://github.com/dodopayments/dodopayments-csharp/commit/47d7bf0d6a8cae0c0ed74d0fcef3dd4c35a01408))

## 6.10.1 (2026-03-03)

Full Changelog: [v6.10.0...v6.10.1](https://github.com/dodopayments/dodopayments-csharp/compare/v6.10.0...v6.10.1)

### Chores

* send Accept header in more places ([167760c](https://github.com/dodopayments/dodopayments-csharp/commit/167760c8854033c4238f9df3fa1252688a08c27d))
* **tests:** add tests for retry logic ([4ed2f3a](https://github.com/dodopayments/dodopayments-csharp/commit/4ed2f3a73e6553b16ae56f634a71255c7bdba979))


### Documentation

* remove typo in README.md ([f61be47](https://github.com/dodopayments/dodopayments-csharp/commit/f61be473584bb7bb22067d85311462d7b3c2cbad))

## 6.10.0 (2026-03-01)

Full Changelog: [v6.9.1...v6.10.0](https://github.com/dodopayments/dodopayments-csharp/compare/v6.9.1...v6.10.0)

### Features

* **api:** added more models ([f0d954b](https://github.com/dodopayments/dodopayments-csharp/commit/f0d954bdca4302bf23ddd3751d86b5ece6f1b0f3))
* **api:** updated to openapi spec v1.86.0 ([7086d54](https://github.com/dodopayments/dodopayments-csharp/commit/7086d5448dba832bc60c74dd1954a29bf595a372))

## 6.9.1 (2026-02-26)

Full Changelog: [v6.9.0...v6.9.1](https://github.com/dodopayments/dodopayments-csharp/compare/v6.9.0...v6.9.1)

### Chores

* **docs:** add proxy documentation to readme ([591f470](https://github.com/dodopayments/dodopayments-csharp/commit/591f47011713bfd046e465a000ffa8766a8559e2))
* **docs:** add undocumented parameters to readme ([a9a1c4b](https://github.com/dodopayments/dodopayments-csharp/commit/a9a1c4be000b7bc83cc3faa26c9a9d47a8bafd0d))


### Refactors

* **internal:** default headers ([e657133](https://github.com/dodopayments/dodopayments-csharp/commit/e657133416519b87851e8d30cd30335b21fd2157))

## 6.9.0 (2026-02-20)

Full Changelog: [v6.8.0...v6.9.0](https://github.com/dodopayments/dodopayments-csharp/compare/v6.8.0...v6.9.0)

### Features

* **api:** updated openapi spec to v1.84.0 ([3049259](https://github.com/dodopayments/dodopayments-csharp/commit/3049259b0998a1085a18810f1f71ea3c6448fc1c))


### Bug Fixes

* **client:** validate unions properly ([f7c1321](https://github.com/dodopayments/dodopayments-csharp/commit/f7c1321101bd1c7ecdd4464efc0b9c8d001af941))


### Chores

* update mock server docs ([a4efc6f](https://github.com/dodopayments/dodopayments-csharp/commit/a4efc6ff8fadf05fe8cdb00021be975655d887e2))

## 6.8.0 (2026-02-14)

Full Changelog: [v6.7.0...v6.8.0](https://github.com/dodopayments/dodopayments-csharp/compare/v6.7.0...v6.8.0)

### Features

* **client:** add equality and tostring for multipart data ([2613ab0](https://github.com/dodopayments/dodopayments-csharp/commit/2613ab0cd4bc202b74d7edbb1f0568fb86d62f15))


### Bug Fixes

* **client:** handle edge case with renamed variable ([8b2d2a3](https://github.com/dodopayments/dodopayments-csharp/commit/8b2d2a3a9abd13a20d7fd9c95cafa474925ed1c8))
* **client:** improve behaviour for comma-delimited binary content in multipart requests ([2a28a5a](https://github.com/dodopayments/dodopayments-csharp/commit/2a28a5aa88e346cd90c23ee00c22ff0fb2f68214))

## 6.7.0 (2026-02-06)

Full Changelog: [v6.6.0...v6.7.0](https://github.com/dodopayments/dodopayments-csharp/compare/v6.6.0...v6.7.0)

### Features

* **api:** updated openapi spec to v1.81.0 ([7588e01](https://github.com/dodopayments/dodopayments-csharp/commit/7588e016c6753264b8d146c3f347825494b681b2))

## 6.6.0 (2026-02-02)

Full Changelog: [v6.5.1...v6.6.0](https://github.com/dodopayments/dodopayments-csharp/compare/v6.5.1...v6.6.0)

### Features

* **api:** updated openapi spec for v1.78.1 ([02f04f7](https://github.com/dodopayments/dodopayments-csharp/commit/02f04f7089195fadc2b8132c68337ce6160da496))


### Bug Fixes

* **client:** improve union equality method ([3d6ff9d](https://github.com/dodopayments/dodopayments-csharp/commit/3d6ff9d8f6aa38042322d03a3abbcbfb7f2706d9))


### Chores

* **internal:** ignore stainless-internal artifacts ([4123f78](https://github.com/dodopayments/dodopayments-csharp/commit/4123f7825ad769ee048ace66af151a5cab2697ed))

## 6.5.1 (2026-01-29)

Full Changelog: [v6.5.0...v6.5.1](https://github.com/dodopayments/dodopayments-csharp/compare/v6.5.0...v6.5.1)

### Bug Fixes

* **client:** handle unions containing unknown types properly ([0aecf3b](https://github.com/dodopayments/dodopayments-csharp/commit/0aecf3b0014b868f52c235908ad897e6a89cee98))


### Chores

* **internal:** improve HttpResponse qualification ([e4c1abb](https://github.com/dodopayments/dodopayments-csharp/commit/e4c1abba20b22fa2f3870ea0bf4be1e12c9c6649))

## 6.5.0 (2026-01-24)

Full Changelog: [v6.4.0...v6.5.0](https://github.com/dodopayments/dodopayments-csharp/compare/v6.4.0...v6.5.0)

### Features

* **client:** add `ToString` and `Equals` methods ([d5492d1](https://github.com/dodopayments/dodopayments-csharp/commit/d5492d1f3c4fbd5d54c2688698a086dfa65da110))


### Chores

* change visibility of QueryString() and AddDefaultHeaders ([8ccbc43](https://github.com/dodopayments/dodopayments-csharp/commit/8ccbc433e02c30c991ccc945c40953d5d75bd16e))

## 6.4.0 (2026-01-23)

Full Changelog: [v6.3.0...v6.4.0](https://github.com/dodopayments/dodopayments-csharp/compare/v6.3.0...v6.4.0)

### Features

* **api:** updated openapi spec to v1.75.0 ([4dc012e](https://github.com/dodopayments/dodopayments-csharp/commit/4dc012e34e9a43e260b75b46ac89dea5fdb93f61))


### Chores

* **internal:** add copy constructor tests ([33f05f4](https://github.com/dodopayments/dodopayments-csharp/commit/33f05f424751169cf6b944b84d848986fcb28461))

## 6.3.0 (2026-01-21)

Full Changelog: [v6.2.0...v6.3.0](https://github.com/dodopayments/dodopayments-csharp/compare/v6.2.0...v6.3.0)

### Features

* **api:** updated openapi spec to v1.74.0 ([2cb121b](https://github.com/dodopayments/dodopayments-csharp/commit/2cb121be07fa56f70fcecb8031d88afe6617ef6f))

## 6.2.0 (2026-01-20)

Full Changelog: [v6.1.0...v6.2.0](https://github.com/dodopayments/dodopayments-csharp/compare/v6.1.0...v6.2.0)

### Features

* **api:** update openapi spec to v1.73.0 ([d1efbe1](https://github.com/dodopayments/dodopayments-csharp/commit/d1efbe1119c2ebed9917f8c72d11c1e5a520d065))
* **client:** add `ToString` to `ApiEnum` ([a8a3151](https://github.com/dodopayments/dodopayments-csharp/commit/a8a3151b0c9fb339fb9a883f376770f74d807703))
* **client:** add Equals and ToString to params ([7350ab8](https://github.com/dodopayments/dodopayments-csharp/commit/7350ab81e367154eec076377257b529916fb0f5a))


### Chores

* **internal:** simplify imports ([906a961](https://github.com/dodopayments/dodopayments-csharp/commit/906a961f4d6f83759f88952172d7454f264b1623))
* **internal:** update `actions/checkout` version ([9a5e7f3](https://github.com/dodopayments/dodopayments-csharp/commit/9a5e7f36df6c5805f7d478b43af2aad2dc4553c1))

## 6.1.0 (2026-01-15)

Full Changelog: [v6.0.1...v6.1.0](https://github.com/dodopayments/dodopayments-csharp/compare/v6.0.1...v6.1.0)

### Features

* **client:** add helper functions for raw messages ([8bb684d](https://github.com/dodopayments/dodopayments-csharp/commit/8bb684db4d3c9f0590519e610bc19cd7d81c20e0))
* **client:** add more `ToString` implementations ([1e61d9e](https://github.com/dodopayments/dodopayments-csharp/commit/1e61d9e12bc59e51452b55af9b6b6eda2d1ce936))
* **client:** support accessing raw responses ([7109a33](https://github.com/dodopayments/dodopayments-csharp/commit/7109a337d0b49cd8ae423692981be5adaa0faf27))


### Bug Fixes

* **ci:** don't throw an error about missing lsof ([d21d53d](https://github.com/dodopayments/dodopayments-csharp/commit/d21d53db990e0566c3d61bbe4f73b33f9085da86))
* **client:** add missing serializer options ([10ca347](https://github.com/dodopayments/dodopayments-csharp/commit/10ca347178916251fe66452a5e603a483a7d6723))
* **client:** bad deserialize call for void method ([fbe39f0](https://github.com/dodopayments/dodopayments-csharp/commit/fbe39f0b74370de75adfc6246d3bbfa3e847c944))
* **client:** bad reference ([ccbc410](https://github.com/dodopayments/dodopayments-csharp/commit/ccbc41051a2fa56d61fafb5d299b6d6b96816e3b))
* **client:** copy path params in params copy constructors ([781ef5d](https://github.com/dodopayments/dodopayments-csharp/commit/781ef5d46a519cdceac9c0e03143377150f39b9f))
* **client:** ensure deep immutability for deep array/dict structures ([1f85dee](https://github.com/dodopayments/dodopayments-csharp/commit/1f85deefe4f752726b0617c33d3ec6e468ef4c9b))
* **client:** freeze models on property access ([ea9a01b](https://github.com/dodopayments/dodopayments-csharp/commit/ea9a01b832350b1669854114bc764adbc43d5ed3))
* **client:** throw api enum errors as invalid data exception ([c03f67c](https://github.com/dodopayments/dodopayments-csharp/commit/c03f67c584271ed486d0a0f729ae67fa5f2421c4))
* **client:** union switch method type checks ([c34c01d](https://github.com/dodopayments/dodopayments-csharp/commit/c34c01dc275c067def53941001e40b7ab576961c))
* **client:** use readonly type for param ([43701ac](https://github.com/dodopayments/dodopayments-csharp/commit/43701ac67dfffb6d756f7b4368a877cfc688106d))
* **internal:** remove redundant line ([1a666c2](https://github.com/dodopayments/dodopayments-csharp/commit/1a666c227ccecddf18a5d340cccf694ada81dca0))
* **internal:** remove roundtrip tests for multipart params ([46f2b9b](https://github.com/dodopayments/dodopayments-csharp/commit/46f2b9bfa4cadc1529ac3a2c231c8017fd2df70f))
* **internal:** url query param test ([e34ce0d](https://github.com/dodopayments/dodopayments-csharp/commit/e34ce0d800d078828d9b3f96b7403071ed3b58cd))


### Performance Improvements

* **client:** add json deserialization caching ([1f85dee](https://github.com/dodopayments/dodopayments-csharp/commit/1f85deefe4f752726b0617c33d3ec6e468ef4c9b))


### Chores

* **client:** consistently use serializer options ([c10f551](https://github.com/dodopayments/dodopayments-csharp/commit/c10f551496c9d7d792372162d0e61cc875a76b0f))
* **client:** refactor union instantiation ([929fa59](https://github.com/dodopayments/dodopayments-csharp/commit/929fa5997940a210503217b5eb562a2bdc6dd6f6))
* **client:** use mutable collections for union deserialization ([b57b539](https://github.com/dodopayments/dodopayments-csharp/commit/b57b53915c663d40c490ce95fa67a5785b2e47de))
* **internal:** codegen related update ([8f7f0cf](https://github.com/dodopayments/dodopayments-csharp/commit/8f7f0cfc0fe237dfc33f1aa0f107bd45dce20681))
* **readme:** remove beta warning now that we're in ga ([713f866](https://github.com/dodopayments/dodopayments-csharp/commit/713f866af1b7654e52474617e3972d2275184ff2))


### Documentation

* add raw responses to readme ([84f452f](https://github.com/dodopayments/dodopayments-csharp/commit/84f452faf222110749efd409128c480b6c5eb3f9))


### Refactors

* **client:** add `JsonDictionary` identity methods ([e9a2f37](https://github.com/dodopayments/dodopayments-csharp/commit/e9a2f3710e5ddf156a37ef02b3fdac4d663ce62e))
* **client:** make unions implement `ModelBase` ([b40b414](https://github.com/dodopayments/dodopayments-csharp/commit/b40b414a854b2961a1cd8028b77b7570b8e24139))
* **internal:** `JsonElement` constant construction ([2fcdfac](https://github.com/dodopayments/dodopayments-csharp/commit/2fcdfaceed1642563823f62002ef51e3c5977928))

## 6.0.1 (2026-01-08)

Full Changelog: [v6.0.0...v6.0.1](https://github.com/dodopayments/dodopayments-csharp/compare/v6.0.0...v6.0.1)

### Bug Fixes

* **internal:** don't try to push symbols to nuget as separate package ([f3d3bd6](https://github.com/dodopayments/dodopayments-csharp/commit/f3d3bd63338a41cef6266549f6add5fa1fada763))

## 6.0.0 (2026-01-07)

Full Changelog: [v5.2.0...v6.0.0](https://github.com/dodopayments/dodopayments-csharp/compare/v5.2.0...v6.0.0)

### ⚠ BREAKING CHANGES

* **client:** change casing of some identifiers
* **client:** **Migration:** Only use all-caps in PascalCase for two-letter acronyms. Otherwise, use a capital letter for the first letter and lowercase letters for the rest.

### Features

* **api:** updated openapi spec to v1.70.0 ([30635c6](https://github.com/dodopayments/dodopayments-csharp/commit/30635c603e7519f60938cc98d204d09ba42ef728))


### Bug Fixes

* **ci:** run tests properly on windows ([767db44](https://github.com/dodopayments/dodopayments-csharp/commit/767db441e2d46295f454444b530bacb41a58743d))
* **client:** don't dispose `HttpResponse` for methods that directly return it ([9c4c7b0](https://github.com/dodopayments/dodopayments-csharp/commit/9c4c7b0cde4878915b7fa2bd81a11c5a68bc39b6))


### Chores

* **internal:** add files to sln so they show up in visual studio ([fbcc47a](https://github.com/dodopayments/dodopayments-csharp/commit/fbcc47af92c73a669948a438f1db18adc90a4e1c))
* **internal:** codegen related update ([fa1365e](https://github.com/dodopayments/dodopayments-csharp/commit/fa1365edd377396e7fde9639c8b7435a54417e07))
* **internal:** suppress a diagnostic ([fb2639f](https://github.com/dodopayments/dodopayments-csharp/commit/fb2639fbb1ab227aef947930e7b80cb5d449bd09))
* rename some identifiers ([eada113](https://github.com/dodopayments/dodopayments-csharp/commit/eada113230cac358c6b33e6a84a040e41403d372))


### Refactors

* **client:** change casing of some identifiers ([86a2567](https://github.com/dodopayments/dodopayments-csharp/commit/86a2567794ccdccd0f45e41960d3855530e72354))

## 5.2.0 (2025-12-23)

Full Changelog: [v5.1.0...v5.2.0](https://github.com/dodopayments/dodopayments-csharp/compare/v5.1.0...v5.2.0)

### Features

* **api:** manual updates ([75d038a](https://github.com/dodopayments/dodopayments-csharp/commit/75d038af842f089ad9c90a327c8b8b7654be5641))

## 5.1.0 (2025-12-23)

Full Changelog: [v5.0.0...v5.1.0](https://github.com/dodopayments/dodopayments-csharp/compare/v5.0.0...v5.1.0)

### Features

* **api:** manual updates ([48aeaf9](https://github.com/dodopayments/dodopayments-csharp/commit/48aeaf91fded3ee9196b9b8ad73433eb5b16a400))

## 5.0.0 (2025-12-20)

Full Changelog: [v4.2.0...v5.0.0](https://github.com/dodopayments/dodopayments-csharp/compare/v4.2.0...v5.0.0)

### ⚠ BREAKING CHANGES

* **client:** add pagination

### Features

* **client:** add pagination ([7dc2e75](https://github.com/dodopayments/dodopayments-csharp/commit/7dc2e75311cee1e75232332db4ee5ccabe7a991a))


### Chores

* **internal:** turn off overzealous lints ([e319118](https://github.com/dodopayments/dodopayments-csharp/commit/e319118baed3b5ff1e41af143968700d9ae5a822))

## 4.2.0 (2025-12-19)

Full Changelog: [v4.1.0...v4.2.0](https://github.com/dodopayments/dodopayments-csharp/compare/v4.1.0...v4.2.0)

### Features

* **api:** updated openapi spec to v1.68.4 ([748a73f](https://github.com/dodopayments/dodopayments-csharp/commit/748a73f1e9ee75ae2258dd602d04bb3e528052cc))


### Bug Fixes

* **internal:** test nullability warnings ([976436a](https://github.com/dodopayments/dodopayments-csharp/commit/976436abe238715a0fd18cbc8da0247cbcc7f8b3))


### Chores

* **internal:** share csproj properties with dir build props ([976436a](https://github.com/dodopayments/dodopayments-csharp/commit/976436abe238715a0fd18cbc8da0247cbcc7f8b3))
* **internal:** use better test examples ([976436a](https://github.com/dodopayments/dodopayments-csharp/commit/976436abe238715a0fd18cbc8da0247cbcc7f8b3))

## 4.1.0 (2025-12-18)

Full Changelog: [v4.0.1...v4.1.0](https://github.com/dodopayments/dodopayments-csharp/compare/v4.0.1...v4.1.0)

### Features

* **client:** add multipart form data support ([177ae9c](https://github.com/dodopayments/dodopayments-csharp/commit/177ae9c60973d7a40c6ccaa44efc0e1351a15df5))


### Chores

* **client:** improve object instantiation ([b1048ac](https://github.com/dodopayments/dodopayments-csharp/commit/b1048acee9b31f1b06d8175fe2132cc39ecc9296))


### Documentation

* add contributing.md ([fa31911](https://github.com/dodopayments/dodopayments-csharp/commit/fa319113f3362bfe446805a31fe20be08cf72be7))

## 4.0.1 (2025-12-17)

Full Changelog: [v4.0.0...v4.0.1](https://github.com/dodopayments/dodopayments-csharp/compare/v4.0.0...v4.0.1)

### Chores

* **internal:** use `Random.Shared` in newer .NET versions ([5ceab7b](https://github.com/dodopayments/dodopayments-csharp/commit/5ceab7b013f940caf8a9a4f4a6ae91206d934a3c))

## 4.0.0 (2025-12-16)

Full Changelog: [v3.5.0...v4.0.0](https://github.com/dodopayments/dodopayments-csharp/compare/v3.5.0...v4.0.0)

### ⚠ BREAKING CHANGES

* **client:** use readonly types for properties

### Features

* **api:** manual updates ([294cd23](https://github.com/dodopayments/dodopayments-csharp/commit/294cd2345fbbbf4b61bc5a32cc32186408a86403))
* **api:** updated openapi spec to 1.67.0 ([0f5f50b](https://github.com/dodopayments/dodopayments-csharp/commit/0f5f50bb92e9ad9f57a5bfc740e037e9ad9c9701))
* **api:** updated openapi spec to v1.66.1 ([fa43768](https://github.com/dodopayments/dodopayments-csharp/commit/fa43768d2e10b0e84f314083f81f5472cd0a3aeb))
* **client:** add EnvironmentUrl ([bb6c3a0](https://github.com/dodopayments/dodopayments-csharp/commit/bb6c3a0e8257101361e191788e693688e7c99a69))
* **client:** add x-stainless-retry-count ([a06736a](https://github.com/dodopayments/dodopayments-csharp/commit/a06736a0256c59f2845348249ad8686e5751461e))
* **client:** improve csproj ([c12db18](https://github.com/dodopayments/dodopayments-csharp/commit/c12db180abbb99a8132aee8851110ea755f07537))
* **client:** improve some names ([22ef122](https://github.com/dodopayments/dodopayments-csharp/commit/22ef12235f68a5a5d2cc6b5ff017896bbd73f951))
* **client:** support .NET Standard 2.0 ([3f2a051](https://github.com/dodopayments/dodopayments-csharp/commit/3f2a0517989b438e214e3363a26b808cead26fa8))
* **internal:** add additional object tests ([90dbbd7](https://github.com/dodopayments/dodopayments-csharp/commit/90dbbd7ce30c38599dc33075f66c02454a9514bb))


### Bug Fixes

* **ci:** fail loudly if version already exists on nuget ([31bb88f](https://github.com/dodopayments/dodopayments-csharp/commit/31bb88f4d6d6439b5068b1c2724540defde60d6c))
* **client:** check response status when `MaxRetries = 0` ([59d7e66](https://github.com/dodopayments/dodopayments-csharp/commit/59d7e666d03daafe5ae6cbd759c81905553802b3))
* **client:** handling of null value type ([d6dab64](https://github.com/dodopayments/dodopayments-csharp/commit/d6dab6407901f3987384c65f49f74a5c1bcf6b83))
* **client:** support patch properly on .net standard 2.0 ([e12e6d2](https://github.com/dodopayments/dodopayments-csharp/commit/e12e6d20adf364e55a45ae5def73f424f9d500b7))
* **client:** use readonly types for properties ([fb86812](https://github.com/dodopayments/dodopayments-csharp/commit/fb868122e6b0c66faa626286b157f8ed31e031ec))
* **client:** with expressions for models ([4abebe0](https://github.com/dodopayments/dodopayments-csharp/commit/4abebe0f44355887eb92bb7fec7d6decb3fc029e))
* **internal:** add nullability checks for tests ([47ef4e6](https://github.com/dodopayments/dodopayments-csharp/commit/47ef4e60cedeccd7143340b4d513d5c9c9428953))
* **internal:** don't format csproj files ([e7b1135](https://github.com/dodopayments/dodopayments-csharp/commit/e7b113553ce8236aafad29b91217cd3a6d37dceb))
* **internal:** install csharpier during ci lint phase ([4ea571b](https://github.com/dodopayments/dodopayments-csharp/commit/4ea571ba30abaef8f4b9cff838a8839ada594f7f))
* **internal:** minor project fixes ([b7a4db6](https://github.com/dodopayments/dodopayments-csharp/commit/b7a4db6018bb73ec9b664a118a0c0b0623e817c5))
* **internal:** running net462 tests on ci ([5910683](https://github.com/dodopayments/dodopayments-csharp/commit/59106833f2bbbb0950dfc93cb2aa028468ca570f))


### Performance Improvements

* **client:** use async deserialization in `HttpResponse` ([d9dffe9](https://github.com/dodopayments/dodopayments-csharp/commit/d9dffe9597da962743f5c76985bb4402a96ea1c8))


### Chores

* **client:** improve union validation ([c98032b](https://github.com/dodopayments/dodopayments-csharp/commit/c98032b0e2014145fbf0fc017f13c394877d09af))
* **client:** update namespace imports ([3a5d519](https://github.com/dodopayments/dodopayments-csharp/commit/3a5d5194d6d9992e40b0146dee14dcd91cec509f))
* **client:** update test dependencies ([bb3dd4c](https://github.com/dodopayments/dodopayments-csharp/commit/bb3dd4c3dc6a2842a9a4d63e49835599f417ca7f))
* **internal:** add enum tests ([e6be45d](https://github.com/dodopayments/dodopayments-csharp/commit/e6be45d162c4616cb22ac8eb80a4c078fb195406))
* **internal:** add union tests ([09dafc4](https://github.com/dodopayments/dodopayments-csharp/commit/09dafc4b2bfcfb611a68bf2352a5e3bc21cfa84a))
* **internal:** codegen related update ([41947d2](https://github.com/dodopayments/dodopayments-csharp/commit/41947d2e83f9f57950b11e1212bc3f0234fd4c09))
* **internal:** equality and more unit tests ([46de49f](https://github.com/dodopayments/dodopayments-csharp/commit/46de49f810046d410aeebf98e73f83e74061e239))
* **internal:** remove redundant keyword ([19a0f99](https://github.com/dodopayments/dodopayments-csharp/commit/19a0f99ead103c11575be691bf19cf711cd5089e))
* **internal:** suppress diagnostic for .netstandard2.0 ([e8e5891](https://github.com/dodopayments/dodopayments-csharp/commit/e8e5891ae0fc6c667f9a0a4f5a6e03be273f804d))
* **internal:** update csproj formatting ([54c18d2](https://github.com/dodopayments/dodopayments-csharp/commit/54c18d25d3126661ef1ddb6252ee5fff9b3be97a))


### Documentation

* add link to nuget ([8d412c4](https://github.com/dodopayments/dodopayments-csharp/commit/8d412c46131eed498ec6b0598d8d2198891f2fca))
* add more comments ([b00c16d](https://github.com/dodopayments/dodopayments-csharp/commit/b00c16dd49b2562069c41e4c792fce4c6783223b))
* add more comments ([0fb2a10](https://github.com/dodopayments/dodopayments-csharp/commit/0fb2a10ee6854d63c60491fbec84f90721f237f9))


### Refactors

* **internal:** remove abstract static methods ([b7a08d7](https://github.com/dodopayments/dodopayments-csharp/commit/b7a08d7fe02e12c42384070a991c390fb2c21a5c))
* **internal:** share get/set logic ([d6dab64](https://github.com/dodopayments/dodopayments-csharp/commit/d6dab6407901f3987384c65f49f74a5c1bcf6b83))

## 3.5.0 (2025-11-21)

Full Changelog: [v3.4.1...v3.5.0](https://github.com/dodopayments/dodopayments-csharp/compare/v3.4.1...v3.5.0)

### Features

* **client:** additional methods for positional params ([15331e4](https://github.com/dodopayments/dodopayments-csharp/commit/15331e4aabe0c7d2df31452a274fc1da275d4811))


### Bug Fixes

* **client:** deprecate some constructors ([d10cfb4](https://github.com/dodopayments/dodopayments-csharp/commit/d10cfb437d35ed969a10e6bcc1c632e62ec2d31c))


### Chores

* **client:** change name of underlying properties for models and params ([b205887](https://github.com/dodopayments/dodopayments-csharp/commit/b2058877a601ce480dd8d3eb25caea05ea4103ec))
* **internal:** update release please config ([f6bdec8](https://github.com/dodopayments/dodopayments-csharp/commit/f6bdec85c17a371aedfa4fc06e70a248a4f1328b))


### Refactors

* **client:** make unknown variants implicit ([cb40466](https://github.com/dodopayments/dodopayments-csharp/commit/cb404662d9454041452e776aa770a276b6c1876f))

## 3.4.1 (2025-11-18)

Full Changelog: [v3.4.0...v3.4.1](https://github.com/dodopayments/dodopayments-csharp/compare/v3.4.0...v3.4.1)

### Documentation

* **internal:** add warning about implementing interface ([addd6bd](https://github.com/dodopayments/dodopayments-csharp/commit/addd6bd97265dc4d8bd6d438ea302f97bd4efbe4))

## 3.4.0 (2025-11-17)

Full Changelog: [v3.3.0...v3.4.0](https://github.com/dodopayments/dodopayments-csharp/compare/v3.3.0...v3.4.0)

### Features

* **api:** updated openapi spec to v1.61.5 ([693a3b9](https://github.com/dodopayments/dodopayments-csharp/commit/693a3b9d4d97266d354a3dc19ece9f2307ed7b79))


### Chores

* **internal:** update release please config ([8776a5e](https://github.com/dodopayments/dodopayments-csharp/commit/8776a5ea4f098ea745db6d036ff0b9454d96bfeb))

## 3.3.0 (2025-11-14)

Full Changelog: [v3.2.0...v3.3.0](https://github.com/dodopayments/dodopayments-csharp/compare/v3.2.0...v3.3.0)

### ⚠ BREAKING CHANGES

* **client:** improve names of some types

### Features

* **api:** added update payment method and updated openapi spec to v1.60.0 ([c171d40](https://github.com/dodopayments/dodopayments-csharp/commit/c171d40f4625138e0211da9e5d6f16d5ca34bde6))


### Chores

* **client:** deprecate some symbols ([3c318fb](https://github.com/dodopayments/dodopayments-csharp/commit/3c318fb56e59f6466d3aaa25bd5b8c04a91f313c))


### Documentation

* **client:** add binary responses to readme ([8c3be50](https://github.com/dodopayments/dodopayments-csharp/commit/8c3be50517a22f590a173be213f1232b67b92397))


### Refactors

* **client:** improve names of some types ([ac35743](https://github.com/dodopayments/dodopayments-csharp/commit/ac3574325038c913688cc6e36aa182cd11e7d9c6))

## 3.2.0 (2025-11-13)

Full Changelog: [v3.1.0...v3.2.0](https://github.com/dodopayments/dodopayments-csharp/compare/v3.1.0...v3.2.0)

### Features

* **client:** add `HttpResponse.ReadAsStream` method ([e17aa6b](https://github.com/dodopayments/dodopayments-csharp/commit/e17aa6b15de9cf9433cf0fc497e9dc0b925111d5))
* **client:** correct binary response methods ([c981817](https://github.com/dodopayments/dodopayments-csharp/commit/c981817345f20f34c88a14da9b2e4b59e8337a2a))


### Chores

* **internal:** codegen related update ([3fd4dba](https://github.com/dodopayments/dodopayments-csharp/commit/3fd4dba167f57ea0f4fd9f89d0fa052737372f25))


### Refactors

* **client:** move some defaults out of `ClientOptions` ([e5a513b](https://github.com/dodopayments/dodopayments-csharp/commit/e5a513b02540ecc153980b6cb3e6ef02275ccf1a))

## 3.1.0 (2025-11-12)

Full Changelog: [v3.0.0...v3.1.0](https://github.com/dodopayments/dodopayments-csharp/compare/v3.0.0...v3.1.0)

### ⚠ BREAKING CHANGES

* **client:** use `DateTimeOffset` instead of `DateTime`

### Bug Fixes

* **client:** use `DateTimeOffset` instead of `DateTime` ([c1f244e](https://github.com/dodopayments/dodopayments-csharp/commit/c1f244e8d7c91bc8a13f5e14b73d5eb2a5473192))

## 3.0.0 (2025-11-11)

Full Changelog: [v2.0.0...v3.0.0](https://github.com/dodopayments/dodopayments-csharp/compare/v2.0.0...v3.0.0)

### ⚠ BREAKING CHANGES

* **client:** flatten service namespaces
* **client:** interpret null as omitted in some properties

### Features

* **client:** add cancellation token support ([8c09a8f](https://github.com/dodopayments/dodopayments-csharp/commit/8c09a8ff91dc2ab486c485c53b135ef48452b385))
* **client:** add retries support ([3b9b3e5](https://github.com/dodopayments/dodopayments-csharp/commit/3b9b3e5bc7887b2168237cf973b90e4e82b9176b))
* **client:** add some implicit operators ([dd2d916](https://github.com/dodopayments/dodopayments-csharp/commit/dd2d916973fe19e0f0c237cb158dc16128db6230))
* **client:** send `User-Agent` header ([86c07b4](https://github.com/dodopayments/dodopayments-csharp/commit/86c07b451e3324714f68ce75acbfd2374c63d0c7))
* **client:** send `X-Stainless-Arch` header ([5088b4e](https://github.com/dodopayments/dodopayments-csharp/commit/5088b4e6736d5dc0bbad4f44d74a0f48073e9a3d))
* **client:** send `X-Stainless-Lang` and `X-Stainless-OS` headers ([ea66424](https://github.com/dodopayments/dodopayments-csharp/commit/ea66424db67601c1a73ad8863e285226c4da4865))
* **client:** send `X-Stainless-Package-Version` headers ([e2a99e3](https://github.com/dodopayments/dodopayments-csharp/commit/e2a99e3d76ab389aac30fc1c88bb3ba5a0fc5d6d))
* **client:** send `X-Stainless-Runtime` and `X-Stainless-Runtime-Version` ([48fb647](https://github.com/dodopayments/dodopayments-csharp/commit/48fb647633f9905e042dee13815171ef6486918d))
* **client:** send `X-Stainless-Timeout` header ([6ba270c](https://github.com/dodopayments/dodopayments-csharp/commit/6ba270c6fdf6e0db8ddd38eaf0ccd658ab484f78))


### Bug Fixes

* **client:** interpret null as omitted in some properties ([272fe1b](https://github.com/dodopayments/dodopayments-csharp/commit/272fe1b7a93877d89bc30cd0421e12000484a525))


### Performance Improvements

* **client:** optimize header creation ([5893a7b](https://github.com/dodopayments/dodopayments-csharp/commit/5893a7ba52b150d6cc42c8cbbeaeeed4e7cc9561))


### Chores

* **internal:** add prism log file to gitignore ([ebf28cb](https://github.com/dodopayments/dodopayments-csharp/commit/ebf28cb2083cbf861c7034af2cfe6a2e2c844f34))
* **internal:** delete empty test files ([2afba4b](https://github.com/dodopayments/dodopayments-csharp/commit/2afba4b913697f74e81e61fd143dcd26d473f88c))
* **internal:** improve devcontainer ([4728883](https://github.com/dodopayments/dodopayments-csharp/commit/4728883a3f9f0e61225a9153e95a3f5d1b245fb4))
* **internal:** minor improvements to csproj and gitignore ([38e62b3](https://github.com/dodopayments/dodopayments-csharp/commit/38e62b35e7e50cd2ad21be66b6a20daeeac8184d))
* **internal:** reduce import qualification ([7bedcb9](https://github.com/dodopayments/dodopayments-csharp/commit/7bedcb971368f7cffa28e45e00195ce291396af6))


### Documentation

* **client:** document max retries ([16753dc](https://github.com/dodopayments/dodopayments-csharp/commit/16753dc0df78248bde16171cec397eb19c2c9c7d))
* **client:** separate comment content into paragraphs ([bc031ba](https://github.com/dodopayments/dodopayments-csharp/commit/bc031baadf8bb0d06fb86e08f7b903199ac710e5))


### Refactors

* **client:** flatten service namespaces ([69967c7](https://github.com/dodopayments/dodopayments-csharp/commit/69967c7987a0e2c4e0d528df6450a655a970a835))
* **client:** pass around `ClientOptions` instead of client ([1d999b8](https://github.com/dodopayments/dodopayments-csharp/commit/1d999b869ecf38756098a8c54c40c90dd5f7c015))

## 2.0.0 (2025-11-07)

Full Changelog: [v1.56.5...v2.0.0](https://github.com/dodopayments/dodopayments-csharp/compare/v1.56.5...v2.0.0)

### ⚠ BREAKING CHANGES

* **client:** make models immutable

### Features

* **client:** make models immutable ([3de9b83](https://github.com/dodopayments/dodopayments-csharp/commit/3de9b8365b026b52aeae0988f9e0128d57d696c4))


### Chores

* **internal:** codegen related update ([f716c6a](https://github.com/dodopayments/dodopayments-csharp/commit/f716c6a766c270a25bfff809df27b9f8ae9bc78c))


### Documentation

* **client:** document response validation ([8a7df74](https://github.com/dodopayments/dodopayments-csharp/commit/8a7df742b4a29cd0666b47def93866f1129a1414))
* **client:** improve snippet formatting ([85652c6](https://github.com/dodopayments/dodopayments-csharp/commit/85652c6e5a9b9bebbf662e47fd355b0acf8d0ede))

## 1.56.5 (2025-11-05)

Full Changelog: [v1.56.4...v1.56.5](https://github.com/dodopayments/dodopayments-csharp/compare/v1.56.4...v1.56.5)

### Features

* **client:** add response validation option ([e957c47](https://github.com/dodopayments/dodopayments-csharp/commit/e957c47f373a266473384cf28ed2b891e51dbcc6))
* **client:** add support for option modification ([fe0779d](https://github.com/dodopayments/dodopayments-csharp/commit/fe0779d19e448cf5e9692b6528730e1b66c8be2b))
* **client:** support request timeout ([aa371e2](https://github.com/dodopayments/dodopayments-csharp/commit/aa371e2dcd0fbb3d73ee3ddfcea3968b45194f53))


### Chores

* **client:** simplify field validations ([e957c47](https://github.com/dodopayments/dodopayments-csharp/commit/e957c47f373a266473384cf28ed2b891e51dbcc6))
* **internal:** extract `ClientOptions` struct ([84175d2](https://github.com/dodopayments/dodopayments-csharp/commit/84175d29efc473f90cfd6f7f5794fb5d31a76fd0))


### Documentation

* **client:** document `WithOptions` ([73b8ad4](https://github.com/dodopayments/dodopayments-csharp/commit/73b8ad484616bb79e4311d508476ea1644b51345))
* **client:** document timeout option ([0016a5e](https://github.com/dodopayments/dodopayments-csharp/commit/0016a5e4e2949b1b2c833e1a6704a1ab3d72072f))

## 1.56.4 (2025-10-31)

Full Changelog: [v1.56.3...v1.56.4](https://github.com/dodopayments/dodopayments-csharp/compare/v1.56.3...v1.56.4)

### Chores

* **internal:** full qualify some references ([3a41f8c](https://github.com/dodopayments/dodopayments-csharp/commit/3a41f8c1515eec97d411a05ebae8a48d9143f870))

## 1.56.3 (2025-10-29)

Full Changelog: [v1.56.2...v1.56.3](https://github.com/dodopayments/dodopayments-csharp/compare/v1.56.2...v1.56.3)

### Features

* **api:** updated openapi spec to v1.56.3 ([52b3c00](https://github.com/dodopayments/dodopayments-csharp/commit/52b3c0063f0c2217103417244905a435442d49cd))


### Bug Fixes

* **internal:** minor bug fixes on model instantiation and union validation ([f6abc5c](https://github.com/dodopayments/dodopayments-csharp/commit/f6abc5c7889f657ce5020ceca60645778c91ed42))

## 1.56.2 (2025-10-27)

Full Changelog: [v1.56.0...v1.56.2](https://github.com/dodopayments/dodopayments-csharp/compare/v1.56.0...v1.56.2)

### Features

* **api:** updated to openapi spec v1.56.0 ([39b3ea0](https://github.com/dodopayments/dodopayments-csharp/commit/39b3ea0cec191a5cbaef547795446f2b0764446f))

## 1.56.0 (2025-10-25)

Full Changelog: [v1.55.7...v1.56.0](https://github.com/dodopayments/dodopayments-csharp/compare/v1.55.7...v1.56.0)

### Features

* **api:** added unwrap functions for webhooks ([b1396e8](https://github.com/dodopayments/dodopayments-csharp/commit/b1396e8a57f690da8e69408938f4fee1b54396bc))

## 1.55.7 (2025-10-17)

Full Changelog: [v1.55.3...v1.55.7](https://github.com/dodopayments/dodopayments-csharp/compare/v1.55.3...v1.55.7)

### Features

* **api:** updates for openapi spec v1.55.7 ([d625c98](https://github.com/dodopayments/dodopayments-csharp/commit/d625c98a75a396396f468114c7ab96d769dfe7f3))

## 1.55.3 (2025-10-16)

Full Changelog: [v1.55.0...v1.55.3](https://github.com/dodopayments/dodopayments-csharp/compare/v1.55.0...v1.55.3)

### Features

* **api:** updated openapi spec to v1.55.0 ([9ea3e6d](https://github.com/dodopayments/dodopayments-csharp/commit/9ea3e6d650931f45bb09c04cf60f8c45c418c072))

## 1.55.0 (2025-10-08)

Full Changelog: [v1.54.0...v1.55.0](https://github.com/dodopayments/dodopayments-csharp/compare/v1.54.0...v1.55.0)

### Features

* **client:** refactor unions ([d446524](https://github.com/dodopayments/dodopayments-csharp/commit/d44652418967544a0ac12b04d46ca7f805ad6ee6))
* **internal:** add dev container ([5031f27](https://github.com/dodopayments/dodopayments-csharp/commit/5031f2786d3bbe930b66c903526e41e2e8fbc495))


### Chores

* **internal:** restructure some imports ([79c36a8](https://github.com/dodopayments/dodopayments-csharp/commit/79c36a80f5e403d22d0483847c471b147f8168f7))

## 1.54.0 (2025-10-02)

Full Changelog: [v1.53.3...v1.54.0](https://github.com/dodopayments/dodopayments-csharp/compare/v1.53.3...v1.54.0)

### Features

* **client:** refactor exceptions ([0402f73](https://github.com/dodopayments/dodopayments-csharp/commit/0402f73af868dda1fd24581a591bf1feb1e6ce38))

## 1.53.3 (2025-09-23)

Full Changelog: [v1.53.2...v1.53.3](https://github.com/dodopayments/dodopayments-csharp/compare/v1.53.2...v1.53.3)

### Bug Fixes

* **internal:** remove example csproj ([323eee8](https://github.com/dodopayments/dodopayments-csharp/commit/323eee83d197cf7d11b07fdf6a4977137324973d))


### Chores

* improve example values ([2960a13](https://github.com/dodopayments/dodopayments-csharp/commit/2960a13633b8fba259e461af2290ad9c6f10de3f))
* **internal:** codegen related update ([4c3d114](https://github.com/dodopayments/dodopayments-csharp/commit/4c3d114dc67088c5fff7c4409a1692eb6c47b7c1))

## 1.53.2 (2025-09-17)

Full Changelog: [v1.53.0...v1.53.2](https://github.com/dodopayments/dodopayments-csharp/compare/v1.53.0...v1.53.2)

### Features

* **api:** manual updates ([4d11d94](https://github.com/dodopayments/dodopayments-csharp/commit/4d11d9447487ac03e5bff0eea2cba33ddcdb7588))

## 1.53.0 (2025-09-17)

Full Changelog: [v0.0.1...v1.53.0](https://github.com/dodopayments/dodopayments-csharp/compare/v0.0.1...v1.53.0)

### Features

* **api:** manual updates ([38f315f](https://github.com/dodopayments/dodopayments-csharp/commit/38f315f7b6881d924ab87eaf12a00b684e1fcefb))


### Chores

* configure new SDK language ([4110e68](https://github.com/dodopayments/dodopayments-csharp/commit/4110e685e84001c605d09717a6d8d487cc55f32a))
* update SDK settings ([e57f897](https://github.com/dodopayments/dodopayments-csharp/commit/e57f8972652efd9667970124aee3a66929b870b5))
