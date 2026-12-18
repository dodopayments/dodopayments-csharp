using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Exceptions;

namespace DodoPayments.Client.Models.Addons;

/// <summary>
/// When an add-on bills while its subscription is in a trial. Outside a trial, both
/// settings bill as a normal add-on.
/// </summary>
[JsonConverter(typeof(AddonTrialBillingConverter))]
public enum AddonTrialBilling
{
    AtTrialEnd,
    Upfront,
}

sealed class AddonTrialBillingConverter : JsonConverter<AddonTrialBilling>
{
    public override AddonTrialBilling Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "at_trial_end" => AddonTrialBilling.AtTrialEnd,
            "upfront" => AddonTrialBilling.Upfront,
            _ => (AddonTrialBilling)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        AddonTrialBilling value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                AddonTrialBilling.AtTrialEnd => "at_trial_end",
                AddonTrialBilling.Upfront => "upfront",
                _ => throw new DodoPaymentsInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
