using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;
using Payments = DodoPayments.Client.Models.Payments;

namespace DodoPayments.Client.Models.Discounts;

/// <summary>
/// The open holds of a discount code, newest first, a maximum of 100.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        DiscountRetrieveReservationsResponse,
        DiscountRetrieveReservationsResponseFromRaw
    >)
)]
public sealed record class DiscountRetrieveReservationsResponse : JsonModel
{
    /// <summary>
    /// Unpaid payments that hold one use of the code each.
    /// </summary>
    public required IReadOnlyList<Item> Items
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<Item>>("items");
        }
        init
        {
            this._rawData.Set<ImmutableArray<Item>>(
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

    public DiscountRetrieveReservationsResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public DiscountRetrieveReservationsResponse(
        DiscountRetrieveReservationsResponse discountRetrieveReservationsResponse
    )
        : base(discountRetrieveReservationsResponse) { }
#pragma warning restore CS8618

    public DiscountRetrieveReservationsResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    DiscountRetrieveReservationsResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="DiscountRetrieveReservationsResponseFromRaw.FromRawUnchecked"/>
    public static DiscountRetrieveReservationsResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public DiscountRetrieveReservationsResponse(IReadOnlyList<Item> items)
        : this()
    {
        this.Items = items;
    }
}

class DiscountRetrieveReservationsResponseFromRaw
    : IFromRawJson<DiscountRetrieveReservationsResponse>
{
    /// <inheritdoc/>
    public DiscountRetrieveReservationsResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => DiscountRetrieveReservationsResponse.FromRawUnchecked(rawData);
}

/// <summary>
/// One open reservation and the first subscription of its payment, if any.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<Item, ItemFromRaw>))]
public sealed record class Item : JsonModel
{
    public required DateTimeOffset CreatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("created_at");
        }
        init { this._rawData.Set("created_at", value); }
    }

    public required string CustomerID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("customer_id");
        }
        init { this._rawData.Set("customer_id", value); }
    }

    /// <summary>
    /// The hold ends at this time if the payment is still open.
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
    /// The payment that holds the use. Cancel it to free the use.
    /// </summary>
    public required string PaymentID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("payment_id");
        }
        init { this._rawData.Set("payment_id", value); }
    }

    /// <summary>
    /// The status of the payment. `null` before the provider call.
    /// </summary>
    public ApiEnum<string, Payments::IntentStatus>? PaymentStatus
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, Payments::IntentStatus>>(
                "payment_status"
            );
        }
        init { this._rawData.Set("payment_status", value); }
    }

    /// <summary>
    /// The subscription that has this payment as its first payment. Cancel the subscription
    /// to free the use.
    /// </summary>
    public string? SubscriptionID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("subscription_id");
        }
        init { this._rawData.Set("subscription_id", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.CreatedAt;
        _ = this.CustomerID;
        _ = this.ExpiresAt;
        _ = this.PaymentID;
        this.PaymentStatus?.Validate();
        _ = this.SubscriptionID;
    }

    public Item() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Item(Item item)
        : base(item) { }
#pragma warning restore CS8618

    public Item(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Item(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ItemFromRaw.FromRawUnchecked"/>
    public static Item FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ItemFromRaw : IFromRawJson<Item>
{
    /// <inheritdoc/>
    public Item FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Item.FromRawUnchecked(rawData);
}
