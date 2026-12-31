using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;

namespace DodoPayments.Client.Models.UpsellFunnels;

[JsonConverter(typeof(JsonModelConverter<UpsellLiveCollection, UpsellLiveCollectionFromRaw>))]
public sealed record class UpsellLiveCollection : JsonModel
{
    public required string CollectionID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("collection_id");
        }
        init { this._rawData.Set("collection_id", value); }
    }

    public required string FunnelID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("funnel_id");
        }
        init { this._rawData.Set("funnel_id", value); }
    }

    public required string FunnelName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("funnel_name");
        }
        init { this._rawData.Set("funnel_name", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.CollectionID;
        _ = this.FunnelID;
        _ = this.FunnelName;
    }

    public UpsellLiveCollection() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public UpsellLiveCollection(UpsellLiveCollection upsellLiveCollection)
        : base(upsellLiveCollection) { }
#pragma warning restore CS8618

    public UpsellLiveCollection(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    UpsellLiveCollection(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="UpsellLiveCollectionFromRaw.FromRawUnchecked"/>
    public static UpsellLiveCollection FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class UpsellLiveCollectionFromRaw : IFromRawJson<UpsellLiveCollection>
{
    /// <inheritdoc/>
    public UpsellLiveCollection FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => UpsellLiveCollection.FromRawUnchecked(rawData);
}
