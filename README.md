# Dodo Payments C# API Library

The Dodo Payments C# SDK provides convenient access to the [Dodo Payments REST API](https://docs.dodopayments.com/api-reference/introduction) from applications written in C#.

The REST API documentation can be found on [docs.dodopayments.com](https://docs.dodopayments.com/api-reference/introduction).

## Installation

Install the package from [NuGet](https://www.nuget.org/packages/DodoPayments.Client):

```bash
dotnet add package DodoPayments.Client
```

## Requirements

This library requires .NET Standard 2.0 or later.

The samples in this README use C# 12, the default of .NET 8. Projects for .NET Framework and .NET Standard use C# 7.3 by default, which cannot set the options of the client or the properties of the parameters. In these projects, set C# 9 or later in the project file:

```xml
<LangVersion>12</LangVersion>
```

## Usage

```csharp
using System;
using DodoPayments.Client;
using DodoPayments.Client.Models.CheckoutSessions;

DodoPaymentsClient client = new();

CheckoutSessionCreateParams parameters = new()
{
    ProductCart =
    [
        new()
        {
            ProductID = "pdt_example",
            Quantity = 1,
        },
    ],
};

var checkoutSessionResponse = await client.CheckoutSessions.Create(parameters);

Console.WriteLine(checkoutSessionResponse);
```

## Client configuration

Configure the client using environment variables:

```csharp
using DodoPayments.Client;

// Configured using the DODO_PAYMENTS_API_KEY, DODO_PAYMENTS_WEBHOOK_KEY and DODO_PAYMENTS_BASE_URL environment variables
DodoPaymentsClient client = new();
```

Or manually:

```csharp
using DodoPayments.Client;

DodoPaymentsClient client = new() { BearerToken = "My Bearer Token" };
```

Or using a combination of the two approaches.

See this table for the available options:

| Property      | Environment variable        | Required | Default value                     |
| ------------- | --------------------------- | -------- | --------------------------------- |
| `BearerToken` | `DODO_PAYMENTS_API_KEY`     | true     | -                                 |
| `WebhookKey`  | `DODO_PAYMENTS_WEBHOOK_KEY` | false    | -                                 |
| `BaseUrl`     | `DODO_PAYMENTS_BASE_URL`    | true     | `"https://live.dodopayments.com"` |

### Modifying configuration

To temporarily use a modified client configuration, while reusing the same connection and thread pools, call `WithOptions` on any client or service:

```csharp
using System;

var checkoutSessionResponse = await client
    .WithOptions(options =>
        options with
        {
            BaseUrl = "https://example.com",
            Timeout = TimeSpan.FromSeconds(42),
        }
    )
    .CheckoutSessions.Create(parameters);

Console.WriteLine(checkoutSessionResponse);
```

Using a [`with` expression](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/with-expression) makes it easy to construct the modified options.

The `WithOptions` method does not affect the original client or service.

## Workload identity

Instead of an API key, the client can use a JWT from your CI or cloud platform. The client exchanges the JWT for a short-lived access token and keeps the access token in a cache:

```csharp
using DodoPayments.Client;
using DodoPayments.Client.Core;

DodoPaymentsClient client = new()
{
    BaseUrl = EnvironmentUrl.TestMode,
    WorkloadIdentity = new()
    {
        IdentityProviderID = "wip_...",
        Provider = WorkloadIdentityProviders.GitHubActions(),
    },
};
```

- `IdentityProviderID` defaults to the `DODO_PAYMENTS_IDENTITY_PROVIDER_ID` environment variable.
- `Provider` defaults to `WorkloadIdentityProviders.Auto()`. Other providers are `GitLab()`, `TerraformCloud()`, `Gcp()`, `Vercel()`, `Kubernetes()`, `File()`, `Aws(getToken)` and `Static(token)`. A provider can also be your own `SubjectTokenProvider` function.
- `Vercel()` reads `VERCEL_OIDC_TOKEN_FILE` or `VERCEL_OIDC_TOKEN`. It exchanges that token at Vercel for a token with the Dodo Payments audience. The Dodo Payments API accepts only that audience. `Vercel(audience)` uses the audience that you supply.
- If `BearerToken`, `WorkloadIdentity` and `DODO_PAYMENTS_API_KEY` are not set, and `DODO_PAYMENTS_IDENTITY_PROVIDER_ID` is set, the client uses `WorkloadIdentityProviders.Auto()`.
- You cannot set `BearerToken` and `WorkloadIdentity` together.

The client gets a new access token when 5 minutes or less remain. If the API returns 401, the client gets a new access token and sends the request again one time.

To revoke the cached access token:

```csharp
await client.RevokeWorkloadIdentityToken();
```

## Requests and responses

To send a request to the Dodo Payments API, build an instance of some `Params` class and pass it to the corresponding client method. When the response is received, it will be deserialized into an instance of a C# class.

For example, `client.CheckoutSessions.Create` should be called with an instance of `CheckoutSessionCreateParams`, and it will return an instance of `Task<CheckoutSessionResponse>`.

## Binary responses

The SDK defines methods that return binary responses, which are used for API responses that shouldn't necessarily be parsed, like non-JSON data.

These methods return `HttpResponse`:

```csharp
using System;
using DodoPayments.Client.Models.Invoices;
using DodoPayments.Client.Models.Misc;

InvoicePreviewParams parameters = new()
{
    CollectionMethod = InvoiceCollectionMethod.AutoCharge,
    Currency = Currency.Aed,
    CustomerID = "customer_id",
    Items =
    [
        new InvoicePreviewParamsItemCustomItem()
        {
            Description = "description",
            TaxCategory = TaxCategory.DigitalProducts,
            UnitAmount = 0,
            Quantity = 0,
        },
    ],
};

var response = await client.Invoices.Preview(parameters);

Console.WriteLine(response);
```

To save the response content to a file, or any [`Stream`](https://learn.microsoft.com/en-us/dotnet/api/system.io.stream?view=net-9.0), use the [`CopyToAsync`](<https://learn.microsoft.com/en-us/dotnet/api/system.io.stream.copytoasync?view=net-9.0#system-io-stream-copytoasync(system-io-stream)>) method:

```csharp
using System.IO;

using var response = await client.Invoices.Preview(parameters);
using var contentStream = await response.ReadAsStream();
using var fileStream = File.Open(path, FileMode.OpenOrCreate);
await contentStream.CopyToAsync(fileStream); // Or any other Stream
```

## Raw responses

The SDK defines methods that deserialize responses into instances of C# classes. However, these methods don't provide access to the response headers, status code, or the raw response body.

To access this data, prefix any HTTP method call on a client or service with `WithRawResponse`:

```csharp
var response = await client.WithRawResponse.CheckoutSessions.Create(parameters);
var statusCode = response.StatusCode;
var headers = response.Headers;
```

The raw `HttpResponseMessage` can also be accessed through the `RawMessage` property.

For non-streaming responses, you can deserialize the response into an instance of a C# class if needed:

```csharp
using System;
using DodoPayments.Client.Models.CheckoutSessions;

var response = await client.WithRawResponse.CheckoutSessions.Create(parameters);
CheckoutSessionResponse deserialized = await response.Deserialize();
Console.WriteLine(deserialized);
```

## Webhooks

To verify a webhook and read its event, call `client.Webhooks.Unwrap` with the body and the headers of the request. It uses the `WebhookKey` of the client, unless you give the key to the call. For example, with ASP.NET Core:

```csharp
using System;
using System.IO;
using DodoPayments.Client.Exceptions;
using DodoPayments.Client.Models.Webhooks;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

app.MapPost("/webhooks", async (HttpRequest request) =>
{
    using StreamReader reader = new(request.Body);
    var body = await reader.ReadToEndAsync();

    try
    {
        var webhookEvent = client.Webhooks.Unwrap(body, request.Headers);
        if (webhookEvent.Value is AbandonedCheckoutDetectedWebhookEvent value)
        {
            Console.WriteLine(value);
        }
        return Results.Ok();
    }
    catch (DodoPaymentsWebhookException)
    {
        return Results.BadRequest();
    }
});
```

The method throws `DodoPaymentsWebhookException` when the signature is not valid, when its time is more than 5 minutes from now, and when a header or the key is missing.

An event whose type this version of the SDK does not know has no `Value`. Its JSON is in `Json`.

`client.Webhooks.UnsafeUnwrap` reads an event and does not verify the signature. Use it only for a body that you already trust.

## Error handling

The SDK throws custom unchecked exception types:

- `DodoPaymentsApiException`: Base class for API errors. See this table for which exception subclass is thrown for each HTTP status code:

| Status | Exception                                   |
| ------ | ------------------------------------------- |
| 400    | `DodoPaymentsBadRequestException`           |
| 401    | `DodoPaymentsUnauthorizedException`         |
| 403    | `DodoPaymentsForbiddenException`            |
| 404    | `DodoPaymentsNotFoundException`             |
| 422    | `DodoPaymentsUnprocessableEntityException`  |
| 429    | `DodoPaymentsRateLimitException`            |
| 5xx    | `DodoPayments5xxException`                  |
| others | `DodoPaymentsUnexpectedStatusCodeException` |

Additionally, all 4xx errors inherit from `DodoPayments4xxException`.

`Code` of `DodoPaymentsApiException` is the [error code](https://docs.dodopayments.com/api-reference/error-codes) of the response, if it has one. For example, a plan change fails with `PREVIOUS_PAYMENT_PENDING` while the payment of the previous plan change is not complete:

```csharp
using System;
using DodoPayments.Client.Exceptions;
using DodoPayments.Client.Models.Subscriptions;

SubscriptionChangePlanParams parameters = new()
{
    SubscriptionID = "sub_example",
    ProductID = "pdt_example",
    ProrationBillingMode = ProrationBillingMode.ProratedImmediately,
    Quantity = 1,
};

try
{
    await client.Subscriptions.ChangePlan(parameters);
}
catch (DodoPaymentsApiException e) when (e.Code == "PREVIOUS_PAYMENT_PENDING")
{
    Console.WriteLine("The payment of the previous plan change is not complete. Try again later.");
}
```

- `DodoPaymentsIOException`: I/O networking errors and timeouts.

- `DodoPaymentsWebhookException`: A webhook that could not be verified.

- `DodoPaymentsInvalidDataException`: Failure to interpret successfully parsed data. For example, when accessing a property that's supposed to be required, but the API unexpectedly omitted it from the response.

- `DodoPaymentsException`: Base class for all exceptions.

## Pagination

The SDK defines methods that return a paginated lists of results. It provides convenient ways to access the results either one page at a time or item-by-item across all pages.

### Auto-pagination

To iterate through all results across all pages, use the `Paginate` method, which automatically fetches more pages as needed. The method returns an [`IAsyncEnumerable`](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.iasyncenumerable-1):

```csharp
using System;
using DodoPayments.Client;

DodoPaymentsClient client = new();

var page = await client.Payments.List(parameters);
await foreach (var item in page.Paginate())
{
    Console.WriteLine(item);
}
```

### Manual pagination

To access individual page items and manually request the next page, use the `Items` property, and `HasNext` and `Next` methods:

```csharp
using System;

var page = await client.Payments.List();
while (true)
{
    foreach (var item in page.Items)
    {
        Console.WriteLine(item);
    }
    if (!page.HasNext())
    {
        break;
    }
    page = await page.Next();
}
```

## Network options

### Retries

The SDK automatically retries 2 times by default, with a short exponential backoff between requests.

Only the following error types are retried:

- Connection errors (for example, due to a network connectivity problem)
- 408 Request Timeout
- 409 Conflict
- 429 Rate Limit
- 5xx Internal

The API may also explicitly instruct the SDK to retry or not retry a request.

To set a custom number of retries, configure the client using the `MaxRetries` method:

```csharp
using DodoPayments.Client;

DodoPaymentsClient client = new() { MaxRetries = 3 };
```

Or configure a single method call using [`WithOptions`](#modifying-configuration):

```csharp
using System;

var checkoutSessionResponse = await client
    .WithOptions(options =>
        options with { MaxRetries = 3 }
    )
    .CheckoutSessions.Create(parameters);

Console.WriteLine(checkoutSessionResponse);
```

### Timeouts

Requests time out after 1 minute by default.

To set a custom timeout, configure the client using the `Timeout` option:

```csharp
using System;
using DodoPayments.Client;

DodoPaymentsClient client = new() { Timeout = TimeSpan.FromSeconds(42) };
```

Or configure a single method call using [`WithOptions`](#modifying-configuration):

```csharp
using System;

var checkoutSessionResponse = await client
    .WithOptions(options =>
        options with { Timeout = TimeSpan.FromSeconds(42) }
    )
    .CheckoutSessions.Create(parameters);

Console.WriteLine(checkoutSessionResponse);
```

### Proxies

To route requests through a proxy, configure your client with a custom [`HttpClient`](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient?view=net-10.0):

```csharp
using System.Net;
using System.Net.Http;
using DodoPayments.Client;

var httpClient = new HttpClient
(
    new HttpClientHandler
    {
        Proxy = new WebProxy("https://example.com:8080")
    }
);

DodoPaymentsClient client = new() { HttpClient = httpClient };
```

### Environments

The SDK sends requests to the live_mode environment by default. To send requests to a different environment, configure the client like so:

```csharp
using DodoPayments.Client;
using DodoPayments.Client.Core;

DodoPaymentsClient client = new() { BaseUrl = EnvironmentUrl.TestMode };
```

## Undocumented API functionality

The SDK is typed for convenient usage of the documented API. However, it also supports working with undocumented or not yet supported parts of the API.

### Parameters

To set undocumented parameters, a constructor exists that accepts dictionaries for additional header, query, and body values. If the method type doesn't support request bodies (e.g. `GET` requests), the constructor will only accept a header and query dictionary.

```csharp
using System.Collections.Generic;
using System.Text.Json;
using DodoPayments.Client.Models.CheckoutSessions;

CheckoutSessionCreateParams parameters = new
(
    rawHeaderData: new Dictionary<string, JsonElement>()
    {
        { "Custom-Header", JsonSerializer.SerializeToElement(42) }
    },

    rawQueryData: new Dictionary<string, JsonElement>()
    {
        { "custom_query_param", JsonSerializer.SerializeToElement(42) }
    },

    rawBodyData: new Dictionary<string, JsonElement>()
    {
        { "custom_body_param", JsonSerializer.SerializeToElement(42) }
    }
)
{
    // Documented properties can still be added here.
    // In case of conflict, these parameters take precedence over the custom parameters.
    ProductCart =
    [
        new()
        {
            ProductID = "pdt_example",
            Quantity = 1,
        },
    ],
    Confirm = true,
};
```

The raw parameters can also be accessed through the `RawHeaderData`, `RawQueryData`, and `RawBodyData` (if available) properties.

This can also be used to set a documented parameter to an undocumented or not yet supported _value_, as long as the parameter is optional. If the parameter is required, omitting its `init` property will result in a compile-time error. To work around this, the `FromRawUnchecked` method can be used:

```csharp
using System.Collections.Generic;
using System.Text.Json;
using DodoPayments.Client.Models.CheckoutSessions;

var parameters = CheckoutSessionCreateParams.FromRawUnchecked
(

    rawHeaderData: new Dictionary<string, JsonElement>(),
    rawQueryData: new Dictionary<string, JsonElement>(),
    rawBodyData: new Dictionary<string, JsonElement>
    {
        {
            "product_cart",
            JsonSerializer.SerializeToElement("custom value")
        }
    }
);
```

### Nested Parameters

Undocumented properties, or undocumented values of documented properties, on nested parameters can be set similarly, using a dictionary in the constructor of the nested parameter.

```csharp
using System.Collections.Generic;
using System.Text.Json;
using DodoPayments.Client.Models.CheckoutSessions;
using DodoPayments.Client.Models.Misc;

CheckoutSessionCreateParams parameters = new()
{
    ProductCart =
    [
        new()
        {
            ProductID = "pdt_example",
            Quantity = 1,
        },
    ],
    BillingAddress = new
    (
        new Dictionary<string, JsonElement>
        {
            { "custom_nested_param", JsonSerializer.SerializeToElement(42) }
        }
    )
    {
        Country = CountryCode.Af
    },
};
```

Required properties on the nested parameter can also be changed or omitted using the `FromRawUnchecked` method:

```csharp
using System.Collections.Generic;
using System.Text.Json;
using DodoPayments.Client.Models.CheckoutSessions;

CheckoutSessionCreateParams parameters = new()
{
    ProductCart =
    [
        new()
        {
            ProductID = "pdt_example",
            Quantity = 1,
        },
    ],
    BillingAddress = CheckoutSessionBillingAddress.FromRawUnchecked
    (
        new Dictionary<string, JsonElement>
        {
            { "required_property", JsonSerializer.SerializeToElement("custom value") }
        }
    ),
};
```

### Response properties

To access undocumented response properties, the `RawData` property can be used:

```csharp
using System.Text.Json;

var response = await client.CheckoutSessions.Create(parameters);
if (response.RawData.TryGetValue("my_custom_key", out JsonElement value))
{
    // Do something with `value`
}
```

`RawData` is an `IReadOnlyDictionary<string, JsonElement>`. It holds the full data received from the API server.

### Response validation

In rare cases, the API may return a response that doesn't match the expected type. For example, the SDK may expect a property to contain a `string`, but the API could return something else.

By default, the SDK will not throw an exception in this case. It will throw `DodoPaymentsInvalidDataException` only if you directly access the property.

If you would prefer to check that the response is completely well-typed upfront, then either call `Validate`:

```csharp
var checkoutSessionResponse = await client.CheckoutSessions.Create(parameters);
checkoutSessionResponse.Validate();
```

Or configure the client using the `ResponseValidation` option:

```csharp
using DodoPayments.Client;

DodoPaymentsClient client = new() { ResponseValidation = true };
```

Or configure a single method call using [`WithOptions`](#modifying-configuration):

```csharp
using System;

var checkoutSessionResponse = await client
    .WithOptions(options =>
        options with { ResponseValidation = true }
    )
    .CheckoutSessions.Create(parameters);

Console.WriteLine(checkoutSessionResponse);
```

## Semantic versioning

This package generally follows [SemVer](https://semver.org/spec/v2.0.0.html) conventions, though certain backwards-incompatible changes may be released as minor versions:

1. Changes to library internals which are technically public but not intended or documented for external use. _(Please open a GitHub issue to let us know if you are relying on such internals.)_
2. Changes that we do not expect to impact the vast majority of users in practice.

We take backwards-compatibility seriously and work hard to ensure you can rely on a smooth upgrade experience.

We are keen for your feedback; please open an [issue](https://www.github.com/dodopayments/dodopayments-csharp/issues) with questions, bugs, or suggestions.
