using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;

namespace DodoPayments.Client.Models.UpsellFunnels;

[JsonConverter(typeof(JsonModelConverter<UpsellDraftOffer, UpsellDraftOfferFromRaw>))]
public sealed record class UpsellDraftOffer : JsonModel
{
    /// <summary>
    /// The name of the offer in this request. The server gives each saved offer
    /// a new ID.
    /// </summary>
    public required string Key
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("key");
        }
        init { this._rawData.Set("key", value); }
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
    /// The key of the next offer after an accept. Only the first offer can have it.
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

    public IReadOnlyList<UpsellOfferAddon>? Addons
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<UpsellOfferAddon>>("addons");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<UpsellOfferAddon>?>(
                "addons",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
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
    /// The key of the next offer after a decline, a skip or a timeout. Only the
    /// first offer can have it.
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
    /// 300, 600 or 900 seconds. `null` means that the offer has no timer.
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
        _ = this.Key;
        this.Kind.Validate();
        _ = this.ProductID;
        _ = this.Accepted;
        foreach (var item in this.Addons ?? [])
        {
            item.Validate();
        }
        this.Condition?.Validate();
        _ = this.Declined;
        _ = this.DiscountID;
        _ = this.Headline;
        _ = this.TimerSeconds;
    }

    public UpsellDraftOffer() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public UpsellDraftOffer(UpsellDraftOffer upsellDraftOffer)
        : base(upsellDraftOffer) { }
#pragma warning restore CS8618

    public UpsellDraftOffer(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    UpsellDraftOffer(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="UpsellDraftOfferFromRaw.FromRawUnchecked"/>
    public static UpsellDraftOffer FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class UpsellDraftOfferFromRaw : IFromRawJson<UpsellDraftOffer>
{
    /// <inheritdoc/>
    public UpsellDraftOffer FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        UpsellDraftOffer.FromRawUnchecked(rawData);
}
