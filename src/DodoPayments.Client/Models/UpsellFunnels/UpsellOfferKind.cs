using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Exceptions;

namespace DodoPayments.Client.Models.UpsellFunnels;

/// <summary>
/// `purchase` sells one more product. `upgrade` replaces the subscription of the
/// first payment.
/// </summary>
[JsonConverter(typeof(UpsellOfferKindConverter))]
public enum UpsellOfferKind
{
    Purchase,
    Upgrade,
}

sealed class UpsellOfferKindConverter : JsonConverter<UpsellOfferKind>
{
    public override UpsellOfferKind Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "purchase" => UpsellOfferKind.Purchase,
            "upgrade" => UpsellOfferKind.Upgrade,
            _ => (UpsellOfferKind)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        UpsellOfferKind value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                UpsellOfferKind.Purchase => "purchase",
                UpsellOfferKind.Upgrade => "upgrade",
                _ => throw new DodoPaymentsInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
