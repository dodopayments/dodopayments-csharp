using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text.Json;
using DodoPayments.Client.Core;

namespace DodoPayments.Client.Models.Disputes.Evidences;

/// <summary>
/// Get one evidence of a dispute.
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class EvidenceRetrieveParams : ParamsBase
{
    public required string DisputeID { get; init; }

    public string? EvidenceID { get; init; }

    public EvidenceRetrieveParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public EvidenceRetrieveParams(EvidenceRetrieveParams evidenceRetrieveParams)
        : base(evidenceRetrieveParams)
    {
        this.DisputeID = evidenceRetrieveParams.DisputeID;
        this.EvidenceID = evidenceRetrieveParams.EvidenceID;
    }
#pragma warning restore CS8618

    public EvidenceRetrieveParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    EvidenceRetrieveParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        string disputeID,
        string evidenceID
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this.DisputeID = disputeID;
        this.EvidenceID = evidenceID;
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static EvidenceRetrieveParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        string disputeID,
        string evidenceID
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            disputeID,
            evidenceID
        );
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(
                new Dictionary<string, JsonElement>()
                {
                    ["DisputeID"] = JsonSerializer.SerializeToElement(this.DisputeID),
                    ["EvidenceID"] = JsonSerializer.SerializeToElement(this.EvidenceID),
                    ["HeaderData"] = FriendlyJsonPrinter.PrintValue(
                        JsonSerializer.SerializeToElement(this._rawHeaderData.Freeze())
                    ),
                    ["QueryData"] = FriendlyJsonPrinter.PrintValue(
                        JsonSerializer.SerializeToElement(this._rawQueryData.Freeze())
                    ),
                }
            ),
            ModelBase.ToStringSerializerOptions
        );

    public virtual bool Equals(EvidenceRetrieveParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return this.DisputeID.Equals(other.DisputeID)
            && (this.EvidenceID?.Equals(other.EvidenceID) ?? other.EvidenceID == null)
            && this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData);
    }

    public override Uri Url(ClientOptions options)
    {
        return new UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/')
                + string.Format(
                    "/disputes/{0}/evidences/{1}",
                    ParamsBase.PathSegment(nameof(this.DisputeID), this.DisputeID),
                    ParamsBase.PathSegment(nameof(this.EvidenceID), this.EvidenceID)
                )
        )
        {
            Query = this.QueryString(options),
        }.Uri;
    }

    internal override void AddHeadersToRequest(HttpRequestMessage request, ClientOptions options)
    {
        ParamsBase.AddDefaultHeaders(request, options);
        foreach (var item in this.RawHeaderData)
        {
            ParamsBase.AddHeaderElementToRequest(request, item.Key, item.Value);
        }
    }

    public override int GetHashCode()
    {
        return 0;
    }
}
