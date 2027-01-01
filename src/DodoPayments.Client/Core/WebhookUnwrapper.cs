using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using DodoPayments.Client.Exceptions;

namespace DodoPayments.Client.Core;

/// <summary>
/// Verifies and reads webhooks that follow https://www.standardwebhooks.com.
/// </summary>
static class WebhookUnwrapper
{
    const long ToleranceSeconds = 5 * 60;

    internal static void Verify(string body, NameValueCollection headers, string? key) =>
        Verify(
            body,
            headers.AllKeys.Select(name => new KeyValuePair<string, string[]?>(
                name ?? "",
                headers.GetValues(name)
            )),
            key
        );

    internal static void Verify<TValue>(
        string body,
        IEnumerable<KeyValuePair<string, TValue>> headers,
        string? key
    )
    {
        using HMACSHA256 hmac = new(DecodeKey(key));
        var id = Header(headers, "webhook-id");
        var timestamp = Header(headers, "webhook-timestamp");
        var signatures = Header(headers, "webhook-signature");

        if (
            !long.TryParse(
                timestamp,
                NumberStyles.None,
                CultureInfo.InvariantCulture,
                out var seconds
            )
            || Math.Abs(DateTimeOffset.UtcNow.ToUnixTimeSeconds() - seconds) > ToleranceSeconds
        )
        {
            throw new DodoPaymentsWebhookException(
                "The time of the webhook is more than 5 minutes from now"
            );
        }

        var expected = Convert.ToBase64String(
            hmac.ComputeHash(Encoding.UTF8.GetBytes($"{id}.{timestamp}.{body}"))
        );
        // Each signature is "v1,<base64>". A space separates them, or a comma when a proxy joined
        // several headers.
        var parts = signatures.Split([' ', ','], StringSplitOptions.RemoveEmptyEntries);
        for (var i = 1; i < parts.Length; i++)
        {
            if (parts[i - 1] == "v1" && FixedTimeEquals(parts[i], expected))
            {
                return;
            }
        }
        throw new DodoPaymentsWebhookException("The signature of the webhook is not valid");
    }

    internal static T Parse<T>(string body)
    {
        try
        {
            return JsonSerializer.Deserialize<T>(body, ModelBase.SerializerOptions)
                ?? throw new DodoPaymentsInvalidDataException("The webhook cannot be null");
        }
        catch (JsonException e)
        {
            throw new DodoPaymentsInvalidDataException("The webhook is not valid JSON", e);
        }
    }

    static byte[] DecodeKey(string? key)
    {
        try
        {
            var bytes = Convert.FromBase64String((key ?? "").Replace("whsec_", ""));
            if (bytes.Length > 0)
            {
                return bytes;
            }
        }
        catch (FormatException)
        {
            // The exception below does not contain the key.
        }
        throw new DodoPaymentsWebhookException("The webhook key is missing or is not valid");
    }

    static string Header<TValue>(IEnumerable<KeyValuePair<string, TValue>> headers, string name)
    {
        var values = headers
            .Where(header => string.Equals(header.Key, name, StringComparison.OrdinalIgnoreCase))
            .SelectMany(header =>
                header.Value as IEnumerable<string?> ?? [header.Value?.ToString()]
            );
        var value = string.Join(" ", values).Trim();
        return value != ""
            ? value
            : throw new DodoPaymentsWebhookException($"The '{name}' header is missing");
    }

    // .NET Standard 2.0 has no CryptographicOperations.
    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
    static bool FixedTimeEquals(string left, string right)
    {
        var difference = left.Length ^ right.Length;
        for (var i = 0; i < left.Length && i < right.Length; i++)
        {
            difference |= left[i] ^ right[i];
        }
        return difference == 0;
    }
}
