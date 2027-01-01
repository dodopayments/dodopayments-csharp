using System;
using System.Collections.Generic;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.CreditEntitlements.Balances;
using DodoPayments.Client.Models.Misc;

namespace DodoPayments.Client.Tests.Models.CreditEntitlements.Balances;

public class BalanceCreateLedgerEntryParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new BalanceCreateLedgerEntryParams
        {
            CreditEntitlementID = "cde_ztxm5XJsKxWucRWA3rjdM",
            CustomerID = "cus_TV52uJWWXt2yIoBBxpjaa",
            Amount = "amount",
            EntryType = LedgerEntryType.Credit,
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            IdempotencyKey = "idempotency_key",
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            Reason = "reason",
        };

        string expectedCreditEntitlementID = "cde_ztxm5XJsKxWucRWA3rjdM";
        string expectedCustomerID = "cus_TV52uJWWXt2yIoBBxpjaa";
        string expectedAmount = "amount";
        ApiEnum<string, LedgerEntryType> expectedEntryType = LedgerEntryType.Credit;
        DateTimeOffset expectedExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedIdempotencyKey = "idempotency_key";
        Dictionary<string, MetadataItem> expectedMetadata = new() { { "foo", "string" } };
        string expectedReason = "reason";

        Assert.Equal(expectedCreditEntitlementID, parameters.CreditEntitlementID);
        Assert.Equal(expectedCustomerID, parameters.CustomerID);
        Assert.Equal(expectedAmount, parameters.Amount);
        Assert.Equal(expectedEntryType, parameters.EntryType);
        Assert.Equal(expectedExpiresAt, parameters.ExpiresAt);
        Assert.Equal(expectedIdempotencyKey, parameters.IdempotencyKey);
        Assert.NotNull(parameters.Metadata);
        Assert.Equal(expectedMetadata.Count, parameters.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(parameters.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, parameters.Metadata[item.Key]);
        }
        Assert.Equal(expectedReason, parameters.Reason);
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new BalanceCreateLedgerEntryParams
        {
            CreditEntitlementID = "cde_ztxm5XJsKxWucRWA3rjdM",
            CustomerID = "cus_TV52uJWWXt2yIoBBxpjaa",
            Amount = "amount",
            EntryType = LedgerEntryType.Credit,
        };

        Assert.Null(parameters.ExpiresAt);
        Assert.False(parameters.RawBodyData.ContainsKey("expires_at"));
        Assert.Null(parameters.IdempotencyKey);
        Assert.False(parameters.RawBodyData.ContainsKey("idempotency_key"));
        Assert.Null(parameters.Metadata);
        Assert.False(parameters.RawBodyData.ContainsKey("metadata"));
        Assert.Null(parameters.Reason);
        Assert.False(parameters.RawBodyData.ContainsKey("reason"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new BalanceCreateLedgerEntryParams
        {
            CreditEntitlementID = "cde_ztxm5XJsKxWucRWA3rjdM",
            CustomerID = "cus_TV52uJWWXt2yIoBBxpjaa",
            Amount = "amount",
            EntryType = LedgerEntryType.Credit,

            ExpiresAt = null,
            IdempotencyKey = null,
            Metadata = null,
            Reason = null,
        };

        Assert.Null(parameters.ExpiresAt);
        Assert.True(parameters.RawBodyData.ContainsKey("expires_at"));
        Assert.Null(parameters.IdempotencyKey);
        Assert.True(parameters.RawBodyData.ContainsKey("idempotency_key"));
        Assert.Null(parameters.Metadata);
        Assert.True(parameters.RawBodyData.ContainsKey("metadata"));
        Assert.Null(parameters.Reason);
        Assert.True(parameters.RawBodyData.ContainsKey("reason"));
    }

    [Fact]
    public void Url_Works()
    {
        BalanceCreateLedgerEntryParams parameters = new()
        {
            CreditEntitlementID = "cde_ztxm5XJsKxWucRWA3rjdM",
            CustomerID = "cus_TV52uJWWXt2yIoBBxpjaa",
            Amount = "amount",
            EntryType = LedgerEntryType.Credit,
        };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://live.dodopayments.com/credit-entitlements/cde_ztxm5XJsKxWucRWA3rjdM/balances/cus_TV52uJWWXt2yIoBBxpjaa/ledger-entries"
                ),
                url
            )
        );
    }

    [Fact]
    public void Url_EscapesPathParams()
    {
        BalanceCreateLedgerEntryParams parameters = new()
        {
            CreditEntitlementID = "../a b?c",
            CustomerID = "../a b?c",
            Amount = "amount",
            EntryType = LedgerEntryType.Credit,
        };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://live.dodopayments.com/credit-entitlements/..%2Fa%20b%3Fc/balances/..%2Fa%20b%3Fc/ledger-entries"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new BalanceCreateLedgerEntryParams
        {
            CreditEntitlementID = "cde_ztxm5XJsKxWucRWA3rjdM",
            CustomerID = "cus_TV52uJWWXt2yIoBBxpjaa",
            Amount = "amount",
            EntryType = LedgerEntryType.Credit,
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            IdempotencyKey = "idempotency_key",
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            Reason = "reason",
        };

        BalanceCreateLedgerEntryParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
