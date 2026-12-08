using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;

namespace DodoPayments.Client.Models.CheckoutSessions;

/// <summary>
/// One add-on of a checkout session line.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<CheckoutAddon, CheckoutAddonFromRaw>))]
public sealed record class CheckoutAddon : JsonModel
{
    public required string AddonID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("addon_id");
        }
        init { this._rawData.Set("addon_id", value); }
    }

    /// <summary>
    /// Number of units of this addon.
    /// </summary>
    public required int Quantity
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("quantity");
        }
        init { this._rawData.Set("quantity", value); }
    }

    /// <summary>
    /// The maximum quantity of this add-on for this session, for one unit of the
    /// product. It replaces the add-on maximum. Omit it to keep the add-on maximum.
    /// </summary>
    public int? MaxQuantity
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("max_quantity");
        }
        init { this._rawData.Set("max_quantity", value); }
    }

    /// <summary>
    /// The minimum quantity of this add-on for this session, for one unit of the
    /// product. It replaces the add-on minimum. Omit it to keep the add-on minimum.
    /// </summary>
    public int? MinQuantity
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("min_quantity");
        }
        init { this._rawData.Set("min_quantity", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.AddonID;
        _ = this.Quantity;
        _ = this.MaxQuantity;
        _ = this.MinQuantity;
    }

    public CheckoutAddon() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CheckoutAddon(CheckoutAddon checkoutAddon)
        : base(checkoutAddon) { }
#pragma warning restore CS8618

    public CheckoutAddon(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CheckoutAddon(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CheckoutAddonFromRaw.FromRawUnchecked"/>
    public static CheckoutAddon FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CheckoutAddonFromRaw : IFromRawJson<CheckoutAddon>
{
    /// <inheritdoc/>
    public CheckoutAddon FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        CheckoutAddon.FromRawUnchecked(rawData);
}
