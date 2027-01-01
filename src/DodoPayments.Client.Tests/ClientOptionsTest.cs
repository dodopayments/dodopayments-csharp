using System;
using System.Globalization;
using System.Net.Http;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;

namespace DodoPayments.Client.Tests;

public class ClientOptionsTest
{
    [Fact]
    public void ToString_LeavesOutClientValues()
    {
        ClientOptions options = new()
        {
            MaxRetries = 7,
            BearerToken = "secret value",
            WebhookKey = "secret value",
        };

        var text = options.ToString();

        Assert.Contains("MaxRetries = 7", text);
        Assert.DoesNotContain("secret value", text);
    }

    [Fact]
    public void AuthHeaderThatCannotBeSent_ThrowsWithoutTheValue()
    {
        ClientOptions options = new() { BearerToken = "secret value\n" };

        var exception = Assert.Throws<DodoPaymentsInvalidDataException>(() =>
            ParamsBase.AddDefaultHeaders(new HttpRequestMessage(), options)
        );

        Assert.Contains("Authorization", exception.Message);
        Assert.DoesNotContain("secret value", exception.ToString());
    }

    [Fact]
    public void TimeoutHeader_DoesNotDependOnTheCulture()
    {
        var culture = CultureInfo.CurrentCulture;
        HttpRequestMessage request = new();
        try
        {
            CultureInfo.CurrentCulture = new("de-DE");
            ParamsBase.AddDefaultHeaders(
                request,
                new() { BearerToken = "value", Timeout = TimeSpan.FromSeconds(30.5) }
            );
        }
        finally
        {
            CultureInfo.CurrentCulture = culture;
        }

        Assert.Equal(["30.5"], request.Headers.GetValues("X-Stainless-Timeout"));
    }
}
