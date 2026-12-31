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
using DodoPayments.Client.Models.Disputes;
using Misc = DodoPayments.Client.Models.Misc;
using Subscriptions = DodoPayments.Client.Models.Subscriptions;

namespace DodoPayments.Client.Models.Payments;

[JsonConverter(typeof(JsonModelConverter<Payment, PaymentFromRaw>))]
public sealed record class Payment : JsonModel
{
    /// <summary>
    /// The policy links that the customer accepted, one item for each brand. Empty
    /// when `terms_accepted` is false.
    /// </summary>
    public required IReadOnlyList<AcceptedPolicy> AcceptedPolicies
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<AcceptedPolicy>>(
                "accepted_policies"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<AcceptedPolicy>>(
                "accepted_policies",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Billing address details for payments
    /// </summary>
    public required BillingAddress Billing
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BillingAddress>("billing");
        }
        init { this._rawData.Set("billing", value); }
    }

    /// <summary>
    /// brand id this payment belongs to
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
    /// Identifier of the business associated with the payment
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
    /// Timestamp when the payment was created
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
    /// Currency used for the payment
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
    /// Details about the customer who made the payment
    /// </summary>
    public required CustomerLimitedDetails Customer
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<CustomerLimitedDetails>("customer");
        }
        init { this._rawData.Set("customer", value); }
    }

    /// <summary>
    /// Whether the digital products purchased in this payment have been delivered.
    /// </summary>
    public required bool DigitalProductsDelivered
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("digital_products_delivered");
        }
        init { this._rawData.Set("digital_products_delivered", value); }
    }

    /// <summary>
    /// List of disputes associated with this payment
    /// </summary>
    public required IReadOnlyList<Dispute> Disputes
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<Dispute>>("disputes");
        }
        init
        {
            this._rawData.Set<ImmutableArray<Dispute>>(
                "disputes",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// True when this payment also bills metered usage or credit overage. The usage
    /// is for the billing cycle before the service period, not for the service period.
    /// The value is set for each payment status. It is false when `charge_type`
    /// is null.
    /// </summary>
    public required bool IncludesUsage
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("includes_usage");
        }
        init { this._rawData.Set("includes_usage", value); }
    }

    /// <summary>
    /// True when one payment starts more than one subscription. Read this field
    /// to find the payment type. Do not read the length of `subscription_ids`. Do
    /// not read `subscription_id` for null.
    /// </summary>
    public required bool IsMultiSubscription
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("is_multi_subscription");
        }
        init { this._rawData.Set("is_multi_subscription", value); }
    }

    /// <summary>
    /// Whether this payment was created solely to update a subscription's payment
    /// method (a zero-/setup-amount charge). `false` for normal charges.
    /// </summary>
    public required bool IsUpdatePaymentMethod
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("is_update_payment_method");
        }
        init { this._rawData.Set("is_update_payment_method", value); }
    }

    /// <summary>
    /// Additional custom data associated with the payment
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
    /// Unique identifier for the payment
    /// </summary>
    public required string PaymentID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("payment_id");
        }
        init { this._rawData.Set("payment_id", value); }
    }

    /// <summary>
    /// Which processor handled this payment. `stripe` / `adyen` for BYOP routes (the
    /// merchant's own payment connector); `dodo` for everything Dodo processed itself.
    /// </summary>
    public required ApiEnum<
        string,
        global::DodoPayments.Client.Models.Payments.PaymentProvider
    > PaymentProvider
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, global::DodoPayments.Client.Models.Payments.PaymentProvider>
            >("payment_provider");
        }
        init { this._rawData.Set("payment_provider", value); }
    }

    /// <summary>
    /// List of refunds issued for this payment
    /// </summary>
    public required IReadOnlyList<RefundListItem> Refunds
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<RefundListItem>>("refunds");
        }
        init
        {
            this._rawData.Set<ImmutableArray<RefundListItem>>(
                "refunds",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Retry attempt number for subscription renewal payments. `0` for the original
    /// payment, `1`+ for each scheduled off-session retry after a failed renewal.
    /// Always `0` for non-subscription payments.
    /// </summary>
    public required int RetryAttempt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("retry_attempt");
        }
        init { this._rawData.Set("retry_attempt", value); }
    }

    /// <summary>
    /// The service period of each subscription that this payment pays for. The order
    /// is the same as `subscription_ids`. For a plan change charge, the period starts
    /// at the plan change and ends at the next billing date. The list is empty unless
    /// the payment status is `succeeded`. The list is also empty for a one-time payment,
    /// an on-demand charge, or a payment method update. The list is set for `new`,
    /// `renewal` and `plan_change` charges that succeeded. It can be empty for some
    /// zero-amount payments. A `renewal` with no entry for its subscription bills
    /// usage only. That payment does not extend the service period.
    /// </summary>
    public required IReadOnlyList<SubscriptionServicePeriod> ServicePeriods
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<SubscriptionServicePeriod>>(
                "service_periods"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<SubscriptionServicePeriod>>(
                "service_periods",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The amount that will be credited to your Dodo balance after currency conversion
    /// and processing. Especially relevant for adaptive pricing where the customer's
    /// payment currency differs from your settlement currency.
    /// </summary>
    public required int SettlementAmount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("settlement_amount");
        }
        init { this._rawData.Set("settlement_amount", value); }
    }

    /// <summary>
    /// The currency in which the settlement_amount will be credited to your Dodo
    /// balance. This may differ from the customer's payment currency in adaptive
    /// pricing scenarios.
    /// </summary>
    public required ApiEnum<string, Misc::Currency> SettlementCurrency
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, Misc::Currency>>(
                "settlement_currency"
            );
        }
        init { this._rawData.Set("settlement_currency", value); }
    }

    /// <summary>
    /// Every subscription that this payment starts or charges, in a stable order.
    /// It is empty for a one-time payment. It holds the value of `subscription_id`
    /// when the payment names one subscription.
    /// </summary>
    public required IReadOnlyList<string> SubscriptionIds
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<string>>("subscription_ids");
        }
        init
        {
            this._rawData.Set<ImmutableArray<string>>(
                "subscription_ids",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// True when the customer accepted the policy links of the merchant at checkout.
    /// A later payment of the same subscription (a renewal, a retry or a plan change)
    /// shows the acceptance of the first payment of the subscription.
    /// </summary>
    public required bool TermsAccepted
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("terms_accepted");
        }
        init { this._rawData.Set("terms_accepted", value); }
    }

    /// <summary>
    /// Total amount charged to the customer including tax, in the currency's smallest
    /// unit (e.g. cents for USD, yen for JPY, fils for KWD — see the currency's decimal places)
    /// </summary>
    public required int TotalAmount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("total_amount");
        }
        init { this._rawData.Set("total_amount", value); }
    }

    /// <summary>
    /// Expiry month of the card, as two digits from `01` to `12`. For Apple Pay and
    /// Google Pay, this is the expiry of the wallet token, which can differ from
    /// the expiry of the physical card.
    /// </summary>
    public string? CardExpMonth
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("card_exp_month");
        }
        init { this._rawData.Set("card_exp_month", value); }
    }

    /// <summary>
    /// Expiry year of the card, as four digits, for example `2029`. For Apple Pay
    /// and Google Pay, this is the expiry of the wallet token, which can differ
    /// from the expiry of the physical card.
    /// </summary>
    public string? CardExpYear
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("card_exp_year");
        }
        init { this._rawData.Set("card_exp_year", value); }
    }

    /// <summary>
    /// Cardholder name
    /// </summary>
    public string? CardHolderName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("card_holder_name");
        }
        init { this._rawData.Set("card_holder_name", value); }
    }

    /// <summary>
    /// ISO2 country code of the card
    /// </summary>
    public ApiEnum<string, Misc::CountryCode>? CardIssuingCountry
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, Misc::CountryCode>>(
                "card_issuing_country"
            );
        }
        init { this._rawData.Set("card_issuing_country", value); }
    }

    /// <summary>
    /// The last four digits of the card
    /// </summary>
    public string? CardLastFour
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("card_last_four");
        }
        init { this._rawData.Set("card_last_four", value); }
    }

    /// <summary>
    /// Card network, in lowercase, for example `visa`, `mastercard` or `amex`. Older
    /// payments can carry other casing.
    /// </summary>
    public string? CardNetwork
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("card_network");
        }
        init { this._rawData.Set("card_network", value); }
    }

    /// <summary>
    /// The type of card, in lowercase: `credit`, `debit` or `prepaid`. Older payments
    /// can carry other casing.
    /// </summary>
    public string? CardType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("card_type");
        }
        init { this._rawData.Set("card_type", value); }
    }

    /// <summary>
    /// The type of subscription charge that this payment is for. Refer to `ChargeType`.
    /// The value is set for each payment status, not only for `succeeded`. The value
    /// is null when this payment charges no subscription.
    /// </summary>
    public ApiEnum<string, ChargeType>? ChargeType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, ChargeType>>("charge_type");
        }
        init { this._rawData.Set("charge_type", value); }
    }

    /// <summary>
    /// If payment is made using a checkout session, this field is set to the id of
    /// the session.
    /// </summary>
    public string? CheckoutSessionID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("checkout_session_id");
        }
        init { this._rawData.Set("checkout_session_id", value); }
    }

    /// <summary>
    /// Customer's responses to custom fields collected during checkout
    /// </summary>
    public IReadOnlyList<CustomFieldResponse>? CustomFieldResponses
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<CustomFieldResponse>>(
                "custom_field_responses"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<CustomFieldResponse>?>(
                "custom_field_responses",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// DEPRECATED: Use discounts instead. Returns the first discount's ID if present.
    /// </summary>
    [Obsolete("Use `discounts` instead.")]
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
    /// An error code if the payment failed
    /// </summary>
    public string? ErrorCode
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("error_code");
        }
        init { this._rawData.Set("error_code", value); }
    }

    /// <summary>
    /// An error message if the payment failed. When `error_code` is a recognised
    /// unified code, this is the merchant-facing headline + recommended action (Payment
    /// Details copy) rather than the raw connector text.
    /// </summary>
    public string? ErrorMessage
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("error_message");
        }
        init { this._rawData.Set("error_message", value); }
    }

    /// <summary>
    /// Invoice ID for this payment. Uses India-specific invoice ID if available.
    /// </summary>
    public string? InvoiceID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("invoice_id");
        }
        init { this._rawData.Set("invoice_id", value); }
    }

    /// <summary>
    /// DEPRECATED: Use `GET /invoices/payments/{payment_id}` with an API key. URL
    /// to download the invoice PDF for this payment. The URL has no signed token.
    /// If the business asks for a credential on its invoice links, the URL needs
    /// an API key.
    /// </summary>
    [Obsolete("Use `GET /invoices/payments/{payment_id}` with an API key.")]
    public string? InvoiceUrl
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("invoice_url");
        }
        init { this._rawData.Set("invoice_url", value); }
    }

    /// <summary>
    /// Checkout URL
    /// </summary>
    public string? PaymentLink
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("payment_link");
        }
        init { this._rawData.Set("payment_link", value); }
    }

    /// <summary>
    /// Payment method used by customer (e.g. "card", "bank_transfer")
    /// </summary>
    public string? PaymentMethod
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("payment_method");
        }
        init { this._rawData.Set("payment_method", value); }
    }

    /// <summary>
    /// Identifier of the saved payment method used for this payment, if any.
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
    /// Specific type of payment method (e.g. "visa", "mastercard")
    /// </summary>
    public string? PaymentMethodType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("payment_method_type");
        }
        init { this._rawData.Set("payment_method_type", value); }
    }

    /// <summary>
    /// List of products purchased in a one-time payment
    /// </summary>
    public IReadOnlyList<ProductCart>? ProductCart
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<ProductCart>>("product_cart");
        }
        init
        {
            this._rawData.Set<ImmutableArray<ProductCart>?>(
                "product_cart",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Summary of the refund status for this payment. None if no succeeded refunds exist.
    /// </summary>
    public ApiEnum<string, PaymentRefundStatus>? RefundStatus
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, PaymentRefundStatus>>(
                "refund_status"
            );
        }
        init { this._rawData.Set("refund_status", value); }
    }

    /// <summary>
    /// Dodo's fees for this payment, less any fee credit, in `settlement_currency`.
    /// It is null until the fees are posted. Normally they are posted when the payment
    /// succeeds. For IC++ pricing, it is null until the processor settles the payment.
    /// It is also null when a fee row is in another currency, for example the USD
    /// BYOP fee of a payment that settles in another currency.
    /// </summary>
    public long? SettlementFee
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<long>("settlement_fee");
        }
        init { this._rawData.Set("settlement_fee", value); }
    }

    /// <summary>
    /// This represents the portion of settlement_amount that corresponds to taxes
    /// collected. Especially relevant for adaptive pricing where the tax component
    /// must be tracked separately in your Dodo balance.
    /// </summary>
    public int? SettlementTax
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("settlement_tax");
        }
        init { this._rawData.Set("settlement_tax", value); }
    }

    /// <summary>
    /// Current status of the payment intent
    /// </summary>
    public ApiEnum<string, IntentStatus>? Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, IntentStatus>>("status");
        }
        init { this._rawData.Set("status", value); }
    }

    /// <summary>
    /// Identifier of the subscription if payment is part of a subscription. A multi-subscription
    /// payment leaves this null, because no single subscription owns the payment.
    /// Read `subscription_ids` for those.
    /// </summary>
    public string? SubscriptionID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("subscription_id");
        }
        init { this._rawData.Set("subscription_id", value); }
    }

    /// <summary>
    /// Amount of tax collected in the currency's smallest unit (e.g. cents for USD,
    /// yen for JPY, fils for KWD)
    /// </summary>
    public int? Tax
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("tax");
        }
        init { this._rawData.Set("tax", value); }
    }

    /// <summary>
    /// The time when the customer accepted the policy links. Null when `terms_accepted`
    /// is false.
    /// </summary>
    public DateTimeOffset? TermsAcceptedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("terms_accepted_at");
        }
        init { this._rawData.Set("terms_accepted_at", value); }
    }

    /// <summary>
    /// How the cardholder completed the 3DS authentication. The value is null when
    /// the processor does not report it.
    /// </summary>
    public ApiEnum<string, ThreeDSFlow>? ThreeDSFlow
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, ThreeDSFlow>>("three_ds_flow");
        }
        init { this._rawData.Set("three_ds_flow", value); }
    }

    /// <summary>
    /// The result of the 3DS authentication, as the processor reports it. The value
    /// is null when the processor reports no 3DS data, for example when the payment
    /// did not use 3DS.
    /// </summary>
    public ApiEnum<string, ThreeDSStatus>? ThreeDSStatus
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, ThreeDSStatus>>(
                "three_ds_status"
            );
        }
        init { this._rawData.Set("three_ds_status", value); }
    }

    /// <summary>
    /// The 3DS protocol version, for example `2.2.0`. The value is null when the
    /// processor does not report it.
    /// </summary>
    public string? ThreeDSVersion
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("three_ds_version");
        }
        init { this._rawData.Set("three_ds_version", value); }
    }

    /// <summary>
    /// Timestamp when the payment was last updated
    /// </summary>
    public DateTimeOffset? UpdatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("updated_at");
        }
        init { this._rawData.Set("updated_at", value); }
    }

    /// <summary>
    /// The upsell journey, when the payment is for an upsell offer. The value is
    /// null for each other payment, also for the first payment of the journey. Refer
    /// to `GET /upsell-journeys/{id}`.
    /// </summary>
    public string? UpsellJourneyID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("upsell_journey_id");
        }
        init { this._rawData.Set("upsell_journey_id", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.AcceptedPolicies)
        {
            item.Validate();
        }
        this.Billing.Validate();
        _ = this.BrandID;
        _ = this.BusinessID;
        _ = this.CreatedAt;
        this.Currency.Validate();
        this.Customer.Validate();
        _ = this.DigitalProductsDelivered;
        foreach (var item in this.Disputes)
        {
            item.Validate();
        }
        _ = this.IncludesUsage;
        _ = this.IsMultiSubscription;
        _ = this.IsUpdatePaymentMethod;
        foreach (var item in this.Metadata.Values)
        {
            item.Validate();
        }
        _ = this.PaymentID;
        this.PaymentProvider.Validate();
        foreach (var item in this.Refunds)
        {
            item.Validate();
        }
        _ = this.RetryAttempt;
        foreach (var item in this.ServicePeriods)
        {
            item.Validate();
        }
        _ = this.SettlementAmount;
        this.SettlementCurrency.Validate();
        _ = this.SubscriptionIds;
        _ = this.TermsAccepted;
        _ = this.TotalAmount;
        _ = this.CardExpMonth;
        _ = this.CardExpYear;
        _ = this.CardHolderName;
        this.CardIssuingCountry?.Validate();
        _ = this.CardLastFour;
        _ = this.CardNetwork;
        _ = this.CardType;
        this.ChargeType?.Validate();
        _ = this.CheckoutSessionID;
        foreach (var item in this.CustomFieldResponses ?? [])
        {
            item.Validate();
        }
        _ = this.DiscountID;
        foreach (var item in this.Discounts ?? [])
        {
            item.Validate();
        }
        _ = this.ErrorCode;
        _ = this.ErrorMessage;
        _ = this.InvoiceID;
        _ = this.InvoiceUrl;
        _ = this.PaymentLink;
        _ = this.PaymentMethod;
        _ = this.PaymentMethodID;
        _ = this.PaymentMethodType;
        foreach (var item in this.ProductCart ?? [])
        {
            item.Validate();
        }
        this.RefundStatus?.Validate();
        _ = this.SettlementFee;
        _ = this.SettlementTax;
        this.Status?.Validate();
        _ = this.SubscriptionID;
        _ = this.Tax;
        _ = this.TermsAcceptedAt;
        this.ThreeDSFlow?.Validate();
        this.ThreeDSStatus?.Validate();
        _ = this.ThreeDSVersion;
        _ = this.UpdatedAt;
        _ = this.UpsellJourneyID;
    }

    public Payment() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Payment(Payment payment)
        : base(payment) { }
#pragma warning restore CS8618

    public Payment(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Payment(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="PaymentFromRaw.FromRawUnchecked"/>
    public static Payment FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class PaymentFromRaw : IFromRawJson<Payment>
{
    /// <inheritdoc/>
    public Payment FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Payment.FromRawUnchecked(rawData);
}

/// <summary>
/// Which processor handled this payment. `stripe` / `adyen` for BYOP routes (the
/// merchant's own payment connector); `dodo` for everything Dodo processed itself.
/// </summary>
[JsonConverter(typeof(global::DodoPayments.Client.Models.Payments.PaymentProviderConverter))]
public enum PaymentProvider
{
    Stripe,
    Adyen,
    Dodo,
}

sealed class PaymentProviderConverter
    : JsonConverter<global::DodoPayments.Client.Models.Payments.PaymentProvider>
{
    public override global::DodoPayments.Client.Models.Payments.PaymentProvider Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "stripe" => global::DodoPayments.Client.Models.Payments.PaymentProvider.Stripe,
            "adyen" => global::DodoPayments.Client.Models.Payments.PaymentProvider.Adyen,
            "dodo" => global::DodoPayments.Client.Models.Payments.PaymentProvider.Dodo,
            _ => (global::DodoPayments.Client.Models.Payments.PaymentProvider)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        global::DodoPayments.Client.Models.Payments.PaymentProvider value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                global::DodoPayments.Client.Models.Payments.PaymentProvider.Stripe => "stripe",
                global::DodoPayments.Client.Models.Payments.PaymentProvider.Adyen => "adyen",
                global::DodoPayments.Client.Models.Payments.PaymentProvider.Dodo => "dodo",
                _ => throw new DodoPaymentsInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

[JsonConverter(typeof(JsonModelConverter<ProductCart, ProductCartFromRaw>))]
public sealed record class ProductCart : JsonModel
{
    public required string ProductID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("product_id");
        }
        init { this._rawData.Set("product_id", value); }
    }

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
    /// The add-ons of this product line. Empty when the line has no add-ons.
    /// </summary>
    public IReadOnlyList<Subscriptions::AddonCartResponseItem>? Addons
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<Subscriptions::AddonCartResponseItem>
            >("addons");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<Subscriptions::AddonCartResponseItem>?>(
                "addons",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ProductID;
        _ = this.Quantity;
        foreach (var item in this.Addons ?? [])
        {
            item.Validate();
        }
    }

    public ProductCart() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ProductCart(ProductCart productCart)
        : base(productCart) { }
#pragma warning restore CS8618

    public ProductCart(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ProductCart(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ProductCartFromRaw.FromRawUnchecked"/>
    public static ProductCart FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ProductCartFromRaw : IFromRawJson<ProductCart>
{
    /// <inheritdoc/>
    public ProductCart FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        ProductCart.FromRawUnchecked(rawData);
}
