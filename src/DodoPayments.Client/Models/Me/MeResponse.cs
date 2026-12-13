using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;

namespace DodoPayments.Client.Models.Me;

[JsonConverter(typeof(JsonModelConverter<MeResponse, MeResponseFromRaw>))]
public sealed record class MeResponse : JsonModel
{
    public required string BusinessID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("business_id");
        }
        init { this._rawData.Set("business_id", value); }
    }

    public required MeCredential Credential
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<MeCredential>("credential");
        }
        init { this._rawData.Set("credential", value); }
    }

    /// <summary>
    /// True when the request is in live mode.
    /// </summary>
    public required bool LiveMode
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("live_mode");
        }
        init { this._rawData.Set("live_mode", value); }
    }

    public string? BusinessName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("business_name");
        }
        init { this._rawData.Set("business_name", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.BusinessID;
        this.Credential.Validate();
        _ = this.LiveMode;
        _ = this.BusinessName;
    }

    public MeResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public MeResponse(MeResponse meResponse)
        : base(meResponse) { }
#pragma warning restore CS8618

    public MeResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    MeResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="MeResponseFromRaw.FromRawUnchecked"/>
    public static MeResponse FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class MeResponseFromRaw : IFromRawJson<MeResponse>
{
    /// <inheritdoc/>
    public MeResponse FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        MeResponse.FromRawUnchecked(rawData);
}
