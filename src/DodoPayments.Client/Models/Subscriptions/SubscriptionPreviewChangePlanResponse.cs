using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;
using DodoPayments.Client.Models.Addons;
using Misc = DodoPayments.Client.Models.Misc;

namespace DodoPayments.Client.Models.Subscriptions;

[JsonConverter(
    typeof(JsonModelConverter<
        SubscriptionPreviewChangePlanResponse,
        SubscriptionPreviewChangePlanResponseFromRaw
    >)
)]
public sealed record class SubscriptionPreviewChangePlanResponse : JsonModel
{
    public required ImmediateCharge ImmediateCharge
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ImmediateCharge>("immediate_charge");
        }
        init { this._rawData.Set("immediate_charge", value); }
    }

    /// <summary>
    /// Response struct representing subscription details
    /// </summary>
    public required Subscription NewPlan
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<Subscription>("new_plan");
        }
        init { this._rawData.Set("new_plan", value); }
    }

    /// <summary>
    /// The renewals of the new plan, one item each time a code ends. Absent when
    /// the add-on discounts are off.
    /// </summary>
    public IReadOnlyList<FuturePayment>? FuturePayments
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<FuturePayment>>(
                "future_payments"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<FuturePayment>?>(
                "future_payments",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.ImmediateCharge.Validate();
        this.NewPlan.Validate();
        foreach (var item in this.FuturePayments ?? [])
        {
            item.Validate();
        }
    }

    public SubscriptionPreviewChangePlanResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SubscriptionPreviewChangePlanResponse(
        SubscriptionPreviewChangePlanResponse subscriptionPreviewChangePlanResponse
    )
        : base(subscriptionPreviewChangePlanResponse) { }
#pragma warning restore CS8618

    public SubscriptionPreviewChangePlanResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SubscriptionPreviewChangePlanResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SubscriptionPreviewChangePlanResponseFromRaw.FromRawUnchecked"/>
    public static SubscriptionPreviewChangePlanResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SubscriptionPreviewChangePlanResponseFromRaw
    : IFromRawJson<SubscriptionPreviewChangePlanResponse>
{
    /// <inheritdoc/>
    public SubscriptionPreviewChangePlanResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SubscriptionPreviewChangePlanResponse.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<ImmediateCharge, ImmediateChargeFromRaw>))]
public sealed record class ImmediateCharge : JsonModel
{
    /// <summary>
    /// When the plan change will be effective
    /// </summary>
    public required DateTimeOffset EffectiveAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("effective_at");
        }
        init { this._rawData.Set("effective_at", value); }
    }

    public required IReadOnlyList<LineItem> LineItems
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<LineItem>>("line_items");
        }
        init
        {
            this._rawData.Set<ImmutableArray<LineItem>>(
                "line_items",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public required Summary Summary
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<Summary>("summary");
        }
        init { this._rawData.Set("summary", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.EffectiveAt;
        foreach (var item in this.LineItems)
        {
            item.Validate();
        }
        this.Summary.Validate();
    }

    public ImmediateCharge() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ImmediateCharge(ImmediateCharge immediateCharge)
        : base(immediateCharge) { }
#pragma warning restore CS8618

    public ImmediateCharge(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ImmediateCharge(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ImmediateChargeFromRaw.FromRawUnchecked"/>
    public static ImmediateCharge FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ImmediateChargeFromRaw : IFromRawJson<ImmediateCharge>
{
    /// <inheritdoc/>
    public ImmediateCharge FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        ImmediateCharge.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(LineItemConverter))]
public record class LineItem : ModelBase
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

    public string ID
    {
        get { return Match(subscription: (x) => x.ID, addon: (x) => x.ID, meter: (x) => x.ID); }
    }

    public ApiEnum<string, Misc::Currency> Currency
    {
        get
        {
            return Match(
                subscription: (x) => x.Currency,
                addon: (x) => x.Currency,
                meter: (x) => x.Currency
            );
        }
    }

    public double? ProrationFactor
    {
        get
        {
            return Match<double?>(
                subscription: (x) => x.ProrationFactor,
                addon: (x) => x.ProrationFactor,
                meter: (_) => null
            );
        }
    }

    public int? Quantity
    {
        get
        {
            return Match<int?>(
                subscription: (x) => x.Quantity,
                addon: (x) => x.Quantity,
                meter: (_) => null
            );
        }
    }

    public bool TaxInclusive
    {
        get
        {
            return Match(
                subscription: (x) => x.TaxInclusive,
                addon: (x) => x.TaxInclusive,
                meter: (x) => x.TaxInclusive
            );
        }
    }

    public JsonElement Type
    {
        get
        {
            return Match(subscription: (x) => x.Type, addon: (x) => x.Type, meter: (x) => x.Type);
        }
    }

    public int? UnitPrice
    {
        get
        {
            return Match<int?>(
                subscription: (x) => x.UnitPrice,
                addon: (x) => x.UnitPrice,
                meter: (_) => null
            );
        }
    }

    public string? Description
    {
        get
        {
            return Match<string?>(
                subscription: (x) => x.Description,
                addon: (x) => x.Description,
                meter: (x) => x.Description
            );
        }
    }

    public string? Name
    {
        get
        {
            return Match<string?>(
                subscription: (x) => x.Name,
                addon: (x) => x.Name,
                meter: (x) => x.Name
            );
        }
    }

    public int? Tax
    {
        get
        {
            return Match<int?>(
                subscription: (x) => x.Tax,
                addon: (x) => x.Tax,
                meter: (x) => x.Tax
            );
        }
    }

    public double? TaxRate
    {
        get
        {
            return Match<double?>(
                subscription: (x) => x.TaxRate,
                addon: (x) => x.TaxRate,
                meter: (x) => x.TaxRate
            );
        }
    }

    public LineItem(LineItemSubscription value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public LineItem(LineItemAddon value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public LineItem(Meter value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public LineItem(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="LineItemSubscription"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSubscription(out var value)) {
    ///     // `value` is of type `LineItemSubscription`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSubscription([NotNullWhen(true)] out LineItemSubscription? value)
    {
        value = this.Value as LineItemSubscription;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="LineItemAddon"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickAddon(out var value)) {
    ///     // `value` is of type `LineItemAddon`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAddon([NotNullWhen(true)] out LineItemAddon? value)
    {
        value = this.Value as LineItemAddon;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Meter"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickMeter(out var value)) {
    ///     // `value` is of type `Meter`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickMeter([NotNullWhen(true)] out Meter? value)
    {
        value = this.Value as Meter;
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
    ///     (LineItemSubscription value) =&gt; {...},
    ///     (LineItemAddon value) =&gt; {...},
    ///     (Meter value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<LineItemSubscription> subscription,
        Action<LineItemAddon> addon,
        Action<Meter> meter
    )
    {
        switch (this.Value)
        {
            case LineItemSubscription value:
                subscription(value);
                break;
            case LineItemAddon value:
                addon(value);
                break;
            case Meter value:
                meter(value);
                break;
            default:
                throw new DodoPaymentsInvalidDataException(
                    "Data did not match any variant of LineItem"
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
    ///     (LineItemSubscription value) =&gt; {...},
    ///     (LineItemAddon value) =&gt; {...},
    ///     (Meter value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<LineItemSubscription, T> subscription,
        Func<LineItemAddon, T> addon,
        Func<Meter, T> meter
    )
    {
        return this.Value switch
        {
            LineItemSubscription value => subscription(value),
            LineItemAddon value => addon(value),
            Meter value => meter(value),
            _ => throw new DodoPaymentsInvalidDataException(
                "Data did not match any variant of LineItem"
            ),
        };
    }

    public static implicit operator LineItem(LineItemSubscription value) => new(value);

    public static implicit operator LineItem(LineItemAddon value) => new(value);

    public static implicit operator LineItem(Meter value) => new(value);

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
            throw new DodoPaymentsInvalidDataException(
                "Data did not match any variant of LineItem"
            );
        }
        this.Switch(
            (subscription) => subscription.Validate(),
            (addon) => addon.Validate(),
            (meter) => meter.Validate()
        );
    }

    public virtual bool Equals(LineItem? other) =>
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
            LineItemSubscription _ => 0,
            LineItemAddon _ => 1,
            Meter _ => 2,
            _ => -1,
        };
    }
}

sealed class LineItemConverter : JsonConverter<LineItem>
{
    public override LineItem? Read(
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
            case "subscription":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<LineItemSubscription>(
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
            case "addon":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<LineItemAddon>(element, options);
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
            case "meter":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<Meter>(element, options);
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
                return new LineItem(element);
            }
        }
    }

    public override void Write(Utf8JsonWriter writer, LineItem value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(writer, value.Json, options);
    }
}

[JsonConverter(typeof(JsonModelConverter<LineItemSubscription, LineItemSubscriptionFromRaw>))]
public sealed record class LineItemSubscription : JsonModel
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

    public required ApiEnum<string, Misc::Currency> Currency
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, Misc::Currency>>("currency");
        }
        init { this._rawData.Set("currency", value); }
    }

    public required string ProductID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("product_id");
        }
        init { this._rawData.Set("product_id", value); }
    }

    public required double ProrationFactor
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<double>("proration_factor");
        }
        init { this._rawData.Set("proration_factor", value); }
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

    public required bool TaxInclusive
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("tax_inclusive");
        }
        init { this._rawData.Set("tax_inclusive", value); }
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

    public required int UnitPrice
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("unit_price");
        }
        init { this._rawData.Set("unit_price", value); }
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

    public string? Name
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("name");
        }
        init { this._rawData.Set("name", value); }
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

    public double? TaxRate
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<double>("tax_rate");
        }
        init { this._rawData.Set("tax_rate", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        this.Currency.Validate();
        _ = this.ProductID;
        _ = this.ProrationFactor;
        _ = this.Quantity;
        _ = this.TaxInclusive;
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("subscription")))
        {
            throw new DodoPaymentsInvalidDataException("Invalid value given for constant");
        }
        _ = this.UnitPrice;
        _ = this.Description;
        _ = this.Name;
        _ = this.Tax;
        _ = this.TaxRate;
    }

    public LineItemSubscription()
    {
        this.Type = JsonSerializer.SerializeToElement("subscription");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public LineItemSubscription(LineItemSubscription lineItemSubscription)
        : base(lineItemSubscription) { }
#pragma warning restore CS8618

    public LineItemSubscription(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("subscription");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    LineItemSubscription(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="LineItemSubscriptionFromRaw.FromRawUnchecked"/>
    public static LineItemSubscription FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class LineItemSubscriptionFromRaw : IFromRawJson<LineItemSubscription>
{
    /// <inheritdoc/>
    public LineItemSubscription FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => LineItemSubscription.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<LineItemAddon, LineItemAddonFromRaw>))]
public sealed record class LineItemAddon : JsonModel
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

    public required ApiEnum<string, Misc::Currency> Currency
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, Misc::Currency>>("currency");
        }
        init { this._rawData.Set("currency", value); }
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
    /// The pricing model of the addon line.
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

    public required double ProrationFactor
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<double>("proration_factor");
        }
        init { this._rawData.Set("proration_factor", value); }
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
    /// Represents the different categories of taxation applicable to various products
    /// and services.
    /// </summary>
    public required ApiEnum<string, Misc::TaxCategory> TaxCategory
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, Misc::TaxCategory>>(
                "tax_category"
            );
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

    public required double TaxRate
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<double>("tax_rate");
        }
        init { this._rawData.Set("tax_rate", value); }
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

    public required int UnitPrice
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("unit_price");
        }
        init { this._rawData.Set("unit_price", value); }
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
    /// The amount of the line in `currency` minor units, before `proration_factor`.
    /// Like `unit_price`, it includes the tax when `tax_inclusive` is true. `tax`
    /// holds the tax of the line. `unit_price` is rounded, so `unit_price` times
    /// `quantity` can differ from this value.
    /// </summary>
    public int? LineTotal
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("line_total");
        }
        init { this._rawData.Set("line_total", value); }
    }

    /// <summary>
    /// The tiers that set the line price, in the addon currency. Absent for a flat
    /// addon. `unit_price` of a graduated addon is an average.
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
        _ = this.ID;
        this.Currency.Validate();
        _ = this.Name;
        this.PricingModel.Validate();
        _ = this.ProrationFactor;
        _ = this.Quantity;
        this.TaxCategory.Validate();
        _ = this.TaxInclusive;
        _ = this.TaxRate;
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("addon")))
        {
            throw new DodoPaymentsInvalidDataException("Invalid value given for constant");
        }
        _ = this.UnitPrice;
        _ = this.Description;
        _ = this.LineTotal;
        this.PriceBreakdown?.Validate();
        _ = this.Tax;
    }

    public LineItemAddon()
    {
        this.Type = JsonSerializer.SerializeToElement("addon");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public LineItemAddon(LineItemAddon lineItemAddon)
        : base(lineItemAddon) { }
#pragma warning restore CS8618

    public LineItemAddon(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("addon");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    LineItemAddon(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="LineItemAddonFromRaw.FromRawUnchecked"/>
    public static LineItemAddon FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class LineItemAddonFromRaw : IFromRawJson<LineItemAddon>
{
    /// <inheritdoc/>
    public LineItemAddon FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        LineItemAddon.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<Meter, MeterFromRaw>))]
public sealed record class Meter : JsonModel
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

    public required string ChargeableUnits
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("chargeable_units");
        }
        init { this._rawData.Set("chargeable_units", value); }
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

    public required long FreeThreshold
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("free_threshold");
        }
        init { this._rawData.Set("free_threshold", value); }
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

    public required int Subtotal
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("subtotal");
        }
        init { this._rawData.Set("subtotal", value); }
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

    public required double TaxRate
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<double>("tax_rate");
        }
        init { this._rawData.Set("tax_rate", value); }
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

    public required string UnitsConsumed
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("units_consumed");
        }
        init { this._rawData.Set("units_consumed", value); }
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
        _ = this.ID;
        _ = this.ChargeableUnits;
        this.Currency.Validate();
        _ = this.FreeThreshold;
        _ = this.Name;
        _ = this.PricePerUnit;
        _ = this.Subtotal;
        _ = this.TaxInclusive;
        _ = this.TaxRate;
        if (!JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("meter")))
        {
            throw new DodoPaymentsInvalidDataException("Invalid value given for constant");
        }
        _ = this.UnitsConsumed;
        _ = this.Description;
        _ = this.Tax;
    }

    public Meter()
    {
        this.Type = JsonSerializer.SerializeToElement("meter");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Meter(Meter meter)
        : base(meter) { }
#pragma warning restore CS8618

    public Meter(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("meter");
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

[JsonConverter(typeof(JsonModelConverter<Summary, SummaryFromRaw>))]
public sealed record class Summary : JsonModel
{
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
    /// Net credit movement in the smallest unit of `customer_credits_currency` (e.g.
    /// cents). Read `customer_credits_currency` for the currency. It can differ from
    /// `currency`. **Negative** – credits were deducted from the customer's balance
    /// to offset the charge (typical on upgrades). **Positive** – credits were added
    /// to the customer's balance, either from a downgrade proration refund or from
    /// topping-up the wallet to meet a gateway minimum-charge threshold. **Zero**
    /// – no credit movement occurred.
    /// </summary>
    public required long CustomerCredits
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("customer_credits");
        }
        init { this._rawData.Set("customer_credits", value); }
    }

    /// <summary>
    /// This field gives the currency of `customer_credits`. The credit wallet uses
    /// the subscription currency.
    /// </summary>
    public required ApiEnum<string, Misc::Currency> CustomerCreditsCurrency
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, Misc::Currency>>(
                "customer_credits_currency"
            );
        }
        init { this._rawData.Set("customer_credits_currency", value); }
    }

    public required int SettlementAmount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("settlement_amount");
        }
        init { this._rawData.Set("settlement_amount", value); }
    }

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

    public required int TotalAmount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("total_amount");
        }
        init { this._rawData.Set("total_amount", value); }
    }

    public int? SettlementTax
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("settlement_tax");
        }
        init { this._rawData.Set("settlement_tax", value); }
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
        this.Currency.Validate();
        _ = this.CustomerCredits;
        this.CustomerCreditsCurrency.Validate();
        _ = this.SettlementAmount;
        this.SettlementCurrency.Validate();
        _ = this.TotalAmount;
        _ = this.SettlementTax;
        _ = this.Tax;
    }

    public Summary() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Summary(Summary summary)
        : base(summary) { }
#pragma warning restore CS8618

    public Summary(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Summary(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SummaryFromRaw.FromRawUnchecked"/>
    public static Summary FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SummaryFromRaw : IFromRawJson<Summary>
{
    /// <inheritdoc/>
    public Summary FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Summary.FromRawUnchecked(rawData);
}
