using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Exceptions;

namespace DodoPayments.Client.Models.Disputes.Evidences;

/// <summary>
/// The type of an evidence file.
/// </summary>
[JsonConverter(typeof(EvidenceFileTypeConverter))]
public enum EvidenceFileType
{
    Receipt,
    CustomerCommunication,
    ShippingDocumentation,
    ServiceDocumentation,
    RefundPolicy,
    CancellationPolicy,
    TermsOfService,
    AccessActivityLog,
    Other,
}

sealed class EvidenceFileTypeConverter : JsonConverter<EvidenceFileType>
{
    public override EvidenceFileType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "receipt" => EvidenceFileType.Receipt,
            "customer_communication" => EvidenceFileType.CustomerCommunication,
            "shipping_documentation" => EvidenceFileType.ShippingDocumentation,
            "service_documentation" => EvidenceFileType.ServiceDocumentation,
            "refund_policy" => EvidenceFileType.RefundPolicy,
            "cancellation_policy" => EvidenceFileType.CancellationPolicy,
            "terms_of_service" => EvidenceFileType.TermsOfService,
            "access_activity_log" => EvidenceFileType.AccessActivityLog,
            "other" => EvidenceFileType.Other,
            _ => (EvidenceFileType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        EvidenceFileType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                EvidenceFileType.Receipt => "receipt",
                EvidenceFileType.CustomerCommunication => "customer_communication",
                EvidenceFileType.ShippingDocumentation => "shipping_documentation",
                EvidenceFileType.ServiceDocumentation => "service_documentation",
                EvidenceFileType.RefundPolicy => "refund_policy",
                EvidenceFileType.CancellationPolicy => "cancellation_policy",
                EvidenceFileType.TermsOfService => "terms_of_service",
                EvidenceFileType.AccessActivityLog => "access_activity_log",
                EvidenceFileType.Other => "other",
                _ => throw new DodoPaymentsInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
