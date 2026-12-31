using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;

namespace DodoPayments.Client.Models.UpsellFunnels;

/// <summary>
/// An offer of a version. A client can send the IDs back as the keys of a draft.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<UpsellOffer, UpsellOfferFromRaw>))]
public sealed record class UpsellOffer : JsonModel
{
    /// <summary>
    /// The ID of the offer. Each save of the draft gives new IDs.
    /// </summary>
    public required string ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("id");
        }
        init { this._rawData.Set("id", value); }
    }

    public required IReadOnlyList<UpsellOfferAddon> Addons
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<UpsellOfferAddon>>("addons");
        }
        init
        {
            this._rawData.Set<ImmutableArray<UpsellOfferAddon>>(
                "addons",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// `purchase` sells one more product. `upgrade` replaces the subscription of
    /// the first payment.
    /// </summary>
    public required ApiEnum<string, UpsellOfferKind> Kind
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, UpsellOfferKind>>("kind");
        }
        init { this._rawData.Set("kind", value); }
    }

    public required string ProductID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("product_id");
        }
        init { this._rawData.Set("product_id", value); }
    }

    /// <summary>
    /// The ID of the next offer after an accept.
    /// </summary>
    public string? Accepted
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("accepted");
        }
        init { this._rawData.Set("accepted", value); }
    }

    /// <summary>
    /// A customer who does not match the condition skips the offer.
    /// </summary>
    public UpsellOfferCondition? Condition
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<UpsellOfferCondition>("condition");
        }
        init { this._rawData.Set("condition", value); }
    }

    /// <summary>
    /// The ID of the next offer after a decline, a skip or a timeout.
    /// </summary>
    public string? Declined
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("declined");
        }
        init { this._rawData.Set("declined", value); }
    }

    public string? DiscountID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("discount_id");
        }
        init { this._rawData.Set("discount_id", value); }
    }

    public string? Headline
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("headline");
        }
        init { this._rawData.Set("headline", value); }
    }

    /// <summary>
    /// `null` means that the offer has no timer.
    /// </summary>
    public int? TimerSeconds
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("timer_seconds");
        }
        init { this._rawData.Set("timer_seconds", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        foreach (var item in this.Addons)
        {
            item.Validate();
        }
        this.Kind.Validate();
        _ = this.ProductID;
        _ = this.Accepted;
        this.Condition?.Validate();
        _ = this.Declined;
        _ = this.DiscountID;
        _ = this.Headline;
        _ = this.TimerSeconds;
    }

    public UpsellOffer() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public UpsellOffer(UpsellOffer upsellOffer)
        : base(upsellOffer) { }
#pragma warning restore CS8618

    public UpsellOffer(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    UpsellOffer(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="UpsellOfferFromRaw.FromRawUnchecked"/>
    public static UpsellOffer FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class UpsellOfferFromRaw : IFromRawJson<UpsellOffer>
{
    /// <inheritdoc/>
    public UpsellOffer FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        UpsellOffer.FromRawUnchecked(rawData);
}
