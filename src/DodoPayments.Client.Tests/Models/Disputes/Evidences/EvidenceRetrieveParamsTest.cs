using System;
using DodoPayments.Client.Models.Disputes.Evidences;

namespace DodoPayments.Client.Tests.Models.Disputes.Evidences;

public class EvidenceRetrieveParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new EvidenceRetrieveParams
        {
            DisputeID = "dispute_id",
            EvidenceID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        string expectedDisputeID = "dispute_id";
        string expectedEvidenceID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";

        Assert.Equal(expectedDisputeID, parameters.DisputeID);
        Assert.Equal(expectedEvidenceID, parameters.EvidenceID);
    }

    [Fact]
    public void Url_Works()
    {
        EvidenceRetrieveParams parameters = new()
        {
            DisputeID = "dispute_id",
            EvidenceID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://live.dodopayments.com/disputes/dispute_id/evidences/182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e"
                ),
                url
            )
        );
    }

    [Fact]
    public void Url_EscapesPathParams()
    {
        EvidenceRetrieveParams parameters = new()
        {
            DisputeID = "../a b?c",
            EvidenceID = "../a b?c",
        };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://live.dodopayments.com/disputes/..%2Fa%20b%3Fc/evidences/..%2Fa%20b%3Fc"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new EvidenceRetrieveParams
        {
            DisputeID = "dispute_id",
            EvidenceID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        EvidenceRetrieveParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
