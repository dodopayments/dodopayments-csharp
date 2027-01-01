using System;
using System.Collections.Generic;
using DodoPayments.Client.Models.Webhooks.Headers;

namespace DodoPayments.Client.Tests.Models.Webhooks.Headers;

public class HeaderUpdateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new HeaderUpdateParams
        {
            WebhookID = "whk_YdWqVEGKmSYKbsIyDxEab",
            Headers = new Dictionary<string, string>() { { "foo", "string" } },
        };

        string expectedWebhookID = "whk_YdWqVEGKmSYKbsIyDxEab";
        Dictionary<string, string> expectedHeaders = new() { { "foo", "string" } };

        Assert.Equal(expectedWebhookID, parameters.WebhookID);
        Assert.Equal(expectedHeaders.Count, parameters.Headers.Count);
        foreach (var item in expectedHeaders)
        {
            Assert.True(parameters.Headers.TryGetValue(item.Key, out var value));

            Assert.Equal(value, parameters.Headers[item.Key]);
        }
    }

    [Fact]
    public void Url_Works()
    {
        HeaderUpdateParams parameters = new()
        {
            WebhookID = "whk_YdWqVEGKmSYKbsIyDxEab",
            Headers = new Dictionary<string, string>() { { "foo", "string" } },
        };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://live.dodopayments.com/webhooks/whk_YdWqVEGKmSYKbsIyDxEab/headers"),
                url
            )
        );
    }

    [Fact]
    public void Url_EscapesPathParams()
    {
        HeaderUpdateParams parameters = new()
        {
            WebhookID = "../a b?c",
            Headers = new Dictionary<string, string>() { { "foo", "string" } },
        };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://live.dodopayments.com/webhooks/..%2Fa%20b%3Fc/headers"),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new HeaderUpdateParams
        {
            WebhookID = "whk_YdWqVEGKmSYKbsIyDxEab",
            Headers = new Dictionary<string, string>() { { "foo", "string" } },
        };

        HeaderUpdateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
