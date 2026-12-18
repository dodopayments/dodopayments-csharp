using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Exceptions;

namespace DodoPayments.Client.Models.Subscriptions;

/// <summary>
/// The subscription status after a failed threshold payment. Both values use the
/// current retries and dunning.
/// </summary>
[JsonConverter(typeof(UsageThresholdFailureActionConverter))]
public enum UsageThresholdFailureAction
{
    Hold,
    Continue,
}

sealed class UsageThresholdFailureActionConverter : JsonConverter<UsageThresholdFailureAction>
{
    public override UsageThresholdFailureAction Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "hold" => UsageThresholdFailureAction.Hold,
            "continue" => UsageThresholdFailureAction.Continue,
            _ => (UsageThresholdFailureAction)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        UsageThresholdFailureAction value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                UsageThresholdFailureAction.Hold => "hold",
                UsageThresholdFailureAction.Continue => "continue",
                _ => throw new DodoPaymentsInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
