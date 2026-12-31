using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;

namespace DodoPayments.Client.Models.UpsellFunnels;

/// <summary>
/// `triggers` and `offer_count` come from the live version, or from the draft of
/// a funnel that is not live.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<UpsellFunnelListItem, UpsellFunnelListItemFromRaw>))]
public sealed record class UpsellFunnelListItem : JsonModel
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

    public required DateTimeOffset CreatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("created_at");
        }
        init { this._rawData.Set("created_at", value); }
    }

    /// <summary>
    /// For a live funnel, `true` means that it has changes to publish. Always `true`
    /// for a funnel that is not live.
    /// </summary>
    public required bool HasDraft
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("has_draft");
        }
        init { this._rawData.Set("has_draft", value); }
    }

    public required string Name
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("name");
        }
        init { this._rawData.Set("name", value); }
    }

    public required long OfferCount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("offer_count");
        }
        init { this._rawData.Set("offer_count", value); }
    }

    /// <summary>
    /// The status of an upsell funnel. Only a live funnel shows offers.
    /// </summary>
    public required ApiEnum<string, UpsellFunnelStatus> Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, UpsellFunnelStatus>>("status");
        }
        init { this._rawData.Set("status", value); }
    }

    public required IReadOnlyList<UpsellTriggerSummary> Triggers
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<UpsellTriggerSummary>>("triggers");
        }
        init
        {
            this._rawData.Set<ImmutableArray<UpsellTriggerSummary>>(
                "triggers",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public required DateTimeOffset UpdatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("updated_at");
        }
        init { this._rawData.Set("updated_at", value); }
    }

    public string? LiveVersionID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("live_version_id");
        }
        init { this._rawData.Set("live_version_id", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.CreatedAt;
        _ = this.HasDraft;
        _ = this.Name;
        _ = this.OfferCount;
        this.Status.Validate();
        foreach (var item in this.Triggers)
        {
            item.Validate();
        }
        _ = this.UpdatedAt;
        _ = this.LiveVersionID;
    }

    public UpsellFunnelListItem() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public UpsellFunnelListItem(UpsellFunnelListItem upsellFunnelListItem)
        : base(upsellFunnelListItem) { }
#pragma warning restore CS8618

    public UpsellFunnelListItem(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    UpsellFunnelListItem(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="UpsellFunnelListItemFromRaw.FromRawUnchecked"/>
    public static UpsellFunnelListItem FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class UpsellFunnelListItemFromRaw : IFromRawJson<UpsellFunnelListItem>
{
    /// <inheritdoc/>
    public UpsellFunnelListItem FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => UpsellFunnelListItem.FromRawUnchecked(rawData);
}
