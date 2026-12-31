using System;
using DodoPayments.Client.Models.UpsellJourneys;

namespace DodoPayments.Client.Tests.Models.UpsellJourneys;

public class UpsellJourneyRetrieveParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new UpsellJourneyRetrieveParams { ID = "id" };

        string expectedID = "id";

        Assert.Equal(expectedID, parameters.ID);
    }

    [Fact]
    public void Url_Works()
    {
        UpsellJourneyRetrieveParams parameters = new() { ID = "id" };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(new Uri("https://live.dodopayments.com/upsell-journeys/id"), url)
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new UpsellJourneyRetrieveParams { ID = "id" };

        UpsellJourneyRetrieveParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
