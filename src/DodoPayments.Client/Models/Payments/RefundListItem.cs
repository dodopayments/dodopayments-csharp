using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.Refunds;
using Misc = DodoPayments.Client.Models.Misc;

namespace DodoPayments.Client.Models.Payments;

[JsonConverter(typeof(JsonModelConverter<RefundListItem, RefundListItemFromRaw>))]
public sealed record class RefundListItem : JsonModel
{
    /// <summary>
    /// The unique identifier of the business issuing the refund.
    /// </summary>
    public required string BusinessID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("business_id");
        }
        init { this._rawData.Set("business_id", value); }
    }

    /// <summary>
    /// The timestamp of when the refund was created in UTC.
    /// </summary>
    public required DateTimeOffset CreatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("created_at");
        }
        init { this._rawData.Set("created_at", value); }
    }

    /// <summary>
    /// If true the refund is a partial refund
    /// </summary>
    public required bool IsPartial
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("is_partial");
        }
        init { this._rawData.Set("is_partial", value); }
    }

    /// <summary>
    /// True when Dodo Payments made this refund automatically because of an Ethoca
    /// alert on the payment. An Ethoca alert refund is always a full refund.
    /// </summary>
    public required bool IsRefundedByEthoca
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("is_refunded_by_ethoca");
        }
        init { this._rawData.Set("is_refunded_by_ethoca", value); }
    }

    /// <summary>
    /// The unique identifier of the payment associated with the refund.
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
    /// The unique identifier of the refund.
    /// </summary>
    public required string RefundID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("refund_id");
        }
        init { this._rawData.Set("refund_id", value); }
    }

    /// <summary>
    /// The current status of the refund.
    /// </summary>
    public required ApiEnum<string, RefundStatus> Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, RefundStatus>>("status");
        }
        init { this._rawData.Set("status", value); }
    }

    /// <summary>
    /// The refunded amount.
    /// </summary>
    public int? Amount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("amount");
        }
        init { this._rawData.Set("amount", value); }
    }

    /// <summary>
    /// The currency of the refund, represented as an ISO 4217 currency code.
    /// </summary>
    public ApiEnum<string, Misc::Currency>? Currency
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, Misc::Currency>>("currency");
        }
        init { this._rawData.Set("currency", value); }
    }

    /// <summary>
    /// The reference number that the card network or the bank gives to the refund.
    /// The customer can give this number to their bank to trace the refund. It is
    /// null until the reference is available.
    /// </summary>
    public string? NetworkReference
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("network_reference");
        }
        init { this._rawData.Set("network_reference", value); }
    }

    /// <summary>
    /// The kind of `network_reference`: ARN, STAN or RRN.
    /// </summary>
    public ApiEnum<string, RefundNetworkReferenceType>? NetworkReferenceType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, RefundNetworkReferenceType>>(
                "network_reference_type"
            );
        }
        init { this._rawData.Set("network_reference_type", value); }
    }

    /// <summary>
    /// The time in UTC when `network_reference` became available. It is null when
    /// the reference is not available, or when it became available before this field existed.
    /// </summary>
    public DateTimeOffset? NetworkReferenceUpdatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("network_reference_updated_at");
        }
        init { this._rawData.Set("network_reference_updated_at", value); }
    }

    /// <summary>
    /// The reason provided for the refund, if any. Optional.
    /// </summary>
    public string? Reason
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("reason");
        }
        init { this._rawData.Set("reason", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.BusinessID;
        _ = this.CreatedAt;
        _ = this.IsPartial;
        _ = this.IsRefundedByEthoca;
        _ = this.PaymentID;
        _ = this.RefundID;
        this.Status.Validate();
        _ = this.Amount;
        this.Currency?.Validate();
        _ = this.NetworkReference;
        this.NetworkReferenceType?.Validate();
        _ = this.NetworkReferenceUpdatedAt;
        _ = this.Reason;
    }

    public RefundListItem() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public RefundListItem(RefundListItem refundListItem)
        : base(refundListItem) { }
#pragma warning restore CS8618

    public RefundListItem(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    RefundListItem(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="RefundListItemFromRaw.FromRawUnchecked"/>
    public static RefundListItem FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class RefundListItemFromRaw : IFromRawJson<RefundListItem>
{
    /// <inheritdoc/>
    public RefundListItem FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        RefundListItem.FromRawUnchecked(rawData);
}
