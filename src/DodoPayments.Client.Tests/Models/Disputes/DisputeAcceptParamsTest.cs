using System;
using DodoPayments.Client.Models.Disputes;

namespace DodoPayments.Client.Tests.Models.Disputes;

public class DisputeAcceptParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new DisputeAcceptParams { DisputeID = "dispute_id" };

        string expectedDisputeID = "dispute_id";

        Assert.Equal(expectedDisputeID, parameters.DisputeID);
    }

    [Fact]
    public void Url_Works()
    {
        DisputeAcceptParams parameters = new() { DisputeID = "dispute_id" };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://live.dodopayments.com/disputes/dispute_id/accept"),
                url
            )
        );
    }

    [Fact]
    public void Url_EscapesPathParams()
    {
        DisputeAcceptParams parameters = new() { DisputeID = "../a b?c" };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://live.dodopayments.com/disputes/..%2Fa%20b%3Fc/accept"),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new DisputeAcceptParams { DisputeID = "dispute_id" };

        DisputeAcceptParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
