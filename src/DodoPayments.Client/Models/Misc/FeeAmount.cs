using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;

namespace DodoPayments.Client.Models.Misc;

/// <summary>
/// A fee that Dodo takes, net of its reversals.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<FeeAmount, FeeAmountFromRaw>))]
public sealed record class FeeAmount : JsonModel
{
    /// <summary>
    /// The fee in the smallest unit of `currency`, for example cents for USD.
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

    /// <summary>
    /// The currency of the fee.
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

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Amount;
        this.Currency.Validate();
    }

    public FeeAmount() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public FeeAmount(FeeAmount feeAmount)
        : base(feeAmount) { }
#pragma warning restore CS8618

    public FeeAmount(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    FeeAmount(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="FeeAmountFromRaw.FromRawUnchecked"/>
    public static FeeAmount FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class FeeAmountFromRaw : IFromRawJson<FeeAmount>
{
    /// <inheritdoc/>
    public FeeAmount FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        FeeAmount.FromRawUnchecked(rawData);
}
