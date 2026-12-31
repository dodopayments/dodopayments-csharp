using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;
using DodoPayments.Client.Models.Invoices;
using Misc = DodoPayments.Client.Models.Misc;
using Payments = DodoPayments.Client.Models.Payments;

namespace DodoPayments.Client.Models.Subscriptions;

/// <summary>
/// Response struct representing subscription details
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<SubscriptionListResponse, SubscriptionListResponseFromRaw>)
)]
public sealed record class SubscriptionListResponse : JsonModel
{
    /// <summary>
    /// Billing address details for payments
    /// </summary>
    public required Payments::BillingAddress Billing
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<Payments::BillingAddress>("billing");
        }
        init { this._rawData.Set("billing", value); }
    }

    /// <summary>
    /// `invoice_led` when invoices bill the subscription. `normal` otherwise.
    /// </summary>
    public required ApiEnum<string, SubscriptionListResponseBillingMode> BillingMode
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, SubscriptionListResponseBillingMode>
            >("billing_mode");
        }
        init { this._rawData.Set("billing_mode", value); }
    }

    /// <summary>
    /// Indicates if the subscription will cancel at the next billing date
    /// </summary>
    public required bool CancelAtNextBillingDate
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("cancel_at_next_billing_date");
        }
        init { this._rawData.Set("cancel_at_next_billing_date", value); }
    }

    /// <summary>
    /// Timestamp when the subscription was created
    /// </summary>
    public required DateTimeOffset CreatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("created_at");
        }
        init { this._rawData.Set("created_at", value); }
    }

    /// <summary>
    /// Currency used for the subscription payments
    /// </summary>
    public required ApiEnum<string, Misc::Currency> Currency
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, Misc::Currency>>("currency");
        }
        init { this._rawData.Set("currency", value); }
    }

    /// <summary>
    /// Customer details associated with the subscription
    /// </summary>
    public required Payments::CustomerLimitedDetails Customer
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<Payments::CustomerLimitedDetails>("customer");
        }
        init { this._rawData.Set("customer", value); }
    }

    /// <summary>
    /// All stacked discounts applied, in order of application
    /// </summary>
    public required IReadOnlyList<Discount> Discounts
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<Discount>>("discounts");
        }
        init
        {
            this._rawData.Set<ImmutableArray<Discount>>(
                "discounts",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Whether a payment method is on file. False while a card-optional subscription
    /// waits for the customer to add one.
    /// </summary>
    public required bool HasPaymentMethod
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("has_payment_method");
        }
        init { this._rawData.Set("has_payment_method", value); }
    }

    /// <summary>
    /// Additional custom data associated with the subscription
    /// </summary>
    public required IReadOnlyDictionary<string, Misc::MetadataItem> Metadata
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<FrozenDictionary<string, Misc::MetadataItem>>(
                "metadata"
            );
        }
        init
        {
            this._rawData.Set<FrozenDictionary<string, Misc::MetadataItem>>(
                "metadata",
                FrozenDictionary.ToFrozenDictionary(value)
            );
        }
    }

    /// <summary>
    /// Timestamp of the next scheduled billing. Indicates the end of current billing period
    /// </summary>
    public required DateTimeOffset NextBillingDate
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("next_billing_date");
        }
        init { this._rawData.Set("next_billing_date", value); }
    }

    /// <summary>
    /// Wether the subscription is on-demand or not
    /// </summary>
    public required bool OnDemand
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("on_demand");
        }
        init { this._rawData.Set("on_demand", value); }
    }

    /// <summary>
    /// Indicates if the subscription will pause at the next billing date
    /// </summary>
    public required bool PauseAtNextBillingDate
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("pause_at_next_billing_date");
        }
        init { this._rawData.Set("pause_at_next_billing_date", value); }
    }

    /// <summary>
    /// Number of payment frequency intervals
    /// </summary>
    public required int PaymentFrequencyCount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("payment_frequency_count");
        }
        init { this._rawData.Set("payment_frequency_count", value); }
    }

    /// <summary>
    /// Time interval for payment frequency (e.g. month, year)
    /// </summary>
    public required ApiEnum<string, TimeInterval> PaymentFrequencyInterval
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, TimeInterval>>(
                "payment_frequency_interval"
            );
        }
        init { this._rawData.Set("payment_frequency_interval", value); }
    }

    /// <summary>
    /// Timestamp of the last payment. Indicates the start of current billing period
    /// </summary>
    public required DateTimeOffset PreviousBillingDate
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("previous_billing_date");
        }
        init { this._rawData.Set("previous_billing_date", value); }
    }

    /// <summary>
    /// Identifier of the product associated with this subscription
    /// </summary>
    public required string ProductID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("product_id");
        }
        init { this._rawData.Set("product_id", value); }
    }

    /// <summary>
    /// Number of units/items included in the subscription
    /// </summary>
    public required int Quantity
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("quantity");
        }
        init { this._rawData.Set("quantity", value); }
    }

    /// <summary>
    /// Amount charged before tax for each recurring payment in the currency's smallest
    /// unit (cents for USD, yen for JPY, fils for KWD)
    /// </summary>
    public required int RecurringPreTaxAmount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("recurring_pre_tax_amount");
        }
        init { this._rawData.Set("recurring_pre_tax_amount", value); }
    }

    /// <summary>
    /// Current status of the subscription
    /// </summary>
    public required ApiEnum<string, SubscriptionStatus> Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, SubscriptionStatus>>("status");
        }
        init { this._rawData.Set("status", value); }
    }

    /// <summary>
    /// Unique identifier for the subscription
    /// </summary>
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
    /// Number of subscription period intervals
    /// </summary>
    public required int SubscriptionPeriodCount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("subscription_period_count");
        }
        init { this._rawData.Set("subscription_period_count", value); }
    }

    /// <summary>
    /// Time interval for the subscription period (e.g. month, year)
    /// </summary>
    public required ApiEnum<string, TimeInterval> SubscriptionPeriodInterval
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, TimeInterval>>(
                "subscription_period_interval"
            );
        }
        init { this._rawData.Set("subscription_period_interval", value); }
    }

    /// <summary>
    /// Indicates if the recurring_pre_tax_amount is tax inclusive
    /// </summary>
    public required bool TaxInclusive
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("tax_inclusive");
        }
        init { this._rawData.Set("tax_inclusive", value); }
    }

    /// <summary>
    /// Number of days in the trial period (0 if no trial)
    /// </summary>
    public required int TrialPeriodDays
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("trial_period_days");
        }
        init { this._rawData.Set("trial_period_days", value); }
    }

    /// <summary>
    /// The type of the trial. `none` when the subscription has no trial. An imported
    /// subscription shows `none`.
    /// </summary>
    public required ApiEnum<string, TrialType> TrialType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, TrialType>>("trial_type");
        }
        init { this._rawData.Set("trial_type", value); }
    }

    /// <summary>
    /// Cancelled timestamp if the subscription is cancelled
    /// </summary>
    public DateTimeOffset? CancelledAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("cancelled_at");
        }
        init { this._rawData.Set("cancelled_at", value); }
    }

    /// <summary>
    /// The caller that cancelled the subscription or scheduled its cancel. `null`
    /// when no caller is known, for example when the system cancelled the subscription.
    /// </summary>
    public SubscriptionCancelledBy? CancelledBy
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<SubscriptionCancelledBy>("cancelled_by");
        }
        init { this._rawData.Set("cancelled_by", value); }
    }

    /// <summary>
    /// How an invoice-led subscription collects each invoice. `null` for `normal`.
    /// </summary>
    public ApiEnum<string, InvoiceCollectionMethod>? CollectionMethod
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, InvoiceCollectionMethod>>(
                "collection_method"
            );
        }
        init { this._rawData.Set("collection_method", value); }
    }

    /// <summary>
    /// Business / legal name associated with the tax id (B2B). When set this is
    /// used on the invoice in place of the customer's personal name.
    /// </summary>
    public string? CustomerBusinessName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("customer_business_name");
        }
        init { this._rawData.Set("customer_business_name", value); }
    }

    /// <summary>
    /// DEPRECATED: Use discounts[].cycles_remaining instead.
    /// </summary>
    public int? DiscountCyclesRemaining
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("discount_cycles_remaining");
        }
        init { this._rawData.Set("discount_cycles_remaining", value); }
    }

    /// <summary>
    /// DEPRECATED: Use discounts instead.
    /// </summary>
    public string? DiscountID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("discount_id");
        }
        init { this._rawData.Set("discount_id", value); }
    }

    /// <summary>
    /// Timestamp when the subscription was paused, if it currently is (or is `OnHold`
    /// due to an unresolved pause settlement). `null` otherwise.
    /// </summary>
    public DateTimeOffset? PausedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("paused_at");
        }
        init { this._rawData.Set("paused_at", value); }
    }

    /// <summary>
    /// Saved payment method id used for recurring charges
    /// </summary>
    public string? PaymentMethodID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("payment_method_id");
        }
        init { this._rawData.Set("payment_method_id", value); }
    }

    /// <summary>
    /// Days from the invoice date to the due date. `null` for `normal`.
    /// </summary>
    public int? PaymentTermsDays
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("payment_terms_days");
        }
        init { this._rawData.Set("payment_terms_days", value); }
    }

    /// <summary>
    /// Name of the product associated with this subscription
    /// </summary>
    public string? ProductName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("product_name");
        }
        init { this._rawData.Set("product_name", value); }
    }

    /// <summary>
    /// The date of the automatic resume of a paused subscription, or of a scheduled
    /// pause. `null` when the subscription has no resume date.
    /// </summary>
    public DateTimeOffset? ResumesAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("resumes_at");
        }
        init { this._rawData.Set("resumes_at", value); }
    }

    /// <summary>
    /// Scheduled plan change details, if any
    /// </summary>
    public ScheduledPlanChange? ScheduledChange
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ScheduledPlanChange>("scheduled_change");
        }
        init { this._rawData.Set("scheduled_change", value); }
    }

    /// <summary>
    /// Tax identifier provided for this subscription (if applicable)
    /// </summary>
    public string? TaxID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("tax_id");
        }
        init { this._rawData.Set("tax_id", value); }
    }

    /// <summary>
    /// Per-unit trial amount after discounts, snapshotted at subscription creation
    /// (price currency minor units, pre-quantity, pre-tax). Null for a free trial
    /// or no trial.
    /// </summary>
    public int? TrialAmount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("trial_amount");
        }
        init { this._rawData.Set("trial_amount", value); }
    }

    /// <summary>
    /// The time when the trial ends. While the trial runs, it is equal to `next_billing_date`.
    /// After the trial, it is the start of the first paid billing period, and it
    /// does not change. `null` when the subscription has no trial. A trial runs when
    /// `status` is `active` and `trial_end` is after the current time.
    /// </summary>
    public DateTimeOffset? TrialEnd
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("trial_end");
        }
        init { this._rawData.Set("trial_end", value); }
    }

    /// <summary>
    /// The time when the trial started. This is the activation time of the subscription.
    /// `null` when the subscription has no trial.
    /// </summary>
    public DateTimeOffset? TrialStart
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("trial_start");
        }
        init { this._rawData.Set("trial_start", value); }
    }

    /// <summary>
    /// When the unbilled usage reaches this amount, Dodo Payments charges the unbilled
    /// usage at once. Represented in the lowest denomination of the subscription
    /// currency. `null` when the subscription has no usage threshold.
    /// </summary>
    public long? UsageThresholdAmount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<long>("usage_threshold_amount");
        }
        init { this._rawData.Set("usage_threshold_amount", value); }
    }

    /// <summary>
    /// The subscription status after a failed threshold payment. `null` when the
    /// subscription has no usage threshold.
    /// </summary>
    public ApiEnum<string, UsageThresholdFailureAction>? UsageThresholdFailureAction
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, UsageThresholdFailureAction>>(
                "usage_threshold_failure_action"
            );
        }
        init { this._rawData.Set("usage_threshold_failure_action", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Billing.Validate();
        this.BillingMode.Validate();
        _ = this.CancelAtNextBillingDate;
        _ = this.CreatedAt;
        this.Currency.Validate();
        this.Customer.Validate();
        foreach (var item in this.Discounts)
        {
            item.Validate();
        }
        _ = this.HasPaymentMethod;
        foreach (var item in this.Metadata.Values)
        {
            item.Validate();
        }
        _ = this.NextBillingDate;
        _ = this.OnDemand;
        _ = this.PauseAtNextBillingDate;
        _ = this.PaymentFrequencyCount;
        this.PaymentFrequencyInterval.Validate();
        _ = this.PreviousBillingDate;
        _ = this.ProductID;
        _ = this.Quantity;
        _ = this.RecurringPreTaxAmount;
        this.Status.Validate();
        _ = this.SubscriptionID;
        _ = this.SubscriptionPeriodCount;
        this.SubscriptionPeriodInterval.Validate();
        _ = this.TaxInclusive;
        _ = this.TrialPeriodDays;
        this.TrialType.Validate();
        _ = this.CancelledAt;
        this.CancelledBy?.Validate();
        this.CollectionMethod?.Validate();
        _ = this.CustomerBusinessName;
        _ = this.DiscountCyclesRemaining;
        _ = this.DiscountID;
        _ = this.PausedAt;
        _ = this.PaymentMethodID;
        _ = this.PaymentTermsDays;
        _ = this.ProductName;
        _ = this.ResumesAt;
        this.ScheduledChange?.Validate();
        _ = this.TaxID;
        _ = this.TrialAmount;
        _ = this.TrialEnd;
        _ = this.TrialStart;
        _ = this.UsageThresholdAmount;
        this.UsageThresholdFailureAction?.Validate();
    }

    public SubscriptionListResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionListResponse(SubscriptionListResponse subscriptionListResponse)
        : base(subscriptionListResponse) { }
#pragma warning restore CS8618

    public SubscriptionListResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionListResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionListResponseFromRaw.FromRawUnchecked"/>
    public static SubscriptionListResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionListResponseFromRaw : IFromRawJson<SubscriptionListResponse>
{
    /// <inheritdoc/>
    public SubscriptionListResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SubscriptionListResponse.FromRawUnchecked(rawData);
}

/// <summary>
/// `invoice_led` when invoices bill the subscription. `normal` otherwise.
/// </summary>
[JsonConverter(typeof(SubscriptionListResponseBillingModeConverter))]
public enum SubscriptionListResponseBillingMode
{
    Normal,
    InvoiceLed,
}

sealed class SubscriptionListResponseBillingModeConverter
    : JsonConverter<SubscriptionListResponseBillingMode>
{
    public override SubscriptionListResponseBillingMode Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "normal" => SubscriptionListResponseBillingMode.Normal,
            "invoice_led" => SubscriptionListResponseBillingMode.InvoiceLed,
            _ => (SubscriptionListResponseBillingMode)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SubscriptionListResponseBillingMode value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SubscriptionListResponseBillingMode.Normal => "normal",
                SubscriptionListResponseBillingMode.InvoiceLed => "invoice_led",
                _ => throw new DodoPaymentsInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// Lightweight discount info for list endpoints. Array order represents position
/// (no explicit position field).
/// </summary>
[JsonConverter(typeof(JsonModelConverter<Discount, DiscountFromRaw>))]
public sealed record class Discount : JsonModel
{
    /// <summary>
    /// The unique discount ID
    /// </summary>
    public required string DiscountID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("discount_id");
        }
        init { this._rawData.Set("discount_id", value); }
    }

    /// <summary>
    /// Remaining billing cycles for this discount on this subscription
    /// </summary>
    public int? DiscountCyclesRemaining
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("discount_cycles_remaining");
        }
        init { this._rawData.Set("discount_cycles_remaining", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.DiscountID;
        _ = this.DiscountCyclesRemaining;
    }

    public Discount() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Discount(Discount discount)
        : base(discount) { }
#pragma warning restore CS8618

    public Discount(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Discount(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="DiscountFromRaw.FromRawUnchecked"/>
    public static Discount FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public Discount(string discountID)
        : this()
    {
        this.DiscountID = discountID;
    }
}

class DiscountFromRaw : IFromRawJson<Discount>
{
    /// <inheritdoc/>
    public Discount FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Discount.FromRawUnchecked(rawData);
}
