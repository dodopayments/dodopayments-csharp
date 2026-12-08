using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;

namespace DodoPayments.Client.Models.Brands.Policies;

/// <summary>
/// The current version of the policy links of a brand.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<BrandPolicies, BrandPoliciesFromRaw>))]
public sealed record class BrandPolicies : JsonModel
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

    /// <summary>
    /// The policy links of one version.
    /// </summary>
    public required BrandPoliciesPolicies Policies
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BrandPoliciesPolicies>("policies");
        }
        init { this._rawData.Set("policies", value); }
    }

    /// <summary>
    /// The time when this version was added.
    /// </summary>
    public required DateTimeOffset UpdatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("updated_at");
        }
        init { this._rawData.Set("updated_at", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.BrandID;
        this.Policies.Validate();
        _ = this.UpdatedAt;
    }

    public BrandPolicies() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BrandPolicies(BrandPolicies brandPolicies)
        : base(brandPolicies) { }
#pragma warning restore CS8618

    public BrandPolicies(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BrandPolicies(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BrandPoliciesFromRaw.FromRawUnchecked"/>
    public static BrandPolicies FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class BrandPoliciesFromRaw : IFromRawJson<BrandPolicies>
{
    /// <inheritdoc/>
    public BrandPolicies FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        BrandPolicies.FromRawUnchecked(rawData);
}

/// <summary>
/// The policy links of one version.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<BrandPoliciesPolicies, BrandPoliciesPoliciesFromRaw>))]
public sealed record class BrandPoliciesPolicies : JsonModel
{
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
        _ = this.TermsOfService;
        _ = this.PrivacyPolicy;
        _ = this.RefundPolicy;
    }

    public BrandPoliciesPolicies() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BrandPoliciesPolicies(BrandPoliciesPolicies brandPoliciesPolicies)
        : base(brandPoliciesPolicies) { }
#pragma warning restore CS8618

    public BrandPoliciesPolicies(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BrandPoliciesPolicies(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BrandPoliciesPoliciesFromRaw.FromRawUnchecked"/>
    public static BrandPoliciesPolicies FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BrandPoliciesPolicies(string termsOfService)
        : this()
    {
        this.TermsOfService = termsOfService;
    }
}

class BrandPoliciesPoliciesFromRaw : IFromRawJson<BrandPoliciesPolicies>
{
    /// <inheritdoc/>
    public BrandPoliciesPolicies FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => BrandPoliciesPolicies.FromRawUnchecked(rawData);
}
