using System;
using System.Collections.Generic;
using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.Disputes.Evidences;

namespace DodoPayments.Client.Tests.Models.Disputes.Evidences;

public class EvidenceListPageResponseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new EvidenceListPageResponse
        {
            Items =
            [
                new()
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
                },
            ],
        };

        List<DisputeEvidence> expectedItems =
        [
            new()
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
            },
        ];

        Assert.Equal(expectedItems.Count, model.Items.Count);
        for (int i = 0; i < expectedItems.Count; i++)
        {
            Assert.Equal(expectedItems[i], model.Items[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new EvidenceListPageResponse
        {
            Items =
            [
                new()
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
                },
            ],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<EvidenceListPageResponse>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new EvidenceListPageResponse
        {
            Items =
            [
                new()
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
                },
            ],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<EvidenceListPageResponse>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<DisputeEvidence> expectedItems =
        [
            new()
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
            },
        ];

        Assert.Equal(expectedItems.Count, deserialized.Items.Count);
        for (int i = 0; i < expectedItems.Count; i++)
        {
            Assert.Equal(expectedItems[i], deserialized.Items[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new EvidenceListPageResponse
        {
            Items =
            [
                new()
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
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new EvidenceListPageResponse
        {
            Items =
            [
                new()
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
                },
            ],
        };

        EvidenceListPageResponse copied = new(model);

        Assert.Equal(model, copied);
    }
}
