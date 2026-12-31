using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Exceptions;

namespace DodoPayments.Client.Models.UpsellJourneys;

/// <summary>
/// The state of one offer in a journey.
/// </summary>
[JsonConverter(typeof(UpsellStepOutcomeConverter))]
public enum UpsellStepOutcome
{
    Shown,
    Skipped,
    Paying,
    Processing,
    Accepted,
    Declined,
    TimedOut,
    Failed,
}

sealed class UpsellStepOutcomeConverter : JsonConverter<UpsellStepOutcome>
{
    public override UpsellStepOutcome Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "shown" => UpsellStepOutcome.Shown,
            "skipped" => UpsellStepOutcome.Skipped,
            "paying" => UpsellStepOutcome.Paying,
            "processing" => UpsellStepOutcome.Processing,
            "accepted" => UpsellStepOutcome.Accepted,
            "declined" => UpsellStepOutcome.Declined,
            "timed_out" => UpsellStepOutcome.TimedOut,
            "failed" => UpsellStepOutcome.Failed,
            _ => (UpsellStepOutcome)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        UpsellStepOutcome value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                UpsellStepOutcome.Shown => "shown",
                UpsellStepOutcome.Skipped => "skipped",
                UpsellStepOutcome.Paying => "paying",
                UpsellStepOutcome.Processing => "processing",
                UpsellStepOutcome.Accepted => "accepted",
                UpsellStepOutcome.Declined => "declined",
                UpsellStepOutcome.TimedOut => "timed_out",
                UpsellStepOutcome.Failed => "failed",
                _ => throw new DodoPaymentsInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
