using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;

namespace DodoPayments.Client.Models.CreditEntitlements;

/// <summary>
/// The auto top-up settings of one credit entitlement in a response.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<AutoTopUpResponse, AutoTopUpResponseFromRaw>))]
public sealed record class AutoTopUpResponse : JsonModel
{
    /// <summary>
    /// Whether a debit below the threshold starts a refill.
    /// </summary>
    public required bool Enabled
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("enabled");
        }
        init { this._rawData.Set("enabled", value); }
    }

    /// <summary>
    /// The credits of one refill. Null uses the credits of one billing period.
    /// </summary>
    public string? Credits
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("credits");
        }
        init { this._rawData.Set("credits", value); }
    }

    /// <summary>
    /// The maximum number of refills in one billing period of the subscription.
    /// </summary>
    public int? MaxRefillsPerPeriod
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("max_refills_per_period");
        }
        init { this._rawData.Set("max_refills_per_period", value); }
    }

    /// <summary>
    /// A refill starts when a debit takes the balance below this value.
    /// </summary>
    public string? Threshold
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("threshold");
        }
        init { this._rawData.Set("threshold", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Enabled;
        _ = this.Credits;
        _ = this.MaxRefillsPerPeriod;
        _ = this.Threshold;
    }

    public AutoTopUpResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public AutoTopUpResponse(AutoTopUpResponse autoTopUpResponse)
        : base(autoTopUpResponse) { }
#pragma warning restore CS8618

    public AutoTopUpResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    AutoTopUpResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="AutoTopUpResponseFromRaw.FromRawUnchecked"/>
    public static AutoTopUpResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public AutoTopUpResponse(bool enabled)
        : this()
    {
        this.Enabled = enabled;
    }
}

class AutoTopUpResponseFromRaw : IFromRawJson<AutoTopUpResponse>
{
    /// <inheritdoc/>
    public AutoTopUpResponse FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        AutoTopUpResponse.FromRawUnchecked(rawData);
}
