using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;

namespace DodoPayments.Client.Models.Entitlements.Grants;

[JsonConverter(
    typeof(JsonModelConverter<GrantListAllPageResponse, GrantListAllPageResponseFromRaw>)
)]
public sealed record class GrantListAllPageResponse : JsonModel
{
    public required IReadOnlyList<EntitlementGrant> Items
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<EntitlementGrant>>("items");
        }
        init
        {
            this._rawData.Set<ImmutableArray<EntitlementGrant>>(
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

    public GrantListAllPageResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public GrantListAllPageResponse(GrantListAllPageResponse grantListAllPageResponse)
        : base(grantListAllPageResponse) { }
#pragma warning restore CS8618

    public GrantListAllPageResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    GrantListAllPageResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="GrantListAllPageResponseFromRaw.FromRawUnchecked"/>
    public static GrantListAllPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public GrantListAllPageResponse(IReadOnlyList<EntitlementGrant> items)
        : this()
    {
        this.Items = items;
    }
}

class GrantListAllPageResponseFromRaw : IFromRawJson<GrantListAllPageResponse>
{
    /// <inheritdoc/>
    public GrantListAllPageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => GrantListAllPageResponse.FromRawUnchecked(rawData);
}
