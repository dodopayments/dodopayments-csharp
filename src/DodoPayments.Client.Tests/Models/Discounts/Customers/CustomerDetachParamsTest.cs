using System;
using DodoPayments.Client.Models.Discounts.Customers;

namespace DodoPayments.Client.Tests.Models.Discounts.Customers;

public class CustomerDetachParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new CustomerDetachParams
        {
            DiscountID = "discount_id",
            CustomerID = "customer_id",
        };

        string expectedDiscountID = "discount_id";
        string expectedCustomerID = "customer_id";

        Assert.Equal(expectedDiscountID, parameters.DiscountID);
        Assert.Equal(expectedCustomerID, parameters.CustomerID);
    }

    [Fact]
    public void Url_Works()
    {
        CustomerDetachParams parameters = new()
        {
            DiscountID = "discount_id",
            CustomerID = "customer_id",
        };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://live.dodopayments.com/discounts/discount_id/customers/customer_id"
                ),
                url
            )
        );
    }

    [Fact]
    public void Url_EscapesPathParams()
    {
        CustomerDetachParams parameters = new()
        {
            DiscountID = "../a b?c",
            CustomerID = "../a b?c",
        };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://live.dodopayments.com/discounts/..%2Fa%20b%3Fc/customers/..%2Fa%20b%3Fc"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new CustomerDetachParams
        {
            DiscountID = "discount_id",
            CustomerID = "customer_id",
        };

        CustomerDetachParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
