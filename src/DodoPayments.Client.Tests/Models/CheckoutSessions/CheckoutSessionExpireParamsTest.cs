using System;
using DodoPayments.Client.Models.CheckoutSessions;

namespace DodoPayments.Client.Tests.Models.CheckoutSessions;

public class CheckoutSessionExpireParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new CheckoutSessionExpireParams { ID = "cks_n010SZaY4NXc7F1ck3Tq1" };

        string expectedID = "cks_n010SZaY4NXc7F1ck3Tq1";

        Assert.Equal(expectedID, parameters.ID);
    }

    [Fact]
    public void Url_Works()
    {
        CheckoutSessionExpireParams parameters = new() { ID = "cks_n010SZaY4NXc7F1ck3Tq1" };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://live.dodopayments.com/checkouts/cks_n010SZaY4NXc7F1ck3Tq1/expire"),
                url
            )
        );
    }

    [Fact]
    public void Url_EscapesPathParams()
    {
        CheckoutSessionExpireParams parameters = new() { ID = "../a b?c" };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://live.dodopayments.com/checkouts/..%2Fa%20b%3Fc/expire"),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new CheckoutSessionExpireParams { ID = "cks_n010SZaY4NXc7F1ck3Tq1" };

        CheckoutSessionExpireParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
