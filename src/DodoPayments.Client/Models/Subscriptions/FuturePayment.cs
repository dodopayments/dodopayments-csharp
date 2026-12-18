using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;

namespace DodoPayments.Client.Models.Subscriptions;

/// <summary>
/// One block of renewals at the same amount. A new block starts each time a code ends.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<FuturePayment, FuturePaymentFromRaw>))]
public sealed record class FuturePayment : JsonModel
{
    /// <summary>
    /// The amount of each renewal, including tax, in the response currency. A block
    /// after a code ends is an estimate: that renewal can round the price again,
    /// for example to a charm price.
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
    /// The date of the first renewal of the block.
    /// </summary>
    public required string StartsAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("starts_at");
        }
        init { this._rawData.Set("starts_at", value); }
    }

    /// <summary>
    /// The tax in `amount`. It is an estimate when `amount` is an estimate.
    /// </summary>
    public required long Tax
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("tax");
        }
        init { this._rawData.Set("tax", value); }
    }

    /// <summary>
    /// The number of renewals at this amount. `None` has no end.
    /// </summary>
    public int? Cycles
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("cycles");
        }
        init { this._rawData.Set("cycles", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Amount;
        _ = this.StartsAt;
        _ = this.Tax;
        _ = this.Cycles;
    }

    public FuturePayment() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public FuturePayment(FuturePayment futurePayment)
        : base(futurePayment) { }
#pragma warning restore CS8618

    public FuturePayment(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    FuturePayment(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="FuturePaymentFromRaw.FromRawUnchecked"/>
    public static FuturePayment FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class FuturePaymentFromRaw : IFromRawJson<FuturePayment>
{
    /// <inheritdoc/>
    public FuturePayment FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        FuturePayment.FromRawUnchecked(rawData);
}
