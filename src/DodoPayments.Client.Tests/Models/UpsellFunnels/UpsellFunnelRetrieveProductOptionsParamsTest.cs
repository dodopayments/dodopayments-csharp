using System;
using DodoPayments.Client.Models.UpsellFunnels;

namespace DodoPayments.Client.Tests.Models.UpsellFunnels;

public class UpsellFunnelRetrieveProductOptionsParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new UpsellFunnelRetrieveProductOptionsParams
        {
            UpgradeFrom = "upgrade_from",
        };

        string expectedUpgradeFrom = "upgrade_from";

        Assert.Equal(expectedUpgradeFrom, parameters.UpgradeFrom);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new UpsellFunnelRetrieveProductOptionsParams { };

        Assert.Null(parameters.UpgradeFrom);
        Assert.False(parameters.RawQueryData.ContainsKey("upgrade_from"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new UpsellFunnelRetrieveProductOptionsParams
        {
            // Null should be interpreted as omitted for these properties
            UpgradeFrom = null,
        };

        Assert.Null(parameters.UpgradeFrom);
        Assert.False(parameters.RawQueryData.ContainsKey("upgrade_from"));
    }

    [Fact]
    public void Url_Works()
    {
        UpsellFunnelRetrieveProductOptionsParams parameters = new()
        {
            UpgradeFrom = "upgrade_from",
        };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://live.dodopayments.com/upsell-funnels/product-options?upgrade_from=upgrade_from"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new UpsellFunnelRetrieveProductOptionsParams
        {
            UpgradeFrom = "upgrade_from",
        };

        UpsellFunnelRetrieveProductOptionsParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
