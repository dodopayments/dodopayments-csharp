using System;
using DodoPayments.Client.Models.Disputes.Evidences;

namespace DodoPayments.Client.Tests.Models.Disputes.Evidences;

public class EvidenceListParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new EvidenceListParams
        {
            DisputeID = "dispute_id",
            PageNumber = 0,
            PageSize = 0,
        };

        string expectedDisputeID = "dispute_id";
        int expectedPageNumber = 0;
        int expectedPageSize = 0;

        Assert.Equal(expectedDisputeID, parameters.DisputeID);
        Assert.Equal(expectedPageNumber, parameters.PageNumber);
        Assert.Equal(expectedPageSize, parameters.PageSize);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new EvidenceListParams { DisputeID = "dispute_id" };

        Assert.Null(parameters.PageNumber);
        Assert.False(parameters.RawQueryData.ContainsKey("page_number"));
        Assert.Null(parameters.PageSize);
        Assert.False(parameters.RawQueryData.ContainsKey("page_size"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new EvidenceListParams
        {
            DisputeID = "dispute_id",

            // Null should be interpreted as omitted for these properties
            PageNumber = null,
            PageSize = null,
        };

        Assert.Null(parameters.PageNumber);
        Assert.False(parameters.RawQueryData.ContainsKey("page_number"));
        Assert.Null(parameters.PageSize);
        Assert.False(parameters.RawQueryData.ContainsKey("page_size"));
    }

    [Fact]
    public void Url_Works()
    {
        EvidenceListParams parameters = new()
        {
            DisputeID = "dispute_id",
            PageNumber = 0,
            PageSize = 0,
        };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://live.dodopayments.com/disputes/dispute_id/evidences?page_number=0&page_size=0"
                ),
                url
            )
        );
    }

    [Fact]
    public void Url_EscapesPathParams()
    {
        EvidenceListParams parameters = new()
        {
            DisputeID = "../a b?c",
            PageNumber = 0,
            PageSize = 0,
        };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://live.dodopayments.com/disputes/..%2Fa%20b%3Fc/evidences?page_number=0&page_size=0"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new EvidenceListParams
        {
            DisputeID = "dispute_id",
            PageNumber = 0,
            PageSize = 0,
        };

        EvidenceListParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
