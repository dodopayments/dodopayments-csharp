using System;
using System.Collections.Generic;
using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.UpsellFunnels;

namespace DodoPayments.Client.Tests.Models.UpsellFunnels;

public class UpsellFunnelVersionTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new UpsellFunnelVersion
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

        string expectedID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        List<UpsellOffer> expectedOffers =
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
                Condition = new OneClickAvailable(JsonSerializer.Deserialize<JsonElement>("{}")),
                Declined = "declined",
                DiscountID = "discount_id",
                Headline = "headline",
                TimerSeconds = 0,
            },
        ];
        List<UpsellFunnelTrigger> expectedTriggers =
        [
            new() { RefID = "ref_id", Scope = UpsellTriggerScope.Product },
        ];
        int expectedVersionNo = 0;
        string expectedFirstOffer = "first_offer";
        DateTimeOffset expectedPublishedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedOffers.Count, model.Offers.Count);
        for (int i = 0; i < expectedOffers.Count; i++)
        {
            Assert.Equal(expectedOffers[i], model.Offers[i]);
        }
        Assert.Equal(expectedTriggers.Count, model.Triggers.Count);
        for (int i = 0; i < expectedTriggers.Count; i++)
        {
            Assert.Equal(expectedTriggers[i], model.Triggers[i]);
        }
        Assert.Equal(expectedVersionNo, model.VersionNo);
        Assert.Equal(expectedFirstOffer, model.FirstOffer);
        Assert.Equal(expectedPublishedAt, model.PublishedAt);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new UpsellFunnelVersion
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

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UpsellFunnelVersion>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new UpsellFunnelVersion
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

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UpsellFunnelVersion>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        List<UpsellOffer> expectedOffers =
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
                Condition = new OneClickAvailable(JsonSerializer.Deserialize<JsonElement>("{}")),
                Declined = "declined",
                DiscountID = "discount_id",
                Headline = "headline",
                TimerSeconds = 0,
            },
        ];
        List<UpsellFunnelTrigger> expectedTriggers =
        [
            new() { RefID = "ref_id", Scope = UpsellTriggerScope.Product },
        ];
        int expectedVersionNo = 0;
        string expectedFirstOffer = "first_offer";
        DateTimeOffset expectedPublishedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedOffers.Count, deserialized.Offers.Count);
        for (int i = 0; i < expectedOffers.Count; i++)
        {
            Assert.Equal(expectedOffers[i], deserialized.Offers[i]);
        }
        Assert.Equal(expectedTriggers.Count, deserialized.Triggers.Count);
        for (int i = 0; i < expectedTriggers.Count; i++)
        {
            Assert.Equal(expectedTriggers[i], deserialized.Triggers[i]);
        }
        Assert.Equal(expectedVersionNo, deserialized.VersionNo);
        Assert.Equal(expectedFirstOffer, deserialized.FirstOffer);
        Assert.Equal(expectedPublishedAt, deserialized.PublishedAt);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new UpsellFunnelVersion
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

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new UpsellFunnelVersion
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
        };

        Assert.Null(model.FirstOffer);
        Assert.False(model.RawData.ContainsKey("first_offer"));
        Assert.Null(model.PublishedAt);
        Assert.False(model.RawData.ContainsKey("published_at"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new UpsellFunnelVersion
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
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new UpsellFunnelVersion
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

            FirstOffer = null,
            PublishedAt = null,
        };

        Assert.Null(model.FirstOffer);
        Assert.True(model.RawData.ContainsKey("first_offer"));
        Assert.Null(model.PublishedAt);
        Assert.True(model.RawData.ContainsKey("published_at"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new UpsellFunnelVersion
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

            FirstOffer = null,
            PublishedAt = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new UpsellFunnelVersion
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

        UpsellFunnelVersion copied = new(model);

        Assert.Equal(model, copied);
    }
}
