using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;

namespace DodoPayments.Client.Models.UpsellFunnels;

[JsonConverter(typeof(JsonModelConverter<UpsellReportEdge, UpsellReportEdgeFromRaw>))]
public sealed record class UpsellReportEdge : JsonModel
{
    public required long Count
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("count");
        }
        init { this._rawData.Set("count", value); }
    }

    /// <summary>
    /// `start` or an offer ID.
    /// </summary>
    public required string From
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("from");
        }
        init { this._rawData.Set("from", value); }
    }

    /// <summary>
    /// An offer ID, `ended`, or `open` for an offer with no result at this time.
    /// </summary>
    public required string To
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("to");
        }
        init { this._rawData.Set("to", value); }
    }

    /// <summary>
    /// The result of the offer `from`: `accepted`, `declined`, `timed_out`, `skipped`,
    /// `failed` or `open`. `null` when `from` is `start`.
    /// </summary>
    public string? Outcome
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("outcome");
        }
        init { this._rawData.Set("outcome", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Count;
        _ = this.From;
        _ = this.To;
        _ = this.Outcome;
    }

    public UpsellReportEdge() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public UpsellReportEdge(UpsellReportEdge upsellReportEdge)
        : base(upsellReportEdge) { }
#pragma warning restore CS8618

    public UpsellReportEdge(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    UpsellReportEdge(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="UpsellReportEdgeFromRaw.FromRawUnchecked"/>
    public static UpsellReportEdge FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class UpsellReportEdgeFromRaw : IFromRawJson<UpsellReportEdge>
{
    /// <inheritdoc/>
    public UpsellReportEdge FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        UpsellReportEdge.FromRawUnchecked(rawData);
}
