using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Exceptions;

namespace DodoPayments.Client.Models.UpsellJourneys;

/// <summary>
/// The state of an upsell journey.
/// </summary>
[JsonConverter(typeof(UpsellJourneyStatusConverter))]
public enum UpsellJourneyStatus
{
    Active,
    Completed,
    Expired,
}

sealed class UpsellJourneyStatusConverter : JsonConverter<UpsellJourneyStatus>
{
    public override UpsellJourneyStatus Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "active" => UpsellJourneyStatus.Active,
            "completed" => UpsellJourneyStatus.Completed,
            "expired" => UpsellJourneyStatus.Expired,
            _ => (UpsellJourneyStatus)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        UpsellJourneyStatus value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                UpsellJourneyStatus.Active => "active",
                UpsellJourneyStatus.Completed => "completed",
                UpsellJourneyStatus.Expired => "expired",
                _ => throw new DodoPaymentsInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
