using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;

namespace DodoPayments.Client.Models.UpsellFunnels;

/// <summary>
/// An upsell funnel with its live version and its draft.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<UpsellFunnel, UpsellFunnelFromRaw>))]
public sealed record class UpsellFunnel : JsonModel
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

    public required string Name
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("name");
        }
        init { this._rawData.Set("name", value); }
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

    public required DateTimeOffset UpdatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("updated_at");
        }
        init { this._rawData.Set("updated_at", value); }
    }

    /// <summary>
    /// The changes that are not published. `null` when a live funnel has no changes.
    /// </summary>
    public UpsellFunnelVersion? Draft
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<UpsellFunnelVersion>("draft");
        }
        init { this._rawData.Set("draft", value); }
    }

    /// <summary>
    /// The version that customers see. `null` when the funnel is not live.
    /// </summary>
    public UpsellFunnelVersion? LiveVersion
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<UpsellFunnelVersion>("live_version");
        }
        init { this._rawData.Set("live_version", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.CreatedAt;
        _ = this.Name;
        this.Status.Validate();
        _ = this.UpdatedAt;
        this.Draft?.Validate();
        this.LiveVersion?.Validate();
    }

    public UpsellFunnel() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public UpsellFunnel(UpsellFunnel upsellFunnel)
        : base(upsellFunnel) { }
#pragma warning restore CS8618

    public UpsellFunnel(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    UpsellFunnel(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="UpsellFunnelFromRaw.FromRawUnchecked"/>
    public static UpsellFunnel FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class UpsellFunnelFromRaw : IFromRawJson<UpsellFunnel>
{
    /// <inheritdoc/>
    public UpsellFunnel FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        UpsellFunnel.FromRawUnchecked(rawData);
}
