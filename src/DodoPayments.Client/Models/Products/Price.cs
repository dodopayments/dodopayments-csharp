using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;
using DodoPayments.Client.Models.Misc;
using Subscriptions = DodoPayments.Client.Models.Subscriptions;

namespace DodoPayments.Client.Models.Products;

/// <summary>
/// One-time price details.
/// </summary>
[JsonConverter(typeof(PriceConverter))]
public record class Price : ModelBase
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

    public ApiEnum<string, Currency> Currency
    {
        get
        {
            return Match(
                oneTime: (x) => x.Currency,
                recurring: (x) => x.Currency,
                usageBased: (x) => x.Currency
            );
        }
    }

    public int? PriceValue
    {
        get
        {
            return Match<int?>(
                oneTime: (x) => x.PriceValue,
                recurring: (x) => x.Price,
                usageBased: (_) => null
            );
        }
    }

    public JsonElement Type
    {
        get
        {
            return Match(
                oneTime: (x) => x.Type,
                recurring: (x) => x.Type,
                usageBased: (x) => x.Type
            );
        }
    }

    public long? Discount
    {
        get
        {
            return Match<long?>(
                oneTime: (x) => x.Discount,
                recurring: (x) => x.Discount,
                usageBased: (x) => x.Discount
            );
        }
    }

    public int? DiscountBps
    {
        get
        {
            return Match<int?>(
                oneTime: (x) => x.DiscountBps,
                recurring: (x) => x.DiscountBps,
                usageBased: (x) => x.DiscountBps
            );
        }
    }

    public bool? PurchasingPowerParity
    {
        get
        {
            return Match<bool?>(
                oneTime: (x) => x.PurchasingPowerParity,
                recurring: (x) => x.PurchasingPowerParity,
                usageBased: (x) => x.PurchasingPowerParity
            );
        }
    }

    public bool? TaxInclusive
    {
        get
        {
            return Match<bool?>(
                oneTime: (x) => x.TaxInclusive,
                recurring: (x) => x.TaxInclusive,
                usageBased: (x) => x.TaxInclusive
            );
        }
    }

    public int? PaymentFrequencyCount
    {
        get
        {
            return Match<int?>(
                oneTime: (_) => null,
                recurring: (x) => x.PaymentFrequencyCount,
                usageBased: (x) => x.PaymentFrequencyCount
            );
        }
    }

    public ApiEnum<string, Subscriptions::TimeInterval>? PaymentFrequencyInterval
    {
        get
        {
            return Match<ApiEnum<string, Subscriptions::TimeInterval>?>(
                oneTime: (_) => null,
                recurring: (x) => x.PaymentFrequencyInterval,
                usageBased: (x) => x.PaymentFrequencyInterval
            );
        }
    }

    public int? SubscriptionPeriodCount
    {
        get
        {
            return Match<int?>(
                oneTime: (_) => null,
                recurring: (x) => x.SubscriptionPeriodCount,
                usageBased: (x) => x.SubscriptionPeriodCount
            );
        }
    }

    public ApiEnum<string, Subscriptions::TimeInterval>? SubscriptionPeriodInterval
    {
        get
        {
            return Match<ApiEnum<string, Subscriptions::TimeInterval>?>(
                oneTime: (_) => null,
                recurring: (x) => x.SubscriptionPeriodInterval,
                usageBased: (x) => x.SubscriptionPeriodInterval
            );
        }
    }

    public Price(OneTimePrice value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Price(RecurringPrice value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Price(UsageBasedPrice value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public Price(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="OneTimePrice"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickOneTime(out var value)) {
    ///     // `value` is of type `OneTimePrice`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickOneTime([NotNullWhen(true)] out OneTimePrice? value)
    {
        value = this.Value as OneTimePrice;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="RecurringPrice"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickRecurring(out var value)) {
    ///     // `value` is of type `RecurringPrice`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickRecurring([NotNullWhen(true)] out RecurringPrice? value)
    {
        value = this.Value as RecurringPrice;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="UsageBasedPrice"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickUsageBased(out var value)) {
    ///     // `value` is of type `UsageBasedPrice`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickUsageBased([NotNullWhen(true)] out UsageBasedPrice? value)
    {
        value = this.Value as UsageBasedPrice;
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
    ///     (OneTimePrice value) =&gt; {...},
    ///     (RecurringPrice value) =&gt; {...},
    ///     (UsageBasedPrice value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<OneTimePrice> oneTime,
        Action<RecurringPrice> recurring,
        Action<UsageBasedPrice> usageBased
    )
    {
        switch (this.Value)
        {
            case OneTimePrice value:
                oneTime(value);
                break;
            case RecurringPrice value:
                recurring(value);
                break;
            case UsageBasedPrice value:
                usageBased(value);
                break;
            default:
                throw new DodoPaymentsInvalidDataException(
                    "Data did not match any variant of Price"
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
    ///     (OneTimePrice value) =&gt; {...},
    ///     (RecurringPrice value) =&gt; {...},
    ///     (UsageBasedPrice value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<OneTimePrice, T> oneTime,
        Func<RecurringPrice, T> recurring,
        Func<UsageBasedPrice, T> usageBased
    )
    {
        return this.Value switch
        {
            OneTimePrice value => oneTime(value),
            RecurringPrice value => recurring(value),
            UsageBasedPrice value => usageBased(value),
            _ => throw new DodoPaymentsInvalidDataException(
                "Data did not match any variant of Price"
            ),
        };
    }

    public static implicit operator Price(OneTimePrice value) => new(value);

    public static implicit operator Price(RecurringPrice value) => new(value);

    public static implicit operator Price(UsageBasedPrice value) => new(value);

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
            throw new DodoPaymentsInvalidDataException("Data did not match any variant of Price");
        }
        this.Switch(
            (oneTime) => oneTime.Validate(),
            (recurring) => recurring.Validate(),
            (usageBased) => usageBased.Validate()
        );
    }

    public virtual bool Equals(Price? other) =>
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
            OneTimePrice _ => 0,
            RecurringPrice _ => 1,
            UsageBasedPrice _ => 2,
            _ => -1,
        };
    }
}

sealed class PriceConverter : JsonConverter<Price>
{
    public override Price? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        string? type;
        try
        {
            type = element.GetProperty("type").GetString();
        }
        catch
        {
            type = null;
        }

        switch (type)
        {
            case "one_time_price":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<OneTimePrice>(element, options);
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
            case "recurring_price":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<RecurringPrice>(element, options);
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
            case "usage_based_price":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<UsageBasedPrice>(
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
            default:
            {
                return new Price(element);
            }
        }
    }

    public override void Write(Utf8JsonWriter writer, Price value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(writer, value.Json, options);
    }
}

/// <summary>
/// One-time price details.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<OneTimePrice, OneTimePriceFromRaw>))]
public sealed record class OneTimePrice : JsonModel
{
    /// <summary>
    /// The currency in which the payment is made.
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
    /// The payment amount, in the smallest denomination of the currency (e.g., cents
    /// for USD). For example, to charge $1.00, pass `100`.
    ///
    /// <para>If [`pay_what_you_want`](Self::pay_what_you_want) is set to `true`,
    /// this field represents the **minimum** amount the customer must pay.</para>
    /// </summary>
    public required int PriceValue
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("price");
        }
        init { this._rawData.Set("price", value); }
    }

    public JsonElement Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// Deprecated: use `discount_bps` instead.
    ///
    /// <para>Discount applied to the price, represented as a percentage (0 to 100).
    /// A response rounds this value to the nearest whole percent. Defaults to `0`.</para>
    /// </summary>
    [Obsolete("deprecated")]
    public long? Discount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<long>("discount");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("discount", value);
        }
    }

    /// <summary>
    /// Discount applied to the price, in basis points. 100 basis points make one
    /// percent, so `1250` is a discount of 12.5%.
    ///
    /// <para>Use this field for a discount with a fraction of a percent. A request
    /// that sends this field ignores `discount`. A value of `0` gives no discount.</para>
    /// </summary>
    public int? DiscountBps
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("discount_bps");
        }
        init { this._rawData.Set("discount_bps", value); }
    }

    /// <summary>
    /// Indicates whether the customer can pay any amount they choose. If set to `true`,
    /// the [`price`](Self::price) field is the minimum amount.
    /// </summary>
    public bool? PayWhatYouWant
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("pay_what_you_want");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("pay_what_you_want", value);
        }
    }

    /// <summary>
    /// Opts this price in to purchasing power parity. The business must also enable
    /// purchasing power parity. The discount percentage per country is always business-wide.
    /// Defaults to `false`.
    /// </summary>
    public bool? PurchasingPowerParity
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("purchasing_power_parity");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("purchasing_power_parity", value);
        }
    }

    /// <summary>
    /// A suggested price for the user to pay. This value is only considered if [`pay_what_you_want`](Self::pay_what_you_want)
    /// is `true`. Otherwise, it is ignored.
    /// </summary>
    public int? SuggestedPrice
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("suggested_price");
        }
        init { this._rawData.Set("suggested_price", value); }
    }

    /// <summary>
    /// Indicates if the price is tax inclusive.
    /// </summary>
    public bool? TaxInclusive
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("tax_inclusive");
        }
        init { this._rawData.Set("tax_inclusive", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Currency.Validate();
        _ = this.PriceValue;
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("one_time_price")))
        {
            throw new DodoPaymentsInvalidDataException("Invalid value given for constant");
        }
        _ = this.Discount;
        _ = this.DiscountBps;
        _ = this.PayWhatYouWant;
        _ = this.PurchasingPowerParity;
        _ = this.SuggestedPrice;
        _ = this.TaxInclusive;
    }

    public OneTimePrice()
    {
        this.Type = JsonSerializer.SerializeToElement("one_time_price");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public OneTimePrice(OneTimePrice oneTimePrice)
        : base(oneTimePrice) { }
#pragma warning restore CS8618

    public OneTimePrice(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("one_time_price");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    OneTimePrice(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="OneTimePriceFromRaw.FromRawUnchecked"/>
    public static OneTimePrice FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class OneTimePriceFromRaw : IFromRawJson<OneTimePrice>
{
    /// <inheritdoc/>
    public OneTimePrice FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        OneTimePrice.FromRawUnchecked(rawData);
}

/// <summary>
/// Recurring price details.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<RecurringPrice, RecurringPriceFromRaw>))]
public sealed record class RecurringPrice : JsonModel
{
    /// <summary>
    /// The currency in which the payment is made.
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
    /// Number of `payment_frequency_interval` units between two charges. This field
    /// sets the billing cycle. For example, `1` with a `payment_frequency_interval`
    /// of `month` charges the customer every month.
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
    /// The time unit of the billing cycle (e.g., day, month, year). Use it with `payment_frequency_count`.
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
    /// The payment amount. Represented in the lowest denomination of the currency
    /// (e.g., cents for USD). For example, to charge $1.00, pass `100`.
    /// </summary>
    public required int Price
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("price");
        }
        init { this._rawData.Set("price", value); }
    }

    /// <summary>
    /// Number of `subscription_period_interval` units for the total duration of the
    /// subscription. This field does not set the billing cycle. Use `payment_frequency_count`
    /// for the billing cycle. When this period ends, the subscription expires. Dodo
    /// Payments does not start a new billing cycle after the subscription expires.
    /// Dodo Payments can still retry a failed payment for an earlier billing cycle.
    ///
    /// <para>For a subscription that renews until the customer cancels it, set this
    /// to `20` with a `subscription_period_interval` of `year`. This is the recommended
    /// value and also the maximum. The subscription expires after 20 years if the
    /// customer does not cancel it before then.</para>
    ///
    /// <para>For example, a monthly plan uses a `payment_frequency_count` of `1`,
    /// a `payment_frequency_interval` of `month`, and a subscription period of `20`
    /// `year`. Do not set the subscription period to `1` `month` for a monthly plan:
    /// the subscription then expires after one month.</para>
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
    /// The time unit of the total subscription duration (e.g., day, month, year).
    /// Use it with `subscription_period_count`. The recommended value is `year`,
    /// with a `subscription_period_count` of `20`.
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

    public JsonElement Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// Deprecated: use `discount_bps` instead.
    ///
    /// <para>Discount applied to the price, represented as a percentage (0 to 100).
    /// A response rounds this value to the nearest whole percent. Defaults to `0`.</para>
    /// </summary>
    [Obsolete("deprecated")]
    public long? Discount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<long>("discount");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("discount", value);
        }
    }

    /// <summary>
    /// Discount applied to the price, in basis points. 100 basis points make one
    /// percent, so `1250` is a discount of 12.5%.
    ///
    /// <para>Use this field for a discount with a fraction of a percent. A request
    /// that sends this field ignores `discount`. A value of `0` gives no discount.</para>
    /// </summary>
    public int? DiscountBps
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("discount_bps");
        }
        init { this._rawData.Set("discount_bps", value); }
    }

    /// <summary>
    /// Opts this price in to purchasing power parity. The business must also enable
    /// purchasing power parity. The discount percentage per country is always business-wide.
    /// Defaults to `false`.
    /// </summary>
    public bool? PurchasingPowerParity
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("purchasing_power_parity");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("purchasing_power_parity", value);
        }
    }

    /// <summary>
    /// Indicates if the price is tax inclusive
    /// </summary>
    public bool? TaxInclusive
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("tax_inclusive");
        }
        init { this._rawData.Set("tax_inclusive", value); }
    }

    /// <summary>
    /// Amount charged today for a paid trial, in the price currency's minor units.
    /// Requires `trial_period_days &gt; 0`. Omit or null for a free trial (the default).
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
    /// Whether discount codes reduce the trial charge. Defaults to false. Only meaningful
    /// when a paid trial is configured.
    /// </summary>
    public bool? TrialApplyDiscounts
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("trial_apply_discounts");
        }
        init { this._rawData.Set("trial_apply_discounts", value); }
    }

    /// <summary>
    /// Let a customer start a free trial with no card. Defaults to false.
    /// </summary>
    public bool? TrialPaymentMethodOptional
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("trial_payment_method_optional");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("trial_payment_method_optional", value);
        }
    }

    /// <summary>
    /// Number of days for the trial period. A value of `0` indicates no trial period.
    /// </summary>
    public int? TrialPeriodDays
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("trial_period_days");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("trial_period_days", value);
        }
    }

    /// <summary>
    /// Let a customer start a subscription with no card, when the amount due today
    /// is `0` (a native `0` price, or a 100% discount). Defaults to false.
    /// </summary>
    public bool? ZeroAmountPaymentMethodOptional
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("zero_amount_payment_method_optional");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("zero_amount_payment_method_optional", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Currency.Validate();
        _ = this.PaymentFrequencyCount;
        this.PaymentFrequencyInterval.Validate();
        _ = this.Price;
        _ = this.SubscriptionPeriodCount;
        this.SubscriptionPeriodInterval.Validate();
        if (
            !JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("recurring_price"))
        )
        {
            throw new DodoPaymentsInvalidDataException("Invalid value given for constant");
        }
        _ = this.Discount;
        _ = this.DiscountBps;
        _ = this.PurchasingPowerParity;
        _ = this.TaxInclusive;
        _ = this.TrialAmount;
        _ = this.TrialApplyDiscounts;
        _ = this.TrialPaymentMethodOptional;
        _ = this.TrialPeriodDays;
        _ = this.ZeroAmountPaymentMethodOptional;
    }

    public RecurringPrice()
    {
        this.Type = JsonSerializer.SerializeToElement("recurring_price");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public RecurringPrice(RecurringPrice recurringPrice)
        : base(recurringPrice) { }
#pragma warning restore CS8618

    public RecurringPrice(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("recurring_price");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    RecurringPrice(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="RecurringPriceFromRaw.FromRawUnchecked"/>
    public static RecurringPrice FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class RecurringPriceFromRaw : IFromRawJson<RecurringPrice>
{
    /// <inheritdoc/>
    public RecurringPrice FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        RecurringPrice.FromRawUnchecked(rawData);
}

/// <summary>
/// Usage Based price details.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<UsageBasedPrice, UsageBasedPriceFromRaw>))]
public sealed record class UsageBasedPrice : JsonModel
{
    /// <summary>
    /// The currency in which the payment is made.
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
    /// The fixed payment amount. Represented in the lowest denomination of the currency
    /// (e.g., cents for USD). For example, to charge $1.00, pass `100`.
    /// </summary>
    public required int FixedPrice
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("fixed_price");
        }
        init { this._rawData.Set("fixed_price", value); }
    }

    /// <summary>
    /// Number of `payment_frequency_interval` units between two charges. This field
    /// sets the billing cycle. For example, `1` with a `payment_frequency_interval`
    /// of `month` charges the customer every month.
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
    /// The time unit of the billing cycle (e.g., day, month, year). Use it with `payment_frequency_count`.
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
    /// Number of `subscription_period_interval` units for the total duration of the
    /// subscription. This field does not set the billing cycle. Use `payment_frequency_count`
    /// for the billing cycle. When this period ends, the subscription expires. Dodo
    /// Payments does not start a new billing cycle after the subscription expires.
    /// Dodo Payments can still retry a failed payment for an earlier billing cycle.
    ///
    /// <para>For a subscription that renews until the customer cancels it, set this
    /// to `20` with a `subscription_period_interval` of `year`. This is the recommended
    /// value and also the maximum. The subscription expires after 20 years if the
    /// customer does not cancel it before then.</para>
    ///
    /// <para>For example, a monthly plan uses a `payment_frequency_count` of `1`,
    /// a `payment_frequency_interval` of `month`, and a subscription period of `20`
    /// `year`. Do not set the subscription period to `1` `month` for a monthly plan:
    /// the subscription then expires after one month.</para>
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
    /// The time unit of the total subscription duration (e.g., day, month, year).
    /// Use it with `subscription_period_count`. The recommended value is `year`,
    /// with a `subscription_period_count` of `20`.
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

    public JsonElement Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// Deprecated: use `discount_bps` instead.
    ///
    /// <para>Discount applied to the price, represented as a percentage (0 to 100).
    /// A response rounds this value to the nearest whole percent. Defaults to `0`.</para>
    /// </summary>
    [Obsolete("deprecated")]
    public long? Discount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<long>("discount");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("discount", value);
        }
    }

    /// <summary>
    /// Discount applied to the price, in basis points. 100 basis points make one
    /// percent, so `1250` is a discount of 12.5%.
    ///
    /// <para>Use this field for a discount with a fraction of a percent. A request
    /// that sends this field ignores `discount`. A value of `0` gives no discount.</para>
    /// </summary>
    public int? DiscountBps
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("discount_bps");
        }
        init { this._rawData.Set("discount_bps", value); }
    }

    public IReadOnlyList<AddMeterToPrice>? Meters
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<AddMeterToPrice>>("meters");
        }
        init
        {
            this._rawData.Set<ImmutableArray<AddMeterToPrice>?>(
                "meters",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Opts this price in to purchasing power parity. The business must also enable
    /// purchasing power parity. The discount percentage per country is always business-wide.
    /// Applies to the fixed fee only, never to metered usage. Defaults to `false`.
    /// </summary>
    public bool? PurchasingPowerParity
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("purchasing_power_parity");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("purchasing_power_parity", value);
        }
    }

    /// <summary>
    /// Indicates if the price is tax inclusive
    /// </summary>
    public bool? TaxInclusive
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("tax_inclusive");
        }
        init { this._rawData.Set("tax_inclusive", value); }
    }

    /// <summary>
    /// When the unbilled usage of a subscription reaches this amount, Dodo Payments
    /// charges the unbilled usage at once. Represented in the lowest denomination
    /// of the currency. A new subscription copies this value. Null turns it off.
    /// In a `PATCH`, no field keeps the current value.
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
    /// The subscription status after a failed threshold payment. A new subscription
    /// copies this value. Defaults to `continue`. In a `PATCH`, no field keeps the
    /// current value.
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
        init { this._rawData.Set("usage_threshold_failure_action", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Currency.Validate();
        _ = this.FixedPrice;
        _ = this.PaymentFrequencyCount;
        this.PaymentFrequencyInterval.Validate();
        _ = this.SubscriptionPeriodCount;
        this.SubscriptionPeriodInterval.Validate();
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("usage_based_price")
            )
        )
        {
            throw new DodoPaymentsInvalidDataException("Invalid value given for constant");
        }
        _ = this.Discount;
        _ = this.DiscountBps;
        foreach (var item in this.Meters ?? [])
        {
            item.Validate();
        }
        _ = this.PurchasingPowerParity;
        _ = this.TaxInclusive;
        _ = this.UsageThresholdAmount;
        this.UsageThresholdFailureAction?.Validate();
    }

    public UsageBasedPrice()
    {
        this.Type = JsonSerializer.SerializeToElement("usage_based_price");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public UsageBasedPrice(UsageBasedPrice usageBasedPrice)
        : base(usageBasedPrice) { }
#pragma warning restore CS8618

    public UsageBasedPrice(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("usage_based_price");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    UsageBasedPrice(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="UsageBasedPriceFromRaw.FromRawUnchecked"/>
    public static UsageBasedPrice FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class UsageBasedPriceFromRaw : IFromRawJson<UsageBasedPrice>
{
    /// <inheritdoc/>
    public UsageBasedPrice FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        UsageBasedPrice.FromRawUnchecked(rawData);
}
