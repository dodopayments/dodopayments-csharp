using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.Misc;

namespace DodoPayments.Client.Models.Products.Translations;

/// <summary>
/// The translation of a product in one locale.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<ProductTranslation, ProductTranslationFromRaw>))]
public sealed record class ProductTranslation : JsonModel
{
    /// <summary>
    /// The locale of the translation.
    /// </summary>
    public required ApiEnum<string, Locale> Locale
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, Locale>>("locale");
        }
        init { this._rawData.Set("locale", value); }
    }

    /// <summary>
    /// The time of the last change.
    /// </summary>
    public required DateTimeOffset UpdatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("updated_at");
        }
        init { this._rawData.Set("updated_at", value); }
    }

    /// <summary>
    /// The translated description. `null` shows that the description has no translation.
    /// </summary>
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
    /// The translated name. `null` shows that the name has no translation.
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
    /// The translated receipt note. `null` shows that the receipt note has no translation.
    /// </summary>
    public string? ReceiptNote
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("receipt_note");
        }
        init { this._rawData.Set("receipt_note", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Locale.Validate();
        _ = this.UpdatedAt;
        _ = this.Description;
        _ = this.Name;
        _ = this.ReceiptNote;
    }

    public ProductTranslation() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ProductTranslation(ProductTranslation productTranslation)
        : base(productTranslation) { }
#pragma warning restore CS8618

    public ProductTranslation(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ProductTranslation(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ProductTranslationFromRaw.FromRawUnchecked"/>
    public static ProductTranslation FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ProductTranslationFromRaw : IFromRawJson<ProductTranslation>
{
    /// <inheritdoc/>
    public ProductTranslation FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        ProductTranslation.FromRawUnchecked(rawData);
}
