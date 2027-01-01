using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.Disputes.Evidences;

namespace DodoPayments.Client.Models.Disputes;

/// <summary>
/// If the dispute has a draft evidence from the dashboard, the draft becomes the
/// evidence. Each field that you send replaces the draft value. Each field that you
/// do not send keeps the draft value. A `files` list replaces the draft files.
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class DisputeChallengeParams : ParamsBase
{
    readonly JsonDictionary _rawBodyData = new();
    public IReadOnlyDictionary<string, JsonElement> RawBodyData
    {
        get { return this._rawBodyData.Freeze(); }
    }

    public string? DisputeID { get; init; }

    /// <summary>
    /// The files of the evidence, a maximum of 10. Each file must be a PDF, JPG,
    /// PNG or ZIP file of 5 MB or less. Get each `file_id` from `POST /disputes/{dispute_id}/evidence-files`.
    /// </summary>
    public IReadOnlyList<EvidenceFileInput>? Files
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<ImmutableArray<EvidenceFileInput>>("files");
        }
        init
        {
            this._rawBodyData.Set<ImmutableArray<EvidenceFileInput>?>(
                "files",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Details about the product or the service.
    /// </summary>
    public string? ProductServiceDetails
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("product_service_details");
        }
        init { this._rawBodyData.Set("product_service_details", value); }
    }

    /// <summary>
    /// The type of the product or of the service.
    /// </summary>
    public string? ProductType
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("product_type");
        }
        init { this._rawBodyData.Set("product_type", value); }
    }

    /// <summary>
    /// The reason that the merchant gives to win the dispute.
    /// </summary>
    public string? ReasonToWin
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("reason_to_win");
        }
        init { this._rawBodyData.Set("reason_to_win", value); }
    }

    /// <summary>
    /// Remarks about the evidence.
    /// </summary>
    public string? Remarks
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("remarks");
        }
        init { this._rawBodyData.Set("remarks", value); }
    }

    public DisputeChallengeParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public DisputeChallengeParams(DisputeChallengeParams disputeChallengeParams)
        : base(disputeChallengeParams)
    {
        this.DisputeID = disputeChallengeParams.DisputeID;

        this._rawBodyData = new(disputeChallengeParams._rawBodyData);
    }
#pragma warning restore CS8618

    public DisputeChallengeParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    DisputeChallengeParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        FrozenDictionary<string, JsonElement> rawBodyData,
        string disputeID
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
        this.DisputeID = disputeID;
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static DisputeChallengeParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData,
        string disputeID
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            FrozenDictionary.ToFrozenDictionary(rawBodyData),
            disputeID
        );
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(
                new Dictionary<string, JsonElement>()
                {
                    ["DisputeID"] = JsonSerializer.SerializeToElement(this.DisputeID),
                    ["HeaderData"] = FriendlyJsonPrinter.PrintValue(
                        JsonSerializer.SerializeToElement(this._rawHeaderData.Freeze())
                    ),
                    ["QueryData"] = FriendlyJsonPrinter.PrintValue(
                        JsonSerializer.SerializeToElement(this._rawQueryData.Freeze())
                    ),
                    ["BodyData"] = FriendlyJsonPrinter.PrintValue(this._rawBodyData.Freeze()),
                }
            ),
            ModelBase.ToStringSerializerOptions
        );

    public virtual bool Equals(DisputeChallengeParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return (this.DisputeID?.Equals(other.DisputeID) ?? other.DisputeID == null)
            && this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData)
            && this._rawBodyData.Equals(other._rawBodyData);
    }

    public override Uri Url(ClientOptions options)
    {
        return new UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/')
                + string.Format(
                    "/disputes/{0}/challenge",
                    ParamsBase.PathSegment(nameof(this.DisputeID), this.DisputeID)
                )
        )
        {
            Query = this.QueryString(options),
        }.Uri;
    }

    internal override HttpContent? BodyContent()
    {
        return new StringContent(
            JsonSerializer.Serialize(this.RawBodyData, ModelBase.SerializerOptions),
            Encoding.UTF8,
            "application/json"
        );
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
