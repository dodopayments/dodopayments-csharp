using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.Addons;

namespace DodoPayments.Client.Tests.Models.Addons;

public class AddonPriceTierTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new AddonPriceTier
        {
            Min = 0,
            UnitPrice = 0,
            Max = 0,
        };

        int expectedMin = 0;
        int expectedUnitPrice = 0;
        int expectedMax = 0;

        Assert.Equal(expectedMin, model.Min);
        Assert.Equal(expectedUnitPrice, model.UnitPrice);
        Assert.Equal(expectedMax, model.Max);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new AddonPriceTier
        {
            Min = 0,
            UnitPrice = 0,
            Max = 0,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<AddonPriceTier>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new AddonPriceTier
        {
            Min = 0,
            UnitPrice = 0,
            Max = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<AddonPriceTier>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        int expectedMin = 0;
        int expectedUnitPrice = 0;
        int expectedMax = 0;

        Assert.Equal(expectedMin, deserialized.Min);
        Assert.Equal(expectedUnitPrice, deserialized.UnitPrice);
        Assert.Equal(expectedMax, deserialized.Max);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new AddonPriceTier
        {
            Min = 0,
            UnitPrice = 0,
            Max = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new AddonPriceTier { Min = 0, UnitPrice = 0 };

        Assert.Null(model.Max);
        Assert.False(model.RawData.ContainsKey("max"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new AddonPriceTier { Min = 0, UnitPrice = 0 };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new AddonPriceTier
        {
            Min = 0,
            UnitPrice = 0,

            Max = null,
        };

        Assert.Null(model.Max);
        Assert.True(model.RawData.ContainsKey("max"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new AddonPriceTier
        {
            Min = 0,
            UnitPrice = 0,

            Max = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new AddonPriceTier
        {
            Min = 0,
            UnitPrice = 0,
            Max = 0,
        };

        AddonPriceTier copied = new(model);

        Assert.Equal(model, copied);
    }
}
