using System;
using DodoPayments.Client.Models.Addons;

namespace DodoPayments.Client.Tests.Models.Addons;

public class AddonDeleteParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new AddonDeleteParams { ID = "adn_NX1zdqW4Hbivsqz8vI9dc" };

        string expectedID = "adn_NX1zdqW4Hbivsqz8vI9dc";

        Assert.Equal(expectedID, parameters.ID);
    }

    [Fact]
    public void Url_Works()
    {
        AddonDeleteParams parameters = new() { ID = "adn_NX1zdqW4Hbivsqz8vI9dc" };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://live.dodopayments.com/addons/adn_NX1zdqW4Hbivsqz8vI9dc"),
                url
            )
        );
    }

    [Fact]
    public void Url_EscapesPathParams()
    {
        AddonDeleteParams parameters = new() { ID = "../a b?c" };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(new Uri("https://live.dodopayments.com/addons/..%2Fa%20b%3Fc"), url)
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new AddonDeleteParams { ID = "adn_NX1zdqW4Hbivsqz8vI9dc" };

        AddonDeleteParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
