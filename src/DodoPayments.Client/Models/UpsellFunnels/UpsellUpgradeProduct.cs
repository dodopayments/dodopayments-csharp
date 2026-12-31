using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;

namespace DodoPayments.Client.Models.UpsellFunnels;

[JsonConverter(typeof(JsonModelConverter<UpsellUpgradeProduct, UpsellUpgradeProductFromRaw>))]
public sealed record class UpsellUpgradeProduct : JsonModel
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

    public string? Name
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("name");
        }
        init { this._rawData.Set("name", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ProductID;
        _ = this.Name;
    }

    public UpsellUpgradeProduct() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public UpsellUpgradeProduct(UpsellUpgradeProduct upsellUpgradeProduct)
        : base(upsellUpgradeProduct) { }
#pragma warning restore CS8618

    public UpsellUpgradeProduct(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    UpsellUpgradeProduct(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="UpsellUpgradeProductFromRaw.FromRawUnchecked"/>
    public static UpsellUpgradeProduct FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public UpsellUpgradeProduct(string productID)
        : this()
    {
        this.ProductID = productID;
    }
}

class UpsellUpgradeProductFromRaw : IFromRawJson<UpsellUpgradeProduct>
{
    /// <inheritdoc/>
    public UpsellUpgradeProduct FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => UpsellUpgradeProduct.FromRawUnchecked(rawData);
}
