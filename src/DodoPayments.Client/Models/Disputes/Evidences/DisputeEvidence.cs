using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;

namespace DodoPayments.Client.Models.Disputes.Evidences;

[JsonConverter(typeof(JsonModelConverter<DisputeEvidence, DisputeEvidenceFromRaw>))]
public sealed record class DisputeEvidence : JsonModel
{
    /// <summary>
    /// Unique identifier for the evidence record
    /// </summary>
    public required string ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("id");
        }
        init { this._rawData.Set("id", value); }
    }

    /// <summary>
    /// When the evidence was created
    /// </summary>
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
    /// The files of the evidence. For an evidence from before the file list, the
    /// files are `evidence_doc_id` and `access_log_id`.
    /// </summary>
    public required IReadOnlyList<DisputeEvidenceFile> Files
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<DisputeEvidenceFile>>("files");
        }
        init
        {
            this._rawData.Set<ImmutableArray<DisputeEvidenceFile>>(
                "files",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// UUID of the access log
    /// </summary>
    public string? AccessLogID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("access_log_id");
        }
        init { this._rawData.Set("access_log_id", value); }
    }

    /// <summary>
    /// The dispute ID this evidence is associated with
    /// </summary>
    public string? DisputeID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("dispute_id");
        }
        init { this._rawData.Set("dispute_id", value); }
    }

    /// <summary>
    /// UUID of the evidence document
    /// </summary>
    public string? EvidenceDocID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("evidence_doc_id");
        }
        init { this._rawData.Set("evidence_doc_id", value); }
    }

    /// <summary>
    /// Details about the product or service
    /// </summary>
    public string? ProductServiceDetails
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("product_service_details");
        }
        init { this._rawData.Set("product_service_details", value); }
    }

    /// <summary>
    /// Product type
    /// </summary>
    public string? ProductType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("product_type");
        }
        init { this._rawData.Set("product_type", value); }
    }

    /// <summary>
    /// Reason why the merchant believes they should win the dispute
    /// </summary>
    public string? ReasonToWin
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("reason_to_win");
        }
        init { this._rawData.Set("reason_to_win", value); }
    }

    /// <summary>
    /// Remarks about the evidence
    /// </summary>
    public string? Remarks
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("remarks");
        }
        init { this._rawData.Set("remarks", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.CreatedAt;
        foreach (var item in this.Files)
        {
            item.Validate();
        }
        _ = this.AccessLogID;
        _ = this.DisputeID;
        _ = this.EvidenceDocID;
        _ = this.ProductServiceDetails;
        _ = this.ProductType;
        _ = this.ReasonToWin;
        _ = this.Remarks;
    }

    public DisputeEvidence() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public DisputeEvidence(DisputeEvidence disputeEvidence)
        : base(disputeEvidence) { }
#pragma warning restore CS8618

    public DisputeEvidence(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    DisputeEvidence(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="DisputeEvidenceFromRaw.FromRawUnchecked"/>
    public static DisputeEvidence FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class DisputeEvidenceFromRaw : IFromRawJson<DisputeEvidence>
{
    /// <inheritdoc/>
    public DisputeEvidence FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        DisputeEvidence.FromRawUnchecked(rawData);
}
