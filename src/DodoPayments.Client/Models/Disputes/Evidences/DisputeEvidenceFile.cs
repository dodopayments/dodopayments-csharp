using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;

namespace DodoPayments.Client.Models.Disputes.Evidences;

/// <summary>
/// A file of the evidence in a response.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<DisputeEvidenceFile, DisputeEvidenceFileFromRaw>))]
public sealed record class DisputeEvidenceFile : JsonModel
{
    /// <summary>
    /// The ID of the file. Only the dashboard can download the file.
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
    /// The content type of the file, for example `application/pdf`. Null for a file
    /// of an evidence from before the file list.
    /// </summary>
    public string? ContentType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("content_type");
        }
        init { this._rawData.Set("content_type", value); }
    }

    /// <summary>
    /// The type of the file.
    /// </summary>
    public ApiEnum<string, EvidenceFileType>? EvidenceType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, EvidenceFileType>>(
                "evidence_type"
            );
        }
        init { this._rawData.Set("evidence_type", value); }
    }

    /// <summary>
    /// The file name. Null for a file of an evidence from before the file list.
    /// </summary>
    public string? FileName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("file_name");
        }
        init { this._rawData.Set("file_name", value); }
    }

    /// <summary>
    /// The size of the file in bytes. Null for a file of an evidence from before
    /// the file list.
    /// </summary>
    public long? SizeBytes
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<long>("size_bytes");
        }
        init { this._rawData.Set("size_bytes", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.FileID;
        _ = this.ContentType;
        this.EvidenceType?.Validate();
        _ = this.FileName;
        _ = this.SizeBytes;
    }

    public DisputeEvidenceFile() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public DisputeEvidenceFile(DisputeEvidenceFile disputeEvidenceFile)
        : base(disputeEvidenceFile) { }
#pragma warning restore CS8618

    public DisputeEvidenceFile(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    DisputeEvidenceFile(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="DisputeEvidenceFileFromRaw.FromRawUnchecked"/>
    public static DisputeEvidenceFile FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public DisputeEvidenceFile(string fileID)
        : this()
    {
        this.FileID = fileID;
    }
}

class DisputeEvidenceFileFromRaw : IFromRawJson<DisputeEvidenceFile>
{
    /// <inheritdoc/>
    public DisputeEvidenceFile FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        DisputeEvidenceFile.FromRawUnchecked(rawData);
}
