using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Exceptions;

namespace DodoPayments.Client.Models.Subscriptions;

/// <summary>
/// The type of a trial: no trial, a free trial or a paid trial.
/// </summary>
[JsonConverter(typeof(TrialTypeConverter))]
public enum TrialType
{
    None,
    Free,
    Paid,
}

sealed class TrialTypeConverter : JsonConverter<TrialType>
{
    public override TrialType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "none" => TrialType.None,
            "free" => TrialType.Free,
            "paid" => TrialType.Paid,
            _ => (TrialType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TrialType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TrialType.None => "none",
                TrialType.Free => "free",
                TrialType.Paid => "paid",
                _ => throw new DodoPaymentsInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
