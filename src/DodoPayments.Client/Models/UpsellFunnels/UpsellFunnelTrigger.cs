using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;

namespace DodoPayments.Client.Models.UpsellFunnels;

/// <summary>
/// A product or a collection that starts the funnel.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<UpsellFunnelTrigger, UpsellFunnelTriggerFromRaw>))]
public sealed record class UpsellFunnelTrigger : JsonModel
{
    /// <summary>
    /// The ID of the product or of the collection.
    /// </summary>
    public required string RefID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("ref_id");
        }
        init { this._rawData.Set("ref_id", value); }
    }

    /// <summary>
    /// The kind of item that `ref_id` of a trigger names.
    /// </summary>
    public required ApiEnum<string, UpsellTriggerScope> Scope
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, UpsellTriggerScope>>("scope");
        }
        init { this._rawData.Set("scope", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.RefID;
        this.Scope.Validate();
    }

    public UpsellFunnelTrigger() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public UpsellFunnelTrigger(UpsellFunnelTrigger upsellFunnelTrigger)
        : base(upsellFunnelTrigger) { }
#pragma warning restore CS8618

    public UpsellFunnelTrigger(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    UpsellFunnelTrigger(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="UpsellFunnelTriggerFromRaw.FromRawUnchecked"/>
    public static UpsellFunnelTrigger FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class UpsellFunnelTriggerFromRaw : IFromRawJson<UpsellFunnelTrigger>
{
    /// <inheritdoc/>
    public UpsellFunnelTrigger FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        UpsellFunnelTrigger.FromRawUnchecked(rawData);
}
