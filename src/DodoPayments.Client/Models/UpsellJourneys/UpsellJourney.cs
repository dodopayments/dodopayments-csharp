using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;

namespace DodoPayments.Client.Models.UpsellJourneys;

/// <summary>
/// The journey that one first payment started, for the merchant.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<UpsellJourney, UpsellJourneyFromRaw>))]
public sealed record class UpsellJourney : JsonModel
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

    public required string CustomerID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("customer_id");
        }
        init { this._rawData.Set("customer_id", value); }
    }

    /// <summary>
    /// The customer gets no offer after this time.
    /// </summary>
    public required DateTimeOffset ExpiresAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("expires_at");
        }
        init { this._rawData.Set("expires_at", value); }
    }

    public required string FirstPaymentID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("first_payment_id");
        }
        init { this._rawData.Set("first_payment_id", value); }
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

    /// <summary>
    /// The state of an upsell journey.
    /// </summary>
    public required ApiEnum<string, UpsellJourneyStatus> Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, UpsellJourneyStatus>>("status");
        }
        init { this._rawData.Set("status", value); }
    }

    /// <summary>
    /// The offers of the journey, in the order that the customer reached them.
    /// </summary>
    public required IReadOnlyList<UpsellJourneyStep> Steps
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<UpsellJourneyStep>>("steps");
        }
        init
        {
            this._rawData.Set<ImmutableArray<UpsellJourneyStep>>(
                "steps",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The version of the funnel that the customer saw.
    /// </summary>
    public required int VersionNo
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("version_no");
        }
        init { this._rawData.Set("version_no", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.CreatedAt;
        _ = this.CustomerID;
        _ = this.ExpiresAt;
        _ = this.FirstPaymentID;
        _ = this.FunnelID;
        this.Status.Validate();
        foreach (var item in this.Steps)
        {
            item.Validate();
        }
        _ = this.VersionNo;
    }

    public UpsellJourney() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public UpsellJourney(UpsellJourney upsellJourney)
        : base(upsellJourney) { }
#pragma warning restore CS8618

    public UpsellJourney(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    UpsellJourney(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="UpsellJourneyFromRaw.FromRawUnchecked"/>
    public static UpsellJourney FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class UpsellJourneyFromRaw : IFromRawJson<UpsellJourney>
{
    /// <inheritdoc/>
    public UpsellJourney FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        UpsellJourney.FromRawUnchecked(rawData);
}
