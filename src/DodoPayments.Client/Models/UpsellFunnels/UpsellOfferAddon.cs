using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;

namespace DodoPayments.Client.Models.UpsellFunnels;

/// <summary>
/// An add-on that the customer can add to the offer product.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<UpsellOfferAddon, UpsellOfferAddonFromRaw>))]
public sealed record class UpsellOfferAddon : JsonModel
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

    /// <summary>
    /// The quantity that the offer shows first.
    /// </summary>
    public required int DefaultQuantity
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("default_quantity");
        }
        init { this._rawData.Set("default_quantity", value); }
    }

    public required int MaxQuantity
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("max_quantity");
        }
        init { this._rawData.Set("max_quantity", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.AddonID;
        _ = this.DefaultQuantity;
        _ = this.MaxQuantity;
    }

    public UpsellOfferAddon() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public UpsellOfferAddon(UpsellOfferAddon upsellOfferAddon)
        : base(upsellOfferAddon) { }
#pragma warning restore CS8618

    public UpsellOfferAddon(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    UpsellOfferAddon(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="UpsellOfferAddonFromRaw.FromRawUnchecked"/>
    public static UpsellOfferAddon FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class UpsellOfferAddonFromRaw : IFromRawJson<UpsellOfferAddon>
{
    /// <inheritdoc/>
    public UpsellOfferAddon FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        UpsellOfferAddon.FromRawUnchecked(rawData);
}
