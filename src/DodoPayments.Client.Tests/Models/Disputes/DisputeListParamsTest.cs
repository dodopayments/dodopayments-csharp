using System;
using System.Collections.Generic;
using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;
using DodoPayments.Client.Models.Disputes;

namespace DodoPayments.Client.Tests.Models.Disputes;

public class DisputeListParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new DisputeListParams
        {
            AmountGte = 0,
            AmountLte = 0,
            BillingCountry = [BillingCountry.Af],
            CreatedAtGte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreatedAtLte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = Currency.Aed,
            CustomerID = "customer_id",
            DisputeStage = DisputeStage.PreDispute,
            DisputeStages = [DisputeListParamsDisputeStage.PreDispute],
            DisputeStatus = DisputeStatus.DisputeOpened,
            DisputeStatuses = [DisputeListParamsDisputeStatus.DisputeOpened],
            PageNumber = 0,
            PageSize = 0,
            SortBy = SortBy.CreatedAt,
            SortOrder = SortOrder.Asc,
        };

        long expectedAmountGte = 0;
        long expectedAmountLte = 0;
        List<ApiEnum<string, BillingCountry>> expectedBillingCountry = [BillingCountry.Af];
        DateTimeOffset expectedCreatedAtGte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        DateTimeOffset expectedCreatedAtLte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, Currency> expectedCurrency = Currency.Aed;
        string expectedCustomerID = "customer_id";
        ApiEnum<string, DisputeStage> expectedDisputeStage = DisputeStage.PreDispute;
        List<ApiEnum<string, DisputeListParamsDisputeStage>> expectedDisputeStages =
        [
            DisputeListParamsDisputeStage.PreDispute,
        ];
        ApiEnum<string, DisputeStatus> expectedDisputeStatus = DisputeStatus.DisputeOpened;
        List<ApiEnum<string, DisputeListParamsDisputeStatus>> expectedDisputeStatuses =
        [
            DisputeListParamsDisputeStatus.DisputeOpened,
        ];
        int expectedPageNumber = 0;
        int expectedPageSize = 0;
        ApiEnum<string, SortBy> expectedSortBy = SortBy.CreatedAt;
        ApiEnum<string, SortOrder> expectedSortOrder = SortOrder.Asc;

        Assert.Equal(expectedAmountGte, parameters.AmountGte);
        Assert.Equal(expectedAmountLte, parameters.AmountLte);
        Assert.NotNull(parameters.BillingCountry);
        Assert.Equal(expectedBillingCountry.Count, parameters.BillingCountry.Count);
        for (int i = 0; i < expectedBillingCountry.Count; i++)
        {
            Assert.Equal(expectedBillingCountry[i], parameters.BillingCountry[i]);
        }
        Assert.Equal(expectedCreatedAtGte, parameters.CreatedAtGte);
        Assert.Equal(expectedCreatedAtLte, parameters.CreatedAtLte);
        Assert.Equal(expectedCurrency, parameters.Currency);
        Assert.Equal(expectedCustomerID, parameters.CustomerID);
        Assert.Equal(expectedDisputeStage, parameters.DisputeStage);
        Assert.NotNull(parameters.DisputeStages);
        Assert.Equal(expectedDisputeStages.Count, parameters.DisputeStages.Count);
        for (int i = 0; i < expectedDisputeStages.Count; i++)
        {
            Assert.Equal(expectedDisputeStages[i], parameters.DisputeStages[i]);
        }
        Assert.Equal(expectedDisputeStatus, parameters.DisputeStatus);
        Assert.NotNull(parameters.DisputeStatuses);
        Assert.Equal(expectedDisputeStatuses.Count, parameters.DisputeStatuses.Count);
        for (int i = 0; i < expectedDisputeStatuses.Count; i++)
        {
            Assert.Equal(expectedDisputeStatuses[i], parameters.DisputeStatuses[i]);
        }
        Assert.Equal(expectedPageNumber, parameters.PageNumber);
        Assert.Equal(expectedPageSize, parameters.PageSize);
        Assert.Equal(expectedSortBy, parameters.SortBy);
        Assert.Equal(expectedSortOrder, parameters.SortOrder);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new DisputeListParams { };

        Assert.Null(parameters.AmountGte);
        Assert.False(parameters.RawQueryData.ContainsKey("amount_gte"));
        Assert.Null(parameters.AmountLte);
        Assert.False(parameters.RawQueryData.ContainsKey("amount_lte"));
        Assert.Null(parameters.BillingCountry);
        Assert.False(parameters.RawQueryData.ContainsKey("billing_country"));
        Assert.Null(parameters.CreatedAtGte);
        Assert.False(parameters.RawQueryData.ContainsKey("created_at_gte"));
        Assert.Null(parameters.CreatedAtLte);
        Assert.False(parameters.RawQueryData.ContainsKey("created_at_lte"));
        Assert.Null(parameters.Currency);
        Assert.False(parameters.RawQueryData.ContainsKey("currency"));
        Assert.Null(parameters.CustomerID);
        Assert.False(parameters.RawQueryData.ContainsKey("customer_id"));
        Assert.Null(parameters.DisputeStage);
        Assert.False(parameters.RawQueryData.ContainsKey("dispute_stage"));
        Assert.Null(parameters.DisputeStages);
        Assert.False(parameters.RawQueryData.ContainsKey("dispute_stages"));
        Assert.Null(parameters.DisputeStatus);
        Assert.False(parameters.RawQueryData.ContainsKey("dispute_status"));
        Assert.Null(parameters.DisputeStatuses);
        Assert.False(parameters.RawQueryData.ContainsKey("dispute_statuses"));
        Assert.Null(parameters.PageNumber);
        Assert.False(parameters.RawQueryData.ContainsKey("page_number"));
        Assert.Null(parameters.PageSize);
        Assert.False(parameters.RawQueryData.ContainsKey("page_size"));
        Assert.Null(parameters.SortBy);
        Assert.False(parameters.RawQueryData.ContainsKey("sort_by"));
        Assert.Null(parameters.SortOrder);
        Assert.False(parameters.RawQueryData.ContainsKey("sort_order"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new DisputeListParams
        {
            // Null should be interpreted as omitted for these properties
            AmountGte = null,
            AmountLte = null,
            BillingCountry = null,
            CreatedAtGte = null,
            CreatedAtLte = null,
            Currency = null,
            CustomerID = null,
            DisputeStage = null,
            DisputeStages = null,
            DisputeStatus = null,
            DisputeStatuses = null,
            PageNumber = null,
            PageSize = null,
            SortBy = null,
            SortOrder = null,
        };

        Assert.Null(parameters.AmountGte);
        Assert.False(parameters.RawQueryData.ContainsKey("amount_gte"));
        Assert.Null(parameters.AmountLte);
        Assert.False(parameters.RawQueryData.ContainsKey("amount_lte"));
        Assert.Null(parameters.BillingCountry);
        Assert.False(parameters.RawQueryData.ContainsKey("billing_country"));
        Assert.Null(parameters.CreatedAtGte);
        Assert.False(parameters.RawQueryData.ContainsKey("created_at_gte"));
        Assert.Null(parameters.CreatedAtLte);
        Assert.False(parameters.RawQueryData.ContainsKey("created_at_lte"));
        Assert.Null(parameters.Currency);
        Assert.False(parameters.RawQueryData.ContainsKey("currency"));
        Assert.Null(parameters.CustomerID);
        Assert.False(parameters.RawQueryData.ContainsKey("customer_id"));
        Assert.Null(parameters.DisputeStage);
        Assert.False(parameters.RawQueryData.ContainsKey("dispute_stage"));
        Assert.Null(parameters.DisputeStages);
        Assert.False(parameters.RawQueryData.ContainsKey("dispute_stages"));
        Assert.Null(parameters.DisputeStatus);
        Assert.False(parameters.RawQueryData.ContainsKey("dispute_status"));
        Assert.Null(parameters.DisputeStatuses);
        Assert.False(parameters.RawQueryData.ContainsKey("dispute_statuses"));
        Assert.Null(parameters.PageNumber);
        Assert.False(parameters.RawQueryData.ContainsKey("page_number"));
        Assert.Null(parameters.PageSize);
        Assert.False(parameters.RawQueryData.ContainsKey("page_size"));
        Assert.Null(parameters.SortBy);
        Assert.False(parameters.RawQueryData.ContainsKey("sort_by"));
        Assert.Null(parameters.SortOrder);
        Assert.False(parameters.RawQueryData.ContainsKey("sort_order"));
    }

    [Fact]
    public void Url_Works()
    {
        DisputeListParams parameters = new()
        {
            AmountGte = 0,
            AmountLte = 0,
            BillingCountry = [BillingCountry.Af],
            CreatedAtGte = DateTimeOffset.Parse("2019-12-27T18:11:19.117+00:00"),
            CreatedAtLte = DateTimeOffset.Parse("2019-12-27T18:11:19.117+00:00"),
            Currency = Currency.Aed,
            CustomerID = "customer_id",
            DisputeStage = DisputeStage.PreDispute,
            DisputeStages = [DisputeListParamsDisputeStage.PreDispute],
            DisputeStatus = DisputeStatus.DisputeOpened,
            DisputeStatuses = [DisputeListParamsDisputeStatus.DisputeOpened],
            PageNumber = 0,
            PageSize = 0,
            SortBy = SortBy.CreatedAt,
            SortOrder = SortOrder.Asc,
        };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://live.dodopayments.com/disputes?amount_gte=0&amount_lte=0&billing_country=AF&created_at_gte=2019-12-27T18%3a11%3a19.117%2b00%3a00&created_at_lte=2019-12-27T18%3a11%3a19.117%2b00%3a00&currency=AED&customer_id=customer_id&dispute_stage=pre_dispute&dispute_stages=pre_dispute&dispute_status=dispute_opened&dispute_statuses=dispute_opened&page_number=0&page_size=0&sort_by=created_at&sort_order=asc"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new DisputeListParams
        {
            AmountGte = 0,
            AmountLte = 0,
            BillingCountry = [BillingCountry.Af],
            CreatedAtGte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreatedAtLte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = Currency.Aed,
            CustomerID = "customer_id",
            DisputeStage = DisputeStage.PreDispute,
            DisputeStages = [DisputeListParamsDisputeStage.PreDispute],
            DisputeStatus = DisputeStatus.DisputeOpened,
            DisputeStatuses = [DisputeListParamsDisputeStatus.DisputeOpened],
            PageNumber = 0,
            PageSize = 0,
            SortBy = SortBy.CreatedAt,
            SortOrder = SortOrder.Asc,
        };

        DisputeListParams copied = new(parameters);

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

public class DisputeStageTest : TestBase
{
    [Theory]
    [InlineData(DisputeStage.PreDispute)]
    [InlineData(DisputeStage.Dispute)]
    [InlineData(DisputeStage.PreArbitration)]
    public void Validation_Works(DisputeStage rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, DisputeStage> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, DisputeStage>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<DodoPaymentsInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(DisputeStage.PreDispute)]
    [InlineData(DisputeStage.Dispute)]
    [InlineData(DisputeStage.PreArbitration)]
    public void SerializationRoundtrip_Works(DisputeStage rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, DisputeStage> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, DisputeStage>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, DisputeStage>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, DisputeStage>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class DisputeListParamsDisputeStageTest : TestBase
{
    [Theory]
    [InlineData(DisputeListParamsDisputeStage.PreDispute)]
    [InlineData(DisputeListParamsDisputeStage.Dispute)]
    [InlineData(DisputeListParamsDisputeStage.PreArbitration)]
    public void Validation_Works(DisputeListParamsDisputeStage rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, DisputeListParamsDisputeStage> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, DisputeListParamsDisputeStage>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<DodoPaymentsInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(DisputeListParamsDisputeStage.PreDispute)]
    [InlineData(DisputeListParamsDisputeStage.Dispute)]
    [InlineData(DisputeListParamsDisputeStage.PreArbitration)]
    public void SerializationRoundtrip_Works(DisputeListParamsDisputeStage rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, DisputeListParamsDisputeStage> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, DisputeListParamsDisputeStage>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, DisputeListParamsDisputeStage>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, DisputeListParamsDisputeStage>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class DisputeStatusTest : TestBase
{
    [Theory]
    [InlineData(DisputeStatus.DisputeOpened)]
    [InlineData(DisputeStatus.DisputeExpired)]
    [InlineData(DisputeStatus.DisputeAccepted)]
    [InlineData(DisputeStatus.DisputeCancelled)]
    [InlineData(DisputeStatus.DisputeChallenged)]
    [InlineData(DisputeStatus.DisputeWon)]
    [InlineData(DisputeStatus.DisputeLost)]
    public void Validation_Works(DisputeStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, DisputeStatus> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, DisputeStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<DodoPaymentsInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(DisputeStatus.DisputeOpened)]
    [InlineData(DisputeStatus.DisputeExpired)]
    [InlineData(DisputeStatus.DisputeAccepted)]
    [InlineData(DisputeStatus.DisputeCancelled)]
    [InlineData(DisputeStatus.DisputeChallenged)]
    [InlineData(DisputeStatus.DisputeWon)]
    [InlineData(DisputeStatus.DisputeLost)]
    public void SerializationRoundtrip_Works(DisputeStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, DisputeStatus> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, DisputeStatus>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, DisputeStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, DisputeStatus>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class DisputeListParamsDisputeStatusTest : TestBase
{
    [Theory]
    [InlineData(DisputeListParamsDisputeStatus.DisputeOpened)]
    [InlineData(DisputeListParamsDisputeStatus.DisputeExpired)]
    [InlineData(DisputeListParamsDisputeStatus.DisputeAccepted)]
    [InlineData(DisputeListParamsDisputeStatus.DisputeCancelled)]
    [InlineData(DisputeListParamsDisputeStatus.DisputeChallenged)]
    [InlineData(DisputeListParamsDisputeStatus.DisputeWon)]
    [InlineData(DisputeListParamsDisputeStatus.DisputeLost)]
    public void Validation_Works(DisputeListParamsDisputeStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, DisputeListParamsDisputeStatus> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, DisputeListParamsDisputeStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<DodoPaymentsInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(DisputeListParamsDisputeStatus.DisputeOpened)]
    [InlineData(DisputeListParamsDisputeStatus.DisputeExpired)]
    [InlineData(DisputeListParamsDisputeStatus.DisputeAccepted)]
    [InlineData(DisputeListParamsDisputeStatus.DisputeCancelled)]
    [InlineData(DisputeListParamsDisputeStatus.DisputeChallenged)]
    [InlineData(DisputeListParamsDisputeStatus.DisputeWon)]
    [InlineData(DisputeListParamsDisputeStatus.DisputeLost)]
    public void SerializationRoundtrip_Works(DisputeListParamsDisputeStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, DisputeListParamsDisputeStatus> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, DisputeListParamsDisputeStatus>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, DisputeListParamsDisputeStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, DisputeListParamsDisputeStatus>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class SortByTest : TestBase
{
    [Theory]
    [InlineData(SortBy.CreatedAt)]
    [InlineData(SortBy.RespondBy)]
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
    [InlineData(SortBy.RespondBy)]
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
