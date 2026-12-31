using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;
using DodoPayments.Client.Models.Misc;
using DodoPayments.Client.Models.Payments;

namespace DodoPayments.Client.Models.Disputes;

[JsonConverter(typeof(JsonModelConverter<GetDispute, GetDisputeFromRaw>))]
public sealed record class GetDispute : JsonModel
{
    /// <summary>
    /// The policy links that the customer accepted, one item for each brand.
    /// </summary>
    public required IReadOnlyList<AcceptedPolicy> AcceptedPolicies
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<AcceptedPolicy>>(
                "accepted_policies"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<AcceptedPolicy>>(
                "accepted_policies",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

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
    /// Brand id this dispute belongs to
    /// </summary>
    public required string BrandID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("brand_id");
        }
        init { this._rawData.Set("brand_id", value); }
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
    /// The customer who filed the dispute
    /// </summary>
    public required CustomerLimitedDetails Customer
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<CustomerLimitedDetails>("customer");
        }
        init { this._rawData.Set("customer", value); }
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
    public required ApiEnum<
        string,
        global::DodoPayments.Client.Models.Disputes.PaymentProvider
    > PaymentProvider
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, global::DodoPayments.Client.Models.Disputes.PaymentProvider>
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
    /// Dodo's fee for this dispute, net of reversals. It changes when the dispute
    /// is resolved through Visa RDR. Null when no fee applies.
    /// </summary>
    public FeeAmount? Fee
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<FeeAmount>("fee");
        }
        init { this._rawData.Set("fee", value); }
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
    /// Reason for the dispute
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

    /// <summary>
    /// Remarks
    /// </summary>
    public string? Remarks
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("remarks");
        }
        init { this._rawData.Set("remarks", value); }
    }

    /// <summary>
    /// The time when the customer accepted the policy links of the merchant at checkout.
    /// For a payment of a subscription, this is the acceptance of the first payment.
    /// Null when the customer accepted no policy links.
    /// </summary>
    public DateTimeOffset? TermsAcceptedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("terms_accepted_at");
        }
        init { this._rawData.Set("terms_accepted_at", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.AcceptedPolicies)
        {
            item.Validate();
        }
        _ = this.Amount;
        _ = this.BrandID;
        _ = this.BusinessID;
        _ = this.CreatedAt;
        _ = this.Currency;
        this.Customer.Validate();
        _ = this.DisputeID;
        this.DisputeStage.Validate();
        this.DisputeStatus.Validate();
        _ = this.PaymentID;
        this.PaymentProvider.Validate();
        _ = this.RespondBy;
        _ = this.DraftUpdatedAt;
        this.Fee?.Validate();
        _ = this.IsResolvedByRdr;
        _ = this.Network;
        _ = this.NetworkReasonCode;
        _ = this.Reason;
        _ = this.ReasonTitle;
        _ = this.Remarks;
        _ = this.TermsAcceptedAt;
    }

    public GetDispute() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public GetDispute(GetDispute getDispute)
        : base(getDispute) { }
#pragma warning restore CS8618

    public GetDispute(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    GetDispute(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="GetDisputeFromRaw.FromRawUnchecked"/>
    public static GetDispute FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class GetDisputeFromRaw : IFromRawJson<GetDispute>
{
    /// <inheritdoc/>
    public GetDispute FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        GetDispute.FromRawUnchecked(rawData);
}

/// <summary>
/// Which processor handled the underlying payment. `stripe` / `adyen` for BYOP routes
/// (the merchant's own payment connector); `dodo` for everything Dodo processed itself.
/// </summary>
[JsonConverter(typeof(global::DodoPayments.Client.Models.Disputes.PaymentProviderConverter))]
public enum PaymentProvider
{
    Stripe,
    Adyen,
    Dodo,
}

sealed class PaymentProviderConverter
    : JsonConverter<global::DodoPayments.Client.Models.Disputes.PaymentProvider>
{
    public override global::DodoPayments.Client.Models.Disputes.PaymentProvider Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "stripe" => global::DodoPayments.Client.Models.Disputes.PaymentProvider.Stripe,
            "adyen" => global::DodoPayments.Client.Models.Disputes.PaymentProvider.Adyen,
            "dodo" => global::DodoPayments.Client.Models.Disputes.PaymentProvider.Dodo,
            _ => (global::DodoPayments.Client.Models.Disputes.PaymentProvider)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        global::DodoPayments.Client.Models.Disputes.PaymentProvider value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                global::DodoPayments.Client.Models.Disputes.PaymentProvider.Stripe => "stripe",
                global::DodoPayments.Client.Models.Disputes.PaymentProvider.Adyen => "adyen",
                global::DodoPayments.Client.Models.Disputes.PaymentProvider.Dodo => "dodo",
                _ => throw new DodoPaymentsInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
