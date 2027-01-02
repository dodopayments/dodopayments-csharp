using System;
using System.Collections.Generic;
using DodoPayments.Client.Models.Disputes;
using DodoPayments.Client.Models.Disputes.Evidences;

namespace DodoPayments.Client.Tests.Models.Disputes;

public class DisputeChallengeParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new DisputeChallengeParams
        {
            DisputeID = "dispute_id",
            Files =
            [
                new()
                {
                    FileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    FileName = "file_name",
                    EvidenceType = EvidenceFileType.Receipt,
                },
            ],
            ProductServiceDetails = "product_service_details",
            ProductType = "product_type",
            ReasonToWin = "reason_to_win",
            Remarks = "remarks",
        };

        string expectedDisputeID = "dispute_id";
        List<EvidenceFileInput> expectedFiles =
        [
            new()
            {
                FileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                FileName = "file_name",
                EvidenceType = EvidenceFileType.Receipt,
            },
        ];
        string expectedProductServiceDetails = "product_service_details";
        string expectedProductType = "product_type";
        string expectedReasonToWin = "reason_to_win";
        string expectedRemarks = "remarks";

        Assert.Equal(expectedDisputeID, parameters.DisputeID);
        Assert.NotNull(parameters.Files);
        Assert.Equal(expectedFiles.Count, parameters.Files.Count);
        for (int i = 0; i < expectedFiles.Count; i++)
        {
            Assert.Equal(expectedFiles[i], parameters.Files[i]);
        }
        Assert.Equal(expectedProductServiceDetails, parameters.ProductServiceDetails);
        Assert.Equal(expectedProductType, parameters.ProductType);
        Assert.Equal(expectedReasonToWin, parameters.ReasonToWin);
        Assert.Equal(expectedRemarks, parameters.Remarks);
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new DisputeChallengeParams { DisputeID = "dispute_id" };

        Assert.Null(parameters.Files);
        Assert.False(parameters.RawBodyData.ContainsKey("files"));
        Assert.Null(parameters.ProductServiceDetails);
        Assert.False(parameters.RawBodyData.ContainsKey("product_service_details"));
        Assert.Null(parameters.ProductType);
        Assert.False(parameters.RawBodyData.ContainsKey("product_type"));
        Assert.Null(parameters.ReasonToWin);
        Assert.False(parameters.RawBodyData.ContainsKey("reason_to_win"));
        Assert.Null(parameters.Remarks);
        Assert.False(parameters.RawBodyData.ContainsKey("remarks"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new DisputeChallengeParams
        {
            DisputeID = "dispute_id",

            Files = null,
            ProductServiceDetails = null,
            ProductType = null,
            ReasonToWin = null,
            Remarks = null,
        };

        Assert.Null(parameters.Files);
        Assert.True(parameters.RawBodyData.ContainsKey("files"));
        Assert.Null(parameters.ProductServiceDetails);
        Assert.True(parameters.RawBodyData.ContainsKey("product_service_details"));
        Assert.Null(parameters.ProductType);
        Assert.True(parameters.RawBodyData.ContainsKey("product_type"));
        Assert.Null(parameters.ReasonToWin);
        Assert.True(parameters.RawBodyData.ContainsKey("reason_to_win"));
        Assert.Null(parameters.Remarks);
        Assert.True(parameters.RawBodyData.ContainsKey("remarks"));
    }

    [Fact]
    public void Url_Works()
    {
        DisputeChallengeParams parameters = new() { DisputeID = "dispute_id" };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://live.dodopayments.com/disputes/dispute_id/challenge"),
                url
            )
        );
    }

    [Fact]
    public void Url_EscapesPathParams()
    {
        DisputeChallengeParams parameters = new() { DisputeID = "../a b?c" };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://live.dodopayments.com/disputes/..%2Fa%20b%3Fc/challenge"),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new DisputeChallengeParams
        {
            DisputeID = "dispute_id",
            Files =
            [
                new()
                {
                    FileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    FileName = "file_name",
                    EvidenceType = EvidenceFileType.Receipt,
                },
            ],
            ProductServiceDetails = "product_service_details",
            ProductType = "product_type",
            ReasonToWin = "reason_to_win",
            Remarks = "remarks",
        };

        DisputeChallengeParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
