using System;
using DodoPayments.Client.Models.Entitlements.Grants;

namespace DodoPayments.Client.Tests.Models.Entitlements.Grants;

public class GrantCreateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new GrantCreateParams
        {
            ID = "ent_jt7jcvI79Xh8eehqgWdcm",
            CustomerID = "customer_id",
            SubscriptionID = "subscription_id",
        };

        string expectedID = "ent_jt7jcvI79Xh8eehqgWdcm";
        string expectedCustomerID = "customer_id";
        string expectedSubscriptionID = "subscription_id";

        Assert.Equal(expectedID, parameters.ID);
        Assert.Equal(expectedCustomerID, parameters.CustomerID);
        Assert.Equal(expectedSubscriptionID, parameters.SubscriptionID);
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new GrantCreateParams
        {
            ID = "ent_jt7jcvI79Xh8eehqgWdcm",
            CustomerID = "customer_id",
        };

        Assert.Null(parameters.SubscriptionID);
        Assert.False(parameters.RawBodyData.ContainsKey("subscription_id"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new GrantCreateParams
        {
            ID = "ent_jt7jcvI79Xh8eehqgWdcm",
            CustomerID = "customer_id",

            SubscriptionID = null,
        };

        Assert.Null(parameters.SubscriptionID);
        Assert.True(parameters.RawBodyData.ContainsKey("subscription_id"));
    }

    [Fact]
    public void Url_Works()
    {
        GrantCreateParams parameters = new()
        {
            ID = "ent_jt7jcvI79Xh8eehqgWdcm",
            CustomerID = "customer_id",
        };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://live.dodopayments.com/entitlements/ent_jt7jcvI79Xh8eehqgWdcm/grants"
                ),
                url
            )
        );
    }

    [Fact]
    public void Url_EscapesPathParams()
    {
        GrantCreateParams parameters = new() { ID = "../a b?c", CustomerID = "customer_id" };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://live.dodopayments.com/entitlements/..%2Fa%20b%3Fc/grants"),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new GrantCreateParams
        {
            ID = "ent_jt7jcvI79Xh8eehqgWdcm",
            CustomerID = "customer_id",
            SubscriptionID = "subscription_id",
        };

        GrantCreateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
