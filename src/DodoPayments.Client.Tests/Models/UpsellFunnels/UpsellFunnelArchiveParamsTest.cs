using System;
using DodoPayments.Client.Models.UpsellFunnels;

namespace DodoPayments.Client.Tests.Models.UpsellFunnels;

public class UpsellFunnelArchiveParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new UpsellFunnelArchiveParams { ID = "id" };

        string expectedID = "id";

        Assert.Equal(expectedID, parameters.ID);
    }

    [Fact]
    public void Url_Works()
    {
        UpsellFunnelArchiveParams parameters = new() { ID = "id" };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://live.dodopayments.com/upsell-funnels/id/archive"),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new UpsellFunnelArchiveParams { ID = "id" };

        UpsellFunnelArchiveParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
