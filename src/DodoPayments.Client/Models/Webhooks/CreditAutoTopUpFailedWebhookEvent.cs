using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;
using DodoPayments.Client.Models.Misc;

namespace DodoPayments.Client.Models.Webhooks;

[JsonConverter(
    typeof(JsonModelConverter<
        CreditAutoTopUpFailedWebhookEvent,
        CreditAutoTopUpFailedWebhookEventFromRaw
    >)
)]
public sealed record class CreditAutoTopUpFailedWebhookEvent : JsonModel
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
    /// Webhook payload for credit.auto_top_up.succeeded and credit.auto_top_up.failed events
    /// </summary>
    public required CreditAutoTopUpFailedWebhookEventData Data
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<CreditAutoTopUpFailedWebhookEventData>("data");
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
                JsonSerializer.SerializeToElement("credit.auto_top_up.failed")
            )
        )
        {
            throw new DodoPaymentsInvalidDataException("Invalid value given for constant");
        }
    }

    public CreditAutoTopUpFailedWebhookEvent()
    {
        this.Type = JsonSerializer.SerializeToElement("credit.auto_top_up.failed");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CreditAutoTopUpFailedWebhookEvent(
        CreditAutoTopUpFailedWebhookEvent creditAutoTopUpFailedWebhookEvent
    )
        : base(creditAutoTopUpFailedWebhookEvent) { }
#pragma warning restore CS8618

    public CreditAutoTopUpFailedWebhookEvent(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("credit.auto_top_up.failed");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CreditAutoTopUpFailedWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CreditAutoTopUpFailedWebhookEventFromRaw.FromRawUnchecked"/>
    public static CreditAutoTopUpFailedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CreditAutoTopUpFailedWebhookEventFromRaw : IFromRawJson<CreditAutoTopUpFailedWebhookEvent>
{
    /// <inheritdoc/>
    public CreditAutoTopUpFailedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CreditAutoTopUpFailedWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// Webhook payload for credit.auto_top_up.succeeded and credit.auto_top_up.failed events
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        CreditAutoTopUpFailedWebhookEventData,
        CreditAutoTopUpFailedWebhookEventDataFromRaw
    >)
)]
public sealed record class CreditAutoTopUpFailedWebhookEventData : JsonModel
{
    /// <summary>
    /// Brand id of the subscription
    /// </summary>
    public required string BrandID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("brand_id");
        }
        init { this._rawData.Set("brand_id", value); }
    }

    public required string CreditEntitlementID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("credit_entitlement_id");
        }
        init { this._rawData.Set("credit_entitlement_id", value); }
    }

    public required string CreditEntitlementName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("credit_entitlement_name");
        }
        init { this._rawData.Set("credit_entitlement_name", value); }
    }

    public required string CustomerID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("customer_id");
        }
        init { this._rawData.Set("customer_id", value); }
    }

    public required string SubscriptionID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("subscription_id");
        }
        init { this._rawData.Set("subscription_id", value); }
    }

    /// <summary>
    /// The charged amount in minor units of `currency`.
    /// </summary>
    public int? Amount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("amount");
        }
        init { this._rawData.Set("amount", value); }
    }

    /// <summary>
    /// The credits of the refill. Null when no charge was written.
    /// </summary>
    public string? Credits
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("credits");
        }
        init { this._rawData.Set("credits", value); }
    }

    public ApiEnum<string, Currency>? Currency
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, Currency>>("currency");
        }
        init { this._rawData.Set("currency", value); }
    }

    /// <summary>
    /// The reason of the processor for a failed charge.
    /// </summary>
    public string? FailureReason
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("failure_reason");
        }
        init { this._rawData.Set("failure_reason", value); }
    }

    public string? InvoiceID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("invoice_id");
        }
        init { this._rawData.Set("invoice_id", value); }
    }

    public string? PaymentID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("payment_id");
        }
        init { this._rawData.Set("payment_id", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.BrandID;
        _ = this.CreditEntitlementID;
        _ = this.CreditEntitlementName;
        _ = this.CustomerID;
        _ = this.SubscriptionID;
        _ = this.Amount;
        _ = this.Credits;
        this.Currency?.Validate();
        _ = this.FailureReason;
        _ = this.InvoiceID;
        _ = this.PaymentID;
    }

    public CreditAutoTopUpFailedWebhookEventData() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CreditAutoTopUpFailedWebhookEventData(
        CreditAutoTopUpFailedWebhookEventData creditAutoTopUpFailedWebhookEventData
    )
        : base(creditAutoTopUpFailedWebhookEventData) { }
#pragma warning restore CS8618

    public CreditAutoTopUpFailedWebhookEventData(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CreditAutoTopUpFailedWebhookEventData(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CreditAutoTopUpFailedWebhookEventDataFromRaw.FromRawUnchecked"/>
    public static CreditAutoTopUpFailedWebhookEventData FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CreditAutoTopUpFailedWebhookEventDataFromRaw
    : IFromRawJson<CreditAutoTopUpFailedWebhookEventData>
{
    /// <inheritdoc/>
    public CreditAutoTopUpFailedWebhookEventData FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CreditAutoTopUpFailedWebhookEventData.FromRawUnchecked(rawData);
}
