using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.Misc;

namespace DodoPayments.Client.Models.Addons;

/// <summary>
/// The tiers that set the price of a Volume or Graduated line, with the quantity
/// and the amount of each tier.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<PriceBreakdown, PriceBreakdownFromRaw>))]
public sealed record class PriceBreakdown : JsonModel
{
    /// <summary>
    /// The currency of the tier prices and amounts: the add-on currency.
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
    /// The pricing model of the line. It is `volume` or `graduated`.
    /// </summary>
    public required ApiEnum<string, AddonPricingModel> Model
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, AddonPricingModel>>("model");
        }
        init { this._rawData.Set("model", value); }
    }

    /// <summary>
    /// All the tiers of the add-on when the price was calculated, in the order of `min`.
    /// </summary>
    public required IReadOnlyList<Tier> Tiers
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<Tier>>("tiers");
        }
        init
        {
            this._rawData.Set<ImmutableArray<Tier>>(
                "tiers",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Currency.Validate();
        this.Model.Validate();
        foreach (var item in this.Tiers)
        {
            item.Validate();
        }
    }

    public PriceBreakdown() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public PriceBreakdown(PriceBreakdown priceBreakdown)
        : base(priceBreakdown) { }
#pragma warning restore CS8618

    public PriceBreakdown(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    PriceBreakdown(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="PriceBreakdownFromRaw.FromRawUnchecked"/>
    public static PriceBreakdown FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class PriceBreakdownFromRaw : IFromRawJson<PriceBreakdown>
{
    /// <inheritdoc/>
    public PriceBreakdown FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        PriceBreakdown.FromRawUnchecked(rawData);
}

/// <summary>
/// One tier of a [`PriceBreakdown`].
/// </summary>
[JsonConverter(typeof(JsonModelConverter<Tier, TierFromRaw>))]
public sealed record class Tier : JsonModel
{
    /// <summary>
    /// `quantity` × `unit_price`, before discounts.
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

    public required int Min
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("min");
        }
        init { this._rawData.Set("min", value); }
    }

    /// <summary>
    /// The units of the line in this tier. It is 0 when the quantity does not reach
    /// the tier.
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
    /// The price of one unit in this tier, in the lowest unit of the add-on currency.
    /// </summary>
    public required int UnitPrice
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("unit_price");
        }
        init { this._rawData.Set("unit_price", value); }
    }

    /// <summary>
    /// Null for the last tier.
    /// </summary>
    public int? Max
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("max");
        }
        init { this._rawData.Set("max", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Amount;
        _ = this.Min;
        _ = this.Quantity;
        _ = this.UnitPrice;
        _ = this.Max;
    }

    public Tier() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Tier(Tier tier)
        : base(tier) { }
#pragma warning restore CS8618

    public Tier(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Tier(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TierFromRaw.FromRawUnchecked"/>
    public static Tier FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TierFromRaw : IFromRawJson<Tier>
{
    /// <inheritdoc/>
    public Tier FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Tier.FromRawUnchecked(rawData);
}
