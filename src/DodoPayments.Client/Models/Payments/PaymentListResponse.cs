using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;
using DodoPayments.Client.Models.Disputes;
using Misc = DodoPayments.Client.Models.Misc;

namespace DodoPayments.Client.Models.Payments;

[JsonConverter(typeof(JsonModelConverter<PaymentListResponse, PaymentListResponseFromRaw>))]
public sealed record class PaymentListResponse : JsonModel
{
    /// <summary>
    /// The country of the billing address of the payment.
    /// </summary>
    public required ApiEnum<string, Misc::CountryCode> BillingCountry
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, Misc::CountryCode>>(
                "billing_country"
            );
        }
        init { this._rawData.Set("billing_country", value); }
    }

    public required string BrandID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("brand_id");
        }
        init { this._rawData.Set("brand_id", value); }
    }

    public required DateTimeOffset CreatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("created_at");
        }
        init { this._rawData.Set("created_at", value); }
    }

    public required ApiEnum<string, Misc::Currency> Currency
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, Misc::Currency>>("currency");
        }
        init { this._rawData.Set("currency", value); }
    }

    public required CustomerLimitedDetails Customer
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<CustomerLimitedDetails>("customer");
        }
        init { this._rawData.Set("customer", value); }
    }

    public required bool DigitalProductsDelivered
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("digital_products_delivered");
        }
        init { this._rawData.Set("digital_products_delivered", value); }
    }

    public required bool HasLicenseKey
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("has_license_key");
        }
        init { this._rawData.Set("has_license_key", value); }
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
    /// Arbitrary key-value metadata. Values can be string, integer, number, or boolean.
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
    public required ApiEnum<string, PaymentListResponsePaymentProvider> PaymentProvider
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, PaymentListResponsePaymentProvider>
            >("payment_provider");
        }
        init { this._rawData.Set("payment_provider", value); }
    }

    /// <summary>
    /// The retry attempt number of this payment. The value is `0` for the original
    /// payment. Each retry after a failed subscription renewal adds `1`. The value
    /// is always `0` for a payment that is not for a subscription.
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
    /// The ID of the checkout session for this payment. The value is null when the
    /// payment does not use a checkout session.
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
    /// The most recent dispute status for this payment. None if no disputes exist.
    /// </summary>
    public ApiEnum<string, DisputeDisputeStatus>? DisputeStatus
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, DisputeDisputeStatus>>(
                "dispute_status"
            );
        }
        init { this._rawData.Set("dispute_status", value); }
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

    public string? PaymentMethod
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("payment_method");
        }
        init { this._rawData.Set("payment_method", value); }
    }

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

    public ApiEnum<string, IntentStatus>? Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, IntentStatus>>("status");
        }
        init { this._rawData.Set("status", value); }
    }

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
        this.BillingCountry.Validate();
        _ = this.BrandID;
        _ = this.CreatedAt;
        this.Currency.Validate();
        this.Customer.Validate();
        _ = this.DigitalProductsDelivered;
        _ = this.HasLicenseKey;
        _ = this.IncludesUsage;
        _ = this.IsMultiSubscription;
        foreach (var item in this.Metadata.Values)
        {
            item.Validate();
        }
        _ = this.PaymentID;
        this.PaymentProvider.Validate();
        _ = this.RetryAttempt;
        foreach (var item in this.ServicePeriods)
        {
            item.Validate();
        }
        _ = this.SubscriptionIds;
        _ = this.TotalAmount;
        _ = this.CardExpMonth;
        _ = this.CardExpYear;
        _ = this.CardLastFour;
        _ = this.CardNetwork;
        _ = this.CardType;
        this.ChargeType?.Validate();
        _ = this.CheckoutSessionID;
        this.DisputeStatus?.Validate();
        _ = this.InvoiceID;
        _ = this.InvoiceUrl;
        _ = this.PaymentMethod;
        _ = this.PaymentMethodType;
        this.RefundStatus?.Validate();
        this.Status?.Validate();
        _ = this.SubscriptionID;
        this.ThreeDSFlow?.Validate();
        this.ThreeDSStatus?.Validate();
        _ = this.ThreeDSVersion;
        _ = this.UpsellJourneyID;
    }

    public PaymentListResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public PaymentListResponse(PaymentListResponse paymentListResponse)
        : base(paymentListResponse) { }
#pragma warning restore CS8618

    public PaymentListResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    PaymentListResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="PaymentListResponseFromRaw.FromRawUnchecked"/>
    public static PaymentListResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class PaymentListResponseFromRaw : IFromRawJson<PaymentListResponse>
{
    /// <inheritdoc/>
    public PaymentListResponse FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        PaymentListResponse.FromRawUnchecked(rawData);
}

/// <summary>
/// Which processor handled this payment. `stripe` / `adyen` for BYOP routes (the
/// merchant's own payment connector); `dodo` for everything Dodo processed itself.
/// </summary>
[JsonConverter(typeof(PaymentListResponsePaymentProviderConverter))]
public enum PaymentListResponsePaymentProvider
{
    Stripe,
    Adyen,
    Dodo,
}

sealed class PaymentListResponsePaymentProviderConverter
    : JsonConverter<PaymentListResponsePaymentProvider>
{
    public override PaymentListResponsePaymentProvider Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "stripe" => PaymentListResponsePaymentProvider.Stripe,
            "adyen" => PaymentListResponsePaymentProvider.Adyen,
            "dodo" => PaymentListResponsePaymentProvider.Dodo,
            _ => (PaymentListResponsePaymentProvider)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        PaymentListResponsePaymentProvider value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                PaymentListResponsePaymentProvider.Stripe => "stripe",
                PaymentListResponsePaymentProvider.Adyen => "adyen",
                PaymentListResponsePaymentProvider.Dodo => "dodo",
                _ => throw new DodoPaymentsInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
