using System;
using System.Collections.Generic;
using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.UpsellFunnels;

namespace DodoPayments.Client.Tests.Models.UpsellFunnels;

public class UpsellFunnelListPageResponseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new UpsellFunnelListPageResponse
        {
            Items =
            [
                new()
                {
                    ID = "id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    HasDraft = true,
                    Name = "name",
                    OfferCount = 0,
                    Status = UpsellFunnelStatus.Draft,
                    Triggers =
                    [
                        new()
                        {
                            RefID = "ref_id",
                            Scope = UpsellTriggerScope.Product,
                            Name = "name",
                        },
                    ],
                    UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    LiveVersionID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                },
            ],
        };

        List<UpsellFunnelListItem> expectedItems =
        [
            new()
            {
                ID = "id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                HasDraft = true,
                Name = "name",
                OfferCount = 0,
                Status = UpsellFunnelStatus.Draft,
                Triggers =
                [
                    new()
                    {
                        RefID = "ref_id",
                        Scope = UpsellTriggerScope.Product,
                        Name = "name",
                    },
                ],
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                LiveVersionID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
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
        var model = new UpsellFunnelListPageResponse
        {
            Items =
            [
                new()
                {
                    ID = "id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    HasDraft = true,
                    Name = "name",
                    OfferCount = 0,
                    Status = UpsellFunnelStatus.Draft,
                    Triggers =
                    [
                        new()
                        {
                            RefID = "ref_id",
                            Scope = UpsellTriggerScope.Product,
                            Name = "name",
                        },
                    ],
                    UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    LiveVersionID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                },
            ],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UpsellFunnelListPageResponse>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new UpsellFunnelListPageResponse
        {
            Items =
            [
                new()
                {
                    ID = "id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    HasDraft = true,
                    Name = "name",
                    OfferCount = 0,
                    Status = UpsellFunnelStatus.Draft,
                    Triggers =
                    [
                        new()
                        {
                            RefID = "ref_id",
                            Scope = UpsellTriggerScope.Product,
                            Name = "name",
                        },
                    ],
                    UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    LiveVersionID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                },
            ],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UpsellFunnelListPageResponse>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<UpsellFunnelListItem> expectedItems =
        [
            new()
            {
                ID = "id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                HasDraft = true,
                Name = "name",
                OfferCount = 0,
                Status = UpsellFunnelStatus.Draft,
                Triggers =
                [
                    new()
                    {
                        RefID = "ref_id",
                        Scope = UpsellTriggerScope.Product,
                        Name = "name",
                    },
                ],
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                LiveVersionID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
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
        var model = new UpsellFunnelListPageResponse
        {
            Items =
            [
                new()
                {
                    ID = "id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    HasDraft = true,
                    Name = "name",
                    OfferCount = 0,
                    Status = UpsellFunnelStatus.Draft,
                    Triggers =
                    [
                        new()
                        {
                            RefID = "ref_id",
                            Scope = UpsellTriggerScope.Product,
                            Name = "name",
                        },
                    ],
                    UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    LiveVersionID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new UpsellFunnelListPageResponse
        {
            Items =
            [
                new()
                {
                    ID = "id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    HasDraft = true,
                    Name = "name",
                    OfferCount = 0,
                    Status = UpsellFunnelStatus.Draft,
                    Triggers =
                    [
                        new()
                        {
                            RefID = "ref_id",
                            Scope = UpsellTriggerScope.Product,
                            Name = "name",
                        },
                    ],
                    UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    LiveVersionID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                },
            ],
        };

        UpsellFunnelListPageResponse copied = new(model);

        Assert.Equal(model, copied);
    }
}
