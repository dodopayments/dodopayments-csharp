using System;
using System.Collections.Generic;
using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;
using DodoPayments.Client.Models.Disputes;
using DodoPayments.Client.Models.Misc;
using Payments = DodoPayments.Client.Models.Payments;

namespace DodoPayments.Client.Tests.Models.Payments;

public class PaymentListResponseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Payments::PaymentListResponse
        {
            BillingCountry = CountryCode.Af,
            BrandID = "brand_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = Currency.Aed,
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            DigitalProductsDelivered = true,
            HasLicenseKey = true,
            IncludesUsage = true,
            IsMultiSubscription = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PaymentID = "payment_id",
            PaymentProvider = Payments::PaymentListResponsePaymentProvider.Stripe,
            RetryAttempt = 0,
            ServicePeriods =
            [
                new()
                {
                    EndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    ProrationFactor = "1",
                    StartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    SubscriptionID = "subscription_id",
                },
            ],
            SubscriptionIds = ["string"],
            TotalAmount = 0,
            CardExpMonth = "card_exp_month",
            CardExpYear = "card_exp_year",
            CardLastFour = "card_last_four",
            CardNetwork = "card_network",
            CardType = "card_type",
            ChargeType = Payments::ChargeType.New,
            CheckoutSessionID = "checkout_session_id",
            DisputeStatus = DisputeDisputeStatus.DisputeOpened,
            InvoiceID = "invoice_id",
            InvoiceUrl = "invoice_url",
            PaymentMethod = "payment_method",
            PaymentMethodType = "payment_method_type",
            RefundStatus = Payments::PaymentRefundStatus.Partial,
            Status = Payments::IntentStatus.Succeeded,
            SubscriptionID = "subscription_id",
            ThreeDSFlow = Payments::ThreeDSFlow.Challenge,
            ThreeDSStatus = Payments::ThreeDSStatus.Authenticated,
            ThreeDSVersion = "three_ds_version",
            UpsellJourneyID = "upsell_journey_id",
        };

        ApiEnum<string, CountryCode> expectedBillingCountry = CountryCode.Af;
        string expectedBrandID = "brand_id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, Currency> expectedCurrency = Currency.Aed;
        Payments::CustomerLimitedDetails expectedCustomer = new()
        {
            CustomerID = "customer_id",
            Email = "email",
            Name = "name",
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PhoneNumber = "phone_number",
        };
        bool expectedDigitalProductsDelivered = true;
        bool expectedHasLicenseKey = true;
        bool expectedIncludesUsage = true;
        bool expectedIsMultiSubscription = true;
        Dictionary<string, MetadataItem> expectedMetadata = new() { { "foo", "string" } };
        string expectedPaymentID = "payment_id";
        ApiEnum<string, Payments::PaymentListResponsePaymentProvider> expectedPaymentProvider =
            Payments::PaymentListResponsePaymentProvider.Stripe;
        int expectedRetryAttempt = 0;
        List<Payments::SubscriptionServicePeriod> expectedServicePeriods =
        [
            new()
            {
                EndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ProrationFactor = "1",
                StartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SubscriptionID = "subscription_id",
            },
        ];
        List<string> expectedSubscriptionIds = ["string"];
        int expectedTotalAmount = 0;
        string expectedCardExpMonth = "card_exp_month";
        string expectedCardExpYear = "card_exp_year";
        string expectedCardLastFour = "card_last_four";
        string expectedCardNetwork = "card_network";
        string expectedCardType = "card_type";
        ApiEnum<string, Payments::ChargeType> expectedChargeType = Payments::ChargeType.New;
        string expectedCheckoutSessionID = "checkout_session_id";
        ApiEnum<string, DisputeDisputeStatus> expectedDisputeStatus =
            DisputeDisputeStatus.DisputeOpened;
        string expectedInvoiceID = "invoice_id";
        string expectedInvoiceUrl = "invoice_url";
        string expectedPaymentMethod = "payment_method";
        string expectedPaymentMethodType = "payment_method_type";
        ApiEnum<string, Payments::PaymentRefundStatus> expectedRefundStatus =
            Payments::PaymentRefundStatus.Partial;
        ApiEnum<string, Payments::IntentStatus> expectedStatus = Payments::IntentStatus.Succeeded;
        string expectedSubscriptionID = "subscription_id";
        ApiEnum<string, Payments::ThreeDSFlow> expectedThreeDSFlow =
            Payments::ThreeDSFlow.Challenge;
        ApiEnum<string, Payments::ThreeDSStatus> expectedThreeDSStatus =
            Payments::ThreeDSStatus.Authenticated;
        string expectedThreeDSVersion = "three_ds_version";
        string expectedUpsellJourneyID = "upsell_journey_id";

        Assert.Equal(expectedBillingCountry, model.BillingCountry);
        Assert.Equal(expectedBrandID, model.BrandID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedCurrency, model.Currency);
        Assert.Equal(expectedCustomer, model.Customer);
        Assert.Equal(expectedDigitalProductsDelivered, model.DigitalProductsDelivered);
        Assert.Equal(expectedHasLicenseKey, model.HasLicenseKey);
        Assert.Equal(expectedIncludesUsage, model.IncludesUsage);
        Assert.Equal(expectedIsMultiSubscription, model.IsMultiSubscription);
        Assert.Equal(expectedMetadata.Count, model.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(model.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.Metadata[item.Key]);
        }
        Assert.Equal(expectedPaymentID, model.PaymentID);
        Assert.Equal(expectedPaymentProvider, model.PaymentProvider);
        Assert.Equal(expectedRetryAttempt, model.RetryAttempt);
        Assert.Equal(expectedServicePeriods.Count, model.ServicePeriods.Count);
        for (int i = 0; i < expectedServicePeriods.Count; i++)
        {
            Assert.Equal(expectedServicePeriods[i], model.ServicePeriods[i]);
        }
        Assert.Equal(expectedSubscriptionIds.Count, model.SubscriptionIds.Count);
        for (int i = 0; i < expectedSubscriptionIds.Count; i++)
        {
            Assert.Equal(expectedSubscriptionIds[i], model.SubscriptionIds[i]);
        }
        Assert.Equal(expectedTotalAmount, model.TotalAmount);
        Assert.Equal(expectedCardExpMonth, model.CardExpMonth);
        Assert.Equal(expectedCardExpYear, model.CardExpYear);
        Assert.Equal(expectedCardLastFour, model.CardLastFour);
        Assert.Equal(expectedCardNetwork, model.CardNetwork);
        Assert.Equal(expectedCardType, model.CardType);
        Assert.Equal(expectedChargeType, model.ChargeType);
        Assert.Equal(expectedCheckoutSessionID, model.CheckoutSessionID);
        Assert.Equal(expectedDisputeStatus, model.DisputeStatus);
        Assert.Equal(expectedInvoiceID, model.InvoiceID);
        Assert.Equal(expectedInvoiceUrl, model.InvoiceUrl);
        Assert.Equal(expectedPaymentMethod, model.PaymentMethod);
        Assert.Equal(expectedPaymentMethodType, model.PaymentMethodType);
        Assert.Equal(expectedRefundStatus, model.RefundStatus);
        Assert.Equal(expectedStatus, model.Status);
        Assert.Equal(expectedSubscriptionID, model.SubscriptionID);
        Assert.Equal(expectedThreeDSFlow, model.ThreeDSFlow);
        Assert.Equal(expectedThreeDSStatus, model.ThreeDSStatus);
        Assert.Equal(expectedThreeDSVersion, model.ThreeDSVersion);
        Assert.Equal(expectedUpsellJourneyID, model.UpsellJourneyID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Payments::PaymentListResponse
        {
            BillingCountry = CountryCode.Af,
            BrandID = "brand_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = Currency.Aed,
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            DigitalProductsDelivered = true,
            HasLicenseKey = true,
            IncludesUsage = true,
            IsMultiSubscription = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PaymentID = "payment_id",
            PaymentProvider = Payments::PaymentListResponsePaymentProvider.Stripe,
            RetryAttempt = 0,
            ServicePeriods =
            [
                new()
                {
                    EndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    ProrationFactor = "1",
                    StartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    SubscriptionID = "subscription_id",
                },
            ],
            SubscriptionIds = ["string"],
            TotalAmount = 0,
            CardExpMonth = "card_exp_month",
            CardExpYear = "card_exp_year",
            CardLastFour = "card_last_four",
            CardNetwork = "card_network",
            CardType = "card_type",
            ChargeType = Payments::ChargeType.New,
            CheckoutSessionID = "checkout_session_id",
            DisputeStatus = DisputeDisputeStatus.DisputeOpened,
            InvoiceID = "invoice_id",
            InvoiceUrl = "invoice_url",
            PaymentMethod = "payment_method",
            PaymentMethodType = "payment_method_type",
            RefundStatus = Payments::PaymentRefundStatus.Partial,
            Status = Payments::IntentStatus.Succeeded,
            SubscriptionID = "subscription_id",
            ThreeDSFlow = Payments::ThreeDSFlow.Challenge,
            ThreeDSStatus = Payments::ThreeDSStatus.Authenticated,
            ThreeDSVersion = "three_ds_version",
            UpsellJourneyID = "upsell_journey_id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Payments::PaymentListResponse>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Payments::PaymentListResponse
        {
            BillingCountry = CountryCode.Af,
            BrandID = "brand_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = Currency.Aed,
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            DigitalProductsDelivered = true,
            HasLicenseKey = true,
            IncludesUsage = true,
            IsMultiSubscription = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PaymentID = "payment_id",
            PaymentProvider = Payments::PaymentListResponsePaymentProvider.Stripe,
            RetryAttempt = 0,
            ServicePeriods =
            [
                new()
                {
                    EndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    ProrationFactor = "1",
                    StartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    SubscriptionID = "subscription_id",
                },
            ],
            SubscriptionIds = ["string"],
            TotalAmount = 0,
            CardExpMonth = "card_exp_month",
            CardExpYear = "card_exp_year",
            CardLastFour = "card_last_four",
            CardNetwork = "card_network",
            CardType = "card_type",
            ChargeType = Payments::ChargeType.New,
            CheckoutSessionID = "checkout_session_id",
            DisputeStatus = DisputeDisputeStatus.DisputeOpened,
            InvoiceID = "invoice_id",
            InvoiceUrl = "invoice_url",
            PaymentMethod = "payment_method",
            PaymentMethodType = "payment_method_type",
            RefundStatus = Payments::PaymentRefundStatus.Partial,
            Status = Payments::IntentStatus.Succeeded,
            SubscriptionID = "subscription_id",
            ThreeDSFlow = Payments::ThreeDSFlow.Challenge,
            ThreeDSStatus = Payments::ThreeDSStatus.Authenticated,
            ThreeDSVersion = "three_ds_version",
            UpsellJourneyID = "upsell_journey_id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Payments::PaymentListResponse>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        ApiEnum<string, CountryCode> expectedBillingCountry = CountryCode.Af;
        string expectedBrandID = "brand_id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, Currency> expectedCurrency = Currency.Aed;
        Payments::CustomerLimitedDetails expectedCustomer = new()
        {
            CustomerID = "customer_id",
            Email = "email",
            Name = "name",
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PhoneNumber = "phone_number",
        };
        bool expectedDigitalProductsDelivered = true;
        bool expectedHasLicenseKey = true;
        bool expectedIncludesUsage = true;
        bool expectedIsMultiSubscription = true;
        Dictionary<string, MetadataItem> expectedMetadata = new() { { "foo", "string" } };
        string expectedPaymentID = "payment_id";
        ApiEnum<string, Payments::PaymentListResponsePaymentProvider> expectedPaymentProvider =
            Payments::PaymentListResponsePaymentProvider.Stripe;
        int expectedRetryAttempt = 0;
        List<Payments::SubscriptionServicePeriod> expectedServicePeriods =
        [
            new()
            {
                EndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ProrationFactor = "1",
                StartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SubscriptionID = "subscription_id",
            },
        ];
        List<string> expectedSubscriptionIds = ["string"];
        int expectedTotalAmount = 0;
        string expectedCardExpMonth = "card_exp_month";
        string expectedCardExpYear = "card_exp_year";
        string expectedCardLastFour = "card_last_four";
        string expectedCardNetwork = "card_network";
        string expectedCardType = "card_type";
        ApiEnum<string, Payments::ChargeType> expectedChargeType = Payments::ChargeType.New;
        string expectedCheckoutSessionID = "checkout_session_id";
        ApiEnum<string, DisputeDisputeStatus> expectedDisputeStatus =
            DisputeDisputeStatus.DisputeOpened;
        string expectedInvoiceID = "invoice_id";
        string expectedInvoiceUrl = "invoice_url";
        string expectedPaymentMethod = "payment_method";
        string expectedPaymentMethodType = "payment_method_type";
        ApiEnum<string, Payments::PaymentRefundStatus> expectedRefundStatus =
            Payments::PaymentRefundStatus.Partial;
        ApiEnum<string, Payments::IntentStatus> expectedStatus = Payments::IntentStatus.Succeeded;
        string expectedSubscriptionID = "subscription_id";
        ApiEnum<string, Payments::ThreeDSFlow> expectedThreeDSFlow =
            Payments::ThreeDSFlow.Challenge;
        ApiEnum<string, Payments::ThreeDSStatus> expectedThreeDSStatus =
            Payments::ThreeDSStatus.Authenticated;
        string expectedThreeDSVersion = "three_ds_version";
        string expectedUpsellJourneyID = "upsell_journey_id";

        Assert.Equal(expectedBillingCountry, deserialized.BillingCountry);
        Assert.Equal(expectedBrandID, deserialized.BrandID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedCurrency, deserialized.Currency);
        Assert.Equal(expectedCustomer, deserialized.Customer);
        Assert.Equal(expectedDigitalProductsDelivered, deserialized.DigitalProductsDelivered);
        Assert.Equal(expectedHasLicenseKey, deserialized.HasLicenseKey);
        Assert.Equal(expectedIncludesUsage, deserialized.IncludesUsage);
        Assert.Equal(expectedIsMultiSubscription, deserialized.IsMultiSubscription);
        Assert.Equal(expectedMetadata.Count, deserialized.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(deserialized.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.Metadata[item.Key]);
        }
        Assert.Equal(expectedPaymentID, deserialized.PaymentID);
        Assert.Equal(expectedPaymentProvider, deserialized.PaymentProvider);
        Assert.Equal(expectedRetryAttempt, deserialized.RetryAttempt);
        Assert.Equal(expectedServicePeriods.Count, deserialized.ServicePeriods.Count);
        for (int i = 0; i < expectedServicePeriods.Count; i++)
        {
            Assert.Equal(expectedServicePeriods[i], deserialized.ServicePeriods[i]);
        }
        Assert.Equal(expectedSubscriptionIds.Count, deserialized.SubscriptionIds.Count);
        for (int i = 0; i < expectedSubscriptionIds.Count; i++)
        {
            Assert.Equal(expectedSubscriptionIds[i], deserialized.SubscriptionIds[i]);
        }
        Assert.Equal(expectedTotalAmount, deserialized.TotalAmount);
        Assert.Equal(expectedCardExpMonth, deserialized.CardExpMonth);
        Assert.Equal(expectedCardExpYear, deserialized.CardExpYear);
        Assert.Equal(expectedCardLastFour, deserialized.CardLastFour);
        Assert.Equal(expectedCardNetwork, deserialized.CardNetwork);
        Assert.Equal(expectedCardType, deserialized.CardType);
        Assert.Equal(expectedChargeType, deserialized.ChargeType);
        Assert.Equal(expectedCheckoutSessionID, deserialized.CheckoutSessionID);
        Assert.Equal(expectedDisputeStatus, deserialized.DisputeStatus);
        Assert.Equal(expectedInvoiceID, deserialized.InvoiceID);
        Assert.Equal(expectedInvoiceUrl, deserialized.InvoiceUrl);
        Assert.Equal(expectedPaymentMethod, deserialized.PaymentMethod);
        Assert.Equal(expectedPaymentMethodType, deserialized.PaymentMethodType);
        Assert.Equal(expectedRefundStatus, deserialized.RefundStatus);
        Assert.Equal(expectedStatus, deserialized.Status);
        Assert.Equal(expectedSubscriptionID, deserialized.SubscriptionID);
        Assert.Equal(expectedThreeDSFlow, deserialized.ThreeDSFlow);
        Assert.Equal(expectedThreeDSStatus, deserialized.ThreeDSStatus);
        Assert.Equal(expectedThreeDSVersion, deserialized.ThreeDSVersion);
        Assert.Equal(expectedUpsellJourneyID, deserialized.UpsellJourneyID);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Payments::PaymentListResponse
        {
            BillingCountry = CountryCode.Af,
            BrandID = "brand_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = Currency.Aed,
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            DigitalProductsDelivered = true,
            HasLicenseKey = true,
            IncludesUsage = true,
            IsMultiSubscription = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PaymentID = "payment_id",
            PaymentProvider = Payments::PaymentListResponsePaymentProvider.Stripe,
            RetryAttempt = 0,
            ServicePeriods =
            [
                new()
                {
                    EndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    ProrationFactor = "1",
                    StartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    SubscriptionID = "subscription_id",
                },
            ],
            SubscriptionIds = ["string"],
            TotalAmount = 0,
            CardExpMonth = "card_exp_month",
            CardExpYear = "card_exp_year",
            CardLastFour = "card_last_four",
            CardNetwork = "card_network",
            CardType = "card_type",
            ChargeType = Payments::ChargeType.New,
            CheckoutSessionID = "checkout_session_id",
            DisputeStatus = DisputeDisputeStatus.DisputeOpened,
            InvoiceID = "invoice_id",
            InvoiceUrl = "invoice_url",
            PaymentMethod = "payment_method",
            PaymentMethodType = "payment_method_type",
            RefundStatus = Payments::PaymentRefundStatus.Partial,
            Status = Payments::IntentStatus.Succeeded,
            SubscriptionID = "subscription_id",
            ThreeDSFlow = Payments::ThreeDSFlow.Challenge,
            ThreeDSStatus = Payments::ThreeDSStatus.Authenticated,
            ThreeDSVersion = "three_ds_version",
            UpsellJourneyID = "upsell_journey_id",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Payments::PaymentListResponse
        {
            BillingCountry = CountryCode.Af,
            BrandID = "brand_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = Currency.Aed,
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            DigitalProductsDelivered = true,
            HasLicenseKey = true,
            IncludesUsage = true,
            IsMultiSubscription = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PaymentID = "payment_id",
            PaymentProvider = Payments::PaymentListResponsePaymentProvider.Stripe,
            RetryAttempt = 0,
            ServicePeriods =
            [
                new()
                {
                    EndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    ProrationFactor = "1",
                    StartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    SubscriptionID = "subscription_id",
                },
            ],
            SubscriptionIds = ["string"],
            TotalAmount = 0,
        };

        Assert.Null(model.CardExpMonth);
        Assert.False(model.RawData.ContainsKey("card_exp_month"));
        Assert.Null(model.CardExpYear);
        Assert.False(model.RawData.ContainsKey("card_exp_year"));
        Assert.Null(model.CardLastFour);
        Assert.False(model.RawData.ContainsKey("card_last_four"));
        Assert.Null(model.CardNetwork);
        Assert.False(model.RawData.ContainsKey("card_network"));
        Assert.Null(model.CardType);
        Assert.False(model.RawData.ContainsKey("card_type"));
        Assert.Null(model.ChargeType);
        Assert.False(model.RawData.ContainsKey("charge_type"));
        Assert.Null(model.CheckoutSessionID);
        Assert.False(model.RawData.ContainsKey("checkout_session_id"));
        Assert.Null(model.DisputeStatus);
        Assert.False(model.RawData.ContainsKey("dispute_status"));
        Assert.Null(model.InvoiceID);
        Assert.False(model.RawData.ContainsKey("invoice_id"));
        Assert.Null(model.InvoiceUrl);
        Assert.False(model.RawData.ContainsKey("invoice_url"));
        Assert.Null(model.PaymentMethod);
        Assert.False(model.RawData.ContainsKey("payment_method"));
        Assert.Null(model.PaymentMethodType);
        Assert.False(model.RawData.ContainsKey("payment_method_type"));
        Assert.Null(model.RefundStatus);
        Assert.False(model.RawData.ContainsKey("refund_status"));
        Assert.Null(model.Status);
        Assert.False(model.RawData.ContainsKey("status"));
        Assert.Null(model.SubscriptionID);
        Assert.False(model.RawData.ContainsKey("subscription_id"));
        Assert.Null(model.ThreeDSFlow);
        Assert.False(model.RawData.ContainsKey("three_ds_flow"));
        Assert.Null(model.ThreeDSStatus);
        Assert.False(model.RawData.ContainsKey("three_ds_status"));
        Assert.Null(model.ThreeDSVersion);
        Assert.False(model.RawData.ContainsKey("three_ds_version"));
        Assert.Null(model.UpsellJourneyID);
        Assert.False(model.RawData.ContainsKey("upsell_journey_id"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Payments::PaymentListResponse
        {
            BillingCountry = CountryCode.Af,
            BrandID = "brand_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = Currency.Aed,
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            DigitalProductsDelivered = true,
            HasLicenseKey = true,
            IncludesUsage = true,
            IsMultiSubscription = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PaymentID = "payment_id",
            PaymentProvider = Payments::PaymentListResponsePaymentProvider.Stripe,
            RetryAttempt = 0,
            ServicePeriods =
            [
                new()
                {
                    EndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    ProrationFactor = "1",
                    StartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    SubscriptionID = "subscription_id",
                },
            ],
            SubscriptionIds = ["string"],
            TotalAmount = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Payments::PaymentListResponse
        {
            BillingCountry = CountryCode.Af,
            BrandID = "brand_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = Currency.Aed,
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            DigitalProductsDelivered = true,
            HasLicenseKey = true,
            IncludesUsage = true,
            IsMultiSubscription = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PaymentID = "payment_id",
            PaymentProvider = Payments::PaymentListResponsePaymentProvider.Stripe,
            RetryAttempt = 0,
            ServicePeriods =
            [
                new()
                {
                    EndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    ProrationFactor = "1",
                    StartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    SubscriptionID = "subscription_id",
                },
            ],
            SubscriptionIds = ["string"],
            TotalAmount = 0,

            CardExpMonth = null,
            CardExpYear = null,
            CardLastFour = null,
            CardNetwork = null,
            CardType = null,
            ChargeType = null,
            CheckoutSessionID = null,
            DisputeStatus = null,
            InvoiceID = null,
            InvoiceUrl = null,
            PaymentMethod = null,
            PaymentMethodType = null,
            RefundStatus = null,
            Status = null,
            SubscriptionID = null,
            ThreeDSFlow = null,
            ThreeDSStatus = null,
            ThreeDSVersion = null,
            UpsellJourneyID = null,
        };

        Assert.Null(model.CardExpMonth);
        Assert.True(model.RawData.ContainsKey("card_exp_month"));
        Assert.Null(model.CardExpYear);
        Assert.True(model.RawData.ContainsKey("card_exp_year"));
        Assert.Null(model.CardLastFour);
        Assert.True(model.RawData.ContainsKey("card_last_four"));
        Assert.Null(model.CardNetwork);
        Assert.True(model.RawData.ContainsKey("card_network"));
        Assert.Null(model.CardType);
        Assert.True(model.RawData.ContainsKey("card_type"));
        Assert.Null(model.ChargeType);
        Assert.True(model.RawData.ContainsKey("charge_type"));
        Assert.Null(model.CheckoutSessionID);
        Assert.True(model.RawData.ContainsKey("checkout_session_id"));
        Assert.Null(model.DisputeStatus);
        Assert.True(model.RawData.ContainsKey("dispute_status"));
        Assert.Null(model.InvoiceID);
        Assert.True(model.RawData.ContainsKey("invoice_id"));
        Assert.Null(model.InvoiceUrl);
        Assert.True(model.RawData.ContainsKey("invoice_url"));
        Assert.Null(model.PaymentMethod);
        Assert.True(model.RawData.ContainsKey("payment_method"));
        Assert.Null(model.PaymentMethodType);
        Assert.True(model.RawData.ContainsKey("payment_method_type"));
        Assert.Null(model.RefundStatus);
        Assert.True(model.RawData.ContainsKey("refund_status"));
        Assert.Null(model.Status);
        Assert.True(model.RawData.ContainsKey("status"));
        Assert.Null(model.SubscriptionID);
        Assert.True(model.RawData.ContainsKey("subscription_id"));
        Assert.Null(model.ThreeDSFlow);
        Assert.True(model.RawData.ContainsKey("three_ds_flow"));
        Assert.Null(model.ThreeDSStatus);
        Assert.True(model.RawData.ContainsKey("three_ds_status"));
        Assert.Null(model.ThreeDSVersion);
        Assert.True(model.RawData.ContainsKey("three_ds_version"));
        Assert.Null(model.UpsellJourneyID);
        Assert.True(model.RawData.ContainsKey("upsell_journey_id"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Payments::PaymentListResponse
        {
            BillingCountry = CountryCode.Af,
            BrandID = "brand_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = Currency.Aed,
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            DigitalProductsDelivered = true,
            HasLicenseKey = true,
            IncludesUsage = true,
            IsMultiSubscription = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PaymentID = "payment_id",
            PaymentProvider = Payments::PaymentListResponsePaymentProvider.Stripe,
            RetryAttempt = 0,
            ServicePeriods =
            [
                new()
                {
                    EndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    ProrationFactor = "1",
                    StartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    SubscriptionID = "subscription_id",
                },
            ],
            SubscriptionIds = ["string"],
            TotalAmount = 0,

            CardExpMonth = null,
            CardExpYear = null,
            CardLastFour = null,
            CardNetwork = null,
            CardType = null,
            ChargeType = null,
            CheckoutSessionID = null,
            DisputeStatus = null,
            InvoiceID = null,
            InvoiceUrl = null,
            PaymentMethod = null,
            PaymentMethodType = null,
            RefundStatus = null,
            Status = null,
            SubscriptionID = null,
            ThreeDSFlow = null,
            ThreeDSStatus = null,
            ThreeDSVersion = null,
            UpsellJourneyID = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Payments::PaymentListResponse
        {
            BillingCountry = CountryCode.Af,
            BrandID = "brand_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = Currency.Aed,
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            DigitalProductsDelivered = true,
            HasLicenseKey = true,
            IncludesUsage = true,
            IsMultiSubscription = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PaymentID = "payment_id",
            PaymentProvider = Payments::PaymentListResponsePaymentProvider.Stripe,
            RetryAttempt = 0,
            ServicePeriods =
            [
                new()
                {
                    EndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    ProrationFactor = "1",
                    StartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    SubscriptionID = "subscription_id",
                },
            ],
            SubscriptionIds = ["string"],
            TotalAmount = 0,
            CardExpMonth = "card_exp_month",
            CardExpYear = "card_exp_year",
            CardLastFour = "card_last_four",
            CardNetwork = "card_network",
            CardType = "card_type",
            ChargeType = Payments::ChargeType.New,
            CheckoutSessionID = "checkout_session_id",
            DisputeStatus = DisputeDisputeStatus.DisputeOpened,
            InvoiceID = "invoice_id",
            InvoiceUrl = "invoice_url",
            PaymentMethod = "payment_method",
            PaymentMethodType = "payment_method_type",
            RefundStatus = Payments::PaymentRefundStatus.Partial,
            Status = Payments::IntentStatus.Succeeded,
            SubscriptionID = "subscription_id",
            ThreeDSFlow = Payments::ThreeDSFlow.Challenge,
            ThreeDSStatus = Payments::ThreeDSStatus.Authenticated,
            ThreeDSVersion = "three_ds_version",
            UpsellJourneyID = "upsell_journey_id",
        };

        Payments::PaymentListResponse copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class PaymentListResponsePaymentProviderTest : TestBase
{
    [Theory]
    [InlineData(Payments::PaymentListResponsePaymentProvider.Stripe)]
    [InlineData(Payments::PaymentListResponsePaymentProvider.Adyen)]
    [InlineData(Payments::PaymentListResponsePaymentProvider.Dodo)]
    public void Validation_Works(Payments::PaymentListResponsePaymentProvider rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Payments::PaymentListResponsePaymentProvider> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Payments::PaymentListResponsePaymentProvider>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<DodoPaymentsInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Payments::PaymentListResponsePaymentProvider.Stripe)]
    [InlineData(Payments::PaymentListResponsePaymentProvider.Adyen)]
    [InlineData(Payments::PaymentListResponsePaymentProvider.Dodo)]
    public void SerializationRoundtrip_Works(Payments::PaymentListResponsePaymentProvider rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Payments::PaymentListResponsePaymentProvider> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Payments::PaymentListResponsePaymentProvider>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Payments::PaymentListResponsePaymentProvider>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Payments::PaymentListResponsePaymentProvider>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
