using System;
using System.Collections.Generic;
using System.Text.Json;
using DodoPayments.Client.Models.UpsellFunnels;

namespace DodoPayments.Client.Tests.Models.UpsellFunnels;

public class UpsellFunnelUpdateDraftParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new UpsellFunnelUpdateDraftParams
        {
            ID = "id",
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

        string expectedID = "id";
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

        Assert.Equal(expectedID, parameters.ID);
        Assert.Equal(expectedOffers.Count, parameters.Offers.Count);
        for (int i = 0; i < expectedOffers.Count; i++)
        {
            Assert.Equal(expectedOffers[i], parameters.Offers[i]);
        }
        Assert.Equal(expectedTriggers.Count, parameters.Triggers.Count);
        for (int i = 0; i < expectedTriggers.Count; i++)
        {
            Assert.Equal(expectedTriggers[i], parameters.Triggers[i]);
        }
        Assert.Equal(expectedFirstOffer, parameters.FirstOffer);
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new UpsellFunnelUpdateDraftParams
        {
            ID = "id",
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

        Assert.Null(parameters.FirstOffer);
        Assert.False(parameters.RawBodyData.ContainsKey("first_offer"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new UpsellFunnelUpdateDraftParams
        {
            ID = "id",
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

        Assert.Null(parameters.FirstOffer);
        Assert.True(parameters.RawBodyData.ContainsKey("first_offer"));
    }

    [Fact]
    public void Url_Works()
    {
        UpsellFunnelUpdateDraftParams parameters = new()
        {
            ID = "id",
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

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://live.dodopayments.com/upsell-funnels/id/draft"),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new UpsellFunnelUpdateDraftParams
        {
            ID = "id",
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

        UpsellFunnelUpdateDraftParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
