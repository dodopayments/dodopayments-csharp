using System;
using System.Collections.Generic;
using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.Disputes.Evidences;

namespace DodoPayments.Client.Tests.Models.Disputes.Evidences;

public class DisputeEvidenceTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new DisputeEvidence
        {
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Files =
            [
                new()
                {
                    FileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    ContentType = "content_type",
                    EvidenceType = EvidenceFileType.Receipt,
                    FileName = "file_name",
                    SizeBytes = 0,
                },
            ],
            AccessLogID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            DisputeID = "dispute_id",
            EvidenceDocID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            ProductServiceDetails = "product_service_details",
            ProductType = "product_type",
            ReasonToWin = "reason_to_win",
            Remarks = "remarks",
        };

        string expectedID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        List<DisputeEvidenceFile> expectedFiles =
        [
            new()
            {
                FileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                ContentType = "content_type",
                EvidenceType = EvidenceFileType.Receipt,
                FileName = "file_name",
                SizeBytes = 0,
            },
        ];
        string expectedAccessLogID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        string expectedDisputeID = "dispute_id";
        string expectedEvidenceDocID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        string expectedProductServiceDetails = "product_service_details";
        string expectedProductType = "product_type";
        string expectedReasonToWin = "reason_to_win";
        string expectedRemarks = "remarks";

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedFiles.Count, model.Files.Count);
        for (int i = 0; i < expectedFiles.Count; i++)
        {
            Assert.Equal(expectedFiles[i], model.Files[i]);
        }
        Assert.Equal(expectedAccessLogID, model.AccessLogID);
        Assert.Equal(expectedDisputeID, model.DisputeID);
        Assert.Equal(expectedEvidenceDocID, model.EvidenceDocID);
        Assert.Equal(expectedProductServiceDetails, model.ProductServiceDetails);
        Assert.Equal(expectedProductType, model.ProductType);
        Assert.Equal(expectedReasonToWin, model.ReasonToWin);
        Assert.Equal(expectedRemarks, model.Remarks);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new DisputeEvidence
        {
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Files =
            [
                new()
                {
                    FileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    ContentType = "content_type",
                    EvidenceType = EvidenceFileType.Receipt,
                    FileName = "file_name",
                    SizeBytes = 0,
                },
            ],
            AccessLogID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            DisputeID = "dispute_id",
            EvidenceDocID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            ProductServiceDetails = "product_service_details",
            ProductType = "product_type",
            ReasonToWin = "reason_to_win",
            Remarks = "remarks",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<DisputeEvidence>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new DisputeEvidence
        {
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Files =
            [
                new()
                {
                    FileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    ContentType = "content_type",
                    EvidenceType = EvidenceFileType.Receipt,
                    FileName = "file_name",
                    SizeBytes = 0,
                },
            ],
            AccessLogID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            DisputeID = "dispute_id",
            EvidenceDocID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            ProductServiceDetails = "product_service_details",
            ProductType = "product_type",
            ReasonToWin = "reason_to_win",
            Remarks = "remarks",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<DisputeEvidence>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        List<DisputeEvidenceFile> expectedFiles =
        [
            new()
            {
                FileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                ContentType = "content_type",
                EvidenceType = EvidenceFileType.Receipt,
                FileName = "file_name",
                SizeBytes = 0,
            },
        ];
        string expectedAccessLogID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        string expectedDisputeID = "dispute_id";
        string expectedEvidenceDocID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        string expectedProductServiceDetails = "product_service_details";
        string expectedProductType = "product_type";
        string expectedReasonToWin = "reason_to_win";
        string expectedRemarks = "remarks";

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedFiles.Count, deserialized.Files.Count);
        for (int i = 0; i < expectedFiles.Count; i++)
        {
            Assert.Equal(expectedFiles[i], deserialized.Files[i]);
        }
        Assert.Equal(expectedAccessLogID, deserialized.AccessLogID);
        Assert.Equal(expectedDisputeID, deserialized.DisputeID);
        Assert.Equal(expectedEvidenceDocID, deserialized.EvidenceDocID);
        Assert.Equal(expectedProductServiceDetails, deserialized.ProductServiceDetails);
        Assert.Equal(expectedProductType, deserialized.ProductType);
        Assert.Equal(expectedReasonToWin, deserialized.ReasonToWin);
        Assert.Equal(expectedRemarks, deserialized.Remarks);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new DisputeEvidence
        {
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Files =
            [
                new()
                {
                    FileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    ContentType = "content_type",
                    EvidenceType = EvidenceFileType.Receipt,
                    FileName = "file_name",
                    SizeBytes = 0,
                },
            ],
            AccessLogID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            DisputeID = "dispute_id",
            EvidenceDocID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            ProductServiceDetails = "product_service_details",
            ProductType = "product_type",
            ReasonToWin = "reason_to_win",
            Remarks = "remarks",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new DisputeEvidence
        {
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Files =
            [
                new()
                {
                    FileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    ContentType = "content_type",
                    EvidenceType = EvidenceFileType.Receipt,
                    FileName = "file_name",
                    SizeBytes = 0,
                },
            ],
        };

        Assert.Null(model.AccessLogID);
        Assert.False(model.RawData.ContainsKey("access_log_id"));
        Assert.Null(model.DisputeID);
        Assert.False(model.RawData.ContainsKey("dispute_id"));
        Assert.Null(model.EvidenceDocID);
        Assert.False(model.RawData.ContainsKey("evidence_doc_id"));
        Assert.Null(model.ProductServiceDetails);
        Assert.False(model.RawData.ContainsKey("product_service_details"));
        Assert.Null(model.ProductType);
        Assert.False(model.RawData.ContainsKey("product_type"));
        Assert.Null(model.ReasonToWin);
        Assert.False(model.RawData.ContainsKey("reason_to_win"));
        Assert.Null(model.Remarks);
        Assert.False(model.RawData.ContainsKey("remarks"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new DisputeEvidence
        {
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Files =
            [
                new()
                {
                    FileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    ContentType = "content_type",
                    EvidenceType = EvidenceFileType.Receipt,
                    FileName = "file_name",
                    SizeBytes = 0,
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new DisputeEvidence
        {
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Files =
            [
                new()
                {
                    FileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    ContentType = "content_type",
                    EvidenceType = EvidenceFileType.Receipt,
                    FileName = "file_name",
                    SizeBytes = 0,
                },
            ],

            AccessLogID = null,
            DisputeID = null,
            EvidenceDocID = null,
            ProductServiceDetails = null,
            ProductType = null,
            ReasonToWin = null,
            Remarks = null,
        };

        Assert.Null(model.AccessLogID);
        Assert.True(model.RawData.ContainsKey("access_log_id"));
        Assert.Null(model.DisputeID);
        Assert.True(model.RawData.ContainsKey("dispute_id"));
        Assert.Null(model.EvidenceDocID);
        Assert.True(model.RawData.ContainsKey("evidence_doc_id"));
        Assert.Null(model.ProductServiceDetails);
        Assert.True(model.RawData.ContainsKey("product_service_details"));
        Assert.Null(model.ProductType);
        Assert.True(model.RawData.ContainsKey("product_type"));
        Assert.Null(model.ReasonToWin);
        Assert.True(model.RawData.ContainsKey("reason_to_win"));
        Assert.Null(model.Remarks);
        Assert.True(model.RawData.ContainsKey("remarks"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new DisputeEvidence
        {
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Files =
            [
                new()
                {
                    FileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    ContentType = "content_type",
                    EvidenceType = EvidenceFileType.Receipt,
                    FileName = "file_name",
                    SizeBytes = 0,
                },
            ],

            AccessLogID = null,
            DisputeID = null,
            EvidenceDocID = null,
            ProductServiceDetails = null,
            ProductType = null,
            ReasonToWin = null,
            Remarks = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new DisputeEvidence
        {
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Files =
            [
                new()
                {
                    FileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    ContentType = "content_type",
                    EvidenceType = EvidenceFileType.Receipt,
                    FileName = "file_name",
                    SizeBytes = 0,
                },
            ],
            AccessLogID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            DisputeID = "dispute_id",
            EvidenceDocID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            ProductServiceDetails = "product_service_details",
            ProductType = "product_type",
            ReasonToWin = "reason_to_win",
            Remarks = "remarks",
        };

        DisputeEvidence copied = new(model);

        Assert.Equal(model, copied);
    }
}
