using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;

namespace DodoPayments.Client.Models.Discounts.Customers;

[JsonConverter(typeof(JsonModelConverter<DiscountCustomer, DiscountCustomerFromRaw>))]
public sealed record class DiscountCustomer : JsonModel
{
    public required string CustomerID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("customer_id");
        }
        init { this._rawData.Set("customer_id", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.CustomerID;
    }

    public DiscountCustomer() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public DiscountCustomer(DiscountCustomer discountCustomer)
        : base(discountCustomer) { }
#pragma warning restore CS8618

    public DiscountCustomer(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    DiscountCustomer(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="DiscountCustomerFromRaw.FromRawUnchecked"/>
    public static DiscountCustomer FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public DiscountCustomer(string customerID)
        : this()
    {
        this.CustomerID = customerID;
    }
}

class DiscountCustomerFromRaw : IFromRawJson<DiscountCustomer>
{
    /// <inheritdoc/>
    public DiscountCustomer FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        DiscountCustomer.FromRawUnchecked(rawData);
}
