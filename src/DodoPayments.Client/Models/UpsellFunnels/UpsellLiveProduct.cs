using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;

namespace DodoPayments.Client.Models.UpsellFunnels;

[JsonConverter(typeof(JsonModelConverter<UpsellLiveProduct, UpsellLiveProductFromRaw>))]
public sealed record class UpsellLiveProduct : JsonModel
{
    public required string FunnelID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("funnel_id");
        }
        init { this._rawData.Set("funnel_id", value); }
    }

    public required string FunnelName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("funnel_name");
        }
        init { this._rawData.Set("funnel_name", value); }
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

    /// <summary>
    /// The trigger collection, when the funnel holds the product through a collection.
    /// </summary>
    public string? CollectionID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("collection_id");
        }
        init { this._rawData.Set("collection_id", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.FunnelID;
        _ = this.FunnelName;
        _ = this.ProductID;
        _ = this.CollectionID;
    }

    public UpsellLiveProduct() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public UpsellLiveProduct(UpsellLiveProduct upsellLiveProduct)
        : base(upsellLiveProduct) { }
#pragma warning restore CS8618

    public UpsellLiveProduct(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    UpsellLiveProduct(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="UpsellLiveProductFromRaw.FromRawUnchecked"/>
    public static UpsellLiveProduct FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class UpsellLiveProductFromRaw : IFromRawJson<UpsellLiveProduct>
{
    /// <inheritdoc/>
    public UpsellLiveProduct FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        UpsellLiveProduct.FromRawUnchecked(rawData);
}
