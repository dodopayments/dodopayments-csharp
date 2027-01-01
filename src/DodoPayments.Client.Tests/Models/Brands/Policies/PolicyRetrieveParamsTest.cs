using System;
using DodoPayments.Client.Models.Brands.Policies;

namespace DodoPayments.Client.Tests.Models.Brands.Policies;

public class PolicyRetrieveParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new PolicyRetrieveParams { ID = "brnd_8dFiAW42v28JzhlVSocjq" };

        string expectedID = "brnd_8dFiAW42v28JzhlVSocjq";

        Assert.Equal(expectedID, parameters.ID);
    }

    [Fact]
    public void Url_Works()
    {
        PolicyRetrieveParams parameters = new() { ID = "brnd_8dFiAW42v28JzhlVSocjq" };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://live.dodopayments.com/brands/brnd_8dFiAW42v28JzhlVSocjq/policies"),
                url
            )
        );
    }

    [Fact]
    public void Url_EscapesPathParams()
    {
        PolicyRetrieveParams parameters = new() { ID = "../a b?c" };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://live.dodopayments.com/brands/..%2Fa%20b%3Fc/policies"),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new PolicyRetrieveParams { ID = "brnd_8dFiAW42v28JzhlVSocjq" };

        PolicyRetrieveParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
