using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;
using DodoPayments.Client.Models.Subscriptions;

namespace DodoPayments.Client.Tests.Models.Subscriptions;

public class UsageThresholdFailureActionTest : TestBase
{
    [Theory]
    [InlineData(UsageThresholdFailureAction.Hold)]
    [InlineData(UsageThresholdFailureAction.Continue)]
    public void Validation_Works(UsageThresholdFailureAction rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, UsageThresholdFailureAction> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, UsageThresholdFailureAction>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<DodoPaymentsInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(UsageThresholdFailureAction.Hold)]
    [InlineData(UsageThresholdFailureAction.Continue)]
    public void SerializationRoundtrip_Works(UsageThresholdFailureAction rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, UsageThresholdFailureAction> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, UsageThresholdFailureAction>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, UsageThresholdFailureAction>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, UsageThresholdFailureAction>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
