using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.AuditLogs;

namespace DodoPayments.Client.Models.SecurityHistory;

/// <summary>
/// One page of a log.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SecurityHistoryListPageResponse,
        SecurityHistoryListPageResponseFromRaw
    >)
)]
public sealed record class SecurityHistoryListPageResponse : JsonModel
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

    public SecurityHistoryListPageResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SecurityHistoryListPageResponse(
        SecurityHistoryListPageResponse securityHistoryListPageResponse
    )
        : base(securityHistoryListPageResponse) { }
#pragma warning restore CS8618

    public SecurityHistoryListPageResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SecurityHistoryListPageResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SecurityHistoryListPageResponseFromRaw.FromRawUnchecked"/>
    public static SecurityHistoryListPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public SecurityHistoryListPageResponse(IReadOnlyList<AuditEntry> items)
        : this()
    {
        this.Items = items;
    }
}

class SecurityHistoryListPageResponseFromRaw : IFromRawJson<SecurityHistoryListPageResponse>
{
    /// <inheritdoc/>
    public SecurityHistoryListPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SecurityHistoryListPageResponse.FromRawUnchecked(rawData);
}
