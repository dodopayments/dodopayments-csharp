using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;
using DodoPayments.Client.Models.UpsellFunnels;

namespace DodoPayments.Client.Tests.Models.UpsellFunnels;

public class UpsellOfferKindTest : TestBase
{
    [Theory]
    [InlineData(UpsellOfferKind.Purchase)]
    [InlineData(UpsellOfferKind.Upgrade)]
    public void Validation_Works(UpsellOfferKind rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, UpsellOfferKind> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, UpsellOfferKind>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<DodoPaymentsInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(UpsellOfferKind.Purchase)]
    [InlineData(UpsellOfferKind.Upgrade)]
    public void SerializationRoundtrip_Works(UpsellOfferKind rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, UpsellOfferKind> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, UpsellOfferKind>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, UpsellOfferKind>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, UpsellOfferKind>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
