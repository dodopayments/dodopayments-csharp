using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;

namespace DodoPayments.Client.Models.Me;

[JsonConverter(typeof(JsonModelConverter<MeCredential, MeCredentialFromRaw>))]
public sealed record class MeCredential : JsonModel
{
    /// <summary>
    /// The IP ranges that can use the credential. Empty means no IP limit.
    /// </summary>
    public required IReadOnlyList<string> AllowedCidrs
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<string>>("allowed_cidrs");
        }
        init
        {
            this._rawData.Set<ImmutableArray<string>>(
                "allowed_cidrs",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public required IReadOnlyList<string> Scopes
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<string>>("scopes");
        }
        init
        {
            this._rawData.Set<ImmutableArray<string>>(
                "scopes",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The kind of credential that a bearer token is.
    /// </summary>
    public required ApiEnum<string, CredentialKind> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, CredentialKind>>("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// The prefix of an API key, the grant ID of an OAuth token, or the token reference
    /// of a workload token.
    /// </summary>
    public string? ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("id");
        }
        init { this._rawData.Set("id", value); }
    }

    /// <summary>
    /// Absent for an OAuth token and a workload token.
    /// </summary>
    public DateTimeOffset? CreatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("created_at");
        }
        init { this._rawData.Set("created_at", value); }
    }

    /// <summary>
    /// The time when the credential stops working.
    /// </summary>
    public DateTimeOffset? ExpiresAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("expires_at");
        }
        init { this._rawData.Set("expires_at", value); }
    }

    public string? Name
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("name");
        }
        init { this._rawData.Set("name", value); }
    }

    /// <summary>
    /// True for an API key with no chosen expiry. Absent for an OAuth token and a
    /// workload token.
    /// </summary>
    public bool? NeverExpires
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("never_expires");
        }
        init { this._rawData.Set("never_expires", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.AllowedCidrs;
        _ = this.Scopes;
        this.Type.Validate();
        _ = this.ID;
        _ = this.CreatedAt;
        _ = this.ExpiresAt;
        _ = this.Name;
        _ = this.NeverExpires;
    }

    public MeCredential() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public MeCredential(MeCredential meCredential)
        : base(meCredential) { }
#pragma warning restore CS8618

    public MeCredential(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    MeCredential(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="MeCredentialFromRaw.FromRawUnchecked"/>
    public static MeCredential FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class MeCredentialFromRaw : IFromRawJson<MeCredential>
{
    /// <inheritdoc/>
    public MeCredential FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        MeCredential.FromRawUnchecked(rawData);
}
