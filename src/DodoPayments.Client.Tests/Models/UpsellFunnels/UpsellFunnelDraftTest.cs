using System.Collections.Generic;
using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.UpsellFunnels;

namespace DodoPayments.Client.Tests.Models.UpsellFunnels;

public class UpsellFunnelDraftTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new UpsellFunnelDraft
        {
            Offers =
            [
                new()
                {
                    Key = "key",
                    Kind = UpsellOfferKind.Purchase,
                    ProductID = "product_id",
                    Accepted = "accepted",
                    Addons =
                    [
                        new()
                        {
                            AddonID = "addon_id",
                            DefaultQuantity = 0,
                            MaxQuantity = 0,
                        },
                    ],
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
            FirstOffer = "first_offer",
        };

        List<UpsellDraftOffer> expectedOffers =
        [
            new()
            {
                Key = "key",
                Kind = UpsellOfferKind.Purchase,
                ProductID = "product_id",
                Accepted = "accepted",
                Addons =
                [
                    new()
                    {
                        AddonID = "addon_id",
                        DefaultQuantity = 0,
                        MaxQuantity = 0,
                    },
                ],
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
        string expectedFirstOffer = "first_offer";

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
        Assert.Equal(expectedFirstOffer, model.FirstOffer);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new UpsellFunnelDraft
        {
            Offers =
            [
                new()
                {
                    Key = "key",
                    Kind = UpsellOfferKind.Purchase,
                    ProductID = "product_id",
                    Accepted = "accepted",
                    Addons =
                    [
                        new()
                        {
                            AddonID = "addon_id",
                            DefaultQuantity = 0,
                            MaxQuantity = 0,
                        },
                    ],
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
            FirstOffer = "first_offer",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UpsellFunnelDraft>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new UpsellFunnelDraft
        {
            Offers =
            [
                new()
                {
                    Key = "key",
                    Kind = UpsellOfferKind.Purchase,
                    ProductID = "product_id",
                    Accepted = "accepted",
                    Addons =
                    [
                        new()
                        {
                            AddonID = "addon_id",
                            DefaultQuantity = 0,
                            MaxQuantity = 0,
                        },
                    ],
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
            FirstOffer = "first_offer",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UpsellFunnelDraft>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<UpsellDraftOffer> expectedOffers =
        [
            new()
            {
                Key = "key",
                Kind = UpsellOfferKind.Purchase,
                ProductID = "product_id",
                Accepted = "accepted",
                Addons =
                [
                    new()
                    {
                        AddonID = "addon_id",
                        DefaultQuantity = 0,
                        MaxQuantity = 0,
                    },
                ],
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
        string expectedFirstOffer = "first_offer";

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
        Assert.Equal(expectedFirstOffer, deserialized.FirstOffer);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new UpsellFunnelDraft
        {
            Offers =
            [
                new()
                {
                    Key = "key",
                    Kind = UpsellOfferKind.Purchase,
                    ProductID = "product_id",
                    Accepted = "accepted",
                    Addons =
                    [
                        new()
                        {
                            AddonID = "addon_id",
                            DefaultQuantity = 0,
                            MaxQuantity = 0,
                        },
                    ],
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
            FirstOffer = "first_offer",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new UpsellFunnelDraft
        {
            Offers =
            [
                new()
                {
                    Key = "key",
                    Kind = UpsellOfferKind.Purchase,
                    ProductID = "product_id",
                    Accepted = "accepted",
                    Addons =
                    [
                        new()
                        {
                            AddonID = "addon_id",
                            DefaultQuantity = 0,
                            MaxQuantity = 0,
                        },
                    ],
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
        };

        Assert.Null(model.FirstOffer);
        Assert.False(model.RawData.ContainsKey("first_offer"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new UpsellFunnelDraft
        {
            Offers =
            [
                new()
                {
                    Key = "key",
                    Kind = UpsellOfferKind.Purchase,
                    ProductID = "product_id",
                    Accepted = "accepted",
                    Addons =
                    [
                        new()
                        {
                            AddonID = "addon_id",
                            DefaultQuantity = 0,
                            MaxQuantity = 0,
                        },
                    ],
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
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new UpsellFunnelDraft
        {
            Offers =
            [
                new()
                {
                    Key = "key",
                    Kind = UpsellOfferKind.Purchase,
                    ProductID = "product_id",
                    Accepted = "accepted",
                    Addons =
                    [
                        new()
                        {
                            AddonID = "addon_id",
                            DefaultQuantity = 0,
                            MaxQuantity = 0,
                        },
                    ],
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

            FirstOffer = null,
        };

        Assert.Null(model.FirstOffer);
        Assert.True(model.RawData.ContainsKey("first_offer"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new UpsellFunnelDraft
        {
            Offers =
            [
                new()
                {
                    Key = "key",
                    Kind = UpsellOfferKind.Purchase,
                    ProductID = "product_id",
                    Accepted = "accepted",
                    Addons =
                    [
                        new()
                        {
                            AddonID = "addon_id",
                            DefaultQuantity = 0,
                            MaxQuantity = 0,
                        },
                    ],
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

            FirstOffer = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new UpsellFunnelDraft
        {
            Offers =
            [
                new()
                {
                    Key = "key",
                    Kind = UpsellOfferKind.Purchase,
                    ProductID = "product_id",
                    Accepted = "accepted",
                    Addons =
                    [
                        new()
                        {
                            AddonID = "addon_id",
                            DefaultQuantity = 0,
                            MaxQuantity = 0,
                        },
                    ],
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
            FirstOffer = "first_offer",
        };

        UpsellFunnelDraft copied = new(model);

        Assert.Equal(model, copied);
    }
}
