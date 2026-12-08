using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;

namespace DodoPayments.Client.Models.Products.Translations;

/// <summary>
/// The translations of a product.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        ProductTranslationsListResponse,
        ProductTranslationsListResponseFromRaw
    >)
)]
public sealed record class ProductTranslationsListResponse : JsonModel
{
    public required IReadOnlyList<ProductTranslation> Items
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<ProductTranslation>>("items");
        }
        init
        {
            this._rawData.Set<ImmutableArray<ProductTranslation>>(
                "items",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.Items)
        {
            item.Validate();
        }
    }

    public ProductTranslationsListResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ProductTranslationsListResponse(
        ProductTranslationsListResponse productTranslationsListResponse
    )
        : base(productTranslationsListResponse) { }
#pragma warning restore CS8618

    public ProductTranslationsListResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ProductTranslationsListResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ProductTranslationsListResponseFromRaw.FromRawUnchecked"/>
    public static ProductTranslationsListResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public ProductTranslationsListResponse(IReadOnlyList<ProductTranslation> items)
        : this()
    {
        this.Items = items;
    }
}

class ProductTranslationsListResponseFromRaw : IFromRawJson<ProductTranslationsListResponse>
{
    /// <inheritdoc/>
    public ProductTranslationsListResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ProductTranslationsListResponse.FromRawUnchecked(rawData);
}
