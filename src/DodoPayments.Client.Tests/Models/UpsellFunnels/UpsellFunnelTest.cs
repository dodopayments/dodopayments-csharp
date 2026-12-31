using System;
using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.UpsellFunnels;

namespace DodoPayments.Client.Tests.Models.UpsellFunnels;

public class UpsellFunnelTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new UpsellFunnel
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Name = "name",
            Status = UpsellFunnelStatus.Draft,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Draft = new()
            {
                ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                Offers =
                [
                    new()
                    {
                        ID = "id",
                        Addons =
                        [
                            new()
                            {
                                AddonID = "addon_id",
                                DefaultQuantity = 0,
                                MaxQuantity = 0,
                            },
                        ],
                        Kind = UpsellOfferKind.Purchase,
                        ProductID = "product_id",
                        Accepted = "accepted",
                        Condition = new OneClickAvailable(
                            JsonSerializer.Deserialize<JsonElement>("{}")
                        ),
                        Declined = "declined",
                        DiscountID = "discount_id",
                        Headline = "headline",
                        TimerSeconds = 0,
                    },
                ],
                Triggers = [new() { RefID = "ref_id", Scope = UpsellTriggerScope.Product }],
                VersionNo = 0,
                FirstOffer = "first_offer",
                PublishedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            LiveVersion = new()
            {
                ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                Offers =
                [
                    new()
                    {
                        ID = "id",
                        Addons =
                        [
                            new()
                            {
                                AddonID = "addon_id",
                                DefaultQuantity = 0,
                                MaxQuantity = 0,
                            },
                        ],
                        Kind = UpsellOfferKind.Purchase,
                        ProductID = "product_id",
                        Accepted = "accepted",
                        Condition = new OneClickAvailable(
                            JsonSerializer.Deserialize<JsonElement>("{}")
                        ),
                        Declined = "declined",
                        DiscountID = "discount_id",
                        Headline = "headline",
                        TimerSeconds = 0,
                    },
                ],
                Triggers = [new() { RefID = "ref_id", Scope = UpsellTriggerScope.Product }],
                VersionNo = 0,
                FirstOffer = "first_offer",
                PublishedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
        };

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedName = "name";
        ApiEnum<string, UpsellFunnelStatus> expectedStatus = UpsellFunnelStatus.Draft;
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        UpsellFunnelVersion expectedDraft = new()
        {
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Offers =
            [
                new()
                {
                    ID = "id",
                    Addons =
                    [
                        new()
                        {
                            AddonID = "addon_id",
                            DefaultQuantity = 0,
                            MaxQuantity = 0,
                        },
                    ],
                    Kind = UpsellOfferKind.Purchase,
                    ProductID = "product_id",
                    Accepted = "accepted",
                    Condition = new OneClickAvailable(
                        JsonSerializer.Deserialize<JsonElement>("{}")
                    ),
                    Declined = "declined",
                    DiscountID = "discount_id",
                    Headline = "headline",
                    TimerSeconds = 0,
                },
            ],
            Triggers = [new() { RefID = "ref_id", Scope = UpsellTriggerScope.Product }],
            VersionNo = 0,
            FirstOffer = "first_offer",
            PublishedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        UpsellFunnelVersion expectedLiveVersion = new()
        {
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Offers =
            [
                new()
                {
                    ID = "id",
                    Addons =
                    [
                        new()
                        {
                            AddonID = "addon_id",
                            DefaultQuantity = 0,
                            MaxQuantity = 0,
                        },
                    ],
                    Kind = UpsellOfferKind.Purchase,
                    ProductID = "product_id",
                    Accepted = "accepted",
                    Condition = new OneClickAvailable(
                        JsonSerializer.Deserialize<JsonElement>("{}")
                    ),
                    Declined = "declined",
                    DiscountID = "discount_id",
                    Headline = "headline",
                    TimerSeconds = 0,
                },
            ],
            Triggers = [new() { RefID = "ref_id", Scope = UpsellTriggerScope.Product }],
            VersionNo = 0,
            FirstOffer = "first_offer",
            PublishedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedStatus, model.Status);
        Assert.Equal(expectedUpdatedAt, model.UpdatedAt);
        Assert.Equal(expectedDraft, model.Draft);
        Assert.Equal(expectedLiveVersion, model.LiveVersion);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new UpsellFunnel
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Name = "name",
            Status = UpsellFunnelStatus.Draft,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Draft = new()
            {
                ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                Offers =
                [
                    new()
                    {
                        ID = "id",
                        Addons =
                        [
                            new()
                            {
                                AddonID = "addon_id",
                                DefaultQuantity = 0,
                                MaxQuantity = 0,
                            },
                        ],
                        Kind = UpsellOfferKind.Purchase,
                        ProductID = "product_id",
                        Accepted = "accepted",
                        Condition = new OneClickAvailable(
                            JsonSerializer.Deserialize<JsonElement>("{}")
                        ),
                        Declined = "declined",
                        DiscountID = "discount_id",
                        Headline = "headline",
                        TimerSeconds = 0,
                    },
                ],
                Triggers = [new() { RefID = "ref_id", Scope = UpsellTriggerScope.Product }],
                VersionNo = 0,
                FirstOffer = "first_offer",
                PublishedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            LiveVersion = new()
            {
                ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                Offers =
                [
                    new()
                    {
                        ID = "id",
                        Addons =
                        [
                            new()
                            {
                                AddonID = "addon_id",
                                DefaultQuantity = 0,
                                MaxQuantity = 0,
                            },
                        ],
                        Kind = UpsellOfferKind.Purchase,
                        ProductID = "product_id",
                        Accepted = "accepted",
                        Condition = new OneClickAvailable(
                            JsonSerializer.Deserialize<JsonElement>("{}")
                        ),
                        Declined = "declined",
                        DiscountID = "discount_id",
                        Headline = "headline",
                        TimerSeconds = 0,
                    },
                ],
                Triggers = [new() { RefID = "ref_id", Scope = UpsellTriggerScope.Product }],
                VersionNo = 0,
                FirstOffer = "first_offer",
                PublishedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UpsellFunnel>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new UpsellFunnel
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Name = "name",
            Status = UpsellFunnelStatus.Draft,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Draft = new()
            {
                ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                Offers =
                [
                    new()
                    {
                        ID = "id",
                        Addons =
                        [
                            new()
                            {
                                AddonID = "addon_id",
                                DefaultQuantity = 0,
                                MaxQuantity = 0,
                            },
                        ],
                        Kind = UpsellOfferKind.Purchase,
                        ProductID = "product_id",
                        Accepted = "accepted",
                        Condition = new OneClickAvailable(
                            JsonSerializer.Deserialize<JsonElement>("{}")
                        ),
                        Declined = "declined",
                        DiscountID = "discount_id",
                        Headline = "headline",
                        TimerSeconds = 0,
                    },
                ],
                Triggers = [new() { RefID = "ref_id", Scope = UpsellTriggerScope.Product }],
                VersionNo = 0,
                FirstOffer = "first_offer",
                PublishedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            LiveVersion = new()
            {
                ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                Offers =
                [
                    new()
                    {
                        ID = "id",
                        Addons =
                        [
                            new()
                            {
                                AddonID = "addon_id",
                                DefaultQuantity = 0,
                                MaxQuantity = 0,
                            },
                        ],
                        Kind = UpsellOfferKind.Purchase,
                        ProductID = "product_id",
                        Accepted = "accepted",
                        Condition = new OneClickAvailable(
                            JsonSerializer.Deserialize<JsonElement>("{}")
                        ),
                        Declined = "declined",
                        DiscountID = "discount_id",
                        Headline = "headline",
                        TimerSeconds = 0,
                    },
                ],
                Triggers = [new() { RefID = "ref_id", Scope = UpsellTriggerScope.Product }],
                VersionNo = 0,
                FirstOffer = "first_offer",
                PublishedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UpsellFunnel>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedName = "name";
        ApiEnum<string, UpsellFunnelStatus> expectedStatus = UpsellFunnelStatus.Draft;
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        UpsellFunnelVersion expectedDraft = new()
        {
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Offers =
            [
                new()
                {
                    ID = "id",
                    Addons =
                    [
                        new()
                        {
                            AddonID = "addon_id",
                            DefaultQuantity = 0,
                            MaxQuantity = 0,
                        },
                    ],
                    Kind = UpsellOfferKind.Purchase,
                    ProductID = "product_id",
                    Accepted = "accepted",
                    Condition = new OneClickAvailable(
                        JsonSerializer.Deserialize<JsonElement>("{}")
                    ),
                    Declined = "declined",
                    DiscountID = "discount_id",
                    Headline = "headline",
                    TimerSeconds = 0,
                },
            ],
            Triggers = [new() { RefID = "ref_id", Scope = UpsellTriggerScope.Product }],
            VersionNo = 0,
            FirstOffer = "first_offer",
            PublishedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        UpsellFunnelVersion expectedLiveVersion = new()
        {
            ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Offers =
            [
                new()
                {
                    ID = "id",
                    Addons =
                    [
                        new()
                        {
                            AddonID = "addon_id",
                            DefaultQuantity = 0,
                            MaxQuantity = 0,
                        },
                    ],
                    Kind = UpsellOfferKind.Purchase,
                    ProductID = "product_id",
                    Accepted = "accepted",
                    Condition = new OneClickAvailable(
                        JsonSerializer.Deserialize<JsonElement>("{}")
                    ),
                    Declined = "declined",
                    DiscountID = "discount_id",
                    Headline = "headline",
                    TimerSeconds = 0,
                },
            ],
            Triggers = [new() { RefID = "ref_id", Scope = UpsellTriggerScope.Product }],
            VersionNo = 0,
            FirstOffer = "first_offer",
            PublishedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedStatus, deserialized.Status);
        Assert.Equal(expectedUpdatedAt, deserialized.UpdatedAt);
        Assert.Equal(expectedDraft, deserialized.Draft);
        Assert.Equal(expectedLiveVersion, deserialized.LiveVersion);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new UpsellFunnel
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Name = "name",
            Status = UpsellFunnelStatus.Draft,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Draft = new()
            {
                ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                Offers =
                [
                    new()
                    {
                        ID = "id",
                        Addons =
                        [
                            new()
                            {
                                AddonID = "addon_id",
                                DefaultQuantity = 0,
                                MaxQuantity = 0,
                            },
                        ],
                        Kind = UpsellOfferKind.Purchase,
                        ProductID = "product_id",
                        Accepted = "accepted",
                        Condition = new OneClickAvailable(
                            JsonSerializer.Deserialize<JsonElement>("{}")
                        ),
                        Declined = "declined",
                        DiscountID = "discount_id",
                        Headline = "headline",
                        TimerSeconds = 0,
                    },
                ],
                Triggers = [new() { RefID = "ref_id", Scope = UpsellTriggerScope.Product }],
                VersionNo = 0,
                FirstOffer = "first_offer",
                PublishedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            LiveVersion = new()
            {
                ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                Offers =
                [
                    new()
                    {
                        ID = "id",
                        Addons =
                        [
                            new()
                            {
                                AddonID = "addon_id",
                                DefaultQuantity = 0,
                                MaxQuantity = 0,
                            },
                        ],
                        Kind = UpsellOfferKind.Purchase,
                        ProductID = "product_id",
                        Accepted = "accepted",
                        Condition = new OneClickAvailable(
                            JsonSerializer.Deserialize<JsonElement>("{}")
                        ),
                        Declined = "declined",
                        DiscountID = "discount_id",
                        Headline = "headline",
                        TimerSeconds = 0,
                    },
                ],
                Triggers = [new() { RefID = "ref_id", Scope = UpsellTriggerScope.Product }],
                VersionNo = 0,
                FirstOffer = "first_offer",
                PublishedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new UpsellFunnel
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Name = "name",
            Status = UpsellFunnelStatus.Draft,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        Assert.Null(model.Draft);
        Assert.False(model.RawData.ContainsKey("draft"));
        Assert.Null(model.LiveVersion);
        Assert.False(model.RawData.ContainsKey("live_version"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new UpsellFunnel
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Name = "name",
            Status = UpsellFunnelStatus.Draft,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new UpsellFunnel
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Name = "name",
            Status = UpsellFunnelStatus.Draft,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),

            Draft = null,
            LiveVersion = null,
        };

        Assert.Null(model.Draft);
        Assert.True(model.RawData.ContainsKey("draft"));
        Assert.Null(model.LiveVersion);
        Assert.True(model.RawData.ContainsKey("live_version"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new UpsellFunnel
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Name = "name",
            Status = UpsellFunnelStatus.Draft,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),

            Draft = null,
            LiveVersion = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new UpsellFunnel
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Name = "name",
            Status = UpsellFunnelStatus.Draft,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Draft = new()
            {
                ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                Offers =
                [
                    new()
                    {
                        ID = "id",
                        Addons =
                        [
                            new()
                            {
                                AddonID = "addon_id",
                                DefaultQuantity = 0,
                                MaxQuantity = 0,
                            },
                        ],
                        Kind = UpsellOfferKind.Purchase,
                        ProductID = "product_id",
                        Accepted = "accepted",
                        Condition = new OneClickAvailable(
                            JsonSerializer.Deserialize<JsonElement>("{}")
                        ),
                        Declined = "declined",
                        DiscountID = "discount_id",
                        Headline = "headline",
                        TimerSeconds = 0,
                    },
                ],
                Triggers = [new() { RefID = "ref_id", Scope = UpsellTriggerScope.Product }],
                VersionNo = 0,
                FirstOffer = "first_offer",
                PublishedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            LiveVersion = new()
            {
                ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                Offers =
                [
                    new()
                    {
                        ID = "id",
                        Addons =
                        [
                            new()
                            {
                                AddonID = "addon_id",
                                DefaultQuantity = 0,
                                MaxQuantity = 0,
                            },
                        ],
                        Kind = UpsellOfferKind.Purchase,
                        ProductID = "product_id",
                        Accepted = "accepted",
                        Condition = new OneClickAvailable(
                            JsonSerializer.Deserialize<JsonElement>("{}")
                        ),
                        Declined = "declined",
                        DiscountID = "discount_id",
                        Headline = "headline",
                        TimerSeconds = 0,
                    },
                ],
                Triggers = [new() { RefID = "ref_id", Scope = UpsellTriggerScope.Product }],
                VersionNo = 0,
                FirstOffer = "first_offer",
                PublishedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
        };

        UpsellFunnel copied = new(model);

        Assert.Equal(model, copied);
    }
}
