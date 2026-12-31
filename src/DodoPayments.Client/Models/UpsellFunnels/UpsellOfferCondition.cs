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

namespace DodoPayments.Client.Models.UpsellFunnels;

/// <summary>
/// A customer who does not match the condition skips the offer.
/// </summary>
[JsonConverter(typeof(UpsellOfferConditionConverter))]
public record class UpsellOfferCondition : ModelBase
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

    public JsonElement Kind
    {
        get
        {
            return Match(
                oneClickAvailable: (x) => x.Kind,
                countryIn: (x) => x.Kind,
                productBoughtIn: (x) => x.Kind
            );
        }
    }

    public UpsellOfferCondition(OneClickAvailable value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UpsellOfferCondition(CountryIn value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UpsellOfferCondition(ProductBoughtIn value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UpsellOfferCondition(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="OneClickAvailable"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickOneClickAvailable(out var value)) {
    ///     // `value` is of type `OneClickAvailable`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickOneClickAvailable([NotNullWhen(true)] out OneClickAvailable? value)
    {
        value = this.Value as OneClickAvailable;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CountryIn"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCountryIn(out var value)) {
    ///     // `value` is of type `CountryIn`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCountryIn([NotNullWhen(true)] out CountryIn? value)
    {
        value = this.Value as CountryIn;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ProductBoughtIn"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickProductBoughtIn(out var value)) {
    ///     // `value` is of type `ProductBoughtIn`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickProductBoughtIn([NotNullWhen(true)] out ProductBoughtIn? value)
    {
        value = this.Value as ProductBoughtIn;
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
    ///     (OneClickAvailable value) =&gt; {...},
    ///     (CountryIn value) =&gt; {...},
    ///     (ProductBoughtIn value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<OneClickAvailable> oneClickAvailable,
        Action<CountryIn> countryIn,
        Action<ProductBoughtIn> productBoughtIn
    )
    {
        switch (this.Value)
        {
            case OneClickAvailable value:
                oneClickAvailable(value);
                break;
            case CountryIn value:
                countryIn(value);
                break;
            case ProductBoughtIn value:
                productBoughtIn(value);
                break;
            default:
                throw new DodoPaymentsInvalidDataException(
                    "Data did not match any variant of UpsellOfferCondition"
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
    ///     (OneClickAvailable value) =&gt; {...},
    ///     (CountryIn value) =&gt; {...},
    ///     (ProductBoughtIn value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<OneClickAvailable, T> oneClickAvailable,
        Func<CountryIn, T> countryIn,
        Func<ProductBoughtIn, T> productBoughtIn
    )
    {
        return this.Value switch
        {
            OneClickAvailable value => oneClickAvailable(value),
            CountryIn value => countryIn(value),
            ProductBoughtIn value => productBoughtIn(value),
            _ => throw new DodoPaymentsInvalidDataException(
                "Data did not match any variant of UpsellOfferCondition"
            ),
        };
    }

    public static implicit operator UpsellOfferCondition(OneClickAvailable value) => new(value);

    public static implicit operator UpsellOfferCondition(CountryIn value) => new(value);

    public static implicit operator UpsellOfferCondition(ProductBoughtIn value) => new(value);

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
                "Data did not match any variant of UpsellOfferCondition"
            );
        }
        this.Switch(
            (oneClickAvailable) => oneClickAvailable.Validate(),
            (countryIn) => countryIn.Validate(),
            (productBoughtIn) => productBoughtIn.Validate()
        );
    }

    public virtual bool Equals(UpsellOfferCondition? other) =>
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
            OneClickAvailable _ => 0,
            CountryIn _ => 1,
            ProductBoughtIn _ => 2,
            _ => -1,
        };
    }
}

sealed class UpsellOfferConditionConverter : JsonConverter<UpsellOfferCondition>
{
    public override UpsellOfferCondition? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        string? kind;
        try
        {
            kind = element.GetProperty("kind").GetString();
        }
        catch
        {
            kind = null;
        }

        switch (kind)
        {
            case "one_click_available":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<OneClickAvailable>(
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
            case "country_in":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<CountryIn>(element, options);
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
            case "product_bought_in":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<ProductBoughtIn>(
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
                return new UpsellOfferCondition(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        UpsellOfferCondition value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value.Json, options);
    }
}

/// <summary>
/// The customer can pay for the offer with one click.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<OneClickAvailable, OneClickAvailableFromRaw>))]
public sealed record class OneClickAvailable : JsonModel
{
    public JsonElement Kind
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("kind");
        }
        init { this._rawData.Set("kind", value); }
    }

    /// <summary>
    /// The customer can pay for the offer with one click.
    /// </summary>
    public required JsonElement Params
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("params");
        }
        init { this._rawData.Set("params", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        if (
            !JsonElement.DeepEquals(
                this.Kind,
                JsonSerializer.SerializeToElement("one_click_available")
            )
        )
        {
            throw new DodoPaymentsInvalidDataException("Invalid value given for constant");
        }
        _ = this.Params;
    }

    public OneClickAvailable()
    {
        this.Kind = JsonSerializer.SerializeToElement("one_click_available");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public OneClickAvailable(OneClickAvailable oneClickAvailable)
        : base(oneClickAvailable) { }
#pragma warning restore CS8618

    public OneClickAvailable(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Kind = JsonSerializer.SerializeToElement("one_click_available");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    OneClickAvailable(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="OneClickAvailableFromRaw.FromRawUnchecked"/>
    public static OneClickAvailable FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public OneClickAvailable(JsonElement params_)
        : this()
    {
        this.Params = params_;
    }
}

class OneClickAvailableFromRaw : IFromRawJson<OneClickAvailable>
{
    /// <inheritdoc/>
    public OneClickAvailable FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        OneClickAvailable.FromRawUnchecked(rawData);
}

/// <summary>
/// The billing country of the first payment is one of `countries`.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<CountryIn, CountryInFromRaw>))]
public sealed record class CountryIn : JsonModel
{
    public JsonElement Kind
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("kind");
        }
        init { this._rawData.Set("kind", value); }
    }

    /// <summary>
    /// The billing country of the first payment is one of `countries`.
    /// </summary>
    public required Params Params
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<Params>("params");
        }
        init { this._rawData.Set("params", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        if (!JsonElement.DeepEquals(this.Kind, JsonSerializer.SerializeToElement("country_in")))
        {
            throw new DodoPaymentsInvalidDataException("Invalid value given for constant");
        }
        this.Params.Validate();
    }

    public CountryIn()
    {
        this.Kind = JsonSerializer.SerializeToElement("country_in");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CountryIn(CountryIn countryIn)
        : base(countryIn) { }
#pragma warning restore CS8618

    public CountryIn(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Kind = JsonSerializer.SerializeToElement("country_in");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CountryIn(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CountryInFromRaw.FromRawUnchecked"/>
    public static CountryIn FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public CountryIn(Params params_)
        : this()
    {
        this.Params = params_;
    }
}

class CountryInFromRaw : IFromRawJson<CountryIn>
{
    /// <inheritdoc/>
    public CountryIn FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        CountryIn.FromRawUnchecked(rawData);
}

/// <summary>
/// The billing country of the first payment is one of `countries`.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<Params, ParamsFromRaw>))]
public sealed record class Params : JsonModel
{
    public required IReadOnlyList<ApiEnum<string, CountryCode>> Countries
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<ApiEnum<string, CountryCode>>>(
                "countries"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<ApiEnum<string, CountryCode>>>(
                "countries",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.Countries)
        {
            item.Validate();
        }
    }

    public Params() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Params(Params params_)
        : base(params_) { }
#pragma warning restore CS8618

    public Params(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Params(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ParamsFromRaw.FromRawUnchecked"/>
    public static Params FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public Params(IReadOnlyList<ApiEnum<string, CountryCode>> countries)
        : this()
    {
        this.Countries = countries;
    }
}

class ParamsFromRaw : IFromRawJson<Params>
{
    /// <inheritdoc/>
    public Params FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Params.FromRawUnchecked(rawData);
}

/// <summary>
/// The first payment has one of `product_ids`. The funnel trigger must be a collection.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<ProductBoughtIn, ProductBoughtInFromRaw>))]
public sealed record class ProductBoughtIn : JsonModel
{
    public JsonElement Kind
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("kind");
        }
        init { this._rawData.Set("kind", value); }
    }

    /// <summary>
    /// The first payment has one of `product_ids`. The funnel trigger must be a collection.
    /// </summary>
    public required ProductBoughtInParams Params
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ProductBoughtInParams>("params");
        }
        init { this._rawData.Set("params", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        if (
            !JsonElement.DeepEquals(
                this.Kind,
                JsonSerializer.SerializeToElement("product_bought_in")
            )
        )
        {
            throw new DodoPaymentsInvalidDataException("Invalid value given for constant");
        }
        this.Params.Validate();
    }

    public ProductBoughtIn()
    {
        this.Kind = JsonSerializer.SerializeToElement("product_bought_in");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ProductBoughtIn(ProductBoughtIn productBoughtIn)
        : base(productBoughtIn) { }
#pragma warning restore CS8618

    public ProductBoughtIn(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Kind = JsonSerializer.SerializeToElement("product_bought_in");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ProductBoughtIn(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ProductBoughtInFromRaw.FromRawUnchecked"/>
    public static ProductBoughtIn FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public ProductBoughtIn(ProductBoughtInParams params_)
        : this()
    {
        this.Params = params_;
    }
}

class ProductBoughtInFromRaw : IFromRawJson<ProductBoughtIn>
{
    /// <inheritdoc/>
    public ProductBoughtIn FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        ProductBoughtIn.FromRawUnchecked(rawData);
}

/// <summary>
/// The first payment has one of `product_ids`. The funnel trigger must be a collection.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<ProductBoughtInParams, ProductBoughtInParamsFromRaw>))]
public sealed record class ProductBoughtInParams : JsonModel
{
    public required IReadOnlyList<string> ProductIds
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<string>>("product_ids");
        }
        init
        {
            this._rawData.Set<ImmutableArray<string>>(
                "product_ids",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ProductIds;
    }

    public ProductBoughtInParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ProductBoughtInParams(ProductBoughtInParams productBoughtInParams)
        : base(productBoughtInParams) { }
#pragma warning restore CS8618

    public ProductBoughtInParams(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ProductBoughtInParams(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ProductBoughtInParamsFromRaw.FromRawUnchecked"/>
    public static ProductBoughtInParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public ProductBoughtInParams(IReadOnlyList<string> productIds)
        : this()
    {
        this.ProductIds = productIds;
    }
}

class ProductBoughtInParamsFromRaw : IFromRawJson<ProductBoughtInParams>
{
    /// <inheritdoc/>
    public ProductBoughtInParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ProductBoughtInParams.FromRawUnchecked(rawData);
}
