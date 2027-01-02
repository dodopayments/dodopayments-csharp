using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using DodoPayments.Client;
using DodoPayments.Client.Exceptions;

namespace DodoPayments.Client.Tests;

public class WebhooksTest
{
    static readonly JsonElement _vectors = JsonSerializer.Deserialize<JsonElement>(
        """
        {
          "description": "Webhook test vectors that all SDKs share. Sign at test time. {timestamp} is now plus timestamp_offset_seconds, in Unix seconds. {signature} is 'v1,' and the base64 HMAC-SHA256 of '<webhook-id>.<timestamp>.<payload>' with the key. {wrong_signature} is the same for a payload of 'other'. headers is a list of header lines: a name can occur twice. valid: unwrap returns the event, otherwise it raises the verification error. known_event: false means that the type is not in the SDK, so the event must not get the class of another event.",
          "key": "whsec_MfKQ9r8GKYqrTwjUPD8ILPZIo2LaLaSw",
          "payload": "{\"business_id\":\"bus_1\",\"data\":{\"abandoned_at\":\"2026-12-01T10:00:00Z\",\"abandonment_reason\":\"payment_failed\",\"brand_id\":\"brand_1\",\"customer_id\":\"cus_1\",\"payment_id\":\"pay_1\",\"status\":\"abandoned\"},\"timestamp\":\"2026-12-01T10:00:00Z\",\"type\":\"abandoned_checkout.detected\"}",
          "cases": [
            {
              "name": "valid",
              "timestamp_offset_seconds": 0,
              "headers": [["webhook-id", "msg_1"], ["webhook-timestamp", "{timestamp}"], ["webhook-signature", "{signature}"]],
              "valid": true
            },
            {
              "name": "wrong signature",
              "timestamp_offset_seconds": 0,
              "headers": [["webhook-id", "msg_1"], ["webhook-timestamp", "{timestamp}"], ["webhook-signature", "{wrong_signature}"]],
              "valid": false
            },
            {
              "name": "signature without a version",
              "timestamp_offset_seconds": 0,
              "headers": [["webhook-id", "msg_1"], ["webhook-timestamp", "{timestamp}"], ["webhook-signature", "invalid"]],
              "valid": false
            },
            {
              "name": "old timestamp",
              "timestamp_offset_seconds": -600,
              "headers": [["webhook-id", "msg_1"], ["webhook-timestamp", "{timestamp}"], ["webhook-signature", "{signature}"]],
              "valid": false
            },
            {
              "name": "several signatures",
              "timestamp_offset_seconds": 0,
              "headers": [["webhook-id", "msg_1"], ["webhook-timestamp", "{timestamp}"], ["webhook-signature", "{wrong_signature} {signature}"]],
              "valid": true
            },
            {
              "name": "several signatures, all wrong",
              "timestamp_offset_seconds": 0,
              "headers": [["webhook-id", "msg_1"], ["webhook-timestamp", "{timestamp}"], ["webhook-signature", "{wrong_signature} {wrong_signature}"]],
              "valid": false
            },
            {
              "name": "title case",
              "timestamp_offset_seconds": 0,
              "headers": [["Webhook-Id", "msg_1"], ["Webhook-Timestamp", "{timestamp}"], ["Webhook-Signature", "{signature}"]],
              "valid": true
            },
            {
              "name": "upper case",
              "timestamp_offset_seconds": 0,
              "headers": [["WEBHOOK-ID", "msg_1"], ["WEBHOOK-TIMESTAMP", "{timestamp}"], ["WEBHOOK-SIGNATURE", "{signature}"]],
              "valid": true
            },
            {
              "name": "split header, valid signature last",
              "timestamp_offset_seconds": 0,
              "headers": [["webhook-id", "msg_1"], ["webhook-timestamp", "{timestamp}"], ["webhook-signature", "{wrong_signature}"], ["webhook-signature", "{signature}"]],
              "valid": true
            },
            {
              "name": "split header, valid signature first",
              "timestamp_offset_seconds": 0,
              "headers": [["webhook-id", "msg_1"], ["webhook-timestamp", "{timestamp}"], ["webhook-signature", "{signature}"], ["webhook-signature", "{wrong_signature}"]],
              "valid": true
            },
            {
              "name": "folded header, comma and space",
              "timestamp_offset_seconds": 0,
              "headers": [["webhook-id", "msg_1"], ["webhook-timestamp", "{timestamp}"], ["webhook-signature", "{wrong_signature}, {signature}"]],
              "valid": true
            },
            {
              "name": "folded header, comma",
              "timestamp_offset_seconds": 0,
              "headers": [["webhook-id", "msg_1"], ["webhook-timestamp", "{timestamp}"], ["webhook-signature", "{wrong_signature},{signature}"]],
              "valid": true
            },
            {
              "name": "folded header, all wrong",
              "timestamp_offset_seconds": 0,
              "headers": [["webhook-id", "msg_1"], ["webhook-timestamp", "{timestamp}"], ["webhook-signature", "{wrong_signature}, {wrong_signature}"]],
              "valid": false
            },
            {
              "name": "missing id",
              "timestamp_offset_seconds": 0,
              "headers": [["webhook-timestamp", "{timestamp}"], ["webhook-signature", "{signature}"]],
              "valid": false
            },
            {
              "name": "missing timestamp",
              "timestamp_offset_seconds": 0,
              "headers": [["webhook-id", "msg_1"], ["webhook-signature", "{signature}"]],
              "valid": false
            },
            {
              "name": "missing signature",
              "timestamp_offset_seconds": 0,
              "headers": [["webhook-id", "msg_1"], ["webhook-timestamp", "{timestamp}"]],
              "valid": false
            },
            {
              "name": "unknown event type",
              "timestamp_offset_seconds": 0,
              "headers": [["webhook-id", "msg_1"], ["webhook-timestamp", "{timestamp}"], ["webhook-signature", "{signature}"]],
              "payload": "{\"business_id\":\"bus_1\",\"data\":{\"id\":\"obj_1\"},\"timestamp\":\"2026-12-01T10:00:00Z\",\"type\":\"brand.new_event\"}",
              "valid": true,
              "known_event": false
            }
          ]
        }
        """
    );

    static string Key => _vectors.GetProperty("key").GetString()!;

    public static TheoryData<string, string> Cases
    {
        get
        {
            TheoryData<string, string> cases = [];
            foreach (var vector in _vectors.GetProperty("cases").EnumerateArray())
            {
                foreach (var type in HeaderTypes)
                {
                    cases.Add(vector.GetProperty("name").GetString()!, type);
                }
            }
            return cases;
        }
    }

    static readonly string[] HeaderTypes =
    [
        "pairs",
        "dictionary of arrays",
        "HttpHeaders",
        "NameValueCollection",
    ];

    static JsonElement Vector(string name) =>
        _vectors
            .GetProperty("cases")
            .EnumerateArray()
            .Single(vector => vector.GetProperty("name").GetString() == name);

    static string Body(JsonElement vector) =>
        (
            vector.TryGetProperty("payload", out var payload)
                ? payload
                : _vectors.GetProperty("payload")
        ).GetString()!;

    static List<KeyValuePair<string, string>> Headers(JsonElement vector)
    {
        var offset = vector.GetProperty("timestamp_offset_seconds").GetInt32();
        var timestamp = DateTimeOffset
            .UtcNow.AddSeconds(offset)
            .ToUnixTimeSeconds()
            .ToString(CultureInfo.InvariantCulture);
        using HMACSHA256 hmac = new(Convert.FromBase64String(Key.Replace("whsec_", "")));
        string Sign(string body) =>
            "v1,"
            + Convert.ToBase64String(
                hmac.ComputeHash(Encoding.UTF8.GetBytes($"msg_1.{timestamp}.{body}"))
            );
        return
        [
            .. vector
                .GetProperty("headers")
                .EnumerateArray()
                .Select(header => new KeyValuePair<string, string>(
                    header[0].GetString()!,
                    header[1]
                        .GetString()!
                        .Replace("{timestamp}", timestamp)
                        .Replace("{signature}", Sign(Body(vector)))
                        .Replace("{wrong_signature}", Sign("other"))
                )),
        ];
    }

    static (object? Value, JsonElement Json) Unwrap(
        string body,
        List<KeyValuePair<string, string>> headers,
        string type
    )
    {
        DodoPaymentsClient client = new() { WebhookKey = Key };
        switch (type)
        {
            case "pairs":
            {
                var webhookEvent = client.Webhooks.Unwrap(body, headers);
                return (webhookEvent.Value, webhookEvent.Json);
            }
            case "dictionary of arrays":
            {
                var webhookEvent = client.Webhooks.Unwrap(
                    body,
                    headers
                        .GroupBy(header => header.Key, header => header.Value)
                        .ToDictionary(group => group.Key, group => group.ToArray())
                );
                return (webhookEvent.Value, webhookEvent.Json);
            }
            case "HttpHeaders":
            {
                using HttpRequestMessage request = new();
                foreach (var header in headers)
                {
                    request.Headers.TryAddWithoutValidation(header.Key, header.Value);
                }
                var webhookEvent = client.Webhooks.Unwrap(body, request.Headers);
                return (webhookEvent.Value, webhookEvent.Json);
            }
            default:
            {
                NameValueCollection collection = [];
                foreach (var header in headers)
                {
                    collection.Add(header.Key, header.Value);
                }
                var webhookEvent = client.Webhooks.Unwrap(body, collection);
                return (webhookEvent.Value, webhookEvent.Json);
            }
        }
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void Unwrap_FollowsTheSharedVectors(string name, string headerType)
    {
        var vector = Vector(name);
        var body = Body(vector);
        var headers = Headers(vector);

        if (!vector.GetProperty("valid").GetBoolean())
        {
            Assert.Throws<DodoPaymentsWebhookException>(() =>
            {
                Unwrap(body, headers, headerType);
            });
            return;
        }

        var (value, json) = Unwrap(body, headers, headerType);

        var isKnown =
            !vector.TryGetProperty("known_event", out var knownEvent) || knownEvent.GetBoolean();
        Assert.Equal(isKnown, value != null);
        Assert.True(JsonElement.DeepEquals(JsonSerializer.Deserialize<JsonElement>(body), json));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("whsec_")]
    [InlineData("whsec_not base64")]
    public void Unwrap_NeedsAKey(string? key)
    {
        var vector = Vector("valid");
        DodoPaymentsClient client = new() { WebhookKey = key };

        var exception = Assert.Throws<DodoPaymentsWebhookException>(() =>
        {
            client.Webhooks.Unwrap(Body(vector), Headers(vector));
        });

        Assert.Equal("The webhook key is missing or is not valid", exception.Message);
    }

    [Fact]
    public void Unwrap_PrefersTheKeyOfTheCall()
    {
        var vector = Vector("valid");
        DodoPaymentsClient client = new() { WebhookKey = "whsec_b3RoZXI=" };

        Assert.NotNull(client.Webhooks.Unwrap(Body(vector), Headers(vector), Key).Value);
        Assert.Throws<DodoPaymentsWebhookException>(() =>
        {
            client.Webhooks.Unwrap(Body(vector), Headers(vector));
        });
    }

    [Fact]
    public void UnsafeUnwrap_NeedsNoKeyAndNoHeaders()
    {
        DodoPaymentsClient client = new() { WebhookKey = null };

        Assert.NotNull(client.Webhooks.UnsafeUnwrap(Body(Vector("valid"))).Value);
        Assert.Null(client.Webhooks.UnsafeUnwrap(Body(Vector("unknown event type"))).Value);
    }

    [Theory]
    [InlineData("not JSON")]
    [InlineData("null")]
    public void UnsafeUnwrap_ThrowsWhenTheBodyIsNotAnEvent(string body)
    {
        Assert.Throws<DodoPaymentsInvalidDataException>(() =>
        {
            new DodoPaymentsClient().Webhooks.UnsafeUnwrap(body);
        });
    }
}
