using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;
using DodoPayments.Client.Models.Entitlements;
using DodoPayments.Client.Models.Misc;
using DodoPayments.Client.Models.Products.LocalizedPrices;
using Balances = DodoPayments.Client.Models.CreditEntitlements.Balances;
using Customers = DodoPayments.Client.Models.Customers;
using Discounts = DodoPayments.Client.Models.Discounts;
using Disputes = DodoPayments.Client.Models.Disputes;
using Grants = DodoPayments.Client.Models.Entitlements.Grants;
using Invoices = DodoPayments.Client.Models.Invoices;
using LicenseKeys = DodoPayments.Client.Models.LicenseKeys;
using Payments = DodoPayments.Client.Models.Payments;
using Products = DodoPayments.Client.Models.Products;
using Refunds = DodoPayments.Client.Models.Refunds;
using Subscriptions = DodoPayments.Client.Models.Subscriptions;

namespace DodoPayments.Client.Models.WebhookEvents;

[JsonConverter(typeof(JsonModelConverter<WebhookPayload, WebhookPayloadFromRaw>))]
public sealed record class WebhookPayload : JsonModel
{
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
    /// The latest data at the time of delivery attempt
    /// </summary>
    public required Data Data
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<Data>("data");
        }
        init { this._rawData.Set("data", value); }
    }

    /// <summary>
    /// The timestamp of when the event occurred (not necessarily the same of when
    /// it was delivered)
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
    /// Event types for Dodo events
    /// </summary>
    public required ApiEnum<string, WebhookEventType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, WebhookEventType>>("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.BusinessID;
        this.Data.Validate();
        _ = this.Timestamp;
        this.Type.Validate();
    }

    public WebhookPayload() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public WebhookPayload(WebhookPayload webhookPayload)
        : base(webhookPayload) { }
#pragma warning restore CS8618

    public WebhookPayload(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    WebhookPayload(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="WebhookPayloadFromRaw.FromRawUnchecked"/>
    public static WebhookPayload FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class WebhookPayloadFromRaw : IFromRawJson<WebhookPayload>
{
    /// <inheritdoc/>
    public WebhookPayload FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        WebhookPayload.FromRawUnchecked(rawData);
}

/// <summary>
/// The latest data at the time of delivery attempt
/// </summary>
[JsonConverter(typeof(DataConverter))]
public record class Data : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json
    {
        get
        {
            return this._element ??= JsonSerializer.SerializeToElement(
                this.Value,
                ModelBase.SerializerOptions
            );
        }
    }

    public Payments::BillingAddress? Billing
    {
        get
        {
            return Match<Payments::BillingAddress?>(
                payment: (x) => x.Billing,
                subscription: (x) => x.Billing,
                refund: (_) => null,
                dispute: (_) => null,
                licenseKey: (_) => null,
                payout: (_) => null,
                creditLedgerEntry: (_) => null,
                creditBalanceLow: (_) => null,
                creditAutoTopUp: (_) => null,
                abandonedCheckout: (_) => null,
                dunningAttempt: (_) => null,
                entitlementGrant: (_) => null,
                invoice: (_) => null,
                checkoutSessionBlocked: (_) => null,
                checkoutSession: (_) => null,
                customer: (_) => null,
                product: (_) => null,
                discount: (_) => null
            );
        }
    }

    public string? BrandID
    {
        get
        {
            return Match<string?>(
                payment: (x) => x.BrandID,
                subscription: (x) => x.BrandID,
                refund: (x) => x.BrandID,
                dispute: (x) => x.BrandID,
                licenseKey: (x) => x.BrandID,
                payout: (_) => null,
                creditLedgerEntry: (x) => x.BrandID,
                creditBalanceLow: (x) => x.BrandID,
                creditAutoTopUp: (x) => x.BrandID,
                abandonedCheckout: (x) => x.BrandID,
                dunningAttempt: (x) => x.BrandID,
                entitlementGrant: (x) => x.BrandID,
                invoice: (_) => null,
                checkoutSessionBlocked: (_) => null,
                checkoutSession: (_) => null,
                customer: (_) => null,
                product: (x) => x.BrandID,
                discount: (_) => null
            );
        }
    }

    public string? BusinessID
    {
        get
        {
            return Match<string?>(
                payment: (x) => x.BusinessID,
                subscription: (_) => null,
                refund: (x) => x.BusinessID,
                dispute: (x) => x.BusinessID,
                licenseKey: (x) => x.BusinessID,
                payout: (x) => x.BusinessID,
                creditLedgerEntry: (x) => x.BusinessID,
                creditBalanceLow: (_) => null,
                creditAutoTopUp: (_) => null,
                abandonedCheckout: (_) => null,
                dunningAttempt: (_) => null,
                entitlementGrant: (x) => x.BusinessID,
                invoice: (x) => x.BusinessID,
                checkoutSessionBlocked: (_) => null,
                checkoutSession: (_) => null,
                customer: (x) => x.BusinessID,
                product: (x) => x.BusinessID,
                discount: (x) => x.BusinessID
            );
        }
    }

    public DateTimeOffset? CreatedAt
    {
        get
        {
            return Match<DateTimeOffset?>(
                payment: (x) => x.CreatedAt,
                subscription: (x) => x.CreatedAt,
                refund: (x) => x.CreatedAt,
                dispute: (x) => x.CreatedAt,
                licenseKey: (x) => x.CreatedAt,
                payout: (x) => x.CreatedAt,
                creditLedgerEntry: (x) => x.CreatedAt,
                creditBalanceLow: (_) => null,
                creditAutoTopUp: (_) => null,
                abandonedCheckout: (_) => null,
                dunningAttempt: (x) => x.CreatedAt,
                entitlementGrant: (x) => x.CreatedAt,
                invoice: (x) => x.CreatedAt,
                checkoutSessionBlocked: (_) => null,
                checkoutSession: (x) => x.CreatedAt,
                customer: (x) => x.CreatedAt,
                product: (x) => x.CreatedAt,
                discount: (x) => x.CreatedAt
            );
        }
    }

    public string? PaymentID
    {
        get
        {
            return Match<string?>(
                payment: (x) => x.PaymentID,
                subscription: (x) => x.PaymentID,
                refund: (x) => x.PaymentID,
                dispute: (x) => x.PaymentID,
                licenseKey: (x) => x.PaymentID,
                payout: (_) => null,
                creditLedgerEntry: (_) => null,
                creditBalanceLow: (_) => null,
                creditAutoTopUp: (x) => x.PaymentID,
                abandonedCheckout: (x) => x.PaymentID,
                dunningAttempt: (x) => x.PaymentID,
                entitlementGrant: (x) => x.PaymentID,
                invoice: (_) => null,
                checkoutSessionBlocked: (_) => null,
                checkoutSession: (x) => x.PaymentID,
                customer: (_) => null,
                product: (_) => null,
                discount: (_) => null
            );
        }
    }

    public int? TotalAmount
    {
        get
        {
            return Match<int?>(
                payment: (x) => x.TotalAmount,
                subscription: (_) => null,
                refund: (_) => null,
                dispute: (_) => null,
                licenseKey: (_) => null,
                payout: (_) => null,
                creditLedgerEntry: (_) => null,
                creditBalanceLow: (_) => null,
                creditAutoTopUp: (_) => null,
                abandonedCheckout: (_) => null,
                dunningAttempt: (_) => null,
                entitlementGrant: (_) => null,
                invoice: (x) => x.TotalAmount,
                checkoutSessionBlocked: (_) => null,
                checkoutSession: (_) => null,
                customer: (_) => null,
                product: (_) => null,
                discount: (_) => null
            );
        }
    }

    public string? CheckoutSessionID
    {
        get
        {
            return Match<string?>(
                payment: (x) => x.CheckoutSessionID,
                subscription: (_) => null,
                refund: (_) => null,
                dispute: (_) => null,
                licenseKey: (_) => null,
                payout: (_) => null,
                creditLedgerEntry: (_) => null,
                creditBalanceLow: (_) => null,
                creditAutoTopUp: (_) => null,
                abandonedCheckout: (_) => null,
                dunningAttempt: (_) => null,
                entitlementGrant: (_) => null,
                invoice: (_) => null,
                checkoutSessionBlocked: (x) => x.CheckoutSessionID,
                checkoutSession: (x) => x.CheckoutSessionID,
                customer: (_) => null,
                product: (_) => null,
                discount: (_) => null
            );
        }
    }

    public string? DiscountID
    {
        get
        {
            return Match<string?>(
                payment: (x) => x.DiscountID,
                subscription: (x) => x.DiscountID,
                refund: (_) => null,
                dispute: (_) => null,
                licenseKey: (_) => null,
                payout: (_) => null,
                creditLedgerEntry: (_) => null,
                creditBalanceLow: (_) => null,
                creditAutoTopUp: (_) => null,
                abandonedCheckout: (_) => null,
                dunningAttempt: (_) => null,
                entitlementGrant: (_) => null,
                invoice: (_) => null,
                checkoutSessionBlocked: (_) => null,
                checkoutSession: (_) => null,
                customer: (_) => null,
                product: (_) => null,
                discount: (x) => x.DiscountID
            );
        }
    }

    public string? ErrorCode
    {
        get
        {
            return Match<string?>(
                payment: (x) => x.ErrorCode,
                subscription: (_) => null,
                refund: (_) => null,
                dispute: (_) => null,
                licenseKey: (_) => null,
                payout: (_) => null,
                creditLedgerEntry: (_) => null,
                creditBalanceLow: (_) => null,
                creditAutoTopUp: (_) => null,
                abandonedCheckout: (_) => null,
                dunningAttempt: (_) => null,
                entitlementGrant: (x) => x.ErrorCode,
                invoice: (_) => null,
                checkoutSessionBlocked: (_) => null,
                checkoutSession: (_) => null,
                customer: (_) => null,
                product: (_) => null,
                discount: (_) => null
            );
        }
    }

    public string? ErrorMessage
    {
        get
        {
            return Match<string?>(
                payment: (x) => x.ErrorMessage,
                subscription: (_) => null,
                refund: (_) => null,
                dispute: (_) => null,
                licenseKey: (_) => null,
                payout: (_) => null,
                creditLedgerEntry: (_) => null,
                creditBalanceLow: (_) => null,
                creditAutoTopUp: (_) => null,
                abandonedCheckout: (_) => null,
                dunningAttempt: (_) => null,
                entitlementGrant: (x) => x.ErrorMessage,
                invoice: (_) => null,
                checkoutSessionBlocked: (_) => null,
                checkoutSession: (_) => null,
                customer: (_) => null,
                product: (_) => null,
                discount: (_) => null
            );
        }
    }

    public string? InvoiceID
    {
        get
        {
            return Match<string?>(
                payment: (x) => x.InvoiceID,
                subscription: (_) => null,
                refund: (_) => null,
                dispute: (_) => null,
                licenseKey: (_) => null,
                payout: (_) => null,
                creditLedgerEntry: (_) => null,
                creditBalanceLow: (_) => null,
                creditAutoTopUp: (x) => x.InvoiceID,
                abandonedCheckout: (_) => null,
                dunningAttempt: (_) => null,
                entitlementGrant: (_) => null,
                invoice: (x) => x.InvoiceID,
                checkoutSessionBlocked: (_) => null,
                checkoutSession: (_) => null,
                customer: (_) => null,
                product: (_) => null,
                discount: (_) => null
            );
        }
    }

    public string? PaymentMethod
    {
        get
        {
            return Match<string?>(
                payment: (x) => x.PaymentMethod,
                subscription: (_) => null,
                refund: (_) => null,
                dispute: (_) => null,
                licenseKey: (_) => null,
                payout: (x) => x.PaymentMethod,
                creditLedgerEntry: (_) => null,
                creditBalanceLow: (_) => null,
                creditAutoTopUp: (_) => null,
                abandonedCheckout: (_) => null,
                dunningAttempt: (_) => null,
                entitlementGrant: (_) => null,
                invoice: (_) => null,
                checkoutSessionBlocked: (_) => null,
                checkoutSession: (_) => null,
                customer: (_) => null,
                product: (_) => null,
                discount: (_) => null
            );
        }
    }

    public string? PaymentMethodID
    {
        get
        {
            return Match<string?>(
                payment: (x) => x.PaymentMethodID,
                subscription: (x) => x.PaymentMethodID,
                refund: (_) => null,
                dispute: (_) => null,
                licenseKey: (_) => null,
                payout: (_) => null,
                creditLedgerEntry: (_) => null,
                creditBalanceLow: (_) => null,
                creditAutoTopUp: (_) => null,
                abandonedCheckout: (_) => null,
                dunningAttempt: (_) => null,
                entitlementGrant: (_) => null,
                invoice: (x) => x.PaymentMethodID,
                checkoutSessionBlocked: (_) => null,
                checkoutSession: (_) => null,
                customer: (_) => null,
                product: (_) => null,
                discount: (_) => null
            );
        }
    }

    public string? SubscriptionID
    {
        get
        {
            return Match<string?>(
                payment: (x) => x.SubscriptionID,
                subscription: (x) => x.SubscriptionID,
                refund: (_) => null,
                dispute: (_) => null,
                licenseKey: (x) => x.SubscriptionID,
                payout: (_) => null,
                creditLedgerEntry: (_) => null,
                creditBalanceLow: (x) => x.SubscriptionID,
                creditAutoTopUp: (x) => x.SubscriptionID,
                abandonedCheckout: (_) => null,
                dunningAttempt: (x) => x.SubscriptionID,
                entitlementGrant: (x) => x.SubscriptionID,
                invoice: (_) => null,
                checkoutSessionBlocked: (_) => null,
                checkoutSession: (_) => null,
                customer: (_) => null,
                product: (_) => null,
                discount: (_) => null
            );
        }
    }

    public DateTimeOffset? TermsAcceptedAt
    {
        get
        {
            return Match<DateTimeOffset?>(
                payment: (x) => x.TermsAcceptedAt,
                subscription: (_) => null,
                refund: (_) => null,
                dispute: (x) => x.TermsAcceptedAt,
                licenseKey: (_) => null,
                payout: (_) => null,
                creditLedgerEntry: (_) => null,
                creditBalanceLow: (_) => null,
                creditAutoTopUp: (_) => null,
                abandonedCheckout: (_) => null,
                dunningAttempt: (_) => null,
                entitlementGrant: (_) => null,
                invoice: (_) => null,
                checkoutSessionBlocked: (_) => null,
                checkoutSession: (_) => null,
                customer: (_) => null,
                product: (_) => null,
                discount: (_) => null
            );
        }
    }

    public DateTimeOffset? UpdatedAt
    {
        get
        {
            return Match<DateTimeOffset?>(
                payment: (x) => x.UpdatedAt,
                subscription: (_) => null,
                refund: (_) => null,
                dispute: (_) => null,
                licenseKey: (_) => null,
                payout: (x) => x.UpdatedAt,
                creditLedgerEntry: (_) => null,
                creditBalanceLow: (_) => null,
                creditAutoTopUp: (_) => null,
                abandonedCheckout: (_) => null,
                dunningAttempt: (_) => null,
                entitlementGrant: (x) => x.UpdatedAt,
                invoice: (_) => null,
                checkoutSessionBlocked: (_) => null,
                checkoutSession: (x) => x.UpdatedAt,
                customer: (_) => null,
                product: (x) => x.UpdatedAt,
                discount: (_) => null
            );
        }
    }

    public JsonElement PayloadType
    {
        get
        {
            return Match(
                payment: (x) => x.PayloadType,
                subscription: (x) => x.PayloadType,
                refund: (x) => x.PayloadType,
                dispute: (x) => x.PayloadType,
                licenseKey: (x) => x.PayloadType,
                payout: (x) => x.PayloadType,
                creditLedgerEntry: (x) => x.PayloadType,
                creditBalanceLow: (x) => x.PayloadType,
                creditAutoTopUp: (x) => x.PayloadType,
                abandonedCheckout: (x) => x.PayloadType,
                dunningAttempt: (x) => x.PayloadType,
                entitlementGrant: (x) => x.PayloadType,
                invoice: (x) => x.PayloadType,
                checkoutSessionBlocked: (x) => x.PayloadType,
                checkoutSession: (x) => x.PayloadType,
                customer: (x) => x.PayloadType,
                product: (x) => x.PayloadType,
                discount: (x) => x.PayloadType
            );
        }
    }

    public string? ProductID
    {
        get
        {
            return Match<string?>(
                payment: (_) => null,
                subscription: (x) => x.ProductID,
                refund: (_) => null,
                dispute: (_) => null,
                licenseKey: (x) => x.ProductID,
                payout: (_) => null,
                creditLedgerEntry: (_) => null,
                creditBalanceLow: (_) => null,
                creditAutoTopUp: (_) => null,
                abandonedCheckout: (_) => null,
                dunningAttempt: (_) => null,
                entitlementGrant: (_) => null,
                invoice: (_) => null,
                checkoutSessionBlocked: (_) => null,
                checkoutSession: (_) => null,
                customer: (_) => null,
                product: (x) => x.ProductID,
                discount: (_) => null
            );
        }
    }

    public ApiEnum<string, Invoices::InvoiceCollectionMethod>? CollectionMethod
    {
        get
        {
            return Match<ApiEnum<string, Invoices::InvoiceCollectionMethod>?>(
                payment: (_) => null,
                subscription: (x) => x.CollectionMethod,
                refund: (_) => null,
                dispute: (_) => null,
                licenseKey: (_) => null,
                payout: (_) => null,
                creditLedgerEntry: (_) => null,
                creditBalanceLow: (_) => null,
                creditAutoTopUp: (_) => null,
                abandonedCheckout: (_) => null,
                dunningAttempt: (_) => null,
                entitlementGrant: (_) => null,
                invoice: (x) => x.CollectionMethod,
                checkoutSessionBlocked: (_) => null,
                checkoutSession: (_) => null,
                customer: (_) => null,
                product: (_) => null,
                discount: (_) => null
            );
        }
    }

    public DateTimeOffset? ExpiresAt
    {
        get
        {
            return Match<DateTimeOffset?>(
                payment: (_) => null,
                subscription: (x) => x.ExpiresAt,
                refund: (_) => null,
                dispute: (_) => null,
                licenseKey: (x) => x.ExpiresAt,
                payout: (_) => null,
                creditLedgerEntry: (_) => null,
                creditBalanceLow: (_) => null,
                creditAutoTopUp: (_) => null,
                abandonedCheckout: (_) => null,
                dunningAttempt: (_) => null,
                entitlementGrant: (_) => null,
                invoice: (_) => null,
                checkoutSessionBlocked: (_) => null,
                checkoutSession: (x) => x.ExpiresAt,
                customer: (_) => null,
                product: (_) => null,
                discount: (x) => x.ExpiresAt
            );
        }
    }

    public int? PaymentTermsDays
    {
        get
        {
            return Match<int?>(
                payment: (_) => null,
                subscription: (x) => x.PaymentTermsDays,
                refund: (_) => null,
                dispute: (_) => null,
                licenseKey: (_) => null,
                payout: (_) => null,
                creditLedgerEntry: (_) => null,
                creditBalanceLow: (_) => null,
                creditAutoTopUp: (_) => null,
                abandonedCheckout: (_) => null,
                dunningAttempt: (_) => null,
                entitlementGrant: (_) => null,
                invoice: (x) => x.PaymentTermsDays,
                checkoutSessionBlocked: (_) => null,
                checkoutSession: (_) => null,
                customer: (_) => null,
                product: (_) => null,
                discount: (_) => null
            );
        }
    }

    public string? Reason
    {
        get
        {
            return Match<string?>(
                payment: (_) => null,
                subscription: (_) => null,
                refund: (x) => x.Reason,
                dispute: (x) => x.Reason,
                licenseKey: (_) => null,
                payout: (_) => null,
                creditLedgerEntry: (_) => null,
                creditBalanceLow: (_) => null,
                creditAutoTopUp: (_) => null,
                abandonedCheckout: (_) => null,
                dunningAttempt: (_) => null,
                entitlementGrant: (_) => null,
                invoice: (_) => null,
                checkoutSessionBlocked: (_) => null,
                checkoutSession: (_) => null,
                customer: (_) => null,
                product: (_) => null,
                discount: (_) => null
            );
        }
    }

    public string? Remarks
    {
        get
        {
            return Match<string?>(
                payment: (_) => null,
                subscription: (_) => null,
                refund: (_) => null,
                dispute: (x) => x.Remarks,
                licenseKey: (_) => null,
                payout: (x) => x.Remarks,
                creditLedgerEntry: (_) => null,
                creditBalanceLow: (_) => null,
                creditAutoTopUp: (_) => null,
                abandonedCheckout: (_) => null,
                dunningAttempt: (_) => null,
                entitlementGrant: (_) => null,
                invoice: (_) => null,
                checkoutSessionBlocked: (_) => null,
                checkoutSession: (_) => null,
                customer: (_) => null,
                product: (_) => null,
                discount: (_) => null
            );
        }
    }

    public string? ID
    {
        get
        {
            return Match<string?>(
                payment: (_) => null,
                subscription: (_) => null,
                refund: (_) => null,
                dispute: (_) => null,
                licenseKey: (x) => x.ID,
                payout: (_) => null,
                creditLedgerEntry: (x) => x.ID,
                creditBalanceLow: (_) => null,
                creditAutoTopUp: (_) => null,
                abandonedCheckout: (_) => null,
                dunningAttempt: (_) => null,
                entitlementGrant: (x) => x.ID,
                invoice: (_) => null,
                checkoutSessionBlocked: (_) => null,
                checkoutSession: (_) => null,
                customer: (_) => null,
                product: (_) => null,
                discount: (_) => null
            );
        }
    }

    public string? CustomerID
    {
        get
        {
            return Match<string?>(
                payment: (_) => null,
                subscription: (_) => null,
                refund: (_) => null,
                dispute: (_) => null,
                licenseKey: (x) => x.CustomerID,
                payout: (_) => null,
                creditLedgerEntry: (x) => x.CustomerID,
                creditBalanceLow: (x) => x.CustomerID,
                creditAutoTopUp: (x) => x.CustomerID,
                abandonedCheckout: (x) => x.CustomerID,
                dunningAttempt: (x) => x.CustomerID,
                entitlementGrant: (x) => x.CustomerID,
                invoice: (_) => null,
                checkoutSessionBlocked: (_) => null,
                checkoutSession: (x) => x.CustomerID,
                customer: (x) => x.CustomerID,
                product: (_) => null,
                discount: (_) => null
            );
        }
    }

    public string? Name
    {
        get
        {
            return Match<string?>(
                payment: (_) => null,
                subscription: (_) => null,
                refund: (_) => null,
                dispute: (_) => null,
                licenseKey: (_) => null,
                payout: (x) => x.Name,
                creditLedgerEntry: (_) => null,
                creditBalanceLow: (_) => null,
                creditAutoTopUp: (_) => null,
                abandonedCheckout: (_) => null,
                dunningAttempt: (_) => null,
                entitlementGrant: (_) => null,
                invoice: (_) => null,
                checkoutSessionBlocked: (_) => null,
                checkoutSession: (_) => null,
                customer: (x) => x.Name,
                product: (x) => x.Name,
                discount: (x) => x.Name
            );
        }
    }

    public string? CreditEntitlementID
    {
        get
        {
            return Match<string?>(
                payment: (_) => null,
                subscription: (_) => null,
                refund: (_) => null,
                dispute: (_) => null,
                licenseKey: (_) => null,
                payout: (_) => null,
                creditLedgerEntry: (x) => x.CreditEntitlementID,
                creditBalanceLow: (x) => x.CreditEntitlementID,
                creditAutoTopUp: (x) => x.CreditEntitlementID,
                abandonedCheckout: (_) => null,
                dunningAttempt: (_) => null,
                entitlementGrant: (_) => null,
                invoice: (_) => null,
                checkoutSessionBlocked: (_) => null,
                checkoutSession: (_) => null,
                customer: (_) => null,
                product: (_) => null,
                discount: (_) => null
            );
        }
    }

    public string? Description
    {
        get
        {
            return Match<string?>(
                payment: (_) => null,
                subscription: (_) => null,
                refund: (_) => null,
                dispute: (_) => null,
                licenseKey: (_) => null,
                payout: (_) => null,
                creditLedgerEntry: (x) => x.Description,
                creditBalanceLow: (_) => null,
                creditAutoTopUp: (_) => null,
                abandonedCheckout: (_) => null,
                dunningAttempt: (_) => null,
                entitlementGrant: (_) => null,
                invoice: (_) => null,
                checkoutSessionBlocked: (_) => null,
                checkoutSession: (_) => null,
                customer: (_) => null,
                product: (x) => x.Description,
                discount: (_) => null
            );
        }
    }

    public string? CreditEntitlementName
    {
        get
        {
            return Match<string?>(
                payment: (_) => null,
                subscription: (_) => null,
                refund: (_) => null,
                dispute: (_) => null,
                licenseKey: (_) => null,
                payout: (_) => null,
                creditLedgerEntry: (_) => null,
                creditBalanceLow: (x) => x.CreditEntitlementName,
                creditAutoTopUp: (x) => x.CreditEntitlementName,
                abandonedCheckout: (_) => null,
                dunningAttempt: (_) => null,
                entitlementGrant: (_) => null,
                invoice: (_) => null,
                checkoutSessionBlocked: (_) => null,
                checkoutSession: (_) => null,
                customer: (_) => null,
                product: (_) => null,
                discount: (_) => null
            );
        }
    }

    public Products::ProductDigitalProductDelivery? DigitalProductDelivery
    {
        get
        {
            return Match<Products::ProductDigitalProductDelivery?>(
                payment: (_) => null,
                subscription: (_) => null,
                refund: (_) => null,
                dispute: (_) => null,
                licenseKey: (_) => null,
                payout: (_) => null,
                creditLedgerEntry: (_) => null,
                creditBalanceLow: (_) => null,
                creditAutoTopUp: (_) => null,
                abandonedCheckout: (_) => null,
                dunningAttempt: (_) => null,
                entitlementGrant: (x) => x.DigitalProductDelivery,
                invoice: (_) => null,
                checkoutSessionBlocked: (_) => null,
                checkoutSession: (_) => null,
                customer: (_) => null,
                product: (x) => x.DigitalProductDelivery,
                discount: (_) => null
            );
        }
    }

    public Data(Payment value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Data(Subscription value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Data(Refund value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Data(Dispute value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Data(LicenseKey value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Data(Payout value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Data(CreditLedgerEntry value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Data(CreditBalanceLow value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Data(CreditAutoTopUp value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Data(AbandonedCheckout value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Data(DunningAttempt value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Data(EntitlementGrant value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Data(Invoice value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Data(CheckoutSessionBlocked value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Data(CheckoutSession value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Data(Customer value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Data(Product value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Data(Discount value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Data(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Payment"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickPayment(out var value)) {
    ///     // `value` is of type `Payment`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickPayment([NotNullWhen(true)] out Payment? value)
    {
        value = this.Value as Payment;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Subscription"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSubscription(out var value)) {
    ///     // `value` is of type `Subscription`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSubscription([NotNullWhen(true)] out Subscription? value)
    {
        value = this.Value as Subscription;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Refund"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickRefund(out var value)) {
    ///     // `value` is of type `Refund`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickRefund([NotNullWhen(true)] out Refund? value)
    {
        value = this.Value as Refund;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Dispute"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickDispute(out var value)) {
    ///     // `value` is of type `Dispute`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickDispute([NotNullWhen(true)] out Dispute? value)
    {
        value = this.Value as Dispute;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="LicenseKey"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickLicenseKey(out var value)) {
    ///     // `value` is of type `LicenseKey`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickLicenseKey([NotNullWhen(true)] out LicenseKey? value)
    {
        value = this.Value as LicenseKey;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Payout"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickPayout(out var value)) {
    ///     // `value` is of type `Payout`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickPayout([NotNullWhen(true)] out Payout? value)
    {
        value = this.Value as Payout;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CreditLedgerEntry"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCreditLedgerEntry(out var value)) {
    ///     // `value` is of type `CreditLedgerEntry`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCreditLedgerEntry([NotNullWhen(true)] out CreditLedgerEntry? value)
    {
        value = this.Value as CreditLedgerEntry;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CreditBalanceLow"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCreditBalanceLow(out var value)) {
    ///     // `value` is of type `CreditBalanceLow`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCreditBalanceLow([NotNullWhen(true)] out CreditBalanceLow? value)
    {
        value = this.Value as CreditBalanceLow;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CreditAutoTopUp"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCreditAutoTopUp(out var value)) {
    ///     // `value` is of type `CreditAutoTopUp`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCreditAutoTopUp([NotNullWhen(true)] out CreditAutoTopUp? value)
    {
        value = this.Value as CreditAutoTopUp;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="AbandonedCheckout"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickAbandonedCheckout(out var value)) {
    ///     // `value` is of type `AbandonedCheckout`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAbandonedCheckout([NotNullWhen(true)] out AbandonedCheckout? value)
    {
        value = this.Value as AbandonedCheckout;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="DunningAttempt"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickDunningAttempt(out var value)) {
    ///     // `value` is of type `DunningAttempt`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickDunningAttempt([NotNullWhen(true)] out DunningAttempt? value)
    {
        value = this.Value as DunningAttempt;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="EntitlementGrant"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickEntitlementGrant(out var value)) {
    ///     // `value` is of type `EntitlementGrant`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickEntitlementGrant([NotNullWhen(true)] out EntitlementGrant? value)
    {
        value = this.Value as EntitlementGrant;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Invoice"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickInvoice(out var value)) {
    ///     // `value` is of type `Invoice`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickInvoice([NotNullWhen(true)] out Invoice? value)
    {
        value = this.Value as Invoice;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CheckoutSessionBlocked"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCheckoutSessionBlocked(out var value)) {
    ///     // `value` is of type `CheckoutSessionBlocked`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCheckoutSessionBlocked([NotNullWhen(true)] out CheckoutSessionBlocked? value)
    {
        value = this.Value as CheckoutSessionBlocked;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CheckoutSession"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCheckoutSession(out var value)) {
    ///     // `value` is of type `CheckoutSession`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCheckoutSession([NotNullWhen(true)] out CheckoutSession? value)
    {
        value = this.Value as CheckoutSession;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Customer"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCustomer(out var value)) {
    ///     // `value` is of type `Customer`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCustomer([NotNullWhen(true)] out Customer? value)
    {
        value = this.Value as Customer;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Product"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickProduct(out var value)) {
    ///     // `value` is of type `Product`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickProduct([NotNullWhen(true)] out Product? value)
    {
        value = this.Value as Product;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Discount"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickDiscount(out var value)) {
    ///     // `value` is of type `Discount`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickDiscount([NotNullWhen(true)] out Discount? value)
    {
        value = this.Value as Discount;
        return value != null;
    }

    /// <summary>
    /// Calls the function parameter corresponding to the variant the instance was constructed with.
    ///
    /// <para>Use the <c>TryPick</c> method(s) if you don't need to handle every variant, or <see cref="Match"/>
    /// if you need your function parameters to return something.</para>
    ///
    /// <exception cref="DodoPaymentsInvalidDataException">
    /// Thrown when the instance was constructed with an unknown variant (e.g. deserialized from raw data
    /// that doesn't match any variant's expected shape).
    /// </exception>
    ///
    /// <example>
    /// <code>
    /// instance.Switch(
    ///     (Payment value) =&gt; {...},
    ///     (Subscription value) =&gt; {...},
    ///     (Refund value) =&gt; {...},
    ///     (Dispute value) =&gt; {...},
    ///     (LicenseKey value) =&gt; {...},
    ///     (Payout value) =&gt; {...},
    ///     (CreditLedgerEntry value) =&gt; {...},
    ///     (CreditBalanceLow value) =&gt; {...},
    ///     (CreditAutoTopUp value) =&gt; {...},
    ///     (AbandonedCheckout value) =&gt; {...},
    ///     (DunningAttempt value) =&gt; {...},
    ///     (EntitlementGrant value) =&gt; {...},
    ///     (Invoice value) =&gt; {...},
    ///     (CheckoutSessionBlocked value) =&gt; {...},
    ///     (CheckoutSession value) =&gt; {...},
    ///     (Customer value) =&gt; {...},
    ///     (Product value) =&gt; {...},
    ///     (Discount value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<Payment> payment,
        Action<Subscription> subscription,
        Action<Refund> refund,
        Action<Dispute> dispute,
        Action<LicenseKey> licenseKey,
        Action<Payout> payout,
        Action<CreditLedgerEntry> creditLedgerEntry,
        Action<CreditBalanceLow> creditBalanceLow,
        Action<CreditAutoTopUp> creditAutoTopUp,
        Action<AbandonedCheckout> abandonedCheckout,
        Action<DunningAttempt> dunningAttempt,
        Action<EntitlementGrant> entitlementGrant,
        Action<Invoice> invoice,
        Action<CheckoutSessionBlocked> checkoutSessionBlocked,
        Action<CheckoutSession> checkoutSession,
        Action<Customer> customer,
        Action<Product> product,
        Action<Discount> discount
    )
    {
        switch (this.Value)
        {
            case Payment value:
                payment(value);
                break;
            case Subscription value:
                subscription(value);
                break;
            case Refund value:
                refund(value);
                break;
            case Dispute value:
                dispute(value);
                break;
            case LicenseKey value:
                licenseKey(value);
                break;
            case Payout value:
                payout(value);
                break;
            case CreditLedgerEntry value:
                creditLedgerEntry(value);
                break;
            case CreditBalanceLow value:
                creditBalanceLow(value);
                break;
            case CreditAutoTopUp value:
                creditAutoTopUp(value);
                break;
            case AbandonedCheckout value:
                abandonedCheckout(value);
                break;
            case DunningAttempt value:
                dunningAttempt(value);
                break;
            case EntitlementGrant value:
                entitlementGrant(value);
                break;
            case Invoice value:
                invoice(value);
                break;
            case CheckoutSessionBlocked value:
                checkoutSessionBlocked(value);
                break;
            case CheckoutSession value:
                checkoutSession(value);
                break;
            case Customer value:
                customer(value);
                break;
            case Product value:
                product(value);
                break;
            case Discount value:
                discount(value);
                break;
            default:
                throw new DodoPaymentsInvalidDataException(
                    "Data did not match any variant of Data"
                );
        }
    }

    /// <summary>
    /// Calls the function parameter corresponding to the variant the instance was constructed with and
    /// returns its result.
    ///
    /// <para>Use the <c>TryPick</c> method(s) if you don't need to handle every variant, or <see cref="Switch"/>
    /// if you don't need your function parameters to return a value.</para>
    ///
    /// <exception cref="DodoPaymentsInvalidDataException">
    /// Thrown when the instance was constructed with an unknown variant (e.g. deserialized from raw data
    /// that doesn't match any variant's expected shape).
    /// </exception>
    ///
    /// <example>
    /// <code>
    /// var result = instance.Match(
    ///     (Payment value) =&gt; {...},
    ///     (Subscription value) =&gt; {...},
    ///     (Refund value) =&gt; {...},
    ///     (Dispute value) =&gt; {...},
    ///     (LicenseKey value) =&gt; {...},
    ///     (Payout value) =&gt; {...},
    ///     (CreditLedgerEntry value) =&gt; {...},
    ///     (CreditBalanceLow value) =&gt; {...},
    ///     (CreditAutoTopUp value) =&gt; {...},
    ///     (AbandonedCheckout value) =&gt; {...},
    ///     (DunningAttempt value) =&gt; {...},
    ///     (EntitlementGrant value) =&gt; {...},
    ///     (Invoice value) =&gt; {...},
    ///     (CheckoutSessionBlocked value) =&gt; {...},
    ///     (CheckoutSession value) =&gt; {...},
    ///     (Customer value) =&gt; {...},
    ///     (Product value) =&gt; {...},
    ///     (Discount value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<Payment, T> payment,
        Func<Subscription, T> subscription,
        Func<Refund, T> refund,
        Func<Dispute, T> dispute,
        Func<LicenseKey, T> licenseKey,
        Func<Payout, T> payout,
        Func<CreditLedgerEntry, T> creditLedgerEntry,
        Func<CreditBalanceLow, T> creditBalanceLow,
        Func<CreditAutoTopUp, T> creditAutoTopUp,
        Func<AbandonedCheckout, T> abandonedCheckout,
        Func<DunningAttempt, T> dunningAttempt,
        Func<EntitlementGrant, T> entitlementGrant,
        Func<Invoice, T> invoice,
        Func<CheckoutSessionBlocked, T> checkoutSessionBlocked,
        Func<CheckoutSession, T> checkoutSession,
        Func<Customer, T> customer,
        Func<Product, T> product,
        Func<Discount, T> discount
    )
    {
        return this.Value switch
        {
            Payment value => payment(value),
            Subscription value => subscription(value),
            Refund value => refund(value),
            Dispute value => dispute(value),
            LicenseKey value => licenseKey(value),
            Payout value => payout(value),
            CreditLedgerEntry value => creditLedgerEntry(value),
            CreditBalanceLow value => creditBalanceLow(value),
            CreditAutoTopUp value => creditAutoTopUp(value),
            AbandonedCheckout value => abandonedCheckout(value),
            DunningAttempt value => dunningAttempt(value),
            EntitlementGrant value => entitlementGrant(value),
            Invoice value => invoice(value),
            CheckoutSessionBlocked value => checkoutSessionBlocked(value),
            CheckoutSession value => checkoutSession(value),
            Customer value => customer(value),
            Product value => product(value),
            Discount value => discount(value),
            _ => throw new DodoPaymentsInvalidDataException(
                "Data did not match any variant of Data"
            ),
        };
    }

    public static implicit operator Data(Payment value) => new(value);

    public static implicit operator Data(Subscription value) => new(value);

    public static implicit operator Data(Refund value) => new(value);

    public static implicit operator Data(Dispute value) => new(value);

    public static implicit operator Data(LicenseKey value) => new(value);

    public static implicit operator Data(Payout value) => new(value);

    public static implicit operator Data(CreditLedgerEntry value) => new(value);

    public static implicit operator Data(CreditBalanceLow value) => new(value);

    public static implicit operator Data(CreditAutoTopUp value) => new(value);

    public static implicit operator Data(AbandonedCheckout value) => new(value);

    public static implicit operator Data(DunningAttempt value) => new(value);

    public static implicit operator Data(EntitlementGrant value) => new(value);

    public static implicit operator Data(Invoice value) => new(value);

    public static implicit operator Data(CheckoutSessionBlocked value) => new(value);

    public static implicit operator Data(CheckoutSession value) => new(value);

    public static implicit operator Data(Customer value) => new(value);

    public static implicit operator Data(Product value) => new(value);

    public static implicit operator Data(Discount value) => new(value);

    /// <summary>
    /// Validates that the instance was constructed with a known variant and that this variant is valid
    /// (based on its own <c>Validate</c> method).
    ///
    /// <para>This is useful for instances constructed from raw JSON data (e.g. deserialized from an API response).</para>
    ///
    /// <exception cref="DodoPaymentsInvalidDataException">
    /// Thrown when the instance does not pass validation.
    /// </exception>
    /// </summary>
    public override void Validate()
    {
        if (this.Value == null)
        {
            throw new DodoPaymentsInvalidDataException("Data did not match any variant of Data");
        }
        this.Switch(
            (payment) => payment.Validate(),
            (subscription) => subscription.Validate(),
            (refund) => refund.Validate(),
            (dispute) => dispute.Validate(),
            (licenseKey) => licenseKey.Validate(),
            (payout) => payout.Validate(),
            (creditLedgerEntry) => creditLedgerEntry.Validate(),
            (creditBalanceLow) => creditBalanceLow.Validate(),
            (creditAutoTopUp) => creditAutoTopUp.Validate(),
            (abandonedCheckout) => abandonedCheckout.Validate(),
            (dunningAttempt) => dunningAttempt.Validate(),
            (entitlementGrant) => entitlementGrant.Validate(),
            (invoice) => invoice.Validate(),
            (checkoutSessionBlocked) => checkoutSessionBlocked.Validate(),
            (checkoutSession) => checkoutSession.Validate(),
            (customer) => customer.Validate(),
            (product) => product.Validate(),
            (discount) => discount.Validate()
        );
    }

    public virtual bool Equals(Data? other) =>
        other != null
        && this.VariantIndex() == other.VariantIndex()
        && JsonElement.DeepEquals(this.Json, other.Json);

    public override int GetHashCode()
    {
        return 0;
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(this.Json),
            ModelBase.ToStringSerializerOptions
        );

    int VariantIndex()
    {
        return this.Value switch
        {
            Payment _ => 0,
            Subscription _ => 1,
            Refund _ => 2,
            Dispute _ => 3,
            LicenseKey _ => 4,
            Payout _ => 5,
            CreditLedgerEntry _ => 6,
            CreditBalanceLow _ => 7,
            CreditAutoTopUp _ => 8,
            AbandonedCheckout _ => 9,
            DunningAttempt _ => 10,
            EntitlementGrant _ => 11,
            Invoice _ => 12,
            CheckoutSessionBlocked _ => 13,
            CheckoutSession _ => 14,
            Customer _ => 15,
            Product _ => 16,
            Discount _ => 17,
            _ => -1,
        };
    }
}

sealed class DataConverter : JsonConverter<Data>
{
    public override Data? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        string? payloadType;
        try
        {
            payloadType = element.GetProperty("payload_type").GetString();
        }
        catch
        {
            payloadType = null;
        }

        switch (payloadType)
        {
            case "Payment":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<Payment>(element, options);
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "Subscription":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<Subscription>(element, options);
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "Refund":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<Refund>(element, options);
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "Dispute":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<Dispute>(element, options);
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "LicenseKey":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<LicenseKey>(element, options);
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "Payout":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<Payout>(element, options);
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "CreditLedgerEntry":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<CreditLedgerEntry>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "CreditBalanceLow":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<CreditBalanceLow>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "CreditAutoTopUp":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<CreditAutoTopUp>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "AbandonedCheckout":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<AbandonedCheckout>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "DunningAttempt":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<DunningAttempt>(element, options);
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "EntitlementGrant":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<EntitlementGrant>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "Invoice":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<Invoice>(element, options);
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "CheckoutSessionBlocked":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<CheckoutSessionBlocked>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "CheckoutSession":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<CheckoutSession>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "Customer":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<Customer>(element, options);
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "Product":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<Product>(element, options);
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "Discount":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<Discount>(element, options);
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            default:
            {
                return new Data(element);
            }
        }
    }

    public override void Write(Utf8JsonWriter writer, Data value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(writer, value.Json, options);
    }
}

[JsonConverter(typeof(JsonModelConverter<Payment, PaymentFromRaw>))]
public sealed record class Payment : JsonModel
{
    /// <summary>
    /// The policy links that the customer accepted, one item for each brand. Empty
    /// when `terms_accepted` is false.
    /// </summary>
    public required IReadOnlyList<Payments::AcceptedPolicy> AcceptedPolicies
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<Payments::AcceptedPolicy>>(
                "accepted_policies"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<Payments::AcceptedPolicy>>(
                "accepted_policies",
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
    public required IReadOnlyList<Disputes::Dispute> Disputes
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<Disputes::Dispute>>("disputes");
        }
        init
        {
            this._rawData.Set<ImmutableArray<Disputes::Dispute>>(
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
    public required ApiEnum<string, Payments::PaymentProvider> PaymentProvider
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, Payments::PaymentProvider>>(
                "payment_provider"
            );
        }
        init { this._rawData.Set("payment_provider", value); }
    }

    /// <summary>
    /// List of refunds issued for this payment
    /// </summary>
    public required IReadOnlyList<Payments::RefundListItem> Refunds
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<Payments::RefundListItem>>(
                "refunds"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<Payments::RefundListItem>>(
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
    public required IReadOnlyList<Payments::SubscriptionServicePeriod> ServicePeriods
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<Payments::SubscriptionServicePeriod>
            >("service_periods");
        }
        init
        {
            this._rawData.Set<ImmutableArray<Payments::SubscriptionServicePeriod>>(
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

    public required ApiEnum<string, Currency> SettlementCurrency
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, Currency>>("settlement_currency");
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
    /// ISO country code alpha2 variant
    /// </summary>
    public ApiEnum<string, CountryCode>? CardIssuingCountry
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, CountryCode>>(
                "card_issuing_country"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("card_issuing_country", value);
        }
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
    /// The type of subscription charge that a payment is for.
    ///
    /// <para>A payment has one invoice, and the invoice has one type. Thus each payment
    /// has one charge type. A payment that charges no subscription has no charge type.</para>
    ///
    /// <para>- `new`: the first payment of one or more subscriptions. A retry of
    /// that payment   is also `new`. A cart with new subscriptions and one-time products
    /// is `new`.   Read the one-time products from `product_cart`. - `renewal`:
    /// a charge at the billing date. A dunning retry and a manual retry of   that
    /// charge are also `renewal`. A `renewal` does not always extend the service
    ///   period. For example, the usage settlement of a paused subscription is a
    /// `renewal`   with `includes_usage` true and no entry in `service_periods`.
    /// Examine   `service_periods` before you extend access. - `plan_change`: a charge
    /// for a plan change. The change applies now or at the next billing date. - `on_demand`:
    /// an on-demand charge of an on-demand subscription.</para>
    /// </summary>
    public ApiEnum<string, Payments::ChargeType>? ChargeType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, Payments::ChargeType>>(
                "charge_type"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("charge_type", value);
        }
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
    public IReadOnlyList<Discounts::DiscountDetail>? Discounts
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<Discounts::DiscountDetail>>(
                "discounts"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<Discounts::DiscountDetail>?>(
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
    public IReadOnlyList<Payments::ProductCart>? ProductCart
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<Payments::ProductCart>>(
                "product_cart"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<Payments::ProductCart>?>(
                "product_cart",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public ApiEnum<string, Payments::PaymentRefundStatus>? RefundStatus
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, Payments::PaymentRefundStatus>>(
                "refund_status"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("refund_status", value);
        }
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

    public ApiEnum<string, Payments::IntentStatus>? Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, Payments::IntentStatus>>(
                "status"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("status", value);
        }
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
    /// How the cardholder completed the 3DS authentication.
    /// </summary>
    public ApiEnum<string, Payments::ThreeDSFlow>? ThreeDSFlow
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, Payments::ThreeDSFlow>>(
                "three_ds_flow"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("three_ds_flow", value);
        }
    }

    /// <summary>
    /// The result of the 3DS authentication of a card payment, as the processor reports it.
    /// </summary>
    public ApiEnum<string, Payments::ThreeDSStatus>? ThreeDSStatus
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, Payments::ThreeDSStatus>>(
                "three_ds_status"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("three_ds_status", value);
        }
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

    public JsonElement PayloadType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("payload_type");
        }
        init { this._rawData.Set("payload_type", value); }
    }

    public static implicit operator Payments::Payment(Payment payment) =>
        new()
        {
            AcceptedPolicies = payment.AcceptedPolicies,
            Billing = payment.Billing,
            BrandID = payment.BrandID,
            BusinessID = payment.BusinessID,
            CreatedAt = payment.CreatedAt,
            Currency = payment.Currency,
            Customer = payment.Customer,
            DigitalProductsDelivered = payment.DigitalProductsDelivered,
            Disputes = payment.Disputes,
            IncludesUsage = payment.IncludesUsage,
            IsMultiSubscription = payment.IsMultiSubscription,
            IsUpdatePaymentMethod = payment.IsUpdatePaymentMethod,
            Metadata = payment.Metadata,
            PaymentID = payment.PaymentID,
            PaymentProvider = payment.PaymentProvider,
            Refunds = payment.Refunds,
            RetryAttempt = payment.RetryAttempt,
            ServicePeriods = payment.ServicePeriods,
            SettlementAmount = payment.SettlementAmount,
            SettlementCurrency = payment.SettlementCurrency,
            SubscriptionIds = payment.SubscriptionIds,
            TermsAccepted = payment.TermsAccepted,
            TotalAmount = payment.TotalAmount,
            CardExpMonth = payment.CardExpMonth,
            CardExpYear = payment.CardExpYear,
            CardHolderName = payment.CardHolderName,
            CardIssuingCountry = payment.CardIssuingCountry,
            CardLastFour = payment.CardLastFour,
            CardNetwork = payment.CardNetwork,
            CardType = payment.CardType,
            ChargeType = payment.ChargeType,
            CheckoutSessionID = payment.CheckoutSessionID,
            CustomFieldResponses = payment.CustomFieldResponses,
            DiscountID = payment.DiscountID,
            Discounts = payment.Discounts,
            ErrorCode = payment.ErrorCode,
            ErrorMessage = payment.ErrorMessage,
            InvoiceID = payment.InvoiceID,
            InvoiceUrl = payment.InvoiceUrl,
            PaymentLink = payment.PaymentLink,
            PaymentMethod = payment.PaymentMethod,
            PaymentMethodID = payment.PaymentMethodID,
            PaymentMethodType = payment.PaymentMethodType,
            ProductCart = payment.ProductCart,
            RefundStatus = payment.RefundStatus,
            SettlementFee = payment.SettlementFee,
            SettlementTax = payment.SettlementTax,
            Status = payment.Status,
            SubscriptionID = payment.SubscriptionID,
            Tax = payment.Tax,
            TermsAcceptedAt = payment.TermsAcceptedAt,
            ThreeDSFlow = payment.ThreeDSFlow,
            ThreeDSStatus = payment.ThreeDSStatus,
            ThreeDSVersion = payment.ThreeDSVersion,
            UpdatedAt = payment.UpdatedAt,
        };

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
        if (!JsonElement.DeepEquals(this.PayloadType, JsonSerializer.SerializeToElement("Payment")))
        {
            throw new DodoPaymentsInvalidDataException("Invalid value given for constant");
        }
    }

    public Payment()
    {
        this.PayloadType = JsonSerializer.SerializeToElement("Payment");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Payment(Payment payment)
        : base(payment) { }
#pragma warning restore CS8618

    public Payment(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.PayloadType = JsonSerializer.SerializeToElement("Payment");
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
/// Response struct representing subscription details
/// </summary>
[JsonConverter(typeof(JsonModelConverter<Subscription, SubscriptionFromRaw>))]
public sealed record class Subscription : JsonModel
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

    public ApiEnum<string, Invoices::InvoiceCollectionMethod>? CollectionMethod
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, Invoices::InvoiceCollectionMethod>
            >("collection_method");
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
    public IReadOnlyList<Discounts::DiscountDetail>? Discounts
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<Discounts::DiscountDetail>>(
                "discounts"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<Discounts::DiscountDetail>?>(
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

    public JsonElement PayloadType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("payload_type");
        }
        init { this._rawData.Set("payload_type", value); }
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

    public static implicit operator Subscriptions::Subscription(Subscription subscription) =>
        new()
        {
            Addons = subscription.Addons,
            Billing = subscription.Billing,
            BillingMode = subscription.BillingMode,
            BrandID = subscription.BrandID,
            CancelAtNextBillingDate = subscription.CancelAtNextBillingDate,
            CreatedAt = subscription.CreatedAt,
            CreditEntitlementCart = subscription.CreditEntitlementCart,
            Currency = subscription.Currency,
            Customer = subscription.Customer,
            HasPaymentMethod = subscription.HasPaymentMethod,
            Metadata = subscription.Metadata,
            MeterCreditEntitlementCart = subscription.MeterCreditEntitlementCart,
            Meters = subscription.Meters,
            NextBillingDate = subscription.NextBillingDate,
            OnDemand = subscription.OnDemand,
            PauseAtNextBillingDate = subscription.PauseAtNextBillingDate,
            PaymentFrequencyCount = subscription.PaymentFrequencyCount,
            PaymentFrequencyInterval = subscription.PaymentFrequencyInterval,
            PreviousBillingDate = subscription.PreviousBillingDate,
            ProductID = subscription.ProductID,
            Quantity = subscription.Quantity,
            RecurringPreTaxAmount = subscription.RecurringPreTaxAmount,
            Status = subscription.Status,
            SubscriptionID = subscription.SubscriptionID,
            SubscriptionPeriodCount = subscription.SubscriptionPeriodCount,
            SubscriptionPeriodInterval = subscription.SubscriptionPeriodInterval,
            TaxInclusive = subscription.TaxInclusive,
            TrialPeriodDays = subscription.TrialPeriodDays,
            TrialType = subscription.TrialType,
            CancellationComment = subscription.CancellationComment,
            CancellationFeedback = subscription.CancellationFeedback,
            CancelledAt = subscription.CancelledAt,
            CancelledBy = subscription.CancelledBy,
            CollectionMethod = subscription.CollectionMethod,
            CustomFieldResponses = subscription.CustomFieldResponses,
            CustomerBusinessName = subscription.CustomerBusinessName,
            DiscountCyclesRemaining = subscription.DiscountCyclesRemaining,
            DiscountID = subscription.DiscountID,
            Discounts = subscription.Discounts,
            ExpiresAt = subscription.ExpiresAt,
            PausedAt = subscription.PausedAt,
            PaymentMethodID = subscription.PaymentMethodID,
            PaymentTermsDays = subscription.PaymentTermsDays,
            ResumesAt = subscription.ResumesAt,
            ScheduledChange = subscription.ScheduledChange,
            TaxID = subscription.TaxID,
            TrialAmount = subscription.TrialAmount,
            TrialEnd = subscription.TrialEnd,
            TrialStart = subscription.TrialStart,
            UsageThresholdAmount = subscription.UsageThresholdAmount,
            UsageThresholdFailureAction = subscription.UsageThresholdFailureAction,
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
        if (
            !JsonElement.DeepEquals(
                this.PayloadType,
                JsonSerializer.SerializeToElement("Subscription")
            )
        )
        {
            throw new DodoPaymentsInvalidDataException("Invalid value given for constant");
        }
        _ = this.PastDueEndsAt;
        _ = this.PaymentID;
    }

    public Subscription()
    {
        this.PayloadType = JsonSerializer.SerializeToElement("Subscription");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Subscription(Subscription subscription)
        : base(subscription) { }
#pragma warning restore CS8618

    public Subscription(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.PayloadType = JsonSerializer.SerializeToElement("Subscription");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Subscription(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionFromRaw.FromRawUnchecked"/>
    public static Subscription FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionFromRaw : IFromRawJson<Subscription>
{
    /// <inheritdoc/>
    public Subscription FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Subscription.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<IntersectionMember1, IntersectionMember1FromRaw>))]
public sealed record class IntersectionMember1 : JsonModel
{
    public JsonElement PayloadType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("payload_type");
        }
        init { this._rawData.Set("payload_type", value); }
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

    /// <inheritdoc/>
    public override void Validate()
    {
        if (
            !JsonElement.DeepEquals(
                this.PayloadType,
                JsonSerializer.SerializeToElement("Subscription")
            )
        )
        {
            throw new DodoPaymentsInvalidDataException("Invalid value given for constant");
        }
        _ = this.PastDueEndsAt;
        _ = this.PaymentID;
    }

    public IntersectionMember1()
    {
        this.PayloadType = JsonSerializer.SerializeToElement("Subscription");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public IntersectionMember1(IntersectionMember1 intersectionMember1)
        : base(intersectionMember1) { }
#pragma warning restore CS8618

    public IntersectionMember1(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.PayloadType = JsonSerializer.SerializeToElement("Subscription");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    IntersectionMember1(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IntersectionMember1FromRaw.FromRawUnchecked"/>
    public static IntersectionMember1 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class IntersectionMember1FromRaw : IFromRawJson<IntersectionMember1>
{
    /// <inheritdoc/>
    public IntersectionMember1 FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        IntersectionMember1.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<Refund, RefundFromRaw>))]
public sealed record class Refund : JsonModel
{
    /// <summary>
    /// Brand id this refund belongs to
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
    /// The unique identifier of the business issuing the refund.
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
    /// The timestamp of when the refund was created in UTC.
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
    /// If true the refund is a partial refund
    /// </summary>
    public required bool IsPartial
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("is_partial");
        }
        init { this._rawData.Set("is_partial", value); }
    }

    /// <summary>
    /// True when Dodo Payments made this refund automatically because of an Ethoca
    /// alert on the payment. An Ethoca alert refund is always a full refund.
    /// </summary>
    public required bool IsRefundedByEthoca
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("is_refunded_by_ethoca");
        }
        init { this._rawData.Set("is_refunded_by_ethoca", value); }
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
    /// The unique identifier of the payment associated with the refund.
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
    /// The unique identifier of the refund.
    /// </summary>
    public required string RefundID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("refund_id");
        }
        init { this._rawData.Set("refund_id", value); }
    }

    public required ApiEnum<string, Refunds::RefundStatus> Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, Refunds::RefundStatus>>("status");
        }
        init { this._rawData.Set("status", value); }
    }

    /// <summary>
    /// The refunded amount.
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

    public ApiEnum<string, Currency>? Currency
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, Currency>>("currency");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("currency", value);
        }
    }

    /// <summary>
    /// A fee that Dodo takes, net of its reversals.
    /// </summary>
    public FeeAmount? Fee
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<FeeAmount>("fee");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("fee", value);
        }
    }

    /// <summary>
    /// The reference number that the card network or the bank gives to the refund.
    /// The customer can give this number to their bank to trace the refund. It is
    /// null until the reference is available.
    /// </summary>
    public string? NetworkReference
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("network_reference");
        }
        init { this._rawData.Set("network_reference", value); }
    }

    /// <summary>
    /// The kind of reference number that the card network or the bank gives to a refund.
    /// </summary>
    public ApiEnum<string, Refunds::RefundNetworkReferenceType>? NetworkReferenceType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, Refunds::RefundNetworkReferenceType>
            >("network_reference_type");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("network_reference_type", value);
        }
    }

    /// <summary>
    /// The time in UTC when `network_reference` became available. It is null when
    /// the reference is not available, or when it became available before this field existed.
    /// </summary>
    public DateTimeOffset? NetworkReferenceUpdatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("network_reference_updated_at");
        }
        init { this._rawData.Set("network_reference_updated_at", value); }
    }

    /// <summary>
    /// The reason provided for the refund, if any. Optional.
    /// </summary>
    public string? Reason
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("reason");
        }
        init { this._rawData.Set("reason", value); }
    }

    public JsonElement PayloadType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("payload_type");
        }
        init { this._rawData.Set("payload_type", value); }
    }

    public static implicit operator Refunds::Refund(Refund refund) =>
        new()
        {
            BrandID = refund.BrandID,
            BusinessID = refund.BusinessID,
            CreatedAt = refund.CreatedAt,
            Customer = refund.Customer,
            IsPartial = refund.IsPartial,
            IsRefundedByEthoca = refund.IsRefundedByEthoca,
            Metadata = refund.Metadata,
            PaymentID = refund.PaymentID,
            RefundID = refund.RefundID,
            Status = refund.Status,
            Amount = refund.Amount,
            Currency = refund.Currency,
            Fee = refund.Fee,
            NetworkReference = refund.NetworkReference,
            NetworkReferenceType = refund.NetworkReferenceType,
            NetworkReferenceUpdatedAt = refund.NetworkReferenceUpdatedAt,
            Reason = refund.Reason,
        };

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.BrandID;
        _ = this.BusinessID;
        _ = this.CreatedAt;
        this.Customer.Validate();
        _ = this.IsPartial;
        _ = this.IsRefundedByEthoca;
        foreach (var item in this.Metadata.Values)
        {
            item.Validate();
        }
        _ = this.PaymentID;
        _ = this.RefundID;
        this.Status.Validate();
        _ = this.Amount;
        this.Currency?.Validate();
        this.Fee?.Validate();
        _ = this.NetworkReference;
        this.NetworkReferenceType?.Validate();
        _ = this.NetworkReferenceUpdatedAt;
        _ = this.Reason;
        if (!JsonElement.DeepEquals(this.PayloadType, JsonSerializer.SerializeToElement("Refund")))
        {
            throw new DodoPaymentsInvalidDataException("Invalid value given for constant");
        }
    }

    public Refund()
    {
        this.PayloadType = JsonSerializer.SerializeToElement("Refund");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Refund(Refund refund)
        : base(refund) { }
#pragma warning restore CS8618

    public Refund(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.PayloadType = JsonSerializer.SerializeToElement("Refund");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Refund(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="RefundFromRaw.FromRawUnchecked"/>
    public static Refund FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class RefundFromRaw : IFromRawJson<Refund>
{
    /// <inheritdoc/>
    public Refund FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Refund.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<Dispute, DisputeFromRaw>))]
public sealed record class Dispute : JsonModel
{
    /// <summary>
    /// The policy links that the customer accepted, one item for each brand.
    /// </summary>
    public required IReadOnlyList<Payments::AcceptedPolicy> AcceptedPolicies
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<Payments::AcceptedPolicy>>(
                "accepted_policies"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<Payments::AcceptedPolicy>>(
                "accepted_policies",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The amount involved in the dispute, represented as a string to accommodate precision.
    /// </summary>
    public required string Amount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("amount");
        }
        init { this._rawData.Set("amount", value); }
    }

    /// <summary>
    /// Brand id this dispute belongs to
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
    /// The unique identifier of the business involved in the dispute.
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
    /// The timestamp of when the dispute was created, in UTC.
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
    /// The currency of the disputed amount, represented as an ISO 4217 currency code.
    /// </summary>
    public required string Currency
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("currency");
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
    /// The unique identifier of the dispute.
    /// </summary>
    public required string DisputeID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("dispute_id");
        }
        init { this._rawData.Set("dispute_id", value); }
    }

    public required ApiEnum<string, Disputes::DisputeDisputeStage> DisputeStage
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, Disputes::DisputeDisputeStage>>(
                "dispute_stage"
            );
        }
        init { this._rawData.Set("dispute_stage", value); }
    }

    public required ApiEnum<string, Disputes::DisputeDisputeStatus> DisputeStatus
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, Disputes::DisputeDisputeStatus>>(
                "dispute_status"
            );
        }
        init { this._rawData.Set("dispute_status", value); }
    }

    /// <summary>
    /// The unique identifier of the payment associated with the dispute.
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
    /// Which processor handled the underlying payment. `stripe` / `adyen` for BYOP
    /// routes (the merchant's own payment connector); `dodo` for everything Dodo
    /// processed itself.
    /// </summary>
    public required ApiEnum<string, Disputes::PaymentProvider> PaymentProvider
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, Disputes::PaymentProvider>>(
                "payment_provider"
            );
        }
        init { this._rawData.Set("payment_provider", value); }
    }

    /// <summary>
    /// The time by which the merchant must respond to the dispute, in UTC. An open
    /// dispute that has no response by this time is accepted.
    /// </summary>
    public required DateTimeOffset RespondBy
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("respond_by");
        }
        init { this._rawData.Set("respond_by", value); }
    }

    /// <summary>
    /// The last save of the draft evidence of the merchant. Null when the dispute
    /// has no draft.
    /// </summary>
    public DateTimeOffset? DraftUpdatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("draft_updated_at");
        }
        init { this._rawData.Set("draft_updated_at", value); }
    }

    /// <summary>
    /// A fee that Dodo takes, net of its reversals.
    /// </summary>
    public FeeAmount? Fee
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<FeeAmount>("fee");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("fee", value);
        }
    }

    /// <summary>
    /// Whether the dispute was resolved by Rapid Dispute Resolution
    /// </summary>
    public bool? IsResolvedByRdr
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("is_resolved_by_rdr");
        }
        init { this._rawData.Set("is_resolved_by_rdr", value); }
    }

    /// <summary>
    /// The card network that has the reason code in its code list, for example `visa`
    /// or `upi`. If no list has the code, this is the network of the payment.
    /// </summary>
    public string? Network
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("network");
        }
        init { this._rawData.Set("network", value); }
    }

    /// <summary>
    /// The reason code that the card network gave to the dispute, for example `10.4`.
    /// </summary>
    public string? NetworkReasonCode
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("network_reason_code");
        }
        init { this._rawData.Set("network_reason_code", value); }
    }

    /// <summary>
    /// Reason for the dispute
    /// </summary>
    public string? Reason
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("reason");
        }
        init { this._rawData.Set("reason", value); }
    }

    /// <summary>
    /// A short name for the dispute reason, for example "Fraud: card-absent transaction".
    /// </summary>
    public string? ReasonTitle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("reason_title");
        }
        init { this._rawData.Set("reason_title", value); }
    }

    /// <summary>
    /// Remarks
    /// </summary>
    public string? Remarks
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("remarks");
        }
        init { this._rawData.Set("remarks", value); }
    }

    /// <summary>
    /// The time when the customer accepted the policy links of the merchant at checkout.
    /// For a payment of a subscription, this is the acceptance of the first payment.
    /// Null when the customer accepted no policy links.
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

    public JsonElement PayloadType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("payload_type");
        }
        init { this._rawData.Set("payload_type", value); }
    }

    public static implicit operator Disputes::GetDispute(Dispute dispute) =>
        new()
        {
            AcceptedPolicies = dispute.AcceptedPolicies,
            Amount = dispute.Amount,
            BrandID = dispute.BrandID,
            BusinessID = dispute.BusinessID,
            CreatedAt = dispute.CreatedAt,
            Currency = dispute.Currency,
            Customer = dispute.Customer,
            DisputeID = dispute.DisputeID,
            DisputeStage = dispute.DisputeStage,
            DisputeStatus = dispute.DisputeStatus,
            PaymentID = dispute.PaymentID,
            PaymentProvider = dispute.PaymentProvider,
            RespondBy = dispute.RespondBy,
            DraftUpdatedAt = dispute.DraftUpdatedAt,
            Fee = dispute.Fee,
            IsResolvedByRdr = dispute.IsResolvedByRdr,
            Network = dispute.Network,
            NetworkReasonCode = dispute.NetworkReasonCode,
            Reason = dispute.Reason,
            ReasonTitle = dispute.ReasonTitle,
            Remarks = dispute.Remarks,
            TermsAcceptedAt = dispute.TermsAcceptedAt,
        };

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.AcceptedPolicies)
        {
            item.Validate();
        }
        _ = this.Amount;
        _ = this.BrandID;
        _ = this.BusinessID;
        _ = this.CreatedAt;
        _ = this.Currency;
        this.Customer.Validate();
        _ = this.DisputeID;
        this.DisputeStage.Validate();
        this.DisputeStatus.Validate();
        _ = this.PaymentID;
        this.PaymentProvider.Validate();
        _ = this.RespondBy;
        _ = this.DraftUpdatedAt;
        this.Fee?.Validate();
        _ = this.IsResolvedByRdr;
        _ = this.Network;
        _ = this.NetworkReasonCode;
        _ = this.Reason;
        _ = this.ReasonTitle;
        _ = this.Remarks;
        _ = this.TermsAcceptedAt;
        if (!JsonElement.DeepEquals(this.PayloadType, JsonSerializer.SerializeToElement("Dispute")))
        {
            throw new DodoPaymentsInvalidDataException("Invalid value given for constant");
        }
    }

    public Dispute()
    {
        this.PayloadType = JsonSerializer.SerializeToElement("Dispute");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Dispute(Dispute dispute)
        : base(dispute) { }
#pragma warning restore CS8618

    public Dispute(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.PayloadType = JsonSerializer.SerializeToElement("Dispute");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Dispute(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="DisputeFromRaw.FromRawUnchecked"/>
    public static Dispute FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class DisputeFromRaw : IFromRawJson<Dispute>
{
    /// <inheritdoc/>
    public Dispute FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Dispute.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<LicenseKey, LicenseKeyFromRaw>))]
public sealed record class LicenseKey : JsonModel
{
    /// <summary>
    /// The unique identifier of the license key.
    /// </summary>
    public required string ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("id");
        }
        init { this._rawData.Set("id", value); }
    }

    /// <summary>
    /// Brand id this license key belongs to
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
    /// The unique identifier of the business associated with the license key.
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
    /// The timestamp indicating when the license key was created, in UTC.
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
    /// The unique identifier of the customer associated with the license key.
    /// </summary>
    public required string CustomerID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("customer_id");
        }
        init { this._rawData.Set("customer_id", value); }
    }

    /// <summary>
    /// The current number of instances activated for this license key.
    /// </summary>
    public required int InstancesCount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("instances_count");
        }
        init { this._rawData.Set("instances_count", value); }
    }

    /// <summary>
    /// The license key string.
    /// </summary>
    public required string Key
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("key");
        }
        init { this._rawData.Set("key", value); }
    }

    /// <summary>
    /// The unique identifier of the product associated with the license key.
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
    /// The source of the license key - 'auto' for keys generated by payment/subscription
    /// flows, 'import' for merchant-imported keys.
    /// </summary>
    public required ApiEnum<string, LicenseKeys::LicenseKeySource> Source
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, LicenseKeys::LicenseKeySource>>(
                "source"
            );
        }
        init { this._rawData.Set("source", value); }
    }

    public required ApiEnum<string, LicenseKeys::LicenseKeyStatus> Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, LicenseKeys::LicenseKeyStatus>>(
                "status"
            );
        }
        init { this._rawData.Set("status", value); }
    }

    /// <summary>
    /// The maximum number of activations allowed for this license key.
    /// </summary>
    public int? ActivationsLimit
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("activations_limit");
        }
        init { this._rawData.Set("activations_limit", value); }
    }

    /// <summary>
    /// The timestamp indicating when the license key expires, in UTC.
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
    /// The ID of the license key on the platform that you used before Dodo, if you
    /// gave one.
    /// </summary>
    public string? ExternalLicenseID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("external_license_id");
        }
        init { this._rawData.Set("external_license_id", value); }
    }

    /// <summary>
    /// The unique identifier of the payment associated with the license key, if any.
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

    /// <summary>
    /// The unique identifier of the subscription associated with the license key,
    /// if any.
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

    public JsonElement PayloadType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("payload_type");
        }
        init { this._rawData.Set("payload_type", value); }
    }

    public static implicit operator LicenseKeys::LicenseKey(LicenseKey licenseKey) =>
        new()
        {
            ID = licenseKey.ID,
            BrandID = licenseKey.BrandID,
            BusinessID = licenseKey.BusinessID,
            CreatedAt = licenseKey.CreatedAt,
            CustomerID = licenseKey.CustomerID,
            InstancesCount = licenseKey.InstancesCount,
            Key = licenseKey.Key,
            ProductID = licenseKey.ProductID,
            Source = licenseKey.Source,
            Status = licenseKey.Status,
            ActivationsLimit = licenseKey.ActivationsLimit,
            ExpiresAt = licenseKey.ExpiresAt,
            ExternalLicenseID = licenseKey.ExternalLicenseID,
            PaymentID = licenseKey.PaymentID,
            SubscriptionID = licenseKey.SubscriptionID,
        };

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.BrandID;
        _ = this.BusinessID;
        _ = this.CreatedAt;
        _ = this.CustomerID;
        _ = this.InstancesCount;
        _ = this.Key;
        _ = this.ProductID;
        this.Source.Validate();
        this.Status.Validate();
        _ = this.ActivationsLimit;
        _ = this.ExpiresAt;
        _ = this.ExternalLicenseID;
        _ = this.PaymentID;
        _ = this.SubscriptionID;
        if (
            !JsonElement.DeepEquals(
                this.PayloadType,
                JsonSerializer.SerializeToElement("LicenseKey")
            )
        )
        {
            throw new DodoPaymentsInvalidDataException("Invalid value given for constant");
        }
    }

    public LicenseKey()
    {
        this.PayloadType = JsonSerializer.SerializeToElement("LicenseKey");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public LicenseKey(LicenseKey licenseKey)
        : base(licenseKey) { }
#pragma warning restore CS8618

    public LicenseKey(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.PayloadType = JsonSerializer.SerializeToElement("LicenseKey");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    LicenseKey(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="LicenseKeyFromRaw.FromRawUnchecked"/>
    public static LicenseKey FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class LicenseKeyFromRaw : IFromRawJson<LicenseKey>
{
    /// <inheritdoc/>
    public LicenseKey FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        LicenseKey.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<Payout, PayoutFromRaw>))]
public sealed record class Payout : JsonModel
{
    /// <summary>
    /// The total amount of the payout.
    /// </summary>
    public required long Amount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("amount");
        }
        init { this._rawData.Set("amount", value); }
    }

    /// <summary>
    /// The unique identifier of the business associated with the payout.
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
    /// The total value of chargebacks associated with the payout.
    /// </summary>
    [Obsolete("Use the v3 payout breakup endpoints instead. Will be removed in a future release.")]
    public required long Chargebacks
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("chargebacks");
        }
        init { this._rawData.Set("chargebacks", value); }
    }

    /// <summary>
    /// The timestamp when the payout was created, in UTC.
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
    /// The currency of the payout, represented as an ISO 4217 currency code.
    /// </summary>
    public required ApiEnum<string, Currency> Currency
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, Currency>>("currency");
        }
        init { this._rawData.Set("currency", value); }
    }

    /// <summary>
    /// The fee charged for processing the payout.
    /// </summary>
    public required long Fee
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("fee");
        }
        init { this._rawData.Set("fee", value); }
    }

    public JsonElement PayloadType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("payload_type");
        }
        init { this._rawData.Set("payload_type", value); }
    }

    /// <summary>
    /// The payment method used for the payout (e.g., bank transfer, card, etc.).
    /// </summary>
    public required string PaymentMethod
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("payment_method");
        }
        init { this._rawData.Set("payment_method", value); }
    }

    /// <summary>
    /// The unique identifier of the payout.
    /// </summary>
    public required string PayoutID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("payout_id");
        }
        init { this._rawData.Set("payout_id", value); }
    }

    /// <summary>
    /// The total value of refunds associated with the payout.
    /// </summary>
    [Obsolete("Use the v3 payout breakup endpoints instead. Will be removed in a future release.")]
    public required long Refunds
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("refunds");
        }
        init { this._rawData.Set("refunds", value); }
    }

    /// <summary>
    /// The current status of the payout.
    /// </summary>
    public required ApiEnum<string, Status> Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, Status>>("status");
        }
        init { this._rawData.Set("status", value); }
    }

    /// <summary>
    /// The tax applied to the payout.
    /// </summary>
    [Obsolete("Use the v3 payout breakup endpoints instead. Will be removed in a future release.")]
    public required long Tax
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("tax");
        }
        init { this._rawData.Set("tax", value); }
    }

    /// <summary>
    /// The timestamp when the payout was last updated, in UTC.
    /// </summary>
    public required DateTimeOffset UpdatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("updated_at");
        }
        init { this._rawData.Set("updated_at", value); }
    }

    /// <summary>
    /// The name of the payout recipient or purpose.
    /// </summary>
    public string? Name
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("name");
        }
        init { this._rawData.Set("name", value); }
    }

    /// <summary>
    /// The URL of the document associated with the payout.
    /// </summary>
    public string? PayoutDocumentUrl
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("payout_document_url");
        }
        init { this._rawData.Set("payout_document_url", value); }
    }

    /// <summary>
    /// Any additional remarks or notes associated with the payout.
    /// </summary>
    public string? Remarks
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("remarks");
        }
        init { this._rawData.Set("remarks", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Amount;
        _ = this.BusinessID;
        _ = this.Chargebacks;
        _ = this.CreatedAt;
        this.Currency.Validate();
        _ = this.Fee;
        if (!JsonElement.DeepEquals(this.PayloadType, JsonSerializer.SerializeToElement("Payout")))
        {
            throw new DodoPaymentsInvalidDataException("Invalid value given for constant");
        }
        _ = this.PaymentMethod;
        _ = this.PayoutID;
        _ = this.Refunds;
        this.Status.Validate();
        _ = this.Tax;
        _ = this.UpdatedAt;
        _ = this.Name;
        _ = this.PayoutDocumentUrl;
        _ = this.Remarks;
    }

    [Obsolete("Required properties are deprecated: chargebacks, refunds, tax")]
    public Payout()
    {
        this.PayloadType = JsonSerializer.SerializeToElement("Payout");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    [Obsolete("Required properties are deprecated: chargebacks, refunds, tax")]
    public Payout(Payout payout)
        : base(payout) { }
#pragma warning restore CS8618

    [Obsolete("Required properties are deprecated: chargebacks, refunds, tax")]
    public Payout(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.PayloadType = JsonSerializer.SerializeToElement("Payout");
    }

#pragma warning disable CS8618
    [Obsolete("Required properties are deprecated: chargebacks, refunds, tax")]
    [SetsRequiredMembers]
    Payout(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="PayoutFromRaw.FromRawUnchecked"/>
    public static Payout FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class PayoutFromRaw : IFromRawJson<Payout>
{
    /// <inheritdoc/>
    public Payout FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Payout.FromRawUnchecked(rawData);
}

/// <summary>
/// The current status of the payout.
/// </summary>
[JsonConverter(typeof(StatusConverter))]
public enum Status
{
    NotInitiated,
    InProgress,
    OnHold,
    Failed,
    Success,
}

sealed class StatusConverter : JsonConverter<Status>
{
    public override Status Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "not_initiated" => Status.NotInitiated,
            "in_progress" => Status.InProgress,
            "on_hold" => Status.OnHold,
            "failed" => Status.Failed,
            "success" => Status.Success,
            _ => (Status)(-1),
        };
    }

    public override void Write(Utf8JsonWriter writer, Status value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                Status.NotInitiated => "not_initiated",
                Status.InProgress => "in_progress",
                Status.OnHold => "on_hold",
                Status.Failed => "failed",
                Status.Success => "success",
                _ => throw new DodoPaymentsInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// Response for a ledger entry
/// </summary>
[JsonConverter(typeof(JsonModelConverter<CreditLedgerEntry, CreditLedgerEntryFromRaw>))]
public sealed record class CreditLedgerEntry : JsonModel
{
    public required string ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("id");
        }
        init { this._rawData.Set("id", value); }
    }

    public required string Amount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("amount");
        }
        init { this._rawData.Set("amount", value); }
    }

    public required string BalanceAfter
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("balance_after");
        }
        init { this._rawData.Set("balance_after", value); }
    }

    public required string BalanceBefore
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("balance_before");
        }
        init { this._rawData.Set("balance_before", value); }
    }

    /// <summary>
    /// Brand id this credit ledger entry belongs to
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

    public required string BusinessID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("business_id");
        }
        init { this._rawData.Set("business_id", value); }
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

    public required string CreditEntitlementID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("credit_entitlement_id");
        }
        init { this._rawData.Set("credit_entitlement_id", value); }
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

    public required bool IsCredit
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("is_credit");
        }
        init { this._rawData.Set("is_credit", value); }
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

    public required string OverageAfter
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("overage_after");
        }
        init { this._rawData.Set("overage_after", value); }
    }

    public required string OverageBefore
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("overage_before");
        }
        init { this._rawData.Set("overage_before", value); }
    }

    public required ApiEnum<string, Balances::TransactionType> TransactionType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, Balances::TransactionType>>(
                "transaction_type"
            );
        }
        init { this._rawData.Set("transaction_type", value); }
    }

    public string? Description
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("description");
        }
        init { this._rawData.Set("description", value); }
    }

    public string? GrantID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("grant_id");
        }
        init { this._rawData.Set("grant_id", value); }
    }

    public string? ReferenceID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("reference_id");
        }
        init { this._rawData.Set("reference_id", value); }
    }

    public string? ReferenceType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("reference_type");
        }
        init { this._rawData.Set("reference_type", value); }
    }

    public JsonElement PayloadType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("payload_type");
        }
        init { this._rawData.Set("payload_type", value); }
    }

    public static implicit operator Balances::CreditLedgerEntry(
        CreditLedgerEntry creditLedgerEntry
    ) =>
        new()
        {
            ID = creditLedgerEntry.ID,
            Amount = creditLedgerEntry.Amount,
            BalanceAfter = creditLedgerEntry.BalanceAfter,
            BalanceBefore = creditLedgerEntry.BalanceBefore,
            BrandID = creditLedgerEntry.BrandID,
            BusinessID = creditLedgerEntry.BusinessID,
            CreatedAt = creditLedgerEntry.CreatedAt,
            CreditEntitlementID = creditLedgerEntry.CreditEntitlementID,
            CustomerID = creditLedgerEntry.CustomerID,
            IsCredit = creditLedgerEntry.IsCredit,
            Metadata = creditLedgerEntry.Metadata,
            OverageAfter = creditLedgerEntry.OverageAfter,
            OverageBefore = creditLedgerEntry.OverageBefore,
            TransactionType = creditLedgerEntry.TransactionType,
            Description = creditLedgerEntry.Description,
            GrantID = creditLedgerEntry.GrantID,
            ReferenceID = creditLedgerEntry.ReferenceID,
            ReferenceType = creditLedgerEntry.ReferenceType,
        };

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.Amount;
        _ = this.BalanceAfter;
        _ = this.BalanceBefore;
        _ = this.BrandID;
        _ = this.BusinessID;
        _ = this.CreatedAt;
        _ = this.CreditEntitlementID;
        _ = this.CustomerID;
        _ = this.IsCredit;
        foreach (var item in this.Metadata.Values)
        {
            item.Validate();
        }
        _ = this.OverageAfter;
        _ = this.OverageBefore;
        this.TransactionType.Validate();
        _ = this.Description;
        _ = this.GrantID;
        _ = this.ReferenceID;
        _ = this.ReferenceType;
        if (
            !JsonElement.DeepEquals(
                this.PayloadType,
                JsonSerializer.SerializeToElement("CreditLedgerEntry")
            )
        )
        {
            throw new DodoPaymentsInvalidDataException("Invalid value given for constant");
        }
    }

    public CreditLedgerEntry()
    {
        this.PayloadType = JsonSerializer.SerializeToElement("CreditLedgerEntry");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CreditLedgerEntry(CreditLedgerEntry creditLedgerEntry)
        : base(creditLedgerEntry) { }
#pragma warning restore CS8618

    public CreditLedgerEntry(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.PayloadType = JsonSerializer.SerializeToElement("CreditLedgerEntry");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CreditLedgerEntry(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CreditLedgerEntryFromRaw.FromRawUnchecked"/>
    public static CreditLedgerEntry FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CreditLedgerEntryFromRaw : IFromRawJson<CreditLedgerEntry>
{
    /// <inheritdoc/>
    public CreditLedgerEntry FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        CreditLedgerEntry.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<CreditBalanceLow, CreditBalanceLowFromRaw>))]
public sealed record class CreditBalanceLow : JsonModel
{
    public required string AvailableBalance
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("available_balance");
        }
        init { this._rawData.Set("available_balance", value); }
    }

    /// <summary>
    /// Brand id this credit entitlement belongs to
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

    public JsonElement PayloadType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("payload_type");
        }
        init { this._rawData.Set("payload_type", value); }
    }

    public required string SubscriptionCreditsAmount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("subscription_credits_amount");
        }
        init { this._rawData.Set("subscription_credits_amount", value); }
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

    public required string ThresholdAmount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("threshold_amount");
        }
        init { this._rawData.Set("threshold_amount", value); }
    }

    public required int ThresholdPercent
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("threshold_percent");
        }
        init { this._rawData.Set("threshold_percent", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.AvailableBalance;
        _ = this.BrandID;
        _ = this.CreditEntitlementID;
        _ = this.CreditEntitlementName;
        _ = this.CustomerID;
        if (
            !JsonElement.DeepEquals(
                this.PayloadType,
                JsonSerializer.SerializeToElement("CreditBalanceLow")
            )
        )
        {
            throw new DodoPaymentsInvalidDataException("Invalid value given for constant");
        }
        _ = this.SubscriptionCreditsAmount;
        _ = this.SubscriptionID;
        _ = this.ThresholdAmount;
        _ = this.ThresholdPercent;
    }

    public CreditBalanceLow()
    {
        this.PayloadType = JsonSerializer.SerializeToElement("CreditBalanceLow");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CreditBalanceLow(CreditBalanceLow creditBalanceLow)
        : base(creditBalanceLow) { }
#pragma warning restore CS8618

    public CreditBalanceLow(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.PayloadType = JsonSerializer.SerializeToElement("CreditBalanceLow");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CreditBalanceLow(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CreditBalanceLowFromRaw.FromRawUnchecked"/>
    public static CreditBalanceLow FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CreditBalanceLowFromRaw : IFromRawJson<CreditBalanceLow>
{
    /// <inheritdoc/>
    public CreditBalanceLow FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        CreditBalanceLow.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<CreditAutoTopUp, CreditAutoTopUpFromRaw>))]
public sealed record class CreditAutoTopUp : JsonModel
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

    public JsonElement PayloadType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("payload_type");
        }
        init { this._rawData.Set("payload_type", value); }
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
        if (
            !JsonElement.DeepEquals(
                this.PayloadType,
                JsonSerializer.SerializeToElement("CreditAutoTopUp")
            )
        )
        {
            throw new DodoPaymentsInvalidDataException("Invalid value given for constant");
        }
        _ = this.SubscriptionID;
        _ = this.Amount;
        _ = this.Credits;
        this.Currency?.Validate();
        _ = this.FailureReason;
        _ = this.InvoiceID;
        _ = this.PaymentID;
    }

    public CreditAutoTopUp()
    {
        this.PayloadType = JsonSerializer.SerializeToElement("CreditAutoTopUp");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CreditAutoTopUp(CreditAutoTopUp creditAutoTopUp)
        : base(creditAutoTopUp) { }
#pragma warning restore CS8618

    public CreditAutoTopUp(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.PayloadType = JsonSerializer.SerializeToElement("CreditAutoTopUp");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CreditAutoTopUp(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CreditAutoTopUpFromRaw.FromRawUnchecked"/>
    public static CreditAutoTopUp FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CreditAutoTopUpFromRaw : IFromRawJson<CreditAutoTopUp>
{
    /// <inheritdoc/>
    public CreditAutoTopUp FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        CreditAutoTopUp.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<AbandonedCheckout, AbandonedCheckoutFromRaw>))]
public sealed record class AbandonedCheckout : JsonModel
{
    public required DateTimeOffset AbandonedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("abandoned_at");
        }
        init { this._rawData.Set("abandoned_at", value); }
    }

    public required ApiEnum<string, AbandonmentReason> AbandonmentReason
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, AbandonmentReason>>(
                "abandonment_reason"
            );
        }
        init { this._rawData.Set("abandonment_reason", value); }
    }

    /// <summary>
    /// Brand id this abandoned checkout belongs to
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

    public required string CustomerID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("customer_id");
        }
        init { this._rawData.Set("customer_id", value); }
    }

    public JsonElement PayloadType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("payload_type");
        }
        init { this._rawData.Set("payload_type", value); }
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

    public required ApiEnum<string, AbandonedCheckoutStatus> Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, AbandonedCheckoutStatus>>(
                "status"
            );
        }
        init { this._rawData.Set("status", value); }
    }

    public string? RecoveredPaymentID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("recovered_payment_id");
        }
        init { this._rawData.Set("recovered_payment_id", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.AbandonedAt;
        this.AbandonmentReason.Validate();
        _ = this.BrandID;
        _ = this.CustomerID;
        if (
            !JsonElement.DeepEquals(
                this.PayloadType,
                JsonSerializer.SerializeToElement("AbandonedCheckout")
            )
        )
        {
            throw new DodoPaymentsInvalidDataException("Invalid value given for constant");
        }
        _ = this.PaymentID;
        this.Status.Validate();
        _ = this.RecoveredPaymentID;
    }

    public AbandonedCheckout()
    {
        this.PayloadType = JsonSerializer.SerializeToElement("AbandonedCheckout");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public AbandonedCheckout(AbandonedCheckout abandonedCheckout)
        : base(abandonedCheckout) { }
#pragma warning restore CS8618

    public AbandonedCheckout(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.PayloadType = JsonSerializer.SerializeToElement("AbandonedCheckout");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    AbandonedCheckout(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="AbandonedCheckoutFromRaw.FromRawUnchecked"/>
    public static AbandonedCheckout FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class AbandonedCheckoutFromRaw : IFromRawJson<AbandonedCheckout>
{
    /// <inheritdoc/>
    public AbandonedCheckout FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        AbandonedCheckout.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(AbandonmentReasonConverter))]
public enum AbandonmentReason
{
    PaymentFailed,
    CheckoutIncomplete,
}

sealed class AbandonmentReasonConverter : JsonConverter<AbandonmentReason>
{
    public override AbandonmentReason Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "payment_failed" => AbandonmentReason.PaymentFailed,
            "checkout_incomplete" => AbandonmentReason.CheckoutIncomplete,
            _ => (AbandonmentReason)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        AbandonmentReason value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                AbandonmentReason.PaymentFailed => "payment_failed",
                AbandonmentReason.CheckoutIncomplete => "checkout_incomplete",
                _ => throw new DodoPaymentsInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

[JsonConverter(typeof(AbandonedCheckoutStatusConverter))]
public enum AbandonedCheckoutStatus
{
    Abandoned,
    Recovering,
    Recovered,
    Exhausted,
    OptedOut,
}

sealed class AbandonedCheckoutStatusConverter : JsonConverter<AbandonedCheckoutStatus>
{
    public override AbandonedCheckoutStatus Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "abandoned" => AbandonedCheckoutStatus.Abandoned,
            "recovering" => AbandonedCheckoutStatus.Recovering,
            "recovered" => AbandonedCheckoutStatus.Recovered,
            "exhausted" => AbandonedCheckoutStatus.Exhausted,
            "opted_out" => AbandonedCheckoutStatus.OptedOut,
            _ => (AbandonedCheckoutStatus)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        AbandonedCheckoutStatus value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                AbandonedCheckoutStatus.Abandoned => "abandoned",
                AbandonedCheckoutStatus.Recovering => "recovering",
                AbandonedCheckoutStatus.Recovered => "recovered",
                AbandonedCheckoutStatus.Exhausted => "exhausted",
                AbandonedCheckoutStatus.OptedOut => "opted_out",
                _ => throw new DodoPaymentsInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

[JsonConverter(typeof(JsonModelConverter<DunningAttempt, DunningAttemptFromRaw>))]
public sealed record class DunningAttempt : JsonModel
{
    /// <summary>
    /// Brand id this dunning attempt belongs to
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

    public required DateTimeOffset CreatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("created_at");
        }
        init { this._rawData.Set("created_at", value); }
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

    public JsonElement PayloadType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("payload_type");
        }
        init { this._rawData.Set("payload_type", value); }
    }

    public required ApiEnum<string, DunningAttemptStatus> Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, DunningAttemptStatus>>("status");
        }
        init { this._rawData.Set("status", value); }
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

    public required ApiEnum<string, TriggerState> TriggerState
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, TriggerState>>("trigger_state");
        }
        init { this._rawData.Set("trigger_state", value); }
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
        _ = this.CreatedAt;
        _ = this.CustomerID;
        if (
            !JsonElement.DeepEquals(
                this.PayloadType,
                JsonSerializer.SerializeToElement("DunningAttempt")
            )
        )
        {
            throw new DodoPaymentsInvalidDataException("Invalid value given for constant");
        }
        this.Status.Validate();
        _ = this.SubscriptionID;
        this.TriggerState.Validate();
        _ = this.PaymentID;
    }

    public DunningAttempt()
    {
        this.PayloadType = JsonSerializer.SerializeToElement("DunningAttempt");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public DunningAttempt(DunningAttempt dunningAttempt)
        : base(dunningAttempt) { }
#pragma warning restore CS8618

    public DunningAttempt(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.PayloadType = JsonSerializer.SerializeToElement("DunningAttempt");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    DunningAttempt(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="DunningAttemptFromRaw.FromRawUnchecked"/>
    public static DunningAttempt FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class DunningAttemptFromRaw : IFromRawJson<DunningAttempt>
{
    /// <inheritdoc/>
    public DunningAttempt FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        DunningAttempt.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(DunningAttemptStatusConverter))]
public enum DunningAttemptStatus
{
    Recovering,
    Recovered,
    Exhausted,
}

sealed class DunningAttemptStatusConverter : JsonConverter<DunningAttemptStatus>
{
    public override DunningAttemptStatus Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "recovering" => DunningAttemptStatus.Recovering,
            "recovered" => DunningAttemptStatus.Recovered,
            "exhausted" => DunningAttemptStatus.Exhausted,
            _ => (DunningAttemptStatus)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        DunningAttemptStatus value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                DunningAttemptStatus.Recovering => "recovering",
                DunningAttemptStatus.Recovered => "recovered",
                DunningAttemptStatus.Exhausted => "exhausted",
                _ => throw new DodoPaymentsInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

[JsonConverter(typeof(TriggerStateConverter))]
public enum TriggerState
{
    OnHold,
    Cancelled,
    PastDue,
}

sealed class TriggerStateConverter : JsonConverter<TriggerState>
{
    public override TriggerState Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "on_hold" => TriggerState.OnHold,
            "cancelled" => TriggerState.Cancelled,
            "past_due" => TriggerState.PastDue,
            _ => (TriggerState)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        TriggerState value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                TriggerState.OnHold => "on_hold",
                TriggerState.Cancelled => "cancelled",
                TriggerState.PastDue => "past_due",
                _ => throw new DodoPaymentsInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// Detailed view of a single entitlement grant: who it's for, its lifecycle state,
/// and any integration-specific delivery payload.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<EntitlementGrant, EntitlementGrantFromRaw>))]
public sealed record class EntitlementGrant : JsonModel
{
    /// <summary>
    /// Unique identifier of the grant.
    /// </summary>
    public required string ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("id");
        }
        init { this._rawData.Set("id", value); }
    }

    /// <summary>
    /// Brand id this grant belongs to.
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
    /// Identifier of the business that owns the grant.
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
    /// Timestamp when the grant was created.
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
    /// Identifier of the customer the grant was issued to.
    /// </summary>
    public required string CustomerID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("customer_id");
        }
        init { this._rawData.Set("customer_id", value); }
    }

    /// <summary>
    /// Identifier of the entitlement this grant was issued from.
    /// </summary>
    public required string EntitlementID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("entitlement_id");
        }
        init { this._rawData.Set("entitlement_id", value); }
    }

    public required ApiEnum<string, EntitlementIntegrationType> IntegrationType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, EntitlementIntegrationType>>(
                "integration_type"
            );
        }
        init { this._rawData.Set("integration_type", value); }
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
    /// Lifecycle status of the grant.
    /// </summary>
    public required ApiEnum<string, Grants::EntitlementGrantStatus> Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, Grants::EntitlementGrantStatus>>(
                "status"
            );
        }
        init { this._rawData.Set("status", value); }
    }

    /// <summary>
    /// Timestamp when the grant was last modified.
    /// </summary>
    public required DateTimeOffset UpdatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("updated_at");
        }
        init { this._rawData.Set("updated_at", value); }
    }

    /// <summary>
    /// Timestamp when the grant transitioned to `delivered`, when applicable.
    /// </summary>
    public DateTimeOffset? DeliveredAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("delivered_at");
        }
        init { this._rawData.Set("delivered_at", value); }
    }

    /// <summary>
    /// Digital-product-delivery payload, present on grants for `digital_files` entitlements.
    /// Each file carries a short-lived presigned download URL.
    /// </summary>
    public Products::ProductDigitalProductDelivery? DigitalProductDelivery
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Products::ProductDigitalProductDelivery>(
                "digital_product_delivery"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("digital_product_delivery", value);
        }
    }

    /// <summary>
    /// Machine-readable code reported when delivery failed, when applicable.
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
    /// Human-readable message reported when delivery failed, when applicable.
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
    /// Capability conferred by a `feature_flag` grant.
    /// </summary>
    public Feature? Feature
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Feature>("feature");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("feature", value);
        }
    }

    /// <summary>
    /// License-key delivery payload, present on grants for `license_key` entitlements.
    /// The grant's top-level `status` is the source of truth for the grant's lifecycle.
    /// </summary>
    public Grants::LicenseKeyGrant? LicenseKey
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Grants::LicenseKeyGrant>("license_key");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("license_key", value);
        }
    }

    /// <summary>
    /// Timestamp when `oauth_url` stops being valid, when applicable.
    /// </summary>
    public DateTimeOffset? OAuthExpiresAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("oauth_expires_at");
        }
        init { this._rawData.Set("oauth_expires_at", value); }
    }

    /// <summary>
    /// Customer-facing OAuth URL for OAuth-style integrations. Populated during
    /// the customer-portal accept flow; `null` until the customer completes that
    /// step, and on grants for non-OAuth integrations.
    /// </summary>
    public string? OAuthUrl
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("oauth_url");
        }
        init { this._rawData.Set("oauth_url", value); }
    }

    /// <summary>
    /// Identifier of the payment that triggered this grant, when applicable.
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

    /// <summary>
    /// Reason recorded when the grant was revoked, when applicable.
    /// </summary>
    public string? RevocationReason
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("revocation_reason");
        }
        init { this._rawData.Set("revocation_reason", value); }
    }

    /// <summary>
    /// Timestamp when the grant transitioned to `revoked`, when applicable.
    /// </summary>
    public DateTimeOffset? RevokedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("revoked_at");
        }
        init { this._rawData.Set("revoked_at", value); }
    }

    /// <summary>
    /// Identifier of the subscription that triggered this grant, when applicable.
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

    public JsonElement PayloadType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("payload_type");
        }
        init { this._rawData.Set("payload_type", value); }
    }

    public static implicit operator Grants::EntitlementGrant(EntitlementGrant entitlementGrant) =>
        new()
        {
            ID = entitlementGrant.ID,
            BrandID = entitlementGrant.BrandID,
            BusinessID = entitlementGrant.BusinessID,
            CreatedAt = entitlementGrant.CreatedAt,
            CustomerID = entitlementGrant.CustomerID,
            EntitlementID = entitlementGrant.EntitlementID,
            IntegrationType = entitlementGrant.IntegrationType,
            Metadata = entitlementGrant.Metadata,
            Status = entitlementGrant.Status,
            UpdatedAt = entitlementGrant.UpdatedAt,
            DeliveredAt = entitlementGrant.DeliveredAt,
            DigitalProductDelivery = entitlementGrant.DigitalProductDelivery,
            ErrorCode = entitlementGrant.ErrorCode,
            ErrorMessage = entitlementGrant.ErrorMessage,
            Feature = entitlementGrant.Feature,
            LicenseKey = entitlementGrant.LicenseKey,
            OAuthExpiresAt = entitlementGrant.OAuthExpiresAt,
            OAuthUrl = entitlementGrant.OAuthUrl,
            PaymentID = entitlementGrant.PaymentID,
            RevocationReason = entitlementGrant.RevocationReason,
            RevokedAt = entitlementGrant.RevokedAt,
            SubscriptionID = entitlementGrant.SubscriptionID,
        };

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.BrandID;
        _ = this.BusinessID;
        _ = this.CreatedAt;
        _ = this.CustomerID;
        _ = this.EntitlementID;
        this.IntegrationType.Validate();
        foreach (var item in this.Metadata.Values)
        {
            item.Validate();
        }
        this.Status.Validate();
        _ = this.UpdatedAt;
        _ = this.DeliveredAt;
        this.DigitalProductDelivery?.Validate();
        _ = this.ErrorCode;
        _ = this.ErrorMessage;
        this.Feature?.Validate();
        this.LicenseKey?.Validate();
        _ = this.OAuthExpiresAt;
        _ = this.OAuthUrl;
        _ = this.PaymentID;
        _ = this.RevocationReason;
        _ = this.RevokedAt;
        _ = this.SubscriptionID;
        if (
            !JsonElement.DeepEquals(
                this.PayloadType,
                JsonSerializer.SerializeToElement("EntitlementGrant")
            )
        )
        {
            throw new DodoPaymentsInvalidDataException("Invalid value given for constant");
        }
    }

    public EntitlementGrant()
    {
        this.PayloadType = JsonSerializer.SerializeToElement("EntitlementGrant");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public EntitlementGrant(EntitlementGrant entitlementGrant)
        : base(entitlementGrant) { }
#pragma warning restore CS8618

    public EntitlementGrant(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.PayloadType = JsonSerializer.SerializeToElement("EntitlementGrant");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    EntitlementGrant(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="EntitlementGrantFromRaw.FromRawUnchecked"/>
    public static EntitlementGrant FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class EntitlementGrantFromRaw : IFromRawJson<EntitlementGrant>
{
    /// <inheritdoc/>
    public EntitlementGrant FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        EntitlementGrant.FromRawUnchecked(rawData);
}

/// <summary>
/// An invoice-led invoice. Every read and every `invoice.*` webhook uses this schema.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<Invoice, InvoiceFromRaw>))]
public sealed record class Invoice : JsonModel
{
    /// <summary>
    /// The actions that the current status accepts.
    /// </summary>
    public required IReadOnlyList<ApiEnum<string, Invoices::AllowedAction>> AllowedActions
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<ApiEnum<string, Invoices::AllowedAction>>
            >("allowed_actions");
        }
        init
        {
            this._rawData.Set<ImmutableArray<ApiEnum<string, Invoices::AllowedAction>>>(
                "allowed_actions",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The amount that the customer must pay. Zero unless the invoice is open or
    /// past due.
    /// </summary>
    public required long AmountDue
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("amount_due");
        }
        init { this._rawData.Set("amount_due", value); }
    }

    /// <summary>
    /// The sum of the succeeded payments, in the smallest currency unit. A late payment
    /// is not included after its late refund.
    /// </summary>
    public required long AmountPaid
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("amount_paid");
        }
        init { this._rawData.Set("amount_paid", value); }
    }

    /// <summary>
    /// The sum of the succeeded refunds, in the currency of each payment. The late
    /// refund of a late payment is not included.
    /// </summary>
    public required long AmountRefunded
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("amount_refunded");
        }
        init { this._rawData.Set("amount_refunded", value); }
    }

    public required ApiEnum<string, Invoices::BillingMode> BillingMode
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, Invoices::BillingMode>>(
                "billing_mode"
            );
        }
        init { this._rawData.Set("billing_mode", value); }
    }

    public required string BusinessID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("business_id");
        }
        init { this._rawData.Set("business_id", value); }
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

    /// <summary>
    /// Customer credits applied at finalise, in the smallest currency unit. Zero
    /// or less.
    /// </summary>
    public required long Credits
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("credits");
        }
        init { this._rawData.Set("credits", value); }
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

    public required Invoices::Customer Customer
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<Invoices::Customer>("customer");
        }
        init { this._rawData.Set("customer", value); }
    }

    /// <summary>
    /// The discount codes of the invoice.
    /// </summary>
    public required IReadOnlyList<string> DiscountIds
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<string>>("discount_ids");
        }
        init
        {
            this._rawData.Set<ImmutableArray<string>>(
                "discount_ids",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The fields that `PATCH` can change in the current status.
    /// </summary>
    public required IReadOnlyList<ApiEnum<string, Invoices::EditableField>> EditableFields
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<ApiEnum<string, Invoices::EditableField>>
            >("editable_fields");
        }
        init
        {
            this._rawData.Set<ImmutableArray<ApiEnum<string, Invoices::EditableField>>>(
                "editable_fields",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// How often the invoice lines bill. `mixed` covers several intervals, or one-time
    /// lines next to a plan.
    /// </summary>
    public required Invoices::Frequency Frequency
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<Invoices::Frequency>("frequency");
        }
        init { this._rawData.Set("frequency", value); }
    }

    public required string InvoiceID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("invoice_id");
        }
        init { this._rawData.Set("invoice_id", value); }
    }

    public required JsonElement Metadata
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("metadata");
        }
        init { this._rawData.Set("metadata", value); }
    }

    public required IReadOnlyList<string> RefundIds
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<string>>("refund_ids");
        }
        init
        {
            this._rawData.Set<ImmutableArray<string>>(
                "refund_ids",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The number of failed automatic charges.
    /// </summary>
    public required int RetryCount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("retry_count");
        }
        init { this._rawData.Set("retry_count", value); }
    }

    /// <summary>
    /// `true` when a subscription of the invoice has renewal review on now. The value
    /// follows the subscription, so it can change after finalise. `review_deadline`
    /// shows that this draft waits.
    /// </summary>
    public required bool ReviewRequired
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("review_required");
        }
        init { this._rawData.Set("review_required", value); }
    }

    /// <summary>
    /// Goes up by one on each change. Use it to ignore an older webhook delivery.
    /// </summary>
    public required long RowVersion
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("row_version");
        }
        init { this._rawData.Set("row_version", value); }
    }

    /// <summary>
    /// The `message` of each variant is the label of the invoice document.
    /// </summary>
    public required ApiEnum<string, Invoices::InvoiceStatus> Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, Invoices::InvoiceStatus>>(
                "status"
            );
        }
        init { this._rawData.Set("status", value); }
    }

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

    public required IReadOnlyList<ApiEnum<string, Invoices::InvoiceTag>> Tags
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<ApiEnum<string, Invoices::InvoiceTag>>
            >("tags");
        }
        init
        {
            this._rawData.Set<ImmutableArray<ApiEnum<string, Invoices::InvoiceTag>>>(
                "tags",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Tax in the smallest currency unit.
    /// </summary>
    public required int Tax
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("tax");
        }
        init { this._rawData.Set("tax", value); }
    }

    /// <summary>
    /// Total with tax, before credits, in the smallest currency unit.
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

    public ApiEnum<string, Invoices::InvoiceCollectionMethod>? CollectionMethod
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, Invoices::InvoiceCollectionMethod>
            >("collection_method");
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

    public DateTimeOffset? DueAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("due_at");
        }
        init { this._rawData.Set("due_at", value); }
    }

    public ApiEnum<string, Invoices::DunningState>? DunningState
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, Invoices::DunningState>>(
                "dunning_state"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("dunning_state", value);
        }
    }

    public DateTimeOffset? FinalizedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("finalized_at");
        }
        init { this._rawData.Set("finalized_at", value); }
    }

    /// <summary>
    /// The page where the customer pays. `null` until the invoice is sent.
    /// </summary>
    public string? HostedUrl
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("hosted_url");
        }
        init { this._rawData.Set("hosted_url", value); }
    }

    /// <summary>
    /// Only on a single invoice. A list leaves it out.
    /// </summary>
    public IReadOnlyList<Invoices::InvoiceLine>? Lines
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<Invoices::InvoiceLine>>("lines");
        }
        init
        {
            this._rawData.Set<ImmutableArray<Invoices::InvoiceLine>?>(
                "lines",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public string? Memo
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("memo");
        }
        init { this._rawData.Set("memo", value); }
    }

    /// <summary>
    /// The time of the next reminder email to the customer, before or after the
    /// due date. `null` when no reminder email will go out.
    /// </summary>
    public DateTimeOffset? NextReminderAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("next_reminder_at");
        }
        init { this._rawData.Set("next_reminder_at", value); }
    }

    public DateTimeOffset? NextRetryAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("next_retry_at");
        }
        init { this._rawData.Set("next_retry_at", value); }
    }

    /// <summary>
    /// The saved card that an automatic charge of the invoice uses.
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
    /// Days from finalise to the due date. `null` when the invoice has a custom
    /// due date.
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
    /// Only on a single invoice. A list leaves it out.
    /// </summary>
    public IReadOnlyList<Invoices::Payment>? Payments
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<Invoices::Payment>>("payments");
        }
        init
        {
            this._rawData.Set<ImmutableArray<Invoices::Payment>?>(
                "payments",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public string? PdfUrl
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("pdf_url");
        }
        init { this._rawData.Set("pdf_url", value); }
    }

    /// <summary>
    /// `null` on a draft that keeps all reminder settings of the business.
    /// </summary>
    public Invoices::ReminderSettings? ReminderSettings
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Invoices::ReminderSettings>("reminder_settings");
        }
        init { this._rawData.Set("reminder_settings", value); }
    }

    /// <summary>
    /// The time at which a draft that waits for review finalises.
    /// </summary>
    public DateTimeOffset? ReviewDeadline
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("review_deadline");
        }
        init { this._rawData.Set("review_deadline", value); }
    }

    public DateTimeOffset? SentAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("sent_at");
        }
        init { this._rawData.Set("sent_at", value); }
    }

    public JsonElement PayloadType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("payload_type");
        }
        init { this._rawData.Set("payload_type", value); }
    }

    public static implicit operator Invoices::Invoice(Invoice invoice) =>
        new()
        {
            AllowedActions = invoice.AllowedActions,
            AmountDue = invoice.AmountDue,
            AmountPaid = invoice.AmountPaid,
            AmountRefunded = invoice.AmountRefunded,
            BillingMode = invoice.BillingMode,
            BusinessID = invoice.BusinessID,
            CreatedAt = invoice.CreatedAt,
            Credits = invoice.Credits,
            Currency = invoice.Currency,
            Customer = invoice.Customer,
            DiscountIds = invoice.DiscountIds,
            EditableFields = invoice.EditableFields,
            Frequency = invoice.Frequency,
            InvoiceID = invoice.InvoiceID,
            Metadata = invoice.Metadata,
            RefundIds = invoice.RefundIds,
            RetryCount = invoice.RetryCount,
            ReviewRequired = invoice.ReviewRequired,
            RowVersion = invoice.RowVersion,
            Status = invoice.Status,
            SubscriptionIds = invoice.SubscriptionIds,
            Tags = invoice.Tags,
            Tax = invoice.Tax,
            TotalAmount = invoice.TotalAmount,
            CollectionMethod = invoice.CollectionMethod,
            DueAt = invoice.DueAt,
            DunningState = invoice.DunningState,
            FinalizedAt = invoice.FinalizedAt,
            HostedUrl = invoice.HostedUrl,
            Lines = invoice.Lines,
            Memo = invoice.Memo,
            NextReminderAt = invoice.NextReminderAt,
            NextRetryAt = invoice.NextRetryAt,
            PaymentMethodID = invoice.PaymentMethodID,
            PaymentTermsDays = invoice.PaymentTermsDays,
            Payments = invoice.Payments,
            PdfUrl = invoice.PdfUrl,
            ReminderSettings = invoice.ReminderSettings,
            ReviewDeadline = invoice.ReviewDeadline,
            SentAt = invoice.SentAt,
        };

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.AllowedActions)
        {
            item.Validate();
        }
        _ = this.AmountDue;
        _ = this.AmountPaid;
        _ = this.AmountRefunded;
        this.BillingMode.Validate();
        _ = this.BusinessID;
        _ = this.CreatedAt;
        _ = this.Credits;
        this.Currency.Validate();
        this.Customer.Validate();
        _ = this.DiscountIds;
        foreach (var item in this.EditableFields)
        {
            item.Validate();
        }
        this.Frequency.Validate();
        _ = this.InvoiceID;
        _ = this.Metadata;
        _ = this.RefundIds;
        _ = this.RetryCount;
        _ = this.ReviewRequired;
        _ = this.RowVersion;
        this.Status.Validate();
        _ = this.SubscriptionIds;
        foreach (var item in this.Tags)
        {
            item.Validate();
        }
        _ = this.Tax;
        _ = this.TotalAmount;
        this.CollectionMethod?.Validate();
        _ = this.DueAt;
        this.DunningState?.Validate();
        _ = this.FinalizedAt;
        _ = this.HostedUrl;
        foreach (var item in this.Lines ?? [])
        {
            item.Validate();
        }
        _ = this.Memo;
        _ = this.NextReminderAt;
        _ = this.NextRetryAt;
        _ = this.PaymentMethodID;
        _ = this.PaymentTermsDays;
        foreach (var item in this.Payments ?? [])
        {
            item.Validate();
        }
        _ = this.PdfUrl;
        this.ReminderSettings?.Validate();
        _ = this.ReviewDeadline;
        _ = this.SentAt;
        if (!JsonElement.DeepEquals(this.PayloadType, JsonSerializer.SerializeToElement("Invoice")))
        {
            throw new DodoPaymentsInvalidDataException("Invalid value given for constant");
        }
    }

    public Invoice()
    {
        this.PayloadType = JsonSerializer.SerializeToElement("Invoice");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Invoice(Invoice invoice)
        : base(invoice) { }
#pragma warning restore CS8618

    public Invoice(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.PayloadType = JsonSerializer.SerializeToElement("Invoice");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Invoice(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="InvoiceFromRaw.FromRawUnchecked"/>
    public static Invoice FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class InvoiceFromRaw : IFromRawJson<Invoice>
{
    /// <inheritdoc/>
    public Invoice FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Invoice.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<CheckoutSessionBlocked, CheckoutSessionBlockedFromRaw>))]
public sealed record class CheckoutSessionBlocked : JsonModel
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

    public JsonElement PayloadType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("payload_type");
        }
        init { this._rawData.Set("payload_type", value); }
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
        if (
            !JsonElement.DeepEquals(
                this.PayloadType,
                JsonSerializer.SerializeToElement("CheckoutSessionBlocked")
            )
        )
        {
            throw new DodoPaymentsInvalidDataException("Invalid value given for constant");
        }
        _ = this.Domain;
    }

    public CheckoutSessionBlocked()
    {
        this.PayloadType = JsonSerializer.SerializeToElement("CheckoutSessionBlocked");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CheckoutSessionBlocked(CheckoutSessionBlocked checkoutSessionBlocked)
        : base(checkoutSessionBlocked) { }
#pragma warning restore CS8618

    public CheckoutSessionBlocked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.PayloadType = JsonSerializer.SerializeToElement("CheckoutSessionBlocked");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CheckoutSessionBlocked(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CheckoutSessionBlockedFromRaw.FromRawUnchecked"/>
    public static CheckoutSessionBlocked FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CheckoutSessionBlockedFromRaw : IFromRawJson<CheckoutSessionBlocked>
{
    /// <inheritdoc/>
    public CheckoutSessionBlocked FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CheckoutSessionBlocked.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<CheckoutSession, CheckoutSessionFromRaw>))]
public sealed record class CheckoutSession : JsonModel
{
    public required BillingAddress BillingAddress
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BillingAddress>("billing_address");
        }
        init { this._rawData.Set("billing_address", value); }
    }

    public required string CheckoutSessionID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("checkout_session_id");
        }
        init { this._rawData.Set("checkout_session_id", value); }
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

    public required IReadOnlyList<string> DiscountCodes
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<string>>("discount_codes");
        }
        init
        {
            this._rawData.Set<ImmutableArray<string>>(
                "discount_codes",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public required DateTimeOffset ExpiresAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("expires_at");
        }
        init { this._rawData.Set("expires_at", value); }
    }

    /// <summary>
    /// The source of a checkout session.
    /// </summary>
    public required ApiEnum<string, Origin> Origin
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, Origin>>("origin");
        }
        init { this._rawData.Set("origin", value); }
    }

    public JsonElement PayloadType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("payload_type");
        }
        init { this._rawData.Set("payload_type", value); }
    }

    public required IReadOnlyList<ProductCart> ProductCart
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<ProductCart>>("product_cart");
        }
        init
        {
            this._rawData.Set<ImmutableArray<ProductCart>>(
                "product_cart",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public required ApiEnum<string, SessionType> SessionType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, SessionType>>("session_type");
        }
        init { this._rawData.Set("session_type", value); }
    }

    /// <summary>
    /// The state of a checkout session for a webhook.
    /// </summary>
    public required ApiEnum<string, CheckoutSessionStatus> Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, CheckoutSessionStatus>>("status");
        }
        init { this._rawData.Set("status", value); }
    }

    public required DateTimeOffset UpdatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("updated_at");
        }
        init { this._rawData.Set("updated_at", value); }
    }

    public ApiEnum<string, Currency>? BillingCurrency
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, Currency>>("billing_currency");
        }
        init { this._rawData.Set("billing_currency", value); }
    }

    /// <summary>
    /// The email that the buyer entered, else the email that the merchant set.
    /// </summary>
    public string? CustomerEmail
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("customer_email");
        }
        init { this._rawData.Set("customer_email", value); }
    }

    public string? CustomerID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("customer_id");
        }
        init { this._rawData.Set("customer_id", value); }
    }

    /// <summary>
    /// The name that the buyer entered, else the name that the merchant set.
    /// </summary>
    public string? CustomerName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("customer_name");
        }
        init { this._rawData.Set("customer_name", value); }
    }

    public JsonElement? Metadata
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<JsonElement>("metadata");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("metadata", value);
        }
    }

    /// <summary>
    /// The payment that decides the outcome of the session: a succeeded payment,
    /// else the newest attempt.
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

    public ApiEnum<string, Payments::IntentStatus>? PaymentStatus
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, Payments::IntentStatus>>(
                "payment_status"
            );
        }
        init { this._rawData.Set("payment_status", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.BillingAddress.Validate();
        _ = this.CheckoutSessionID;
        _ = this.CreatedAt;
        _ = this.DiscountCodes;
        _ = this.ExpiresAt;
        this.Origin.Validate();
        if (
            !JsonElement.DeepEquals(
                this.PayloadType,
                JsonSerializer.SerializeToElement("CheckoutSession")
            )
        )
        {
            throw new DodoPaymentsInvalidDataException("Invalid value given for constant");
        }
        foreach (var item in this.ProductCart)
        {
            item.Validate();
        }
        this.SessionType.Validate();
        this.Status.Validate();
        _ = this.UpdatedAt;
        this.BillingCurrency?.Validate();
        _ = this.CustomerEmail;
        _ = this.CustomerID;
        _ = this.CustomerName;
        _ = this.Metadata;
        _ = this.PaymentID;
        this.PaymentStatus?.Validate();
    }

    public CheckoutSession()
    {
        this.PayloadType = JsonSerializer.SerializeToElement("CheckoutSession");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CheckoutSession(CheckoutSession checkoutSession)
        : base(checkoutSession) { }
#pragma warning restore CS8618

    public CheckoutSession(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.PayloadType = JsonSerializer.SerializeToElement("CheckoutSession");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CheckoutSession(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CheckoutSessionFromRaw.FromRawUnchecked"/>
    public static CheckoutSession FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CheckoutSessionFromRaw : IFromRawJson<CheckoutSession>
{
    /// <inheritdoc/>
    public CheckoutSession FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        CheckoutSession.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<BillingAddress, BillingAddressFromRaw>))]
public sealed record class BillingAddress : JsonModel
{
    public string? City
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("city");
        }
        init { this._rawData.Set("city", value); }
    }

    /// <summary>
    /// ISO country code alpha2 variant
    /// </summary>
    public ApiEnum<string, CountryCode>? Country
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, CountryCode>>("country");
        }
        init { this._rawData.Set("country", value); }
    }

    public string? State
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("state");
        }
        init { this._rawData.Set("state", value); }
    }

    public string? Street
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("street");
        }
        init { this._rawData.Set("street", value); }
    }

    public string? Zipcode
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("zipcode");
        }
        init { this._rawData.Set("zipcode", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.City;
        this.Country?.Validate();
        _ = this.State;
        _ = this.Street;
        _ = this.Zipcode;
    }

    public BillingAddress() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BillingAddress(BillingAddress billingAddress)
        : base(billingAddress) { }
#pragma warning restore CS8618

    public BillingAddress(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BillingAddress(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BillingAddressFromRaw.FromRawUnchecked"/>
    public static BillingAddress FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BillingAddressFromRaw : IFromRawJson<BillingAddress>
{
    /// <inheritdoc/>
    public BillingAddress FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        BillingAddress.FromRawUnchecked(rawData);
}

/// <summary>
/// The source of a checkout session.
/// </summary>
[JsonConverter(typeof(OriginConverter))]
public enum Origin
{
    Merchant,
    Recovery,
    Dunning,
}

sealed class OriginConverter : JsonConverter<Origin>
{
    public override Origin Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "merchant" => Origin.Merchant,
            "recovery" => Origin.Recovery,
            "dunning" => Origin.Dunning,
            _ => (Origin)(-1),
        };
    }

    public override void Write(Utf8JsonWriter writer, Origin value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                Origin.Merchant => "merchant",
                Origin.Recovery => "recovery",
                Origin.Dunning => "dunning",
                _ => throw new DodoPaymentsInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// One product line of a checkout session.
/// </summary>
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
    /// The amount that the merchant set for a pay-what-you-want product.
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

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ProductID;
        _ = this.Quantity;
        _ = this.Amount;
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

[JsonConverter(typeof(SessionTypeConverter))]
public enum SessionType
{
    OneTime,
    Subscription,
}

sealed class SessionTypeConverter : JsonConverter<SessionType>
{
    public override SessionType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "one_time" => SessionType.OneTime,
            "subscription" => SessionType.Subscription,
            _ => (SessionType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SessionType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SessionType.OneTime => "one_time",
                SessionType.Subscription => "subscription",
                _ => throw new DodoPaymentsInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// The state of a checkout session for a webhook.
/// </summary>
[JsonConverter(typeof(CheckoutSessionStatusConverter))]
public enum CheckoutSessionStatus
{
    Open,
    Paid,
    Expired,
}

sealed class CheckoutSessionStatusConverter : JsonConverter<CheckoutSessionStatus>
{
    public override CheckoutSessionStatus Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "open" => CheckoutSessionStatus.Open,
            "paid" => CheckoutSessionStatus.Paid,
            "expired" => CheckoutSessionStatus.Expired,
            _ => (CheckoutSessionStatus)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CheckoutSessionStatus value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CheckoutSessionStatus.Open => "open",
                CheckoutSessionStatus.Paid => "paid",
                CheckoutSessionStatus.Expired => "expired",
                _ => throw new DodoPaymentsInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

[JsonConverter(typeof(JsonModelConverter<Customer, CustomerFromRaw>))]
public sealed record class Customer : JsonModel
{
    public required string BusinessID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("business_id");
        }
        init { this._rawData.Set("business_id", value); }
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

    public required string CustomerID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("customer_id");
        }
        init { this._rawData.Set("customer_id", value); }
    }

    public required string Email
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("email");
        }
        init { this._rawData.Set("email", value); }
    }

    public required string Name
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("name");
        }
        init { this._rawData.Set("name", value); }
    }

    /// <summary>
    /// When the merchant blocked this customer. The dashboard shows the "Blocked"
    /// badge and the unblock action from it. The list route leaves it empty; only
    /// the single-customer route resolves it.
    /// </summary>
    public DateTimeOffset? BlockedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("blocked_at");
        }
        init { this._rawData.Set("blocked_at", value); }
    }

    /// <summary>
    /// Blocklist entry behind `blocked_at`, so the dashboard can link to it.
    /// </summary>
    public string? BlocklistEntryID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("blocklist_entry_id");
        }
        init { this._rawData.Set("blocklist_entry_id", value); }
    }

    /// <summary>
    /// Arbitrary key-value metadata. Values can be string, integer, number, or boolean.
    /// </summary>
    public IReadOnlyDictionary<string, MetadataItem>? Metadata
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<FrozenDictionary<string, MetadataItem>>(
                "metadata"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<FrozenDictionary<string, MetadataItem>?>(
                "metadata",
                value == null ? null : FrozenDictionary.ToFrozenDictionary(value)
            );
        }
    }

    public string? PhoneNumber
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("phone_number");
        }
        init { this._rawData.Set("phone_number", value); }
    }

    /// <summary>
    /// A locale that the checkout and the customer portal can show.
    ///
    /// <para>The codes are a copy of the checkout locales. `GET /locales` lists them.</para>
    /// </summary>
    public ApiEnum<string, Locale>? PreferredLocale
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, Locale>>("preferred_locale");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("preferred_locale", value);
        }
    }

    public JsonElement PayloadType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("payload_type");
        }
        init { this._rawData.Set("payload_type", value); }
    }

    public static implicit operator Customers::Customer(Customer customer) =>
        new()
        {
            BusinessID = customer.BusinessID,
            CreatedAt = customer.CreatedAt,
            CustomerID = customer.CustomerID,
            Email = customer.Email,
            Name = customer.Name,
            BlockedAt = customer.BlockedAt,
            BlocklistEntryID = customer.BlocklistEntryID,
            Metadata = customer.Metadata,
            PhoneNumber = customer.PhoneNumber,
            PreferredLocale = customer.PreferredLocale,
        };

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.BusinessID;
        _ = this.CreatedAt;
        _ = this.CustomerID;
        _ = this.Email;
        _ = this.Name;
        _ = this.BlockedAt;
        _ = this.BlocklistEntryID;
        if (this.Metadata != null)
        {
            foreach (var item in this.Metadata.Values)
            {
                item.Validate();
            }
        }
        _ = this.PhoneNumber;
        this.PreferredLocale?.Validate();
        if (
            !JsonElement.DeepEquals(this.PayloadType, JsonSerializer.SerializeToElement("Customer"))
        )
        {
            throw new DodoPaymentsInvalidDataException("Invalid value given for constant");
        }
    }

    public Customer()
    {
        this.PayloadType = JsonSerializer.SerializeToElement("Customer");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Customer(Customer customer)
        : base(customer) { }
#pragma warning restore CS8618

    public Customer(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.PayloadType = JsonSerializer.SerializeToElement("Customer");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Customer(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CustomerFromRaw.FromRawUnchecked"/>
    public static Customer FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CustomerFromRaw : IFromRawJson<Customer>
{
    /// <inheritdoc/>
    public Customer FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Customer.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<Product, ProductFromRaw>))]
public sealed record class Product : JsonModel
{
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
    /// Unique identifier for the business to which the product belongs.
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
    /// Timestamp when the product was created.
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
    /// Attached credit entitlements with settings
    /// </summary>
    public required IReadOnlyList<Products::CreditEntitlementMappingResponse> CreditEntitlements
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<Products::CreditEntitlementMappingResponse>
            >("credit_entitlements");
        }
        init
        {
            this._rawData.Set<ImmutableArray<Products::CreditEntitlementMappingResponse>>(
                "credit_entitlements",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Attached entitlements (integration-based access grants)
    /// </summary>
    public required IReadOnlyList<Products::ProductEntitlementSummary> Entitlements
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<Products::ProductEntitlementSummary>
            >("entitlements");
        }
        init
        {
            this._rawData.Set<ImmutableArray<Products::ProductEntitlementSummary>>(
                "entitlements",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Indicates if the product is recurring (e.g., subscriptions).
    /// </summary>
    public required bool IsRecurring
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("is_recurring");
        }
        init { this._rawData.Set("is_recurring", value); }
    }

    /// <summary>
    /// Indicates whether the product requires a license key.
    /// </summary>
    [Obsolete("Use the dedicated entitlements API to configure license-key delivery.")]
    public required bool LicenseKeyEnabled
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("license_key_enabled");
        }
        init { this._rawData.Set("license_key_enabled", value); }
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
    /// One-time price details.
    /// </summary>
    public required Products::Price Price
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<Products::Price>("price");
        }
        init { this._rawData.Set("price", value); }
    }

    /// <summary>
    /// Unique identifier for the product.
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
    /// Represents the different categories of taxation applicable to various products
    /// and services.
    /// </summary>
    public required ApiEnum<string, TaxCategory> TaxCategory
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, TaxCategory>>("tax_category");
        }
        init { this._rawData.Set("tax_category", value); }
    }

    /// <summary>
    /// Timestamp when the product was last updated.
    /// </summary>
    public required DateTimeOffset UpdatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("updated_at");
        }
        init { this._rawData.Set("updated_at", value); }
    }

    /// <summary>
    /// Available Addons for subscription products
    /// </summary>
    public IReadOnlyList<string>? Addons
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<string>>("addons");
        }
        init
        {
            this._rawData.Set<ImmutableArray<string>?>(
                "addons",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Description of the product, optional.
    /// </summary>
    public string? Description
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("description");
        }
        init { this._rawData.Set("description", value); }
    }

    /// <summary>
    /// Digital-product-delivery payload, present on grants for `digital_files` entitlements.
    /// Each file carries a short-lived presigned download URL.
    /// </summary>
    public Products::ProductDigitalProductDelivery? DigitalProductDelivery
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Products::ProductDigitalProductDelivery>(
                "digital_product_delivery"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("digital_product_delivery", value);
        }
    }

    /// <summary>
    /// URL of the product image, optional.
    /// </summary>
    public string? Image
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("image");
        }
        init { this._rawData.Set("image", value); }
    }

    /// <summary>
    /// Message sent upon license key activation, if applicable.
    /// </summary>
    [Obsolete("Use the dedicated entitlements API to configure license-key delivery.")]
    public string? LicenseKeyActivationMessage
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("license_key_activation_message");
        }
        init { this._rawData.Set("license_key_activation_message", value); }
    }

    /// <summary>
    /// Limit on the number of activations for the license key, if enabled.
    /// </summary>
    [Obsolete("Use the dedicated entitlements API to configure license-key delivery.")]
    public int? LicenseKeyActivationsLimit
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("license_key_activations_limit");
        }
        init { this._rawData.Set("license_key_activations_limit", value); }
    }

    public Products::LicenseKeyDuration? LicenseKeyDuration
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Products::LicenseKeyDuration>(
                "license_key_duration"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("license_key_duration", value);
        }
    }

    /// <summary>
    /// Name of the product, optional.
    /// </summary>
    public string? Name
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("name");
        }
        init { this._rawData.Set("name", value); }
    }

    public ApiEnum<string, PricingMode>? PricingMode
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, PricingMode>>("pricing_mode");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("pricing_mode", value);
        }
    }

    /// <summary>
    /// The product collection ID this product belongs to, if any
    /// </summary>
    public string? ProductCollectionID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("product_collection_id");
        }
        init { this._rawData.Set("product_collection_id", value); }
    }

    /// <summary>
    /// The note that the receipt email and the receipt PDF of a purchase show for
    /// this product. `null` shows that the product has no note.
    /// </summary>
    public string? ReceiptNote
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("receipt_note");
        }
        init { this._rawData.Set("receipt_note", value); }
    }

    /// <summary>
    /// `true` when the merchant archived the product.
    /// </summary>
    public required bool IsArchived
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("is_archived");
        }
        init { this._rawData.Set("is_archived", value); }
    }

    public JsonElement PayloadType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("payload_type");
        }
        init { this._rawData.Set("payload_type", value); }
    }

    public static implicit operator Products::Product(Product product) =>
        new()
        {
            BrandID = product.BrandID,
            BusinessID = product.BusinessID,
            CreatedAt = product.CreatedAt,
            CreditEntitlements = product.CreditEntitlements,
            Entitlements = product.Entitlements,
            IsRecurring = product.IsRecurring,
            LicenseKeyEnabled = product.LicenseKeyEnabled,
            Metadata = product.Metadata,
            Price = product.Price,
            ProductID = product.ProductID,
            TaxCategory = product.TaxCategory,
            UpdatedAt = product.UpdatedAt,
            Addons = product.Addons,
            Description = product.Description,
            DigitalProductDelivery = product.DigitalProductDelivery,
            Image = product.Image,
            LicenseKeyActivationMessage = product.LicenseKeyActivationMessage,
            LicenseKeyActivationsLimit = product.LicenseKeyActivationsLimit,
            LicenseKeyDuration = product.LicenseKeyDuration,
            Name = product.Name,
            PricingMode = product.PricingMode,
            ProductCollectionID = product.ProductCollectionID,
            ReceiptNote = product.ReceiptNote,
        };

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.BrandID;
        _ = this.BusinessID;
        _ = this.CreatedAt;
        foreach (var item in this.CreditEntitlements)
        {
            item.Validate();
        }
        foreach (var item in this.Entitlements)
        {
            item.Validate();
        }
        _ = this.IsRecurring;
        _ = this.LicenseKeyEnabled;
        foreach (var item in this.Metadata.Values)
        {
            item.Validate();
        }
        this.Price.Validate();
        _ = this.ProductID;
        this.TaxCategory.Validate();
        _ = this.UpdatedAt;
        _ = this.Addons;
        _ = this.Description;
        this.DigitalProductDelivery?.Validate();
        _ = this.Image;
        _ = this.LicenseKeyActivationMessage;
        _ = this.LicenseKeyActivationsLimit;
        this.LicenseKeyDuration?.Validate();
        _ = this.Name;
        this.PricingMode?.Validate();
        _ = this.ProductCollectionID;
        _ = this.ReceiptNote;
        _ = this.IsArchived;
        if (!JsonElement.DeepEquals(this.PayloadType, JsonSerializer.SerializeToElement("Product")))
        {
            throw new DodoPaymentsInvalidDataException("Invalid value given for constant");
        }
    }

    [Obsolete("Required properties are deprecated: license_key_enabled")]
    public Product()
    {
        this.PayloadType = JsonSerializer.SerializeToElement("Product");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    [Obsolete("Required properties are deprecated: license_key_enabled")]
    public Product(Product product)
        : base(product) { }
#pragma warning restore CS8618

    [Obsolete("Required properties are deprecated: license_key_enabled")]
    public Product(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.PayloadType = JsonSerializer.SerializeToElement("Product");
    }

#pragma warning disable CS8618
    [Obsolete("Required properties are deprecated: license_key_enabled")]
    [SetsRequiredMembers]
    Product(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ProductFromRaw.FromRawUnchecked"/>
    public static Product FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ProductFromRaw : IFromRawJson<Product>
{
    /// <inheritdoc/>
    public Product FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Product.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<ProductIntersectionMember1, ProductIntersectionMember1FromRaw>)
)]
public sealed record class ProductIntersectionMember1 : JsonModel
{
    /// <summary>
    /// `true` when the merchant archived the product.
    /// </summary>
    public required bool IsArchived
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("is_archived");
        }
        init { this._rawData.Set("is_archived", value); }
    }

    public JsonElement PayloadType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("payload_type");
        }
        init { this._rawData.Set("payload_type", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.IsArchived;
        if (!JsonElement.DeepEquals(this.PayloadType, JsonSerializer.SerializeToElement("Product")))
        {
            throw new DodoPaymentsInvalidDataException("Invalid value given for constant");
        }
    }

    public ProductIntersectionMember1()
    {
        this.PayloadType = JsonSerializer.SerializeToElement("Product");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ProductIntersectionMember1(ProductIntersectionMember1 productIntersectionMember1)
        : base(productIntersectionMember1) { }
#pragma warning restore CS8618

    public ProductIntersectionMember1(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.PayloadType = JsonSerializer.SerializeToElement("Product");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ProductIntersectionMember1(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ProductIntersectionMember1FromRaw.FromRawUnchecked"/>
    public static ProductIntersectionMember1 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public ProductIntersectionMember1(bool isArchived)
        : this()
    {
        this.IsArchived = isArchived;
    }
}

class ProductIntersectionMember1FromRaw : IFromRawJson<ProductIntersectionMember1>
{
    /// <inheritdoc/>
    public ProductIntersectionMember1 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ProductIntersectionMember1.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<Discount, DiscountFromRaw>))]
public sealed record class Discount : JsonModel
{
    /// <summary>
    /// The discount amount in **basis points** (e.g., 540 =&gt; 5.4%).
    /// </summary>
    public required int Amount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("amount");
        }
        init { this._rawData.Set("amount", value); }
    }

    /// <summary>
    /// The business this discount belongs to.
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
    /// The discount code (up to 16 chars).
    /// </summary>
    public required string Code
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("code");
        }
        init { this._rawData.Set("code", value); }
    }

    /// <summary>
    /// Timestamp when the discount is created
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
    /// Who may redeem this discount code.
    /// </summary>
    public required ApiEnum<string, Discounts::DiscountCustomerEligibility> CustomerEligibility
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, Discounts::DiscountCustomerEligibility>
            >("customer_eligibility");
        }
        init { this._rawData.Set("customer_eligibility", value); }
    }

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
    /// Whether this discount should be preserved when a subscription changes plans.
    /// Default: false (discount is removed on plan change)
    /// </summary>
    public required bool PreserveOnPlanChange
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("preserve_on_plan_change");
        }
        init { this._rawData.Set("preserve_on_plan_change", value); }
    }

    /// <summary>
    /// The product IDs and the add-on IDs that this discount covers. Empty covers
    /// all items.
    /// </summary>
    public required IReadOnlyList<string> RestrictedTo
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<string>>("restricted_to");
        }
        init
        {
            this._rawData.Set<ImmutableArray<string>>(
                "restricted_to",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// How many times this discount has been used.
    /// </summary>
    public required int TimesUsed
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("times_used");
        }
        init { this._rawData.Set("times_used", value); }
    }

    public required ApiEnum<string, Discounts::DiscountType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, Discounts::DiscountType>>("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// Per-currency options (flat deduction / percentage cap + minimum subtotal).
    /// Empty for discounts without any configured currency options.
    /// </summary>
    public IReadOnlyList<Discounts::DiscountCurrencyOption>? CurrencyOptions
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<Discounts::DiscountCurrencyOption>
            >("currency_options");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<Discounts::DiscountCurrencyOption>?>(
                "currency_options",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Optional date/time after which discount is expired.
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
    /// Name for the Discount
    /// </summary>
    public string? Name
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("name");
        }
        init { this._rawData.Set("name", value); }
    }

    /// <summary>
    /// Maximum number of times a single customer may redeem this discount, if any.
    /// </summary>
    public int? PerCustomerUsageLimit
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("per_customer_usage_limit");
        }
        init { this._rawData.Set("per_customer_usage_limit", value); }
    }

    /// <summary>
    /// Optional date/time before which the discount is not yet active. NULL = active immediately.
    /// </summary>
    public DateTimeOffset? StartsAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("starts_at");
        }
        init { this._rawData.Set("starts_at", value); }
    }

    /// <summary>
    /// Number of subscription billing cycles this discount is valid for. If not
    /// provided, the discount will be applied indefinitely to all recurring payments
    /// related to the subscription.
    /// </summary>
    public int? SubscriptionCycles
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("subscription_cycles");
        }
        init { this._rawData.Set("subscription_cycles", value); }
    }

    /// <summary>
    /// The number of uses that unpaid payments and open invoices hold now. A held
    /// use counts against `usage_limit` until its payment closes or the hold expires.
    /// The discount routes fill it.
    /// </summary>
    public int? TimesReserved
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("times_reserved");
        }
        init { this._rawData.Set("times_reserved", value); }
    }

    /// <summary>
    /// Usage limit for this discount, if any.
    /// </summary>
    public int? UsageLimit
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("usage_limit");
        }
        init { this._rawData.Set("usage_limit", value); }
    }

    public JsonElement PayloadType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("payload_type");
        }
        init { this._rawData.Set("payload_type", value); }
    }

    /// <summary>
    /// The time when the merchant deleted the discount. Null for a live discount.
    /// </summary>
    public DateTimeOffset? DeletedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("deleted_at");
        }
        init { this._rawData.Set("deleted_at", value); }
    }

    public static implicit operator Discounts::Discount(Discount discount) =>
        new()
        {
            Amount = discount.Amount,
            BusinessID = discount.BusinessID,
            Code = discount.Code,
            CreatedAt = discount.CreatedAt,
            CustomerEligibility = discount.CustomerEligibility,
            DiscountID = discount.DiscountID,
            Metadata = discount.Metadata,
            PreserveOnPlanChange = discount.PreserveOnPlanChange,
            RestrictedTo = discount.RestrictedTo,
            TimesUsed = discount.TimesUsed,
            Type = discount.Type,
            CurrencyOptions = discount.CurrencyOptions,
            ExpiresAt = discount.ExpiresAt,
            Name = discount.Name,
            PerCustomerUsageLimit = discount.PerCustomerUsageLimit,
            StartsAt = discount.StartsAt,
            SubscriptionCycles = discount.SubscriptionCycles,
            TimesReserved = discount.TimesReserved,
            UsageLimit = discount.UsageLimit,
        };

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Amount;
        _ = this.BusinessID;
        _ = this.Code;
        _ = this.CreatedAt;
        this.CustomerEligibility.Validate();
        _ = this.DiscountID;
        foreach (var item in this.Metadata.Values)
        {
            item.Validate();
        }
        _ = this.PreserveOnPlanChange;
        _ = this.RestrictedTo;
        _ = this.TimesUsed;
        this.Type.Validate();
        foreach (var item in this.CurrencyOptions ?? [])
        {
            item.Validate();
        }
        _ = this.ExpiresAt;
        _ = this.Name;
        _ = this.PerCustomerUsageLimit;
        _ = this.StartsAt;
        _ = this.SubscriptionCycles;
        _ = this.TimesReserved;
        _ = this.UsageLimit;
        if (
            !JsonElement.DeepEquals(this.PayloadType, JsonSerializer.SerializeToElement("Discount"))
        )
        {
            throw new DodoPaymentsInvalidDataException("Invalid value given for constant");
        }
        _ = this.DeletedAt;
    }

    public Discount()
    {
        this.PayloadType = JsonSerializer.SerializeToElement("Discount");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Discount(Discount discount)
        : base(discount) { }
#pragma warning restore CS8618

    public Discount(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.PayloadType = JsonSerializer.SerializeToElement("Discount");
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
}

class DiscountFromRaw : IFromRawJson<Discount>
{
    /// <inheritdoc/>
    public Discount FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Discount.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<DiscountIntersectionMember1, DiscountIntersectionMember1FromRaw>)
)]
public sealed record class DiscountIntersectionMember1 : JsonModel
{
    public JsonElement PayloadType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("payload_type");
        }
        init { this._rawData.Set("payload_type", value); }
    }

    /// <summary>
    /// The time when the merchant deleted the discount. Null for a live discount.
    /// </summary>
    public DateTimeOffset? DeletedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("deleted_at");
        }
        init { this._rawData.Set("deleted_at", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        if (
            !JsonElement.DeepEquals(this.PayloadType, JsonSerializer.SerializeToElement("Discount"))
        )
        {
            throw new DodoPaymentsInvalidDataException("Invalid value given for constant");
        }
        _ = this.DeletedAt;
    }

    public DiscountIntersectionMember1()
    {
        this.PayloadType = JsonSerializer.SerializeToElement("Discount");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public DiscountIntersectionMember1(DiscountIntersectionMember1 discountIntersectionMember1)
        : base(discountIntersectionMember1) { }
#pragma warning restore CS8618

    public DiscountIntersectionMember1(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.PayloadType = JsonSerializer.SerializeToElement("Discount");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    DiscountIntersectionMember1(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="DiscountIntersectionMember1FromRaw.FromRawUnchecked"/>
    public static DiscountIntersectionMember1 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class DiscountIntersectionMember1FromRaw : IFromRawJson<DiscountIntersectionMember1>
{
    /// <inheritdoc/>
    public DiscountIntersectionMember1 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => DiscountIntersectionMember1.FromRawUnchecked(rawData);
}
