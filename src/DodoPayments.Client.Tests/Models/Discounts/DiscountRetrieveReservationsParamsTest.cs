using System;
using DodoPayments.Client.Models.Discounts;

namespace DodoPayments.Client.Tests.Models.Discounts;

public class DiscountRetrieveReservationsParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new DiscountRetrieveReservationsParams
        {
            DiscountID = "dsc_qxxEmg5PuM1uNTE0LgkP9",
        };

        string expectedDiscountID = "dsc_qxxEmg5PuM1uNTE0LgkP9";

        Assert.Equal(expectedDiscountID, parameters.DiscountID);
    }

    [Fact]
    public void Url_Works()
    {
        DiscountRetrieveReservationsParams parameters = new()
        {
            DiscountID = "dsc_qxxEmg5PuM1uNTE0LgkP9",
        };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://live.dodopayments.com/discounts/dsc_qxxEmg5PuM1uNTE0LgkP9/reservations"
                ),
                url
            )
        );
    }

    [Fact]
    public void Url_EscapesPathParams()
    {
        DiscountRetrieveReservationsParams parameters = new() { DiscountID = "../a b?c" };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://live.dodopayments.com/discounts/..%2Fa%20b%3Fc/reservations"),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new DiscountRetrieveReservationsParams
        {
            DiscountID = "dsc_qxxEmg5PuM1uNTE0LgkP9",
        };

        DiscountRetrieveReservationsParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
