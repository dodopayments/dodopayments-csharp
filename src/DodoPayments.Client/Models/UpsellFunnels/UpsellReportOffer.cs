using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;

namespace DodoPayments.Client.Models.UpsellFunnels;

[JsonConverter(typeof(JsonModelConverter<UpsellReportOffer, UpsellReportOfferFromRaw>))]
public sealed record class UpsellReportOffer : JsonModel
{
    public required long Accepted
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("accepted");
        }
        init { this._rawData.Set("accepted", value); }
    }

    /// <summary>
    /// How many customers selected "No thanks".
    /// </summary>
    public required long Declined
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("declined");
        }
        init { this._rawData.Set("declined", value); }
    }

    public required long Failed
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("failed");
        }
        init { this._rawData.Set("failed", value); }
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

    public required string OfferID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("offer_id");
        }
        init { this._rawData.Set("offer_id", value); }
    }

    /// <summary>
    /// The offers with no result at this time.
    /// </summary>
    public required long Open
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("open");
        }
        init { this._rawData.Set("open", value); }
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
    /// One item for each currency.
    /// </summary>
    public required IReadOnlyList<UpsellReportRevenue> Revenue
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<UpsellReportRevenue>>("revenue");
        }
        init
        {
            this._rawData.Set<ImmutableArray<UpsellReportRevenue>>(
                "revenue",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// How many customers saw the offer. It includes each result other than `skipped`.
    /// </summary>
    public required long Shown
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("shown");
        }
        init { this._rawData.Set("shown", value); }
    }

    public required long Skipped
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("skipped");
        }
        init { this._rawData.Set("skipped", value); }
    }

    public required long TimedOut
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("timed_out");
        }
        init { this._rawData.Set("timed_out", value); }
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

    public string? ProductName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("product_name");
        }
        init { this._rawData.Set("product_name", value); }
    }

    /// <summary>
    /// `accepted` divided by `shown`, from 0 to 1. `null` when no customer saw the offer.
    /// </summary>
    public double? TakeRate
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<double>("take_rate");
        }
        init { this._rawData.Set("take_rate", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Accepted;
        _ = this.Declined;
        _ = this.Failed;
        this.Kind.Validate();
        _ = this.OfferID;
        _ = this.Open;
        _ = this.ProductID;
        foreach (var item in this.Revenue)
        {
            item.Validate();
        }
        _ = this.Shown;
        _ = this.Skipped;
        _ = this.TimedOut;
        this.Condition?.Validate();
        _ = this.ProductName;
        _ = this.TakeRate;
    }

    public UpsellReportOffer() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public UpsellReportOffer(UpsellReportOffer upsellReportOffer)
        : base(upsellReportOffer) { }
#pragma warning restore CS8618

    public UpsellReportOffer(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    UpsellReportOffer(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="UpsellReportOfferFromRaw.FromRawUnchecked"/>
    public static UpsellReportOffer FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class UpsellReportOfferFromRaw : IFromRawJson<UpsellReportOffer>
{
    /// <inheritdoc/>
    public UpsellReportOffer FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        UpsellReportOffer.FromRawUnchecked(rawData);
}
