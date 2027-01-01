using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;
using DodoPayments.Client.Models.Discounts;
using DodoPayments.Client.Models.Invoices;
using DodoPayments.Client.Models.Misc;
using Payments = DodoPayments.Client.Models.Payments;
using Subscriptions = DodoPayments.Client.Models.Subscriptions;

namespace DodoPayments.Client.Models.Webhooks;

[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionPaymentMethodInactiveWebhookEvent,
        SubscriptionPaymentMethodInactiveWebhookEventFromRaw
    >)
)]
public sealed record class SubscriptionPaymentMethodInactiveWebhookEvent : JsonModel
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
    /// Subscription payload sent on a webhook. It carries every field of `SubscriptionResponse`,
    /// plus the grace-period deadline.
    /// </summary>
    public required SubscriptionPaymentMethodInactiveWebhookEventData Data
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<SubscriptionPaymentMethodInactiveWebhookEventData>(
                "data"
            );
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
                JsonSerializer.SerializeToElement("subscription.payment_method_inactive")
            )
        )
        {
            throw new DodoPaymentsInvalidDataException("Invalid value given for constant");
        }
    }

    public SubscriptionPaymentMethodInactiveWebhookEvent()
    {
        this.Type = JsonSerializer.SerializeToElement("subscription.payment_method_inactive");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionPaymentMethodInactiveWebhookEvent(
        SubscriptionPaymentMethodInactiveWebhookEvent subscriptionPaymentMethodInactiveWebhookEvent
    )
        : base(subscriptionPaymentMethodInactiveWebhookEvent) { }
#pragma warning restore CS8618

    public SubscriptionPaymentMethodInactiveWebhookEvent(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("subscription.payment_method_inactive");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionPaymentMethodInactiveWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionPaymentMethodInactiveWebhookEventFromRaw.FromRawUnchecked"/>
    public static SubscriptionPaymentMethodInactiveWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionPaymentMethodInactiveWebhookEventFromRaw
    : IFromRawJson<SubscriptionPaymentMethodInactiveWebhookEvent>
{
    /// <inheritdoc/>
    public SubscriptionPaymentMethodInactiveWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SubscriptionPaymentMethodInactiveWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// Subscription payload sent on a webhook. It carries every field of `SubscriptionResponse`,
/// plus the grace-period deadline.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionPaymentMethodInactiveWebhookEventData,
        SubscriptionPaymentMethodInactiveWebhookEventDataFromRaw
    >)
)]
public sealed record class SubscriptionPaymentMethodInactiveWebhookEventData : JsonModel
{
    /// <summary>
    /// Addons associated with this subscription
    /// </summary>
    public required IReadOnlyList<Subscriptions::AddonCartResponseItem> Addons
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<Subscriptions::AddonCartResponseItem>
            >("addons");
        }
        init
        {
            this._rawData.Set<ImmutableArray<Subscriptions::AddonCartResponseItem>>(
                "addons",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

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
    public required ApiEnum<string, Subscriptions::BillingMode> BillingMode
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, Subscriptions::BillingMode>>(
                "billing_mode"
            );
        }
        init { this._rawData.Set("billing_mode", value); }
    }

    /// <summary>
    /// Brand id this subscription belongs to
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
    /// Credit entitlement cart settings for this subscription
    /// </summary>
    public required IReadOnlyList<Subscriptions::CreditEntitlementCartResponse> CreditEntitlementCart
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<Subscriptions::CreditEntitlementCartResponse>
            >("credit_entitlement_cart");
        }
        init
        {
            this._rawData.Set<ImmutableArray<Subscriptions::CreditEntitlementCartResponse>>(
                "credit_entitlement_cart",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public required ApiEnum<string, Currency> Currency
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, Currency>>("currency");
        }
        init { this._rawData.Set("currency", value); }
    }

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
    /// Arbitrary key-value metadata. Values can be string, integer, number, or boolean.
    /// </summary>
    public required IReadOnlyDictionary<string, MetadataItem> Metadata
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<FrozenDictionary<string, MetadataItem>>(
                "metadata"
            );
        }
        init
        {
            this._rawData.Set<FrozenDictionary<string, MetadataItem>>(
                "metadata",
                FrozenDictionary.ToFrozenDictionary(value)
            );
        }
    }

    /// <summary>
    /// Meter credit entitlement cart settings for this subscription
    /// </summary>
    public required IReadOnlyList<Subscriptions::MeterCreditEntitlementCartResponse> MeterCreditEntitlementCart
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<Subscriptions::MeterCreditEntitlementCartResponse>
            >("meter_credit_entitlement_cart");
        }
        init
        {
            this._rawData.Set<ImmutableArray<Subscriptions::MeterCreditEntitlementCartResponse>>(
                "meter_credit_entitlement_cart",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Meters associated with this subscription (for usage-based billing)
    /// </summary>
    public required IReadOnlyList<Subscriptions::MeterCartResponseItem> Meters
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<Subscriptions::MeterCartResponseItem>
            >("meters");
        }
        init
        {
            this._rawData.Set<ImmutableArray<Subscriptions::MeterCartResponseItem>>(
                "meters",
                ImmutableArray.ToImmutableArray(value)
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
    /// Unit of a duration count (e.g. license-key validity period).
    /// </summary>
    public required ApiEnum<string, Subscriptions::TimeInterval> PaymentFrequencyInterval
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, Subscriptions::TimeInterval>>(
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

    public required ApiEnum<string, Subscriptions::SubscriptionStatus> Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, Subscriptions::SubscriptionStatus>
            >("status");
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
    /// Unit of a duration count (e.g. license-key validity period).
    /// </summary>
    public required ApiEnum<string, Subscriptions::TimeInterval> SubscriptionPeriodInterval
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, Subscriptions::TimeInterval>>(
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
    /// The type of a trial: no trial, a free trial or a paid trial.
    /// </summary>
    public required ApiEnum<string, Subscriptions::TrialType> TrialType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, Subscriptions::TrialType>>(
                "trial_type"
            );
        }
        init { this._rawData.Set("trial_type", value); }
    }

    /// <summary>
    /// Free-text cancellation comment, if any
    /// </summary>
    public string? CancellationComment
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("cancellation_comment");
        }
        init { this._rawData.Set("cancellation_comment", value); }
    }

    public ApiEnum<string, Subscriptions::CancellationFeedback>? CancellationFeedback
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, Subscriptions::CancellationFeedback>
            >("cancellation_feedback");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("cancellation_feedback", value);
        }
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
    /// The caller that cancelled a subscription or scheduled its cancel.
    /// </summary>
    public Subscriptions::SubscriptionCancelledBy? CancelledBy
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Subscriptions::SubscriptionCancelledBy>(
                "cancelled_by"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("cancelled_by", value);
        }
    }

    public ApiEnum<string, InvoiceCollectionMethod>? CollectionMethod
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, InvoiceCollectionMethod>>(
                "collection_method"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("collection_method", value);
        }
    }

    /// <summary>
    /// Customer's responses to custom fields collected during checkout
    /// </summary>
    public IReadOnlyList<Payments::CustomFieldResponse>? CustomFieldResponses
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<Payments::CustomFieldResponse>>(
                "custom_field_responses"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<Payments::CustomFieldResponse>?>(
                "custom_field_responses",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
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
    /// DEPRECATED: Use discounts instead. Returns the first discount's ID if present.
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
    /// All stacked discounts applied, ordered by position
    /// </summary>
    public IReadOnlyList<DiscountDetail>? Discounts
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<DiscountDetail>>("discounts");
        }
        init
        {
            this._rawData.Set<ImmutableArray<DiscountDetail>?>(
                "discounts",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Timestamp when the subscription will expire
    /// </summary>
    public DateTimeOffset? ExpiresAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("expires_at");
        }
        init { this._rawData.Set("expires_at", value); }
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

    public Subscriptions::ScheduledPlanChange? ScheduledChange
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Subscriptions::ScheduledPlanChange>(
                "scheduled_change"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("scheduled_change", value);
        }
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
    /// The subscription status after a failed threshold payment. Both values use
    /// the current retries and dunning.
    /// </summary>
    public ApiEnum<string, Subscriptions::UsageThresholdFailureAction>? UsageThresholdFailureAction
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, Subscriptions::UsageThresholdFailureAction>
            >("usage_threshold_failure_action");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("usage_threshold_failure_action", value);
        }
    }

    /// <summary>
    /// Time when the grace period ends. The subscription moves to `on_hold` or to
    /// `cancelled` at this time.
    ///
    /// <para>Read in the same query as the rest of the payload, so it always comes
    /// from the row snapshot that produced `status`. It is set whenever the subscription
    /// sits in a window at that moment. A delayed event of another type therefore
    /// carries the deadline too, next to a `past_due` status.</para>
    /// </summary>
    public DateTimeOffset? PastDueEndsAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("past_due_ends_at");
        }
        init { this._rawData.Set("past_due_ends_at", value); }
    }

    /// <summary>
    /// Identifier of the payment that caused this event. It is set only for `subscription.renewed`.
    /// It is null for all other subscription events.
    /// </summary>
    public string? PaymentID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("payment_id");
        }
        init { this._rawData.Set("payment_id", value); }
    }

    public static implicit operator Subscriptions::Subscription(
        SubscriptionPaymentMethodInactiveWebhookEventData subscriptionPaymentMethodInactiveWebhookEventData
    ) =>
        new()
        {
            Addons = subscriptionPaymentMethodInactiveWebhookEventData.Addons,
            Billing = subscriptionPaymentMethodInactiveWebhookEventData.Billing,
            BillingMode = subscriptionPaymentMethodInactiveWebhookEventData.BillingMode,
            BrandID = subscriptionPaymentMethodInactiveWebhookEventData.BrandID,
            CancelAtNextBillingDate =
                subscriptionPaymentMethodInactiveWebhookEventData.CancelAtNextBillingDate,
            CreatedAt = subscriptionPaymentMethodInactiveWebhookEventData.CreatedAt,
            CreditEntitlementCart =
                subscriptionPaymentMethodInactiveWebhookEventData.CreditEntitlementCart,
            Currency = subscriptionPaymentMethodInactiveWebhookEventData.Currency,
            Customer = subscriptionPaymentMethodInactiveWebhookEventData.Customer,
            HasPaymentMethod = subscriptionPaymentMethodInactiveWebhookEventData.HasPaymentMethod,
            Metadata = subscriptionPaymentMethodInactiveWebhookEventData.Metadata,
            MeterCreditEntitlementCart =
                subscriptionPaymentMethodInactiveWebhookEventData.MeterCreditEntitlementCart,
            Meters = subscriptionPaymentMethodInactiveWebhookEventData.Meters,
            NextBillingDate = subscriptionPaymentMethodInactiveWebhookEventData.NextBillingDate,
            OnDemand = subscriptionPaymentMethodInactiveWebhookEventData.OnDemand,
            PauseAtNextBillingDate =
                subscriptionPaymentMethodInactiveWebhookEventData.PauseAtNextBillingDate,
            PaymentFrequencyCount =
                subscriptionPaymentMethodInactiveWebhookEventData.PaymentFrequencyCount,
            PaymentFrequencyInterval =
                subscriptionPaymentMethodInactiveWebhookEventData.PaymentFrequencyInterval,
            PreviousBillingDate =
                subscriptionPaymentMethodInactiveWebhookEventData.PreviousBillingDate,
            ProductID = subscriptionPaymentMethodInactiveWebhookEventData.ProductID,
            Quantity = subscriptionPaymentMethodInactiveWebhookEventData.Quantity,
            RecurringPreTaxAmount =
                subscriptionPaymentMethodInactiveWebhookEventData.RecurringPreTaxAmount,
            Status = subscriptionPaymentMethodInactiveWebhookEventData.Status,
            SubscriptionID = subscriptionPaymentMethodInactiveWebhookEventData.SubscriptionID,
            SubscriptionPeriodCount =
                subscriptionPaymentMethodInactiveWebhookEventData.SubscriptionPeriodCount,
            SubscriptionPeriodInterval =
                subscriptionPaymentMethodInactiveWebhookEventData.SubscriptionPeriodInterval,
            TaxInclusive = subscriptionPaymentMethodInactiveWebhookEventData.TaxInclusive,
            TrialPeriodDays = subscriptionPaymentMethodInactiveWebhookEventData.TrialPeriodDays,
            TrialType = subscriptionPaymentMethodInactiveWebhookEventData.TrialType,
            CancellationComment =
                subscriptionPaymentMethodInactiveWebhookEventData.CancellationComment,
            CancellationFeedback =
                subscriptionPaymentMethodInactiveWebhookEventData.CancellationFeedback,
            CancelledAt = subscriptionPaymentMethodInactiveWebhookEventData.CancelledAt,
            CancelledBy = subscriptionPaymentMethodInactiveWebhookEventData.CancelledBy,
            CollectionMethod = subscriptionPaymentMethodInactiveWebhookEventData.CollectionMethod,
            CustomFieldResponses =
                subscriptionPaymentMethodInactiveWebhookEventData.CustomFieldResponses,
            CustomerBusinessName =
                subscriptionPaymentMethodInactiveWebhookEventData.CustomerBusinessName,
            DiscountCyclesRemaining =
                subscriptionPaymentMethodInactiveWebhookEventData.DiscountCyclesRemaining,
            DiscountID = subscriptionPaymentMethodInactiveWebhookEventData.DiscountID,
            Discounts = subscriptionPaymentMethodInactiveWebhookEventData.Discounts,
            ExpiresAt = subscriptionPaymentMethodInactiveWebhookEventData.ExpiresAt,
            PausedAt = subscriptionPaymentMethodInactiveWebhookEventData.PausedAt,
            PaymentMethodID = subscriptionPaymentMethodInactiveWebhookEventData.PaymentMethodID,
            PaymentTermsDays = subscriptionPaymentMethodInactiveWebhookEventData.PaymentTermsDays,
            ResumesAt = subscriptionPaymentMethodInactiveWebhookEventData.ResumesAt,
            ScheduledChange = subscriptionPaymentMethodInactiveWebhookEventData.ScheduledChange,
            TaxID = subscriptionPaymentMethodInactiveWebhookEventData.TaxID,
            TrialAmount = subscriptionPaymentMethodInactiveWebhookEventData.TrialAmount,
            TrialEnd = subscriptionPaymentMethodInactiveWebhookEventData.TrialEnd,
            TrialStart = subscriptionPaymentMethodInactiveWebhookEventData.TrialStart,
            UsageThresholdAmount =
                subscriptionPaymentMethodInactiveWebhookEventData.UsageThresholdAmount,
            UsageThresholdFailureAction =
                subscriptionPaymentMethodInactiveWebhookEventData.UsageThresholdFailureAction,
        };

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.Addons)
        {
            item.Validate();
        }
        this.Billing.Validate();
        this.BillingMode.Validate();
        _ = this.BrandID;
        _ = this.CancelAtNextBillingDate;
        _ = this.CreatedAt;
        foreach (var item in this.CreditEntitlementCart)
        {
            item.Validate();
        }
        this.Currency.Validate();
        this.Customer.Validate();
        _ = this.HasPaymentMethod;
        foreach (var item in this.Metadata.Values)
        {
            item.Validate();
        }
        foreach (var item in this.MeterCreditEntitlementCart)
        {
            item.Validate();
        }
        foreach (var item in this.Meters)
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
        _ = this.CancellationComment;
        this.CancellationFeedback?.Validate();
        _ = this.CancelledAt;
        this.CancelledBy?.Validate();
        this.CollectionMethod?.Validate();
        foreach (var item in this.CustomFieldResponses ?? [])
        {
            item.Validate();
        }
        _ = this.CustomerBusinessName;
        _ = this.DiscountCyclesRemaining;
        _ = this.DiscountID;
        foreach (var item in this.Discounts ?? [])
        {
            item.Validate();
        }
        _ = this.ExpiresAt;
        _ = this.PausedAt;
        _ = this.PaymentMethodID;
        _ = this.PaymentTermsDays;
        _ = this.ResumesAt;
        this.ScheduledChange?.Validate();
        _ = this.TaxID;
        _ = this.TrialAmount;
        _ = this.TrialEnd;
        _ = this.TrialStart;
        _ = this.UsageThresholdAmount;
        this.UsageThresholdFailureAction?.Validate();
        _ = this.PastDueEndsAt;
        _ = this.PaymentID;
    }

    public SubscriptionPaymentMethodInactiveWebhookEventData() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionPaymentMethodInactiveWebhookEventData(
        SubscriptionPaymentMethodInactiveWebhookEventData subscriptionPaymentMethodInactiveWebhookEventData
    )
        : base(subscriptionPaymentMethodInactiveWebhookEventData) { }
#pragma warning restore CS8618

    public SubscriptionPaymentMethodInactiveWebhookEventData(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionPaymentMethodInactiveWebhookEventData(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionPaymentMethodInactiveWebhookEventDataFromRaw.FromRawUnchecked"/>
    public static SubscriptionPaymentMethodInactiveWebhookEventData FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionPaymentMethodInactiveWebhookEventDataFromRaw
    : IFromRawJson<SubscriptionPaymentMethodInactiveWebhookEventData>
{
    /// <inheritdoc/>
    public SubscriptionPaymentMethodInactiveWebhookEventData FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SubscriptionPaymentMethodInactiveWebhookEventData.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionPaymentMethodInactiveWebhookEventDataIntersectionMember1,
        SubscriptionPaymentMethodInactiveWebhookEventDataIntersectionMember1FromRaw
    >)
)]
public sealed record class SubscriptionPaymentMethodInactiveWebhookEventDataIntersectionMember1
    : JsonModel
{
    /// <summary>
    /// Time when the grace period ends. The subscription moves to `on_hold` or to
    /// `cancelled` at this time.
    ///
    /// <para>Read in the same query as the rest of the payload, so it always comes
    /// from the row snapshot that produced `status`. It is set whenever the subscription
    /// sits in a window at that moment. A delayed event of another type therefore
    /// carries the deadline too, next to a `past_due` status.</para>
    /// </summary>
    public DateTimeOffset? PastDueEndsAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("past_due_ends_at");
        }
        init { this._rawData.Set("past_due_ends_at", value); }
    }

    /// <summary>
    /// Identifier of the payment that caused this event. It is set only for `subscription.renewed`.
    /// It is null for all other subscription events.
    /// </summary>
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
        _ = this.PastDueEndsAt;
        _ = this.PaymentID;
    }

    public SubscriptionPaymentMethodInactiveWebhookEventDataIntersectionMember1() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionPaymentMethodInactiveWebhookEventDataIntersectionMember1(
        SubscriptionPaymentMethodInactiveWebhookEventDataIntersectionMember1 subscriptionPaymentMethodInactiveWebhookEventDataIntersectionMember1
    )
        : base(subscriptionPaymentMethodInactiveWebhookEventDataIntersectionMember1) { }
#pragma warning restore CS8618

    public SubscriptionPaymentMethodInactiveWebhookEventDataIntersectionMember1(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionPaymentMethodInactiveWebhookEventDataIntersectionMember1(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionPaymentMethodInactiveWebhookEventDataIntersectionMember1FromRaw.FromRawUnchecked"/>
    public static SubscriptionPaymentMethodInactiveWebhookEventDataIntersectionMember1 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionPaymentMethodInactiveWebhookEventDataIntersectionMember1FromRaw
    : IFromRawJson<SubscriptionPaymentMethodInactiveWebhookEventDataIntersectionMember1>
{
    /// <inheritdoc/>
    public SubscriptionPaymentMethodInactiveWebhookEventDataIntersectionMember1 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        SubscriptionPaymentMethodInactiveWebhookEventDataIntersectionMember1.FromRawUnchecked(
            rawData
        );
}
