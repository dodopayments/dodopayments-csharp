using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;

namespace DodoPayments.Client.Models.Disputes.EvidenceFiles;

/// <summary>
/// The upload URL of one evidence file.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<EvidenceFileUpload, EvidenceFileUploadFromRaw>))]
public sealed record class EvidenceFileUpload : JsonModel
{
    /// <summary>
    /// The time after which the upload URL is not valid.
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

    /// <summary>
    /// The ID of the evidence file. Put this ID in `files` of `POST /disputes/{dispute_id}/challenge`.
    /// </summary>
    public required string FileID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("file_id");
        }
        init { this._rawData.Set("file_id", value); }
    }

    /// <summary>
    /// Send the file bytes to this URL with an HTTP PUT request before `expires_at`.
    /// The file must be a PDF, JPG, PNG or ZIP file of a maximum of 5 MB.
    /// </summary>
    public required string UploadUrl
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("upload_url");
        }
        init { this._rawData.Set("upload_url", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ExpiresAt;
        _ = this.FileID;
        _ = this.UploadUrl;
    }

    public EvidenceFileUpload() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public EvidenceFileUpload(EvidenceFileUpload evidenceFileUpload)
        : base(evidenceFileUpload) { }
#pragma warning restore CS8618

    public EvidenceFileUpload(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    EvidenceFileUpload(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="EvidenceFileUploadFromRaw.FromRawUnchecked"/>
    public static EvidenceFileUpload FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class EvidenceFileUploadFromRaw : IFromRawJson<EvidenceFileUpload>
{
    /// <inheritdoc/>
    public EvidenceFileUpload FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        EvidenceFileUpload.FromRawUnchecked(rawData);
}
