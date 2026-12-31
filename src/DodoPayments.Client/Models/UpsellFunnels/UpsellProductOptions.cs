using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;

namespace DodoPayments.Client.Models.UpsellFunnels;

/// <summary>
/// The facts that a product picker shows. Publish makes the decision.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<UpsellProductOptions, UpsellProductOptionsFromRaw>))]
public sealed record class UpsellProductOptions : JsonModel
{
    /// <summary>
    /// Each active collection that is a live trigger, or that has a product with
    /// a live trigger. A collection has one row for each funnel.
    /// </summary>
    public required IReadOnlyList<UpsellLiveCollection> LiveCollections
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<UpsellLiveCollection>>(
                "live_collections"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<UpsellLiveCollection>>(
                "live_collections",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Each product that a live funnel holds.
    /// </summary>
    public required IReadOnlyList<UpsellLiveProduct> LiveProducts
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<UpsellLiveProduct>>(
                "live_products"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<UpsellLiveProduct>>(
                "live_products",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The products that can be an upgrade of `upgrade_from`. Empty without `upgrade_from`.
    /// </summary>
    public required IReadOnlyList<UpsellUpgradeProduct> UpgradeProducts
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<UpsellUpgradeProduct>>(
                "upgrade_products"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<UpsellUpgradeProduct>>(
                "upgrade_products",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.LiveCollections)
        {
            item.Validate();
        }
        foreach (var item in this.LiveProducts)
        {
            item.Validate();
        }
        foreach (var item in this.UpgradeProducts)
        {
            item.Validate();
        }
    }

    public UpsellProductOptions() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public UpsellProductOptions(UpsellProductOptions upsellProductOptions)
        : base(upsellProductOptions) { }
#pragma warning restore CS8618

    public UpsellProductOptions(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    UpsellProductOptions(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="UpsellProductOptionsFromRaw.FromRawUnchecked"/>
    public static UpsellProductOptions FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class UpsellProductOptionsFromRaw : IFromRawJson<UpsellProductOptions>
{
    /// <inheritdoc/>
    public UpsellProductOptions FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => UpsellProductOptions.FromRawUnchecked(rawData);
}
