using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;
using DodoPayments.Client.Models.UpsellJourneys;

namespace DodoPayments.Client.Tests.Models.UpsellJourneys;

public class UpsellJourneyStatusTest : TestBase
{
    [Theory]
    [InlineData(UpsellJourneyStatus.Active)]
    [InlineData(UpsellJourneyStatus.Completed)]
    [InlineData(UpsellJourneyStatus.Expired)]
    public void Validation_Works(UpsellJourneyStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, UpsellJourneyStatus> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, UpsellJourneyStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<DodoPaymentsInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(UpsellJourneyStatus.Active)]
    [InlineData(UpsellJourneyStatus.Completed)]
    [InlineData(UpsellJourneyStatus.Expired)]
    public void SerializationRoundtrip_Works(UpsellJourneyStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, UpsellJourneyStatus> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, UpsellJourneyStatus>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, UpsellJourneyStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, UpsellJourneyStatus>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
