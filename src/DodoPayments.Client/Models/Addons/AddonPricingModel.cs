using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Exceptions;

namespace DodoPayments.Client.Models.Addons;

/// <summary>
/// The rule that calculates the line total of an add-on from its quantity.
/// </summary>
[JsonConverter(typeof(AddonPricingModelConverter))]
public enum AddonPricingModel
{
    Flat,
    Volume,
    Graduated,
}

sealed class AddonPricingModelConverter : JsonConverter<AddonPricingModel>
{
    public override AddonPricingModel Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "flat" => AddonPricingModel.Flat,
            "volume" => AddonPricingModel.Volume,
            "graduated" => AddonPricingModel.Graduated,
            _ => (AddonPricingModel)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        AddonPricingModel value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                AddonPricingModel.Flat => "flat",
                AddonPricingModel.Volume => "volume",
                AddonPricingModel.Graduated => "graduated",
                _ => throw new DodoPaymentsInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
