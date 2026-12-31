using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;

namespace DodoPayments.Client.Models.UpsellFunnels;

/// <summary>
/// The full draft of a funnel. It replaces the stored draft.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<UpsellFunnelDraft, UpsellFunnelDraftFromRaw>))]
public sealed record class UpsellFunnelDraft : JsonModel
{
    public required IReadOnlyList<UpsellDraftOffer> Offers
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<UpsellDraftOffer>>("offers");
        }
        init
        {
            this._rawData.Set<ImmutableArray<UpsellDraftOffer>>(
                "offers",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// One or more products, or exactly one collection.
    /// </summary>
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

    /// <summary>
    /// The key of the first offer. Necessary when the draft has offers.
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

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.Offers)
        {
            item.Validate();
        }
        foreach (var item in this.Triggers)
        {
            item.Validate();
        }
        _ = this.FirstOffer;
    }

    public UpsellFunnelDraft() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public UpsellFunnelDraft(UpsellFunnelDraft upsellFunnelDraft)
        : base(upsellFunnelDraft) { }
#pragma warning restore CS8618

    public UpsellFunnelDraft(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    UpsellFunnelDraft(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="UpsellFunnelDraftFromRaw.FromRawUnchecked"/>
    public static UpsellFunnelDraft FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class UpsellFunnelDraftFromRaw : IFromRawJson<UpsellFunnelDraft>
{
    /// <inheritdoc/>
    public UpsellFunnelDraft FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        UpsellFunnelDraft.FromRawUnchecked(rawData);
}
