using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.Misc;

namespace DodoPayments.Client.Models.UpsellJourneys;

[JsonConverter(typeof(JsonModelConverter<UpsellJourneyStep, UpsellJourneyStepFromRaw>))]
public sealed record class UpsellJourneyStep : JsonModel
{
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
    /// The currency of the first payment.
    /// </summary>
    public required ApiEnum<string, Currency> Currency
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, Currency>>("currency");
        }
        init { this._rawData.Set("currency", value); }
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
    /// The state of one offer in a journey.
    /// </summary>
    public required ApiEnum<string, UpsellStepOutcome> Outcome
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, UpsellStepOutcome>>("outcome");
        }
        init { this._rawData.Set("outcome", value); }
    }

    /// <summary>
    /// Each payment of the offer, also a failed one. The oldest comes first.
    /// </summary>
    public required IReadOnlyList<string> PaymentIds
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<string>>("payment_ids");
        }
        init
        {
            this._rawData.Set<ImmutableArray<string>>(
                "payment_ids",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The position of the offer in the journey. The first offer has `1`.
    /// </summary>
    public required int Seq
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("seq");
        }
        init { this._rawData.Set("seq", value); }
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
    /// `null` for an offer that the customer did not see.
    /// </summary>
    public ApiEnum<string, UpsellPayMode>? PayMode
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, UpsellPayMode>>("pay_mode");
        }
        init { this._rawData.Set("pay_mode", value); }
    }

    /// <summary>
    /// The price that the customer saw, with tax, in the smallest unit of `currency`.
    /// </summary>
    public long? QuoteTotal
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<long>("quote_total");
        }
        init { this._rawData.Set("quote_total", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.CreatedAt;
        this.Currency.Validate();
        _ = this.OfferID;
        this.Outcome.Validate();
        _ = this.PaymentIds;
        _ = this.Seq;
        _ = this.UpdatedAt;
        this.PayMode?.Validate();
        _ = this.QuoteTotal;
    }

    public UpsellJourneyStep() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public UpsellJourneyStep(UpsellJourneyStep upsellJourneyStep)
        : base(upsellJourneyStep) { }
#pragma warning restore CS8618

    public UpsellJourneyStep(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    UpsellJourneyStep(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="UpsellJourneyStepFromRaw.FromRawUnchecked"/>
    public static UpsellJourneyStep FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class UpsellJourneyStepFromRaw : IFromRawJson<UpsellJourneyStep>
{
    /// <inheritdoc/>
    public UpsellJourneyStep FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        UpsellJourneyStep.FromRawUnchecked(rawData);
}
