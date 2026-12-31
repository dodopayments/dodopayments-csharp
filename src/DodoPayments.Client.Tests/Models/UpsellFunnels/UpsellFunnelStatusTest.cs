using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;
using DodoPayments.Client.Models.UpsellFunnels;

namespace DodoPayments.Client.Tests.Models.UpsellFunnels;

public class UpsellFunnelStatusTest : TestBase
{
    [Theory]
    [InlineData(UpsellFunnelStatus.Draft)]
    [InlineData(UpsellFunnelStatus.Live)]
    [InlineData(UpsellFunnelStatus.Archived)]
    public void Validation_Works(UpsellFunnelStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, UpsellFunnelStatus> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, UpsellFunnelStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<DodoPaymentsInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(UpsellFunnelStatus.Draft)]
    [InlineData(UpsellFunnelStatus.Live)]
    [InlineData(UpsellFunnelStatus.Archived)]
    public void SerializationRoundtrip_Works(UpsellFunnelStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, UpsellFunnelStatus> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, UpsellFunnelStatus>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, UpsellFunnelStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, UpsellFunnelStatus>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
