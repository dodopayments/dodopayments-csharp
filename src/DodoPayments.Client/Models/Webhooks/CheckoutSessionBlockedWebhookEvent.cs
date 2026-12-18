using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;

namespace DodoPayments.Client.Models.Webhooks;

[JsonConverter(
    typeof(JsonModelConverter<
        CheckoutSessionBlockedWebhookEvent,
        CheckoutSessionBlockedWebhookEventFromRaw
    >)
)]
public sealed record class CheckoutSessionBlockedWebhookEvent : JsonModel
{
    /// <summary>
    /// The business identifier
    /// </summary>
    public required string BusinessID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("business_id");
        }
        init { this._rawData.Set("business_id", value); }
    }

    /// <summary>
    /// The payload of a `checkout_session.blocked` webhook.
    /// </summary>
    public required CheckoutSessionBlockedWebhookEventData Data
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<CheckoutSessionBlockedWebhookEventData>("data");
        }
        init { this._rawData.Set("data", value); }
    }

    /// <summary>
    /// The timestamp of when the event occurred
    /// </summary>
    public required DateTimeOffset Timestamp
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("timestamp");
        }
        init { this._rawData.Set("timestamp", value); }
    }

    /// <summary>
    /// The event type
    /// </summary>
    public JsonElement Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.BusinessID;
        this.Data.Validate();
        _ = this.Timestamp;
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("checkout_session.blocked")
            )
        )
        {
            throw new DodoPaymentsInvalidDataException("Invalid value given for constant");
        }
    }

    public CheckoutSessionBlockedWebhookEvent()
    {
        this.Type = JsonSerializer.SerializeToElement("checkout_session.blocked");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CheckoutSessionBlockedWebhookEvent(
        CheckoutSessionBlockedWebhookEvent checkoutSessionBlockedWebhookEvent
    )
        : base(checkoutSessionBlockedWebhookEvent) { }
#pragma warning restore CS8618

    public CheckoutSessionBlockedWebhookEvent(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("checkout_session.blocked");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CheckoutSessionBlockedWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CheckoutSessionBlockedWebhookEventFromRaw.FromRawUnchecked"/>
    public static CheckoutSessionBlockedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CheckoutSessionBlockedWebhookEventFromRaw : IFromRawJson<CheckoutSessionBlockedWebhookEvent>
{
    /// <inheritdoc/>
    public CheckoutSessionBlockedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CheckoutSessionBlockedWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The payload of a `checkout_session.blocked` webhook.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        CheckoutSessionBlockedWebhookEventData,
        CheckoutSessionBlockedWebhookEventDataFromRaw
    >)
)]
public sealed record class CheckoutSessionBlockedWebhookEventData : JsonModel
{
    public required string CheckoutSessionID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("checkout_session_id");
        }
        init { this._rawData.Set("checkout_session_id", value); }
    }

    /// <summary>
    /// The reason that the checkout cannot start a live payment.
    /// </summary>
    public required string Message
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("message");
        }
        init { this._rawData.Set("message", value); }
    }

    /// <summary>
    /// The origin host that the session has when Dodo Payments sends the webhook.
    /// When the host of `return_url` is the reason, it is that host, and `message`
    /// tells this. Null when the checkout has no host, or has a host of Dodo Payments,
    /// a host of a site for links (for example `l.instagram.com`) or a private address.
    /// After the refusal, a page load from a different site can set the host, if
    /// the session had no host or a host of Dodo Payments.
    /// </summary>
    public string? Domain
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("domain");
        }
        init { this._rawData.Set("domain", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.CheckoutSessionID;
        _ = this.Message;
        _ = this.Domain;
    }

    public CheckoutSessionBlockedWebhookEventData() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CheckoutSessionBlockedWebhookEventData(
        CheckoutSessionBlockedWebhookEventData checkoutSessionBlockedWebhookEventData
    )
        : base(checkoutSessionBlockedWebhookEventData) { }
#pragma warning restore CS8618

    public CheckoutSessionBlockedWebhookEventData(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CheckoutSessionBlockedWebhookEventData(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CheckoutSessionBlockedWebhookEventDataFromRaw.FromRawUnchecked"/>
    public static CheckoutSessionBlockedWebhookEventData FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CheckoutSessionBlockedWebhookEventDataFromRaw
    : IFromRawJson<CheckoutSessionBlockedWebhookEventData>
{
    /// <inheritdoc/>
    public CheckoutSessionBlockedWebhookEventData FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CheckoutSessionBlockedWebhookEventData.FromRawUnchecked(rawData);
}
