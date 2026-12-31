using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;
using DodoPayments.Client.Models.UpsellJourneys;

namespace DodoPayments.Client.Tests.Models.UpsellJourneys;

public class UpsellPayModeTest : TestBase
{
    [Theory]
    [InlineData(UpsellPayMode.OneClick)]
    [InlineData(UpsellPayMode.Wallet)]
    [InlineData(UpsellPayMode.Form)]
    public void Validation_Works(UpsellPayMode rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, UpsellPayMode> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, UpsellPayMode>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<DodoPaymentsInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(UpsellPayMode.OneClick)]
    [InlineData(UpsellPayMode.Wallet)]
    [InlineData(UpsellPayMode.Form)]
    public void SerializationRoundtrip_Works(UpsellPayMode rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, UpsellPayMode> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, UpsellPayMode>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, UpsellPayMode>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, UpsellPayMode>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
