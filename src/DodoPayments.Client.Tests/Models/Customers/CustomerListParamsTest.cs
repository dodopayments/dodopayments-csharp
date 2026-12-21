using System;
using System.Collections.Generic;
using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;
using DodoPayments.Client.Models.Customers;

namespace DodoPayments.Client.Tests.Models.Customers;

public class CustomerListParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new CustomerListParams
        {
            BillingCountry = [BillingCountry.Af],
            CreatedAtGte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreatedAtLte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Email = "email",
            HasActiveSubscription = true,
            HasSucceededPayment = true,
            Name = "name",
            PageNumber = 0,
            PageSize = 0,
            Q = "q",
            SortBy = SortBy.CreatedAt,
            SortOrder = SortOrder.Asc,
        };

        List<ApiEnum<string, BillingCountry>> expectedBillingCountry = [BillingCountry.Af];
        DateTimeOffset expectedCreatedAtGte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        DateTimeOffset expectedCreatedAtLte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedEmail = "email";
        bool expectedHasActiveSubscription = true;
        bool expectedHasSucceededPayment = true;
        string expectedName = "name";
        int expectedPageNumber = 0;
        int expectedPageSize = 0;
        string expectedQ = "q";
        ApiEnum<string, SortBy> expectedSortBy = SortBy.CreatedAt;
        ApiEnum<string, SortOrder> expectedSortOrder = SortOrder.Asc;

        Assert.NotNull(parameters.BillingCountry);
        Assert.Equal(expectedBillingCountry.Count, parameters.BillingCountry.Count);
        for (int i = 0; i < expectedBillingCountry.Count; i++)
        {
            Assert.Equal(expectedBillingCountry[i], parameters.BillingCountry[i]);
        }
        Assert.Equal(expectedCreatedAtGte, parameters.CreatedAtGte);
        Assert.Equal(expectedCreatedAtLte, parameters.CreatedAtLte);
        Assert.Equal(expectedEmail, parameters.Email);
        Assert.Equal(expectedHasActiveSubscription, parameters.HasActiveSubscription);
        Assert.Equal(expectedHasSucceededPayment, parameters.HasSucceededPayment);
        Assert.Equal(expectedName, parameters.Name);
        Assert.Equal(expectedPageNumber, parameters.PageNumber);
        Assert.Equal(expectedPageSize, parameters.PageSize);
        Assert.Equal(expectedQ, parameters.Q);
        Assert.Equal(expectedSortBy, parameters.SortBy);
        Assert.Equal(expectedSortOrder, parameters.SortOrder);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new CustomerListParams { };

        Assert.Null(parameters.BillingCountry);
        Assert.False(parameters.RawQueryData.ContainsKey("billing_country"));
        Assert.Null(parameters.CreatedAtGte);
        Assert.False(parameters.RawQueryData.ContainsKey("created_at_gte"));
        Assert.Null(parameters.CreatedAtLte);
        Assert.False(parameters.RawQueryData.ContainsKey("created_at_lte"));
        Assert.Null(parameters.Email);
        Assert.False(parameters.RawQueryData.ContainsKey("email"));
        Assert.Null(parameters.HasActiveSubscription);
        Assert.False(parameters.RawQueryData.ContainsKey("has_active_subscription"));
        Assert.Null(parameters.HasSucceededPayment);
        Assert.False(parameters.RawQueryData.ContainsKey("has_succeeded_payment"));
        Assert.Null(parameters.Name);
        Assert.False(parameters.RawQueryData.ContainsKey("name"));
        Assert.Null(parameters.PageNumber);
        Assert.False(parameters.RawQueryData.ContainsKey("page_number"));
        Assert.Null(parameters.PageSize);
        Assert.False(parameters.RawQueryData.ContainsKey("page_size"));
        Assert.Null(parameters.Q);
        Assert.False(parameters.RawQueryData.ContainsKey("q"));
        Assert.Null(parameters.SortBy);
        Assert.False(parameters.RawQueryData.ContainsKey("sort_by"));
        Assert.Null(parameters.SortOrder);
        Assert.False(parameters.RawQueryData.ContainsKey("sort_order"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new CustomerListParams
        {
            // Null should be interpreted as omitted for these properties
            BillingCountry = null,
            CreatedAtGte = null,
            CreatedAtLte = null,
            Email = null,
            HasActiveSubscription = null,
            HasSucceededPayment = null,
            Name = null,
            PageNumber = null,
            PageSize = null,
            Q = null,
            SortBy = null,
            SortOrder = null,
        };

        Assert.Null(parameters.BillingCountry);
        Assert.False(parameters.RawQueryData.ContainsKey("billing_country"));
        Assert.Null(parameters.CreatedAtGte);
        Assert.False(parameters.RawQueryData.ContainsKey("created_at_gte"));
        Assert.Null(parameters.CreatedAtLte);
        Assert.False(parameters.RawQueryData.ContainsKey("created_at_lte"));
        Assert.Null(parameters.Email);
        Assert.False(parameters.RawQueryData.ContainsKey("email"));
        Assert.Null(parameters.HasActiveSubscription);
        Assert.False(parameters.RawQueryData.ContainsKey("has_active_subscription"));
        Assert.Null(parameters.HasSucceededPayment);
        Assert.False(parameters.RawQueryData.ContainsKey("has_succeeded_payment"));
        Assert.Null(parameters.Name);
        Assert.False(parameters.RawQueryData.ContainsKey("name"));
        Assert.Null(parameters.PageNumber);
        Assert.False(parameters.RawQueryData.ContainsKey("page_number"));
        Assert.Null(parameters.PageSize);
        Assert.False(parameters.RawQueryData.ContainsKey("page_size"));
        Assert.Null(parameters.Q);
        Assert.False(parameters.RawQueryData.ContainsKey("q"));
        Assert.Null(parameters.SortBy);
        Assert.False(parameters.RawQueryData.ContainsKey("sort_by"));
        Assert.Null(parameters.SortOrder);
        Assert.False(parameters.RawQueryData.ContainsKey("sort_order"));
    }

    [Fact]
    public void Url_Works()
    {
        CustomerListParams parameters = new()
        {
            BillingCountry = [BillingCountry.Af],
            CreatedAtGte = DateTimeOffset.Parse("2019-12-27T18:11:19.117+00:00"),
            CreatedAtLte = DateTimeOffset.Parse("2019-12-27T18:11:19.117+00:00"),
            Email = "email",
            HasActiveSubscription = true,
            HasSucceededPayment = true,
            Name = "name",
            PageNumber = 0,
            PageSize = 0,
            Q = "q",
            SortBy = SortBy.CreatedAt,
            SortOrder = SortOrder.Asc,
        };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://live.dodopayments.com/customers?billing_country=AF&created_at_gte=2019-12-27T18%3a11%3a19.117%2b00%3a00&created_at_lte=2019-12-27T18%3a11%3a19.117%2b00%3a00&email=email&has_active_subscription=true&has_succeeded_payment=true&name=name&page_number=0&page_size=0&q=q&sort_by=created_at&sort_order=asc"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new CustomerListParams
        {
            BillingCountry = [BillingCountry.Af],
            CreatedAtGte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreatedAtLte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Email = "email",
            HasActiveSubscription = true,
            HasSucceededPayment = true,
            Name = "name",
            PageNumber = 0,
            PageSize = 0,
            Q = "q",
            SortBy = SortBy.CreatedAt,
            SortOrder = SortOrder.Asc,
        };

        CustomerListParams copied = new(parameters);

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

public class SortByTest : TestBase
{
    [Theory]
    [InlineData(SortBy.CreatedAt)]
    [InlineData(SortBy.Name)]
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
    [InlineData(SortBy.Name)]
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
