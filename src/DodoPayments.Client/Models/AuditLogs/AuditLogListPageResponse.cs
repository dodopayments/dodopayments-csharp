using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;

namespace DodoPayments.Client.Models.AuditLogs;

/// <summary>
/// One page of a log.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<AuditLogListPageResponse, AuditLogListPageResponseFromRaw>)
)]
public sealed record class AuditLogListPageResponse : JsonModel
{
    /// <summary>
    /// The newest entries first.
    /// </summary>
    public required IReadOnlyList<AuditEntry> Items
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<AuditEntry>>("items");
        }
        init
        {
            this._rawData.Set<ImmutableArray<AuditEntry>>(
                "items",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Send this value as `cursor` to get the next page. Null on the last page.
    /// </summary>
    public string? NextCursor
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("next_cursor");
        }
        init { this._rawData.Set("next_cursor", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.Items)
        {
            item.Validate();
        }
        _ = this.NextCursor;
    }

    public AuditLogListPageResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public AuditLogListPageResponse(AuditLogListPageResponse auditLogListPageResponse)
        : base(auditLogListPageResponse) { }
#pragma warning restore CS8618

    public AuditLogListPageResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    AuditLogListPageResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="AuditLogListPageResponseFromRaw.FromRawUnchecked"/>
    public static AuditLogListPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public AuditLogListPageResponse(IReadOnlyList<AuditEntry> items)
        : this()
    {
        this.Items = items;
    }
}

class AuditLogListPageResponseFromRaw : IFromRawJson<AuditLogListPageResponse>
{
    /// <inheritdoc/>
    public AuditLogListPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => AuditLogListPageResponse.FromRawUnchecked(rawData);
}
