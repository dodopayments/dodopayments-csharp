using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Exceptions;

namespace DodoPayments.Client.Models.UpsellFunnels;

/// <summary>
/// The kind of item that `ref_id` of a trigger names.
/// </summary>
[JsonConverter(typeof(UpsellTriggerScopeConverter))]
public enum UpsellTriggerScope
{
    Product,
    Collection,
}

sealed class UpsellTriggerScopeConverter : JsonConverter<UpsellTriggerScope>
{
    public override UpsellTriggerScope Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "product" => UpsellTriggerScope.Product,
            "collection" => UpsellTriggerScope.Collection,
            _ => (UpsellTriggerScope)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        UpsellTriggerScope value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                UpsellTriggerScope.Product => "product",
                UpsellTriggerScope.Collection => "collection",
                _ => throw new DodoPaymentsInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
