using System.Collections.Generic;
using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.Addons;
using DodoPayments.Client.Models.Misc;

namespace DodoPayments.Client.Tests.Models.Addons;

public class PriceBreakdownTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new PriceBreakdown
        {
            Currency = Currency.Aed,
            Model = AddonPricingModel.Flat,
            Tiers =
            [
                new()
                {
                    Amount = 0,
                    Min = 0,
                    Quantity = 0,
                    UnitPrice = 0,
                    Max = 0,
                },
            ],
        };

        ApiEnum<string, Currency> expectedCurrency = Currency.Aed;
        ApiEnum<string, AddonPricingModel> expectedModel = AddonPricingModel.Flat;
        List<Tier> expectedTiers =
        [
            new()
            {
                Amount = 0,
                Min = 0,
                Quantity = 0,
                UnitPrice = 0,
                Max = 0,
            },
        ];

        Assert.Equal(expectedCurrency, model.Currency);
        Assert.Equal(expectedModel, model.Model);
        Assert.Equal(expectedTiers.Count, model.Tiers.Count);
        for (int i = 0; i < expectedTiers.Count; i++)
        {
            Assert.Equal(expectedTiers[i], model.Tiers[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new PriceBreakdown
        {
            Currency = Currency.Aed,
            Model = AddonPricingModel.Flat,
            Tiers =
            [
                new()
                {
                    Amount = 0,
                    Min = 0,
                    Quantity = 0,
                    UnitPrice = 0,
                    Max = 0,
                },
            ],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PriceBreakdown>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new PriceBreakdown
        {
            Currency = Currency.Aed,
            Model = AddonPricingModel.Flat,
            Tiers =
            [
                new()
                {
                    Amount = 0,
                    Min = 0,
                    Quantity = 0,
                    UnitPrice = 0,
                    Max = 0,
                },
            ],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PriceBreakdown>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        ApiEnum<string, Currency> expectedCurrency = Currency.Aed;
        ApiEnum<string, AddonPricingModel> expectedModel = AddonPricingModel.Flat;
        List<Tier> expectedTiers =
        [
            new()
            {
                Amount = 0,
                Min = 0,
                Quantity = 0,
                UnitPrice = 0,
                Max = 0,
            },
        ];

        Assert.Equal(expectedCurrency, deserialized.Currency);
        Assert.Equal(expectedModel, deserialized.Model);
        Assert.Equal(expectedTiers.Count, deserialized.Tiers.Count);
        for (int i = 0; i < expectedTiers.Count; i++)
        {
            Assert.Equal(expectedTiers[i], deserialized.Tiers[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new PriceBreakdown
        {
            Currency = Currency.Aed,
            Model = AddonPricingModel.Flat,
            Tiers =
            [
                new()
                {
                    Amount = 0,
                    Min = 0,
                    Quantity = 0,
                    UnitPrice = 0,
                    Max = 0,
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new PriceBreakdown
        {
            Currency = Currency.Aed,
            Model = AddonPricingModel.Flat,
            Tiers =
            [
                new()
                {
                    Amount = 0,
                    Min = 0,
                    Quantity = 0,
                    UnitPrice = 0,
                    Max = 0,
                },
            ],
        };

        PriceBreakdown copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TierTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Tier
        {
            Amount = 0,
            Min = 0,
            Quantity = 0,
            UnitPrice = 0,
            Max = 0,
        };

        long expectedAmount = 0;
        int expectedMin = 0;
        int expectedQuantity = 0;
        int expectedUnitPrice = 0;
        int expectedMax = 0;

        Assert.Equal(expectedAmount, model.Amount);
        Assert.Equal(expectedMin, model.Min);
        Assert.Equal(expectedQuantity, model.Quantity);
        Assert.Equal(expectedUnitPrice, model.UnitPrice);
        Assert.Equal(expectedMax, model.Max);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Tier
        {
            Amount = 0,
            Min = 0,
            Quantity = 0,
            UnitPrice = 0,
            Max = 0,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Tier>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Tier
        {
            Amount = 0,
            Min = 0,
            Quantity = 0,
            UnitPrice = 0,
            Max = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Tier>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        long expectedAmount = 0;
        int expectedMin = 0;
        int expectedQuantity = 0;
        int expectedUnitPrice = 0;
        int expectedMax = 0;

        Assert.Equal(expectedAmount, deserialized.Amount);
        Assert.Equal(expectedMin, deserialized.Min);
        Assert.Equal(expectedQuantity, deserialized.Quantity);
        Assert.Equal(expectedUnitPrice, deserialized.UnitPrice);
        Assert.Equal(expectedMax, deserialized.Max);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Tier
        {
            Amount = 0,
            Min = 0,
            Quantity = 0,
            UnitPrice = 0,
            Max = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Tier
        {
            Amount = 0,
            Min = 0,
            Quantity = 0,
            UnitPrice = 0,
        };

        Assert.Null(model.Max);
        Assert.False(model.RawData.ContainsKey("max"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Tier
        {
            Amount = 0,
            Min = 0,
            Quantity = 0,
            UnitPrice = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Tier
        {
            Amount = 0,
            Min = 0,
            Quantity = 0,
            UnitPrice = 0,

            Max = null,
        };

        Assert.Null(model.Max);
        Assert.True(model.RawData.ContainsKey("max"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Tier
        {
            Amount = 0,
            Min = 0,
            Quantity = 0,
            UnitPrice = 0,

            Max = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Tier
        {
            Amount = 0,
            Min = 0,
            Quantity = 0,
            UnitPrice = 0,
            Max = 0,
        };

        Tier copied = new(model);

        Assert.Equal(model, copied);
    }
}
