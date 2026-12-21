using System;
using System.Collections.Generic;
using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;
using DodoPayments.Client.Models.Payments;

namespace DodoPayments.Client.Tests.Models.Payments;

public class PaymentListParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new PaymentListParams
        {
            BillingCountry = [BillingCountry.Af],
            BrandID = "brand_id",
            CardNetwork = ["string"],
            CreatedAtGte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreatedAtLte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = Currency.Aed,
            CustomerID = "customer_id",
            HasDispute = true,
            HasRefund = true,
            PageNumber = 0,
            PageSize = 0,
            PaymentMethodType = ["string"],
            ProductID = "product_id",
            Q = "q",
            SortBy = SortBy.CreatedAt,
            SortOrder = SortOrder.Asc,
            Status = Status.Succeeded,
            Statuses = [PaymentListParamsStatus.Succeeded],
            SubscriptionID = "subscription_id",
            TotalAmountGte = 0,
            TotalAmountLte = 0,
        };

        List<ApiEnum<string, BillingCountry>> expectedBillingCountry = [BillingCountry.Af];
        string expectedBrandID = "brand_id";
        List<string> expectedCardNetwork = ["string"];
        DateTimeOffset expectedCreatedAtGte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        DateTimeOffset expectedCreatedAtLte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, Currency> expectedCurrency = Currency.Aed;
        string expectedCustomerID = "customer_id";
        bool expectedHasDispute = true;
        bool expectedHasRefund = true;
        int expectedPageNumber = 0;
        int expectedPageSize = 0;
        List<string> expectedPaymentMethodType = ["string"];
        string expectedProductID = "product_id";
        string expectedQ = "q";
        ApiEnum<string, SortBy> expectedSortBy = SortBy.CreatedAt;
        ApiEnum<string, SortOrder> expectedSortOrder = SortOrder.Asc;
        ApiEnum<string, Status> expectedStatus = Status.Succeeded;
        List<ApiEnum<string, PaymentListParamsStatus>> expectedStatuses =
        [
            PaymentListParamsStatus.Succeeded,
        ];
        string expectedSubscriptionID = "subscription_id";
        long expectedTotalAmountGte = 0;
        long expectedTotalAmountLte = 0;

        Assert.NotNull(parameters.BillingCountry);
        Assert.Equal(expectedBillingCountry.Count, parameters.BillingCountry.Count);
        for (int i = 0; i < expectedBillingCountry.Count; i++)
        {
            Assert.Equal(expectedBillingCountry[i], parameters.BillingCountry[i]);
        }
        Assert.Equal(expectedBrandID, parameters.BrandID);
        Assert.NotNull(parameters.CardNetwork);
        Assert.Equal(expectedCardNetwork.Count, parameters.CardNetwork.Count);
        for (int i = 0; i < expectedCardNetwork.Count; i++)
        {
            Assert.Equal(expectedCardNetwork[i], parameters.CardNetwork[i]);
        }
        Assert.Equal(expectedCreatedAtGte, parameters.CreatedAtGte);
        Assert.Equal(expectedCreatedAtLte, parameters.CreatedAtLte);
        Assert.Equal(expectedCurrency, parameters.Currency);
        Assert.Equal(expectedCustomerID, parameters.CustomerID);
        Assert.Equal(expectedHasDispute, parameters.HasDispute);
        Assert.Equal(expectedHasRefund, parameters.HasRefund);
        Assert.Equal(expectedPageNumber, parameters.PageNumber);
        Assert.Equal(expectedPageSize, parameters.PageSize);
        Assert.NotNull(parameters.PaymentMethodType);
        Assert.Equal(expectedPaymentMethodType.Count, parameters.PaymentMethodType.Count);
        for (int i = 0; i < expectedPaymentMethodType.Count; i++)
        {
            Assert.Equal(expectedPaymentMethodType[i], parameters.PaymentMethodType[i]);
        }
        Assert.Equal(expectedProductID, parameters.ProductID);
        Assert.Equal(expectedQ, parameters.Q);
        Assert.Equal(expectedSortBy, parameters.SortBy);
        Assert.Equal(expectedSortOrder, parameters.SortOrder);
        Assert.Equal(expectedStatus, parameters.Status);
        Assert.NotNull(parameters.Statuses);
        Assert.Equal(expectedStatuses.Count, parameters.Statuses.Count);
        for (int i = 0; i < expectedStatuses.Count; i++)
        {
            Assert.Equal(expectedStatuses[i], parameters.Statuses[i]);
        }
        Assert.Equal(expectedSubscriptionID, parameters.SubscriptionID);
        Assert.Equal(expectedTotalAmountGte, parameters.TotalAmountGte);
        Assert.Equal(expectedTotalAmountLte, parameters.TotalAmountLte);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new PaymentListParams { };

        Assert.Null(parameters.BillingCountry);
        Assert.False(parameters.RawQueryData.ContainsKey("billing_country"));
        Assert.Null(parameters.BrandID);
        Assert.False(parameters.RawQueryData.ContainsKey("brand_id"));
        Assert.Null(parameters.CardNetwork);
        Assert.False(parameters.RawQueryData.ContainsKey("card_network"));
        Assert.Null(parameters.CreatedAtGte);
        Assert.False(parameters.RawQueryData.ContainsKey("created_at_gte"));
        Assert.Null(parameters.CreatedAtLte);
        Assert.False(parameters.RawQueryData.ContainsKey("created_at_lte"));
        Assert.Null(parameters.Currency);
        Assert.False(parameters.RawQueryData.ContainsKey("currency"));
        Assert.Null(parameters.CustomerID);
        Assert.False(parameters.RawQueryData.ContainsKey("customer_id"));
        Assert.Null(parameters.HasDispute);
        Assert.False(parameters.RawQueryData.ContainsKey("has_dispute"));
        Assert.Null(parameters.HasRefund);
        Assert.False(parameters.RawQueryData.ContainsKey("has_refund"));
        Assert.Null(parameters.PageNumber);
        Assert.False(parameters.RawQueryData.ContainsKey("page_number"));
        Assert.Null(parameters.PageSize);
        Assert.False(parameters.RawQueryData.ContainsKey("page_size"));
        Assert.Null(parameters.PaymentMethodType);
        Assert.False(parameters.RawQueryData.ContainsKey("payment_method_type"));
        Assert.Null(parameters.ProductID);
        Assert.False(parameters.RawQueryData.ContainsKey("product_id"));
        Assert.Null(parameters.Q);
        Assert.False(parameters.RawQueryData.ContainsKey("q"));
        Assert.Null(parameters.SortBy);
        Assert.False(parameters.RawQueryData.ContainsKey("sort_by"));
        Assert.Null(parameters.SortOrder);
        Assert.False(parameters.RawQueryData.ContainsKey("sort_order"));
        Assert.Null(parameters.Status);
        Assert.False(parameters.RawQueryData.ContainsKey("status"));
        Assert.Null(parameters.Statuses);
        Assert.False(parameters.RawQueryData.ContainsKey("statuses"));
        Assert.Null(parameters.SubscriptionID);
        Assert.False(parameters.RawQueryData.ContainsKey("subscription_id"));
        Assert.Null(parameters.TotalAmountGte);
        Assert.False(parameters.RawQueryData.ContainsKey("total_amount_gte"));
        Assert.Null(parameters.TotalAmountLte);
        Assert.False(parameters.RawQueryData.ContainsKey("total_amount_lte"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new PaymentListParams
        {
            // Null should be interpreted as omitted for these properties
            BillingCountry = null,
            BrandID = null,
            CardNetwork = null,
            CreatedAtGte = null,
            CreatedAtLte = null,
            Currency = null,
            CustomerID = null,
            HasDispute = null,
            HasRefund = null,
            PageNumber = null,
            PageSize = null,
            PaymentMethodType = null,
            ProductID = null,
            Q = null,
            SortBy = null,
            SortOrder = null,
            Status = null,
            Statuses = null,
            SubscriptionID = null,
            TotalAmountGte = null,
            TotalAmountLte = null,
        };

        Assert.Null(parameters.BillingCountry);
        Assert.False(parameters.RawQueryData.ContainsKey("billing_country"));
        Assert.Null(parameters.BrandID);
        Assert.False(parameters.RawQueryData.ContainsKey("brand_id"));
        Assert.Null(parameters.CardNetwork);
        Assert.False(parameters.RawQueryData.ContainsKey("card_network"));
        Assert.Null(parameters.CreatedAtGte);
        Assert.False(parameters.RawQueryData.ContainsKey("created_at_gte"));
        Assert.Null(parameters.CreatedAtLte);
        Assert.False(parameters.RawQueryData.ContainsKey("created_at_lte"));
        Assert.Null(parameters.Currency);
        Assert.False(parameters.RawQueryData.ContainsKey("currency"));
        Assert.Null(parameters.CustomerID);
        Assert.False(parameters.RawQueryData.ContainsKey("customer_id"));
        Assert.Null(parameters.HasDispute);
        Assert.False(parameters.RawQueryData.ContainsKey("has_dispute"));
        Assert.Null(parameters.HasRefund);
        Assert.False(parameters.RawQueryData.ContainsKey("has_refund"));
        Assert.Null(parameters.PageNumber);
        Assert.False(parameters.RawQueryData.ContainsKey("page_number"));
        Assert.Null(parameters.PageSize);
        Assert.False(parameters.RawQueryData.ContainsKey("page_size"));
        Assert.Null(parameters.PaymentMethodType);
        Assert.False(parameters.RawQueryData.ContainsKey("payment_method_type"));
        Assert.Null(parameters.ProductID);
        Assert.False(parameters.RawQueryData.ContainsKey("product_id"));
        Assert.Null(parameters.Q);
        Assert.False(parameters.RawQueryData.ContainsKey("q"));
        Assert.Null(parameters.SortBy);
        Assert.False(parameters.RawQueryData.ContainsKey("sort_by"));
        Assert.Null(parameters.SortOrder);
        Assert.False(parameters.RawQueryData.ContainsKey("sort_order"));
        Assert.Null(parameters.Status);
        Assert.False(parameters.RawQueryData.ContainsKey("status"));
        Assert.Null(parameters.Statuses);
        Assert.False(parameters.RawQueryData.ContainsKey("statuses"));
        Assert.Null(parameters.SubscriptionID);
        Assert.False(parameters.RawQueryData.ContainsKey("subscription_id"));
        Assert.Null(parameters.TotalAmountGte);
        Assert.False(parameters.RawQueryData.ContainsKey("total_amount_gte"));
        Assert.Null(parameters.TotalAmountLte);
        Assert.False(parameters.RawQueryData.ContainsKey("total_amount_lte"));
    }

    [Fact]
    public void Url_Works()
    {
        PaymentListParams parameters = new()
        {
            BillingCountry = [BillingCountry.Af],
            BrandID = "brand_id",
            CardNetwork = ["string"],
            CreatedAtGte = DateTimeOffset.Parse("2019-12-27T18:11:19.117+00:00"),
            CreatedAtLte = DateTimeOffset.Parse("2019-12-27T18:11:19.117+00:00"),
            Currency = Currency.Aed,
            CustomerID = "customer_id",
            HasDispute = true,
            HasRefund = true,
            PageNumber = 0,
            PageSize = 0,
            PaymentMethodType = ["string"],
            ProductID = "product_id",
            Q = "q",
            SortBy = SortBy.CreatedAt,
            SortOrder = SortOrder.Asc,
            Status = Status.Succeeded,
            Statuses = [PaymentListParamsStatus.Succeeded],
            SubscriptionID = "subscription_id",
            TotalAmountGte = 0,
            TotalAmountLte = 0,
        };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://live.dodopayments.com/payments?billing_country=AF&brand_id=brand_id&card_network=string&created_at_gte=2019-12-27T18%3a11%3a19.117%2b00%3a00&created_at_lte=2019-12-27T18%3a11%3a19.117%2b00%3a00&currency=AED&customer_id=customer_id&has_dispute=true&has_refund=true&page_number=0&page_size=0&payment_method_type=string&product_id=product_id&q=q&sort_by=created_at&sort_order=asc&status=succeeded&statuses=succeeded&subscription_id=subscription_id&total_amount_gte=0&total_amount_lte=0"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new PaymentListParams
        {
            BillingCountry = [BillingCountry.Af],
            BrandID = "brand_id",
            CardNetwork = ["string"],
            CreatedAtGte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreatedAtLte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = Currency.Aed,
            CustomerID = "customer_id",
            HasDispute = true,
            HasRefund = true,
            PageNumber = 0,
            PageSize = 0,
            PaymentMethodType = ["string"],
            ProductID = "product_id",
            Q = "q",
            SortBy = SortBy.CreatedAt,
            SortOrder = SortOrder.Asc,
            Status = Status.Succeeded,
            Statuses = [PaymentListParamsStatus.Succeeded],
            SubscriptionID = "subscription_id",
            TotalAmountGte = 0,
            TotalAmountLte = 0,
        };

        PaymentListParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class BillingCountryTest : TestBase
{
    [Theory]
    [InlineData(BillingCountry.Af)]
    [InlineData(BillingCountry.Ax)]
    [InlineData(BillingCountry.Al)]
    [InlineData(BillingCountry.Dz)]
    [InlineData(BillingCountry.As)]
    [InlineData(BillingCountry.Ad)]
    [InlineData(BillingCountry.Ao)]
    [InlineData(BillingCountry.AI)]
    [InlineData(BillingCountry.Aq)]
    [InlineData(BillingCountry.Ag)]
    [InlineData(BillingCountry.Ar)]
    [InlineData(BillingCountry.Am)]
    [InlineData(BillingCountry.Aw)]
    [InlineData(BillingCountry.Au)]
    [InlineData(BillingCountry.At)]
    [InlineData(BillingCountry.Az)]
    [InlineData(BillingCountry.Bs)]
    [InlineData(BillingCountry.Bh)]
    [InlineData(BillingCountry.Bd)]
    [InlineData(BillingCountry.Bb)]
    [InlineData(BillingCountry.By)]
    [InlineData(BillingCountry.Be)]
    [InlineData(BillingCountry.Bz)]
    [InlineData(BillingCountry.Bj)]
    [InlineData(BillingCountry.Bm)]
    [InlineData(BillingCountry.Bt)]
    [InlineData(BillingCountry.Bo)]
    [InlineData(BillingCountry.Bq)]
    [InlineData(BillingCountry.Ba)]
    [InlineData(BillingCountry.Bw)]
    [InlineData(BillingCountry.Bv)]
    [InlineData(BillingCountry.Br)]
    [InlineData(BillingCountry.Io)]
    [InlineData(BillingCountry.Bn)]
    [InlineData(BillingCountry.Bg)]
    [InlineData(BillingCountry.Bf)]
    [InlineData(BillingCountry.Bi)]
    [InlineData(BillingCountry.Kh)]
    [InlineData(BillingCountry.Cm)]
    [InlineData(BillingCountry.Ca)]
    [InlineData(BillingCountry.Cv)]
    [InlineData(BillingCountry.Ky)]
    [InlineData(BillingCountry.Cf)]
    [InlineData(BillingCountry.Td)]
    [InlineData(BillingCountry.Cl)]
    [InlineData(BillingCountry.Cn)]
    [InlineData(BillingCountry.Cx)]
    [InlineData(BillingCountry.Cc)]
    [InlineData(BillingCountry.Co)]
    [InlineData(BillingCountry.Km)]
    [InlineData(BillingCountry.Cg)]
    [InlineData(BillingCountry.Cd)]
    [InlineData(BillingCountry.Ck)]
    [InlineData(BillingCountry.Cr)]
    [InlineData(BillingCountry.Ci)]
    [InlineData(BillingCountry.Hr)]
    [InlineData(BillingCountry.Cu)]
    [InlineData(BillingCountry.Cw)]
    [InlineData(BillingCountry.Cy)]
    [InlineData(BillingCountry.Cz)]
    [InlineData(BillingCountry.Dk)]
    [InlineData(BillingCountry.Dj)]
    [InlineData(BillingCountry.Dm)]
    [InlineData(BillingCountry.Do)]
    [InlineData(BillingCountry.Ec)]
    [InlineData(BillingCountry.Eg)]
    [InlineData(BillingCountry.Sv)]
    [InlineData(BillingCountry.Gq)]
    [InlineData(BillingCountry.Er)]
    [InlineData(BillingCountry.Ee)]
    [InlineData(BillingCountry.Et)]
    [InlineData(BillingCountry.Fk)]
    [InlineData(BillingCountry.Fo)]
    [InlineData(BillingCountry.Fj)]
    [InlineData(BillingCountry.Fi)]
    [InlineData(BillingCountry.Fr)]
    [InlineData(BillingCountry.Gf)]
    [InlineData(BillingCountry.Pf)]
    [InlineData(BillingCountry.Tf)]
    [InlineData(BillingCountry.Ga)]
    [InlineData(BillingCountry.Gm)]
    [InlineData(BillingCountry.Ge)]
    [InlineData(BillingCountry.De)]
    [InlineData(BillingCountry.Gh)]
    [InlineData(BillingCountry.Gi)]
    [InlineData(BillingCountry.Gr)]
    [InlineData(BillingCountry.Gl)]
    [InlineData(BillingCountry.Gd)]
    [InlineData(BillingCountry.Gp)]
    [InlineData(BillingCountry.Gu)]
    [InlineData(BillingCountry.Gt)]
    [InlineData(BillingCountry.Gg)]
    [InlineData(BillingCountry.Gn)]
    [InlineData(BillingCountry.Gw)]
    [InlineData(BillingCountry.Gy)]
    [InlineData(BillingCountry.Ht)]
    [InlineData(BillingCountry.Hm)]
    [InlineData(BillingCountry.Va)]
    [InlineData(BillingCountry.Hn)]
    [InlineData(BillingCountry.Hk)]
    [InlineData(BillingCountry.Hu)]
    [InlineData(BillingCountry.Is)]
    [InlineData(BillingCountry.In)]
    [InlineData(BillingCountry.ID)]
    [InlineData(BillingCountry.Ir)]
    [InlineData(BillingCountry.Iq)]
    [InlineData(BillingCountry.Ie)]
    [InlineData(BillingCountry.Im)]
    [InlineData(BillingCountry.Il)]
    [InlineData(BillingCountry.It)]
    [InlineData(BillingCountry.Jm)]
    [InlineData(BillingCountry.Jp)]
    [InlineData(BillingCountry.Je)]
    [InlineData(BillingCountry.Jo)]
    [InlineData(BillingCountry.Kz)]
    [InlineData(BillingCountry.Ke)]
    [InlineData(BillingCountry.Ki)]
    [InlineData(BillingCountry.Kp)]
    [InlineData(BillingCountry.Kr)]
    [InlineData(BillingCountry.Kw)]
    [InlineData(BillingCountry.Kg)]
    [InlineData(BillingCountry.La)]
    [InlineData(BillingCountry.Lv)]
    [InlineData(BillingCountry.Lb)]
    [InlineData(BillingCountry.Ls)]
    [InlineData(BillingCountry.Lr)]
    [InlineData(BillingCountry.Ly)]
    [InlineData(BillingCountry.Li)]
    [InlineData(BillingCountry.Lt)]
    [InlineData(BillingCountry.Lu)]
    [InlineData(BillingCountry.Mo)]
    [InlineData(BillingCountry.Mk)]
    [InlineData(BillingCountry.Mg)]
    [InlineData(BillingCountry.Mw)]
    [InlineData(BillingCountry.My)]
    [InlineData(BillingCountry.Mv)]
    [InlineData(BillingCountry.Ml)]
    [InlineData(BillingCountry.Mt)]
    [InlineData(BillingCountry.Mh)]
    [InlineData(BillingCountry.Mq)]
    [InlineData(BillingCountry.Mr)]
    [InlineData(BillingCountry.Mu)]
    [InlineData(BillingCountry.Yt)]
    [InlineData(BillingCountry.Mx)]
    [InlineData(BillingCountry.Fm)]
    [InlineData(BillingCountry.Md)]
    [InlineData(BillingCountry.Mc)]
    [InlineData(BillingCountry.Mn)]
    [InlineData(BillingCountry.Me)]
    [InlineData(BillingCountry.Ms)]
    [InlineData(BillingCountry.Ma)]
    [InlineData(BillingCountry.Mz)]
    [InlineData(BillingCountry.Mm)]
    [InlineData(BillingCountry.Na)]
    [InlineData(BillingCountry.Nr)]
    [InlineData(BillingCountry.Np)]
    [InlineData(BillingCountry.Nl)]
    [InlineData(BillingCountry.Nc)]
    [InlineData(BillingCountry.Nz)]
    [InlineData(BillingCountry.Ni)]
    [InlineData(BillingCountry.Ne)]
    [InlineData(BillingCountry.Ng)]
    [InlineData(BillingCountry.Nu)]
    [InlineData(BillingCountry.Nf)]
    [InlineData(BillingCountry.Mp)]
    [InlineData(BillingCountry.No)]
    [InlineData(BillingCountry.Om)]
    [InlineData(BillingCountry.Pk)]
    [InlineData(BillingCountry.Pw)]
    [InlineData(BillingCountry.Ps)]
    [InlineData(BillingCountry.Pa)]
    [InlineData(BillingCountry.Pg)]
    [InlineData(BillingCountry.Py)]
    [InlineData(BillingCountry.Pe)]
    [InlineData(BillingCountry.Ph)]
    [InlineData(BillingCountry.Pn)]
    [InlineData(BillingCountry.Pl)]
    [InlineData(BillingCountry.Pt)]
    [InlineData(BillingCountry.Pr)]
    [InlineData(BillingCountry.Qa)]
    [InlineData(BillingCountry.Re)]
    [InlineData(BillingCountry.Ro)]
    [InlineData(BillingCountry.Ru)]
    [InlineData(BillingCountry.Rw)]
    [InlineData(BillingCountry.Bl)]
    [InlineData(BillingCountry.Sh)]
    [InlineData(BillingCountry.Kn)]
    [InlineData(BillingCountry.Lc)]
    [InlineData(BillingCountry.Mf)]
    [InlineData(BillingCountry.Pm)]
    [InlineData(BillingCountry.Vc)]
    [InlineData(BillingCountry.Ws)]
    [InlineData(BillingCountry.Sm)]
    [InlineData(BillingCountry.St)]
    [InlineData(BillingCountry.Sa)]
    [InlineData(BillingCountry.Sn)]
    [InlineData(BillingCountry.Rs)]
    [InlineData(BillingCountry.Sc)]
    [InlineData(BillingCountry.Sl)]
    [InlineData(BillingCountry.Sg)]
    [InlineData(BillingCountry.Sx)]
    [InlineData(BillingCountry.Sk)]
    [InlineData(BillingCountry.Si)]
    [InlineData(BillingCountry.Sb)]
    [InlineData(BillingCountry.So)]
    [InlineData(BillingCountry.Za)]
    [InlineData(BillingCountry.Gs)]
    [InlineData(BillingCountry.SS)]
    [InlineData(BillingCountry.Es)]
    [InlineData(BillingCountry.Lk)]
    [InlineData(BillingCountry.Sd)]
    [InlineData(BillingCountry.Sr)]
    [InlineData(BillingCountry.Sj)]
    [InlineData(BillingCountry.Sz)]
    [InlineData(BillingCountry.Se)]
    [InlineData(BillingCountry.Ch)]
    [InlineData(BillingCountry.Sy)]
    [InlineData(BillingCountry.Tw)]
    [InlineData(BillingCountry.Tj)]
    [InlineData(BillingCountry.Tz)]
    [InlineData(BillingCountry.Th)]
    [InlineData(BillingCountry.Tl)]
    [InlineData(BillingCountry.Tg)]
    [InlineData(BillingCountry.Tk)]
    [InlineData(BillingCountry.To)]
    [InlineData(BillingCountry.Tt)]
    [InlineData(BillingCountry.Tn)]
    [InlineData(BillingCountry.Tr)]
    [InlineData(BillingCountry.Tm)]
    [InlineData(BillingCountry.Tc)]
    [InlineData(BillingCountry.Tv)]
    [InlineData(BillingCountry.Ug)]
    [InlineData(BillingCountry.Ua)]
    [InlineData(BillingCountry.Ae)]
    [InlineData(BillingCountry.GB)]
    [InlineData(BillingCountry.Um)]
    [InlineData(BillingCountry.Us)]
    [InlineData(BillingCountry.Uy)]
    [InlineData(BillingCountry.Uz)]
    [InlineData(BillingCountry.Vu)]
    [InlineData(BillingCountry.Ve)]
    [InlineData(BillingCountry.Vn)]
    [InlineData(BillingCountry.Vg)]
    [InlineData(BillingCountry.Vi)]
    [InlineData(BillingCountry.Wf)]
    [InlineData(BillingCountry.Eh)]
    [InlineData(BillingCountry.Ye)]
    [InlineData(BillingCountry.Zm)]
    [InlineData(BillingCountry.Zw)]
    public void Validation_Works(BillingCountry rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BillingCountry> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BillingCountry>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<DodoPaymentsInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(BillingCountry.Af)]
    [InlineData(BillingCountry.Ax)]
    [InlineData(BillingCountry.Al)]
    [InlineData(BillingCountry.Dz)]
    [InlineData(BillingCountry.As)]
    [InlineData(BillingCountry.Ad)]
    [InlineData(BillingCountry.Ao)]
    [InlineData(BillingCountry.AI)]
    [InlineData(BillingCountry.Aq)]
    [InlineData(BillingCountry.Ag)]
    [InlineData(BillingCountry.Ar)]
    [InlineData(BillingCountry.Am)]
    [InlineData(BillingCountry.Aw)]
    [InlineData(BillingCountry.Au)]
    [InlineData(BillingCountry.At)]
    [InlineData(BillingCountry.Az)]
    [InlineData(BillingCountry.Bs)]
    [InlineData(BillingCountry.Bh)]
    [InlineData(BillingCountry.Bd)]
    [InlineData(BillingCountry.Bb)]
    [InlineData(BillingCountry.By)]
    [InlineData(BillingCountry.Be)]
    [InlineData(BillingCountry.Bz)]
    [InlineData(BillingCountry.Bj)]
    [InlineData(BillingCountry.Bm)]
    [InlineData(BillingCountry.Bt)]
    [InlineData(BillingCountry.Bo)]
    [InlineData(BillingCountry.Bq)]
    [InlineData(BillingCountry.Ba)]
    [InlineData(BillingCountry.Bw)]
    [InlineData(BillingCountry.Bv)]
    [InlineData(BillingCountry.Br)]
    [InlineData(BillingCountry.Io)]
    [InlineData(BillingCountry.Bn)]
    [InlineData(BillingCountry.Bg)]
    [InlineData(BillingCountry.Bf)]
    [InlineData(BillingCountry.Bi)]
    [InlineData(BillingCountry.Kh)]
    [InlineData(BillingCountry.Cm)]
    [InlineData(BillingCountry.Ca)]
    [InlineData(BillingCountry.Cv)]
    [InlineData(BillingCountry.Ky)]
    [InlineData(BillingCountry.Cf)]
    [InlineData(BillingCountry.Td)]
    [InlineData(BillingCountry.Cl)]
    [InlineData(BillingCountry.Cn)]
    [InlineData(BillingCountry.Cx)]
    [InlineData(BillingCountry.Cc)]
    [InlineData(BillingCountry.Co)]
    [InlineData(BillingCountry.Km)]
    [InlineData(BillingCountry.Cg)]
    [InlineData(BillingCountry.Cd)]
    [InlineData(BillingCountry.Ck)]
    [InlineData(BillingCountry.Cr)]
    [InlineData(BillingCountry.Ci)]
    [InlineData(BillingCountry.Hr)]
    [InlineData(BillingCountry.Cu)]
    [InlineData(BillingCountry.Cw)]
    [InlineData(BillingCountry.Cy)]
    [InlineData(BillingCountry.Cz)]
    [InlineData(BillingCountry.Dk)]
    [InlineData(BillingCountry.Dj)]
    [InlineData(BillingCountry.Dm)]
    [InlineData(BillingCountry.Do)]
    [InlineData(BillingCountry.Ec)]
    [InlineData(BillingCountry.Eg)]
    [InlineData(BillingCountry.Sv)]
    [InlineData(BillingCountry.Gq)]
    [InlineData(BillingCountry.Er)]
    [InlineData(BillingCountry.Ee)]
    [InlineData(BillingCountry.Et)]
    [InlineData(BillingCountry.Fk)]
    [InlineData(BillingCountry.Fo)]
    [InlineData(BillingCountry.Fj)]
    [InlineData(BillingCountry.Fi)]
    [InlineData(BillingCountry.Fr)]
    [InlineData(BillingCountry.Gf)]
    [InlineData(BillingCountry.Pf)]
    [InlineData(BillingCountry.Tf)]
    [InlineData(BillingCountry.Ga)]
    [InlineData(BillingCountry.Gm)]
    [InlineData(BillingCountry.Ge)]
    [InlineData(BillingCountry.De)]
    [InlineData(BillingCountry.Gh)]
    [InlineData(BillingCountry.Gi)]
    [InlineData(BillingCountry.Gr)]
    [InlineData(BillingCountry.Gl)]
    [InlineData(BillingCountry.Gd)]
    [InlineData(BillingCountry.Gp)]
    [InlineData(BillingCountry.Gu)]
    [InlineData(BillingCountry.Gt)]
    [InlineData(BillingCountry.Gg)]
    [InlineData(BillingCountry.Gn)]
    [InlineData(BillingCountry.Gw)]
    [InlineData(BillingCountry.Gy)]
    [InlineData(BillingCountry.Ht)]
    [InlineData(BillingCountry.Hm)]
    [InlineData(BillingCountry.Va)]
    [InlineData(BillingCountry.Hn)]
    [InlineData(BillingCountry.Hk)]
    [InlineData(BillingCountry.Hu)]
    [InlineData(BillingCountry.Is)]
    [InlineData(BillingCountry.In)]
    [InlineData(BillingCountry.ID)]
    [InlineData(BillingCountry.Ir)]
    [InlineData(BillingCountry.Iq)]
    [InlineData(BillingCountry.Ie)]
    [InlineData(BillingCountry.Im)]
    [InlineData(BillingCountry.Il)]
    [InlineData(BillingCountry.It)]
    [InlineData(BillingCountry.Jm)]
    [InlineData(BillingCountry.Jp)]
    [InlineData(BillingCountry.Je)]
    [InlineData(BillingCountry.Jo)]
    [InlineData(BillingCountry.Kz)]
    [InlineData(BillingCountry.Ke)]
    [InlineData(BillingCountry.Ki)]
    [InlineData(BillingCountry.Kp)]
    [InlineData(BillingCountry.Kr)]
    [InlineData(BillingCountry.Kw)]
    [InlineData(BillingCountry.Kg)]
    [InlineData(BillingCountry.La)]
    [InlineData(BillingCountry.Lv)]
    [InlineData(BillingCountry.Lb)]
    [InlineData(BillingCountry.Ls)]
    [InlineData(BillingCountry.Lr)]
    [InlineData(BillingCountry.Ly)]
    [InlineData(BillingCountry.Li)]
    [InlineData(BillingCountry.Lt)]
    [InlineData(BillingCountry.Lu)]
    [InlineData(BillingCountry.Mo)]
    [InlineData(BillingCountry.Mk)]
    [InlineData(BillingCountry.Mg)]
    [InlineData(BillingCountry.Mw)]
    [InlineData(BillingCountry.My)]
    [InlineData(BillingCountry.Mv)]
    [InlineData(BillingCountry.Ml)]
    [InlineData(BillingCountry.Mt)]
    [InlineData(BillingCountry.Mh)]
    [InlineData(BillingCountry.Mq)]
    [InlineData(BillingCountry.Mr)]
    [InlineData(BillingCountry.Mu)]
    [InlineData(BillingCountry.Yt)]
    [InlineData(BillingCountry.Mx)]
    [InlineData(BillingCountry.Fm)]
    [InlineData(BillingCountry.Md)]
    [InlineData(BillingCountry.Mc)]
    [InlineData(BillingCountry.Mn)]
    [InlineData(BillingCountry.Me)]
    [InlineData(BillingCountry.Ms)]
    [InlineData(BillingCountry.Ma)]
    [InlineData(BillingCountry.Mz)]
    [InlineData(BillingCountry.Mm)]
    [InlineData(BillingCountry.Na)]
    [InlineData(BillingCountry.Nr)]
    [InlineData(BillingCountry.Np)]
    [InlineData(BillingCountry.Nl)]
    [InlineData(BillingCountry.Nc)]
    [InlineData(BillingCountry.Nz)]
    [InlineData(BillingCountry.Ni)]
    [InlineData(BillingCountry.Ne)]
    [InlineData(BillingCountry.Ng)]
    [InlineData(BillingCountry.Nu)]
    [InlineData(BillingCountry.Nf)]
    [InlineData(BillingCountry.Mp)]
    [InlineData(BillingCountry.No)]
    [InlineData(BillingCountry.Om)]
    [InlineData(BillingCountry.Pk)]
    [InlineData(BillingCountry.Pw)]
    [InlineData(BillingCountry.Ps)]
    [InlineData(BillingCountry.Pa)]
    [InlineData(BillingCountry.Pg)]
    [InlineData(BillingCountry.Py)]
    [InlineData(BillingCountry.Pe)]
    [InlineData(BillingCountry.Ph)]
    [InlineData(BillingCountry.Pn)]
    [InlineData(BillingCountry.Pl)]
    [InlineData(BillingCountry.Pt)]
    [InlineData(BillingCountry.Pr)]
    [InlineData(BillingCountry.Qa)]
    [InlineData(BillingCountry.Re)]
    [InlineData(BillingCountry.Ro)]
    [InlineData(BillingCountry.Ru)]
    [InlineData(BillingCountry.Rw)]
    [InlineData(BillingCountry.Bl)]
    [InlineData(BillingCountry.Sh)]
    [InlineData(BillingCountry.Kn)]
    [InlineData(BillingCountry.Lc)]
    [InlineData(BillingCountry.Mf)]
    [InlineData(BillingCountry.Pm)]
    [InlineData(BillingCountry.Vc)]
    [InlineData(BillingCountry.Ws)]
    [InlineData(BillingCountry.Sm)]
    [InlineData(BillingCountry.St)]
    [InlineData(BillingCountry.Sa)]
    [InlineData(BillingCountry.Sn)]
    [InlineData(BillingCountry.Rs)]
    [InlineData(BillingCountry.Sc)]
    [InlineData(BillingCountry.Sl)]
    [InlineData(BillingCountry.Sg)]
    [InlineData(BillingCountry.Sx)]
    [InlineData(BillingCountry.Sk)]
    [InlineData(BillingCountry.Si)]
    [InlineData(BillingCountry.Sb)]
    [InlineData(BillingCountry.So)]
    [InlineData(BillingCountry.Za)]
    [InlineData(BillingCountry.Gs)]
    [InlineData(BillingCountry.SS)]
    [InlineData(BillingCountry.Es)]
    [InlineData(BillingCountry.Lk)]
    [InlineData(BillingCountry.Sd)]
    [InlineData(BillingCountry.Sr)]
    [InlineData(BillingCountry.Sj)]
    [InlineData(BillingCountry.Sz)]
    [InlineData(BillingCountry.Se)]
    [InlineData(BillingCountry.Ch)]
    [InlineData(BillingCountry.Sy)]
    [InlineData(BillingCountry.Tw)]
    [InlineData(BillingCountry.Tj)]
    [InlineData(BillingCountry.Tz)]
    [InlineData(BillingCountry.Th)]
    [InlineData(BillingCountry.Tl)]
    [InlineData(BillingCountry.Tg)]
    [InlineData(BillingCountry.Tk)]
    [InlineData(BillingCountry.To)]
    [InlineData(BillingCountry.Tt)]
    [InlineData(BillingCountry.Tn)]
    [InlineData(BillingCountry.Tr)]
    [InlineData(BillingCountry.Tm)]
    [InlineData(BillingCountry.Tc)]
    [InlineData(BillingCountry.Tv)]
    [InlineData(BillingCountry.Ug)]
    [InlineData(BillingCountry.Ua)]
    [InlineData(BillingCountry.Ae)]
    [InlineData(BillingCountry.GB)]
    [InlineData(BillingCountry.Um)]
    [InlineData(BillingCountry.Us)]
    [InlineData(BillingCountry.Uy)]
    [InlineData(BillingCountry.Uz)]
    [InlineData(BillingCountry.Vu)]
    [InlineData(BillingCountry.Ve)]
    [InlineData(BillingCountry.Vn)]
    [InlineData(BillingCountry.Vg)]
    [InlineData(BillingCountry.Vi)]
    [InlineData(BillingCountry.Wf)]
    [InlineData(BillingCountry.Eh)]
    [InlineData(BillingCountry.Ye)]
    [InlineData(BillingCountry.Zm)]
    [InlineData(BillingCountry.Zw)]
    public void SerializationRoundtrip_Works(BillingCountry rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, BillingCountry> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, BillingCountry>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, BillingCountry>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, BillingCountry>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class CurrencyTest : TestBase
{
    [Theory]
    [InlineData(Currency.Aed)]
    [InlineData(Currency.All)]
    [InlineData(Currency.Amd)]
    [InlineData(Currency.Ang)]
    [InlineData(Currency.Aoa)]
    [InlineData(Currency.Ars)]
    [InlineData(Currency.Aud)]
    [InlineData(Currency.Awg)]
    [InlineData(Currency.Azn)]
    [InlineData(Currency.Bam)]
    [InlineData(Currency.Bbd)]
    [InlineData(Currency.Bdt)]
    [InlineData(Currency.Bgn)]
    [InlineData(Currency.Bhd)]
    [InlineData(Currency.Bif)]
    [InlineData(Currency.Bmd)]
    [InlineData(Currency.Bnd)]
    [InlineData(Currency.Bob)]
    [InlineData(Currency.Brl)]
    [InlineData(Currency.Bsd)]
    [InlineData(Currency.Bwp)]
    [InlineData(Currency.Byn)]
    [InlineData(Currency.Bzd)]
    [InlineData(Currency.Cad)]
    [InlineData(Currency.Chf)]
    [InlineData(Currency.Clp)]
    [InlineData(Currency.Cny)]
    [InlineData(Currency.Cop)]
    [InlineData(Currency.Crc)]
    [InlineData(Currency.Cup)]
    [InlineData(Currency.Cve)]
    [InlineData(Currency.Czk)]
    [InlineData(Currency.Djf)]
    [InlineData(Currency.Dkk)]
    [InlineData(Currency.Dop)]
    [InlineData(Currency.Dzd)]
    [InlineData(Currency.Egp)]
    [InlineData(Currency.Etb)]
    [InlineData(Currency.Eur)]
    [InlineData(Currency.Fjd)]
    [InlineData(Currency.Fkp)]
    [InlineData(Currency.Gbp)]
    [InlineData(Currency.Gel)]
    [InlineData(Currency.Ghs)]
    [InlineData(Currency.Gip)]
    [InlineData(Currency.Gmd)]
    [InlineData(Currency.Gnf)]
    [InlineData(Currency.Gtq)]
    [InlineData(Currency.Gyd)]
    [InlineData(Currency.Hkd)]
    [InlineData(Currency.Hnl)]
    [InlineData(Currency.Hrk)]
    [InlineData(Currency.Htg)]
    [InlineData(Currency.Huf)]
    [InlineData(Currency.Idr)]
    [InlineData(Currency.Ils)]
    [InlineData(Currency.Inr)]
    [InlineData(Currency.Iqd)]
    [InlineData(Currency.Jmd)]
    [InlineData(Currency.Jod)]
    [InlineData(Currency.Jpy)]
    [InlineData(Currency.Kes)]
    [InlineData(Currency.Kgs)]
    [InlineData(Currency.Khr)]
    [InlineData(Currency.Kmf)]
    [InlineData(Currency.Krw)]
    [InlineData(Currency.Kwd)]
    [InlineData(Currency.Kyd)]
    [InlineData(Currency.Kzt)]
    [InlineData(Currency.Lak)]
    [InlineData(Currency.Lbp)]
    [InlineData(Currency.Lkr)]
    [InlineData(Currency.Lrd)]
    [InlineData(Currency.Lsl)]
    [InlineData(Currency.Lyd)]
    [InlineData(Currency.Mad)]
    [InlineData(Currency.Mdl)]
    [InlineData(Currency.Mga)]
    [InlineData(Currency.Mkd)]
    [InlineData(Currency.Mmk)]
    [InlineData(Currency.Mnt)]
    [InlineData(Currency.Mop)]
    [InlineData(Currency.Mru)]
    [InlineData(Currency.Mur)]
    [InlineData(Currency.Mvr)]
    [InlineData(Currency.Mwk)]
    [InlineData(Currency.Mxn)]
    [InlineData(Currency.Myr)]
    [InlineData(Currency.Mzn)]
    [InlineData(Currency.Nad)]
    [InlineData(Currency.Ngn)]
    [InlineData(Currency.Nio)]
    [InlineData(Currency.Nok)]
    [InlineData(Currency.Npr)]
    [InlineData(Currency.Nzd)]
    [InlineData(Currency.Omr)]
    [InlineData(Currency.Pab)]
    [InlineData(Currency.Pen)]
    [InlineData(Currency.Pgk)]
    [InlineData(Currency.Php)]
    [InlineData(Currency.Pkr)]
    [InlineData(Currency.Pln)]
    [InlineData(Currency.Pyg)]
    [InlineData(Currency.Qar)]
    [InlineData(Currency.Ron)]
    [InlineData(Currency.Rsd)]
    [InlineData(Currency.Rub)]
    [InlineData(Currency.Rwf)]
    [InlineData(Currency.Sar)]
    [InlineData(Currency.Sbd)]
    [InlineData(Currency.Scr)]
    [InlineData(Currency.Sek)]
    [InlineData(Currency.Sgd)]
    [InlineData(Currency.Shp)]
    [InlineData(Currency.Sle)]
    [InlineData(Currency.Sll)]
    [InlineData(Currency.Sos)]
    [InlineData(Currency.Srd)]
    [InlineData(Currency.Ssp)]
    [InlineData(Currency.Stn)]
    [InlineData(Currency.Svc)]
    [InlineData(Currency.Szl)]
    [InlineData(Currency.Thb)]
    [InlineData(Currency.Tnd)]
    [InlineData(Currency.Top)]
    [InlineData(Currency.Try)]
    [InlineData(Currency.Ttd)]
    [InlineData(Currency.Twd)]
    [InlineData(Currency.Tzs)]
    [InlineData(Currency.Uah)]
    [InlineData(Currency.Ugx)]
    [InlineData(Currency.Usd)]
    [InlineData(Currency.Uyu)]
    [InlineData(Currency.Uzs)]
    [InlineData(Currency.Ves)]
    [InlineData(Currency.Vnd)]
    [InlineData(Currency.Vuv)]
    [InlineData(Currency.Wst)]
    [InlineData(Currency.Xaf)]
    [InlineData(Currency.Xcd)]
    [InlineData(Currency.Xof)]
    [InlineData(Currency.Xpf)]
    [InlineData(Currency.Yer)]
    [InlineData(Currency.Zar)]
    [InlineData(Currency.Zmw)]
    public void Validation_Works(Currency rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Currency> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Currency>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<DodoPaymentsInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Currency.Aed)]
    [InlineData(Currency.All)]
    [InlineData(Currency.Amd)]
    [InlineData(Currency.Ang)]
    [InlineData(Currency.Aoa)]
    [InlineData(Currency.Ars)]
    [InlineData(Currency.Aud)]
    [InlineData(Currency.Awg)]
    [InlineData(Currency.Azn)]
    [InlineData(Currency.Bam)]
    [InlineData(Currency.Bbd)]
    [InlineData(Currency.Bdt)]
    [InlineData(Currency.Bgn)]
    [InlineData(Currency.Bhd)]
    [InlineData(Currency.Bif)]
    [InlineData(Currency.Bmd)]
    [InlineData(Currency.Bnd)]
    [InlineData(Currency.Bob)]
    [InlineData(Currency.Brl)]
    [InlineData(Currency.Bsd)]
    [InlineData(Currency.Bwp)]
    [InlineData(Currency.Byn)]
    [InlineData(Currency.Bzd)]
    [InlineData(Currency.Cad)]
    [InlineData(Currency.Chf)]
    [InlineData(Currency.Clp)]
    [InlineData(Currency.Cny)]
    [InlineData(Currency.Cop)]
    [InlineData(Currency.Crc)]
    [InlineData(Currency.Cup)]
    [InlineData(Currency.Cve)]
    [InlineData(Currency.Czk)]
    [InlineData(Currency.Djf)]
    [InlineData(Currency.Dkk)]
    [InlineData(Currency.Dop)]
    [InlineData(Currency.Dzd)]
    [InlineData(Currency.Egp)]
    [InlineData(Currency.Etb)]
    [InlineData(Currency.Eur)]
    [InlineData(Currency.Fjd)]
    [InlineData(Currency.Fkp)]
    [InlineData(Currency.Gbp)]
    [InlineData(Currency.Gel)]
    [InlineData(Currency.Ghs)]
    [InlineData(Currency.Gip)]
    [InlineData(Currency.Gmd)]
    [InlineData(Currency.Gnf)]
    [InlineData(Currency.Gtq)]
    [InlineData(Currency.Gyd)]
    [InlineData(Currency.Hkd)]
    [InlineData(Currency.Hnl)]
    [InlineData(Currency.Hrk)]
    [InlineData(Currency.Htg)]
    [InlineData(Currency.Huf)]
    [InlineData(Currency.Idr)]
    [InlineData(Currency.Ils)]
    [InlineData(Currency.Inr)]
    [InlineData(Currency.Iqd)]
    [InlineData(Currency.Jmd)]
    [InlineData(Currency.Jod)]
    [InlineData(Currency.Jpy)]
    [InlineData(Currency.Kes)]
    [InlineData(Currency.Kgs)]
    [InlineData(Currency.Khr)]
    [InlineData(Currency.Kmf)]
    [InlineData(Currency.Krw)]
    [InlineData(Currency.Kwd)]
    [InlineData(Currency.Kyd)]
    [InlineData(Currency.Kzt)]
    [InlineData(Currency.Lak)]
    [InlineData(Currency.Lbp)]
    [InlineData(Currency.Lkr)]
    [InlineData(Currency.Lrd)]
    [InlineData(Currency.Lsl)]
    [InlineData(Currency.Lyd)]
    [InlineData(Currency.Mad)]
    [InlineData(Currency.Mdl)]
    [InlineData(Currency.Mga)]
    [InlineData(Currency.Mkd)]
    [InlineData(Currency.Mmk)]
    [InlineData(Currency.Mnt)]
    [InlineData(Currency.Mop)]
    [InlineData(Currency.Mru)]
    [InlineData(Currency.Mur)]
    [InlineData(Currency.Mvr)]
    [InlineData(Currency.Mwk)]
    [InlineData(Currency.Mxn)]
    [InlineData(Currency.Myr)]
    [InlineData(Currency.Mzn)]
    [InlineData(Currency.Nad)]
    [InlineData(Currency.Ngn)]
    [InlineData(Currency.Nio)]
    [InlineData(Currency.Nok)]
    [InlineData(Currency.Npr)]
    [InlineData(Currency.Nzd)]
    [InlineData(Currency.Omr)]
    [InlineData(Currency.Pab)]
    [InlineData(Currency.Pen)]
    [InlineData(Currency.Pgk)]
    [InlineData(Currency.Php)]
    [InlineData(Currency.Pkr)]
    [InlineData(Currency.Pln)]
    [InlineData(Currency.Pyg)]
    [InlineData(Currency.Qar)]
    [InlineData(Currency.Ron)]
    [InlineData(Currency.Rsd)]
    [InlineData(Currency.Rub)]
    [InlineData(Currency.Rwf)]
    [InlineData(Currency.Sar)]
    [InlineData(Currency.Sbd)]
    [InlineData(Currency.Scr)]
    [InlineData(Currency.Sek)]
    [InlineData(Currency.Sgd)]
    [InlineData(Currency.Shp)]
    [InlineData(Currency.Sle)]
    [InlineData(Currency.Sll)]
    [InlineData(Currency.Sos)]
    [InlineData(Currency.Srd)]
    [InlineData(Currency.Ssp)]
    [InlineData(Currency.Stn)]
    [InlineData(Currency.Svc)]
    [InlineData(Currency.Szl)]
    [InlineData(Currency.Thb)]
    [InlineData(Currency.Tnd)]
    [InlineData(Currency.Top)]
    [InlineData(Currency.Try)]
    [InlineData(Currency.Ttd)]
    [InlineData(Currency.Twd)]
    [InlineData(Currency.Tzs)]
    [InlineData(Currency.Uah)]
    [InlineData(Currency.Ugx)]
    [InlineData(Currency.Usd)]
    [InlineData(Currency.Uyu)]
    [InlineData(Currency.Uzs)]
    [InlineData(Currency.Ves)]
    [InlineData(Currency.Vnd)]
    [InlineData(Currency.Vuv)]
    [InlineData(Currency.Wst)]
    [InlineData(Currency.Xaf)]
    [InlineData(Currency.Xcd)]
    [InlineData(Currency.Xof)]
    [InlineData(Currency.Xpf)]
    [InlineData(Currency.Yer)]
    [InlineData(Currency.Zar)]
    [InlineData(Currency.Zmw)]
    public void SerializationRoundtrip_Works(Currency rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Currency> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Currency>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Currency>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Currency>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class SortByTest : TestBase
{
    [Theory]
    [InlineData(SortBy.CreatedAt)]
    [InlineData(SortBy.Amount)]
    public void Validation_Works(SortBy rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, SortBy> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, SortBy>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<DodoPaymentsInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(SortBy.CreatedAt)]
    [InlineData(SortBy.Amount)]
    public void SerializationRoundtrip_Works(SortBy rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, SortBy> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, SortBy>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, SortBy>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, SortBy>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class SortOrderTest : TestBase
{
    [Theory]
    [InlineData(SortOrder.Asc)]
    [InlineData(SortOrder.Desc)]
    public void Validation_Works(SortOrder rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, SortOrder> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, SortOrder>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<DodoPaymentsInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(SortOrder.Asc)]
    [InlineData(SortOrder.Desc)]
    public void SerializationRoundtrip_Works(SortOrder rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, SortOrder> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, SortOrder>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, SortOrder>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, SortOrder>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class StatusTest : TestBase
{
    [Theory]
    [InlineData(Status.Succeeded)]
    [InlineData(Status.Failed)]
    [InlineData(Status.Cancelled)]
    [InlineData(Status.Processing)]
    [InlineData(Status.RequiresCustomerAction)]
    [InlineData(Status.RequiresMerchantAction)]
    [InlineData(Status.RequiresPaymentMethod)]
    [InlineData(Status.RequiresConfirmation)]
    [InlineData(Status.RequiresCapture)]
    [InlineData(Status.PartiallyCaptured)]
    [InlineData(Status.PartiallyCapturedAndCapturable)]
    public void Validation_Works(Status rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Status> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Status>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<DodoPaymentsInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Status.Succeeded)]
    [InlineData(Status.Failed)]
    [InlineData(Status.Cancelled)]
    [InlineData(Status.Processing)]
    [InlineData(Status.RequiresCustomerAction)]
    [InlineData(Status.RequiresMerchantAction)]
    [InlineData(Status.RequiresPaymentMethod)]
    [InlineData(Status.RequiresConfirmation)]
    [InlineData(Status.RequiresCapture)]
    [InlineData(Status.PartiallyCaptured)]
    [InlineData(Status.PartiallyCapturedAndCapturable)]
    public void SerializationRoundtrip_Works(Status rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Status> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Status>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Status>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Status>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class PaymentListParamsStatusTest : TestBase
{
    [Theory]
    [InlineData(PaymentListParamsStatus.Succeeded)]
    [InlineData(PaymentListParamsStatus.Failed)]
    [InlineData(PaymentListParamsStatus.Cancelled)]
    [InlineData(PaymentListParamsStatus.Processing)]
    [InlineData(PaymentListParamsStatus.RequiresCustomerAction)]
    [InlineData(PaymentListParamsStatus.RequiresMerchantAction)]
    [InlineData(PaymentListParamsStatus.RequiresPaymentMethod)]
    [InlineData(PaymentListParamsStatus.RequiresConfirmation)]
    [InlineData(PaymentListParamsStatus.RequiresCapture)]
    [InlineData(PaymentListParamsStatus.PartiallyCaptured)]
    [InlineData(PaymentListParamsStatus.PartiallyCapturedAndCapturable)]
    public void Validation_Works(PaymentListParamsStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, PaymentListParamsStatus> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, PaymentListParamsStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<DodoPaymentsInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(PaymentListParamsStatus.Succeeded)]
    [InlineData(PaymentListParamsStatus.Failed)]
    [InlineData(PaymentListParamsStatus.Cancelled)]
    [InlineData(PaymentListParamsStatus.Processing)]
    [InlineData(PaymentListParamsStatus.RequiresCustomerAction)]
    [InlineData(PaymentListParamsStatus.RequiresMerchantAction)]
    [InlineData(PaymentListParamsStatus.RequiresPaymentMethod)]
    [InlineData(PaymentListParamsStatus.RequiresConfirmation)]
    [InlineData(PaymentListParamsStatus.RequiresCapture)]
    [InlineData(PaymentListParamsStatus.PartiallyCaptured)]
    [InlineData(PaymentListParamsStatus.PartiallyCapturedAndCapturable)]
    public void SerializationRoundtrip_Works(PaymentListParamsStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, PaymentListParamsStatus> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, PaymentListParamsStatus>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, PaymentListParamsStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, PaymentListParamsStatus>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
