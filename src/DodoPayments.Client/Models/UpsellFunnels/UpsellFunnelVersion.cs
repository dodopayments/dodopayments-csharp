using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;

namespace DodoPayments.Client.Models.UpsellFunnels;

[JsonConverter(typeof(JsonModelConverter<UpsellFunnelVersion, UpsellFunnelVersionFromRaw>))]
public sealed record class UpsellFunnelVersion : JsonModel
{
    public required string ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("id");
        }
        init { this._rawData.Set("id", value); }
    }

    public required IReadOnlyList<UpsellOffer> Offers
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<UpsellOffer>>("offers");
        }
        init
        {
            this._rawData.Set<ImmutableArray<UpsellOffer>>(
                "offers",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public required IReadOnlyList<UpsellFunnelTrigger> Triggers
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<UpsellFunnelTrigger>>("triggers");
        }
        init
        {
            this._rawData.Set<ImmutableArray<UpsellFunnelTrigger>>(
                "triggers",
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

    /// <summary>
    /// The ID of the first offer.
    /// </summary>
    public string? FirstOffer
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("first_offer");
        }
        init { this._rawData.Set("first_offer", value); }
    }

    /// <summary>
    /// `null` for a draft.
    /// </summary>
    public DateTimeOffset? PublishedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("published_at");
        }
        init { this._rawData.Set("published_at", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        foreach (var item in this.Offers)
        {
            item.Validate();
        }
        foreach (var item in this.Triggers)
        {
            item.Validate();
        }
        _ = this.VersionNo;
        _ = this.FirstOffer;
        _ = this.PublishedAt;
    }

    public UpsellFunnelVersion() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public UpsellFunnelVersion(UpsellFunnelVersion upsellFunnelVersion)
        : base(upsellFunnelVersion) { }
#pragma warning restore CS8618

    public UpsellFunnelVersion(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    UpsellFunnelVersion(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="UpsellFunnelVersionFromRaw.FromRawUnchecked"/>
    public static UpsellFunnelVersion FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class UpsellFunnelVersionFromRaw : IFromRawJson<UpsellFunnelVersion>
{
    /// <inheritdoc/>
    public UpsellFunnelVersion FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        UpsellFunnelVersion.FromRawUnchecked(rawData);
}
