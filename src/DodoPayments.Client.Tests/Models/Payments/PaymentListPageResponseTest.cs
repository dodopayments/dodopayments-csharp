using System;
using System.Collections.Generic;
using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.Disputes;
using DodoPayments.Client.Models.Misc;
using Payments = DodoPayments.Client.Models.Payments;

namespace DodoPayments.Client.Tests.Models.Payments;

public class PaymentListPageResponseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Payments::PaymentListPageResponse
        {
            Items =
            [
                new()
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
                },
            ],
        };

        List<Payments::PaymentListResponse> expectedItems =
        [
            new()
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
            },
        ];

        Assert.Equal(expectedItems.Count, model.Items.Count);
        for (int i = 0; i < expectedItems.Count; i++)
        {
            Assert.Equal(expectedItems[i], model.Items[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Payments::PaymentListPageResponse
        {
            Items =
            [
                new()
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
                },
            ],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Payments::PaymentListPageResponse>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Payments::PaymentListPageResponse
        {
            Items =
            [
                new()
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
                },
            ],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Payments::PaymentListPageResponse>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<Payments::PaymentListResponse> expectedItems =
        [
            new()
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
            },
        ];

        Assert.Equal(expectedItems.Count, deserialized.Items.Count);
        for (int i = 0; i < expectedItems.Count; i++)
        {
            Assert.Equal(expectedItems[i], deserialized.Items[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Payments::PaymentListPageResponse
        {
            Items =
            [
                new()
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
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Payments::PaymentListPageResponse
        {
            Items =
            [
                new()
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
                },
            ],
        };

        Payments::PaymentListPageResponse copied = new(model);

        Assert.Equal(model, copied);
    }
}
