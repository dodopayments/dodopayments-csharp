using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.Discounts;

namespace DodoPayments.Client.Models.CheckoutSessions;

/// <summary>
/// One code that changed a line, for the quote.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<AppliedDiscount, AppliedDiscountFromRaw>))]
public sealed record class AppliedDiscount : JsonModel
{
    /// <summary>
    /// The amount of the code: basis points for `percentage`, subunits for `flat`.
    /// </summary>
    public required int Amount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("amount");
        }
        init { this._rawData.Set("amount", value); }
    }

    /// <summary>
    /// The deduction of this code on this line, in the response currency. The quote
    /// rounds each deduction alone. After a currency conversion or an adaptive fee,
    /// the sum can differ from the line discount by the rounding of the unit prices.
    /// </summary>
    public required long AmountSaved
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("amount_saved");
        }
        init { this._rawData.Set("amount_saved", value); }
    }

    public required string Code
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("code");
        }
        init { this._rawData.Set("code", value); }
    }

    public required string DiscountID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("discount_id");
        }
        init { this._rawData.Set("discount_id", value); }
    }

    /// <summary>
    /// `percentage` or `flat`.
    /// </summary>
    public required ApiEnum<string, DiscountType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, DiscountType>>("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// The number of cycles of the code. `None` applies to each renewal.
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
        _ = this.AmountSaved;
        _ = this.Code;
        _ = this.DiscountID;
        this.Type.Validate();
        _ = this.Cycles;
    }

    public AppliedDiscount() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public AppliedDiscount(AppliedDiscount appliedDiscount)
        : base(appliedDiscount) { }
#pragma warning restore CS8618

    public AppliedDiscount(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    AppliedDiscount(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="AppliedDiscountFromRaw.FromRawUnchecked"/>
    public static AppliedDiscount FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class AppliedDiscountFromRaw : IFromRawJson<AppliedDiscount>
{
    /// <inheritdoc/>
    public AppliedDiscount FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        AppliedDiscount.FromRawUnchecked(rawData);
}
