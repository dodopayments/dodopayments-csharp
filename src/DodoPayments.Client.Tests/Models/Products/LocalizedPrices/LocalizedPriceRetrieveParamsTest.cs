using System;
using DodoPayments.Client.Models.Products.LocalizedPrices;

namespace DodoPayments.Client.Tests.Models.Products.LocalizedPrices;

public class LocalizedPriceRetrieveParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new LocalizedPriceRetrieveParams
        {
            ProductID = "pdt_R8AWMPiV8RyJElcCKvAID",
            ID = "lcp_3aOOT7ebrzBOV41yL2V6s",
        };

        string expectedProductID = "pdt_R8AWMPiV8RyJElcCKvAID";
        string expectedID = "lcp_3aOOT7ebrzBOV41yL2V6s";

        Assert.Equal(expectedProductID, parameters.ProductID);
        Assert.Equal(expectedID, parameters.ID);
    }

    [Fact]
    public void Url_Works()
    {
        LocalizedPriceRetrieveParams parameters = new()
        {
            ProductID = "pdt_R8AWMPiV8RyJElcCKvAID",
            ID = "lcp_3aOOT7ebrzBOV41yL2V6s",
        };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://live.dodopayments.com/products/pdt_R8AWMPiV8RyJElcCKvAID/localized-prices/lcp_3aOOT7ebrzBOV41yL2V6s"
                ),
                url
            )
        );
    }

    [Fact]
    public void Url_EscapesPathParams()
    {
        LocalizedPriceRetrieveParams parameters = new() { ProductID = "../a b?c", ID = "../a b?c" };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://live.dodopayments.com/products/..%2Fa%20b%3Fc/localized-prices/..%2Fa%20b%3Fc"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new LocalizedPriceRetrieveParams
        {
            ProductID = "pdt_R8AWMPiV8RyJElcCKvAID",
            ID = "lcp_3aOOT7ebrzBOV41yL2V6s",
        };

        LocalizedPriceRetrieveParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
