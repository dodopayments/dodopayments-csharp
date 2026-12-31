using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Exceptions;

namespace DodoPayments.Client.Models.UpsellFunnels;

/// <summary>
/// The status of an upsell funnel. Only a live funnel shows offers.
/// </summary>
[JsonConverter(typeof(UpsellFunnelStatusConverter))]
public enum UpsellFunnelStatus
{
    Draft,
    Live,
    Archived,
}

sealed class UpsellFunnelStatusConverter : JsonConverter<UpsellFunnelStatus>
{
    public override UpsellFunnelStatus Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "draft" => UpsellFunnelStatus.Draft,
            "live" => UpsellFunnelStatus.Live,
            "archived" => UpsellFunnelStatus.Archived,
            _ => (UpsellFunnelStatus)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        UpsellFunnelStatus value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                UpsellFunnelStatus.Draft => "draft",
                UpsellFunnelStatus.Live => "live",
                UpsellFunnelStatus.Archived => "archived",
                _ => throw new DodoPaymentsInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
