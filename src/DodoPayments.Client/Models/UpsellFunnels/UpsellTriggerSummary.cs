using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;

namespace DodoPayments.Client.Models.UpsellFunnels;

[JsonConverter(typeof(JsonModelConverter<UpsellTriggerSummary, UpsellTriggerSummaryFromRaw>))]
public sealed record class UpsellTriggerSummary : JsonModel
{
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

    /// <summary>
    /// The name of the product or of the collection.
    /// </summary>
    public string? Name
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("name");
        }
        init { this._rawData.Set("name", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.RefID;
        this.Scope.Validate();
        _ = this.Name;
    }

    public UpsellTriggerSummary() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public UpsellTriggerSummary(UpsellTriggerSummary upsellTriggerSummary)
        : base(upsellTriggerSummary) { }
#pragma warning restore CS8618

    public UpsellTriggerSummary(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    UpsellTriggerSummary(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="UpsellTriggerSummaryFromRaw.FromRawUnchecked"/>
    public static UpsellTriggerSummary FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class UpsellTriggerSummaryFromRaw : IFromRawJson<UpsellTriggerSummary>
{
    /// <inheritdoc/>
    public UpsellTriggerSummary FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => UpsellTriggerSummary.FromRawUnchecked(rawData);
}
