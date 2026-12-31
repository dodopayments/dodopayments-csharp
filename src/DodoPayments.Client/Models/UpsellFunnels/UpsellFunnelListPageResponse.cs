using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;

namespace DodoPayments.Client.Models.UpsellFunnels;

[JsonConverter(
    typeof(JsonModelConverter<UpsellFunnelListPageResponse, UpsellFunnelListPageResponseFromRaw>)
)]
public sealed record class UpsellFunnelListPageResponse : JsonModel
{
    public required IReadOnlyList<UpsellFunnelListItem> Items
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<UpsellFunnelListItem>>("items");
        }
        init
        {
            this._rawData.Set<ImmutableArray<UpsellFunnelListItem>>(
                "items",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.Items)
        {
            item.Validate();
        }
    }

    public UpsellFunnelListPageResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public UpsellFunnelListPageResponse(UpsellFunnelListPageResponse upsellFunnelListPageResponse)
        : base(upsellFunnelListPageResponse) { }
#pragma warning restore CS8618

    public UpsellFunnelListPageResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    UpsellFunnelListPageResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="UpsellFunnelListPageResponseFromRaw.FromRawUnchecked"/>
    public static UpsellFunnelListPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public UpsellFunnelListPageResponse(IReadOnlyList<UpsellFunnelListItem> items)
        : this()
    {
        this.Items = items;
    }
}

class UpsellFunnelListPageResponseFromRaw : IFromRawJson<UpsellFunnelListPageResponse>
{
    /// <inheritdoc/>
    public UpsellFunnelListPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => UpsellFunnelListPageResponse.FromRawUnchecked(rawData);
}
