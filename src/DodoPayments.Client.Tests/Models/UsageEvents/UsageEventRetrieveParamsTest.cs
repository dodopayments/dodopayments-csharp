using System;
using DodoPayments.Client.Models.UsageEvents;

namespace DodoPayments.Client.Tests.Models.UsageEvents;

public class UsageEventRetrieveParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new UsageEventRetrieveParams { EventID = "event_id" };

        string expectedEventID = "event_id";

        Assert.Equal(expectedEventID, parameters.EventID);
    }

    [Fact]
    public void Url_Works()
    {
        UsageEventRetrieveParams parameters = new() { EventID = "event_id" };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(new Uri("https://live.dodopayments.com/events/event_id"), url)
        );
    }

    [Fact]
    public void Url_EscapesPathParams()
    {
        UsageEventRetrieveParams parameters = new() { EventID = "../a b?c" };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(new Uri("https://live.dodopayments.com/events/..%2Fa%20b%3Fc"), url)
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new UsageEventRetrieveParams { EventID = "event_id" };

        UsageEventRetrieveParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
