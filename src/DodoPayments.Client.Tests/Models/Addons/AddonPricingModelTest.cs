using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;
using DodoPayments.Client.Models.Addons;

namespace DodoPayments.Client.Tests.Models.Addons;

public class AddonPricingModelTest : TestBase
{
    [Theory]
    [InlineData(AddonPricingModel.Flat)]
    [InlineData(AddonPricingModel.Volume)]
    [InlineData(AddonPricingModel.Graduated)]
    public void Validation_Works(AddonPricingModel rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, AddonPricingModel> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, AddonPricingModel>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<DodoPaymentsInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(AddonPricingModel.Flat)]
    [InlineData(AddonPricingModel.Volume)]
    [InlineData(AddonPricingModel.Graduated)]
    public void SerializationRoundtrip_Works(AddonPricingModel rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, AddonPricingModel> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, AddonPricingModel>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, AddonPricingModel>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, AddonPricingModel>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
