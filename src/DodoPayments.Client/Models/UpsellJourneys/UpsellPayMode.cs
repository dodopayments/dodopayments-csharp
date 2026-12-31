using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Exceptions;

namespace DodoPayments.Client.Models.UpsellJourneys;

/// <summary>
/// How the customer pays for an offer.
/// </summary>
[JsonConverter(typeof(UpsellPayModeConverter))]
public enum UpsellPayMode
{
    OneClick,
    Wallet,
    Form,
}

sealed class UpsellPayModeConverter : JsonConverter<UpsellPayMode>
{
    public override UpsellPayMode Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "one_click" => UpsellPayMode.OneClick,
            "wallet" => UpsellPayMode.Wallet,
            "form" => UpsellPayMode.Form,
            _ => (UpsellPayMode)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        UpsellPayMode value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                UpsellPayMode.OneClick => "one_click",
                UpsellPayMode.Wallet => "wallet",
                UpsellPayMode.Form => "form",
                _ => throw new DodoPaymentsInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
