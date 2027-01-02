using System;
using System.Collections.Generic;
using DodoPayments.Client.Models.Discounts.Customers;

namespace DodoPayments.Client.Tests.Models.Discounts.Customers;

public class CustomerAttachParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new CustomerAttachParams
        {
            DiscountID = "discount_id",
            CustomerIds = ["string"],
        };

        string expectedDiscountID = "discount_id";
        List<string> expectedCustomerIds = ["string"];

        Assert.Equal(expectedDiscountID, parameters.DiscountID);
        Assert.Equal(expectedCustomerIds.Count, parameters.CustomerIds.Count);
        for (int i = 0; i < expectedCustomerIds.Count; i++)
        {
            Assert.Equal(expectedCustomerIds[i], parameters.CustomerIds[i]);
        }
    }

    [Fact]
    public void Url_Works()
    {
        CustomerAttachParams parameters = new()
        {
            DiscountID = "discount_id",
            CustomerIds = ["string"],
        };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://live.dodopayments.com/discounts/discount_id/customers"),
                url
            )
        );
    }

    [Fact]
    public void Url_EscapesPathParams()
    {
        CustomerAttachParams parameters = new()
        {
            DiscountID = "../a b?c",
            CustomerIds = ["string"],
        };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://live.dodopayments.com/discounts/..%2Fa%20b%3Fc/customers"),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new CustomerAttachParams
        {
            DiscountID = "discount_id",
            CustomerIds = ["string"],
        };

        CustomerAttachParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
