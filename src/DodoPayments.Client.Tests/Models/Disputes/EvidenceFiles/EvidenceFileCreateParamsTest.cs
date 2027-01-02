using System;
using DodoPayments.Client.Models.Disputes.EvidenceFiles;

namespace DodoPayments.Client.Tests.Models.Disputes.EvidenceFiles;

public class EvidenceFileCreateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new EvidenceFileCreateParams { DisputeID = "dispute_id" };

        string expectedDisputeID = "dispute_id";

        Assert.Equal(expectedDisputeID, parameters.DisputeID);
    }

    [Fact]
    public void Url_Works()
    {
        EvidenceFileCreateParams parameters = new() { DisputeID = "dispute_id" };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://live.dodopayments.com/disputes/dispute_id/evidence-files"),
                url
            )
        );
    }

    [Fact]
    public void Url_EscapesPathParams()
    {
        EvidenceFileCreateParams parameters = new() { DisputeID = "../a b?c" };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://live.dodopayments.com/disputes/..%2Fa%20b%3Fc/evidence-files"),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new EvidenceFileCreateParams { DisputeID = "dispute_id" };

        EvidenceFileCreateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
