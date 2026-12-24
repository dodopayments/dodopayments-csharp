using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;

namespace DodoPayments.Client.Models.Disputes.Evidences;

[JsonConverter(
    typeof(JsonModelConverter<EvidenceListPageResponse, EvidenceListPageResponseFromRaw>)
)]
public sealed record class EvidenceListPageResponse : JsonModel
{
    public required IReadOnlyList<DisputeEvidence> Items
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<DisputeEvidence>>("items");
        }
        init
        {
            this._rawData.Set<ImmutableArray<DisputeEvidence>>(
                "items",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.Items)
        {
            item.Validate();
        }
    }

    public EvidenceListPageResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public EvidenceListPageResponse(EvidenceListPageResponse evidenceListPageResponse)
        : base(evidenceListPageResponse) { }
#pragma warning restore CS8618

    public EvidenceListPageResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    EvidenceListPageResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="EvidenceListPageResponseFromRaw.FromRawUnchecked"/>
    public static EvidenceListPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public EvidenceListPageResponse(IReadOnlyList<DisputeEvidence> items)
        : this()
    {
        this.Items = items;
    }
}

class EvidenceListPageResponseFromRaw : IFromRawJson<EvidenceListPageResponse>
{
    /// <inheritdoc/>
    public EvidenceListPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => EvidenceListPageResponse.FromRawUnchecked(rawData);
}
