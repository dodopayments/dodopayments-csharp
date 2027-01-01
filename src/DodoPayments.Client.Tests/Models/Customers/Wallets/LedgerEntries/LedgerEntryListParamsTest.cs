using System;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.Customers.Wallets.LedgerEntries;
using DodoPayments.Client.Models.Misc;

namespace DodoPayments.Client.Tests.Models.Customers.Wallets.LedgerEntries;

public class LedgerEntryListParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new LedgerEntryListParams
        {
            CustomerID = "cus_TV52uJWWXt2yIoBBxpjaa",
            Currency = Currency.Aed,
            PageNumber = 0,
            PageSize = 0,
        };

        string expectedCustomerID = "cus_TV52uJWWXt2yIoBBxpjaa";
        ApiEnum<string, Currency> expectedCurrency = Currency.Aed;
        int expectedPageNumber = 0;
        int expectedPageSize = 0;

        Assert.Equal(expectedCustomerID, parameters.CustomerID);
        Assert.Equal(expectedCurrency, parameters.Currency);
        Assert.Equal(expectedPageNumber, parameters.PageNumber);
        Assert.Equal(expectedPageSize, parameters.PageSize);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new LedgerEntryListParams { CustomerID = "cus_TV52uJWWXt2yIoBBxpjaa" };

        Assert.Null(parameters.Currency);
        Assert.False(parameters.RawQueryData.ContainsKey("currency"));
        Assert.Null(parameters.PageNumber);
        Assert.False(parameters.RawQueryData.ContainsKey("page_number"));
        Assert.Null(parameters.PageSize);
        Assert.False(parameters.RawQueryData.ContainsKey("page_size"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new LedgerEntryListParams
        {
            CustomerID = "cus_TV52uJWWXt2yIoBBxpjaa",

            // Null should be interpreted as omitted for these properties
            Currency = null,
            PageNumber = null,
            PageSize = null,
        };

        Assert.Null(parameters.Currency);
        Assert.False(parameters.RawQueryData.ContainsKey("currency"));
        Assert.Null(parameters.PageNumber);
        Assert.False(parameters.RawQueryData.ContainsKey("page_number"));
        Assert.Null(parameters.PageSize);
        Assert.False(parameters.RawQueryData.ContainsKey("page_size"));
    }

    [Fact]
    public void Url_Works()
    {
        LedgerEntryListParams parameters = new()
        {
            CustomerID = "cus_TV52uJWWXt2yIoBBxpjaa",
            Currency = Currency.Aed,
            PageNumber = 0,
            PageSize = 0,
        };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://live.dodopayments.com/customers/cus_TV52uJWWXt2yIoBBxpjaa/wallets/ledger-entries?currency=AED&page_number=0&page_size=0"
                ),
                url
            )
        );
    }

    [Fact]
    public void Url_EscapesPathParams()
    {
        LedgerEntryListParams parameters = new()
        {
            CustomerID = "../a b?c",
            Currency = Currency.Aed,
            PageNumber = 0,
            PageSize = 0,
        };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://live.dodopayments.com/customers/..%2Fa%20b%3Fc/wallets/ledger-entries?currency=AED&page_number=0&page_size=0"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new LedgerEntryListParams
        {
            CustomerID = "cus_TV52uJWWXt2yIoBBxpjaa",
            Currency = Currency.Aed,
            PageNumber = 0,
            PageSize = 0,
        };

        LedgerEntryListParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
