using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.Addons;
using DodoPayments.Client.Models.Misc;
using Subscriptions = DodoPayments.Client.Models.Subscriptions;

namespace DodoPayments.Client.Models.CheckoutSessions;

/// <summary>
/// The quote of a session, and the merchant data that only the preview shows.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        CheckoutSessionPreviewResponse,
        CheckoutSessionPreviewResponseFromRaw
    >)
)]
public sealed record class CheckoutSessionPreviewResponse : JsonModel
{
    /// <summary>
    /// Billing country
    /// </summary>
    public required ApiEnum<string, CountryCode> BillingCountry
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, CountryCode>>("billing_country");
        }
        init { this._rawData.Set("billing_country", value); }
    }

    /// <summary>
    /// Currency in which the calculations were made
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
    /// Breakup of the current payment
    /// </summary>
    public required CurrentBreakup CurrentBreakup
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<CurrentBreakup>("current_breakup");
        }
        init { this._rawData.Set("current_breakup", value); }
    }

    /// <summary>
    /// Whether the payment will be routed through the merchant's own processor (BYOP).
    /// True when the session's business has a BYOP route configured for the billing
    /// country; in that case the quoted amounts exclude Dodo-computed tax because
    /// the merchant is MoR and owns tax.
    /// </summary>
    public required bool IsByop
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("is_byop");
        }
        init { this._rawData.Set("is_byop", value); }
    }

    /// <summary>
    /// False when the customer can confirm this session with no card: a one-time
    /// cart whose total due today is 0, or a subscription cart that passes the card-optional
    /// gate. True for every other cart.
    /// </summary>
    public required bool PaymentMethodRequired
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("payment_method_required");
        }
        init { this._rawData.Set("payment_method_required", value); }
    }

    /// <summary>
    /// The total product cart
    /// </summary>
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

    /// <summary>
    /// Total calculate price of the product cart
    /// </summary>
    public required int TotalPrice
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("total_price");
        }
        init { this._rawData.Set("total_price", value); }
    }

    /// <summary>
    /// The lines that each code covers. Absent when the add-on discounts are off.
    /// </summary>
    public IReadOnlyList<DiscountCoverage>? DiscountCoverage
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<DiscountCoverage>>(
                "discount_coverage"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<DiscountCoverage>?>(
                "discount_coverage",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The codes that reached `usage_limit` only because unpaid payments hold uses
    /// of them. A new customer cannot redeem such a code.
    /// </summary>
    public IReadOnlyList<DiscountHold>? DiscountHolds
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<DiscountHold>>("discount_holds");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<DiscountHold>?>(
                "discount_holds",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The renewals of the subscription, one item each time a code ends. Empty for
    /// a cart of more than one subscription: `subscriptions` gives the renewals of
    /// each one. Absent when the add-on discounts are off.
    /// </summary>
    public IReadOnlyList<Subscriptions::FuturePayment>? FuturePayments
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<Subscriptions::FuturePayment>>(
                "future_payments"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<Subscriptions::FuturePayment>?>(
                "future_payments",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The upcoming billing date for subscriptions, computed relative to now: with
    /// a trial it is `now + trial_period_days`, otherwise `now + payment frequency`.
    /// `None` for one-time-only carts. This is a preview estimate; the authoritative
    /// value is set when the subscription activates. For a cart of more than one
    /// subscription, this is the earliest date of the cart. `subscriptions` gives
    /// the date of each subscription.
    /// </summary>
    public DateTimeOffset? NextBillingDate
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("next_billing_date");
        }
        init { this._rawData.Set("next_billing_date", value); }
    }

    /// <summary>
    /// Breakup of recurring payments (None for one-time only)
    /// </summary>
    public RecurringBreakup? RecurringBreakup
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<RecurringBreakup>("recurring_breakup");
        }
        init { this._rawData.Set("recurring_breakup", value); }
    }

    /// <summary>
    /// One entry for each subscription of a cart that holds more than one. Each
    /// subscription renews on its own schedule, so the checkout shows each one here.
    /// </summary>
    public IReadOnlyList<Subscription>? Subscriptions
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<Subscription>>("subscriptions");
        }
        init
        {
            this._rawData.Set<ImmutableArray<Subscription>?>(
                "subscriptions",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Registered business name from the official registry (EU/GB/AU) when found
    /// </summary>
    public string? TaxIDBusinessName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("tax_id_business_name");
        }
        init { this._rawData.Set("tax_id_business_name", value); }
    }

    /// <summary>
    /// Error message if tax ID validation failed
    /// </summary>
    public string? TaxIDErrMsg
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("tax_id_err_msg");
        }
        init { this._rawData.Set("tax_id_err_msg", value); }
    }

    /// <summary>
    /// The matched tax ID notation (e.g. "VAT Number", "GSTIN") when valid
    /// </summary>
    public string? TaxIDFormatName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("tax_id_format_name");
        }
        init { this._rawData.Set("tax_id_format_name", value); }
    }

    /// <summary>
    /// Total tax
    /// </summary>
    public int? TotalTax
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("total_tax");
        }
        init { this._rawData.Set("total_tax", value); }
    }

    /// <summary>
    /// Per-unit trial amount after discounts, in the price currency's minor units
    /// (pre-quantity, pre-tax; see `current_breakup` for the taxed total due today).
    /// Only present for a paid trial; `None` for a free trial or no trial. Always
    /// `None` for a cart of more than one subscription.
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
    /// Effective trial duration in days for the subscription line, when there's a
    /// trial (free or paid). `None` if no subscription or no trial. Always `None`
    /// for a cart of more than one subscription. Read the trial of each subscription
    /// from `subscriptions`.
    /// </summary>
    public int? TrialPeriodDays
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("trial_period_days");
        }
        init { this._rawData.Set("trial_period_days", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.BillingCountry.Validate();
        this.Currency.Validate();
        this.CurrentBreakup.Validate();
        _ = this.IsByop;
        _ = this.PaymentMethodRequired;
        foreach (var item in this.ProductCart)
        {
            item.Validate();
        }
        _ = this.TotalPrice;
        foreach (var item in this.DiscountCoverage ?? [])
        {
            item.Validate();
        }
        foreach (var item in this.DiscountHolds ?? [])
        {
            item.Validate();
        }
        foreach (var item in this.FuturePayments ?? [])
        {
            item.Validate();
        }
        _ = this.NextBillingDate;
        this.RecurringBreakup?.Validate();
        foreach (var item in this.Subscriptions ?? [])
        {
            item.Validate();
        }
        _ = this.TaxIDBusinessName;
        _ = this.TaxIDErrMsg;
        _ = this.TaxIDFormatName;
        _ = this.TotalTax;
        _ = this.TrialAmount;
        _ = this.TrialPeriodDays;
    }

    public CheckoutSessionPreviewResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CheckoutSessionPreviewResponse(
        CheckoutSessionPreviewResponse checkoutSessionPreviewResponse
    )
        : base(checkoutSessionPreviewResponse) { }
#pragma warning restore CS8618

    public CheckoutSessionPreviewResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CheckoutSessionPreviewResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CheckoutSessionPreviewResponseFromRaw.FromRawUnchecked"/>
    public static CheckoutSessionPreviewResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CheckoutSessionPreviewResponseFromRaw : IFromRawJson<CheckoutSessionPreviewResponse>
{
    /// <inheritdoc/>
    public CheckoutSessionPreviewResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CheckoutSessionPreviewResponse.FromRawUnchecked(rawData);
}

/// <summary>
/// Breakup of the current payment
/// </summary>
[JsonConverter(typeof(JsonModelConverter<CurrentBreakup, CurrentBreakupFromRaw>))]
public sealed record class CurrentBreakup : JsonModel
{
    /// <summary>
    /// Total discount amount
    /// </summary>
    public required int Discount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("discount");
        }
        init { this._rawData.Set("discount", value); }
    }

    /// <summary>
    /// Subtotal before discount (pre-tax original prices)
    /// </summary>
    public required int Subtotal
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("subtotal");
        }
        init { this._rawData.Set("subtotal", value); }
    }

    /// <summary>
    /// Total amount to be charged (final amount after all calculations)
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
    /// Total tax amount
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

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Discount;
        _ = this.Subtotal;
        _ = this.TotalAmount;
        _ = this.Tax;
    }

    public CurrentBreakup() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CurrentBreakup(CurrentBreakup currentBreakup)
        : base(currentBreakup) { }
#pragma warning restore CS8618

    public CurrentBreakup(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CurrentBreakup(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CurrentBreakupFromRaw.FromRawUnchecked"/>
    public static CurrentBreakup FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CurrentBreakupFromRaw : IFromRawJson<CurrentBreakup>
{
    /// <inheritdoc/>
    public CurrentBreakup FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        CurrentBreakup.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<ProductCart, ProductCartFromRaw>))]
public sealed record class ProductCart : JsonModel
{
    /// <summary>
    /// Credit entitlements that will be granted upon purchase
    /// </summary>
    public required IReadOnlyList<ProductCartCreditEntitlement> CreditEntitlements
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<ProductCartCreditEntitlement>>(
                "credit_entitlements"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<ProductCartCreditEntitlement>>(
                "credit_entitlements",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// the currency in which the calculatiosn were made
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
    /// discounted price
    /// </summary>
    public required int DiscountedPrice
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("discounted_price");
        }
        init { this._rawData.Set("discounted_price", value); }
    }

    /// <summary>
    /// Whether this is a subscription product (affects tax calculation in breakup)
    /// </summary>
    public required bool IsSubscription
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("is_subscription");
        }
        init { this._rawData.Set("is_subscription", value); }
    }

    public required bool IsUsageBased
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("is_usage_based");
        }
        init { this._rawData.Set("is_usage_based", value); }
    }

    public required IReadOnlyList<Meter> Meters
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<Meter>>("meters");
        }
        init
        {
            this._rawData.Set<ImmutableArray<Meter>>(
                "meters",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// the product currency
    /// </summary>
    public required ApiEnum<string, Currency> OgCurrency
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, Currency>>("og_currency");
        }
        init { this._rawData.Set("og_currency", value); }
    }

    /// <summary>
    /// original price of the product
    /// </summary>
    public required int OgPrice
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("og_price");
        }
        init { this._rawData.Set("og_price", value); }
    }

    /// <summary>
    /// unique id of the product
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
    /// Quanitity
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
    /// tax category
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
    /// Whether tax is included in the price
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
    /// tax rate
    /// </summary>
    public required int TaxRate
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("tax_rate");
        }
        init { this._rawData.Set("tax_rate", value); }
    }

    public IReadOnlyList<Addon>? Addons
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<Addon>>("addons");
        }
        init
        {
            this._rawData.Set<ImmutableArray<Addon>?>(
                "addons",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The codes that reduce the product line, with the deduction of each code on
    /// the line. Absent when the add-on discounts are off.
    /// </summary>
    public IReadOnlyList<AppliedDiscount>? AppliedDiscounts
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<AppliedDiscount>>(
                "applied_discounts"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<AppliedDiscount>?>(
                "applied_discounts",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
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

    /// <summary>
    /// Percentage rate (basis points) of the applicable percentage code; null for
    /// flat codes (their deduction is `og_price - discounted_price`).
    /// </summary>
    public int? DiscountAmount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("discount_amount");
        }
        init { this._rawData.Set("discount_amount", value); }
    }

    /// <summary>
    /// number of cycles the discount will apply
    /// </summary>
    public int? DiscountCycle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("discount_cycle");
        }
        init { this._rawData.Set("discount_cycle", value); }
    }

    /// <summary>
    /// The monthly equivalent of the yearly unit price after discounts, in minor
    /// units of `currency`. Only the hosted checkout sets it, when the business
    /// shows yearly plans as monthly. The value is only for display. The order summary
    /// shows the amounts that we charge.
    /// </summary>
    public int? MonthlyEquivalent
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("monthly_equivalent");
        }
        init { this._rawData.Set("monthly_equivalent", value); }
    }

    /// <summary>
    /// name of the product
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
    /// The saving of all the applied discount codes together, in basis points of
    /// the unit price before the codes, rounded down. Null when no code changes
    /// the price.
    /// </summary>
    public int? StackedDiscountBps
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("stacked_discount_bps");
        }
        init { this._rawData.Set("stacked_discount_bps", value); }
    }

    /// <summary>
    /// total tax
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

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.CreditEntitlements)
        {
            item.Validate();
        }
        this.Currency.Validate();
        _ = this.DiscountedPrice;
        _ = this.IsSubscription;
        _ = this.IsUsageBased;
        foreach (var item in this.Meters)
        {
            item.Validate();
        }
        this.OgCurrency.Validate();
        _ = this.OgPrice;
        _ = this.ProductID;
        _ = this.Quantity;
        this.TaxCategory.Validate();
        _ = this.TaxInclusive;
        _ = this.TaxRate;
        foreach (var item in this.Addons ?? [])
        {
            item.Validate();
        }
        foreach (var item in this.AppliedDiscounts ?? [])
        {
            item.Validate();
        }
        _ = this.Description;
        _ = this.DiscountAmount;
        _ = this.DiscountCycle;
        _ = this.MonthlyEquivalent;
        _ = this.Name;
        _ = this.StackedDiscountBps;
        _ = this.Tax;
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

/// <summary>
/// Minimal credit entitlement info shown at checkout — what credits the customer
/// will receive
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<ProductCartCreditEntitlement, ProductCartCreditEntitlementFromRaw>)
)]
public sealed record class ProductCartCreditEntitlement : JsonModel
{
    /// <summary>
    /// ID of the credit entitlement
    /// </summary>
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
    /// Name of the credit entitlement
    /// </summary>
    public required string CreditEntitlementName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("credit_entitlement_name");
        }
        init { this._rawData.Set("credit_entitlement_name", value); }
    }

    /// <summary>
    /// Unit label (e.g. "API Calls", "Tokens")
    /// </summary>
    public required string CreditEntitlementUnit
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("credit_entitlement_unit");
        }
        init { this._rawData.Set("credit_entitlement_unit", value); }
    }

    /// <summary>
    /// Number of credits granted
    /// </summary>
    public required string CreditsAmount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("credits_amount");
        }
        init { this._rawData.Set("credits_amount", value); }
    }

    /// <summary>
    /// Price of each credit used beyond the balance. Null when overage is not billed.
    /// </summary>
    public Overage? Overage
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Overage>("overage");
        }
        init { this._rawData.Set("overage", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.CreditEntitlementID;
        _ = this.CreditEntitlementName;
        _ = this.CreditEntitlementUnit;
        _ = this.CreditsAmount;
        this.Overage?.Validate();
    }

    public ProductCartCreditEntitlement() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ProductCartCreditEntitlement(ProductCartCreditEntitlement productCartCreditEntitlement)
        : base(productCartCreditEntitlement) { }
#pragma warning restore CS8618

    public ProductCartCreditEntitlement(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ProductCartCreditEntitlement(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ProductCartCreditEntitlementFromRaw.FromRawUnchecked"/>
    public static ProductCartCreditEntitlement FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ProductCartCreditEntitlementFromRaw : IFromRawJson<ProductCartCreditEntitlement>
{
    /// <inheritdoc/>
    public ProductCartCreditEntitlement FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ProductCartCreditEntitlement.FromRawUnchecked(rawData);
}

/// <summary>
/// Price of each credit used beyond the balance. Null when overage is not billed.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<Overage, OverageFromRaw>))]
public sealed record class Overage : JsonModel
{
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
    /// Price of one credit, in the lowest denomination of `currency`
    /// </summary>
    public required string PricePerUnit
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("price_per_unit");
        }
        init { this._rawData.Set("price_per_unit", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Currency.Validate();
        _ = this.PricePerUnit;
    }

    public Overage() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Overage(Overage overage)
        : base(overage) { }
#pragma warning restore CS8618

    public Overage(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Overage(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="OverageFromRaw.FromRawUnchecked"/>
    public static Overage FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class OverageFromRaw : IFromRawJson<Overage>
{
    /// <inheritdoc/>
    public Overage FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Overage.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<Meter, MeterFromRaw>))]
public sealed record class Meter : JsonModel
{
    public required string MeasurementUnit
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("measurement_unit");
        }
        init { this._rawData.Set("measurement_unit", value); }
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

    public required string PricePerUnit
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("price_per_unit");
        }
        init { this._rawData.Set("price_per_unit", value); }
    }

    /// <summary>
    /// The credit entitlement that the usage draws from. Null when the meter bills
    /// in money.
    /// </summary>
    public string? CreditEntitlementID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("credit_entitlement_id");
        }
        init { this._rawData.Set("credit_entitlement_id", value); }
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

    public long? FreeThreshold
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<long>("free_threshold");
        }
        init { this._rawData.Set("free_threshold", value); }
    }

    /// <summary>
    /// Number of meter units that use one credit
    /// </summary>
    public string? MeterUnitsPerCredit
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("meter_units_per_credit");
        }
        init { this._rawData.Set("meter_units_per_credit", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.MeasurementUnit;
        _ = this.Name;
        _ = this.PricePerUnit;
        _ = this.CreditEntitlementID;
        _ = this.Description;
        _ = this.FreeThreshold;
        _ = this.MeterUnitsPerCredit;
    }

    public Meter() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Meter(Meter meter)
        : base(meter) { }
#pragma warning restore CS8618

    public Meter(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Meter(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="MeterFromRaw.FromRawUnchecked"/>
    public static Meter FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class MeterFromRaw : IFromRawJson<Meter>
{
    /// <inheritdoc/>
    public Meter FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Meter.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<Addon, AddonFromRaw>))]
public sealed record class Addon : JsonModel
{
    public required string AddonID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("addon_id");
        }
        init { this._rawData.Set("addon_id", value); }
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

    public required int DiscountedPrice
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("discounted_price");
        }
        init { this._rawData.Set("discounted_price", value); }
    }

    /// <summary>
    /// True when one more unit of this addon puts the cart above the cart value limit
    /// of the business. False when the limit does not apply to the business.
    /// </summary>
    public required bool MaxQuantityReached
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("max_quantity_reached");
        }
        init { this._rawData.Set("max_quantity_reached", value); }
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

    public required ApiEnum<string, Currency> OgCurrency
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, Currency>>("og_currency");
        }
        init { this._rawData.Set("og_currency", value); }
    }

    public required int OgPrice
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("og_price");
        }
        init { this._rawData.Set("og_price", value); }
    }

    /// <summary>
    /// The pricing model of the addon.
    /// </summary>
    public required ApiEnum<string, AddonPricingModel> PricingModel
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, AddonPricingModel>>(
                "pricing_model"
            );
        }
        init { this._rawData.Set("pricing_model", value); }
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
    /// Per-unit price in `currency`, converted and adaptive-priced but pre-tax and
    /// pre-discount (both depend on quantity and the rest of the cart). Set even
    /// when `quantity` is 0, so the checkout page can price the addon before the
    /// buyer has selected any.
    /// </summary>
    public required int SingleQuantityPrice
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("single_quantity_price");
        }
        init { this._rawData.Set("single_quantity_price", value); }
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

    public required bool TaxInclusive
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("tax_inclusive");
        }
        init { this._rawData.Set("tax_inclusive", value); }
    }

    public required int TaxRate
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("tax_rate");
        }
        init { this._rawData.Set("tax_rate", value); }
    }

    /// <summary>
    /// The codes that reduce this add-on line, with the deduction of each code on
    /// the line. Absent when the add-on discounts are off.
    /// </summary>
    public IReadOnlyList<AppliedDiscount>? AppliedDiscounts
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<AppliedDiscount>>(
                "applied_discounts"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<AppliedDiscount>?>(
                "applied_discounts",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The trial end, when the add-on bills from the trial end: an At trial end add-on
    /// of a subscription in a trial. Absent in each other case.
    /// </summary>
    public DateTimeOffset? BillingStartsAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("billing_starts_at");
        }
        init { this._rawData.Set("billing_starts_at", value); }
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

    /// <summary>
    /// Percentage rate (basis points) of the applicable percentage code; null for
    /// flat codes (their deduction is `og_price - discounted_price`).
    /// </summary>
    public int? DiscountAmount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("discount_amount");
        }
        init { this._rawData.Set("discount_amount", value); }
    }

    /// <summary>
    /// The tiers that set the line price, in the addon currency. Absent for a flat addon.
    /// </summary>
    public PriceBreakdown? PriceBreakdown
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<PriceBreakdown>("price_breakdown");
        }
        init { this._rawData.Set("price_breakdown", value); }
    }

    public int? Tax
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("tax");
        }
        init { this._rawData.Set("tax", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.AddonID;
        this.Currency.Validate();
        _ = this.DiscountedPrice;
        _ = this.MaxQuantityReached;
        _ = this.Name;
        this.OgCurrency.Validate();
        _ = this.OgPrice;
        this.PricingModel.Validate();
        _ = this.Quantity;
        _ = this.SingleQuantityPrice;
        this.TaxCategory.Validate();
        _ = this.TaxInclusive;
        _ = this.TaxRate;
        foreach (var item in this.AppliedDiscounts ?? [])
        {
            item.Validate();
        }
        _ = this.BillingStartsAt;
        _ = this.Description;
        _ = this.DiscountAmount;
        this.PriceBreakdown?.Validate();
        _ = this.Tax;
    }

    public Addon() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Addon(Addon addon)
        : base(addon) { }
#pragma warning restore CS8618

    public Addon(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Addon(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="AddonFromRaw.FromRawUnchecked"/>
    public static Addon FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class AddonFromRaw : IFromRawJson<Addon>
{
    /// <inheritdoc/>
    public Addon FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Addon.FromRawUnchecked(rawData);
}

/// <summary>
/// A discount code that holds of unpaid payments fill.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<DiscountHold, DiscountHoldFromRaw>))]
public sealed record class DiscountHold : JsonModel
{
    public required string Code
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("code");
        }
        init { this._rawData.Set("code", value); }
    }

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
    /// The uses that unpaid payments and open invoices hold now.
    /// </summary>
    public required int TimesReserved
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("times_reserved");
        }
        init { this._rawData.Set("times_reserved", value); }
    }

    public required int TimesUsed
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("times_used");
        }
        init { this._rawData.Set("times_used", value); }
    }

    public required int UsageLimit
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("usage_limit");
        }
        init { this._rawData.Set("usage_limit", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Code;
        _ = this.DiscountID;
        _ = this.TimesReserved;
        _ = this.TimesUsed;
        _ = this.UsageLimit;
    }

    public DiscountHold() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public DiscountHold(DiscountHold discountHold)
        : base(discountHold) { }
#pragma warning restore CS8618

    public DiscountHold(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    DiscountHold(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="DiscountHoldFromRaw.FromRawUnchecked"/>
    public static DiscountHold FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class DiscountHoldFromRaw : IFromRawJson<DiscountHold>
{
    /// <inheritdoc/>
    public DiscountHold FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        DiscountHold.FromRawUnchecked(rawData);
}

/// <summary>
/// Breakup of recurring payments (None for one-time only)
/// </summary>
[JsonConverter(typeof(JsonModelConverter<RecurringBreakup, RecurringBreakupFromRaw>))]
public sealed record class RecurringBreakup : JsonModel
{
    /// <summary>
    /// Total discount amount
    /// </summary>
    public required int Discount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("discount");
        }
        init { this._rawData.Set("discount", value); }
    }

    /// <summary>
    /// Subtotal before discount (pre-tax original prices)
    /// </summary>
    public required int Subtotal
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("subtotal");
        }
        init { this._rawData.Set("subtotal", value); }
    }

    /// <summary>
    /// Total recurring amount including tax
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
    /// Total tax on recurring payments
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

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Discount;
        _ = this.Subtotal;
        _ = this.TotalAmount;
        _ = this.Tax;
    }

    public RecurringBreakup() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public RecurringBreakup(RecurringBreakup recurringBreakup)
        : base(recurringBreakup) { }
#pragma warning restore CS8618

    public RecurringBreakup(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    RecurringBreakup(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="RecurringBreakupFromRaw.FromRawUnchecked"/>
    public static RecurringBreakup FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class RecurringBreakupFromRaw : IFromRawJson<RecurringBreakup>
{
    /// <inheritdoc/>
    public RecurringBreakup FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        RecurringBreakup.FromRawUnchecked(rawData);
}

/// <summary>
/// The quote of one subscription in a cart of several.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<Subscription, SubscriptionFromRaw>))]
public sealed record class Subscription : JsonModel
{
    /// <summary>
    /// The amount this subscription charges today, including tax.
    /// </summary>
    public required int AmountDueNow
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("amount_due_now");
        }
        init { this._rawData.Set("amount_due_now", value); }
    }

    /// <summary>
    /// The subscription product.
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
    /// The amount of each renewal, including tax.
    /// </summary>
    public required int RecurringAmount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("recurring_amount");
        }
        init { this._rawData.Set("recurring_amount", value); }
    }

    /// <summary>
    /// The lines of this subscription that each code covers. Absent when the add-on
    /// discounts are off.
    /// </summary>
    public IReadOnlyList<DiscountCoverage>? DiscountCoverage
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<DiscountCoverage>>(
                "discount_coverage"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<DiscountCoverage>?>(
                "discount_coverage",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The renewals of this subscription, one item each time a code ends. Absent
    /// when the add-on discounts are off.
    /// </summary>
    public IReadOnlyList<Subscriptions::FuturePayment>? FuturePayments
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<Subscriptions::FuturePayment>>(
                "future_payments"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<Subscriptions::FuturePayment>?>(
                "future_payments",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// A preview of the first renewal date. The date is set when the subscription activates.
    /// </summary>
    public DateTimeOffset? NextBillingDate
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("next_billing_date");
        }
        init { this._rawData.Set("next_billing_date", value); }
    }

    /// <summary>
    /// The tax in `recurring_amount`.
    /// </summary>
    public int? RecurringTax
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("recurring_tax");
        }
        init { this._rawData.Set("recurring_tax", value); }
    }

    /// <summary>
    /// The tax in `amount_due_now`.
    /// </summary>
    public int? TaxDueNow
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("tax_due_now");
        }
        init { this._rawData.Set("tax_due_now", value); }
    }

    /// <summary>
    /// The trial duration in days. `None` when the subscription has no trial.
    /// </summary>
    public int? TrialPeriodDays
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("trial_period_days");
        }
        init { this._rawData.Set("trial_period_days", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.AmountDueNow;
        _ = this.ProductID;
        _ = this.RecurringAmount;
        foreach (var item in this.DiscountCoverage ?? [])
        {
            item.Validate();
        }
        foreach (var item in this.FuturePayments ?? [])
        {
            item.Validate();
        }
        _ = this.NextBillingDate;
        _ = this.RecurringTax;
        _ = this.TaxDueNow;
        _ = this.TrialPeriodDays;
    }

    public Subscription() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Subscription(Subscription subscription)
        : base(subscription) { }
#pragma warning restore CS8618

    public Subscription(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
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
