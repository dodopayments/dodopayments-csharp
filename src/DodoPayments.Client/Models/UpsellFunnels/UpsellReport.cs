using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;

namespace DodoPayments.Client.Models.UpsellFunnels;

/// <summary>
/// The result of one version of a funnel.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<UpsellReport, UpsellReportFromRaw>))]
public sealed record class UpsellReport : JsonModel
{
    /// <summary>
    /// The paths of the customers. An edge with no customer is not in the list.
    /// </summary>
    public required IReadOnlyList<UpsellReportEdge> Edges
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<UpsellReportEdge>>("edges");
        }
        init
        {
            this._rawData.Set<ImmutableArray<UpsellReportEdge>>(
                "edges",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// How many journeys started in the date range.
    /// </summary>
    public required long Journeys
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("journeys");
        }
        init { this._rawData.Set("journeys", value); }
    }

    /// <summary>
    /// Each offer of the version, the first offer first.
    /// </summary>
    public required IReadOnlyList<UpsellReportOffer> Offers
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<UpsellReportOffer>>("offers");
        }
        init
        {
            this._rawData.Set<ImmutableArray<UpsellReportOffer>>(
                "offers",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public required int VersionNo
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("version_no");
        }
        init { this._rawData.Set("version_no", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.Edges)
        {
            item.Validate();
        }
        _ = this.Journeys;
        foreach (var item in this.Offers)
        {
            item.Validate();
        }
        _ = this.VersionNo;
    }

    public UpsellReport() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public UpsellReport(UpsellReport upsellReport)
        : base(upsellReport) { }
#pragma warning restore CS8618

    public UpsellReport(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    UpsellReport(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="UpsellReportFromRaw.FromRawUnchecked"/>
    public static UpsellReport FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class UpsellReportFromRaw : IFromRawJson<UpsellReport>
{
    /// <inheritdoc/>
    public UpsellReport FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        UpsellReport.FromRawUnchecked(rawData);
}
