using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;

namespace DodoPayments.Client.Models.Addons;

/// <summary>
/// One tier of a Volume or Graduated add-on.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<AddonPriceTier, AddonPriceTierFromRaw>))]
public sealed record class AddonPriceTier : JsonModel
{
    /// <summary>
    /// The first quantity of the tier. The first tier starts at 1.
    /// </summary>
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
    /// The price of one unit in this tier, in the lowest unit of the add-on currency.
    /// It must be 0 or more.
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
    /// The last quantity of the tier. Only the last tier has null, and it must have null.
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
        _ = this.Min;
        _ = this.UnitPrice;
        _ = this.Max;
    }

    public AddonPriceTier() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public AddonPriceTier(AddonPriceTier addonPriceTier)
        : base(addonPriceTier) { }
#pragma warning restore CS8618

    public AddonPriceTier(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    AddonPriceTier(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="AddonPriceTierFromRaw.FromRawUnchecked"/>
    public static AddonPriceTier FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class AddonPriceTierFromRaw : IFromRawJson<AddonPriceTier>
{
    /// <inheritdoc/>
    public AddonPriceTier FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        AddonPriceTier.FromRawUnchecked(rawData);
}
