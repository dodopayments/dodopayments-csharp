using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;

namespace DodoPayments.Client.Models.UpsellFunnels;

/// <summary>
/// The succeeded payments of an offer in one currency. A refund does not decrease
/// the amount.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<UpsellReportRevenue, UpsellReportRevenueFromRaw>))]
public sealed record class UpsellReportRevenue : JsonModel
{
    /// <summary>
    /// In the smallest unit of the currency.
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

    public required string Currency
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("currency");
        }
        init { this._rawData.Set("currency", value); }
    }

    public required long Payments
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("payments");
        }
        init { this._rawData.Set("payments", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Amount;
        _ = this.Currency;
        _ = this.Payments;
    }

    public UpsellReportRevenue() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public UpsellReportRevenue(UpsellReportRevenue upsellReportRevenue)
        : base(upsellReportRevenue) { }
#pragma warning restore CS8618

    public UpsellReportRevenue(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    UpsellReportRevenue(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="UpsellReportRevenueFromRaw.FromRawUnchecked"/>
    public static UpsellReportRevenue FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class UpsellReportRevenueFromRaw : IFromRawJson<UpsellReportRevenue>
{
    /// <inheritdoc/>
    public UpsellReportRevenue FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        UpsellReportRevenue.FromRawUnchecked(rawData);
}
