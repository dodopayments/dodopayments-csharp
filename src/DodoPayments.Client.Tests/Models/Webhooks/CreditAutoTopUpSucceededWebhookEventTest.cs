using System;
using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.Misc;
using DodoPayments.Client.Models.Webhooks;

namespace DodoPayments.Client.Tests.Models.Webhooks;

public class CreditAutoTopUpSucceededWebhookEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CreditAutoTopUpSucceededWebhookEvent
        {
            BusinessID = "business_id",
            Data = new()
            {
                BrandID = "brand_id",
                CreditEntitlementID = "credit_entitlement_id",
                CreditEntitlementName = "credit_entitlement_name",
                CustomerID = "customer_id",
                SubscriptionID = "subscription_id",
                Amount = 0,
                Credits = "credits",
                Currency = Currency.Aed,
                FailureReason = "failure_reason",
                InvoiceID = "invoice_id",
                PaymentID = "payment_id",
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string expectedBusinessID = "business_id";
        CreditAutoTopUpSucceededWebhookEventData expectedData = new()
        {
            BrandID = "brand_id",
            CreditEntitlementID = "credit_entitlement_id",
            CreditEntitlementName = "credit_entitlement_name",
            CustomerID = "customer_id",
            SubscriptionID = "subscription_id",
            Amount = 0,
            Credits = "credits",
            Currency = Currency.Aed,
            FailureReason = "failure_reason",
            InvoiceID = "invoice_id",
            PaymentID = "payment_id",
        };
        DateTimeOffset expectedTimestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        JsonElement expectedType = JsonSerializer.SerializeToElement(
            "credit.auto_top_up.succeeded"
        );

        Assert.Equal(expectedBusinessID, model.BusinessID);
        Assert.Equal(expectedData, model.Data);
        Assert.Equal(expectedTimestamp, model.Timestamp);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CreditAutoTopUpSucceededWebhookEvent
        {
            BusinessID = "business_id",
            Data = new()
            {
                BrandID = "brand_id",
                CreditEntitlementID = "credit_entitlement_id",
                CreditEntitlementName = "credit_entitlement_name",
                CustomerID = "customer_id",
                SubscriptionID = "subscription_id",
                Amount = 0,
                Credits = "credits",
                Currency = Currency.Aed,
                FailureReason = "failure_reason",
                InvoiceID = "invoice_id",
                PaymentID = "payment_id",
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CreditAutoTopUpSucceededWebhookEvent>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CreditAutoTopUpSucceededWebhookEvent
        {
            BusinessID = "business_id",
            Data = new()
            {
                BrandID = "brand_id",
                CreditEntitlementID = "credit_entitlement_id",
                CreditEntitlementName = "credit_entitlement_name",
                CustomerID = "customer_id",
                SubscriptionID = "subscription_id",
                Amount = 0,
                Credits = "credits",
                Currency = Currency.Aed,
                FailureReason = "failure_reason",
                InvoiceID = "invoice_id",
                PaymentID = "payment_id",
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CreditAutoTopUpSucceededWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedBusinessID = "business_id";
        CreditAutoTopUpSucceededWebhookEventData expectedData = new()
        {
            BrandID = "brand_id",
            CreditEntitlementID = "credit_entitlement_id",
            CreditEntitlementName = "credit_entitlement_name",
            CustomerID = "customer_id",
            SubscriptionID = "subscription_id",
            Amount = 0,
            Credits = "credits",
            Currency = Currency.Aed,
            FailureReason = "failure_reason",
            InvoiceID = "invoice_id",
            PaymentID = "payment_id",
        };
        DateTimeOffset expectedTimestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        JsonElement expectedType = JsonSerializer.SerializeToElement(
            "credit.auto_top_up.succeeded"
        );

        Assert.Equal(expectedBusinessID, deserialized.BusinessID);
        Assert.Equal(expectedData, deserialized.Data);
        Assert.Equal(expectedTimestamp, deserialized.Timestamp);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new CreditAutoTopUpSucceededWebhookEvent
        {
            BusinessID = "business_id",
            Data = new()
            {
                BrandID = "brand_id",
                CreditEntitlementID = "credit_entitlement_id",
                CreditEntitlementName = "credit_entitlement_name",
                CustomerID = "customer_id",
                SubscriptionID = "subscription_id",
                Amount = 0,
                Credits = "credits",
                Currency = Currency.Aed,
                FailureReason = "failure_reason",
                InvoiceID = "invoice_id",
                PaymentID = "payment_id",
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CreditAutoTopUpSucceededWebhookEvent
        {
            BusinessID = "business_id",
            Data = new()
            {
                BrandID = "brand_id",
                CreditEntitlementID = "credit_entitlement_id",
                CreditEntitlementName = "credit_entitlement_name",
                CustomerID = "customer_id",
                SubscriptionID = "subscription_id",
                Amount = 0,
                Credits = "credits",
                Currency = Currency.Aed,
                FailureReason = "failure_reason",
                InvoiceID = "invoice_id",
                PaymentID = "payment_id",
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        CreditAutoTopUpSucceededWebhookEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CreditAutoTopUpSucceededWebhookEventDataTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CreditAutoTopUpSucceededWebhookEventData
        {
            BrandID = "brand_id",
            CreditEntitlementID = "credit_entitlement_id",
            CreditEntitlementName = "credit_entitlement_name",
            CustomerID = "customer_id",
            SubscriptionID = "subscription_id",
            Amount = 0,
            Credits = "credits",
            Currency = Currency.Aed,
            FailureReason = "failure_reason",
            InvoiceID = "invoice_id",
            PaymentID = "payment_id",
        };

        string expectedBrandID = "brand_id";
        string expectedCreditEntitlementID = "credit_entitlement_id";
        string expectedCreditEntitlementName = "credit_entitlement_name";
        string expectedCustomerID = "customer_id";
        string expectedSubscriptionID = "subscription_id";
        int expectedAmount = 0;
        string expectedCredits = "credits";
        ApiEnum<string, Currency> expectedCurrency = Currency.Aed;
        string expectedFailureReason = "failure_reason";
        string expectedInvoiceID = "invoice_id";
        string expectedPaymentID = "payment_id";

        Assert.Equal(expectedBrandID, model.BrandID);
        Assert.Equal(expectedCreditEntitlementID, model.CreditEntitlementID);
        Assert.Equal(expectedCreditEntitlementName, model.CreditEntitlementName);
        Assert.Equal(expectedCustomerID, model.CustomerID);
        Assert.Equal(expectedSubscriptionID, model.SubscriptionID);
        Assert.Equal(expectedAmount, model.Amount);
        Assert.Equal(expectedCredits, model.Credits);
        Assert.Equal(expectedCurrency, model.Currency);
        Assert.Equal(expectedFailureReason, model.FailureReason);
        Assert.Equal(expectedInvoiceID, model.InvoiceID);
        Assert.Equal(expectedPaymentID, model.PaymentID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CreditAutoTopUpSucceededWebhookEventData
        {
            BrandID = "brand_id",
            CreditEntitlementID = "credit_entitlement_id",
            CreditEntitlementName = "credit_entitlement_name",
            CustomerID = "customer_id",
            SubscriptionID = "subscription_id",
            Amount = 0,
            Credits = "credits",
            Currency = Currency.Aed,
            FailureReason = "failure_reason",
            InvoiceID = "invoice_id",
            PaymentID = "payment_id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CreditAutoTopUpSucceededWebhookEventData>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CreditAutoTopUpSucceededWebhookEventData
        {
            BrandID = "brand_id",
            CreditEntitlementID = "credit_entitlement_id",
            CreditEntitlementName = "credit_entitlement_name",
            CustomerID = "customer_id",
            SubscriptionID = "subscription_id",
            Amount = 0,
            Credits = "credits",
            Currency = Currency.Aed,
            FailureReason = "failure_reason",
            InvoiceID = "invoice_id",
            PaymentID = "payment_id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CreditAutoTopUpSucceededWebhookEventData>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedBrandID = "brand_id";
        string expectedCreditEntitlementID = "credit_entitlement_id";
        string expectedCreditEntitlementName = "credit_entitlement_name";
        string expectedCustomerID = "customer_id";
        string expectedSubscriptionID = "subscription_id";
        int expectedAmount = 0;
        string expectedCredits = "credits";
        ApiEnum<string, Currency> expectedCurrency = Currency.Aed;
        string expectedFailureReason = "failure_reason";
        string expectedInvoiceID = "invoice_id";
        string expectedPaymentID = "payment_id";

        Assert.Equal(expectedBrandID, deserialized.BrandID);
        Assert.Equal(expectedCreditEntitlementID, deserialized.CreditEntitlementID);
        Assert.Equal(expectedCreditEntitlementName, deserialized.CreditEntitlementName);
        Assert.Equal(expectedCustomerID, deserialized.CustomerID);
        Assert.Equal(expectedSubscriptionID, deserialized.SubscriptionID);
        Assert.Equal(expectedAmount, deserialized.Amount);
        Assert.Equal(expectedCredits, deserialized.Credits);
        Assert.Equal(expectedCurrency, deserialized.Currency);
        Assert.Equal(expectedFailureReason, deserialized.FailureReason);
        Assert.Equal(expectedInvoiceID, deserialized.InvoiceID);
        Assert.Equal(expectedPaymentID, deserialized.PaymentID);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new CreditAutoTopUpSucceededWebhookEventData
        {
            BrandID = "brand_id",
            CreditEntitlementID = "credit_entitlement_id",
            CreditEntitlementName = "credit_entitlement_name",
            CustomerID = "customer_id",
            SubscriptionID = "subscription_id",
            Amount = 0,
            Credits = "credits",
            Currency = Currency.Aed,
            FailureReason = "failure_reason",
            InvoiceID = "invoice_id",
            PaymentID = "payment_id",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new CreditAutoTopUpSucceededWebhookEventData
        {
            BrandID = "brand_id",
            CreditEntitlementID = "credit_entitlement_id",
            CreditEntitlementName = "credit_entitlement_name",
            CustomerID = "customer_id",
            SubscriptionID = "subscription_id",
        };

        Assert.Null(model.Amount);
        Assert.False(model.RawData.ContainsKey("amount"));
        Assert.Null(model.Credits);
        Assert.False(model.RawData.ContainsKey("credits"));
        Assert.Null(model.Currency);
        Assert.False(model.RawData.ContainsKey("currency"));
        Assert.Null(model.FailureReason);
        Assert.False(model.RawData.ContainsKey("failure_reason"));
        Assert.Null(model.InvoiceID);
        Assert.False(model.RawData.ContainsKey("invoice_id"));
        Assert.Null(model.PaymentID);
        Assert.False(model.RawData.ContainsKey("payment_id"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new CreditAutoTopUpSucceededWebhookEventData
        {
            BrandID = "brand_id",
            CreditEntitlementID = "credit_entitlement_id",
            CreditEntitlementName = "credit_entitlement_name",
            CustomerID = "customer_id",
            SubscriptionID = "subscription_id",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new CreditAutoTopUpSucceededWebhookEventData
        {
            BrandID = "brand_id",
            CreditEntitlementID = "credit_entitlement_id",
            CreditEntitlementName = "credit_entitlement_name",
            CustomerID = "customer_id",
            SubscriptionID = "subscription_id",

            Amount = null,
            Credits = null,
            Currency = null,
            FailureReason = null,
            InvoiceID = null,
            PaymentID = null,
        };

        Assert.Null(model.Amount);
        Assert.True(model.RawData.ContainsKey("amount"));
        Assert.Null(model.Credits);
        Assert.True(model.RawData.ContainsKey("credits"));
        Assert.Null(model.Currency);
        Assert.True(model.RawData.ContainsKey("currency"));
        Assert.Null(model.FailureReason);
        Assert.True(model.RawData.ContainsKey("failure_reason"));
        Assert.Null(model.InvoiceID);
        Assert.True(model.RawData.ContainsKey("invoice_id"));
        Assert.Null(model.PaymentID);
        Assert.True(model.RawData.ContainsKey("payment_id"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new CreditAutoTopUpSucceededWebhookEventData
        {
            BrandID = "brand_id",
            CreditEntitlementID = "credit_entitlement_id",
            CreditEntitlementName = "credit_entitlement_name",
            CustomerID = "customer_id",
            SubscriptionID = "subscription_id",

            Amount = null,
            Credits = null,
            Currency = null,
            FailureReason = null,
            InvoiceID = null,
            PaymentID = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CreditAutoTopUpSucceededWebhookEventData
        {
            BrandID = "brand_id",
            CreditEntitlementID = "credit_entitlement_id",
            CreditEntitlementName = "credit_entitlement_name",
            CustomerID = "customer_id",
            SubscriptionID = "subscription_id",
            Amount = 0,
            Credits = "credits",
            Currency = Currency.Aed,
            FailureReason = "failure_reason",
            InvoiceID = "invoice_id",
            PaymentID = "payment_id",
        };

        CreditAutoTopUpSucceededWebhookEventData copied = new(model);

        Assert.Equal(model, copied);
    }
}
