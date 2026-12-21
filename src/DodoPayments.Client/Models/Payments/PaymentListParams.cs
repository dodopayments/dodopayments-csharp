using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;

namespace DodoPayments.Client.Models.Payments;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public record class PaymentListParams : ParamsBase
{
    /// <summary>
    /// Filter by the billing country. Each payment in the list has one of these countries.
    /// </summary>
    public IReadOnlyList<ApiEnum<string, BillingCountry>>? BillingCountry
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<
                ImmutableArray<ApiEnum<string, BillingCountry>>
            >("billing_country");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawQueryData.Set<ImmutableArray<ApiEnum<string, BillingCountry>>?>(
                "billing_country",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// filter by Brand id
    /// </summary>
    public string? BrandID
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<string>("brand_id");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawQueryData.Set("brand_id", value);
        }
    }

    /// <summary>
    /// Filter by the card network, for example `Visa` or `Mastercard`. The filter
    /// ignores the case of letters. Each payment in the list has one of these networks.
    /// </summary>
    public IReadOnlyList<string>? CardNetwork
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<ImmutableArray<string>>("card_network");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawQueryData.Set<ImmutableArray<string>?>(
                "card_network",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Get events after this created time
    /// </summary>
    public DateTimeOffset? CreatedAtGte
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<DateTimeOffset>("created_at_gte");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawQueryData.Set("created_at_gte", value);
        }
    }

    /// <summary>
    /// Get events created before this time
    /// </summary>
    public DateTimeOffset? CreatedAtLte
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<DateTimeOffset>("created_at_lte");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawQueryData.Set("created_at_lte", value);
        }
    }

    /// <summary>
    /// Filter by currency
    /// </summary>
    public ApiEnum<string, Currency>? Currency
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<ApiEnum<string, Currency>>("currency");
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

    /// <summary>
    /// Filter by customer id
    /// </summary>
    public string? CustomerID
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<string>("customer_id");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawQueryData.Set("customer_id", value);
        }
    }

    /// <summary>
    /// With `true`, the list has only the payments with a minimum of one dispute.
    /// With `false`, the list has only the payments with no dispute.
    /// </summary>
    public bool? HasDispute
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<bool>("has_dispute");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawQueryData.Set("has_dispute", value);
        }
    }

    /// <summary>
    /// With `true`, the list has only the payments with a minimum of one succeeded
    /// refund. With `false`, the list has only the payments with no succeeded refund.
    /// </summary>
    public bool? HasRefund
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<bool>("has_refund");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawQueryData.Set("has_refund", value);
        }
    }

    /// <summary>
    /// Page number default is 0. Capped to bound OFFSET-based deep pagination, which
    /// forces Postgres to scan and discard every preceding row.
    /// </summary>
    public int? PageNumber
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<int>("page_number");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawQueryData.Set("page_number", value);
        }
    }

    /// <summary>
    /// Page size default is 10 max is 100
    /// </summary>
    public int? PageSize
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<int>("page_size");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawQueryData.Set("page_size", value);
        }
    }

    /// <summary>
    /// Filter by the payment method type, for example `credit`, `apple_pay` or `upi_collect`.
    /// Each payment in the list has one of these types.
    /// </summary>
    public IReadOnlyList<string>? PaymentMethodType
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<ImmutableArray<string>>(
                "payment_method_type"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawQueryData.Set<ImmutableArray<string>?>(
                "payment_method_type",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Filter by product id
    /// </summary>
    public string? ProductID
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<string>("product_id");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawQueryData.Set("product_id", value);
        }
    }

    /// <summary>
    /// Find the payments that contain this text in the payment id, the metadata,
    /// or the id, name or email of the customer. The text has 3 to 100 characters.
    /// </summary>
    public string? Q
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<string>("q");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawQueryData.Set("q", value);
        }
    }

    /// <summary>
    /// The field that sets the order of the list. The default is `created_at`. With
    /// no `currency` filter, `amount` compares the stored USD equivalent of each
    /// payment, at the exchange rate on the payment date. Thus two payments in one
    /// currency can be in a different order than their `total_amount`, because the
    /// rates on their dates are different. For some adaptive pricing payments, the
    /// stored value does not include the adaptive pricing fee. With a `currency`
    /// filter, `amount` compares `total_amount`. Payments with the same value are
    /// in `created_at` order, then in `payment_id` order. These orders also follow `sort_order`.
    /// </summary>
    public ApiEnum<string, SortBy>? SortBy
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<ApiEnum<string, SortBy>>("sort_by");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawQueryData.Set("sort_by", value);
        }
    }

    /// <summary>
    /// The direction of the sort. The default is `desc`.
    /// </summary>
    public ApiEnum<string, SortOrder>? SortOrder
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<ApiEnum<string, SortOrder>>("sort_order");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawQueryData.Set("sort_order", value);
        }
    }

    /// <summary>
    /// Filter by status
    /// </summary>
    public ApiEnum<string, Status>? Status
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<ApiEnum<string, Status>>("status");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawQueryData.Set("status", value);
        }
    }

    /// <summary>
    /// Filter by more than one status. Each payment in the list has one of these
    /// statuses. With `status`, each payment must also have that status.
    /// </summary>
    public IReadOnlyList<ApiEnum<string, PaymentListParamsStatus>>? Statuses
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<
                ImmutableArray<ApiEnum<string, PaymentListParamsStatus>>
            >("statuses");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawQueryData.Set<ImmutableArray<ApiEnum<string, PaymentListParamsStatus>>?>(
                "statuses",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Filter by subscription id
    /// </summary>
    public string? SubscriptionID
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<string>("subscription_id");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawQueryData.Set("subscription_id", value);
        }
    }

    /// <summary>
    /// Get the payments with a `total_amount` that is equal to or more than this
    /// value, in the smallest unit of the payment currency.
    /// </summary>
    public long? TotalAmountGte
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<long>("total_amount_gte");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawQueryData.Set("total_amount_gte", value);
        }
    }

    /// <summary>
    /// Get the payments with a `total_amount` that is equal to or less than this
    /// value, in the smallest unit of the payment currency.
    /// </summary>
    public long? TotalAmountLte
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<long>("total_amount_lte");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawQueryData.Set("total_amount_lte", value);
        }
    }

    public PaymentListParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public PaymentListParams(PaymentListParams paymentListParams)
        : base(paymentListParams) { }
#pragma warning restore CS8618

    public PaymentListParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    PaymentListParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static PaymentListParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData)
        );
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(
                new Dictionary<string, JsonElement>()
                {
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

    public virtual bool Equals(PaymentListParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData);
    }

    public override Uri Url(ClientOptions options)
    {
        return new UriBuilder(options.BaseUrl.ToString().TrimEnd('/') + "/payments")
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

/// <summary>
/// ISO country code alpha2 variant
/// </summary>
[JsonConverter(typeof(BillingCountryConverter))]
public enum BillingCountry
{
    Af,
    Ax,
    Al,
    Dz,
    As,
    Ad,
    Ao,
    AI,
    Aq,
    Ag,
    Ar,
    Am,
    Aw,
    Au,
    At,
    Az,
    Bs,
    Bh,
    Bd,
    Bb,
    By,
    Be,
    Bz,
    Bj,
    Bm,
    Bt,
    Bo,
    Bq,
    Ba,
    Bw,
    Bv,
    Br,
    Io,
    Bn,
    Bg,
    Bf,
    Bi,
    Kh,
    Cm,
    Ca,
    Cv,
    Ky,
    Cf,
    Td,
    Cl,
    Cn,
    Cx,
    Cc,
    Co,
    Km,
    Cg,
    Cd,
    Ck,
    Cr,
    Ci,
    Hr,
    Cu,
    Cw,
    Cy,
    Cz,
    Dk,
    Dj,
    Dm,
    Do,
    Ec,
    Eg,
    Sv,
    Gq,
    Er,
    Ee,
    Et,
    Fk,
    Fo,
    Fj,
    Fi,
    Fr,
    Gf,
    Pf,
    Tf,
    Ga,
    Gm,
    Ge,
    De,
    Gh,
    Gi,
    Gr,
    Gl,
    Gd,
    Gp,
    Gu,
    Gt,
    Gg,
    Gn,
    Gw,
    Gy,
    Ht,
    Hm,
    Va,
    Hn,
    Hk,
    Hu,
    Is,
    In,
    ID,
    Ir,
    Iq,
    Ie,
    Im,
    Il,
    It,
    Jm,
    Jp,
    Je,
    Jo,
    Kz,
    Ke,
    Ki,
    Kp,
    Kr,
    Kw,
    Kg,
    La,
    Lv,
    Lb,
    Ls,
    Lr,
    Ly,
    Li,
    Lt,
    Lu,
    Mo,
    Mk,
    Mg,
    Mw,
    My,
    Mv,
    Ml,
    Mt,
    Mh,
    Mq,
    Mr,
    Mu,
    Yt,
    Mx,
    Fm,
    Md,
    Mc,
    Mn,
    Me,
    Ms,
    Ma,
    Mz,
    Mm,
    Na,
    Nr,
    Np,
    Nl,
    Nc,
    Nz,
    Ni,
    Ne,
    Ng,
    Nu,
    Nf,
    Mp,
    No,
    Om,
    Pk,
    Pw,
    Ps,
    Pa,
    Pg,
    Py,
    Pe,
    Ph,
    Pn,
    Pl,
    Pt,
    Pr,
    Qa,
    Re,
    Ro,
    Ru,
    Rw,
    Bl,
    Sh,
    Kn,
    Lc,
    Mf,
    Pm,
    Vc,
    Ws,
    Sm,
    St,
    Sa,
    Sn,
    Rs,
    Sc,
    Sl,
    Sg,
    Sx,
    Sk,
    Si,
    Sb,
    So,
    Za,
    Gs,
    SS,
    Es,
    Lk,
    Sd,
    Sr,
    Sj,
    Sz,
    Se,
    Ch,
    Sy,
    Tw,
    Tj,
    Tz,
    Th,
    Tl,
    Tg,
    Tk,
    To,
    Tt,
    Tn,
    Tr,
    Tm,
    Tc,
    Tv,
    Ug,
    Ua,
    Ae,
    GB,
    Um,
    Us,
    Uy,
    Uz,
    Vu,
    Ve,
    Vn,
    Vg,
    Vi,
    Wf,
    Eh,
    Ye,
    Zm,
    Zw,
}

sealed class BillingCountryConverter : JsonConverter<BillingCountry>
{
    public override BillingCountry Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "AF" => BillingCountry.Af,
            "AX" => BillingCountry.Ax,
            "AL" => BillingCountry.Al,
            "DZ" => BillingCountry.Dz,
            "AS" => BillingCountry.As,
            "AD" => BillingCountry.Ad,
            "AO" => BillingCountry.Ao,
            "AI" => BillingCountry.AI,
            "AQ" => BillingCountry.Aq,
            "AG" => BillingCountry.Ag,
            "AR" => BillingCountry.Ar,
            "AM" => BillingCountry.Am,
            "AW" => BillingCountry.Aw,
            "AU" => BillingCountry.Au,
            "AT" => BillingCountry.At,
            "AZ" => BillingCountry.Az,
            "BS" => BillingCountry.Bs,
            "BH" => BillingCountry.Bh,
            "BD" => BillingCountry.Bd,
            "BB" => BillingCountry.Bb,
            "BY" => BillingCountry.By,
            "BE" => BillingCountry.Be,
            "BZ" => BillingCountry.Bz,
            "BJ" => BillingCountry.Bj,
            "BM" => BillingCountry.Bm,
            "BT" => BillingCountry.Bt,
            "BO" => BillingCountry.Bo,
            "BQ" => BillingCountry.Bq,
            "BA" => BillingCountry.Ba,
            "BW" => BillingCountry.Bw,
            "BV" => BillingCountry.Bv,
            "BR" => BillingCountry.Br,
            "IO" => BillingCountry.Io,
            "BN" => BillingCountry.Bn,
            "BG" => BillingCountry.Bg,
            "BF" => BillingCountry.Bf,
            "BI" => BillingCountry.Bi,
            "KH" => BillingCountry.Kh,
            "CM" => BillingCountry.Cm,
            "CA" => BillingCountry.Ca,
            "CV" => BillingCountry.Cv,
            "KY" => BillingCountry.Ky,
            "CF" => BillingCountry.Cf,
            "TD" => BillingCountry.Td,
            "CL" => BillingCountry.Cl,
            "CN" => BillingCountry.Cn,
            "CX" => BillingCountry.Cx,
            "CC" => BillingCountry.Cc,
            "CO" => BillingCountry.Co,
            "KM" => BillingCountry.Km,
            "CG" => BillingCountry.Cg,
            "CD" => BillingCountry.Cd,
            "CK" => BillingCountry.Ck,
            "CR" => BillingCountry.Cr,
            "CI" => BillingCountry.Ci,
            "HR" => BillingCountry.Hr,
            "CU" => BillingCountry.Cu,
            "CW" => BillingCountry.Cw,
            "CY" => BillingCountry.Cy,
            "CZ" => BillingCountry.Cz,
            "DK" => BillingCountry.Dk,
            "DJ" => BillingCountry.Dj,
            "DM" => BillingCountry.Dm,
            "DO" => BillingCountry.Do,
            "EC" => BillingCountry.Ec,
            "EG" => BillingCountry.Eg,
            "SV" => BillingCountry.Sv,
            "GQ" => BillingCountry.Gq,
            "ER" => BillingCountry.Er,
            "EE" => BillingCountry.Ee,
            "ET" => BillingCountry.Et,
            "FK" => BillingCountry.Fk,
            "FO" => BillingCountry.Fo,
            "FJ" => BillingCountry.Fj,
            "FI" => BillingCountry.Fi,
            "FR" => BillingCountry.Fr,
            "GF" => BillingCountry.Gf,
            "PF" => BillingCountry.Pf,
            "TF" => BillingCountry.Tf,
            "GA" => BillingCountry.Ga,
            "GM" => BillingCountry.Gm,
            "GE" => BillingCountry.Ge,
            "DE" => BillingCountry.De,
            "GH" => BillingCountry.Gh,
            "GI" => BillingCountry.Gi,
            "GR" => BillingCountry.Gr,
            "GL" => BillingCountry.Gl,
            "GD" => BillingCountry.Gd,
            "GP" => BillingCountry.Gp,
            "GU" => BillingCountry.Gu,
            "GT" => BillingCountry.Gt,
            "GG" => BillingCountry.Gg,
            "GN" => BillingCountry.Gn,
            "GW" => BillingCountry.Gw,
            "GY" => BillingCountry.Gy,
            "HT" => BillingCountry.Ht,
            "HM" => BillingCountry.Hm,
            "VA" => BillingCountry.Va,
            "HN" => BillingCountry.Hn,
            "HK" => BillingCountry.Hk,
            "HU" => BillingCountry.Hu,
            "IS" => BillingCountry.Is,
            "IN" => BillingCountry.In,
            "ID" => BillingCountry.ID,
            "IR" => BillingCountry.Ir,
            "IQ" => BillingCountry.Iq,
            "IE" => BillingCountry.Ie,
            "IM" => BillingCountry.Im,
            "IL" => BillingCountry.Il,
            "IT" => BillingCountry.It,
            "JM" => BillingCountry.Jm,
            "JP" => BillingCountry.Jp,
            "JE" => BillingCountry.Je,
            "JO" => BillingCountry.Jo,
            "KZ" => BillingCountry.Kz,
            "KE" => BillingCountry.Ke,
            "KI" => BillingCountry.Ki,
            "KP" => BillingCountry.Kp,
            "KR" => BillingCountry.Kr,
            "KW" => BillingCountry.Kw,
            "KG" => BillingCountry.Kg,
            "LA" => BillingCountry.La,
            "LV" => BillingCountry.Lv,
            "LB" => BillingCountry.Lb,
            "LS" => BillingCountry.Ls,
            "LR" => BillingCountry.Lr,
            "LY" => BillingCountry.Ly,
            "LI" => BillingCountry.Li,
            "LT" => BillingCountry.Lt,
            "LU" => BillingCountry.Lu,
            "MO" => BillingCountry.Mo,
            "MK" => BillingCountry.Mk,
            "MG" => BillingCountry.Mg,
            "MW" => BillingCountry.Mw,
            "MY" => BillingCountry.My,
            "MV" => BillingCountry.Mv,
            "ML" => BillingCountry.Ml,
            "MT" => BillingCountry.Mt,
            "MH" => BillingCountry.Mh,
            "MQ" => BillingCountry.Mq,
            "MR" => BillingCountry.Mr,
            "MU" => BillingCountry.Mu,
            "YT" => BillingCountry.Yt,
            "MX" => BillingCountry.Mx,
            "FM" => BillingCountry.Fm,
            "MD" => BillingCountry.Md,
            "MC" => BillingCountry.Mc,
            "MN" => BillingCountry.Mn,
            "ME" => BillingCountry.Me,
            "MS" => BillingCountry.Ms,
            "MA" => BillingCountry.Ma,
            "MZ" => BillingCountry.Mz,
            "MM" => BillingCountry.Mm,
            "NA" => BillingCountry.Na,
            "NR" => BillingCountry.Nr,
            "NP" => BillingCountry.Np,
            "NL" => BillingCountry.Nl,
            "NC" => BillingCountry.Nc,
            "NZ" => BillingCountry.Nz,
            "NI" => BillingCountry.Ni,
            "NE" => BillingCountry.Ne,
            "NG" => BillingCountry.Ng,
            "NU" => BillingCountry.Nu,
            "NF" => BillingCountry.Nf,
            "MP" => BillingCountry.Mp,
            "NO" => BillingCountry.No,
            "OM" => BillingCountry.Om,
            "PK" => BillingCountry.Pk,
            "PW" => BillingCountry.Pw,
            "PS" => BillingCountry.Ps,
            "PA" => BillingCountry.Pa,
            "PG" => BillingCountry.Pg,
            "PY" => BillingCountry.Py,
            "PE" => BillingCountry.Pe,
            "PH" => BillingCountry.Ph,
            "PN" => BillingCountry.Pn,
            "PL" => BillingCountry.Pl,
            "PT" => BillingCountry.Pt,
            "PR" => BillingCountry.Pr,
            "QA" => BillingCountry.Qa,
            "RE" => BillingCountry.Re,
            "RO" => BillingCountry.Ro,
            "RU" => BillingCountry.Ru,
            "RW" => BillingCountry.Rw,
            "BL" => BillingCountry.Bl,
            "SH" => BillingCountry.Sh,
            "KN" => BillingCountry.Kn,
            "LC" => BillingCountry.Lc,
            "MF" => BillingCountry.Mf,
            "PM" => BillingCountry.Pm,
            "VC" => BillingCountry.Vc,
            "WS" => BillingCountry.Ws,
            "SM" => BillingCountry.Sm,
            "ST" => BillingCountry.St,
            "SA" => BillingCountry.Sa,
            "SN" => BillingCountry.Sn,
            "RS" => BillingCountry.Rs,
            "SC" => BillingCountry.Sc,
            "SL" => BillingCountry.Sl,
            "SG" => BillingCountry.Sg,
            "SX" => BillingCountry.Sx,
            "SK" => BillingCountry.Sk,
            "SI" => BillingCountry.Si,
            "SB" => BillingCountry.Sb,
            "SO" => BillingCountry.So,
            "ZA" => BillingCountry.Za,
            "GS" => BillingCountry.Gs,
            "SS" => BillingCountry.SS,
            "ES" => BillingCountry.Es,
            "LK" => BillingCountry.Lk,
            "SD" => BillingCountry.Sd,
            "SR" => BillingCountry.Sr,
            "SJ" => BillingCountry.Sj,
            "SZ" => BillingCountry.Sz,
            "SE" => BillingCountry.Se,
            "CH" => BillingCountry.Ch,
            "SY" => BillingCountry.Sy,
            "TW" => BillingCountry.Tw,
            "TJ" => BillingCountry.Tj,
            "TZ" => BillingCountry.Tz,
            "TH" => BillingCountry.Th,
            "TL" => BillingCountry.Tl,
            "TG" => BillingCountry.Tg,
            "TK" => BillingCountry.Tk,
            "TO" => BillingCountry.To,
            "TT" => BillingCountry.Tt,
            "TN" => BillingCountry.Tn,
            "TR" => BillingCountry.Tr,
            "TM" => BillingCountry.Tm,
            "TC" => BillingCountry.Tc,
            "TV" => BillingCountry.Tv,
            "UG" => BillingCountry.Ug,
            "UA" => BillingCountry.Ua,
            "AE" => BillingCountry.Ae,
            "GB" => BillingCountry.GB,
            "UM" => BillingCountry.Um,
            "US" => BillingCountry.Us,
            "UY" => BillingCountry.Uy,
            "UZ" => BillingCountry.Uz,
            "VU" => BillingCountry.Vu,
            "VE" => BillingCountry.Ve,
            "VN" => BillingCountry.Vn,
            "VG" => BillingCountry.Vg,
            "VI" => BillingCountry.Vi,
            "WF" => BillingCountry.Wf,
            "EH" => BillingCountry.Eh,
            "YE" => BillingCountry.Ye,
            "ZM" => BillingCountry.Zm,
            "ZW" => BillingCountry.Zw,
            _ => (BillingCountry)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        BillingCountry value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                BillingCountry.Af => "AF",
                BillingCountry.Ax => "AX",
                BillingCountry.Al => "AL",
                BillingCountry.Dz => "DZ",
                BillingCountry.As => "AS",
                BillingCountry.Ad => "AD",
                BillingCountry.Ao => "AO",
                BillingCountry.AI => "AI",
                BillingCountry.Aq => "AQ",
                BillingCountry.Ag => "AG",
                BillingCountry.Ar => "AR",
                BillingCountry.Am => "AM",
                BillingCountry.Aw => "AW",
                BillingCountry.Au => "AU",
                BillingCountry.At => "AT",
                BillingCountry.Az => "AZ",
                BillingCountry.Bs => "BS",
                BillingCountry.Bh => "BH",
                BillingCountry.Bd => "BD",
                BillingCountry.Bb => "BB",
                BillingCountry.By => "BY",
                BillingCountry.Be => "BE",
                BillingCountry.Bz => "BZ",
                BillingCountry.Bj => "BJ",
                BillingCountry.Bm => "BM",
                BillingCountry.Bt => "BT",
                BillingCountry.Bo => "BO",
                BillingCountry.Bq => "BQ",
                BillingCountry.Ba => "BA",
                BillingCountry.Bw => "BW",
                BillingCountry.Bv => "BV",
                BillingCountry.Br => "BR",
                BillingCountry.Io => "IO",
                BillingCountry.Bn => "BN",
                BillingCountry.Bg => "BG",
                BillingCountry.Bf => "BF",
                BillingCountry.Bi => "BI",
                BillingCountry.Kh => "KH",
                BillingCountry.Cm => "CM",
                BillingCountry.Ca => "CA",
                BillingCountry.Cv => "CV",
                BillingCountry.Ky => "KY",
                BillingCountry.Cf => "CF",
                BillingCountry.Td => "TD",
                BillingCountry.Cl => "CL",
                BillingCountry.Cn => "CN",
                BillingCountry.Cx => "CX",
                BillingCountry.Cc => "CC",
                BillingCountry.Co => "CO",
                BillingCountry.Km => "KM",
                BillingCountry.Cg => "CG",
                BillingCountry.Cd => "CD",
                BillingCountry.Ck => "CK",
                BillingCountry.Cr => "CR",
                BillingCountry.Ci => "CI",
                BillingCountry.Hr => "HR",
                BillingCountry.Cu => "CU",
                BillingCountry.Cw => "CW",
                BillingCountry.Cy => "CY",
                BillingCountry.Cz => "CZ",
                BillingCountry.Dk => "DK",
                BillingCountry.Dj => "DJ",
                BillingCountry.Dm => "DM",
                BillingCountry.Do => "DO",
                BillingCountry.Ec => "EC",
                BillingCountry.Eg => "EG",
                BillingCountry.Sv => "SV",
                BillingCountry.Gq => "GQ",
                BillingCountry.Er => "ER",
                BillingCountry.Ee => "EE",
                BillingCountry.Et => "ET",
                BillingCountry.Fk => "FK",
                BillingCountry.Fo => "FO",
                BillingCountry.Fj => "FJ",
                BillingCountry.Fi => "FI",
                BillingCountry.Fr => "FR",
                BillingCountry.Gf => "GF",
                BillingCountry.Pf => "PF",
                BillingCountry.Tf => "TF",
                BillingCountry.Ga => "GA",
                BillingCountry.Gm => "GM",
                BillingCountry.Ge => "GE",
                BillingCountry.De => "DE",
                BillingCountry.Gh => "GH",
                BillingCountry.Gi => "GI",
                BillingCountry.Gr => "GR",
                BillingCountry.Gl => "GL",
                BillingCountry.Gd => "GD",
                BillingCountry.Gp => "GP",
                BillingCountry.Gu => "GU",
                BillingCountry.Gt => "GT",
                BillingCountry.Gg => "GG",
                BillingCountry.Gn => "GN",
                BillingCountry.Gw => "GW",
                BillingCountry.Gy => "GY",
                BillingCountry.Ht => "HT",
                BillingCountry.Hm => "HM",
                BillingCountry.Va => "VA",
                BillingCountry.Hn => "HN",
                BillingCountry.Hk => "HK",
                BillingCountry.Hu => "HU",
                BillingCountry.Is => "IS",
                BillingCountry.In => "IN",
                BillingCountry.ID => "ID",
                BillingCountry.Ir => "IR",
                BillingCountry.Iq => "IQ",
                BillingCountry.Ie => "IE",
                BillingCountry.Im => "IM",
                BillingCountry.Il => "IL",
                BillingCountry.It => "IT",
                BillingCountry.Jm => "JM",
                BillingCountry.Jp => "JP",
                BillingCountry.Je => "JE",
                BillingCountry.Jo => "JO",
                BillingCountry.Kz => "KZ",
                BillingCountry.Ke => "KE",
                BillingCountry.Ki => "KI",
                BillingCountry.Kp => "KP",
                BillingCountry.Kr => "KR",
                BillingCountry.Kw => "KW",
                BillingCountry.Kg => "KG",
                BillingCountry.La => "LA",
                BillingCountry.Lv => "LV",
                BillingCountry.Lb => "LB",
                BillingCountry.Ls => "LS",
                BillingCountry.Lr => "LR",
                BillingCountry.Ly => "LY",
                BillingCountry.Li => "LI",
                BillingCountry.Lt => "LT",
                BillingCountry.Lu => "LU",
                BillingCountry.Mo => "MO",
                BillingCountry.Mk => "MK",
                BillingCountry.Mg => "MG",
                BillingCountry.Mw => "MW",
                BillingCountry.My => "MY",
                BillingCountry.Mv => "MV",
                BillingCountry.Ml => "ML",
                BillingCountry.Mt => "MT",
                BillingCountry.Mh => "MH",
                BillingCountry.Mq => "MQ",
                BillingCountry.Mr => "MR",
                BillingCountry.Mu => "MU",
                BillingCountry.Yt => "YT",
                BillingCountry.Mx => "MX",
                BillingCountry.Fm => "FM",
                BillingCountry.Md => "MD",
                BillingCountry.Mc => "MC",
                BillingCountry.Mn => "MN",
                BillingCountry.Me => "ME",
                BillingCountry.Ms => "MS",
                BillingCountry.Ma => "MA",
                BillingCountry.Mz => "MZ",
                BillingCountry.Mm => "MM",
                BillingCountry.Na => "NA",
                BillingCountry.Nr => "NR",
                BillingCountry.Np => "NP",
                BillingCountry.Nl => "NL",
                BillingCountry.Nc => "NC",
                BillingCountry.Nz => "NZ",
                BillingCountry.Ni => "NI",
                BillingCountry.Ne => "NE",
                BillingCountry.Ng => "NG",
                BillingCountry.Nu => "NU",
                BillingCountry.Nf => "NF",
                BillingCountry.Mp => "MP",
                BillingCountry.No => "NO",
                BillingCountry.Om => "OM",
                BillingCountry.Pk => "PK",
                BillingCountry.Pw => "PW",
                BillingCountry.Ps => "PS",
                BillingCountry.Pa => "PA",
                BillingCountry.Pg => "PG",
                BillingCountry.Py => "PY",
                BillingCountry.Pe => "PE",
                BillingCountry.Ph => "PH",
                BillingCountry.Pn => "PN",
                BillingCountry.Pl => "PL",
                BillingCountry.Pt => "PT",
                BillingCountry.Pr => "PR",
                BillingCountry.Qa => "QA",
                BillingCountry.Re => "RE",
                BillingCountry.Ro => "RO",
                BillingCountry.Ru => "RU",
                BillingCountry.Rw => "RW",
                BillingCountry.Bl => "BL",
                BillingCountry.Sh => "SH",
                BillingCountry.Kn => "KN",
                BillingCountry.Lc => "LC",
                BillingCountry.Mf => "MF",
                BillingCountry.Pm => "PM",
                BillingCountry.Vc => "VC",
                BillingCountry.Ws => "WS",
                BillingCountry.Sm => "SM",
                BillingCountry.St => "ST",
                BillingCountry.Sa => "SA",
                BillingCountry.Sn => "SN",
                BillingCountry.Rs => "RS",
                BillingCountry.Sc => "SC",
                BillingCountry.Sl => "SL",
                BillingCountry.Sg => "SG",
                BillingCountry.Sx => "SX",
                BillingCountry.Sk => "SK",
                BillingCountry.Si => "SI",
                BillingCountry.Sb => "SB",
                BillingCountry.So => "SO",
                BillingCountry.Za => "ZA",
                BillingCountry.Gs => "GS",
                BillingCountry.SS => "SS",
                BillingCountry.Es => "ES",
                BillingCountry.Lk => "LK",
                BillingCountry.Sd => "SD",
                BillingCountry.Sr => "SR",
                BillingCountry.Sj => "SJ",
                BillingCountry.Sz => "SZ",
                BillingCountry.Se => "SE",
                BillingCountry.Ch => "CH",
                BillingCountry.Sy => "SY",
                BillingCountry.Tw => "TW",
                BillingCountry.Tj => "TJ",
                BillingCountry.Tz => "TZ",
                BillingCountry.Th => "TH",
                BillingCountry.Tl => "TL",
                BillingCountry.Tg => "TG",
                BillingCountry.Tk => "TK",
                BillingCountry.To => "TO",
                BillingCountry.Tt => "TT",
                BillingCountry.Tn => "TN",
                BillingCountry.Tr => "TR",
                BillingCountry.Tm => "TM",
                BillingCountry.Tc => "TC",
                BillingCountry.Tv => "TV",
                BillingCountry.Ug => "UG",
                BillingCountry.Ua => "UA",
                BillingCountry.Ae => "AE",
                BillingCountry.GB => "GB",
                BillingCountry.Um => "UM",
                BillingCountry.Us => "US",
                BillingCountry.Uy => "UY",
                BillingCountry.Uz => "UZ",
                BillingCountry.Vu => "VU",
                BillingCountry.Ve => "VE",
                BillingCountry.Vn => "VN",
                BillingCountry.Vg => "VG",
                BillingCountry.Vi => "VI",
                BillingCountry.Wf => "WF",
                BillingCountry.Eh => "EH",
                BillingCountry.Ye => "YE",
                BillingCountry.Zm => "ZM",
                BillingCountry.Zw => "ZW",
                _ => throw new DodoPaymentsInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// Filter by currency
/// </summary>
[JsonConverter(typeof(CurrencyConverter))]
public enum Currency
{
    Aed,
    All,
    Amd,
    Ang,
    Aoa,
    Ars,
    Aud,
    Awg,
    Azn,
    Bam,
    Bbd,
    Bdt,
    Bgn,
    Bhd,
    Bif,
    Bmd,
    Bnd,
    Bob,
    Brl,
    Bsd,
    Bwp,
    Byn,
    Bzd,
    Cad,
    Chf,
    Clp,
    Cny,
    Cop,
    Crc,
    Cup,
    Cve,
    Czk,
    Djf,
    Dkk,
    Dop,
    Dzd,
    Egp,
    Etb,
    Eur,
    Fjd,
    Fkp,
    Gbp,
    Gel,
    Ghs,
    Gip,
    Gmd,
    Gnf,
    Gtq,
    Gyd,
    Hkd,
    Hnl,
    Hrk,
    Htg,
    Huf,
    Idr,
    Ils,
    Inr,
    Iqd,
    Jmd,
    Jod,
    Jpy,
    Kes,
    Kgs,
    Khr,
    Kmf,
    Krw,
    Kwd,
    Kyd,
    Kzt,
    Lak,
    Lbp,
    Lkr,
    Lrd,
    Lsl,
    Lyd,
    Mad,
    Mdl,
    Mga,
    Mkd,
    Mmk,
    Mnt,
    Mop,
    Mru,
    Mur,
    Mvr,
    Mwk,
    Mxn,
    Myr,
    Mzn,
    Nad,
    Ngn,
    Nio,
    Nok,
    Npr,
    Nzd,
    Omr,
    Pab,
    Pen,
    Pgk,
    Php,
    Pkr,
    Pln,
    Pyg,
    Qar,
    Ron,
    Rsd,
    Rub,
    Rwf,
    Sar,
    Sbd,
    Scr,
    Sek,
    Sgd,
    Shp,
    Sle,
    Sll,
    Sos,
    Srd,
    Ssp,
    Stn,
    Svc,
    Szl,
    Thb,
    Tnd,
    Top,
    Try,
    Ttd,
    Twd,
    Tzs,
    Uah,
    Ugx,
    Usd,
    Uyu,
    Uzs,
    Ves,
    Vnd,
    Vuv,
    Wst,
    Xaf,
    Xcd,
    Xof,
    Xpf,
    Yer,
    Zar,
    Zmw,
}

sealed class CurrencyConverter : JsonConverter<Currency>
{
    public override Currency Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "AED" => Currency.Aed,
            "ALL" => Currency.All,
            "AMD" => Currency.Amd,
            "ANG" => Currency.Ang,
            "AOA" => Currency.Aoa,
            "ARS" => Currency.Ars,
            "AUD" => Currency.Aud,
            "AWG" => Currency.Awg,
            "AZN" => Currency.Azn,
            "BAM" => Currency.Bam,
            "BBD" => Currency.Bbd,
            "BDT" => Currency.Bdt,
            "BGN" => Currency.Bgn,
            "BHD" => Currency.Bhd,
            "BIF" => Currency.Bif,
            "BMD" => Currency.Bmd,
            "BND" => Currency.Bnd,
            "BOB" => Currency.Bob,
            "BRL" => Currency.Brl,
            "BSD" => Currency.Bsd,
            "BWP" => Currency.Bwp,
            "BYN" => Currency.Byn,
            "BZD" => Currency.Bzd,
            "CAD" => Currency.Cad,
            "CHF" => Currency.Chf,
            "CLP" => Currency.Clp,
            "CNY" => Currency.Cny,
            "COP" => Currency.Cop,
            "CRC" => Currency.Crc,
            "CUP" => Currency.Cup,
            "CVE" => Currency.Cve,
            "CZK" => Currency.Czk,
            "DJF" => Currency.Djf,
            "DKK" => Currency.Dkk,
            "DOP" => Currency.Dop,
            "DZD" => Currency.Dzd,
            "EGP" => Currency.Egp,
            "ETB" => Currency.Etb,
            "EUR" => Currency.Eur,
            "FJD" => Currency.Fjd,
            "FKP" => Currency.Fkp,
            "GBP" => Currency.Gbp,
            "GEL" => Currency.Gel,
            "GHS" => Currency.Ghs,
            "GIP" => Currency.Gip,
            "GMD" => Currency.Gmd,
            "GNF" => Currency.Gnf,
            "GTQ" => Currency.Gtq,
            "GYD" => Currency.Gyd,
            "HKD" => Currency.Hkd,
            "HNL" => Currency.Hnl,
            "HRK" => Currency.Hrk,
            "HTG" => Currency.Htg,
            "HUF" => Currency.Huf,
            "IDR" => Currency.Idr,
            "ILS" => Currency.Ils,
            "INR" => Currency.Inr,
            "IQD" => Currency.Iqd,
            "JMD" => Currency.Jmd,
            "JOD" => Currency.Jod,
            "JPY" => Currency.Jpy,
            "KES" => Currency.Kes,
            "KGS" => Currency.Kgs,
            "KHR" => Currency.Khr,
            "KMF" => Currency.Kmf,
            "KRW" => Currency.Krw,
            "KWD" => Currency.Kwd,
            "KYD" => Currency.Kyd,
            "KZT" => Currency.Kzt,
            "LAK" => Currency.Lak,
            "LBP" => Currency.Lbp,
            "LKR" => Currency.Lkr,
            "LRD" => Currency.Lrd,
            "LSL" => Currency.Lsl,
            "LYD" => Currency.Lyd,
            "MAD" => Currency.Mad,
            "MDL" => Currency.Mdl,
            "MGA" => Currency.Mga,
            "MKD" => Currency.Mkd,
            "MMK" => Currency.Mmk,
            "MNT" => Currency.Mnt,
            "MOP" => Currency.Mop,
            "MRU" => Currency.Mru,
            "MUR" => Currency.Mur,
            "MVR" => Currency.Mvr,
            "MWK" => Currency.Mwk,
            "MXN" => Currency.Mxn,
            "MYR" => Currency.Myr,
            "MZN" => Currency.Mzn,
            "NAD" => Currency.Nad,
            "NGN" => Currency.Ngn,
            "NIO" => Currency.Nio,
            "NOK" => Currency.Nok,
            "NPR" => Currency.Npr,
            "NZD" => Currency.Nzd,
            "OMR" => Currency.Omr,
            "PAB" => Currency.Pab,
            "PEN" => Currency.Pen,
            "PGK" => Currency.Pgk,
            "PHP" => Currency.Php,
            "PKR" => Currency.Pkr,
            "PLN" => Currency.Pln,
            "PYG" => Currency.Pyg,
            "QAR" => Currency.Qar,
            "RON" => Currency.Ron,
            "RSD" => Currency.Rsd,
            "RUB" => Currency.Rub,
            "RWF" => Currency.Rwf,
            "SAR" => Currency.Sar,
            "SBD" => Currency.Sbd,
            "SCR" => Currency.Scr,
            "SEK" => Currency.Sek,
            "SGD" => Currency.Sgd,
            "SHP" => Currency.Shp,
            "SLE" => Currency.Sle,
            "SLL" => Currency.Sll,
            "SOS" => Currency.Sos,
            "SRD" => Currency.Srd,
            "SSP" => Currency.Ssp,
            "STN" => Currency.Stn,
            "SVC" => Currency.Svc,
            "SZL" => Currency.Szl,
            "THB" => Currency.Thb,
            "TND" => Currency.Tnd,
            "TOP" => Currency.Top,
            "TRY" => Currency.Try,
            "TTD" => Currency.Ttd,
            "TWD" => Currency.Twd,
            "TZS" => Currency.Tzs,
            "UAH" => Currency.Uah,
            "UGX" => Currency.Ugx,
            "USD" => Currency.Usd,
            "UYU" => Currency.Uyu,
            "UZS" => Currency.Uzs,
            "VES" => Currency.Ves,
            "VND" => Currency.Vnd,
            "VUV" => Currency.Vuv,
            "WST" => Currency.Wst,
            "XAF" => Currency.Xaf,
            "XCD" => Currency.Xcd,
            "XOF" => Currency.Xof,
            "XPF" => Currency.Xpf,
            "YER" => Currency.Yer,
            "ZAR" => Currency.Zar,
            "ZMW" => Currency.Zmw,
            _ => (Currency)(-1),
        };
    }

    public override void Write(Utf8JsonWriter writer, Currency value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                Currency.Aed => "AED",
                Currency.All => "ALL",
                Currency.Amd => "AMD",
                Currency.Ang => "ANG",
                Currency.Aoa => "AOA",
                Currency.Ars => "ARS",
                Currency.Aud => "AUD",
                Currency.Awg => "AWG",
                Currency.Azn => "AZN",
                Currency.Bam => "BAM",
                Currency.Bbd => "BBD",
                Currency.Bdt => "BDT",
                Currency.Bgn => "BGN",
                Currency.Bhd => "BHD",
                Currency.Bif => "BIF",
                Currency.Bmd => "BMD",
                Currency.Bnd => "BND",
                Currency.Bob => "BOB",
                Currency.Brl => "BRL",
                Currency.Bsd => "BSD",
                Currency.Bwp => "BWP",
                Currency.Byn => "BYN",
                Currency.Bzd => "BZD",
                Currency.Cad => "CAD",
                Currency.Chf => "CHF",
                Currency.Clp => "CLP",
                Currency.Cny => "CNY",
                Currency.Cop => "COP",
                Currency.Crc => "CRC",
                Currency.Cup => "CUP",
                Currency.Cve => "CVE",
                Currency.Czk => "CZK",
                Currency.Djf => "DJF",
                Currency.Dkk => "DKK",
                Currency.Dop => "DOP",
                Currency.Dzd => "DZD",
                Currency.Egp => "EGP",
                Currency.Etb => "ETB",
                Currency.Eur => "EUR",
                Currency.Fjd => "FJD",
                Currency.Fkp => "FKP",
                Currency.Gbp => "GBP",
                Currency.Gel => "GEL",
                Currency.Ghs => "GHS",
                Currency.Gip => "GIP",
                Currency.Gmd => "GMD",
                Currency.Gnf => "GNF",
                Currency.Gtq => "GTQ",
                Currency.Gyd => "GYD",
                Currency.Hkd => "HKD",
                Currency.Hnl => "HNL",
                Currency.Hrk => "HRK",
                Currency.Htg => "HTG",
                Currency.Huf => "HUF",
                Currency.Idr => "IDR",
                Currency.Ils => "ILS",
                Currency.Inr => "INR",
                Currency.Iqd => "IQD",
                Currency.Jmd => "JMD",
                Currency.Jod => "JOD",
                Currency.Jpy => "JPY",
                Currency.Kes => "KES",
                Currency.Kgs => "KGS",
                Currency.Khr => "KHR",
                Currency.Kmf => "KMF",
                Currency.Krw => "KRW",
                Currency.Kwd => "KWD",
                Currency.Kyd => "KYD",
                Currency.Kzt => "KZT",
                Currency.Lak => "LAK",
                Currency.Lbp => "LBP",
                Currency.Lkr => "LKR",
                Currency.Lrd => "LRD",
                Currency.Lsl => "LSL",
                Currency.Lyd => "LYD",
                Currency.Mad => "MAD",
                Currency.Mdl => "MDL",
                Currency.Mga => "MGA",
                Currency.Mkd => "MKD",
                Currency.Mmk => "MMK",
                Currency.Mnt => "MNT",
                Currency.Mop => "MOP",
                Currency.Mru => "MRU",
                Currency.Mur => "MUR",
                Currency.Mvr => "MVR",
                Currency.Mwk => "MWK",
                Currency.Mxn => "MXN",
                Currency.Myr => "MYR",
                Currency.Mzn => "MZN",
                Currency.Nad => "NAD",
                Currency.Ngn => "NGN",
                Currency.Nio => "NIO",
                Currency.Nok => "NOK",
                Currency.Npr => "NPR",
                Currency.Nzd => "NZD",
                Currency.Omr => "OMR",
                Currency.Pab => "PAB",
                Currency.Pen => "PEN",
                Currency.Pgk => "PGK",
                Currency.Php => "PHP",
                Currency.Pkr => "PKR",
                Currency.Pln => "PLN",
                Currency.Pyg => "PYG",
                Currency.Qar => "QAR",
                Currency.Ron => "RON",
                Currency.Rsd => "RSD",
                Currency.Rub => "RUB",
                Currency.Rwf => "RWF",
                Currency.Sar => "SAR",
                Currency.Sbd => "SBD",
                Currency.Scr => "SCR",
                Currency.Sek => "SEK",
                Currency.Sgd => "SGD",
                Currency.Shp => "SHP",
                Currency.Sle => "SLE",
                Currency.Sll => "SLL",
                Currency.Sos => "SOS",
                Currency.Srd => "SRD",
                Currency.Ssp => "SSP",
                Currency.Stn => "STN",
                Currency.Svc => "SVC",
                Currency.Szl => "SZL",
                Currency.Thb => "THB",
                Currency.Tnd => "TND",
                Currency.Top => "TOP",
                Currency.Try => "TRY",
                Currency.Ttd => "TTD",
                Currency.Twd => "TWD",
                Currency.Tzs => "TZS",
                Currency.Uah => "UAH",
                Currency.Ugx => "UGX",
                Currency.Usd => "USD",
                Currency.Uyu => "UYU",
                Currency.Uzs => "UZS",
                Currency.Ves => "VES",
                Currency.Vnd => "VND",
                Currency.Vuv => "VUV",
                Currency.Wst => "WST",
                Currency.Xaf => "XAF",
                Currency.Xcd => "XCD",
                Currency.Xof => "XOF",
                Currency.Xpf => "XPF",
                Currency.Yer => "YER",
                Currency.Zar => "ZAR",
                Currency.Zmw => "ZMW",
                _ => throw new DodoPaymentsInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// The field that sets the order of the list. The default is `created_at`. With
/// no `currency` filter, `amount` compares the stored USD equivalent of each payment,
/// at the exchange rate on the payment date. Thus two payments in one currency can
/// be in a different order than their `total_amount`, because the rates on their
/// dates are different. For some adaptive pricing payments, the stored value does
/// not include the adaptive pricing fee. With a `currency` filter, `amount` compares
/// `total_amount`. Payments with the same value are in `created_at` order, then in
/// `payment_id` order. These orders also follow `sort_order`.
/// </summary>
[JsonConverter(typeof(SortByConverter))]
public enum SortBy
{
    CreatedAt,
    Amount,
}

sealed class SortByConverter : JsonConverter<SortBy>
{
    public override SortBy Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "created_at" => SortBy.CreatedAt,
            "amount" => SortBy.Amount,
            _ => (SortBy)(-1),
        };
    }

    public override void Write(Utf8JsonWriter writer, SortBy value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SortBy.CreatedAt => "created_at",
                SortBy.Amount => "amount",
                _ => throw new DodoPaymentsInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// The direction of the sort. The default is `desc`.
/// </summary>
[JsonConverter(typeof(SortOrderConverter))]
public enum SortOrder
{
    Asc,
    Desc,
}

sealed class SortOrderConverter : JsonConverter<SortOrder>
{
    public override SortOrder Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "asc" => SortOrder.Asc,
            "desc" => SortOrder.Desc,
            _ => (SortOrder)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SortOrder value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SortOrder.Asc => "asc",
                SortOrder.Desc => "desc",
                _ => throw new DodoPaymentsInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// Filter by status
/// </summary>
[JsonConverter(typeof(StatusConverter))]
public enum Status
{
    Succeeded,
    Failed,
    Cancelled,
    Processing,
    RequiresCustomerAction,
    RequiresMerchantAction,
    RequiresPaymentMethod,
    RequiresConfirmation,
    RequiresCapture,
    PartiallyCaptured,
    PartiallyCapturedAndCapturable,
}

sealed class StatusConverter : JsonConverter<Status>
{
    public override Status Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "succeeded" => Status.Succeeded,
            "failed" => Status.Failed,
            "cancelled" => Status.Cancelled,
            "processing" => Status.Processing,
            "requires_customer_action" => Status.RequiresCustomerAction,
            "requires_merchant_action" => Status.RequiresMerchantAction,
            "requires_payment_method" => Status.RequiresPaymentMethod,
            "requires_confirmation" => Status.RequiresConfirmation,
            "requires_capture" => Status.RequiresCapture,
            "partially_captured" => Status.PartiallyCaptured,
            "partially_captured_and_capturable" => Status.PartiallyCapturedAndCapturable,
            _ => (Status)(-1),
        };
    }

    public override void Write(Utf8JsonWriter writer, Status value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                Status.Succeeded => "succeeded",
                Status.Failed => "failed",
                Status.Cancelled => "cancelled",
                Status.Processing => "processing",
                Status.RequiresCustomerAction => "requires_customer_action",
                Status.RequiresMerchantAction => "requires_merchant_action",
                Status.RequiresPaymentMethod => "requires_payment_method",
                Status.RequiresConfirmation => "requires_confirmation",
                Status.RequiresCapture => "requires_capture",
                Status.PartiallyCaptured => "partially_captured",
                Status.PartiallyCapturedAndCapturable => "partially_captured_and_capturable",
                _ => throw new DodoPaymentsInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

[JsonConverter(typeof(PaymentListParamsStatusConverter))]
public enum PaymentListParamsStatus
{
    Succeeded,
    Failed,
    Cancelled,
    Processing,
    RequiresCustomerAction,
    RequiresMerchantAction,
    RequiresPaymentMethod,
    RequiresConfirmation,
    RequiresCapture,
    PartiallyCaptured,
    PartiallyCapturedAndCapturable,
}

sealed class PaymentListParamsStatusConverter : JsonConverter<PaymentListParamsStatus>
{
    public override PaymentListParamsStatus Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "succeeded" => PaymentListParamsStatus.Succeeded,
            "failed" => PaymentListParamsStatus.Failed,
            "cancelled" => PaymentListParamsStatus.Cancelled,
            "processing" => PaymentListParamsStatus.Processing,
            "requires_customer_action" => PaymentListParamsStatus.RequiresCustomerAction,
            "requires_merchant_action" => PaymentListParamsStatus.RequiresMerchantAction,
            "requires_payment_method" => PaymentListParamsStatus.RequiresPaymentMethod,
            "requires_confirmation" => PaymentListParamsStatus.RequiresConfirmation,
            "requires_capture" => PaymentListParamsStatus.RequiresCapture,
            "partially_captured" => PaymentListParamsStatus.PartiallyCaptured,
            "partially_captured_and_capturable" =>
                PaymentListParamsStatus.PartiallyCapturedAndCapturable,
            _ => (PaymentListParamsStatus)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        PaymentListParamsStatus value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                PaymentListParamsStatus.Succeeded => "succeeded",
                PaymentListParamsStatus.Failed => "failed",
                PaymentListParamsStatus.Cancelled => "cancelled",
                PaymentListParamsStatus.Processing => "processing",
                PaymentListParamsStatus.RequiresCustomerAction => "requires_customer_action",
                PaymentListParamsStatus.RequiresMerchantAction => "requires_merchant_action",
                PaymentListParamsStatus.RequiresPaymentMethod => "requires_payment_method",
                PaymentListParamsStatus.RequiresConfirmation => "requires_confirmation",
                PaymentListParamsStatus.RequiresCapture => "requires_capture",
                PaymentListParamsStatus.PartiallyCaptured => "partially_captured",
                PaymentListParamsStatus.PartiallyCapturedAndCapturable =>
                    "partially_captured_and_capturable",
                _ => throw new DodoPaymentsInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
