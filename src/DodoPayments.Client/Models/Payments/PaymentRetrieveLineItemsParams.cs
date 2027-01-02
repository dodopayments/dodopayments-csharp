using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text.Json;
using DodoPayments.Client.Core;
using Misc = DodoPayments.Client.Models.Misc;

namespace DodoPayments.Client.Models.Payments;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public record class PaymentRetrieveLineItemsParams : ParamsBase
{
    public string? PaymentID { get; init; }

    /// <summary>
    /// The currency of the amounts. It must be the currency that the customer paid
    /// in. Without it, the amounts are in the settlement currency.
    /// </summary>
    public ApiEnum<string, Misc::Currency>? Currency
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<ApiEnum<string, Misc::Currency>>("currency");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawQueryData.Set("currency", value);
        }
    }

    public PaymentRetrieveLineItemsParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public PaymentRetrieveLineItemsParams(
        PaymentRetrieveLineItemsParams paymentRetrieveLineItemsParams
    )
        : base(paymentRetrieveLineItemsParams)
    {
        this.PaymentID = paymentRetrieveLineItemsParams.PaymentID;
    }
#pragma warning restore CS8618

    public PaymentRetrieveLineItemsParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    PaymentRetrieveLineItemsParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        string paymentID
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this.PaymentID = paymentID;
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static PaymentRetrieveLineItemsParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        string paymentID
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            paymentID
        );
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(
                new Dictionary<string, JsonElement>()
                {
                    ["PaymentID"] = JsonSerializer.SerializeToElement(this.PaymentID),
                    ["HeaderData"] = FriendlyJsonPrinter.PrintValue(
                        JsonSerializer.SerializeToElement(this._rawHeaderData.Freeze())
                    ),
                    ["QueryData"] = FriendlyJsonPrinter.PrintValue(
                        JsonSerializer.SerializeToElement(this._rawQueryData.Freeze())
                    ),
                }
            ),
            ModelBase.ToStringSerializerOptions
        );

    public virtual bool Equals(PaymentRetrieveLineItemsParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return (this.PaymentID?.Equals(other.PaymentID) ?? other.PaymentID == null)
            && this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData);
    }

    public override Uri Url(ClientOptions options)
    {
        return new UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/')
                + string.Format(
                    "/payments/{0}/line-items",
                    ParamsBase.PathSegment(nameof(this.PaymentID), this.PaymentID)
                )
        )
        {
            Query = this.QueryString(options),
        }.Uri;
    }

    internal override void AddHeadersToRequest(HttpRequestMessage request, ClientOptions options)
    {
        ParamsBase.AddDefaultHeaders(request, options);
        foreach (var item in this.RawHeaderData)
        {
            ParamsBase.AddHeaderElementToRequest(request, item.Key, item.Value);
        }
    }

    public override int GetHashCode()
    {
        return 0;
    }
}
