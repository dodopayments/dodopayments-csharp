using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;

namespace DodoPayments.Client.Models.Payments;

/// <summary>
/// The policy links of one brand that the customer accepted at checkout.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<AcceptedPolicy, AcceptedPolicyFromRaw>))]
public sealed record class AcceptedPolicy : JsonModel
{
    /// <summary>
    /// The brand of the links. The business id is the primary brand.
    /// </summary>
    public required string BrandID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("brand_id");
        }
        init { this._rawData.Set("brand_id", value); }
    }

    public required string TermsOfService
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("terms_of_service");
        }
        init { this._rawData.Set("terms_of_service", value); }
    }

    public string? PrivacyPolicy
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("privacy_policy");
        }
        init { this._rawData.Set("privacy_policy", value); }
    }

    public string? RefundPolicy
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("refund_policy");
        }
        init { this._rawData.Set("refund_policy", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.BrandID;
        _ = this.TermsOfService;
        _ = this.PrivacyPolicy;
        _ = this.RefundPolicy;
    }

    public AcceptedPolicy() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public AcceptedPolicy(AcceptedPolicy acceptedPolicy)
        : base(acceptedPolicy) { }
#pragma warning restore CS8618

    public AcceptedPolicy(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    AcceptedPolicy(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="AcceptedPolicyFromRaw.FromRawUnchecked"/>
    public static AcceptedPolicy FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class AcceptedPolicyFromRaw : IFromRawJson<AcceptedPolicy>
{
    /// <inheritdoc/>
    public AcceptedPolicy FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        AcceptedPolicy.FromRawUnchecked(rawData);
}
