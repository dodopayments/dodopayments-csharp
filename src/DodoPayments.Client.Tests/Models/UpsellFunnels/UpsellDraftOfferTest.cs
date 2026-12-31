using System.Collections.Generic;
using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.UpsellFunnels;

namespace DodoPayments.Client.Tests.Models.UpsellFunnels;

public class UpsellDraftOfferTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new UpsellDraftOffer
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
        };

        string expectedKey = "key";
        ApiEnum<string, UpsellOfferKind> expectedKind = UpsellOfferKind.Purchase;
        string expectedProductID = "product_id";
        string expectedAccepted = "accepted";
        List<UpsellOfferAddon> expectedAddons =
        [
            new()
            {
                AddonID = "addon_id",
                DefaultQuantity = 0,
                MaxQuantity = 0,
            },
        ];
        UpsellOfferCondition expectedCondition = new OneClickAvailable(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );
        string expectedDeclined = "declined";
        string expectedDiscountID = "discount_id";
        string expectedHeadline = "headline";
        int expectedTimerSeconds = 0;

        Assert.Equal(expectedKey, model.Key);
        Assert.Equal(expectedKind, model.Kind);
        Assert.Equal(expectedProductID, model.ProductID);
        Assert.Equal(expectedAccepted, model.Accepted);
        Assert.NotNull(model.Addons);
        Assert.Equal(expectedAddons.Count, model.Addons.Count);
        for (int i = 0; i < expectedAddons.Count; i++)
        {
            Assert.Equal(expectedAddons[i], model.Addons[i]);
        }
        Assert.Equal(expectedCondition, model.Condition);
        Assert.Equal(expectedDeclined, model.Declined);
        Assert.Equal(expectedDiscountID, model.DiscountID);
        Assert.Equal(expectedHeadline, model.Headline);
        Assert.Equal(expectedTimerSeconds, model.TimerSeconds);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new UpsellDraftOffer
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
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UpsellDraftOffer>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new UpsellDraftOffer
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
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UpsellDraftOffer>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedKey = "key";
        ApiEnum<string, UpsellOfferKind> expectedKind = UpsellOfferKind.Purchase;
        string expectedProductID = "product_id";
        string expectedAccepted = "accepted";
        List<UpsellOfferAddon> expectedAddons =
        [
            new()
            {
                AddonID = "addon_id",
                DefaultQuantity = 0,
                MaxQuantity = 0,
            },
        ];
        UpsellOfferCondition expectedCondition = new OneClickAvailable(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );
        string expectedDeclined = "declined";
        string expectedDiscountID = "discount_id";
        string expectedHeadline = "headline";
        int expectedTimerSeconds = 0;

        Assert.Equal(expectedKey, deserialized.Key);
        Assert.Equal(expectedKind, deserialized.Kind);
        Assert.Equal(expectedProductID, deserialized.ProductID);
        Assert.Equal(expectedAccepted, deserialized.Accepted);
        Assert.NotNull(deserialized.Addons);
        Assert.Equal(expectedAddons.Count, deserialized.Addons.Count);
        for (int i = 0; i < expectedAddons.Count; i++)
        {
            Assert.Equal(expectedAddons[i], deserialized.Addons[i]);
        }
        Assert.Equal(expectedCondition, deserialized.Condition);
        Assert.Equal(expectedDeclined, deserialized.Declined);
        Assert.Equal(expectedDiscountID, deserialized.DiscountID);
        Assert.Equal(expectedHeadline, deserialized.Headline);
        Assert.Equal(expectedTimerSeconds, deserialized.TimerSeconds);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new UpsellDraftOffer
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
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new UpsellDraftOffer
        {
            Key = "key",
            Kind = UpsellOfferKind.Purchase,
            ProductID = "product_id",
            Accepted = "accepted",
            Condition = new OneClickAvailable(JsonSerializer.Deserialize<JsonElement>("{}")),
            Declined = "declined",
            DiscountID = "discount_id",
            Headline = "headline",
            TimerSeconds = 0,
        };

        Assert.Null(model.Addons);
        Assert.False(model.RawData.ContainsKey("addons"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new UpsellDraftOffer
        {
            Key = "key",
            Kind = UpsellOfferKind.Purchase,
            ProductID = "product_id",
            Accepted = "accepted",
            Condition = new OneClickAvailable(JsonSerializer.Deserialize<JsonElement>("{}")),
            Declined = "declined",
            DiscountID = "discount_id",
            Headline = "headline",
            TimerSeconds = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new UpsellDraftOffer
        {
            Key = "key",
            Kind = UpsellOfferKind.Purchase,
            ProductID = "product_id",
            Accepted = "accepted",
            Condition = new OneClickAvailable(JsonSerializer.Deserialize<JsonElement>("{}")),
            Declined = "declined",
            DiscountID = "discount_id",
            Headline = "headline",
            TimerSeconds = 0,

            // Null should be interpreted as omitted for these properties
            Addons = null,
        };

        Assert.Null(model.Addons);
        Assert.False(model.RawData.ContainsKey("addons"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new UpsellDraftOffer
        {
            Key = "key",
            Kind = UpsellOfferKind.Purchase,
            ProductID = "product_id",
            Accepted = "accepted",
            Condition = new OneClickAvailable(JsonSerializer.Deserialize<JsonElement>("{}")),
            Declined = "declined",
            DiscountID = "discount_id",
            Headline = "headline",
            TimerSeconds = 0,

            // Null should be interpreted as omitted for these properties
            Addons = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new UpsellDraftOffer
        {
            Key = "key",
            Kind = UpsellOfferKind.Purchase,
            ProductID = "product_id",
            Addons =
            [
                new()
                {
                    AddonID = "addon_id",
                    DefaultQuantity = 0,
                    MaxQuantity = 0,
                },
            ],
        };

        Assert.Null(model.Accepted);
        Assert.False(model.RawData.ContainsKey("accepted"));
        Assert.Null(model.Condition);
        Assert.False(model.RawData.ContainsKey("condition"));
        Assert.Null(model.Declined);
        Assert.False(model.RawData.ContainsKey("declined"));
        Assert.Null(model.DiscountID);
        Assert.False(model.RawData.ContainsKey("discount_id"));
        Assert.Null(model.Headline);
        Assert.False(model.RawData.ContainsKey("headline"));
        Assert.Null(model.TimerSeconds);
        Assert.False(model.RawData.ContainsKey("timer_seconds"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new UpsellDraftOffer
        {
            Key = "key",
            Kind = UpsellOfferKind.Purchase,
            ProductID = "product_id",
            Addons =
            [
                new()
                {
                    AddonID = "addon_id",
                    DefaultQuantity = 0,
                    MaxQuantity = 0,
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new UpsellDraftOffer
        {
            Key = "key",
            Kind = UpsellOfferKind.Purchase,
            ProductID = "product_id",
            Addons =
            [
                new()
                {
                    AddonID = "addon_id",
                    DefaultQuantity = 0,
                    MaxQuantity = 0,
                },
            ],

            Accepted = null,
            Condition = null,
            Declined = null,
            DiscountID = null,
            Headline = null,
            TimerSeconds = null,
        };

        Assert.Null(model.Accepted);
        Assert.True(model.RawData.ContainsKey("accepted"));
        Assert.Null(model.Condition);
        Assert.True(model.RawData.ContainsKey("condition"));
        Assert.Null(model.Declined);
        Assert.True(model.RawData.ContainsKey("declined"));
        Assert.Null(model.DiscountID);
        Assert.True(model.RawData.ContainsKey("discount_id"));
        Assert.Null(model.Headline);
        Assert.True(model.RawData.ContainsKey("headline"));
        Assert.Null(model.TimerSeconds);
        Assert.True(model.RawData.ContainsKey("timer_seconds"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new UpsellDraftOffer
        {
            Key = "key",
            Kind = UpsellOfferKind.Purchase,
            ProductID = "product_id",
            Addons =
            [
                new()
                {
                    AddonID = "addon_id",
                    DefaultQuantity = 0,
                    MaxQuantity = 0,
                },
            ],

            Accepted = null,
            Condition = null,
            Declined = null,
            DiscountID = null,
            Headline = null,
            TimerSeconds = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new UpsellDraftOffer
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
        };

        UpsellDraftOffer copied = new(model);

        Assert.Equal(model, copied);
    }
}
