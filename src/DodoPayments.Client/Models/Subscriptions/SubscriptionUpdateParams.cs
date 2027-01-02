using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;
using DodoPayments.Client.Models.CreditEntitlements;
using DodoPayments.Client.Models.Misc;
using Payments = DodoPayments.Client.Models.Payments;

namespace DodoPayments.Client.Models.Subscriptions;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public record class SubscriptionUpdateParams : ParamsBase
{
    readonly JsonDictionary _rawBodyData = new();
    public IReadOnlyDictionary<string, JsonElement> RawBodyData
    {
        get { return this._rawBodyData.Freeze(); }
    }

    public string? SubscriptionID { get; init; }

    public Payments::BillingAddress? Billing
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<Payments::BillingAddress>("billing");
        }
        init { this._rawBodyData.Set("billing", value); }
    }

    /// <summary>
    /// When set, the subscription will remain active until the end of billing period
    ///
    /// <para>An on-demand subscription has no next billing date. For it, `true` fails
    /// with 400, unless the same request sends `disable_on_demand`. `false` removes
    /// a scheduled cancel. To cancel an on-demand subscription now, send `status: cancelled`.</para>
    /// </summary>
    public bool? CancelAtNextBillingDate
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<bool>("cancel_at_next_billing_date");
        }
        init { this._rawBodyData.Set("cancel_at_next_billing_date", value); }
    }

    public ApiEnum<string, CancelReason>? CancelReason
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<ApiEnum<string, CancelReason>>(
                "cancel_reason"
            );
        }
        init { this._rawBodyData.Set("cancel_reason", value); }
    }

    /// <summary>
    /// Free-text cancellation comment (only valid when cancelling or scheduling cancellation).
    /// </summary>
    public string? CancellationComment
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("cancellation_comment");
        }
        init { this._rawBodyData.Set("cancellation_comment", value); }
    }

    /// <summary>
    /// Customer-supplied churn reason (only valid when cancelling or scheduling cancellation).
    /// </summary>
    public ApiEnum<string, CancellationFeedback>? CancellationFeedback
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<ApiEnum<string, CancellationFeedback>>(
                "cancellation_feedback"
            );
        }
        init { this._rawBodyData.Set("cancellation_feedback", value); }
    }

    /// <summary>
    /// Update credit entitlement cart settings
    /// </summary>
    public IReadOnlyList<CreditEntitlementCart>? CreditEntitlementCart
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<ImmutableArray<CreditEntitlementCart>>(
                "credit_entitlement_cart"
            );
        }
        init
        {
            this._rawBodyData.Set<ImmutableArray<CreditEntitlementCart>?>(
                "credit_entitlement_cart",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Optional business / legal name associated with the tax id. When provided
    /// together with a valid tax id for a B2B subscription, this name is rendered
    /// on the invoice instead of the customer's personal name. Send `null` to explicitly
    /// clear the business name.
    /// </summary>
    public string? CustomerBusinessName
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("customer_business_name");
        }
        init { this._rawBodyData.Set("customer_business_name", value); }
    }

    public string? CustomerName
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("customer_name");
        }
        init { this._rawBodyData.Set("customer_name", value); }
    }

    public DisableOnDemand? DisableOnDemand
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<DisableOnDemand>("disable_on_demand");
        }
        init { this._rawBodyData.Set("disable_on_demand", value); }
    }

    /// <summary>
    /// Arbitrary key-value metadata. Values can be string, integer, number, or boolean.
    /// </summary>
    public IReadOnlyDictionary<string, MetadataItem>? Metadata
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<FrozenDictionary<string, MetadataItem>>(
                "metadata"
            );
        }
        init
        {
            this._rawBodyData.Set<FrozenDictionary<string, MetadataItem>?>(
                "metadata",
                value == null ? null : FrozenDictionary.ToFrozenDictionary(value)
            );
        }
    }

    public DateTimeOffset? NextBillingDate
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<DateTimeOffset>("next_billing_date");
        }
        init { this._rawBodyData.Set("next_billing_date", value); }
    }

    /// <summary>
    /// Removed. Use `status: paused` to pause and `status: active` to resume. This
    /// field always fails with 422, so a caller still on it gets a loud error instead
    /// of a silent no-op.
    /// </summary>
    public bool? Pause
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<bool>("pause");
        }
        init { this._rawBodyData.Set("pause", value); }
    }

    /// <summary>
    /// `true` pauses the subscription at `next_billing_date`, the end of the paid
    /// period. `false` removes the scheduled pause and its resume date. Send it alone,
    /// or with `resumes_at`.
    /// </summary>
    public bool? PauseAtNextBillingDate
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<bool>("pause_at_next_billing_date");
        }
        init { this._rawBodyData.Set("pause_at_next_billing_date", value); }
    }

    /// <summary>
    /// The date of the automatic resume. On the resume date, the subscription becomes
    /// `active` again and starts a new period. `null` removes the date. No field
    /// keeps the current value.
    ///
    /// <para>Send it with `pause_at_next_billing_date: true`, with `status: paused`,
    /// or alone for a subscription that is paused or has a scheduled pause.</para>
    /// </summary>
    public DateTimeOffset? ResumesAt
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<DateTimeOffset>("resumes_at");
        }
        init { this._rawBodyData.Set("resumes_at", value); }
    }

    /// <summary>
    /// Set to `cancelled` to cancel the subscription. See `cancel_reason`, `cancellation_feedback`,
    /// `cancellation_comment`, and `cancel_at_next_billing_date` for cancellation options.
    ///
    /// <para>Set to `paused` to pause an active subscription. Set to `active` to
    /// resume a `paused` subscription. `active` also resumes an `on_hold` subscription
    /// that has an unpaid pause invoice. This voids that invoice.</para>
    ///
    /// <para>Send `paused` or `active` alone. A request that combines either with
    /// any other field fails with 422. `cancelled` is not exclusive this way — see
    /// `cancel_reason` and friends below.</para>
    /// </summary>
    public ApiEnum<string, SubscriptionStatus>? Status
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<ApiEnum<string, SubscriptionStatus>>(
                "status"
            );
        }
        init { this._rawBodyData.Set("status", value); }
    }

    /// <summary>
    /// New number of `subscription_period_interval` units the subscription entitlement
    /// should span. Used together with `subscription_period_interval` to extend
    /// the subscription period. The resulting period must not be shorter than the
    /// current one (this endpoint only extends).
    /// </summary>
    public int? SubscriptionPeriodCount
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<int>("subscription_period_count");
        }
        init { this._rawBodyData.Set("subscription_period_count", value); }
    }

    /// <summary>
    /// New interval unit for the subscription period. When changing the period, this
    /// may be supplied alongside `subscription_period_count`; if omitted the existing
    /// interval is retained.
    /// </summary>
    public ApiEnum<string, TimeInterval>? SubscriptionPeriodInterval
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<ApiEnum<string, TimeInterval>>(
                "subscription_period_interval"
            );
        }
        init { this._rawBodyData.Set("subscription_period_interval", value); }
    }

    public string? TaxID
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("tax_id");
        }
        init { this._rawBodyData.Set("tax_id", value); }
    }

    /// <summary>
    /// When the unbilled usage reaches this amount, Dodo Payments charges the unbilled
    /// usage at once. Represented in the lowest denomination of the subscription
    /// currency. `null` removes the usage threshold. No field keeps the current value.
    /// </summary>
    public long? UsageThresholdAmount
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<long>("usage_threshold_amount");
        }
        init { this._rawBodyData.Set("usage_threshold_amount", value); }
    }

    /// <summary>
    /// The subscription status after a failed threshold payment. The subscription
    /// must have a usage threshold. No field keeps the current value.
    /// </summary>
    public ApiEnum<string, UsageThresholdFailureAction>? UsageThresholdFailureAction
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<ApiEnum<string, UsageThresholdFailureAction>>(
                "usage_threshold_failure_action"
            );
        }
        init { this._rawBodyData.Set("usage_threshold_failure_action", value); }
    }

    public SubscriptionUpdateParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionUpdateParams(SubscriptionUpdateParams subscriptionUpdateParams)
        : base(subscriptionUpdateParams)
    {
        this.SubscriptionID = subscriptionUpdateParams.SubscriptionID;

        this._rawBodyData = new(subscriptionUpdateParams._rawBodyData);
    }
#pragma warning restore CS8618

    public SubscriptionUpdateParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionUpdateParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        FrozenDictionary<string, JsonElement> rawBodyData,
        string subscriptionID
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
        this.SubscriptionID = subscriptionID;
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static SubscriptionUpdateParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData,
        string subscriptionID
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            FrozenDictionary.ToFrozenDictionary(rawBodyData),
            subscriptionID
        );
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(
                new Dictionary<string, JsonElement>()
                {
                    ["SubscriptionID"] = JsonSerializer.SerializeToElement(this.SubscriptionID),
                    ["HeaderData"] = FriendlyJsonPrinter.PrintValue(
                        JsonSerializer.SerializeToElement(this._rawHeaderData.Freeze())
                    ),
                    ["QueryData"] = FriendlyJsonPrinter.PrintValue(
                        JsonSerializer.SerializeToElement(this._rawQueryData.Freeze())
                    ),
                    ["BodyData"] = FriendlyJsonPrinter.PrintValue(this._rawBodyData.Freeze()),
                }
            ),
            ModelBase.ToStringSerializerOptions
        );

    public virtual bool Equals(SubscriptionUpdateParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return (this.SubscriptionID?.Equals(other.SubscriptionID) ?? other.SubscriptionID == null)
            && this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData)
            && this._rawBodyData.Equals(other._rawBodyData);
    }

    public override Uri Url(ClientOptions options)
    {
        return new UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/')
                + string.Format(
                    "/subscriptions/{0}",
                    ParamsBase.PathSegment(nameof(this.SubscriptionID), this.SubscriptionID)
                )
        )
        {
            Query = this.QueryString(options),
        }.Uri;
    }

    internal override HttpContent? BodyContent()
    {
        return new StringContent(
            JsonSerializer.Serialize(this.RawBodyData, ModelBase.SerializerOptions),
            Encoding.UTF8,
            "application/json"
        );
    }

    internal override void AddHeadersToRequest(HttpRequestMessage request, ClientOptions options)
    {
        ParamsBase.AddDefaultHeaders(request, options);
        foreach (var item in this.RawHeaderData)
        {
            ParamsBase.AddHeaderElementToRequest(request, item.Key, item.Value);
        }
    }

    public override int GetHashCode()
    {
        return 0;
    }
}

[JsonConverter(typeof(CancelReasonConverter))]
public enum CancelReason
{
    CancelledByCustomer,
    CancelledByMerchant,
    CancelledByMerchantSendDunning,
    CancelledByMerchantGracePeriodExpired,
    DodoTeam,
}

sealed class CancelReasonConverter : JsonConverter<CancelReason>
{
    public override CancelReason Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "cancelled_by_customer" => CancelReason.CancelledByCustomer,
            "cancelled_by_merchant" => CancelReason.CancelledByMerchant,
            "cancelled_by_merchant_send_dunning" => CancelReason.CancelledByMerchantSendDunning,
            "cancelled_by_merchant_grace_period_expired" =>
                CancelReason.CancelledByMerchantGracePeriodExpired,
            "dodo_team" => CancelReason.DodoTeam,
            _ => (CancelReason)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CancelReason value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CancelReason.CancelledByCustomer => "cancelled_by_customer",
                CancelReason.CancelledByMerchant => "cancelled_by_merchant",
                CancelReason.CancelledByMerchantSendDunning => "cancelled_by_merchant_send_dunning",
                CancelReason.CancelledByMerchantGracePeriodExpired =>
                    "cancelled_by_merchant_grace_period_expired",
                CancelReason.DodoTeam => "dodo_team",
                _ => throw new DodoPaymentsInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

[JsonConverter(typeof(JsonModelConverter<CreditEntitlementCart, CreditEntitlementCartFromRaw>))]
public sealed record class CreditEntitlementCart : JsonModel
{
    public required string CreditEntitlementID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("credit_entitlement_id");
        }
        init { this._rawData.Set("credit_entitlement_id", value); }
    }

    /// <summary>
    /// Auto top-up settings of this credit entitlement on the subscription. The object
    /// replaces all 4 settings.
    /// </summary>
    public AutoTopUpRequest? AutoTopUp
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<AutoTopUpRequest>("auto_top_up");
        }
        init { this._rawData.Set("auto_top_up", value); }
    }

    public string? CreditsAmount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("credits_amount");
        }
        init { this._rawData.Set("credits_amount", value); }
    }

    /// <summary>
    /// The number of days until the credits of each new grant expire. On a row with
    /// `expires_at_renewal`, the credits also expire at the next renewal or plan
    /// change. The earlier time applies.
    /// </summary>
    public int? ExpiresAfterDays
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("expires_after_days");
        }
        init { this._rawData.Set("expires_after_days", value); }
    }

    public int? LowBalanceThresholdPercent
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("low_balance_threshold_percent");
        }
        init { this._rawData.Set("low_balance_threshold_percent", value); }
    }

    public int? MaxRolloverCount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("max_rollover_count");
        }
        init { this._rawData.Set("max_rollover_count", value); }
    }

    public bool? OverageEnabled
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("overage_enabled");
        }
        init { this._rawData.Set("overage_enabled", value); }
    }

    public string? OverageLimit
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("overage_limit");
        }
        init { this._rawData.Set("overage_limit", value); }
    }

    public bool? RolloverEnabled
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("rollover_enabled");
        }
        init { this._rawData.Set("rollover_enabled", value); }
    }

    public int? RolloverPercentage
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("rollover_percentage");
        }
        init { this._rawData.Set("rollover_percentage", value); }
    }

    public int? RolloverTimeframeCount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("rollover_timeframe_count");
        }
        init { this._rawData.Set("rollover_timeframe_count", value); }
    }

    /// <summary>
    /// Unit of a duration count (e.g. license-key validity period).
    /// </summary>
    public ApiEnum<string, TimeInterval>? RolloverTimeframeInterval
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, TimeInterval>>(
                "rollover_timeframe_interval"
            );
        }
        init { this._rawData.Set("rollover_timeframe_interval", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.CreditEntitlementID;
        this.AutoTopUp?.Validate();
        _ = this.CreditsAmount;
        _ = this.ExpiresAfterDays;
        _ = this.LowBalanceThresholdPercent;
        _ = this.MaxRolloverCount;
        _ = this.OverageEnabled;
        _ = this.OverageLimit;
        _ = this.RolloverEnabled;
        _ = this.RolloverPercentage;
        _ = this.RolloverTimeframeCount;
        this.RolloverTimeframeInterval?.Validate();
    }

    public CreditEntitlementCart() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CreditEntitlementCart(CreditEntitlementCart creditEntitlementCart)
        : base(creditEntitlementCart) { }
#pragma warning restore CS8618

    public CreditEntitlementCart(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CreditEntitlementCart(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CreditEntitlementCartFromRaw.FromRawUnchecked"/>
    public static CreditEntitlementCart FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public CreditEntitlementCart(string creditEntitlementID)
        : this()
    {
        this.CreditEntitlementID = creditEntitlementID;
    }
}

class CreditEntitlementCartFromRaw : IFromRawJson<CreditEntitlementCart>
{
    /// <inheritdoc/>
    public CreditEntitlementCart FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CreditEntitlementCart.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<DisableOnDemand, DisableOnDemandFromRaw>))]
public sealed record class DisableOnDemand : JsonModel
{
    public required DateTimeOffset NextBillingDate
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("next_billing_date");
        }
        init { this._rawData.Set("next_billing_date", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.NextBillingDate;
    }

    public DisableOnDemand() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public DisableOnDemand(DisableOnDemand disableOnDemand)
        : base(disableOnDemand) { }
#pragma warning restore CS8618

    public DisableOnDemand(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    DisableOnDemand(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="DisableOnDemandFromRaw.FromRawUnchecked"/>
    public static DisableOnDemand FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public DisableOnDemand(DateTimeOffset nextBillingDate)
        : this()
    {
        this.NextBillingDate = nextBillingDate;
    }
}

class DisableOnDemandFromRaw : IFromRawJson<DisableOnDemand>
{
    /// <inheritdoc/>
    public DisableOnDemand FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        DisableOnDemand.FromRawUnchecked(rawData);
}
