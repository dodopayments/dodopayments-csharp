using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;

namespace DodoPayments.Client.Models.Disputes;

[JsonConverter(typeof(JsonModelConverter<DisputeListResponse, DisputeListResponseFromRaw>))]
public sealed record class DisputeListResponse : JsonModel
{
    /// <summary>
    /// The amount involved in the dispute, represented as a string to accommodate precision.
    /// </summary>
    public required string Amount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("amount");
        }
        init { this._rawData.Set("amount", value); }
    }

    /// <summary>
    /// The unique identifier of the business involved in the dispute.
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
    /// The timestamp of when the dispute was created, in UTC.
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
    /// The currency of the disputed amount, represented as an ISO 4217 currency code.
    /// </summary>
    public required string Currency
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("currency");
        }
        init { this._rawData.Set("currency", value); }
    }

    /// <summary>
    /// The unique identifier of the dispute.
    /// </summary>
    public required string DisputeID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("dispute_id");
        }
        init { this._rawData.Set("dispute_id", value); }
    }

    /// <summary>
    /// The current stage of the dispute process.
    /// </summary>
    public required ApiEnum<string, DisputeDisputeStage> DisputeStage
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, DisputeDisputeStage>>(
                "dispute_stage"
            );
        }
        init { this._rawData.Set("dispute_stage", value); }
    }

    /// <summary>
    /// The current status of the dispute.
    /// </summary>
    public required ApiEnum<string, DisputeDisputeStatus> DisputeStatus
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, DisputeDisputeStatus>>(
                "dispute_status"
            );
        }
        init { this._rawData.Set("dispute_status", value); }
    }

    /// <summary>
    /// The unique identifier of the payment associated with the dispute.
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
    /// Which processor handled the underlying payment. `stripe` / `adyen` for BYOP
    /// routes (the merchant's own payment connector); `dodo` for everything Dodo
    /// processed itself.
    /// </summary>
    public required ApiEnum<string, DisputeListResponsePaymentProvider> PaymentProvider
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, DisputeListResponsePaymentProvider>
            >("payment_provider");
        }
        init { this._rawData.Set("payment_provider", value); }
    }

    /// <summary>
    /// The time by which the merchant must respond to the dispute, in UTC. An open
    /// dispute that has no response by this time is accepted.
    /// </summary>
    public required DateTimeOffset RespondBy
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("respond_by");
        }
        init { this._rawData.Set("respond_by", value); }
    }

    /// <summary>
    /// The email of the customer who filed the dispute. Null when the dispute has
    /// no customer.
    /// </summary>
    public string? CustomerEmail
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("customer_email");
        }
        init { this._rawData.Set("customer_email", value); }
    }

    /// <summary>
    /// The last save of the draft evidence of the merchant. Null when the dispute
    /// has no draft.
    /// </summary>
    public DateTimeOffset? DraftUpdatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("draft_updated_at");
        }
        init { this._rawData.Set("draft_updated_at", value); }
    }

    /// <summary>
    /// Whether the dispute was resolved by Rapid Dispute Resolution
    /// </summary>
    public bool? IsResolvedByRdr
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("is_resolved_by_rdr");
        }
        init { this._rawData.Set("is_resolved_by_rdr", value); }
    }

    /// <summary>
    /// The card network that has the reason code in its code list, for example `visa`
    /// or `upi`. If no list has the code, this is the network of the payment.
    /// </summary>
    public string? Network
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("network");
        }
        init { this._rawData.Set("network", value); }
    }

    /// <summary>
    /// The reason code that the card network gave to the dispute, for example `10.4`.
    /// </summary>
    public string? NetworkReasonCode
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("network_reason_code");
        }
        init { this._rawData.Set("network_reason_code", value); }
    }

    /// <summary>
    /// A short name for the dispute reason, for example "Fraud: card-absent transaction".
    /// </summary>
    public string? ReasonTitle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("reason_title");
        }
        init { this._rawData.Set("reason_title", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Amount;
        _ = this.BusinessID;
        _ = this.CreatedAt;
        _ = this.Currency;
        _ = this.DisputeID;
        this.DisputeStage.Validate();
        this.DisputeStatus.Validate();
        _ = this.PaymentID;
        this.PaymentProvider.Validate();
        _ = this.RespondBy;
        _ = this.CustomerEmail;
        _ = this.DraftUpdatedAt;
        _ = this.IsResolvedByRdr;
        _ = this.Network;
        _ = this.NetworkReasonCode;
        _ = this.ReasonTitle;
    }

    public DisputeListResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public DisputeListResponse(DisputeListResponse disputeListResponse)
        : base(disputeListResponse) { }
#pragma warning restore CS8618

    public DisputeListResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    DisputeListResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="DisputeListResponseFromRaw.FromRawUnchecked"/>
    public static DisputeListResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class DisputeListResponseFromRaw : IFromRawJson<DisputeListResponse>
{
    /// <inheritdoc/>
    public DisputeListResponse FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        DisputeListResponse.FromRawUnchecked(rawData);
}

/// <summary>
/// Which processor handled the underlying payment. `stripe` / `adyen` for BYOP routes
/// (the merchant's own payment connector); `dodo` for everything Dodo processed itself.
/// </summary>
[JsonConverter(typeof(DisputeListResponsePaymentProviderConverter))]
public enum DisputeListResponsePaymentProvider
{
    Stripe,
    Adyen,
    Dodo,
}

sealed class DisputeListResponsePaymentProviderConverter
    : JsonConverter<DisputeListResponsePaymentProvider>
{
    public override DisputeListResponsePaymentProvider Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "stripe" => DisputeListResponsePaymentProvider.Stripe,
            "adyen" => DisputeListResponsePaymentProvider.Adyen,
            "dodo" => DisputeListResponsePaymentProvider.Dodo,
            _ => (DisputeListResponsePaymentProvider)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        DisputeListResponsePaymentProvider value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                DisputeListResponsePaymentProvider.Stripe => "stripe",
                DisputeListResponsePaymentProvider.Adyen => "adyen",
                DisputeListResponsePaymentProvider.Dodo => "dodo",
                _ => throw new DodoPaymentsInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
