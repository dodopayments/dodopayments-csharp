using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Exceptions;

namespace DodoPayments.Client.Models.Me;

/// <summary>
/// The kind of credential that a bearer token is.
/// </summary>
[JsonConverter(typeof(CredentialKindConverter))]
public enum CredentialKind
{
    ApiKey,
    OAuth,
    Workload,
}

sealed class CredentialKindConverter : JsonConverter<CredentialKind>
{
    public override CredentialKind Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "api_key" => CredentialKind.ApiKey,
            "oauth" => CredentialKind.OAuth,
            "workload" => CredentialKind.Workload,
            _ => (CredentialKind)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CredentialKind value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CredentialKind.ApiKey => "api_key",
                CredentialKind.OAuth => "oauth",
                CredentialKind.Workload => "workload",
                _ => throw new DodoPaymentsInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
