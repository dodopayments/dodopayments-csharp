using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;

namespace DodoPayments.Client.Models.CheckoutSessions;

/// <summary>
/// The lines that one code of the cart covers.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<DiscountCoverage, DiscountCoverageFromRaw>))]
public sealed record class DiscountCoverage : JsonModel
{
    public required string Code
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("code");
        }
        init { this._rawData.Set("code", value); }
    }

    /// <summary>
    /// Whether a code covers all the lines of its scope.
    /// </summary>
    public required ApiEnum<string, Covers> Covers
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, Covers>>("covers");
        }
        init { this._rawData.Set("covers", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Code;
        this.Covers.Validate();
    }

    public DiscountCoverage() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public DiscountCoverage(DiscountCoverage discountCoverage)
        : base(discountCoverage) { }
#pragma warning restore CS8618

    public DiscountCoverage(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    DiscountCoverage(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="DiscountCoverageFromRaw.FromRawUnchecked"/>
    public static DiscountCoverage FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class DiscountCoverageFromRaw : IFromRawJson<DiscountCoverage>
{
    /// <inheritdoc/>
    public DiscountCoverage FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        DiscountCoverage.FromRawUnchecked(rawData);
}

/// <summary>
/// Whether a code covers all the lines of its scope.
/// </summary>
[JsonConverter(typeof(CoversConverter))]
public enum Covers
{
    All,
    Some,
}

sealed class CoversConverter : JsonConverter<Covers>
{
    public override Covers Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "all" => Covers.All,
            "some" => Covers.Some,
            _ => (Covers)(-1),
        };
    }

    public override void Write(Utf8JsonWriter writer, Covers value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                Covers.All => "all",
                Covers.Some => "some",
                _ => throw new DodoPaymentsInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
