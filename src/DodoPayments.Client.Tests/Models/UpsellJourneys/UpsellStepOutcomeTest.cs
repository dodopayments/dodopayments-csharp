using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;
using DodoPayments.Client.Models.UpsellJourneys;

namespace DodoPayments.Client.Tests.Models.UpsellJourneys;

public class UpsellStepOutcomeTest : TestBase
{
    [Theory]
    [InlineData(UpsellStepOutcome.Shown)]
    [InlineData(UpsellStepOutcome.Skipped)]
    [InlineData(UpsellStepOutcome.Paying)]
    [InlineData(UpsellStepOutcome.Processing)]
    [InlineData(UpsellStepOutcome.Accepted)]
    [InlineData(UpsellStepOutcome.Declined)]
    [InlineData(UpsellStepOutcome.TimedOut)]
    [InlineData(UpsellStepOutcome.Failed)]
    public void Validation_Works(UpsellStepOutcome rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, UpsellStepOutcome> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, UpsellStepOutcome>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<DodoPaymentsInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(UpsellStepOutcome.Shown)]
    [InlineData(UpsellStepOutcome.Skipped)]
    [InlineData(UpsellStepOutcome.Paying)]
    [InlineData(UpsellStepOutcome.Processing)]
    [InlineData(UpsellStepOutcome.Accepted)]
    [InlineData(UpsellStepOutcome.Declined)]
    [InlineData(UpsellStepOutcome.TimedOut)]
    [InlineData(UpsellStepOutcome.Failed)]
    public void SerializationRoundtrip_Works(UpsellStepOutcome rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, UpsellStepOutcome> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, UpsellStepOutcome>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, UpsellStepOutcome>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, UpsellStepOutcome>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
