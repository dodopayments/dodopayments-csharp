using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;

namespace DodoPayments.Client.Models.Disputes.Evidences;

/// <summary>
/// A file of the evidence in the request.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<EvidenceFileInput, EvidenceFileInputFromRaw>))]
public sealed record class EvidenceFileInput : JsonModel
{
    /// <summary>
    /// The ID of the uploaded file, from `POST /disputes/{dispute_id}/evidence-files`
    /// or `POST /dashboard/private-files`.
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
    /// The file name to show, for example `receipt.pdf`.
    /// </summary>
    public required string FileName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("file_name");
        }
        init { this._rawData.Set("file_name", value); }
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

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.FileID;
        _ = this.FileName;
        this.EvidenceType?.Validate();
    }

    public EvidenceFileInput() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public EvidenceFileInput(EvidenceFileInput evidenceFileInput)
        : base(evidenceFileInput) { }
#pragma warning restore CS8618

    public EvidenceFileInput(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    EvidenceFileInput(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="EvidenceFileInputFromRaw.FromRawUnchecked"/>
    public static EvidenceFileInput FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class EvidenceFileInputFromRaw : IFromRawJson<EvidenceFileInput>
{
    /// <inheritdoc/>
    public EvidenceFileInput FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        EvidenceFileInput.FromRawUnchecked(rawData);
}
