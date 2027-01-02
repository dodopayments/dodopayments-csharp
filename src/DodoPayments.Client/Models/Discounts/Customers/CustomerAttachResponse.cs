using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;

namespace DodoPayments.Client.Models.Discounts.Customers;

[JsonConverter(typeof(JsonModelConverter<CustomerAttachResponse, CustomerAttachResponseFromRaw>))]
public sealed record class CustomerAttachResponse : JsonModel
{
    public required IReadOnlyList<DiscountCustomer> Items
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<DiscountCustomer>>("items");
        }
        init
        {
            this._rawData.Set<ImmutableArray<DiscountCustomer>>(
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

    public CustomerAttachResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CustomerAttachResponse(CustomerAttachResponse customerAttachResponse)
        : base(customerAttachResponse) { }
#pragma warning restore CS8618

    public CustomerAttachResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CustomerAttachResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CustomerAttachResponseFromRaw.FromRawUnchecked"/>
    public static CustomerAttachResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public CustomerAttachResponse(IReadOnlyList<DiscountCustomer> items)
        : this()
    {
        this.Items = items;
    }
}

class CustomerAttachResponseFromRaw : IFromRawJson<CustomerAttachResponse>
{
    /// <inheritdoc/>
    public CustomerAttachResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CustomerAttachResponse.FromRawUnchecked(rawData);
}
