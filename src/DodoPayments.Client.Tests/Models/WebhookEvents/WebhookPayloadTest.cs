using System;
using System.Collections.Generic;
using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;
using DodoPayments.Client.Models.Addons;
using DodoPayments.Client.Models.CreditEntitlements;
using DodoPayments.Client.Models.Entitlements;
using DodoPayments.Client.Models.Misc;
using DodoPayments.Client.Models.Products.LocalizedPrices;
using DodoPayments.Client.Models.WebhookEvents;
using Balances = DodoPayments.Client.Models.CreditEntitlements.Balances;
using Discounts = DodoPayments.Client.Models.Discounts;
using Disputes = DodoPayments.Client.Models.Disputes;
using Grants = DodoPayments.Client.Models.Entitlements.Grants;
using Invoices = DodoPayments.Client.Models.Invoices;
using LicenseKeys = DodoPayments.Client.Models.LicenseKeys;
using Payments = DodoPayments.Client.Models.Payments;
using Products = DodoPayments.Client.Models.Products;
using Refunds = DodoPayments.Client.Models.Refunds;
using Subscriptions = DodoPayments.Client.Models.Subscriptions;

namespace DodoPayments.Client.Tests.Models.WebhookEvents;

public class WebhookPayloadTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new WebhookPayload
        {
            BusinessID = "business_id",
            Data = new Payment()
            {
                AcceptedPolicies =
                [
                    new()
                    {
                        BrandID = "brand_id",
                        TermsOfService = "terms_of_service",
                        PrivacyPolicy = "privacy_policy",
                        RefundPolicy = "refund_policy",
                    },
                ],
                Billing = new()
                {
                    Country = CountryCode.Af,
                    City = "city",
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                BrandID = "brand_id",
                BusinessID = "business_id",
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
                Disputes =
                [
                    new()
                    {
                        Amount = "amount",
                        BusinessID = "business_id",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Currency = "currency",
                        DisputeID = "dispute_id",
                        DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
                        DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
                        PaymentID = "payment_id",
                        RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Fee = new() { Amount = 0, Currency = Currency.Aed },
                        IsResolvedByRdr = true,
                        Remarks = "remarks",
                    },
                ],
                IncludesUsage = true,
                IsMultiSubscription = true,
                IsUpdatePaymentMethod = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PaymentID = "payment_id",
                PaymentProvider = Payments::PaymentProvider.Stripe,
                Refunds =
                [
                    new()
                    {
                        BusinessID = "business_id",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        IsPartial = true,
                        IsRefundedByEthoca = true,
                        PaymentID = "payment_id",
                        RefundID = "refund_id",
                        Status = Refunds::RefundStatus.Succeeded,
                        Amount = 0,
                        Currency = Currency.Aed,
                        NetworkReference = "network_reference",
                        NetworkReferenceType =
                            Refunds::RefundNetworkReferenceType.AcquirerReferenceNumber,
                        NetworkReferenceUpdatedAt = DateTimeOffset.Parse(
                            "2019-12-27T18:11:19.117Z"
                        ),
                        Reason = "reason",
                    },
                ],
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
                SettlementAmount = 0,
                SettlementCurrency = Currency.Aed,
                SubscriptionIds = ["string"],
                TermsAccepted = true,
                TotalAmount = 0,
                CardExpMonth = "card_exp_month",
                CardExpYear = "card_exp_year",
                CardHolderName = "card_holder_name",
                CardIssuingCountry = CountryCode.Af,
                CardLastFour = "card_last_four",
                CardNetwork = "card_network",
                CardType = "card_type",
                ChargeType = Payments::ChargeType.New,
                CheckoutSessionID = "checkout_session_id",
                CustomFieldResponses = [new() { Key = "key", Value = "value" }],
                DiscountID = "discount_id",
                Discounts =
                [
                    new()
                    {
                        Amount = 0,
                        BusinessID = "business_id",
                        Code = "code",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        DiscountID = "discount_id",
                        Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                        Position = 0,
                        PreserveOnPlanChange = true,
                        RestrictedTo = ["string"],
                        TimesUsed = 0,
                        Type = Discounts::DiscountType.Flat,
                        CyclesRemaining = 0,
                        ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Name = "name",
                        SubscriptionCycles = 0,
                        UsageLimit = 0,
                    },
                ],
                ErrorCode = "error_code",
                ErrorMessage = "error_message",
                InvoiceID = "invoice_id",
                InvoiceUrl = "invoice_url",
                PaymentLink = "payment_link",
                PaymentMethod = "payment_method",
                PaymentMethodID = "payment_method_id",
                PaymentMethodType = "payment_method_type",
                ProductCart =
                [
                    new()
                    {
                        ProductID = "product_id",
                        Quantity = 0,
                        Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                    },
                ],
                RefundStatus = Payments::PaymentRefundStatus.Partial,
                SettlementFee = 0,
                SettlementTax = 0,
                Status = Payments::IntentStatus.Succeeded,
                SubscriptionID = "subscription_id",
                Tax = 0,
                TermsAcceptedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ThreeDSFlow = Payments::ThreeDSFlow.Challenge,
                ThreeDSStatus = Payments::ThreeDSStatus.Authenticated,
                ThreeDSVersion = "three_ds_version",
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Type = WebhookEventType.PaymentSucceeded,
        };

        string expectedBusinessID = "business_id";
        Data expectedData = new Payment()
        {
            AcceptedPolicies =
            [
                new()
                {
                    BrandID = "brand_id",
                    TermsOfService = "terms_of_service",
                    PrivacyPolicy = "privacy_policy",
                    RefundPolicy = "refund_policy",
                },
            ],
            Billing = new()
            {
                Country = CountryCode.Af,
                City = "city",
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            BrandID = "brand_id",
            BusinessID = "business_id",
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
            Disputes =
            [
                new()
                {
                    Amount = "amount",
                    BusinessID = "business_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Currency = "currency",
                    DisputeID = "dispute_id",
                    DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
                    DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
                    PaymentID = "payment_id",
                    RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Fee = new() { Amount = 0, Currency = Currency.Aed },
                    IsResolvedByRdr = true,
                    Remarks = "remarks",
                },
            ],
            IncludesUsage = true,
            IsMultiSubscription = true,
            IsUpdatePaymentMethod = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PaymentID = "payment_id",
            PaymentProvider = Payments::PaymentProvider.Stripe,
            Refunds =
            [
                new()
                {
                    BusinessID = "business_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    IsPartial = true,
                    IsRefundedByEthoca = true,
                    PaymentID = "payment_id",
                    RefundID = "refund_id",
                    Status = Refunds::RefundStatus.Succeeded,
                    Amount = 0,
                    Currency = Currency.Aed,
                    NetworkReference = "network_reference",
                    NetworkReferenceType =
                        Refunds::RefundNetworkReferenceType.AcquirerReferenceNumber,
                    NetworkReferenceUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Reason = "reason",
                },
            ],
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
            SettlementAmount = 0,
            SettlementCurrency = Currency.Aed,
            SubscriptionIds = ["string"],
            TermsAccepted = true,
            TotalAmount = 0,
            CardExpMonth = "card_exp_month",
            CardExpYear = "card_exp_year",
            CardHolderName = "card_holder_name",
            CardIssuingCountry = CountryCode.Af,
            CardLastFour = "card_last_four",
            CardNetwork = "card_network",
            CardType = "card_type",
            ChargeType = Payments::ChargeType.New,
            CheckoutSessionID = "checkout_session_id",
            CustomFieldResponses = [new() { Key = "key", Value = "value" }],
            DiscountID = "discount_id",
            Discounts =
            [
                new()
                {
                    Amount = 0,
                    BusinessID = "business_id",
                    Code = "code",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    DiscountID = "discount_id",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    Position = 0,
                    PreserveOnPlanChange = true,
                    RestrictedTo = ["string"],
                    TimesUsed = 0,
                    Type = Discounts::DiscountType.Flat,
                    CyclesRemaining = 0,
                    ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Name = "name",
                    SubscriptionCycles = 0,
                    UsageLimit = 0,
                },
            ],
            ErrorCode = "error_code",
            ErrorMessage = "error_message",
            InvoiceID = "invoice_id",
            InvoiceUrl = "invoice_url",
            PaymentLink = "payment_link",
            PaymentMethod = "payment_method",
            PaymentMethodID = "payment_method_id",
            PaymentMethodType = "payment_method_type",
            ProductCart =
            [
                new()
                {
                    ProductID = "product_id",
                    Quantity = 0,
                    Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                },
            ],
            RefundStatus = Payments::PaymentRefundStatus.Partial,
            SettlementFee = 0,
            SettlementTax = 0,
            Status = Payments::IntentStatus.Succeeded,
            SubscriptionID = "subscription_id",
            Tax = 0,
            TermsAcceptedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ThreeDSFlow = Payments::ThreeDSFlow.Challenge,
            ThreeDSStatus = Payments::ThreeDSStatus.Authenticated,
            ThreeDSVersion = "three_ds_version",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        DateTimeOffset expectedTimestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, WebhookEventType> expectedType = WebhookEventType.PaymentSucceeded;

        Assert.Equal(expectedBusinessID, model.BusinessID);
        Assert.Equal(expectedData, model.Data);
        Assert.Equal(expectedTimestamp, model.Timestamp);
        Assert.Equal(expectedType, model.Type);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new WebhookPayload
        {
            BusinessID = "business_id",
            Data = new Payment()
            {
                AcceptedPolicies =
                [
                    new()
                    {
                        BrandID = "brand_id",
                        TermsOfService = "terms_of_service",
                        PrivacyPolicy = "privacy_policy",
                        RefundPolicy = "refund_policy",
                    },
                ],
                Billing = new()
                {
                    Country = CountryCode.Af,
                    City = "city",
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                BrandID = "brand_id",
                BusinessID = "business_id",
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
                Disputes =
                [
                    new()
                    {
                        Amount = "amount",
                        BusinessID = "business_id",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Currency = "currency",
                        DisputeID = "dispute_id",
                        DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
                        DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
                        PaymentID = "payment_id",
                        RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Fee = new() { Amount = 0, Currency = Currency.Aed },
                        IsResolvedByRdr = true,
                        Remarks = "remarks",
                    },
                ],
                IncludesUsage = true,
                IsMultiSubscription = true,
                IsUpdatePaymentMethod = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PaymentID = "payment_id",
                PaymentProvider = Payments::PaymentProvider.Stripe,
                Refunds =
                [
                    new()
                    {
                        BusinessID = "business_id",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        IsPartial = true,
                        IsRefundedByEthoca = true,
                        PaymentID = "payment_id",
                        RefundID = "refund_id",
                        Status = Refunds::RefundStatus.Succeeded,
                        Amount = 0,
                        Currency = Currency.Aed,
                        NetworkReference = "network_reference",
                        NetworkReferenceType =
                            Refunds::RefundNetworkReferenceType.AcquirerReferenceNumber,
                        NetworkReferenceUpdatedAt = DateTimeOffset.Parse(
                            "2019-12-27T18:11:19.117Z"
                        ),
                        Reason = "reason",
                    },
                ],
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
                SettlementAmount = 0,
                SettlementCurrency = Currency.Aed,
                SubscriptionIds = ["string"],
                TermsAccepted = true,
                TotalAmount = 0,
                CardExpMonth = "card_exp_month",
                CardExpYear = "card_exp_year",
                CardHolderName = "card_holder_name",
                CardIssuingCountry = CountryCode.Af,
                CardLastFour = "card_last_four",
                CardNetwork = "card_network",
                CardType = "card_type",
                ChargeType = Payments::ChargeType.New,
                CheckoutSessionID = "checkout_session_id",
                CustomFieldResponses = [new() { Key = "key", Value = "value" }],
                DiscountID = "discount_id",
                Discounts =
                [
                    new()
                    {
                        Amount = 0,
                        BusinessID = "business_id",
                        Code = "code",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        DiscountID = "discount_id",
                        Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                        Position = 0,
                        PreserveOnPlanChange = true,
                        RestrictedTo = ["string"],
                        TimesUsed = 0,
                        Type = Discounts::DiscountType.Flat,
                        CyclesRemaining = 0,
                        ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Name = "name",
                        SubscriptionCycles = 0,
                        UsageLimit = 0,
                    },
                ],
                ErrorCode = "error_code",
                ErrorMessage = "error_message",
                InvoiceID = "invoice_id",
                InvoiceUrl = "invoice_url",
                PaymentLink = "payment_link",
                PaymentMethod = "payment_method",
                PaymentMethodID = "payment_method_id",
                PaymentMethodType = "payment_method_type",
                ProductCart =
                [
                    new()
                    {
                        ProductID = "product_id",
                        Quantity = 0,
                        Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                    },
                ],
                RefundStatus = Payments::PaymentRefundStatus.Partial,
                SettlementFee = 0,
                SettlementTax = 0,
                Status = Payments::IntentStatus.Succeeded,
                SubscriptionID = "subscription_id",
                Tax = 0,
                TermsAcceptedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ThreeDSFlow = Payments::ThreeDSFlow.Challenge,
                ThreeDSStatus = Payments::ThreeDSStatus.Authenticated,
                ThreeDSVersion = "three_ds_version",
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Type = WebhookEventType.PaymentSucceeded,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<WebhookPayload>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new WebhookPayload
        {
            BusinessID = "business_id",
            Data = new Payment()
            {
                AcceptedPolicies =
                [
                    new()
                    {
                        BrandID = "brand_id",
                        TermsOfService = "terms_of_service",
                        PrivacyPolicy = "privacy_policy",
                        RefundPolicy = "refund_policy",
                    },
                ],
                Billing = new()
                {
                    Country = CountryCode.Af,
                    City = "city",
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                BrandID = "brand_id",
                BusinessID = "business_id",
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
                Disputes =
                [
                    new()
                    {
                        Amount = "amount",
                        BusinessID = "business_id",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Currency = "currency",
                        DisputeID = "dispute_id",
                        DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
                        DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
                        PaymentID = "payment_id",
                        RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Fee = new() { Amount = 0, Currency = Currency.Aed },
                        IsResolvedByRdr = true,
                        Remarks = "remarks",
                    },
                ],
                IncludesUsage = true,
                IsMultiSubscription = true,
                IsUpdatePaymentMethod = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PaymentID = "payment_id",
                PaymentProvider = Payments::PaymentProvider.Stripe,
                Refunds =
                [
                    new()
                    {
                        BusinessID = "business_id",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        IsPartial = true,
                        IsRefundedByEthoca = true,
                        PaymentID = "payment_id",
                        RefundID = "refund_id",
                        Status = Refunds::RefundStatus.Succeeded,
                        Amount = 0,
                        Currency = Currency.Aed,
                        NetworkReference = "network_reference",
                        NetworkReferenceType =
                            Refunds::RefundNetworkReferenceType.AcquirerReferenceNumber,
                        NetworkReferenceUpdatedAt = DateTimeOffset.Parse(
                            "2019-12-27T18:11:19.117Z"
                        ),
                        Reason = "reason",
                    },
                ],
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
                SettlementAmount = 0,
                SettlementCurrency = Currency.Aed,
                SubscriptionIds = ["string"],
                TermsAccepted = true,
                TotalAmount = 0,
                CardExpMonth = "card_exp_month",
                CardExpYear = "card_exp_year",
                CardHolderName = "card_holder_name",
                CardIssuingCountry = CountryCode.Af,
                CardLastFour = "card_last_four",
                CardNetwork = "card_network",
                CardType = "card_type",
                ChargeType = Payments::ChargeType.New,
                CheckoutSessionID = "checkout_session_id",
                CustomFieldResponses = [new() { Key = "key", Value = "value" }],
                DiscountID = "discount_id",
                Discounts =
                [
                    new()
                    {
                        Amount = 0,
                        BusinessID = "business_id",
                        Code = "code",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        DiscountID = "discount_id",
                        Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                        Position = 0,
                        PreserveOnPlanChange = true,
                        RestrictedTo = ["string"],
                        TimesUsed = 0,
                        Type = Discounts::DiscountType.Flat,
                        CyclesRemaining = 0,
                        ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Name = "name",
                        SubscriptionCycles = 0,
                        UsageLimit = 0,
                    },
                ],
                ErrorCode = "error_code",
                ErrorMessage = "error_message",
                InvoiceID = "invoice_id",
                InvoiceUrl = "invoice_url",
                PaymentLink = "payment_link",
                PaymentMethod = "payment_method",
                PaymentMethodID = "payment_method_id",
                PaymentMethodType = "payment_method_type",
                ProductCart =
                [
                    new()
                    {
                        ProductID = "product_id",
                        Quantity = 0,
                        Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                    },
                ],
                RefundStatus = Payments::PaymentRefundStatus.Partial,
                SettlementFee = 0,
                SettlementTax = 0,
                Status = Payments::IntentStatus.Succeeded,
                SubscriptionID = "subscription_id",
                Tax = 0,
                TermsAcceptedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ThreeDSFlow = Payments::ThreeDSFlow.Challenge,
                ThreeDSStatus = Payments::ThreeDSStatus.Authenticated,
                ThreeDSVersion = "three_ds_version",
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Type = WebhookEventType.PaymentSucceeded,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<WebhookPayload>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedBusinessID = "business_id";
        Data expectedData = new Payment()
        {
            AcceptedPolicies =
            [
                new()
                {
                    BrandID = "brand_id",
                    TermsOfService = "terms_of_service",
                    PrivacyPolicy = "privacy_policy",
                    RefundPolicy = "refund_policy",
                },
            ],
            Billing = new()
            {
                Country = CountryCode.Af,
                City = "city",
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            BrandID = "brand_id",
            BusinessID = "business_id",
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
            Disputes =
            [
                new()
                {
                    Amount = "amount",
                    BusinessID = "business_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Currency = "currency",
                    DisputeID = "dispute_id",
                    DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
                    DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
                    PaymentID = "payment_id",
                    RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Fee = new() { Amount = 0, Currency = Currency.Aed },
                    IsResolvedByRdr = true,
                    Remarks = "remarks",
                },
            ],
            IncludesUsage = true,
            IsMultiSubscription = true,
            IsUpdatePaymentMethod = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PaymentID = "payment_id",
            PaymentProvider = Payments::PaymentProvider.Stripe,
            Refunds =
            [
                new()
                {
                    BusinessID = "business_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    IsPartial = true,
                    IsRefundedByEthoca = true,
                    PaymentID = "payment_id",
                    RefundID = "refund_id",
                    Status = Refunds::RefundStatus.Succeeded,
                    Amount = 0,
                    Currency = Currency.Aed,
                    NetworkReference = "network_reference",
                    NetworkReferenceType =
                        Refunds::RefundNetworkReferenceType.AcquirerReferenceNumber,
                    NetworkReferenceUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Reason = "reason",
                },
            ],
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
            SettlementAmount = 0,
            SettlementCurrency = Currency.Aed,
            SubscriptionIds = ["string"],
            TermsAccepted = true,
            TotalAmount = 0,
            CardExpMonth = "card_exp_month",
            CardExpYear = "card_exp_year",
            CardHolderName = "card_holder_name",
            CardIssuingCountry = CountryCode.Af,
            CardLastFour = "card_last_four",
            CardNetwork = "card_network",
            CardType = "card_type",
            ChargeType = Payments::ChargeType.New,
            CheckoutSessionID = "checkout_session_id",
            CustomFieldResponses = [new() { Key = "key", Value = "value" }],
            DiscountID = "discount_id",
            Discounts =
            [
                new()
                {
                    Amount = 0,
                    BusinessID = "business_id",
                    Code = "code",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    DiscountID = "discount_id",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    Position = 0,
                    PreserveOnPlanChange = true,
                    RestrictedTo = ["string"],
                    TimesUsed = 0,
                    Type = Discounts::DiscountType.Flat,
                    CyclesRemaining = 0,
                    ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Name = "name",
                    SubscriptionCycles = 0,
                    UsageLimit = 0,
                },
            ],
            ErrorCode = "error_code",
            ErrorMessage = "error_message",
            InvoiceID = "invoice_id",
            InvoiceUrl = "invoice_url",
            PaymentLink = "payment_link",
            PaymentMethod = "payment_method",
            PaymentMethodID = "payment_method_id",
            PaymentMethodType = "payment_method_type",
            ProductCart =
            [
                new()
                {
                    ProductID = "product_id",
                    Quantity = 0,
                    Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                },
            ],
            RefundStatus = Payments::PaymentRefundStatus.Partial,
            SettlementFee = 0,
            SettlementTax = 0,
            Status = Payments::IntentStatus.Succeeded,
            SubscriptionID = "subscription_id",
            Tax = 0,
            TermsAcceptedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ThreeDSFlow = Payments::ThreeDSFlow.Challenge,
            ThreeDSStatus = Payments::ThreeDSStatus.Authenticated,
            ThreeDSVersion = "three_ds_version",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        DateTimeOffset expectedTimestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, WebhookEventType> expectedType = WebhookEventType.PaymentSucceeded;

        Assert.Equal(expectedBusinessID, deserialized.BusinessID);
        Assert.Equal(expectedData, deserialized.Data);
        Assert.Equal(expectedTimestamp, deserialized.Timestamp);
        Assert.Equal(expectedType, deserialized.Type);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new WebhookPayload
        {
            BusinessID = "business_id",
            Data = new Payment()
            {
                AcceptedPolicies =
                [
                    new()
                    {
                        BrandID = "brand_id",
                        TermsOfService = "terms_of_service",
                        PrivacyPolicy = "privacy_policy",
                        RefundPolicy = "refund_policy",
                    },
                ],
                Billing = new()
                {
                    Country = CountryCode.Af,
                    City = "city",
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                BrandID = "brand_id",
                BusinessID = "business_id",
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
                Disputes =
                [
                    new()
                    {
                        Amount = "amount",
                        BusinessID = "business_id",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Currency = "currency",
                        DisputeID = "dispute_id",
                        DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
                        DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
                        PaymentID = "payment_id",
                        RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Fee = new() { Amount = 0, Currency = Currency.Aed },
                        IsResolvedByRdr = true,
                        Remarks = "remarks",
                    },
                ],
                IncludesUsage = true,
                IsMultiSubscription = true,
                IsUpdatePaymentMethod = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PaymentID = "payment_id",
                PaymentProvider = Payments::PaymentProvider.Stripe,
                Refunds =
                [
                    new()
                    {
                        BusinessID = "business_id",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        IsPartial = true,
                        IsRefundedByEthoca = true,
                        PaymentID = "payment_id",
                        RefundID = "refund_id",
                        Status = Refunds::RefundStatus.Succeeded,
                        Amount = 0,
                        Currency = Currency.Aed,
                        NetworkReference = "network_reference",
                        NetworkReferenceType =
                            Refunds::RefundNetworkReferenceType.AcquirerReferenceNumber,
                        NetworkReferenceUpdatedAt = DateTimeOffset.Parse(
                            "2019-12-27T18:11:19.117Z"
                        ),
                        Reason = "reason",
                    },
                ],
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
                SettlementAmount = 0,
                SettlementCurrency = Currency.Aed,
                SubscriptionIds = ["string"],
                TermsAccepted = true,
                TotalAmount = 0,
                CardExpMonth = "card_exp_month",
                CardExpYear = "card_exp_year",
                CardHolderName = "card_holder_name",
                CardIssuingCountry = CountryCode.Af,
                CardLastFour = "card_last_four",
                CardNetwork = "card_network",
                CardType = "card_type",
                ChargeType = Payments::ChargeType.New,
                CheckoutSessionID = "checkout_session_id",
                CustomFieldResponses = [new() { Key = "key", Value = "value" }],
                DiscountID = "discount_id",
                Discounts =
                [
                    new()
                    {
                        Amount = 0,
                        BusinessID = "business_id",
                        Code = "code",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        DiscountID = "discount_id",
                        Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                        Position = 0,
                        PreserveOnPlanChange = true,
                        RestrictedTo = ["string"],
                        TimesUsed = 0,
                        Type = Discounts::DiscountType.Flat,
                        CyclesRemaining = 0,
                        ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Name = "name",
                        SubscriptionCycles = 0,
                        UsageLimit = 0,
                    },
                ],
                ErrorCode = "error_code",
                ErrorMessage = "error_message",
                InvoiceID = "invoice_id",
                InvoiceUrl = "invoice_url",
                PaymentLink = "payment_link",
                PaymentMethod = "payment_method",
                PaymentMethodID = "payment_method_id",
                PaymentMethodType = "payment_method_type",
                ProductCart =
                [
                    new()
                    {
                        ProductID = "product_id",
                        Quantity = 0,
                        Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                    },
                ],
                RefundStatus = Payments::PaymentRefundStatus.Partial,
                SettlementFee = 0,
                SettlementTax = 0,
                Status = Payments::IntentStatus.Succeeded,
                SubscriptionID = "subscription_id",
                Tax = 0,
                TermsAcceptedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ThreeDSFlow = Payments::ThreeDSFlow.Challenge,
                ThreeDSStatus = Payments::ThreeDSStatus.Authenticated,
                ThreeDSVersion = "three_ds_version",
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Type = WebhookEventType.PaymentSucceeded,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new WebhookPayload
        {
            BusinessID = "business_id",
            Data = new Payment()
            {
                AcceptedPolicies =
                [
                    new()
                    {
                        BrandID = "brand_id",
                        TermsOfService = "terms_of_service",
                        PrivacyPolicy = "privacy_policy",
                        RefundPolicy = "refund_policy",
                    },
                ],
                Billing = new()
                {
                    Country = CountryCode.Af,
                    City = "city",
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                BrandID = "brand_id",
                BusinessID = "business_id",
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
                Disputes =
                [
                    new()
                    {
                        Amount = "amount",
                        BusinessID = "business_id",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Currency = "currency",
                        DisputeID = "dispute_id",
                        DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
                        DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
                        PaymentID = "payment_id",
                        RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Fee = new() { Amount = 0, Currency = Currency.Aed },
                        IsResolvedByRdr = true,
                        Remarks = "remarks",
                    },
                ],
                IncludesUsage = true,
                IsMultiSubscription = true,
                IsUpdatePaymentMethod = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PaymentID = "payment_id",
                PaymentProvider = Payments::PaymentProvider.Stripe,
                Refunds =
                [
                    new()
                    {
                        BusinessID = "business_id",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        IsPartial = true,
                        IsRefundedByEthoca = true,
                        PaymentID = "payment_id",
                        RefundID = "refund_id",
                        Status = Refunds::RefundStatus.Succeeded,
                        Amount = 0,
                        Currency = Currency.Aed,
                        NetworkReference = "network_reference",
                        NetworkReferenceType =
                            Refunds::RefundNetworkReferenceType.AcquirerReferenceNumber,
                        NetworkReferenceUpdatedAt = DateTimeOffset.Parse(
                            "2019-12-27T18:11:19.117Z"
                        ),
                        Reason = "reason",
                    },
                ],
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
                SettlementAmount = 0,
                SettlementCurrency = Currency.Aed,
                SubscriptionIds = ["string"],
                TermsAccepted = true,
                TotalAmount = 0,
                CardExpMonth = "card_exp_month",
                CardExpYear = "card_exp_year",
                CardHolderName = "card_holder_name",
                CardIssuingCountry = CountryCode.Af,
                CardLastFour = "card_last_four",
                CardNetwork = "card_network",
                CardType = "card_type",
                ChargeType = Payments::ChargeType.New,
                CheckoutSessionID = "checkout_session_id",
                CustomFieldResponses = [new() { Key = "key", Value = "value" }],
                DiscountID = "discount_id",
                Discounts =
                [
                    new()
                    {
                        Amount = 0,
                        BusinessID = "business_id",
                        Code = "code",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        DiscountID = "discount_id",
                        Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                        Position = 0,
                        PreserveOnPlanChange = true,
                        RestrictedTo = ["string"],
                        TimesUsed = 0,
                        Type = Discounts::DiscountType.Flat,
                        CyclesRemaining = 0,
                        ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Name = "name",
                        SubscriptionCycles = 0,
                        UsageLimit = 0,
                    },
                ],
                ErrorCode = "error_code",
                ErrorMessage = "error_message",
                InvoiceID = "invoice_id",
                InvoiceUrl = "invoice_url",
                PaymentLink = "payment_link",
                PaymentMethod = "payment_method",
                PaymentMethodID = "payment_method_id",
                PaymentMethodType = "payment_method_type",
                ProductCart =
                [
                    new()
                    {
                        ProductID = "product_id",
                        Quantity = 0,
                        Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                    },
                ],
                RefundStatus = Payments::PaymentRefundStatus.Partial,
                SettlementFee = 0,
                SettlementTax = 0,
                Status = Payments::IntentStatus.Succeeded,
                SubscriptionID = "subscription_id",
                Tax = 0,
                TermsAcceptedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ThreeDSFlow = Payments::ThreeDSFlow.Challenge,
                ThreeDSStatus = Payments::ThreeDSStatus.Authenticated,
                ThreeDSVersion = "three_ds_version",
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Type = WebhookEventType.PaymentSucceeded,
        };

        WebhookPayload copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class DataTest : TestBase
{
    [Fact]
    public void PaymentValidationWorks()
    {
        Data value = new Payment()
        {
            AcceptedPolicies =
            [
                new()
                {
                    BrandID = "brand_id",
                    TermsOfService = "terms_of_service",
                    PrivacyPolicy = "privacy_policy",
                    RefundPolicy = "refund_policy",
                },
            ],
            Billing = new()
            {
                Country = CountryCode.Af,
                City = "city",
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            BrandID = "brand_id",
            BusinessID = "business_id",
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
            Disputes =
            [
                new()
                {
                    Amount = "amount",
                    BusinessID = "business_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Currency = "currency",
                    DisputeID = "dispute_id",
                    DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
                    DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
                    PaymentID = "payment_id",
                    RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Fee = new() { Amount = 0, Currency = Currency.Aed },
                    IsResolvedByRdr = true,
                    Remarks = "remarks",
                },
            ],
            IncludesUsage = true,
            IsMultiSubscription = true,
            IsUpdatePaymentMethod = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PaymentID = "payment_id",
            PaymentProvider = Payments::PaymentProvider.Stripe,
            Refunds =
            [
                new()
                {
                    BusinessID = "business_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    IsPartial = true,
                    IsRefundedByEthoca = true,
                    PaymentID = "payment_id",
                    RefundID = "refund_id",
                    Status = Refunds::RefundStatus.Succeeded,
                    Amount = 0,
                    Currency = Currency.Aed,
                    NetworkReference = "network_reference",
                    NetworkReferenceType =
                        Refunds::RefundNetworkReferenceType.AcquirerReferenceNumber,
                    NetworkReferenceUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Reason = "reason",
                },
            ],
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
            SettlementAmount = 0,
            SettlementCurrency = Currency.Aed,
            SubscriptionIds = ["string"],
            TermsAccepted = true,
            TotalAmount = 0,
            CardExpMonth = "card_exp_month",
            CardExpYear = "card_exp_year",
            CardHolderName = "card_holder_name",
            CardIssuingCountry = CountryCode.Af,
            CardLastFour = "card_last_four",
            CardNetwork = "card_network",
            CardType = "card_type",
            ChargeType = Payments::ChargeType.New,
            CheckoutSessionID = "checkout_session_id",
            CustomFieldResponses = [new() { Key = "key", Value = "value" }],
            DiscountID = "discount_id",
            Discounts =
            [
                new()
                {
                    Amount = 0,
                    BusinessID = "business_id",
                    Code = "code",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    DiscountID = "discount_id",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    Position = 0,
                    PreserveOnPlanChange = true,
                    RestrictedTo = ["string"],
                    TimesUsed = 0,
                    Type = Discounts::DiscountType.Flat,
                    CyclesRemaining = 0,
                    ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Name = "name",
                    SubscriptionCycles = 0,
                    UsageLimit = 0,
                },
            ],
            ErrorCode = "error_code",
            ErrorMessage = "error_message",
            InvoiceID = "invoice_id",
            InvoiceUrl = "invoice_url",
            PaymentLink = "payment_link",
            PaymentMethod = "payment_method",
            PaymentMethodID = "payment_method_id",
            PaymentMethodType = "payment_method_type",
            ProductCart =
            [
                new()
                {
                    ProductID = "product_id",
                    Quantity = 0,
                    Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                },
            ],
            RefundStatus = Payments::PaymentRefundStatus.Partial,
            SettlementFee = 0,
            SettlementTax = 0,
            Status = Payments::IntentStatus.Succeeded,
            SubscriptionID = "subscription_id",
            Tax = 0,
            TermsAcceptedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ThreeDSFlow = Payments::ThreeDSFlow.Challenge,
            ThreeDSStatus = Payments::ThreeDSStatus.Authenticated,
            ThreeDSVersion = "three_ds_version",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void SubscriptionValidationWorks()
    {
        Data value = new Subscription()
        {
            Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
            Billing = new()
            {
                Country = CountryCode.Af,
                City = "city",
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            BillingMode = Subscriptions::BillingMode.Normal,
            BrandID = "brand_id",
            CancelAtNextBillingDate = true,
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditEntitlementCart =
            [
                new()
                {
                    AutoTopUp = new()
                    {
                        Enabled = true,
                        Credits = "credits",
                        MaxRefillsPerPeriod = 0,
                        Threshold = "threshold",
                    },
                    CreditEntitlementID = "credit_entitlement_id",
                    CreditEntitlementName = "credit_entitlement_name",
                    CreditsAmount = "credits_amount",
                    ExpiresAtRenewal = true,
                    OverageBalance = "overage_balance",
                    OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                    OverageEnabled = true,
                    ProductID = "product_id",
                    RemainingBalance = "remaining_balance",
                    RolloverEnabled = true,
                    Unit = "unit",
                    AutoTopUpPaused = true,
                    AutoTopUpRefillsThisPeriod = 0,
                    ExpiresAfterDays = 0,
                    LowBalanceThresholdPercent = 0,
                    MaxRolloverCount = 0,
                    OverageLimit = "overage_limit",
                    RolloverPercentage = 0,
                    RolloverTimeframeCount = 0,
                    RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                },
            ],
            Currency = Currency.Aed,
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            HasPaymentMethod = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            MeterCreditEntitlementCart =
            [
                new()
                {
                    CreditEntitlementID = "credit_entitlement_id",
                    MeterID = "meter_id",
                    MeterName = "meter_name",
                    MeterUnitsPerCredit = "meter_units_per_credit",
                    ProductID = "product_id",
                },
            ],
            Meters =
            [
                new()
                {
                    Currency = Currency.Aed,
                    FreeThreshold = 0,
                    MeasurementUnit = "measurement_unit",
                    MeterID = "meter_id",
                    Name = "name",
                    Description = "description",
                    PricePerUnit = "10.50",
                },
            ],
            NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            OnDemand = true,
            PauseAtNextBillingDate = true,
            PaymentFrequencyCount = 0,
            PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
            PreviousBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ProductID = "product_id",
            Quantity = 0,
            RecurringPreTaxAmount = 0,
            Status = Subscriptions::SubscriptionStatus.Pending,
            SubscriptionID = "subscription_id",
            SubscriptionPeriodCount = 0,
            SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
            TaxInclusive = true,
            TrialPeriodDays = 0,
            TrialType = Subscriptions::TrialType.None,
            CancellationComment = "cancellation_comment",
            CancellationFeedback = Subscriptions::CancellationFeedback.TooExpensive,
            CancelledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CancelledBy = new()
            {
                ActorType = Subscriptions::ActorType.Customer,
                Email = "email",
                Name = "name",
            },
            CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
            CustomFieldResponses = [new() { Key = "key", Value = "value" }],
            CustomerBusinessName = "customer_business_name",
            DiscountCyclesRemaining = 0,
            DiscountID = "discount_id",
            Discounts =
            [
                new()
                {
                    Amount = 0,
                    BusinessID = "business_id",
                    Code = "code",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    DiscountID = "discount_id",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    Position = 0,
                    PreserveOnPlanChange = true,
                    RestrictedTo = ["string"],
                    TimesUsed = 0,
                    Type = Discounts::DiscountType.Flat,
                    CyclesRemaining = 0,
                    ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Name = "name",
                    SubscriptionCycles = 0,
                    UsageLimit = 0,
                },
            ],
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PausedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentMethodID = "payment_method_id",
            PaymentTermsDays = 0,
            ResumesAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ScheduledChange = new()
            {
                ID = "id",
                Addons =
                [
                    new()
                    {
                        AddonID = "addon_id",
                        Name = "name",
                        Quantity = 0,
                    },
                ],
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentFrequencyCount = 1,
                PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                ProductID = "product_id",
                Quantity = 0,
                RecurringPreTaxAmount = 70797,
                TaxInclusive = false,
                ProductDescription = "product_description",
                ProductName = "product_name",
            },
            TaxID = "tax_id",
            TrialAmount = 0,
            TrialEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            TrialStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            UsageThresholdAmount = 0,
            UsageThresholdFailureAction = Subscriptions::UsageThresholdFailureAction.Hold,
            PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentID = "payment_id",
        };
        value.Validate();
    }

    [Fact]
    public void RefundValidationWorks()
    {
        Data value = new Refund()
        {
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            IsPartial = true,
            IsRefundedByEthoca = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PaymentID = "payment_id",
            RefundID = "refund_id",
            Status = Refunds::RefundStatus.Succeeded,
            Amount = 0,
            Currency = Currency.Aed,
            Fee = new() { Amount = 0, Currency = Currency.Aed },
            NetworkReference = "network_reference",
            NetworkReferenceType = Refunds::RefundNetworkReferenceType.AcquirerReferenceNumber,
            NetworkReferenceUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Reason = "reason",
        };
        value.Validate();
    }

    [Fact]
    public void DisputeValidationWorks()
    {
        Data value = new Dispute()
        {
            AcceptedPolicies =
            [
                new()
                {
                    BrandID = "brand_id",
                    TermsOfService = "terms_of_service",
                    PrivacyPolicy = "privacy_policy",
                    RefundPolicy = "refund_policy",
                },
            ],
            Amount = "amount",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = "currency",
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            DisputeID = "dispute_id",
            DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
            DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
            PaymentID = "payment_id",
            PaymentProvider = Disputes::PaymentProvider.Stripe,
            RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DraftUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Fee = new() { Amount = 0, Currency = Currency.Aed },
            IsResolvedByRdr = true,
            Network = "network",
            NetworkReasonCode = "network_reason_code",
            Reason = "reason",
            ReasonTitle = "reason_title",
            Remarks = "remarks",
            TermsAcceptedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void LicenseKeyValidationWorks()
    {
        Data value = new LicenseKey()
        {
            ID = "lic_123",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2024-01-01T00:00:00Z"),
            CustomerID = "cus_123",
            InstancesCount = 0,
            Key = "key",
            ProductID = "product_id",
            Source = LicenseKeys::LicenseKeySource.Auto,
            Status = LicenseKeys::LicenseKeyStatus.Active,
            ActivationsLimit = 5,
            ExpiresAt = DateTimeOffset.Parse("2024-12-31T23:59:59Z"),
            ExternalLicenseID = "external_license_id",
            PaymentID = "payment_id",
            SubscriptionID = "subscription_id",
        };
        value.Validate();
    }

    [Fact]
    public void PayoutValidationWorks()
    {
        Data value = new Payout()
        {
            Amount = 0,
            BusinessID = "business_id",
            Chargebacks = 0,
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = Currency.Aed,
            Fee = 0,
            PaymentMethod = "payment_method",
            PayoutID = "payout_id",
            Refunds = 0,
            Status = Status.NotInitiated,
            Tax = 0,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Name = "name",
            PayoutDocumentUrl = "payout_document_url",
            Remarks = "remarks",
        };
        value.Validate();
    }

    [Fact]
    public void CreditLedgerEntryValidationWorks()
    {
        Data value = new CreditLedgerEntry()
        {
            ID = "id",
            Amount = "amount",
            BalanceAfter = "balance_after",
            BalanceBefore = "balance_before",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditEntitlementID = "credit_entitlement_id",
            CustomerID = "customer_id",
            IsCredit = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            OverageAfter = "overage_after",
            OverageBefore = "overage_before",
            TransactionType = Balances::TransactionType.CreditAdded,
            Description = "description",
            GrantID = "grant_id",
            ReferenceID = "reference_id",
            ReferenceType = "reference_type",
        };
        value.Validate();
    }

    [Fact]
    public void CreditBalanceLowValidationWorks()
    {
        Data value = new CreditBalanceLow()
        {
            AvailableBalance = "available_balance",
            BrandID = "brand_id",
            CreditEntitlementID = "credit_entitlement_id",
            CreditEntitlementName = "credit_entitlement_name",
            CustomerID = "customer_id",
            SubscriptionCreditsAmount = "subscription_credits_amount",
            SubscriptionID = "subscription_id",
            ThresholdAmount = "threshold_amount",
            ThresholdPercent = 0,
        };
        value.Validate();
    }

    [Fact]
    public void CreditAutoTopUpValidationWorks()
    {
        Data value = new CreditAutoTopUp()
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
        value.Validate();
    }

    [Fact]
    public void AbandonedCheckoutValidationWorks()
    {
        Data value = new AbandonedCheckout()
        {
            AbandonedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            AbandonmentReason = AbandonmentReason.PaymentFailed,
            BrandID = "brand_id",
            CustomerID = "customer_id",
            PaymentID = "payment_id",
            Status = AbandonedCheckoutStatus.Abandoned,
            RecoveredPaymentID = "recovered_payment_id",
        };
        value.Validate();
    }

    [Fact]
    public void DunningAttemptValidationWorks()
    {
        Data value = new DunningAttempt()
        {
            BrandID = "brand_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            Status = DunningAttemptStatus.Recovering,
            SubscriptionID = "subscription_id",
            TriggerState = TriggerState.OnHold,
            PaymentID = "payment_id",
        };
        value.Validate();
    }

    [Fact]
    public void EntitlementGrantValidationWorks()
    {
        Data value = new EntitlementGrant()
        {
            ID = "id",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            EntitlementID = "entitlement_id",
            IntegrationType = EntitlementIntegrationType.Discord,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            Status = Grants::EntitlementGrantStatus.Pending,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DeliveredAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DigitalProductDelivery = new()
            {
                Files =
                [
                    new()
                    {
                        DownloadUrl = "download_url",
                        ExpiresIn = 0,
                        FileID = "file_id",
                        Filename = "filename",
                        ContentType = "content_type",
                        FileSize = 0,
                    },
                ],
                ExternalUrl = "external_url",
                Instructions = "instructions",
            },
            ErrorCode = "error_code",
            ErrorMessage = "error_message",
            Feature = new() { FeatureID = "feature_id", FeatureType = FeatureType.Boolean },
            LicenseKey = new()
            {
                ID = "id",
                ActivationsUsed = 0,
                Key = "key",
                Status = LicenseKeys::LicenseKeyStatus.Active,
                ActivationsLimit = 0,
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ExternalLicenseID = "external_license_id",
            },
            OAuthExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            OAuthUrl = "oauth_url",
            PaymentID = "payment_id",
            RevocationReason = "revocation_reason",
            RevokedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SubscriptionID = "subscription_id",
        };
        value.Validate();
    }

    [Fact]
    public void InvoiceValidationWorks()
    {
        Data value = new Invoice()
        {
            AllowedActions = [Invoices::AllowedAction.Edit],
            AmountDue = 0,
            AmountPaid = 0,
            AmountRefunded = 0,
            BillingMode = Invoices::BillingMode.Normal,
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Credits = 0,
            Currency = Currency.Aed,
            Customer = new()
            {
                BillingAddress = new()
                {
                    City = "city",
                    Country = CountryCode.Af,
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                CcEmails = ["string"],
                CustomerID = "customer_id",
                Email = "email",
                TaxID = "tax_id",
            },
            DiscountIds = ["string"],
            EditableFields = [Invoices::EditableField.Customer],
            Frequency = new Invoices::OneTime(),
            InvoiceID = "invoice_id",
            Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
            RefundIds = ["string"],
            RetryCount = 0,
            ReviewRequired = true,
            RowVersion = 0,
            Status = Invoices::InvoiceStatus.Open,
            SubscriptionIds = ["string"],
            Tags = [Invoices::InvoiceTag.Refunded],
            Tax = 0,
            TotalAmount = 0,
            CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
            DueAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DunningState = Invoices::DunningState.NotStarted,
            FinalizedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            HostedUrl = "hosted_url",
            Lines =
            [
                new()
                {
                    Amount = 0,
                    Kind = Invoices::Kind.Subscription,
                    Quantity = 0,
                    Tax = 0,
                    TaxInclusive = true,
                    UnitAmount = 0,
                    AddonID = "addon_id",
                    Description = "description",
                    Name = "name",
                    PeriodEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PeriodStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PricingCaption = "pricing_caption",
                    PricingModel = AddonPricingModel.Flat,
                    ProductID = "product_id",
                    SubscriptionID = "subscription_id",
                    TaxRate = 0,
                },
            ],
            Memo = "memo",
            NextReminderAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            NextRetryAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentMethodID = "payment_method_id",
            PaymentTermsDays = 0,
            Payments =
            [
                new()
                {
                    Amount = 0,
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PaymentID = "payment_id",
                    RetryAttempt = 0,
                    Status = Payments::IntentStatus.Succeeded,
                },
            ],
            PdfUrl = "pdf_url",
            ReminderSettings = new Invoices::Snapshot()
            {
                OffsetsMinutes = [0],
                Paused = true,
                RemindersEnabled = true,
            },
            ReviewDeadline = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void CheckoutSessionBlockedValidationWorks()
    {
        Data value = new CheckoutSessionBlocked()
        {
            CheckoutSessionID = "checkout_session_id",
            Message = "message",
            Domain = "domain",
        };
        value.Validate();
    }

    [Fact]
    public void CheckoutSessionValidationWorks()
    {
        Data value = new CheckoutSession()
        {
            BillingAddress = new()
            {
                City = "city",
                Country = CountryCode.Af,
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            CheckoutSessionID = "checkout_session_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DiscountCodes = ["string"],
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Origin = Origin.Merchant,
            ProductCart =
            [
                new()
                {
                    ProductID = "product_id",
                    Quantity = 0,
                    Amount = 0,
                },
            ],
            SessionType = SessionType.OneTime,
            Status = CheckoutSessionStatus.Open,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            BillingCurrency = Currency.Aed,
            CustomerEmail = "customer_email",
            CustomerID = "customer_id",
            CustomerName = "customer_name",
            Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
            PaymentID = "payment_id",
            PaymentStatus = Payments::IntentStatus.Succeeded,
        };
        value.Validate();
    }

    [Fact]
    public void CustomerValidationWorks()
    {
        Data value = new Customer()
        {
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            Email = "email",
            Name = "name",
            BlockedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            BlocklistEntryID = "blocklist_entry_id",
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PhoneNumber = "phone_number",
            PreferredLocale = Locale.Ar,
        };
        value.Validate();
    }

    [Fact]
    public void ProductValidationWorks()
    {
        Data value = new Product()
        {
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditEntitlements =
            [
                new()
                {
                    ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    AutoTopUp = new()
                    {
                        Enabled = true,
                        Credits = "credits",
                        MaxRefillsPerPeriod = 0,
                        Threshold = "threshold",
                    },
                    CreditEntitlementID = "credit_entitlement_id",
                    CreditEntitlementName = "credit_entitlement_name",
                    CreditEntitlementUnit = "credit_entitlement_unit",
                    CreditsAmount = "credits_amount",
                    ExpiresAtRenewal = true,
                    OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                    OverageEnabled = true,
                    ProrationBehavior = Products::CbbProrationBehavior.Prorate,
                    RolloverEnabled = true,
                    TrialCreditsExpireAfterTrial = true,
                    Currency = Currency.Aed,
                    ExpiresAfterDays = 0,
                    LowBalanceThresholdPercent = 0,
                    MaxRolloverCount = 0,
                    OverageLimit = "overage_limit",
                    PricePerUnit = "price_per_unit",
                    RolloverPercentage = 0,
                    RolloverTimeframeCount = 0,
                    RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                    TrialCredits = "trial_credits",
                },
            ],
            Entitlements =
            [
                new()
                {
                    ID = "id",
                    IntegrationConfig = new IntegrationConfigResponseFeatureFlagConfig()
                    {
                        FeatureID = "feature_id",
                        FeatureType = FeatureType.Boolean,
                    },
                    IntegrationType = EntitlementIntegrationType.Discord,
                    Name = "name",
                    Description = "description",
                },
            ],
            IsRecurring = true,
            LicenseKeyEnabled = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            Price = new Products::OneTimePrice()
            {
                Currency = Currency.Aed,
                PriceValue = 0,
                Discount = 0,
                DiscountBps = 0,
                PayWhatYouWant = true,
                PurchasingPowerParity = true,
                SuggestedPrice = 0,
                TaxInclusive = true,
            },
            ProductID = "product_id",
            TaxCategory = TaxCategory.DigitalProducts,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Addons = ["string"],
            Description = "description",
            DigitalProductDelivery = new()
            {
                Files =
                [
                    new()
                    {
                        DownloadUrl = "download_url",
                        ExpiresIn = 0,
                        FileID = "file_id",
                        Filename = "filename",
                        ContentType = "content_type",
                        FileSize = 0,
                    },
                ],
                ExternalUrl = "external_url",
                Instructions = "instructions",
            },
            Image = "image",
            LicenseKeyActivationMessage = "license_key_activation_message",
            LicenseKeyActivationsLimit = 0,
            LicenseKeyDuration = new() { Count = 0, Interval = Subscriptions::TimeInterval.Day },
            Name = "name",
            PricingMode = PricingMode.ByCurrency,
            ProductCollectionID = "product_collection_id",
            ReceiptNote = "receipt_note",
            IsArchived = true,
        };
        value.Validate();
    }

    [Fact]
    public void DiscountValidationWorks()
    {
        Data value = new Discount()
        {
            Amount = 0,
            BusinessID = "business_id",
            Code = "code",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerEligibility = Discounts::DiscountCustomerEligibility.Any,
            DiscountID = "discount_id",
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PreserveOnPlanChange = true,
            RestrictedTo = ["string"],
            TimesUsed = 0,
            Type = Discounts::DiscountType.Flat,
            CurrencyOptions =
            [
                new()
                {
                    Currency = Currency.Aed,
                    IsDefault = true,
                    MinimumSubtotal = 0,
                    MaxAmountPossible = 0,
                },
            ],
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Name = "name",
            PerCustomerUsageLimit = 0,
            StartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SubscriptionCycles = 0,
            TimesReserved = 0,
            UsageLimit = 0,
            DeletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void PaymentSerializationRoundtripWorks()
    {
        Data value = new Payment()
        {
            AcceptedPolicies =
            [
                new()
                {
                    BrandID = "brand_id",
                    TermsOfService = "terms_of_service",
                    PrivacyPolicy = "privacy_policy",
                    RefundPolicy = "refund_policy",
                },
            ],
            Billing = new()
            {
                Country = CountryCode.Af,
                City = "city",
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            BrandID = "brand_id",
            BusinessID = "business_id",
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
            Disputes =
            [
                new()
                {
                    Amount = "amount",
                    BusinessID = "business_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Currency = "currency",
                    DisputeID = "dispute_id",
                    DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
                    DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
                    PaymentID = "payment_id",
                    RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Fee = new() { Amount = 0, Currency = Currency.Aed },
                    IsResolvedByRdr = true,
                    Remarks = "remarks",
                },
            ],
            IncludesUsage = true,
            IsMultiSubscription = true,
            IsUpdatePaymentMethod = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PaymentID = "payment_id",
            PaymentProvider = Payments::PaymentProvider.Stripe,
            Refunds =
            [
                new()
                {
                    BusinessID = "business_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    IsPartial = true,
                    IsRefundedByEthoca = true,
                    PaymentID = "payment_id",
                    RefundID = "refund_id",
                    Status = Refunds::RefundStatus.Succeeded,
                    Amount = 0,
                    Currency = Currency.Aed,
                    NetworkReference = "network_reference",
                    NetworkReferenceType =
                        Refunds::RefundNetworkReferenceType.AcquirerReferenceNumber,
                    NetworkReferenceUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Reason = "reason",
                },
            ],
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
            SettlementAmount = 0,
            SettlementCurrency = Currency.Aed,
            SubscriptionIds = ["string"],
            TermsAccepted = true,
            TotalAmount = 0,
            CardExpMonth = "card_exp_month",
            CardExpYear = "card_exp_year",
            CardHolderName = "card_holder_name",
            CardIssuingCountry = CountryCode.Af,
            CardLastFour = "card_last_four",
            CardNetwork = "card_network",
            CardType = "card_type",
            ChargeType = Payments::ChargeType.New,
            CheckoutSessionID = "checkout_session_id",
            CustomFieldResponses = [new() { Key = "key", Value = "value" }],
            DiscountID = "discount_id",
            Discounts =
            [
                new()
                {
                    Amount = 0,
                    BusinessID = "business_id",
                    Code = "code",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    DiscountID = "discount_id",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    Position = 0,
                    PreserveOnPlanChange = true,
                    RestrictedTo = ["string"],
                    TimesUsed = 0,
                    Type = Discounts::DiscountType.Flat,
                    CyclesRemaining = 0,
                    ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Name = "name",
                    SubscriptionCycles = 0,
                    UsageLimit = 0,
                },
            ],
            ErrorCode = "error_code",
            ErrorMessage = "error_message",
            InvoiceID = "invoice_id",
            InvoiceUrl = "invoice_url",
            PaymentLink = "payment_link",
            PaymentMethod = "payment_method",
            PaymentMethodID = "payment_method_id",
            PaymentMethodType = "payment_method_type",
            ProductCart =
            [
                new()
                {
                    ProductID = "product_id",
                    Quantity = 0,
                    Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                },
            ],
            RefundStatus = Payments::PaymentRefundStatus.Partial,
            SettlementFee = 0,
            SettlementTax = 0,
            Status = Payments::IntentStatus.Succeeded,
            SubscriptionID = "subscription_id",
            Tax = 0,
            TermsAcceptedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ThreeDSFlow = Payments::ThreeDSFlow.Challenge,
            ThreeDSStatus = Payments::ThreeDSStatus.Authenticated,
            ThreeDSVersion = "three_ds_version",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Data>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SubscriptionSerializationRoundtripWorks()
    {
        Data value = new Subscription()
        {
            Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
            Billing = new()
            {
                Country = CountryCode.Af,
                City = "city",
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            BillingMode = Subscriptions::BillingMode.Normal,
            BrandID = "brand_id",
            CancelAtNextBillingDate = true,
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditEntitlementCart =
            [
                new()
                {
                    AutoTopUp = new()
                    {
                        Enabled = true,
                        Credits = "credits",
                        MaxRefillsPerPeriod = 0,
                        Threshold = "threshold",
                    },
                    CreditEntitlementID = "credit_entitlement_id",
                    CreditEntitlementName = "credit_entitlement_name",
                    CreditsAmount = "credits_amount",
                    ExpiresAtRenewal = true,
                    OverageBalance = "overage_balance",
                    OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                    OverageEnabled = true,
                    ProductID = "product_id",
                    RemainingBalance = "remaining_balance",
                    RolloverEnabled = true,
                    Unit = "unit",
                    AutoTopUpPaused = true,
                    AutoTopUpRefillsThisPeriod = 0,
                    ExpiresAfterDays = 0,
                    LowBalanceThresholdPercent = 0,
                    MaxRolloverCount = 0,
                    OverageLimit = "overage_limit",
                    RolloverPercentage = 0,
                    RolloverTimeframeCount = 0,
                    RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                },
            ],
            Currency = Currency.Aed,
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            HasPaymentMethod = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            MeterCreditEntitlementCart =
            [
                new()
                {
                    CreditEntitlementID = "credit_entitlement_id",
                    MeterID = "meter_id",
                    MeterName = "meter_name",
                    MeterUnitsPerCredit = "meter_units_per_credit",
                    ProductID = "product_id",
                },
            ],
            Meters =
            [
                new()
                {
                    Currency = Currency.Aed,
                    FreeThreshold = 0,
                    MeasurementUnit = "measurement_unit",
                    MeterID = "meter_id",
                    Name = "name",
                    Description = "description",
                    PricePerUnit = "10.50",
                },
            ],
            NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            OnDemand = true,
            PauseAtNextBillingDate = true,
            PaymentFrequencyCount = 0,
            PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
            PreviousBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ProductID = "product_id",
            Quantity = 0,
            RecurringPreTaxAmount = 0,
            Status = Subscriptions::SubscriptionStatus.Pending,
            SubscriptionID = "subscription_id",
            SubscriptionPeriodCount = 0,
            SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
            TaxInclusive = true,
            TrialPeriodDays = 0,
            TrialType = Subscriptions::TrialType.None,
            CancellationComment = "cancellation_comment",
            CancellationFeedback = Subscriptions::CancellationFeedback.TooExpensive,
            CancelledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CancelledBy = new()
            {
                ActorType = Subscriptions::ActorType.Customer,
                Email = "email",
                Name = "name",
            },
            CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
            CustomFieldResponses = [new() { Key = "key", Value = "value" }],
            CustomerBusinessName = "customer_business_name",
            DiscountCyclesRemaining = 0,
            DiscountID = "discount_id",
            Discounts =
            [
                new()
                {
                    Amount = 0,
                    BusinessID = "business_id",
                    Code = "code",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    DiscountID = "discount_id",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    Position = 0,
                    PreserveOnPlanChange = true,
                    RestrictedTo = ["string"],
                    TimesUsed = 0,
                    Type = Discounts::DiscountType.Flat,
                    CyclesRemaining = 0,
                    ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Name = "name",
                    SubscriptionCycles = 0,
                    UsageLimit = 0,
                },
            ],
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PausedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentMethodID = "payment_method_id",
            PaymentTermsDays = 0,
            ResumesAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ScheduledChange = new()
            {
                ID = "id",
                Addons =
                [
                    new()
                    {
                        AddonID = "addon_id",
                        Name = "name",
                        Quantity = 0,
                    },
                ],
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentFrequencyCount = 1,
                PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                ProductID = "product_id",
                Quantity = 0,
                RecurringPreTaxAmount = 70797,
                TaxInclusive = false,
                ProductDescription = "product_description",
                ProductName = "product_name",
            },
            TaxID = "tax_id",
            TrialAmount = 0,
            TrialEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            TrialStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            UsageThresholdAmount = 0,
            UsageThresholdFailureAction = Subscriptions::UsageThresholdFailureAction.Hold,
            PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentID = "payment_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Data>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void RefundSerializationRoundtripWorks()
    {
        Data value = new Refund()
        {
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            IsPartial = true,
            IsRefundedByEthoca = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PaymentID = "payment_id",
            RefundID = "refund_id",
            Status = Refunds::RefundStatus.Succeeded,
            Amount = 0,
            Currency = Currency.Aed,
            Fee = new() { Amount = 0, Currency = Currency.Aed },
            NetworkReference = "network_reference",
            NetworkReferenceType = Refunds::RefundNetworkReferenceType.AcquirerReferenceNumber,
            NetworkReferenceUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Reason = "reason",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Data>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DisputeSerializationRoundtripWorks()
    {
        Data value = new Dispute()
        {
            AcceptedPolicies =
            [
                new()
                {
                    BrandID = "brand_id",
                    TermsOfService = "terms_of_service",
                    PrivacyPolicy = "privacy_policy",
                    RefundPolicy = "refund_policy",
                },
            ],
            Amount = "amount",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = "currency",
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            DisputeID = "dispute_id",
            DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
            DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
            PaymentID = "payment_id",
            PaymentProvider = Disputes::PaymentProvider.Stripe,
            RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DraftUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Fee = new() { Amount = 0, Currency = Currency.Aed },
            IsResolvedByRdr = true,
            Network = "network",
            NetworkReasonCode = "network_reason_code",
            Reason = "reason",
            ReasonTitle = "reason_title",
            Remarks = "remarks",
            TermsAcceptedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Data>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void LicenseKeySerializationRoundtripWorks()
    {
        Data value = new LicenseKey()
        {
            ID = "lic_123",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2024-01-01T00:00:00Z"),
            CustomerID = "cus_123",
            InstancesCount = 0,
            Key = "key",
            ProductID = "product_id",
            Source = LicenseKeys::LicenseKeySource.Auto,
            Status = LicenseKeys::LicenseKeyStatus.Active,
            ActivationsLimit = 5,
            ExpiresAt = DateTimeOffset.Parse("2024-12-31T23:59:59Z"),
            ExternalLicenseID = "external_license_id",
            PaymentID = "payment_id",
            SubscriptionID = "subscription_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Data>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void PayoutSerializationRoundtripWorks()
    {
        Data value = new Payout()
        {
            Amount = 0,
            BusinessID = "business_id",
            Chargebacks = 0,
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = Currency.Aed,
            Fee = 0,
            PaymentMethod = "payment_method",
            PayoutID = "payout_id",
            Refunds = 0,
            Status = Status.NotInitiated,
            Tax = 0,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Name = "name",
            PayoutDocumentUrl = "payout_document_url",
            Remarks = "remarks",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Data>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CreditLedgerEntrySerializationRoundtripWorks()
    {
        Data value = new CreditLedgerEntry()
        {
            ID = "id",
            Amount = "amount",
            BalanceAfter = "balance_after",
            BalanceBefore = "balance_before",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditEntitlementID = "credit_entitlement_id",
            CustomerID = "customer_id",
            IsCredit = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            OverageAfter = "overage_after",
            OverageBefore = "overage_before",
            TransactionType = Balances::TransactionType.CreditAdded,
            Description = "description",
            GrantID = "grant_id",
            ReferenceID = "reference_id",
            ReferenceType = "reference_type",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Data>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CreditBalanceLowSerializationRoundtripWorks()
    {
        Data value = new CreditBalanceLow()
        {
            AvailableBalance = "available_balance",
            BrandID = "brand_id",
            CreditEntitlementID = "credit_entitlement_id",
            CreditEntitlementName = "credit_entitlement_name",
            CustomerID = "customer_id",
            SubscriptionCreditsAmount = "subscription_credits_amount",
            SubscriptionID = "subscription_id",
            ThresholdAmount = "threshold_amount",
            ThresholdPercent = 0,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Data>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CreditAutoTopUpSerializationRoundtripWorks()
    {
        Data value = new CreditAutoTopUp()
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
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Data>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AbandonedCheckoutSerializationRoundtripWorks()
    {
        Data value = new AbandonedCheckout()
        {
            AbandonedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            AbandonmentReason = AbandonmentReason.PaymentFailed,
            BrandID = "brand_id",
            CustomerID = "customer_id",
            PaymentID = "payment_id",
            Status = AbandonedCheckoutStatus.Abandoned,
            RecoveredPaymentID = "recovered_payment_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Data>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DunningAttemptSerializationRoundtripWorks()
    {
        Data value = new DunningAttempt()
        {
            BrandID = "brand_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            Status = DunningAttemptStatus.Recovering,
            SubscriptionID = "subscription_id",
            TriggerState = TriggerState.OnHold,
            PaymentID = "payment_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Data>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void EntitlementGrantSerializationRoundtripWorks()
    {
        Data value = new EntitlementGrant()
        {
            ID = "id",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            EntitlementID = "entitlement_id",
            IntegrationType = EntitlementIntegrationType.Discord,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            Status = Grants::EntitlementGrantStatus.Pending,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DeliveredAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DigitalProductDelivery = new()
            {
                Files =
                [
                    new()
                    {
                        DownloadUrl = "download_url",
                        ExpiresIn = 0,
                        FileID = "file_id",
                        Filename = "filename",
                        ContentType = "content_type",
                        FileSize = 0,
                    },
                ],
                ExternalUrl = "external_url",
                Instructions = "instructions",
            },
            ErrorCode = "error_code",
            ErrorMessage = "error_message",
            Feature = new() { FeatureID = "feature_id", FeatureType = FeatureType.Boolean },
            LicenseKey = new()
            {
                ID = "id",
                ActivationsUsed = 0,
                Key = "key",
                Status = LicenseKeys::LicenseKeyStatus.Active,
                ActivationsLimit = 0,
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ExternalLicenseID = "external_license_id",
            },
            OAuthExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            OAuthUrl = "oauth_url",
            PaymentID = "payment_id",
            RevocationReason = "revocation_reason",
            RevokedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SubscriptionID = "subscription_id",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Data>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvoiceSerializationRoundtripWorks()
    {
        Data value = new Invoice()
        {
            AllowedActions = [Invoices::AllowedAction.Edit],
            AmountDue = 0,
            AmountPaid = 0,
            AmountRefunded = 0,
            BillingMode = Invoices::BillingMode.Normal,
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Credits = 0,
            Currency = Currency.Aed,
            Customer = new()
            {
                BillingAddress = new()
                {
                    City = "city",
                    Country = CountryCode.Af,
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                CcEmails = ["string"],
                CustomerID = "customer_id",
                Email = "email",
                TaxID = "tax_id",
            },
            DiscountIds = ["string"],
            EditableFields = [Invoices::EditableField.Customer],
            Frequency = new Invoices::OneTime(),
            InvoiceID = "invoice_id",
            Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
            RefundIds = ["string"],
            RetryCount = 0,
            ReviewRequired = true,
            RowVersion = 0,
            Status = Invoices::InvoiceStatus.Open,
            SubscriptionIds = ["string"],
            Tags = [Invoices::InvoiceTag.Refunded],
            Tax = 0,
            TotalAmount = 0,
            CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
            DueAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DunningState = Invoices::DunningState.NotStarted,
            FinalizedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            HostedUrl = "hosted_url",
            Lines =
            [
                new()
                {
                    Amount = 0,
                    Kind = Invoices::Kind.Subscription,
                    Quantity = 0,
                    Tax = 0,
                    TaxInclusive = true,
                    UnitAmount = 0,
                    AddonID = "addon_id",
                    Description = "description",
                    Name = "name",
                    PeriodEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PeriodStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PricingCaption = "pricing_caption",
                    PricingModel = AddonPricingModel.Flat,
                    ProductID = "product_id",
                    SubscriptionID = "subscription_id",
                    TaxRate = 0,
                },
            ],
            Memo = "memo",
            NextReminderAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            NextRetryAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentMethodID = "payment_method_id",
            PaymentTermsDays = 0,
            Payments =
            [
                new()
                {
                    Amount = 0,
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PaymentID = "payment_id",
                    RetryAttempt = 0,
                    Status = Payments::IntentStatus.Succeeded,
                },
            ],
            PdfUrl = "pdf_url",
            ReminderSettings = new Invoices::Snapshot()
            {
                OffsetsMinutes = [0],
                Paused = true,
                RemindersEnabled = true,
            },
            ReviewDeadline = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Data>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CheckoutSessionBlockedSerializationRoundtripWorks()
    {
        Data value = new CheckoutSessionBlocked()
        {
            CheckoutSessionID = "checkout_session_id",
            Message = "message",
            Domain = "domain",
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Data>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CheckoutSessionSerializationRoundtripWorks()
    {
        Data value = new CheckoutSession()
        {
            BillingAddress = new()
            {
                City = "city",
                Country = CountryCode.Af,
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            CheckoutSessionID = "checkout_session_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DiscountCodes = ["string"],
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Origin = Origin.Merchant,
            ProductCart =
            [
                new()
                {
                    ProductID = "product_id",
                    Quantity = 0,
                    Amount = 0,
                },
            ],
            SessionType = SessionType.OneTime,
            Status = CheckoutSessionStatus.Open,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            BillingCurrency = Currency.Aed,
            CustomerEmail = "customer_email",
            CustomerID = "customer_id",
            CustomerName = "customer_name",
            Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
            PaymentID = "payment_id",
            PaymentStatus = Payments::IntentStatus.Succeeded,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Data>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CustomerSerializationRoundtripWorks()
    {
        Data value = new Customer()
        {
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            Email = "email",
            Name = "name",
            BlockedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            BlocklistEntryID = "blocklist_entry_id",
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PhoneNumber = "phone_number",
            PreferredLocale = Locale.Ar,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Data>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ProductSerializationRoundtripWorks()
    {
        Data value = new Product()
        {
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditEntitlements =
            [
                new()
                {
                    ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    AutoTopUp = new()
                    {
                        Enabled = true,
                        Credits = "credits",
                        MaxRefillsPerPeriod = 0,
                        Threshold = "threshold",
                    },
                    CreditEntitlementID = "credit_entitlement_id",
                    CreditEntitlementName = "credit_entitlement_name",
                    CreditEntitlementUnit = "credit_entitlement_unit",
                    CreditsAmount = "credits_amount",
                    ExpiresAtRenewal = true,
                    OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                    OverageEnabled = true,
                    ProrationBehavior = Products::CbbProrationBehavior.Prorate,
                    RolloverEnabled = true,
                    TrialCreditsExpireAfterTrial = true,
                    Currency = Currency.Aed,
                    ExpiresAfterDays = 0,
                    LowBalanceThresholdPercent = 0,
                    MaxRolloverCount = 0,
                    OverageLimit = "overage_limit",
                    PricePerUnit = "price_per_unit",
                    RolloverPercentage = 0,
                    RolloverTimeframeCount = 0,
                    RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                    TrialCredits = "trial_credits",
                },
            ],
            Entitlements =
            [
                new()
                {
                    ID = "id",
                    IntegrationConfig = new IntegrationConfigResponseFeatureFlagConfig()
                    {
                        FeatureID = "feature_id",
                        FeatureType = FeatureType.Boolean,
                    },
                    IntegrationType = EntitlementIntegrationType.Discord,
                    Name = "name",
                    Description = "description",
                },
            ],
            IsRecurring = true,
            LicenseKeyEnabled = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            Price = new Products::OneTimePrice()
            {
                Currency = Currency.Aed,
                PriceValue = 0,
                Discount = 0,
                DiscountBps = 0,
                PayWhatYouWant = true,
                PurchasingPowerParity = true,
                SuggestedPrice = 0,
                TaxInclusive = true,
            },
            ProductID = "product_id",
            TaxCategory = TaxCategory.DigitalProducts,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Addons = ["string"],
            Description = "description",
            DigitalProductDelivery = new()
            {
                Files =
                [
                    new()
                    {
                        DownloadUrl = "download_url",
                        ExpiresIn = 0,
                        FileID = "file_id",
                        Filename = "filename",
                        ContentType = "content_type",
                        FileSize = 0,
                    },
                ],
                ExternalUrl = "external_url",
                Instructions = "instructions",
            },
            Image = "image",
            LicenseKeyActivationMessage = "license_key_activation_message",
            LicenseKeyActivationsLimit = 0,
            LicenseKeyDuration = new() { Count = 0, Interval = Subscriptions::TimeInterval.Day },
            Name = "name",
            PricingMode = PricingMode.ByCurrency,
            ProductCollectionID = "product_collection_id",
            ReceiptNote = "receipt_note",
            IsArchived = true,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Data>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DiscountSerializationRoundtripWorks()
    {
        Data value = new Discount()
        {
            Amount = 0,
            BusinessID = "business_id",
            Code = "code",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerEligibility = Discounts::DiscountCustomerEligibility.Any,
            DiscountID = "discount_id",
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PreserveOnPlanChange = true,
            RestrictedTo = ["string"],
            TimesUsed = 0,
            Type = Discounts::DiscountType.Flat,
            CurrencyOptions =
            [
                new()
                {
                    Currency = Currency.Aed,
                    IsDefault = true,
                    MinimumSubtotal = 0,
                    MaxAmountPossible = 0,
                },
            ],
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Name = "name",
            PerCustomerUsageLimit = 0,
            StartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SubscriptionCycles = 0,
            TimesReserved = 0,
            UsageLimit = 0,
            DeletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Data>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class PaymentTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Payment
        {
            AcceptedPolicies =
            [
                new()
                {
                    BrandID = "brand_id",
                    TermsOfService = "terms_of_service",
                    PrivacyPolicy = "privacy_policy",
                    RefundPolicy = "refund_policy",
                },
            ],
            Billing = new()
            {
                Country = CountryCode.Af,
                City = "city",
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            BrandID = "brand_id",
            BusinessID = "business_id",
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
            Disputes =
            [
                new()
                {
                    Amount = "amount",
                    BusinessID = "business_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Currency = "currency",
                    DisputeID = "dispute_id",
                    DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
                    DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
                    PaymentID = "payment_id",
                    RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Fee = new() { Amount = 0, Currency = Currency.Aed },
                    IsResolvedByRdr = true,
                    Remarks = "remarks",
                },
            ],
            IncludesUsage = true,
            IsMultiSubscription = true,
            IsUpdatePaymentMethod = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PaymentID = "payment_id",
            PaymentProvider = Payments::PaymentProvider.Stripe,
            Refunds =
            [
                new()
                {
                    BusinessID = "business_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    IsPartial = true,
                    IsRefundedByEthoca = true,
                    PaymentID = "payment_id",
                    RefundID = "refund_id",
                    Status = Refunds::RefundStatus.Succeeded,
                    Amount = 0,
                    Currency = Currency.Aed,
                    NetworkReference = "network_reference",
                    NetworkReferenceType =
                        Refunds::RefundNetworkReferenceType.AcquirerReferenceNumber,
                    NetworkReferenceUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Reason = "reason",
                },
            ],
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
            SettlementAmount = 0,
            SettlementCurrency = Currency.Aed,
            SubscriptionIds = ["string"],
            TermsAccepted = true,
            TotalAmount = 0,
            CardExpMonth = "card_exp_month",
            CardExpYear = "card_exp_year",
            CardHolderName = "card_holder_name",
            CardIssuingCountry = CountryCode.Af,
            CardLastFour = "card_last_four",
            CardNetwork = "card_network",
            CardType = "card_type",
            ChargeType = Payments::ChargeType.New,
            CheckoutSessionID = "checkout_session_id",
            CustomFieldResponses = [new() { Key = "key", Value = "value" }],
            DiscountID = "discount_id",
            Discounts =
            [
                new()
                {
                    Amount = 0,
                    BusinessID = "business_id",
                    Code = "code",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    DiscountID = "discount_id",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    Position = 0,
                    PreserveOnPlanChange = true,
                    RestrictedTo = ["string"],
                    TimesUsed = 0,
                    Type = Discounts::DiscountType.Flat,
                    CyclesRemaining = 0,
                    ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Name = "name",
                    SubscriptionCycles = 0,
                    UsageLimit = 0,
                },
            ],
            ErrorCode = "error_code",
            ErrorMessage = "error_message",
            InvoiceID = "invoice_id",
            InvoiceUrl = "invoice_url",
            PaymentLink = "payment_link",
            PaymentMethod = "payment_method",
            PaymentMethodID = "payment_method_id",
            PaymentMethodType = "payment_method_type",
            ProductCart =
            [
                new()
                {
                    ProductID = "product_id",
                    Quantity = 0,
                    Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                },
            ],
            RefundStatus = Payments::PaymentRefundStatus.Partial,
            SettlementFee = 0,
            SettlementTax = 0,
            Status = Payments::IntentStatus.Succeeded,
            SubscriptionID = "subscription_id",
            Tax = 0,
            TermsAcceptedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ThreeDSFlow = Payments::ThreeDSFlow.Challenge,
            ThreeDSStatus = Payments::ThreeDSStatus.Authenticated,
            ThreeDSVersion = "three_ds_version",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        List<Payments::AcceptedPolicy> expectedAcceptedPolicies =
        [
            new()
            {
                BrandID = "brand_id",
                TermsOfService = "terms_of_service",
                PrivacyPolicy = "privacy_policy",
                RefundPolicy = "refund_policy",
            },
        ];
        Payments::BillingAddress expectedBilling = new()
        {
            Country = CountryCode.Af,
            City = "city",
            State = "state",
            Street = "street",
            Zipcode = "zipcode",
        };
        string expectedBrandID = "brand_id";
        string expectedBusinessID = "business_id";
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
        List<Disputes::Dispute> expectedDisputes =
        [
            new()
            {
                Amount = "amount",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Currency = "currency",
                DisputeID = "dispute_id",
                DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
                DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
                PaymentID = "payment_id",
                RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Fee = new() { Amount = 0, Currency = Currency.Aed },
                IsResolvedByRdr = true,
                Remarks = "remarks",
            },
        ];
        bool expectedIncludesUsage = true;
        bool expectedIsMultiSubscription = true;
        bool expectedIsUpdatePaymentMethod = true;
        Dictionary<string, MetadataItem> expectedMetadata = new() { { "foo", "string" } };
        string expectedPaymentID = "payment_id";
        ApiEnum<string, Payments::PaymentProvider> expectedPaymentProvider =
            Payments::PaymentProvider.Stripe;
        List<Payments::RefundListItem> expectedRefunds =
        [
            new()
            {
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                IsPartial = true,
                IsRefundedByEthoca = true,
                PaymentID = "payment_id",
                RefundID = "refund_id",
                Status = Refunds::RefundStatus.Succeeded,
                Amount = 0,
                Currency = Currency.Aed,
                NetworkReference = "network_reference",
                NetworkReferenceType = Refunds::RefundNetworkReferenceType.AcquirerReferenceNumber,
                NetworkReferenceUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Reason = "reason",
            },
        ];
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
        int expectedSettlementAmount = 0;
        ApiEnum<string, Currency> expectedSettlementCurrency = Currency.Aed;
        List<string> expectedSubscriptionIds = ["string"];
        bool expectedTermsAccepted = true;
        int expectedTotalAmount = 0;
        string expectedCardExpMonth = "card_exp_month";
        string expectedCardExpYear = "card_exp_year";
        string expectedCardHolderName = "card_holder_name";
        ApiEnum<string, CountryCode> expectedCardIssuingCountry = CountryCode.Af;
        string expectedCardLastFour = "card_last_four";
        string expectedCardNetwork = "card_network";
        string expectedCardType = "card_type";
        ApiEnum<string, Payments::ChargeType> expectedChargeType = Payments::ChargeType.New;
        string expectedCheckoutSessionID = "checkout_session_id";
        List<Payments::CustomFieldResponse> expectedCustomFieldResponses =
        [
            new() { Key = "key", Value = "value" },
        ];
        string expectedDiscountID = "discount_id";
        List<Discounts::DiscountDetail> expectedDiscounts =
        [
            new()
            {
                Amount = 0,
                BusinessID = "business_id",
                Code = "code",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DiscountID = "discount_id",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                Position = 0,
                PreserveOnPlanChange = true,
                RestrictedTo = ["string"],
                TimesUsed = 0,
                Type = Discounts::DiscountType.Flat,
                CyclesRemaining = 0,
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Name = "name",
                SubscriptionCycles = 0,
                UsageLimit = 0,
            },
        ];
        string expectedErrorCode = "error_code";
        string expectedErrorMessage = "error_message";
        string expectedInvoiceID = "invoice_id";
        string expectedInvoiceUrl = "invoice_url";
        string expectedPaymentLink = "payment_link";
        string expectedPaymentMethod = "payment_method";
        string expectedPaymentMethodID = "payment_method_id";
        string expectedPaymentMethodType = "payment_method_type";
        List<Payments::ProductCart> expectedProductCart =
        [
            new()
            {
                ProductID = "product_id",
                Quantity = 0,
                Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
            },
        ];
        ApiEnum<string, Payments::PaymentRefundStatus> expectedRefundStatus =
            Payments::PaymentRefundStatus.Partial;
        long expectedSettlementFee = 0;
        int expectedSettlementTax = 0;
        ApiEnum<string, Payments::IntentStatus> expectedStatus = Payments::IntentStatus.Succeeded;
        string expectedSubscriptionID = "subscription_id";
        int expectedTax = 0;
        DateTimeOffset expectedTermsAcceptedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, Payments::ThreeDSFlow> expectedThreeDSFlow =
            Payments::ThreeDSFlow.Challenge;
        ApiEnum<string, Payments::ThreeDSStatus> expectedThreeDSStatus =
            Payments::ThreeDSStatus.Authenticated;
        string expectedThreeDSVersion = "three_ds_version";
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        JsonElement expectedPayloadType = JsonSerializer.SerializeToElement("Payment");

        Assert.Equal(expectedAcceptedPolicies.Count, model.AcceptedPolicies.Count);
        for (int i = 0; i < expectedAcceptedPolicies.Count; i++)
        {
            Assert.Equal(expectedAcceptedPolicies[i], model.AcceptedPolicies[i]);
        }
        Assert.Equal(expectedBilling, model.Billing);
        Assert.Equal(expectedBrandID, model.BrandID);
        Assert.Equal(expectedBusinessID, model.BusinessID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedCurrency, model.Currency);
        Assert.Equal(expectedCustomer, model.Customer);
        Assert.Equal(expectedDigitalProductsDelivered, model.DigitalProductsDelivered);
        Assert.Equal(expectedDisputes.Count, model.Disputes.Count);
        for (int i = 0; i < expectedDisputes.Count; i++)
        {
            Assert.Equal(expectedDisputes[i], model.Disputes[i]);
        }
        Assert.Equal(expectedIncludesUsage, model.IncludesUsage);
        Assert.Equal(expectedIsMultiSubscription, model.IsMultiSubscription);
        Assert.Equal(expectedIsUpdatePaymentMethod, model.IsUpdatePaymentMethod);
        Assert.Equal(expectedMetadata.Count, model.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(model.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.Metadata[item.Key]);
        }
        Assert.Equal(expectedPaymentID, model.PaymentID);
        Assert.Equal(expectedPaymentProvider, model.PaymentProvider);
        Assert.Equal(expectedRefunds.Count, model.Refunds.Count);
        for (int i = 0; i < expectedRefunds.Count; i++)
        {
            Assert.Equal(expectedRefunds[i], model.Refunds[i]);
        }
        Assert.Equal(expectedRetryAttempt, model.RetryAttempt);
        Assert.Equal(expectedServicePeriods.Count, model.ServicePeriods.Count);
        for (int i = 0; i < expectedServicePeriods.Count; i++)
        {
            Assert.Equal(expectedServicePeriods[i], model.ServicePeriods[i]);
        }
        Assert.Equal(expectedSettlementAmount, model.SettlementAmount);
        Assert.Equal(expectedSettlementCurrency, model.SettlementCurrency);
        Assert.Equal(expectedSubscriptionIds.Count, model.SubscriptionIds.Count);
        for (int i = 0; i < expectedSubscriptionIds.Count; i++)
        {
            Assert.Equal(expectedSubscriptionIds[i], model.SubscriptionIds[i]);
        }
        Assert.Equal(expectedTermsAccepted, model.TermsAccepted);
        Assert.Equal(expectedTotalAmount, model.TotalAmount);
        Assert.Equal(expectedCardExpMonth, model.CardExpMonth);
        Assert.Equal(expectedCardExpYear, model.CardExpYear);
        Assert.Equal(expectedCardHolderName, model.CardHolderName);
        Assert.Equal(expectedCardIssuingCountry, model.CardIssuingCountry);
        Assert.Equal(expectedCardLastFour, model.CardLastFour);
        Assert.Equal(expectedCardNetwork, model.CardNetwork);
        Assert.Equal(expectedCardType, model.CardType);
        Assert.Equal(expectedChargeType, model.ChargeType);
        Assert.Equal(expectedCheckoutSessionID, model.CheckoutSessionID);
        Assert.NotNull(model.CustomFieldResponses);
        Assert.Equal(expectedCustomFieldResponses.Count, model.CustomFieldResponses.Count);
        for (int i = 0; i < expectedCustomFieldResponses.Count; i++)
        {
            Assert.Equal(expectedCustomFieldResponses[i], model.CustomFieldResponses[i]);
        }
        Assert.Equal(expectedDiscountID, model.DiscountID);
        Assert.NotNull(model.Discounts);
        Assert.Equal(expectedDiscounts.Count, model.Discounts.Count);
        for (int i = 0; i < expectedDiscounts.Count; i++)
        {
            Assert.Equal(expectedDiscounts[i], model.Discounts[i]);
        }
        Assert.Equal(expectedErrorCode, model.ErrorCode);
        Assert.Equal(expectedErrorMessage, model.ErrorMessage);
        Assert.Equal(expectedInvoiceID, model.InvoiceID);
        Assert.Equal(expectedInvoiceUrl, model.InvoiceUrl);
        Assert.Equal(expectedPaymentLink, model.PaymentLink);
        Assert.Equal(expectedPaymentMethod, model.PaymentMethod);
        Assert.Equal(expectedPaymentMethodID, model.PaymentMethodID);
        Assert.Equal(expectedPaymentMethodType, model.PaymentMethodType);
        Assert.NotNull(model.ProductCart);
        Assert.Equal(expectedProductCart.Count, model.ProductCart.Count);
        for (int i = 0; i < expectedProductCart.Count; i++)
        {
            Assert.Equal(expectedProductCart[i], model.ProductCart[i]);
        }
        Assert.Equal(expectedRefundStatus, model.RefundStatus);
        Assert.Equal(expectedSettlementFee, model.SettlementFee);
        Assert.Equal(expectedSettlementTax, model.SettlementTax);
        Assert.Equal(expectedStatus, model.Status);
        Assert.Equal(expectedSubscriptionID, model.SubscriptionID);
        Assert.Equal(expectedTax, model.Tax);
        Assert.Equal(expectedTermsAcceptedAt, model.TermsAcceptedAt);
        Assert.Equal(expectedThreeDSFlow, model.ThreeDSFlow);
        Assert.Equal(expectedThreeDSStatus, model.ThreeDSStatus);
        Assert.Equal(expectedThreeDSVersion, model.ThreeDSVersion);
        Assert.Equal(expectedUpdatedAt, model.UpdatedAt);
        Assert.True(JsonElement.DeepEquals(expectedPayloadType, model.PayloadType));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Payment
        {
            AcceptedPolicies =
            [
                new()
                {
                    BrandID = "brand_id",
                    TermsOfService = "terms_of_service",
                    PrivacyPolicy = "privacy_policy",
                    RefundPolicy = "refund_policy",
                },
            ],
            Billing = new()
            {
                Country = CountryCode.Af,
                City = "city",
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            BrandID = "brand_id",
            BusinessID = "business_id",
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
            Disputes =
            [
                new()
                {
                    Amount = "amount",
                    BusinessID = "business_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Currency = "currency",
                    DisputeID = "dispute_id",
                    DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
                    DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
                    PaymentID = "payment_id",
                    RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Fee = new() { Amount = 0, Currency = Currency.Aed },
                    IsResolvedByRdr = true,
                    Remarks = "remarks",
                },
            ],
            IncludesUsage = true,
            IsMultiSubscription = true,
            IsUpdatePaymentMethod = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PaymentID = "payment_id",
            PaymentProvider = Payments::PaymentProvider.Stripe,
            Refunds =
            [
                new()
                {
                    BusinessID = "business_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    IsPartial = true,
                    IsRefundedByEthoca = true,
                    PaymentID = "payment_id",
                    RefundID = "refund_id",
                    Status = Refunds::RefundStatus.Succeeded,
                    Amount = 0,
                    Currency = Currency.Aed,
                    NetworkReference = "network_reference",
                    NetworkReferenceType =
                        Refunds::RefundNetworkReferenceType.AcquirerReferenceNumber,
                    NetworkReferenceUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Reason = "reason",
                },
            ],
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
            SettlementAmount = 0,
            SettlementCurrency = Currency.Aed,
            SubscriptionIds = ["string"],
            TermsAccepted = true,
            TotalAmount = 0,
            CardExpMonth = "card_exp_month",
            CardExpYear = "card_exp_year",
            CardHolderName = "card_holder_name",
            CardIssuingCountry = CountryCode.Af,
            CardLastFour = "card_last_four",
            CardNetwork = "card_network",
            CardType = "card_type",
            ChargeType = Payments::ChargeType.New,
            CheckoutSessionID = "checkout_session_id",
            CustomFieldResponses = [new() { Key = "key", Value = "value" }],
            DiscountID = "discount_id",
            Discounts =
            [
                new()
                {
                    Amount = 0,
                    BusinessID = "business_id",
                    Code = "code",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    DiscountID = "discount_id",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    Position = 0,
                    PreserveOnPlanChange = true,
                    RestrictedTo = ["string"],
                    TimesUsed = 0,
                    Type = Discounts::DiscountType.Flat,
                    CyclesRemaining = 0,
                    ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Name = "name",
                    SubscriptionCycles = 0,
                    UsageLimit = 0,
                },
            ],
            ErrorCode = "error_code",
            ErrorMessage = "error_message",
            InvoiceID = "invoice_id",
            InvoiceUrl = "invoice_url",
            PaymentLink = "payment_link",
            PaymentMethod = "payment_method",
            PaymentMethodID = "payment_method_id",
            PaymentMethodType = "payment_method_type",
            ProductCart =
            [
                new()
                {
                    ProductID = "product_id",
                    Quantity = 0,
                    Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                },
            ],
            RefundStatus = Payments::PaymentRefundStatus.Partial,
            SettlementFee = 0,
            SettlementTax = 0,
            Status = Payments::IntentStatus.Succeeded,
            SubscriptionID = "subscription_id",
            Tax = 0,
            TermsAcceptedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ThreeDSFlow = Payments::ThreeDSFlow.Challenge,
            ThreeDSStatus = Payments::ThreeDSStatus.Authenticated,
            ThreeDSVersion = "three_ds_version",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Payment>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Payment
        {
            AcceptedPolicies =
            [
                new()
                {
                    BrandID = "brand_id",
                    TermsOfService = "terms_of_service",
                    PrivacyPolicy = "privacy_policy",
                    RefundPolicy = "refund_policy",
                },
            ],
            Billing = new()
            {
                Country = CountryCode.Af,
                City = "city",
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            BrandID = "brand_id",
            BusinessID = "business_id",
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
            Disputes =
            [
                new()
                {
                    Amount = "amount",
                    BusinessID = "business_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Currency = "currency",
                    DisputeID = "dispute_id",
                    DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
                    DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
                    PaymentID = "payment_id",
                    RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Fee = new() { Amount = 0, Currency = Currency.Aed },
                    IsResolvedByRdr = true,
                    Remarks = "remarks",
                },
            ],
            IncludesUsage = true,
            IsMultiSubscription = true,
            IsUpdatePaymentMethod = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PaymentID = "payment_id",
            PaymentProvider = Payments::PaymentProvider.Stripe,
            Refunds =
            [
                new()
                {
                    BusinessID = "business_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    IsPartial = true,
                    IsRefundedByEthoca = true,
                    PaymentID = "payment_id",
                    RefundID = "refund_id",
                    Status = Refunds::RefundStatus.Succeeded,
                    Amount = 0,
                    Currency = Currency.Aed,
                    NetworkReference = "network_reference",
                    NetworkReferenceType =
                        Refunds::RefundNetworkReferenceType.AcquirerReferenceNumber,
                    NetworkReferenceUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Reason = "reason",
                },
            ],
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
            SettlementAmount = 0,
            SettlementCurrency = Currency.Aed,
            SubscriptionIds = ["string"],
            TermsAccepted = true,
            TotalAmount = 0,
            CardExpMonth = "card_exp_month",
            CardExpYear = "card_exp_year",
            CardHolderName = "card_holder_name",
            CardIssuingCountry = CountryCode.Af,
            CardLastFour = "card_last_four",
            CardNetwork = "card_network",
            CardType = "card_type",
            ChargeType = Payments::ChargeType.New,
            CheckoutSessionID = "checkout_session_id",
            CustomFieldResponses = [new() { Key = "key", Value = "value" }],
            DiscountID = "discount_id",
            Discounts =
            [
                new()
                {
                    Amount = 0,
                    BusinessID = "business_id",
                    Code = "code",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    DiscountID = "discount_id",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    Position = 0,
                    PreserveOnPlanChange = true,
                    RestrictedTo = ["string"],
                    TimesUsed = 0,
                    Type = Discounts::DiscountType.Flat,
                    CyclesRemaining = 0,
                    ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Name = "name",
                    SubscriptionCycles = 0,
                    UsageLimit = 0,
                },
            ],
            ErrorCode = "error_code",
            ErrorMessage = "error_message",
            InvoiceID = "invoice_id",
            InvoiceUrl = "invoice_url",
            PaymentLink = "payment_link",
            PaymentMethod = "payment_method",
            PaymentMethodID = "payment_method_id",
            PaymentMethodType = "payment_method_type",
            ProductCart =
            [
                new()
                {
                    ProductID = "product_id",
                    Quantity = 0,
                    Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                },
            ],
            RefundStatus = Payments::PaymentRefundStatus.Partial,
            SettlementFee = 0,
            SettlementTax = 0,
            Status = Payments::IntentStatus.Succeeded,
            SubscriptionID = "subscription_id",
            Tax = 0,
            TermsAcceptedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ThreeDSFlow = Payments::ThreeDSFlow.Challenge,
            ThreeDSStatus = Payments::ThreeDSStatus.Authenticated,
            ThreeDSVersion = "three_ds_version",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Payment>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<Payments::AcceptedPolicy> expectedAcceptedPolicies =
        [
            new()
            {
                BrandID = "brand_id",
                TermsOfService = "terms_of_service",
                PrivacyPolicy = "privacy_policy",
                RefundPolicy = "refund_policy",
            },
        ];
        Payments::BillingAddress expectedBilling = new()
        {
            Country = CountryCode.Af,
            City = "city",
            State = "state",
            Street = "street",
            Zipcode = "zipcode",
        };
        string expectedBrandID = "brand_id";
        string expectedBusinessID = "business_id";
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
        List<Disputes::Dispute> expectedDisputes =
        [
            new()
            {
                Amount = "amount",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Currency = "currency",
                DisputeID = "dispute_id",
                DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
                DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
                PaymentID = "payment_id",
                RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Fee = new() { Amount = 0, Currency = Currency.Aed },
                IsResolvedByRdr = true,
                Remarks = "remarks",
            },
        ];
        bool expectedIncludesUsage = true;
        bool expectedIsMultiSubscription = true;
        bool expectedIsUpdatePaymentMethod = true;
        Dictionary<string, MetadataItem> expectedMetadata = new() { { "foo", "string" } };
        string expectedPaymentID = "payment_id";
        ApiEnum<string, Payments::PaymentProvider> expectedPaymentProvider =
            Payments::PaymentProvider.Stripe;
        List<Payments::RefundListItem> expectedRefunds =
        [
            new()
            {
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                IsPartial = true,
                IsRefundedByEthoca = true,
                PaymentID = "payment_id",
                RefundID = "refund_id",
                Status = Refunds::RefundStatus.Succeeded,
                Amount = 0,
                Currency = Currency.Aed,
                NetworkReference = "network_reference",
                NetworkReferenceType = Refunds::RefundNetworkReferenceType.AcquirerReferenceNumber,
                NetworkReferenceUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Reason = "reason",
            },
        ];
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
        int expectedSettlementAmount = 0;
        ApiEnum<string, Currency> expectedSettlementCurrency = Currency.Aed;
        List<string> expectedSubscriptionIds = ["string"];
        bool expectedTermsAccepted = true;
        int expectedTotalAmount = 0;
        string expectedCardExpMonth = "card_exp_month";
        string expectedCardExpYear = "card_exp_year";
        string expectedCardHolderName = "card_holder_name";
        ApiEnum<string, CountryCode> expectedCardIssuingCountry = CountryCode.Af;
        string expectedCardLastFour = "card_last_four";
        string expectedCardNetwork = "card_network";
        string expectedCardType = "card_type";
        ApiEnum<string, Payments::ChargeType> expectedChargeType = Payments::ChargeType.New;
        string expectedCheckoutSessionID = "checkout_session_id";
        List<Payments::CustomFieldResponse> expectedCustomFieldResponses =
        [
            new() { Key = "key", Value = "value" },
        ];
        string expectedDiscountID = "discount_id";
        List<Discounts::DiscountDetail> expectedDiscounts =
        [
            new()
            {
                Amount = 0,
                BusinessID = "business_id",
                Code = "code",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DiscountID = "discount_id",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                Position = 0,
                PreserveOnPlanChange = true,
                RestrictedTo = ["string"],
                TimesUsed = 0,
                Type = Discounts::DiscountType.Flat,
                CyclesRemaining = 0,
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Name = "name",
                SubscriptionCycles = 0,
                UsageLimit = 0,
            },
        ];
        string expectedErrorCode = "error_code";
        string expectedErrorMessage = "error_message";
        string expectedInvoiceID = "invoice_id";
        string expectedInvoiceUrl = "invoice_url";
        string expectedPaymentLink = "payment_link";
        string expectedPaymentMethod = "payment_method";
        string expectedPaymentMethodID = "payment_method_id";
        string expectedPaymentMethodType = "payment_method_type";
        List<Payments::ProductCart> expectedProductCart =
        [
            new()
            {
                ProductID = "product_id",
                Quantity = 0,
                Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
            },
        ];
        ApiEnum<string, Payments::PaymentRefundStatus> expectedRefundStatus =
            Payments::PaymentRefundStatus.Partial;
        long expectedSettlementFee = 0;
        int expectedSettlementTax = 0;
        ApiEnum<string, Payments::IntentStatus> expectedStatus = Payments::IntentStatus.Succeeded;
        string expectedSubscriptionID = "subscription_id";
        int expectedTax = 0;
        DateTimeOffset expectedTermsAcceptedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, Payments::ThreeDSFlow> expectedThreeDSFlow =
            Payments::ThreeDSFlow.Challenge;
        ApiEnum<string, Payments::ThreeDSStatus> expectedThreeDSStatus =
            Payments::ThreeDSStatus.Authenticated;
        string expectedThreeDSVersion = "three_ds_version";
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        JsonElement expectedPayloadType = JsonSerializer.SerializeToElement("Payment");

        Assert.Equal(expectedAcceptedPolicies.Count, deserialized.AcceptedPolicies.Count);
        for (int i = 0; i < expectedAcceptedPolicies.Count; i++)
        {
            Assert.Equal(expectedAcceptedPolicies[i], deserialized.AcceptedPolicies[i]);
        }
        Assert.Equal(expectedBilling, deserialized.Billing);
        Assert.Equal(expectedBrandID, deserialized.BrandID);
        Assert.Equal(expectedBusinessID, deserialized.BusinessID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedCurrency, deserialized.Currency);
        Assert.Equal(expectedCustomer, deserialized.Customer);
        Assert.Equal(expectedDigitalProductsDelivered, deserialized.DigitalProductsDelivered);
        Assert.Equal(expectedDisputes.Count, deserialized.Disputes.Count);
        for (int i = 0; i < expectedDisputes.Count; i++)
        {
            Assert.Equal(expectedDisputes[i], deserialized.Disputes[i]);
        }
        Assert.Equal(expectedIncludesUsage, deserialized.IncludesUsage);
        Assert.Equal(expectedIsMultiSubscription, deserialized.IsMultiSubscription);
        Assert.Equal(expectedIsUpdatePaymentMethod, deserialized.IsUpdatePaymentMethod);
        Assert.Equal(expectedMetadata.Count, deserialized.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(deserialized.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.Metadata[item.Key]);
        }
        Assert.Equal(expectedPaymentID, deserialized.PaymentID);
        Assert.Equal(expectedPaymentProvider, deserialized.PaymentProvider);
        Assert.Equal(expectedRefunds.Count, deserialized.Refunds.Count);
        for (int i = 0; i < expectedRefunds.Count; i++)
        {
            Assert.Equal(expectedRefunds[i], deserialized.Refunds[i]);
        }
        Assert.Equal(expectedRetryAttempt, deserialized.RetryAttempt);
        Assert.Equal(expectedServicePeriods.Count, deserialized.ServicePeriods.Count);
        for (int i = 0; i < expectedServicePeriods.Count; i++)
        {
            Assert.Equal(expectedServicePeriods[i], deserialized.ServicePeriods[i]);
        }
        Assert.Equal(expectedSettlementAmount, deserialized.SettlementAmount);
        Assert.Equal(expectedSettlementCurrency, deserialized.SettlementCurrency);
        Assert.Equal(expectedSubscriptionIds.Count, deserialized.SubscriptionIds.Count);
        for (int i = 0; i < expectedSubscriptionIds.Count; i++)
        {
            Assert.Equal(expectedSubscriptionIds[i], deserialized.SubscriptionIds[i]);
        }
        Assert.Equal(expectedTermsAccepted, deserialized.TermsAccepted);
        Assert.Equal(expectedTotalAmount, deserialized.TotalAmount);
        Assert.Equal(expectedCardExpMonth, deserialized.CardExpMonth);
        Assert.Equal(expectedCardExpYear, deserialized.CardExpYear);
        Assert.Equal(expectedCardHolderName, deserialized.CardHolderName);
        Assert.Equal(expectedCardIssuingCountry, deserialized.CardIssuingCountry);
        Assert.Equal(expectedCardLastFour, deserialized.CardLastFour);
        Assert.Equal(expectedCardNetwork, deserialized.CardNetwork);
        Assert.Equal(expectedCardType, deserialized.CardType);
        Assert.Equal(expectedChargeType, deserialized.ChargeType);
        Assert.Equal(expectedCheckoutSessionID, deserialized.CheckoutSessionID);
        Assert.NotNull(deserialized.CustomFieldResponses);
        Assert.Equal(expectedCustomFieldResponses.Count, deserialized.CustomFieldResponses.Count);
        for (int i = 0; i < expectedCustomFieldResponses.Count; i++)
        {
            Assert.Equal(expectedCustomFieldResponses[i], deserialized.CustomFieldResponses[i]);
        }
        Assert.Equal(expectedDiscountID, deserialized.DiscountID);
        Assert.NotNull(deserialized.Discounts);
        Assert.Equal(expectedDiscounts.Count, deserialized.Discounts.Count);
        for (int i = 0; i < expectedDiscounts.Count; i++)
        {
            Assert.Equal(expectedDiscounts[i], deserialized.Discounts[i]);
        }
        Assert.Equal(expectedErrorCode, deserialized.ErrorCode);
        Assert.Equal(expectedErrorMessage, deserialized.ErrorMessage);
        Assert.Equal(expectedInvoiceID, deserialized.InvoiceID);
        Assert.Equal(expectedInvoiceUrl, deserialized.InvoiceUrl);
        Assert.Equal(expectedPaymentLink, deserialized.PaymentLink);
        Assert.Equal(expectedPaymentMethod, deserialized.PaymentMethod);
        Assert.Equal(expectedPaymentMethodID, deserialized.PaymentMethodID);
        Assert.Equal(expectedPaymentMethodType, deserialized.PaymentMethodType);
        Assert.NotNull(deserialized.ProductCart);
        Assert.Equal(expectedProductCart.Count, deserialized.ProductCart.Count);
        for (int i = 0; i < expectedProductCart.Count; i++)
        {
            Assert.Equal(expectedProductCart[i], deserialized.ProductCart[i]);
        }
        Assert.Equal(expectedRefundStatus, deserialized.RefundStatus);
        Assert.Equal(expectedSettlementFee, deserialized.SettlementFee);
        Assert.Equal(expectedSettlementTax, deserialized.SettlementTax);
        Assert.Equal(expectedStatus, deserialized.Status);
        Assert.Equal(expectedSubscriptionID, deserialized.SubscriptionID);
        Assert.Equal(expectedTax, deserialized.Tax);
        Assert.Equal(expectedTermsAcceptedAt, deserialized.TermsAcceptedAt);
        Assert.Equal(expectedThreeDSFlow, deserialized.ThreeDSFlow);
        Assert.Equal(expectedThreeDSStatus, deserialized.ThreeDSStatus);
        Assert.Equal(expectedThreeDSVersion, deserialized.ThreeDSVersion);
        Assert.Equal(expectedUpdatedAt, deserialized.UpdatedAt);
        Assert.True(JsonElement.DeepEquals(expectedPayloadType, deserialized.PayloadType));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Payment
        {
            AcceptedPolicies =
            [
                new()
                {
                    BrandID = "brand_id",
                    TermsOfService = "terms_of_service",
                    PrivacyPolicy = "privacy_policy",
                    RefundPolicy = "refund_policy",
                },
            ],
            Billing = new()
            {
                Country = CountryCode.Af,
                City = "city",
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            BrandID = "brand_id",
            BusinessID = "business_id",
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
            Disputes =
            [
                new()
                {
                    Amount = "amount",
                    BusinessID = "business_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Currency = "currency",
                    DisputeID = "dispute_id",
                    DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
                    DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
                    PaymentID = "payment_id",
                    RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Fee = new() { Amount = 0, Currency = Currency.Aed },
                    IsResolvedByRdr = true,
                    Remarks = "remarks",
                },
            ],
            IncludesUsage = true,
            IsMultiSubscription = true,
            IsUpdatePaymentMethod = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PaymentID = "payment_id",
            PaymentProvider = Payments::PaymentProvider.Stripe,
            Refunds =
            [
                new()
                {
                    BusinessID = "business_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    IsPartial = true,
                    IsRefundedByEthoca = true,
                    PaymentID = "payment_id",
                    RefundID = "refund_id",
                    Status = Refunds::RefundStatus.Succeeded,
                    Amount = 0,
                    Currency = Currency.Aed,
                    NetworkReference = "network_reference",
                    NetworkReferenceType =
                        Refunds::RefundNetworkReferenceType.AcquirerReferenceNumber,
                    NetworkReferenceUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Reason = "reason",
                },
            ],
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
            SettlementAmount = 0,
            SettlementCurrency = Currency.Aed,
            SubscriptionIds = ["string"],
            TermsAccepted = true,
            TotalAmount = 0,
            CardExpMonth = "card_exp_month",
            CardExpYear = "card_exp_year",
            CardHolderName = "card_holder_name",
            CardIssuingCountry = CountryCode.Af,
            CardLastFour = "card_last_four",
            CardNetwork = "card_network",
            CardType = "card_type",
            ChargeType = Payments::ChargeType.New,
            CheckoutSessionID = "checkout_session_id",
            CustomFieldResponses = [new() { Key = "key", Value = "value" }],
            DiscountID = "discount_id",
            Discounts =
            [
                new()
                {
                    Amount = 0,
                    BusinessID = "business_id",
                    Code = "code",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    DiscountID = "discount_id",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    Position = 0,
                    PreserveOnPlanChange = true,
                    RestrictedTo = ["string"],
                    TimesUsed = 0,
                    Type = Discounts::DiscountType.Flat,
                    CyclesRemaining = 0,
                    ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Name = "name",
                    SubscriptionCycles = 0,
                    UsageLimit = 0,
                },
            ],
            ErrorCode = "error_code",
            ErrorMessage = "error_message",
            InvoiceID = "invoice_id",
            InvoiceUrl = "invoice_url",
            PaymentLink = "payment_link",
            PaymentMethod = "payment_method",
            PaymentMethodID = "payment_method_id",
            PaymentMethodType = "payment_method_type",
            ProductCart =
            [
                new()
                {
                    ProductID = "product_id",
                    Quantity = 0,
                    Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                },
            ],
            RefundStatus = Payments::PaymentRefundStatus.Partial,
            SettlementFee = 0,
            SettlementTax = 0,
            Status = Payments::IntentStatus.Succeeded,
            SubscriptionID = "subscription_id",
            Tax = 0,
            TermsAcceptedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ThreeDSFlow = Payments::ThreeDSFlow.Challenge,
            ThreeDSStatus = Payments::ThreeDSStatus.Authenticated,
            ThreeDSVersion = "three_ds_version",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Payment
        {
            AcceptedPolicies =
            [
                new()
                {
                    BrandID = "brand_id",
                    TermsOfService = "terms_of_service",
                    PrivacyPolicy = "privacy_policy",
                    RefundPolicy = "refund_policy",
                },
            ],
            Billing = new()
            {
                Country = CountryCode.Af,
                City = "city",
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            BrandID = "brand_id",
            BusinessID = "business_id",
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
            Disputes =
            [
                new()
                {
                    Amount = "amount",
                    BusinessID = "business_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Currency = "currency",
                    DisputeID = "dispute_id",
                    DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
                    DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
                    PaymentID = "payment_id",
                    RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Fee = new() { Amount = 0, Currency = Currency.Aed },
                    IsResolvedByRdr = true,
                    Remarks = "remarks",
                },
            ],
            IncludesUsage = true,
            IsMultiSubscription = true,
            IsUpdatePaymentMethod = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PaymentID = "payment_id",
            PaymentProvider = Payments::PaymentProvider.Stripe,
            Refunds =
            [
                new()
                {
                    BusinessID = "business_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    IsPartial = true,
                    IsRefundedByEthoca = true,
                    PaymentID = "payment_id",
                    RefundID = "refund_id",
                    Status = Refunds::RefundStatus.Succeeded,
                    Amount = 0,
                    Currency = Currency.Aed,
                    NetworkReference = "network_reference",
                    NetworkReferenceType =
                        Refunds::RefundNetworkReferenceType.AcquirerReferenceNumber,
                    NetworkReferenceUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Reason = "reason",
                },
            ],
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
            SettlementAmount = 0,
            SettlementCurrency = Currency.Aed,
            SubscriptionIds = ["string"],
            TermsAccepted = true,
            TotalAmount = 0,
            CardExpMonth = "card_exp_month",
            CardExpYear = "card_exp_year",
            CardHolderName = "card_holder_name",
            CardLastFour = "card_last_four",
            CardNetwork = "card_network",
            CardType = "card_type",
            CheckoutSessionID = "checkout_session_id",
            CustomFieldResponses = [new() { Key = "key", Value = "value" }],
            DiscountID = "discount_id",
            Discounts =
            [
                new()
                {
                    Amount = 0,
                    BusinessID = "business_id",
                    Code = "code",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    DiscountID = "discount_id",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    Position = 0,
                    PreserveOnPlanChange = true,
                    RestrictedTo = ["string"],
                    TimesUsed = 0,
                    Type = Discounts::DiscountType.Flat,
                    CyclesRemaining = 0,
                    ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Name = "name",
                    SubscriptionCycles = 0,
                    UsageLimit = 0,
                },
            ],
            ErrorCode = "error_code",
            ErrorMessage = "error_message",
            InvoiceID = "invoice_id",
            InvoiceUrl = "invoice_url",
            PaymentLink = "payment_link",
            PaymentMethod = "payment_method",
            PaymentMethodID = "payment_method_id",
            PaymentMethodType = "payment_method_type",
            ProductCart =
            [
                new()
                {
                    ProductID = "product_id",
                    Quantity = 0,
                    Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                },
            ],
            SettlementFee = 0,
            SettlementTax = 0,
            SubscriptionID = "subscription_id",
            Tax = 0,
            TermsAcceptedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ThreeDSVersion = "three_ds_version",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        Assert.Null(model.CardIssuingCountry);
        Assert.False(model.RawData.ContainsKey("card_issuing_country"));
        Assert.Null(model.ChargeType);
        Assert.False(model.RawData.ContainsKey("charge_type"));
        Assert.Null(model.RefundStatus);
        Assert.False(model.RawData.ContainsKey("refund_status"));
        Assert.Null(model.Status);
        Assert.False(model.RawData.ContainsKey("status"));
        Assert.Null(model.ThreeDSFlow);
        Assert.False(model.RawData.ContainsKey("three_ds_flow"));
        Assert.Null(model.ThreeDSStatus);
        Assert.False(model.RawData.ContainsKey("three_ds_status"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Payment
        {
            AcceptedPolicies =
            [
                new()
                {
                    BrandID = "brand_id",
                    TermsOfService = "terms_of_service",
                    PrivacyPolicy = "privacy_policy",
                    RefundPolicy = "refund_policy",
                },
            ],
            Billing = new()
            {
                Country = CountryCode.Af,
                City = "city",
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            BrandID = "brand_id",
            BusinessID = "business_id",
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
            Disputes =
            [
                new()
                {
                    Amount = "amount",
                    BusinessID = "business_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Currency = "currency",
                    DisputeID = "dispute_id",
                    DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
                    DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
                    PaymentID = "payment_id",
                    RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Fee = new() { Amount = 0, Currency = Currency.Aed },
                    IsResolvedByRdr = true,
                    Remarks = "remarks",
                },
            ],
            IncludesUsage = true,
            IsMultiSubscription = true,
            IsUpdatePaymentMethod = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PaymentID = "payment_id",
            PaymentProvider = Payments::PaymentProvider.Stripe,
            Refunds =
            [
                new()
                {
                    BusinessID = "business_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    IsPartial = true,
                    IsRefundedByEthoca = true,
                    PaymentID = "payment_id",
                    RefundID = "refund_id",
                    Status = Refunds::RefundStatus.Succeeded,
                    Amount = 0,
                    Currency = Currency.Aed,
                    NetworkReference = "network_reference",
                    NetworkReferenceType =
                        Refunds::RefundNetworkReferenceType.AcquirerReferenceNumber,
                    NetworkReferenceUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Reason = "reason",
                },
            ],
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
            SettlementAmount = 0,
            SettlementCurrency = Currency.Aed,
            SubscriptionIds = ["string"],
            TermsAccepted = true,
            TotalAmount = 0,
            CardExpMonth = "card_exp_month",
            CardExpYear = "card_exp_year",
            CardHolderName = "card_holder_name",
            CardLastFour = "card_last_four",
            CardNetwork = "card_network",
            CardType = "card_type",
            CheckoutSessionID = "checkout_session_id",
            CustomFieldResponses = [new() { Key = "key", Value = "value" }],
            DiscountID = "discount_id",
            Discounts =
            [
                new()
                {
                    Amount = 0,
                    BusinessID = "business_id",
                    Code = "code",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    DiscountID = "discount_id",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    Position = 0,
                    PreserveOnPlanChange = true,
                    RestrictedTo = ["string"],
                    TimesUsed = 0,
                    Type = Discounts::DiscountType.Flat,
                    CyclesRemaining = 0,
                    ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Name = "name",
                    SubscriptionCycles = 0,
                    UsageLimit = 0,
                },
            ],
            ErrorCode = "error_code",
            ErrorMessage = "error_message",
            InvoiceID = "invoice_id",
            InvoiceUrl = "invoice_url",
            PaymentLink = "payment_link",
            PaymentMethod = "payment_method",
            PaymentMethodID = "payment_method_id",
            PaymentMethodType = "payment_method_type",
            ProductCart =
            [
                new()
                {
                    ProductID = "product_id",
                    Quantity = 0,
                    Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                },
            ],
            SettlementFee = 0,
            SettlementTax = 0,
            SubscriptionID = "subscription_id",
            Tax = 0,
            TermsAcceptedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ThreeDSVersion = "three_ds_version",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Payment
        {
            AcceptedPolicies =
            [
                new()
                {
                    BrandID = "brand_id",
                    TermsOfService = "terms_of_service",
                    PrivacyPolicy = "privacy_policy",
                    RefundPolicy = "refund_policy",
                },
            ],
            Billing = new()
            {
                Country = CountryCode.Af,
                City = "city",
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            BrandID = "brand_id",
            BusinessID = "business_id",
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
            Disputes =
            [
                new()
                {
                    Amount = "amount",
                    BusinessID = "business_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Currency = "currency",
                    DisputeID = "dispute_id",
                    DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
                    DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
                    PaymentID = "payment_id",
                    RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Fee = new() { Amount = 0, Currency = Currency.Aed },
                    IsResolvedByRdr = true,
                    Remarks = "remarks",
                },
            ],
            IncludesUsage = true,
            IsMultiSubscription = true,
            IsUpdatePaymentMethod = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PaymentID = "payment_id",
            PaymentProvider = Payments::PaymentProvider.Stripe,
            Refunds =
            [
                new()
                {
                    BusinessID = "business_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    IsPartial = true,
                    IsRefundedByEthoca = true,
                    PaymentID = "payment_id",
                    RefundID = "refund_id",
                    Status = Refunds::RefundStatus.Succeeded,
                    Amount = 0,
                    Currency = Currency.Aed,
                    NetworkReference = "network_reference",
                    NetworkReferenceType =
                        Refunds::RefundNetworkReferenceType.AcquirerReferenceNumber,
                    NetworkReferenceUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Reason = "reason",
                },
            ],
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
            SettlementAmount = 0,
            SettlementCurrency = Currency.Aed,
            SubscriptionIds = ["string"],
            TermsAccepted = true,
            TotalAmount = 0,
            CardExpMonth = "card_exp_month",
            CardExpYear = "card_exp_year",
            CardHolderName = "card_holder_name",
            CardLastFour = "card_last_four",
            CardNetwork = "card_network",
            CardType = "card_type",
            CheckoutSessionID = "checkout_session_id",
            CustomFieldResponses = [new() { Key = "key", Value = "value" }],
            DiscountID = "discount_id",
            Discounts =
            [
                new()
                {
                    Amount = 0,
                    BusinessID = "business_id",
                    Code = "code",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    DiscountID = "discount_id",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    Position = 0,
                    PreserveOnPlanChange = true,
                    RestrictedTo = ["string"],
                    TimesUsed = 0,
                    Type = Discounts::DiscountType.Flat,
                    CyclesRemaining = 0,
                    ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Name = "name",
                    SubscriptionCycles = 0,
                    UsageLimit = 0,
                },
            ],
            ErrorCode = "error_code",
            ErrorMessage = "error_message",
            InvoiceID = "invoice_id",
            InvoiceUrl = "invoice_url",
            PaymentLink = "payment_link",
            PaymentMethod = "payment_method",
            PaymentMethodID = "payment_method_id",
            PaymentMethodType = "payment_method_type",
            ProductCart =
            [
                new()
                {
                    ProductID = "product_id",
                    Quantity = 0,
                    Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                },
            ],
            SettlementFee = 0,
            SettlementTax = 0,
            SubscriptionID = "subscription_id",
            Tax = 0,
            TermsAcceptedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ThreeDSVersion = "three_ds_version",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),

            // Null should be interpreted as omitted for these properties
            CardIssuingCountry = null,
            ChargeType = null,
            RefundStatus = null,
            Status = null,
            ThreeDSFlow = null,
            ThreeDSStatus = null,
        };

        Assert.Null(model.CardIssuingCountry);
        Assert.False(model.RawData.ContainsKey("card_issuing_country"));
        Assert.Null(model.ChargeType);
        Assert.False(model.RawData.ContainsKey("charge_type"));
        Assert.Null(model.RefundStatus);
        Assert.False(model.RawData.ContainsKey("refund_status"));
        Assert.Null(model.Status);
        Assert.False(model.RawData.ContainsKey("status"));
        Assert.Null(model.ThreeDSFlow);
        Assert.False(model.RawData.ContainsKey("three_ds_flow"));
        Assert.Null(model.ThreeDSStatus);
        Assert.False(model.RawData.ContainsKey("three_ds_status"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Payment
        {
            AcceptedPolicies =
            [
                new()
                {
                    BrandID = "brand_id",
                    TermsOfService = "terms_of_service",
                    PrivacyPolicy = "privacy_policy",
                    RefundPolicy = "refund_policy",
                },
            ],
            Billing = new()
            {
                Country = CountryCode.Af,
                City = "city",
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            BrandID = "brand_id",
            BusinessID = "business_id",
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
            Disputes =
            [
                new()
                {
                    Amount = "amount",
                    BusinessID = "business_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Currency = "currency",
                    DisputeID = "dispute_id",
                    DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
                    DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
                    PaymentID = "payment_id",
                    RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Fee = new() { Amount = 0, Currency = Currency.Aed },
                    IsResolvedByRdr = true,
                    Remarks = "remarks",
                },
            ],
            IncludesUsage = true,
            IsMultiSubscription = true,
            IsUpdatePaymentMethod = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PaymentID = "payment_id",
            PaymentProvider = Payments::PaymentProvider.Stripe,
            Refunds =
            [
                new()
                {
                    BusinessID = "business_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    IsPartial = true,
                    IsRefundedByEthoca = true,
                    PaymentID = "payment_id",
                    RefundID = "refund_id",
                    Status = Refunds::RefundStatus.Succeeded,
                    Amount = 0,
                    Currency = Currency.Aed,
                    NetworkReference = "network_reference",
                    NetworkReferenceType =
                        Refunds::RefundNetworkReferenceType.AcquirerReferenceNumber,
                    NetworkReferenceUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Reason = "reason",
                },
            ],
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
            SettlementAmount = 0,
            SettlementCurrency = Currency.Aed,
            SubscriptionIds = ["string"],
            TermsAccepted = true,
            TotalAmount = 0,
            CardExpMonth = "card_exp_month",
            CardExpYear = "card_exp_year",
            CardHolderName = "card_holder_name",
            CardLastFour = "card_last_four",
            CardNetwork = "card_network",
            CardType = "card_type",
            CheckoutSessionID = "checkout_session_id",
            CustomFieldResponses = [new() { Key = "key", Value = "value" }],
            DiscountID = "discount_id",
            Discounts =
            [
                new()
                {
                    Amount = 0,
                    BusinessID = "business_id",
                    Code = "code",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    DiscountID = "discount_id",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    Position = 0,
                    PreserveOnPlanChange = true,
                    RestrictedTo = ["string"],
                    TimesUsed = 0,
                    Type = Discounts::DiscountType.Flat,
                    CyclesRemaining = 0,
                    ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Name = "name",
                    SubscriptionCycles = 0,
                    UsageLimit = 0,
                },
            ],
            ErrorCode = "error_code",
            ErrorMessage = "error_message",
            InvoiceID = "invoice_id",
            InvoiceUrl = "invoice_url",
            PaymentLink = "payment_link",
            PaymentMethod = "payment_method",
            PaymentMethodID = "payment_method_id",
            PaymentMethodType = "payment_method_type",
            ProductCart =
            [
                new()
                {
                    ProductID = "product_id",
                    Quantity = 0,
                    Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                },
            ],
            SettlementFee = 0,
            SettlementTax = 0,
            SubscriptionID = "subscription_id",
            Tax = 0,
            TermsAcceptedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ThreeDSVersion = "three_ds_version",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),

            // Null should be interpreted as omitted for these properties
            CardIssuingCountry = null,
            ChargeType = null,
            RefundStatus = null,
            Status = null,
            ThreeDSFlow = null,
            ThreeDSStatus = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Payment
        {
            AcceptedPolicies =
            [
                new()
                {
                    BrandID = "brand_id",
                    TermsOfService = "terms_of_service",
                    PrivacyPolicy = "privacy_policy",
                    RefundPolicy = "refund_policy",
                },
            ],
            Billing = new()
            {
                Country = CountryCode.Af,
                City = "city",
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            BrandID = "brand_id",
            BusinessID = "business_id",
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
            Disputes =
            [
                new()
                {
                    Amount = "amount",
                    BusinessID = "business_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Currency = "currency",
                    DisputeID = "dispute_id",
                    DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
                    DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
                    PaymentID = "payment_id",
                    RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Fee = new() { Amount = 0, Currency = Currency.Aed },
                    IsResolvedByRdr = true,
                    Remarks = "remarks",
                },
            ],
            IncludesUsage = true,
            IsMultiSubscription = true,
            IsUpdatePaymentMethod = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PaymentID = "payment_id",
            PaymentProvider = Payments::PaymentProvider.Stripe,
            Refunds =
            [
                new()
                {
                    BusinessID = "business_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    IsPartial = true,
                    IsRefundedByEthoca = true,
                    PaymentID = "payment_id",
                    RefundID = "refund_id",
                    Status = Refunds::RefundStatus.Succeeded,
                    Amount = 0,
                    Currency = Currency.Aed,
                    NetworkReference = "network_reference",
                    NetworkReferenceType =
                        Refunds::RefundNetworkReferenceType.AcquirerReferenceNumber,
                    NetworkReferenceUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Reason = "reason",
                },
            ],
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
            SettlementAmount = 0,
            SettlementCurrency = Currency.Aed,
            SubscriptionIds = ["string"],
            TermsAccepted = true,
            TotalAmount = 0,
            CardIssuingCountry = CountryCode.Af,
            ChargeType = Payments::ChargeType.New,
            RefundStatus = Payments::PaymentRefundStatus.Partial,
            Status = Payments::IntentStatus.Succeeded,
            ThreeDSFlow = Payments::ThreeDSFlow.Challenge,
            ThreeDSStatus = Payments::ThreeDSStatus.Authenticated,
        };

        Assert.Null(model.CardExpMonth);
        Assert.False(model.RawData.ContainsKey("card_exp_month"));
        Assert.Null(model.CardExpYear);
        Assert.False(model.RawData.ContainsKey("card_exp_year"));
        Assert.Null(model.CardHolderName);
        Assert.False(model.RawData.ContainsKey("card_holder_name"));
        Assert.Null(model.CardLastFour);
        Assert.False(model.RawData.ContainsKey("card_last_four"));
        Assert.Null(model.CardNetwork);
        Assert.False(model.RawData.ContainsKey("card_network"));
        Assert.Null(model.CardType);
        Assert.False(model.RawData.ContainsKey("card_type"));
        Assert.Null(model.CheckoutSessionID);
        Assert.False(model.RawData.ContainsKey("checkout_session_id"));
        Assert.Null(model.CustomFieldResponses);
        Assert.False(model.RawData.ContainsKey("custom_field_responses"));
        Assert.Null(model.DiscountID);
        Assert.False(model.RawData.ContainsKey("discount_id"));
        Assert.Null(model.Discounts);
        Assert.False(model.RawData.ContainsKey("discounts"));
        Assert.Null(model.ErrorCode);
        Assert.False(model.RawData.ContainsKey("error_code"));
        Assert.Null(model.ErrorMessage);
        Assert.False(model.RawData.ContainsKey("error_message"));
        Assert.Null(model.InvoiceID);
        Assert.False(model.RawData.ContainsKey("invoice_id"));
        Assert.Null(model.InvoiceUrl);
        Assert.False(model.RawData.ContainsKey("invoice_url"));
        Assert.Null(model.PaymentLink);
        Assert.False(model.RawData.ContainsKey("payment_link"));
        Assert.Null(model.PaymentMethod);
        Assert.False(model.RawData.ContainsKey("payment_method"));
        Assert.Null(model.PaymentMethodID);
        Assert.False(model.RawData.ContainsKey("payment_method_id"));
        Assert.Null(model.PaymentMethodType);
        Assert.False(model.RawData.ContainsKey("payment_method_type"));
        Assert.Null(model.ProductCart);
        Assert.False(model.RawData.ContainsKey("product_cart"));
        Assert.Null(model.SettlementFee);
        Assert.False(model.RawData.ContainsKey("settlement_fee"));
        Assert.Null(model.SettlementTax);
        Assert.False(model.RawData.ContainsKey("settlement_tax"));
        Assert.Null(model.SubscriptionID);
        Assert.False(model.RawData.ContainsKey("subscription_id"));
        Assert.Null(model.Tax);
        Assert.False(model.RawData.ContainsKey("tax"));
        Assert.Null(model.TermsAcceptedAt);
        Assert.False(model.RawData.ContainsKey("terms_accepted_at"));
        Assert.Null(model.ThreeDSVersion);
        Assert.False(model.RawData.ContainsKey("three_ds_version"));
        Assert.Null(model.UpdatedAt);
        Assert.False(model.RawData.ContainsKey("updated_at"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Payment
        {
            AcceptedPolicies =
            [
                new()
                {
                    BrandID = "brand_id",
                    TermsOfService = "terms_of_service",
                    PrivacyPolicy = "privacy_policy",
                    RefundPolicy = "refund_policy",
                },
            ],
            Billing = new()
            {
                Country = CountryCode.Af,
                City = "city",
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            BrandID = "brand_id",
            BusinessID = "business_id",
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
            Disputes =
            [
                new()
                {
                    Amount = "amount",
                    BusinessID = "business_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Currency = "currency",
                    DisputeID = "dispute_id",
                    DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
                    DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
                    PaymentID = "payment_id",
                    RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Fee = new() { Amount = 0, Currency = Currency.Aed },
                    IsResolvedByRdr = true,
                    Remarks = "remarks",
                },
            ],
            IncludesUsage = true,
            IsMultiSubscription = true,
            IsUpdatePaymentMethod = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PaymentID = "payment_id",
            PaymentProvider = Payments::PaymentProvider.Stripe,
            Refunds =
            [
                new()
                {
                    BusinessID = "business_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    IsPartial = true,
                    IsRefundedByEthoca = true,
                    PaymentID = "payment_id",
                    RefundID = "refund_id",
                    Status = Refunds::RefundStatus.Succeeded,
                    Amount = 0,
                    Currency = Currency.Aed,
                    NetworkReference = "network_reference",
                    NetworkReferenceType =
                        Refunds::RefundNetworkReferenceType.AcquirerReferenceNumber,
                    NetworkReferenceUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Reason = "reason",
                },
            ],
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
            SettlementAmount = 0,
            SettlementCurrency = Currency.Aed,
            SubscriptionIds = ["string"],
            TermsAccepted = true,
            TotalAmount = 0,
            CardIssuingCountry = CountryCode.Af,
            ChargeType = Payments::ChargeType.New,
            RefundStatus = Payments::PaymentRefundStatus.Partial,
            Status = Payments::IntentStatus.Succeeded,
            ThreeDSFlow = Payments::ThreeDSFlow.Challenge,
            ThreeDSStatus = Payments::ThreeDSStatus.Authenticated,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Payment
        {
            AcceptedPolicies =
            [
                new()
                {
                    BrandID = "brand_id",
                    TermsOfService = "terms_of_service",
                    PrivacyPolicy = "privacy_policy",
                    RefundPolicy = "refund_policy",
                },
            ],
            Billing = new()
            {
                Country = CountryCode.Af,
                City = "city",
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            BrandID = "brand_id",
            BusinessID = "business_id",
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
            Disputes =
            [
                new()
                {
                    Amount = "amount",
                    BusinessID = "business_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Currency = "currency",
                    DisputeID = "dispute_id",
                    DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
                    DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
                    PaymentID = "payment_id",
                    RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Fee = new() { Amount = 0, Currency = Currency.Aed },
                    IsResolvedByRdr = true,
                    Remarks = "remarks",
                },
            ],
            IncludesUsage = true,
            IsMultiSubscription = true,
            IsUpdatePaymentMethod = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PaymentID = "payment_id",
            PaymentProvider = Payments::PaymentProvider.Stripe,
            Refunds =
            [
                new()
                {
                    BusinessID = "business_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    IsPartial = true,
                    IsRefundedByEthoca = true,
                    PaymentID = "payment_id",
                    RefundID = "refund_id",
                    Status = Refunds::RefundStatus.Succeeded,
                    Amount = 0,
                    Currency = Currency.Aed,
                    NetworkReference = "network_reference",
                    NetworkReferenceType =
                        Refunds::RefundNetworkReferenceType.AcquirerReferenceNumber,
                    NetworkReferenceUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Reason = "reason",
                },
            ],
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
            SettlementAmount = 0,
            SettlementCurrency = Currency.Aed,
            SubscriptionIds = ["string"],
            TermsAccepted = true,
            TotalAmount = 0,
            CardIssuingCountry = CountryCode.Af,
            ChargeType = Payments::ChargeType.New,
            RefundStatus = Payments::PaymentRefundStatus.Partial,
            Status = Payments::IntentStatus.Succeeded,
            ThreeDSFlow = Payments::ThreeDSFlow.Challenge,
            ThreeDSStatus = Payments::ThreeDSStatus.Authenticated,

            CardExpMonth = null,
            CardExpYear = null,
            CardHolderName = null,
            CardLastFour = null,
            CardNetwork = null,
            CardType = null,
            CheckoutSessionID = null,
            CustomFieldResponses = null,
            DiscountID = null,
            Discounts = null,
            ErrorCode = null,
            ErrorMessage = null,
            InvoiceID = null,
            InvoiceUrl = null,
            PaymentLink = null,
            PaymentMethod = null,
            PaymentMethodID = null,
            PaymentMethodType = null,
            ProductCart = null,
            SettlementFee = null,
            SettlementTax = null,
            SubscriptionID = null,
            Tax = null,
            TermsAcceptedAt = null,
            ThreeDSVersion = null,
            UpdatedAt = null,
        };

        Assert.Null(model.CardExpMonth);
        Assert.True(model.RawData.ContainsKey("card_exp_month"));
        Assert.Null(model.CardExpYear);
        Assert.True(model.RawData.ContainsKey("card_exp_year"));
        Assert.Null(model.CardHolderName);
        Assert.True(model.RawData.ContainsKey("card_holder_name"));
        Assert.Null(model.CardLastFour);
        Assert.True(model.RawData.ContainsKey("card_last_four"));
        Assert.Null(model.CardNetwork);
        Assert.True(model.RawData.ContainsKey("card_network"));
        Assert.Null(model.CardType);
        Assert.True(model.RawData.ContainsKey("card_type"));
        Assert.Null(model.CheckoutSessionID);
        Assert.True(model.RawData.ContainsKey("checkout_session_id"));
        Assert.Null(model.CustomFieldResponses);
        Assert.True(model.RawData.ContainsKey("custom_field_responses"));
        Assert.Null(model.DiscountID);
        Assert.True(model.RawData.ContainsKey("discount_id"));
        Assert.Null(model.Discounts);
        Assert.True(model.RawData.ContainsKey("discounts"));
        Assert.Null(model.ErrorCode);
        Assert.True(model.RawData.ContainsKey("error_code"));
        Assert.Null(model.ErrorMessage);
        Assert.True(model.RawData.ContainsKey("error_message"));
        Assert.Null(model.InvoiceID);
        Assert.True(model.RawData.ContainsKey("invoice_id"));
        Assert.Null(model.InvoiceUrl);
        Assert.True(model.RawData.ContainsKey("invoice_url"));
        Assert.Null(model.PaymentLink);
        Assert.True(model.RawData.ContainsKey("payment_link"));
        Assert.Null(model.PaymentMethod);
        Assert.True(model.RawData.ContainsKey("payment_method"));
        Assert.Null(model.PaymentMethodID);
        Assert.True(model.RawData.ContainsKey("payment_method_id"));
        Assert.Null(model.PaymentMethodType);
        Assert.True(model.RawData.ContainsKey("payment_method_type"));
        Assert.Null(model.ProductCart);
        Assert.True(model.RawData.ContainsKey("product_cart"));
        Assert.Null(model.SettlementFee);
        Assert.True(model.RawData.ContainsKey("settlement_fee"));
        Assert.Null(model.SettlementTax);
        Assert.True(model.RawData.ContainsKey("settlement_tax"));
        Assert.Null(model.SubscriptionID);
        Assert.True(model.RawData.ContainsKey("subscription_id"));
        Assert.Null(model.Tax);
        Assert.True(model.RawData.ContainsKey("tax"));
        Assert.Null(model.TermsAcceptedAt);
        Assert.True(model.RawData.ContainsKey("terms_accepted_at"));
        Assert.Null(model.ThreeDSVersion);
        Assert.True(model.RawData.ContainsKey("three_ds_version"));
        Assert.Null(model.UpdatedAt);
        Assert.True(model.RawData.ContainsKey("updated_at"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Payment
        {
            AcceptedPolicies =
            [
                new()
                {
                    BrandID = "brand_id",
                    TermsOfService = "terms_of_service",
                    PrivacyPolicy = "privacy_policy",
                    RefundPolicy = "refund_policy",
                },
            ],
            Billing = new()
            {
                Country = CountryCode.Af,
                City = "city",
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            BrandID = "brand_id",
            BusinessID = "business_id",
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
            Disputes =
            [
                new()
                {
                    Amount = "amount",
                    BusinessID = "business_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Currency = "currency",
                    DisputeID = "dispute_id",
                    DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
                    DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
                    PaymentID = "payment_id",
                    RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Fee = new() { Amount = 0, Currency = Currency.Aed },
                    IsResolvedByRdr = true,
                    Remarks = "remarks",
                },
            ],
            IncludesUsage = true,
            IsMultiSubscription = true,
            IsUpdatePaymentMethod = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PaymentID = "payment_id",
            PaymentProvider = Payments::PaymentProvider.Stripe,
            Refunds =
            [
                new()
                {
                    BusinessID = "business_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    IsPartial = true,
                    IsRefundedByEthoca = true,
                    PaymentID = "payment_id",
                    RefundID = "refund_id",
                    Status = Refunds::RefundStatus.Succeeded,
                    Amount = 0,
                    Currency = Currency.Aed,
                    NetworkReference = "network_reference",
                    NetworkReferenceType =
                        Refunds::RefundNetworkReferenceType.AcquirerReferenceNumber,
                    NetworkReferenceUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Reason = "reason",
                },
            ],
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
            SettlementAmount = 0,
            SettlementCurrency = Currency.Aed,
            SubscriptionIds = ["string"],
            TermsAccepted = true,
            TotalAmount = 0,
            CardIssuingCountry = CountryCode.Af,
            ChargeType = Payments::ChargeType.New,
            RefundStatus = Payments::PaymentRefundStatus.Partial,
            Status = Payments::IntentStatus.Succeeded,
            ThreeDSFlow = Payments::ThreeDSFlow.Challenge,
            ThreeDSStatus = Payments::ThreeDSStatus.Authenticated,

            CardExpMonth = null,
            CardExpYear = null,
            CardHolderName = null,
            CardLastFour = null,
            CardNetwork = null,
            CardType = null,
            CheckoutSessionID = null,
            CustomFieldResponses = null,
            DiscountID = null,
            Discounts = null,
            ErrorCode = null,
            ErrorMessage = null,
            InvoiceID = null,
            InvoiceUrl = null,
            PaymentLink = null,
            PaymentMethod = null,
            PaymentMethodID = null,
            PaymentMethodType = null,
            ProductCart = null,
            SettlementFee = null,
            SettlementTax = null,
            SubscriptionID = null,
            Tax = null,
            TermsAcceptedAt = null,
            ThreeDSVersion = null,
            UpdatedAt = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Payment
        {
            AcceptedPolicies =
            [
                new()
                {
                    BrandID = "brand_id",
                    TermsOfService = "terms_of_service",
                    PrivacyPolicy = "privacy_policy",
                    RefundPolicy = "refund_policy",
                },
            ],
            Billing = new()
            {
                Country = CountryCode.Af,
                City = "city",
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            BrandID = "brand_id",
            BusinessID = "business_id",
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
            Disputes =
            [
                new()
                {
                    Amount = "amount",
                    BusinessID = "business_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Currency = "currency",
                    DisputeID = "dispute_id",
                    DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
                    DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
                    PaymentID = "payment_id",
                    RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Fee = new() { Amount = 0, Currency = Currency.Aed },
                    IsResolvedByRdr = true,
                    Remarks = "remarks",
                },
            ],
            IncludesUsage = true,
            IsMultiSubscription = true,
            IsUpdatePaymentMethod = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PaymentID = "payment_id",
            PaymentProvider = Payments::PaymentProvider.Stripe,
            Refunds =
            [
                new()
                {
                    BusinessID = "business_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    IsPartial = true,
                    IsRefundedByEthoca = true,
                    PaymentID = "payment_id",
                    RefundID = "refund_id",
                    Status = Refunds::RefundStatus.Succeeded,
                    Amount = 0,
                    Currency = Currency.Aed,
                    NetworkReference = "network_reference",
                    NetworkReferenceType =
                        Refunds::RefundNetworkReferenceType.AcquirerReferenceNumber,
                    NetworkReferenceUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Reason = "reason",
                },
            ],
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
            SettlementAmount = 0,
            SettlementCurrency = Currency.Aed,
            SubscriptionIds = ["string"],
            TermsAccepted = true,
            TotalAmount = 0,
            CardExpMonth = "card_exp_month",
            CardExpYear = "card_exp_year",
            CardHolderName = "card_holder_name",
            CardIssuingCountry = CountryCode.Af,
            CardLastFour = "card_last_four",
            CardNetwork = "card_network",
            CardType = "card_type",
            ChargeType = Payments::ChargeType.New,
            CheckoutSessionID = "checkout_session_id",
            CustomFieldResponses = [new() { Key = "key", Value = "value" }],
            DiscountID = "discount_id",
            Discounts =
            [
                new()
                {
                    Amount = 0,
                    BusinessID = "business_id",
                    Code = "code",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    DiscountID = "discount_id",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    Position = 0,
                    PreserveOnPlanChange = true,
                    RestrictedTo = ["string"],
                    TimesUsed = 0,
                    Type = Discounts::DiscountType.Flat,
                    CyclesRemaining = 0,
                    ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Name = "name",
                    SubscriptionCycles = 0,
                    UsageLimit = 0,
                },
            ],
            ErrorCode = "error_code",
            ErrorMessage = "error_message",
            InvoiceID = "invoice_id",
            InvoiceUrl = "invoice_url",
            PaymentLink = "payment_link",
            PaymentMethod = "payment_method",
            PaymentMethodID = "payment_method_id",
            PaymentMethodType = "payment_method_type",
            ProductCart =
            [
                new()
                {
                    ProductID = "product_id",
                    Quantity = 0,
                    Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                },
            ],
            RefundStatus = Payments::PaymentRefundStatus.Partial,
            SettlementFee = 0,
            SettlementTax = 0,
            Status = Payments::IntentStatus.Succeeded,
            SubscriptionID = "subscription_id",
            Tax = 0,
            TermsAcceptedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ThreeDSFlow = Payments::ThreeDSFlow.Challenge,
            ThreeDSStatus = Payments::ThreeDSStatus.Authenticated,
            ThreeDSVersion = "three_ds_version",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        Payment copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class SubscriptionTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Subscription
        {
            Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
            Billing = new()
            {
                Country = CountryCode.Af,
                City = "city",
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            BillingMode = Subscriptions::BillingMode.Normal,
            BrandID = "brand_id",
            CancelAtNextBillingDate = true,
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditEntitlementCart =
            [
                new()
                {
                    AutoTopUp = new()
                    {
                        Enabled = true,
                        Credits = "credits",
                        MaxRefillsPerPeriod = 0,
                        Threshold = "threshold",
                    },
                    CreditEntitlementID = "credit_entitlement_id",
                    CreditEntitlementName = "credit_entitlement_name",
                    CreditsAmount = "credits_amount",
                    ExpiresAtRenewal = true,
                    OverageBalance = "overage_balance",
                    OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                    OverageEnabled = true,
                    ProductID = "product_id",
                    RemainingBalance = "remaining_balance",
                    RolloverEnabled = true,
                    Unit = "unit",
                    AutoTopUpPaused = true,
                    AutoTopUpRefillsThisPeriod = 0,
                    ExpiresAfterDays = 0,
                    LowBalanceThresholdPercent = 0,
                    MaxRolloverCount = 0,
                    OverageLimit = "overage_limit",
                    RolloverPercentage = 0,
                    RolloverTimeframeCount = 0,
                    RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                },
            ],
            Currency = Currency.Aed,
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            HasPaymentMethod = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            MeterCreditEntitlementCart =
            [
                new()
                {
                    CreditEntitlementID = "credit_entitlement_id",
                    MeterID = "meter_id",
                    MeterName = "meter_name",
                    MeterUnitsPerCredit = "meter_units_per_credit",
                    ProductID = "product_id",
                },
            ],
            Meters =
            [
                new()
                {
                    Currency = Currency.Aed,
                    FreeThreshold = 0,
                    MeasurementUnit = "measurement_unit",
                    MeterID = "meter_id",
                    Name = "name",
                    Description = "description",
                    PricePerUnit = "10.50",
                },
            ],
            NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            OnDemand = true,
            PauseAtNextBillingDate = true,
            PaymentFrequencyCount = 0,
            PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
            PreviousBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ProductID = "product_id",
            Quantity = 0,
            RecurringPreTaxAmount = 0,
            Status = Subscriptions::SubscriptionStatus.Pending,
            SubscriptionID = "subscription_id",
            SubscriptionPeriodCount = 0,
            SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
            TaxInclusive = true,
            TrialPeriodDays = 0,
            TrialType = Subscriptions::TrialType.None,
            CancellationComment = "cancellation_comment",
            CancellationFeedback = Subscriptions::CancellationFeedback.TooExpensive,
            CancelledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CancelledBy = new()
            {
                ActorType = Subscriptions::ActorType.Customer,
                Email = "email",
                Name = "name",
            },
            CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
            CustomFieldResponses = [new() { Key = "key", Value = "value" }],
            CustomerBusinessName = "customer_business_name",
            DiscountCyclesRemaining = 0,
            DiscountID = "discount_id",
            Discounts =
            [
                new()
                {
                    Amount = 0,
                    BusinessID = "business_id",
                    Code = "code",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    DiscountID = "discount_id",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    Position = 0,
                    PreserveOnPlanChange = true,
                    RestrictedTo = ["string"],
                    TimesUsed = 0,
                    Type = Discounts::DiscountType.Flat,
                    CyclesRemaining = 0,
                    ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Name = "name",
                    SubscriptionCycles = 0,
                    UsageLimit = 0,
                },
            ],
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PausedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentMethodID = "payment_method_id",
            PaymentTermsDays = 0,
            ResumesAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ScheduledChange = new()
            {
                ID = "id",
                Addons =
                [
                    new()
                    {
                        AddonID = "addon_id",
                        Name = "name",
                        Quantity = 0,
                    },
                ],
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentFrequencyCount = 1,
                PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                ProductID = "product_id",
                Quantity = 0,
                RecurringPreTaxAmount = 70797,
                TaxInclusive = false,
                ProductDescription = "product_description",
                ProductName = "product_name",
            },
            TaxID = "tax_id",
            TrialAmount = 0,
            TrialEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            TrialStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            UsageThresholdAmount = 0,
            UsageThresholdFailureAction = Subscriptions::UsageThresholdFailureAction.Hold,
            PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentID = "payment_id",
        };

        List<Subscriptions::AddonCartResponseItem> expectedAddons =
        [
            new() { AddonID = "addon_id", Quantity = 0 },
        ];
        Payments::BillingAddress expectedBilling = new()
        {
            Country = CountryCode.Af,
            City = "city",
            State = "state",
            Street = "street",
            Zipcode = "zipcode",
        };
        ApiEnum<string, Subscriptions::BillingMode> expectedBillingMode =
            Subscriptions::BillingMode.Normal;
        string expectedBrandID = "brand_id";
        bool expectedCancelAtNextBillingDate = true;
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        List<Subscriptions::CreditEntitlementCartResponse> expectedCreditEntitlementCart =
        [
            new()
            {
                AutoTopUp = new()
                {
                    Enabled = true,
                    Credits = "credits",
                    MaxRefillsPerPeriod = 0,
                    Threshold = "threshold",
                },
                CreditEntitlementID = "credit_entitlement_id",
                CreditEntitlementName = "credit_entitlement_name",
                CreditsAmount = "credits_amount",
                ExpiresAtRenewal = true,
                OverageBalance = "overage_balance",
                OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                OverageEnabled = true,
                ProductID = "product_id",
                RemainingBalance = "remaining_balance",
                RolloverEnabled = true,
                Unit = "unit",
                AutoTopUpPaused = true,
                AutoTopUpRefillsThisPeriod = 0,
                ExpiresAfterDays = 0,
                LowBalanceThresholdPercent = 0,
                MaxRolloverCount = 0,
                OverageLimit = "overage_limit",
                RolloverPercentage = 0,
                RolloverTimeframeCount = 0,
                RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
            },
        ];
        ApiEnum<string, Currency> expectedCurrency = Currency.Aed;
        Payments::CustomerLimitedDetails expectedCustomer = new()
        {
            CustomerID = "customer_id",
            Email = "email",
            Name = "name",
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PhoneNumber = "phone_number",
        };
        bool expectedHasPaymentMethod = true;
        Dictionary<string, MetadataItem> expectedMetadata = new() { { "foo", "string" } };
        List<Subscriptions::MeterCreditEntitlementCartResponse> expectedMeterCreditEntitlementCart =
        [
            new()
            {
                CreditEntitlementID = "credit_entitlement_id",
                MeterID = "meter_id",
                MeterName = "meter_name",
                MeterUnitsPerCredit = "meter_units_per_credit",
                ProductID = "product_id",
            },
        ];
        List<Subscriptions::MeterCartResponseItem> expectedMeters =
        [
            new()
            {
                Currency = Currency.Aed,
                FreeThreshold = 0,
                MeasurementUnit = "measurement_unit",
                MeterID = "meter_id",
                Name = "name",
                Description = "description",
                PricePerUnit = "10.50",
            },
        ];
        DateTimeOffset expectedNextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        bool expectedOnDemand = true;
        bool expectedPauseAtNextBillingDate = true;
        int expectedPaymentFrequencyCount = 0;
        ApiEnum<string, Subscriptions::TimeInterval> expectedPaymentFrequencyInterval =
            Subscriptions::TimeInterval.Day;
        DateTimeOffset expectedPreviousBillingDate = DateTimeOffset.Parse(
            "2019-12-27T18:11:19.117Z"
        );
        string expectedProductID = "product_id";
        int expectedQuantity = 0;
        int expectedRecurringPreTaxAmount = 0;
        ApiEnum<string, Subscriptions::SubscriptionStatus> expectedStatus =
            Subscriptions::SubscriptionStatus.Pending;
        string expectedSubscriptionID = "subscription_id";
        int expectedSubscriptionPeriodCount = 0;
        ApiEnum<string, Subscriptions::TimeInterval> expectedSubscriptionPeriodInterval =
            Subscriptions::TimeInterval.Day;
        bool expectedTaxInclusive = true;
        int expectedTrialPeriodDays = 0;
        ApiEnum<string, Subscriptions::TrialType> expectedTrialType = Subscriptions::TrialType.None;
        string expectedCancellationComment = "cancellation_comment";
        ApiEnum<string, Subscriptions::CancellationFeedback> expectedCancellationFeedback =
            Subscriptions::CancellationFeedback.TooExpensive;
        DateTimeOffset expectedCancelledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        Subscriptions::SubscriptionCancelledBy expectedCancelledBy = new()
        {
            ActorType = Subscriptions::ActorType.Customer,
            Email = "email",
            Name = "name",
        };
        ApiEnum<string, Invoices::InvoiceCollectionMethod> expectedCollectionMethod =
            Invoices::InvoiceCollectionMethod.AutoCharge;
        List<Payments::CustomFieldResponse> expectedCustomFieldResponses =
        [
            new() { Key = "key", Value = "value" },
        ];
        string expectedCustomerBusinessName = "customer_business_name";
        int expectedDiscountCyclesRemaining = 0;
        string expectedDiscountID = "discount_id";
        List<Discounts::DiscountDetail> expectedDiscounts =
        [
            new()
            {
                Amount = 0,
                BusinessID = "business_id",
                Code = "code",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DiscountID = "discount_id",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                Position = 0,
                PreserveOnPlanChange = true,
                RestrictedTo = ["string"],
                TimesUsed = 0,
                Type = Discounts::DiscountType.Flat,
                CyclesRemaining = 0,
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Name = "name",
                SubscriptionCycles = 0,
                UsageLimit = 0,
            },
        ];
        DateTimeOffset expectedExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        DateTimeOffset expectedPausedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedPaymentMethodID = "payment_method_id";
        int expectedPaymentTermsDays = 0;
        DateTimeOffset expectedResumesAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        Subscriptions::ScheduledPlanChange expectedScheduledChange = new()
        {
            ID = "id",
            Addons =
            [
                new()
                {
                    AddonID = "addon_id",
                    Name = "name",
                    Quantity = 0,
                },
            ],
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentFrequencyCount = 1,
            PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
            ProductID = "product_id",
            Quantity = 0,
            RecurringPreTaxAmount = 70797,
            TaxInclusive = false,
            ProductDescription = "product_description",
            ProductName = "product_name",
        };
        string expectedTaxID = "tax_id";
        int expectedTrialAmount = 0;
        DateTimeOffset expectedTrialEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        DateTimeOffset expectedTrialStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        long expectedUsageThresholdAmount = 0;
        ApiEnum<
            string,
            Subscriptions::UsageThresholdFailureAction
        > expectedUsageThresholdFailureAction = Subscriptions::UsageThresholdFailureAction.Hold;
        JsonElement expectedPayloadType = JsonSerializer.SerializeToElement("Subscription");
        DateTimeOffset expectedPastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedPaymentID = "payment_id";

        Assert.Equal(expectedAddons.Count, model.Addons.Count);
        for (int i = 0; i < expectedAddons.Count; i++)
        {
            Assert.Equal(expectedAddons[i], model.Addons[i]);
        }
        Assert.Equal(expectedBilling, model.Billing);
        Assert.Equal(expectedBillingMode, model.BillingMode);
        Assert.Equal(expectedBrandID, model.BrandID);
        Assert.Equal(expectedCancelAtNextBillingDate, model.CancelAtNextBillingDate);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedCreditEntitlementCart.Count, model.CreditEntitlementCart.Count);
        for (int i = 0; i < expectedCreditEntitlementCart.Count; i++)
        {
            Assert.Equal(expectedCreditEntitlementCart[i], model.CreditEntitlementCart[i]);
        }
        Assert.Equal(expectedCurrency, model.Currency);
        Assert.Equal(expectedCustomer, model.Customer);
        Assert.Equal(expectedHasPaymentMethod, model.HasPaymentMethod);
        Assert.Equal(expectedMetadata.Count, model.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(model.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.Metadata[item.Key]);
        }
        Assert.Equal(
            expectedMeterCreditEntitlementCart.Count,
            model.MeterCreditEntitlementCart.Count
        );
        for (int i = 0; i < expectedMeterCreditEntitlementCart.Count; i++)
        {
            Assert.Equal(
                expectedMeterCreditEntitlementCart[i],
                model.MeterCreditEntitlementCart[i]
            );
        }
        Assert.Equal(expectedMeters.Count, model.Meters.Count);
        for (int i = 0; i < expectedMeters.Count; i++)
        {
            Assert.Equal(expectedMeters[i], model.Meters[i]);
        }
        Assert.Equal(expectedNextBillingDate, model.NextBillingDate);
        Assert.Equal(expectedOnDemand, model.OnDemand);
        Assert.Equal(expectedPauseAtNextBillingDate, model.PauseAtNextBillingDate);
        Assert.Equal(expectedPaymentFrequencyCount, model.PaymentFrequencyCount);
        Assert.Equal(expectedPaymentFrequencyInterval, model.PaymentFrequencyInterval);
        Assert.Equal(expectedPreviousBillingDate, model.PreviousBillingDate);
        Assert.Equal(expectedProductID, model.ProductID);
        Assert.Equal(expectedQuantity, model.Quantity);
        Assert.Equal(expectedRecurringPreTaxAmount, model.RecurringPreTaxAmount);
        Assert.Equal(expectedStatus, model.Status);
        Assert.Equal(expectedSubscriptionID, model.SubscriptionID);
        Assert.Equal(expectedSubscriptionPeriodCount, model.SubscriptionPeriodCount);
        Assert.Equal(expectedSubscriptionPeriodInterval, model.SubscriptionPeriodInterval);
        Assert.Equal(expectedTaxInclusive, model.TaxInclusive);
        Assert.Equal(expectedTrialPeriodDays, model.TrialPeriodDays);
        Assert.Equal(expectedTrialType, model.TrialType);
        Assert.Equal(expectedCancellationComment, model.CancellationComment);
        Assert.Equal(expectedCancellationFeedback, model.CancellationFeedback);
        Assert.Equal(expectedCancelledAt, model.CancelledAt);
        Assert.Equal(expectedCancelledBy, model.CancelledBy);
        Assert.Equal(expectedCollectionMethod, model.CollectionMethod);
        Assert.NotNull(model.CustomFieldResponses);
        Assert.Equal(expectedCustomFieldResponses.Count, model.CustomFieldResponses.Count);
        for (int i = 0; i < expectedCustomFieldResponses.Count; i++)
        {
            Assert.Equal(expectedCustomFieldResponses[i], model.CustomFieldResponses[i]);
        }
        Assert.Equal(expectedCustomerBusinessName, model.CustomerBusinessName);
        Assert.Equal(expectedDiscountCyclesRemaining, model.DiscountCyclesRemaining);
        Assert.Equal(expectedDiscountID, model.DiscountID);
        Assert.NotNull(model.Discounts);
        Assert.Equal(expectedDiscounts.Count, model.Discounts.Count);
        for (int i = 0; i < expectedDiscounts.Count; i++)
        {
            Assert.Equal(expectedDiscounts[i], model.Discounts[i]);
        }
        Assert.Equal(expectedExpiresAt, model.ExpiresAt);
        Assert.Equal(expectedPausedAt, model.PausedAt);
        Assert.Equal(expectedPaymentMethodID, model.PaymentMethodID);
        Assert.Equal(expectedPaymentTermsDays, model.PaymentTermsDays);
        Assert.Equal(expectedResumesAt, model.ResumesAt);
        Assert.Equal(expectedScheduledChange, model.ScheduledChange);
        Assert.Equal(expectedTaxID, model.TaxID);
        Assert.Equal(expectedTrialAmount, model.TrialAmount);
        Assert.Equal(expectedTrialEnd, model.TrialEnd);
        Assert.Equal(expectedTrialStart, model.TrialStart);
        Assert.Equal(expectedUsageThresholdAmount, model.UsageThresholdAmount);
        Assert.Equal(expectedUsageThresholdFailureAction, model.UsageThresholdFailureAction);
        Assert.True(JsonElement.DeepEquals(expectedPayloadType, model.PayloadType));
        Assert.Equal(expectedPastDueEndsAt, model.PastDueEndsAt);
        Assert.Equal(expectedPaymentID, model.PaymentID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Subscription
        {
            Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
            Billing = new()
            {
                Country = CountryCode.Af,
                City = "city",
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            BillingMode = Subscriptions::BillingMode.Normal,
            BrandID = "brand_id",
            CancelAtNextBillingDate = true,
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditEntitlementCart =
            [
                new()
                {
                    AutoTopUp = new()
                    {
                        Enabled = true,
                        Credits = "credits",
                        MaxRefillsPerPeriod = 0,
                        Threshold = "threshold",
                    },
                    CreditEntitlementID = "credit_entitlement_id",
                    CreditEntitlementName = "credit_entitlement_name",
                    CreditsAmount = "credits_amount",
                    ExpiresAtRenewal = true,
                    OverageBalance = "overage_balance",
                    OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                    OverageEnabled = true,
                    ProductID = "product_id",
                    RemainingBalance = "remaining_balance",
                    RolloverEnabled = true,
                    Unit = "unit",
                    AutoTopUpPaused = true,
                    AutoTopUpRefillsThisPeriod = 0,
                    ExpiresAfterDays = 0,
                    LowBalanceThresholdPercent = 0,
                    MaxRolloverCount = 0,
                    OverageLimit = "overage_limit",
                    RolloverPercentage = 0,
                    RolloverTimeframeCount = 0,
                    RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                },
            ],
            Currency = Currency.Aed,
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            HasPaymentMethod = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            MeterCreditEntitlementCart =
            [
                new()
                {
                    CreditEntitlementID = "credit_entitlement_id",
                    MeterID = "meter_id",
                    MeterName = "meter_name",
                    MeterUnitsPerCredit = "meter_units_per_credit",
                    ProductID = "product_id",
                },
            ],
            Meters =
            [
                new()
                {
                    Currency = Currency.Aed,
                    FreeThreshold = 0,
                    MeasurementUnit = "measurement_unit",
                    MeterID = "meter_id",
                    Name = "name",
                    Description = "description",
                    PricePerUnit = "10.50",
                },
            ],
            NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            OnDemand = true,
            PauseAtNextBillingDate = true,
            PaymentFrequencyCount = 0,
            PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
            PreviousBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ProductID = "product_id",
            Quantity = 0,
            RecurringPreTaxAmount = 0,
            Status = Subscriptions::SubscriptionStatus.Pending,
            SubscriptionID = "subscription_id",
            SubscriptionPeriodCount = 0,
            SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
            TaxInclusive = true,
            TrialPeriodDays = 0,
            TrialType = Subscriptions::TrialType.None,
            CancellationComment = "cancellation_comment",
            CancellationFeedback = Subscriptions::CancellationFeedback.TooExpensive,
            CancelledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CancelledBy = new()
            {
                ActorType = Subscriptions::ActorType.Customer,
                Email = "email",
                Name = "name",
            },
            CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
            CustomFieldResponses = [new() { Key = "key", Value = "value" }],
            CustomerBusinessName = "customer_business_name",
            DiscountCyclesRemaining = 0,
            DiscountID = "discount_id",
            Discounts =
            [
                new()
                {
                    Amount = 0,
                    BusinessID = "business_id",
                    Code = "code",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    DiscountID = "discount_id",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    Position = 0,
                    PreserveOnPlanChange = true,
                    RestrictedTo = ["string"],
                    TimesUsed = 0,
                    Type = Discounts::DiscountType.Flat,
                    CyclesRemaining = 0,
                    ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Name = "name",
                    SubscriptionCycles = 0,
                    UsageLimit = 0,
                },
            ],
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PausedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentMethodID = "payment_method_id",
            PaymentTermsDays = 0,
            ResumesAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ScheduledChange = new()
            {
                ID = "id",
                Addons =
                [
                    new()
                    {
                        AddonID = "addon_id",
                        Name = "name",
                        Quantity = 0,
                    },
                ],
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentFrequencyCount = 1,
                PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                ProductID = "product_id",
                Quantity = 0,
                RecurringPreTaxAmount = 70797,
                TaxInclusive = false,
                ProductDescription = "product_description",
                ProductName = "product_name",
            },
            TaxID = "tax_id",
            TrialAmount = 0,
            TrialEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            TrialStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            UsageThresholdAmount = 0,
            UsageThresholdFailureAction = Subscriptions::UsageThresholdFailureAction.Hold,
            PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentID = "payment_id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscription>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Subscription
        {
            Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
            Billing = new()
            {
                Country = CountryCode.Af,
                City = "city",
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            BillingMode = Subscriptions::BillingMode.Normal,
            BrandID = "brand_id",
            CancelAtNextBillingDate = true,
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditEntitlementCart =
            [
                new()
                {
                    AutoTopUp = new()
                    {
                        Enabled = true,
                        Credits = "credits",
                        MaxRefillsPerPeriod = 0,
                        Threshold = "threshold",
                    },
                    CreditEntitlementID = "credit_entitlement_id",
                    CreditEntitlementName = "credit_entitlement_name",
                    CreditsAmount = "credits_amount",
                    ExpiresAtRenewal = true,
                    OverageBalance = "overage_balance",
                    OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                    OverageEnabled = true,
                    ProductID = "product_id",
                    RemainingBalance = "remaining_balance",
                    RolloverEnabled = true,
                    Unit = "unit",
                    AutoTopUpPaused = true,
                    AutoTopUpRefillsThisPeriod = 0,
                    ExpiresAfterDays = 0,
                    LowBalanceThresholdPercent = 0,
                    MaxRolloverCount = 0,
                    OverageLimit = "overage_limit",
                    RolloverPercentage = 0,
                    RolloverTimeframeCount = 0,
                    RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                },
            ],
            Currency = Currency.Aed,
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            HasPaymentMethod = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            MeterCreditEntitlementCart =
            [
                new()
                {
                    CreditEntitlementID = "credit_entitlement_id",
                    MeterID = "meter_id",
                    MeterName = "meter_name",
                    MeterUnitsPerCredit = "meter_units_per_credit",
                    ProductID = "product_id",
                },
            ],
            Meters =
            [
                new()
                {
                    Currency = Currency.Aed,
                    FreeThreshold = 0,
                    MeasurementUnit = "measurement_unit",
                    MeterID = "meter_id",
                    Name = "name",
                    Description = "description",
                    PricePerUnit = "10.50",
                },
            ],
            NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            OnDemand = true,
            PauseAtNextBillingDate = true,
            PaymentFrequencyCount = 0,
            PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
            PreviousBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ProductID = "product_id",
            Quantity = 0,
            RecurringPreTaxAmount = 0,
            Status = Subscriptions::SubscriptionStatus.Pending,
            SubscriptionID = "subscription_id",
            SubscriptionPeriodCount = 0,
            SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
            TaxInclusive = true,
            TrialPeriodDays = 0,
            TrialType = Subscriptions::TrialType.None,
            CancellationComment = "cancellation_comment",
            CancellationFeedback = Subscriptions::CancellationFeedback.TooExpensive,
            CancelledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CancelledBy = new()
            {
                ActorType = Subscriptions::ActorType.Customer,
                Email = "email",
                Name = "name",
            },
            CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
            CustomFieldResponses = [new() { Key = "key", Value = "value" }],
            CustomerBusinessName = "customer_business_name",
            DiscountCyclesRemaining = 0,
            DiscountID = "discount_id",
            Discounts =
            [
                new()
                {
                    Amount = 0,
                    BusinessID = "business_id",
                    Code = "code",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    DiscountID = "discount_id",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    Position = 0,
                    PreserveOnPlanChange = true,
                    RestrictedTo = ["string"],
                    TimesUsed = 0,
                    Type = Discounts::DiscountType.Flat,
                    CyclesRemaining = 0,
                    ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Name = "name",
                    SubscriptionCycles = 0,
                    UsageLimit = 0,
                },
            ],
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PausedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentMethodID = "payment_method_id",
            PaymentTermsDays = 0,
            ResumesAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ScheduledChange = new()
            {
                ID = "id",
                Addons =
                [
                    new()
                    {
                        AddonID = "addon_id",
                        Name = "name",
                        Quantity = 0,
                    },
                ],
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentFrequencyCount = 1,
                PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                ProductID = "product_id",
                Quantity = 0,
                RecurringPreTaxAmount = 70797,
                TaxInclusive = false,
                ProductDescription = "product_description",
                ProductName = "product_name",
            },
            TaxID = "tax_id",
            TrialAmount = 0,
            TrialEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            TrialStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            UsageThresholdAmount = 0,
            UsageThresholdFailureAction = Subscriptions::UsageThresholdFailureAction.Hold,
            PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentID = "payment_id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscription>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<Subscriptions::AddonCartResponseItem> expectedAddons =
        [
            new() { AddonID = "addon_id", Quantity = 0 },
        ];
        Payments::BillingAddress expectedBilling = new()
        {
            Country = CountryCode.Af,
            City = "city",
            State = "state",
            Street = "street",
            Zipcode = "zipcode",
        };
        ApiEnum<string, Subscriptions::BillingMode> expectedBillingMode =
            Subscriptions::BillingMode.Normal;
        string expectedBrandID = "brand_id";
        bool expectedCancelAtNextBillingDate = true;
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        List<Subscriptions::CreditEntitlementCartResponse> expectedCreditEntitlementCart =
        [
            new()
            {
                AutoTopUp = new()
                {
                    Enabled = true,
                    Credits = "credits",
                    MaxRefillsPerPeriod = 0,
                    Threshold = "threshold",
                },
                CreditEntitlementID = "credit_entitlement_id",
                CreditEntitlementName = "credit_entitlement_name",
                CreditsAmount = "credits_amount",
                ExpiresAtRenewal = true,
                OverageBalance = "overage_balance",
                OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                OverageEnabled = true,
                ProductID = "product_id",
                RemainingBalance = "remaining_balance",
                RolloverEnabled = true,
                Unit = "unit",
                AutoTopUpPaused = true,
                AutoTopUpRefillsThisPeriod = 0,
                ExpiresAfterDays = 0,
                LowBalanceThresholdPercent = 0,
                MaxRolloverCount = 0,
                OverageLimit = "overage_limit",
                RolloverPercentage = 0,
                RolloverTimeframeCount = 0,
                RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
            },
        ];
        ApiEnum<string, Currency> expectedCurrency = Currency.Aed;
        Payments::CustomerLimitedDetails expectedCustomer = new()
        {
            CustomerID = "customer_id",
            Email = "email",
            Name = "name",
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PhoneNumber = "phone_number",
        };
        bool expectedHasPaymentMethod = true;
        Dictionary<string, MetadataItem> expectedMetadata = new() { { "foo", "string" } };
        List<Subscriptions::MeterCreditEntitlementCartResponse> expectedMeterCreditEntitlementCart =
        [
            new()
            {
                CreditEntitlementID = "credit_entitlement_id",
                MeterID = "meter_id",
                MeterName = "meter_name",
                MeterUnitsPerCredit = "meter_units_per_credit",
                ProductID = "product_id",
            },
        ];
        List<Subscriptions::MeterCartResponseItem> expectedMeters =
        [
            new()
            {
                Currency = Currency.Aed,
                FreeThreshold = 0,
                MeasurementUnit = "measurement_unit",
                MeterID = "meter_id",
                Name = "name",
                Description = "description",
                PricePerUnit = "10.50",
            },
        ];
        DateTimeOffset expectedNextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        bool expectedOnDemand = true;
        bool expectedPauseAtNextBillingDate = true;
        int expectedPaymentFrequencyCount = 0;
        ApiEnum<string, Subscriptions::TimeInterval> expectedPaymentFrequencyInterval =
            Subscriptions::TimeInterval.Day;
        DateTimeOffset expectedPreviousBillingDate = DateTimeOffset.Parse(
            "2019-12-27T18:11:19.117Z"
        );
        string expectedProductID = "product_id";
        int expectedQuantity = 0;
        int expectedRecurringPreTaxAmount = 0;
        ApiEnum<string, Subscriptions::SubscriptionStatus> expectedStatus =
            Subscriptions::SubscriptionStatus.Pending;
        string expectedSubscriptionID = "subscription_id";
        int expectedSubscriptionPeriodCount = 0;
        ApiEnum<string, Subscriptions::TimeInterval> expectedSubscriptionPeriodInterval =
            Subscriptions::TimeInterval.Day;
        bool expectedTaxInclusive = true;
        int expectedTrialPeriodDays = 0;
        ApiEnum<string, Subscriptions::TrialType> expectedTrialType = Subscriptions::TrialType.None;
        string expectedCancellationComment = "cancellation_comment";
        ApiEnum<string, Subscriptions::CancellationFeedback> expectedCancellationFeedback =
            Subscriptions::CancellationFeedback.TooExpensive;
        DateTimeOffset expectedCancelledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        Subscriptions::SubscriptionCancelledBy expectedCancelledBy = new()
        {
            ActorType = Subscriptions::ActorType.Customer,
            Email = "email",
            Name = "name",
        };
        ApiEnum<string, Invoices::InvoiceCollectionMethod> expectedCollectionMethod =
            Invoices::InvoiceCollectionMethod.AutoCharge;
        List<Payments::CustomFieldResponse> expectedCustomFieldResponses =
        [
            new() { Key = "key", Value = "value" },
        ];
        string expectedCustomerBusinessName = "customer_business_name";
        int expectedDiscountCyclesRemaining = 0;
        string expectedDiscountID = "discount_id";
        List<Discounts::DiscountDetail> expectedDiscounts =
        [
            new()
            {
                Amount = 0,
                BusinessID = "business_id",
                Code = "code",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DiscountID = "discount_id",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                Position = 0,
                PreserveOnPlanChange = true,
                RestrictedTo = ["string"],
                TimesUsed = 0,
                Type = Discounts::DiscountType.Flat,
                CyclesRemaining = 0,
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Name = "name",
                SubscriptionCycles = 0,
                UsageLimit = 0,
            },
        ];
        DateTimeOffset expectedExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        DateTimeOffset expectedPausedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedPaymentMethodID = "payment_method_id";
        int expectedPaymentTermsDays = 0;
        DateTimeOffset expectedResumesAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        Subscriptions::ScheduledPlanChange expectedScheduledChange = new()
        {
            ID = "id",
            Addons =
            [
                new()
                {
                    AddonID = "addon_id",
                    Name = "name",
                    Quantity = 0,
                },
            ],
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentFrequencyCount = 1,
            PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
            ProductID = "product_id",
            Quantity = 0,
            RecurringPreTaxAmount = 70797,
            TaxInclusive = false,
            ProductDescription = "product_description",
            ProductName = "product_name",
        };
        string expectedTaxID = "tax_id";
        int expectedTrialAmount = 0;
        DateTimeOffset expectedTrialEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        DateTimeOffset expectedTrialStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        long expectedUsageThresholdAmount = 0;
        ApiEnum<
            string,
            Subscriptions::UsageThresholdFailureAction
        > expectedUsageThresholdFailureAction = Subscriptions::UsageThresholdFailureAction.Hold;
        JsonElement expectedPayloadType = JsonSerializer.SerializeToElement("Subscription");
        DateTimeOffset expectedPastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedPaymentID = "payment_id";

        Assert.Equal(expectedAddons.Count, deserialized.Addons.Count);
        for (int i = 0; i < expectedAddons.Count; i++)
        {
            Assert.Equal(expectedAddons[i], deserialized.Addons[i]);
        }
        Assert.Equal(expectedBilling, deserialized.Billing);
        Assert.Equal(expectedBillingMode, deserialized.BillingMode);
        Assert.Equal(expectedBrandID, deserialized.BrandID);
        Assert.Equal(expectedCancelAtNextBillingDate, deserialized.CancelAtNextBillingDate);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedCreditEntitlementCart.Count, deserialized.CreditEntitlementCart.Count);
        for (int i = 0; i < expectedCreditEntitlementCart.Count; i++)
        {
            Assert.Equal(expectedCreditEntitlementCart[i], deserialized.CreditEntitlementCart[i]);
        }
        Assert.Equal(expectedCurrency, deserialized.Currency);
        Assert.Equal(expectedCustomer, deserialized.Customer);
        Assert.Equal(expectedHasPaymentMethod, deserialized.HasPaymentMethod);
        Assert.Equal(expectedMetadata.Count, deserialized.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(deserialized.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.Metadata[item.Key]);
        }
        Assert.Equal(
            expectedMeterCreditEntitlementCart.Count,
            deserialized.MeterCreditEntitlementCart.Count
        );
        for (int i = 0; i < expectedMeterCreditEntitlementCart.Count; i++)
        {
            Assert.Equal(
                expectedMeterCreditEntitlementCart[i],
                deserialized.MeterCreditEntitlementCart[i]
            );
        }
        Assert.Equal(expectedMeters.Count, deserialized.Meters.Count);
        for (int i = 0; i < expectedMeters.Count; i++)
        {
            Assert.Equal(expectedMeters[i], deserialized.Meters[i]);
        }
        Assert.Equal(expectedNextBillingDate, deserialized.NextBillingDate);
        Assert.Equal(expectedOnDemand, deserialized.OnDemand);
        Assert.Equal(expectedPauseAtNextBillingDate, deserialized.PauseAtNextBillingDate);
        Assert.Equal(expectedPaymentFrequencyCount, deserialized.PaymentFrequencyCount);
        Assert.Equal(expectedPaymentFrequencyInterval, deserialized.PaymentFrequencyInterval);
        Assert.Equal(expectedPreviousBillingDate, deserialized.PreviousBillingDate);
        Assert.Equal(expectedProductID, deserialized.ProductID);
        Assert.Equal(expectedQuantity, deserialized.Quantity);
        Assert.Equal(expectedRecurringPreTaxAmount, deserialized.RecurringPreTaxAmount);
        Assert.Equal(expectedStatus, deserialized.Status);
        Assert.Equal(expectedSubscriptionID, deserialized.SubscriptionID);
        Assert.Equal(expectedSubscriptionPeriodCount, deserialized.SubscriptionPeriodCount);
        Assert.Equal(expectedSubscriptionPeriodInterval, deserialized.SubscriptionPeriodInterval);
        Assert.Equal(expectedTaxInclusive, deserialized.TaxInclusive);
        Assert.Equal(expectedTrialPeriodDays, deserialized.TrialPeriodDays);
        Assert.Equal(expectedTrialType, deserialized.TrialType);
        Assert.Equal(expectedCancellationComment, deserialized.CancellationComment);
        Assert.Equal(expectedCancellationFeedback, deserialized.CancellationFeedback);
        Assert.Equal(expectedCancelledAt, deserialized.CancelledAt);
        Assert.Equal(expectedCancelledBy, deserialized.CancelledBy);
        Assert.Equal(expectedCollectionMethod, deserialized.CollectionMethod);
        Assert.NotNull(deserialized.CustomFieldResponses);
        Assert.Equal(expectedCustomFieldResponses.Count, deserialized.CustomFieldResponses.Count);
        for (int i = 0; i < expectedCustomFieldResponses.Count; i++)
        {
            Assert.Equal(expectedCustomFieldResponses[i], deserialized.CustomFieldResponses[i]);
        }
        Assert.Equal(expectedCustomerBusinessName, deserialized.CustomerBusinessName);
        Assert.Equal(expectedDiscountCyclesRemaining, deserialized.DiscountCyclesRemaining);
        Assert.Equal(expectedDiscountID, deserialized.DiscountID);
        Assert.NotNull(deserialized.Discounts);
        Assert.Equal(expectedDiscounts.Count, deserialized.Discounts.Count);
        for (int i = 0; i < expectedDiscounts.Count; i++)
        {
            Assert.Equal(expectedDiscounts[i], deserialized.Discounts[i]);
        }
        Assert.Equal(expectedExpiresAt, deserialized.ExpiresAt);
        Assert.Equal(expectedPausedAt, deserialized.PausedAt);
        Assert.Equal(expectedPaymentMethodID, deserialized.PaymentMethodID);
        Assert.Equal(expectedPaymentTermsDays, deserialized.PaymentTermsDays);
        Assert.Equal(expectedResumesAt, deserialized.ResumesAt);
        Assert.Equal(expectedScheduledChange, deserialized.ScheduledChange);
        Assert.Equal(expectedTaxID, deserialized.TaxID);
        Assert.Equal(expectedTrialAmount, deserialized.TrialAmount);
        Assert.Equal(expectedTrialEnd, deserialized.TrialEnd);
        Assert.Equal(expectedTrialStart, deserialized.TrialStart);
        Assert.Equal(expectedUsageThresholdAmount, deserialized.UsageThresholdAmount);
        Assert.Equal(expectedUsageThresholdFailureAction, deserialized.UsageThresholdFailureAction);
        Assert.True(JsonElement.DeepEquals(expectedPayloadType, deserialized.PayloadType));
        Assert.Equal(expectedPastDueEndsAt, deserialized.PastDueEndsAt);
        Assert.Equal(expectedPaymentID, deserialized.PaymentID);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Subscription
        {
            Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
            Billing = new()
            {
                Country = CountryCode.Af,
                City = "city",
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            BillingMode = Subscriptions::BillingMode.Normal,
            BrandID = "brand_id",
            CancelAtNextBillingDate = true,
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditEntitlementCart =
            [
                new()
                {
                    AutoTopUp = new()
                    {
                        Enabled = true,
                        Credits = "credits",
                        MaxRefillsPerPeriod = 0,
                        Threshold = "threshold",
                    },
                    CreditEntitlementID = "credit_entitlement_id",
                    CreditEntitlementName = "credit_entitlement_name",
                    CreditsAmount = "credits_amount",
                    ExpiresAtRenewal = true,
                    OverageBalance = "overage_balance",
                    OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                    OverageEnabled = true,
                    ProductID = "product_id",
                    RemainingBalance = "remaining_balance",
                    RolloverEnabled = true,
                    Unit = "unit",
                    AutoTopUpPaused = true,
                    AutoTopUpRefillsThisPeriod = 0,
                    ExpiresAfterDays = 0,
                    LowBalanceThresholdPercent = 0,
                    MaxRolloverCount = 0,
                    OverageLimit = "overage_limit",
                    RolloverPercentage = 0,
                    RolloverTimeframeCount = 0,
                    RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                },
            ],
            Currency = Currency.Aed,
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            HasPaymentMethod = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            MeterCreditEntitlementCart =
            [
                new()
                {
                    CreditEntitlementID = "credit_entitlement_id",
                    MeterID = "meter_id",
                    MeterName = "meter_name",
                    MeterUnitsPerCredit = "meter_units_per_credit",
                    ProductID = "product_id",
                },
            ],
            Meters =
            [
                new()
                {
                    Currency = Currency.Aed,
                    FreeThreshold = 0,
                    MeasurementUnit = "measurement_unit",
                    MeterID = "meter_id",
                    Name = "name",
                    Description = "description",
                    PricePerUnit = "10.50",
                },
            ],
            NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            OnDemand = true,
            PauseAtNextBillingDate = true,
            PaymentFrequencyCount = 0,
            PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
            PreviousBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ProductID = "product_id",
            Quantity = 0,
            RecurringPreTaxAmount = 0,
            Status = Subscriptions::SubscriptionStatus.Pending,
            SubscriptionID = "subscription_id",
            SubscriptionPeriodCount = 0,
            SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
            TaxInclusive = true,
            TrialPeriodDays = 0,
            TrialType = Subscriptions::TrialType.None,
            CancellationComment = "cancellation_comment",
            CancellationFeedback = Subscriptions::CancellationFeedback.TooExpensive,
            CancelledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CancelledBy = new()
            {
                ActorType = Subscriptions::ActorType.Customer,
                Email = "email",
                Name = "name",
            },
            CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
            CustomFieldResponses = [new() { Key = "key", Value = "value" }],
            CustomerBusinessName = "customer_business_name",
            DiscountCyclesRemaining = 0,
            DiscountID = "discount_id",
            Discounts =
            [
                new()
                {
                    Amount = 0,
                    BusinessID = "business_id",
                    Code = "code",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    DiscountID = "discount_id",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    Position = 0,
                    PreserveOnPlanChange = true,
                    RestrictedTo = ["string"],
                    TimesUsed = 0,
                    Type = Discounts::DiscountType.Flat,
                    CyclesRemaining = 0,
                    ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Name = "name",
                    SubscriptionCycles = 0,
                    UsageLimit = 0,
                },
            ],
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PausedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentMethodID = "payment_method_id",
            PaymentTermsDays = 0,
            ResumesAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ScheduledChange = new()
            {
                ID = "id",
                Addons =
                [
                    new()
                    {
                        AddonID = "addon_id",
                        Name = "name",
                        Quantity = 0,
                    },
                ],
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentFrequencyCount = 1,
                PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                ProductID = "product_id",
                Quantity = 0,
                RecurringPreTaxAmount = 70797,
                TaxInclusive = false,
                ProductDescription = "product_description",
                ProductName = "product_name",
            },
            TaxID = "tax_id",
            TrialAmount = 0,
            TrialEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            TrialStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            UsageThresholdAmount = 0,
            UsageThresholdFailureAction = Subscriptions::UsageThresholdFailureAction.Hold,
            PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentID = "payment_id",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Subscription
        {
            Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
            Billing = new()
            {
                Country = CountryCode.Af,
                City = "city",
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            BillingMode = Subscriptions::BillingMode.Normal,
            BrandID = "brand_id",
            CancelAtNextBillingDate = true,
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditEntitlementCart =
            [
                new()
                {
                    AutoTopUp = new()
                    {
                        Enabled = true,
                        Credits = "credits",
                        MaxRefillsPerPeriod = 0,
                        Threshold = "threshold",
                    },
                    CreditEntitlementID = "credit_entitlement_id",
                    CreditEntitlementName = "credit_entitlement_name",
                    CreditsAmount = "credits_amount",
                    ExpiresAtRenewal = true,
                    OverageBalance = "overage_balance",
                    OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                    OverageEnabled = true,
                    ProductID = "product_id",
                    RemainingBalance = "remaining_balance",
                    RolloverEnabled = true,
                    Unit = "unit",
                    AutoTopUpPaused = true,
                    AutoTopUpRefillsThisPeriod = 0,
                    ExpiresAfterDays = 0,
                    LowBalanceThresholdPercent = 0,
                    MaxRolloverCount = 0,
                    OverageLimit = "overage_limit",
                    RolloverPercentage = 0,
                    RolloverTimeframeCount = 0,
                    RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                },
            ],
            Currency = Currency.Aed,
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            HasPaymentMethod = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            MeterCreditEntitlementCart =
            [
                new()
                {
                    CreditEntitlementID = "credit_entitlement_id",
                    MeterID = "meter_id",
                    MeterName = "meter_name",
                    MeterUnitsPerCredit = "meter_units_per_credit",
                    ProductID = "product_id",
                },
            ],
            Meters =
            [
                new()
                {
                    Currency = Currency.Aed,
                    FreeThreshold = 0,
                    MeasurementUnit = "measurement_unit",
                    MeterID = "meter_id",
                    Name = "name",
                    Description = "description",
                    PricePerUnit = "10.50",
                },
            ],
            NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            OnDemand = true,
            PauseAtNextBillingDate = true,
            PaymentFrequencyCount = 0,
            PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
            PreviousBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ProductID = "product_id",
            Quantity = 0,
            RecurringPreTaxAmount = 0,
            Status = Subscriptions::SubscriptionStatus.Pending,
            SubscriptionID = "subscription_id",
            SubscriptionPeriodCount = 0,
            SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
            TaxInclusive = true,
            TrialPeriodDays = 0,
            TrialType = Subscriptions::TrialType.None,
            CancellationComment = "cancellation_comment",
            CancelledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomFieldResponses = [new() { Key = "key", Value = "value" }],
            CustomerBusinessName = "customer_business_name",
            DiscountCyclesRemaining = 0,
            DiscountID = "discount_id",
            Discounts =
            [
                new()
                {
                    Amount = 0,
                    BusinessID = "business_id",
                    Code = "code",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    DiscountID = "discount_id",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    Position = 0,
                    PreserveOnPlanChange = true,
                    RestrictedTo = ["string"],
                    TimesUsed = 0,
                    Type = Discounts::DiscountType.Flat,
                    CyclesRemaining = 0,
                    ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Name = "name",
                    SubscriptionCycles = 0,
                    UsageLimit = 0,
                },
            ],
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PausedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentMethodID = "payment_method_id",
            PaymentTermsDays = 0,
            ResumesAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            TaxID = "tax_id",
            TrialAmount = 0,
            TrialEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            TrialStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            UsageThresholdAmount = 0,
            PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentID = "payment_id",
        };

        Assert.Null(model.CancellationFeedback);
        Assert.False(model.RawData.ContainsKey("cancellation_feedback"));
        Assert.Null(model.CancelledBy);
        Assert.False(model.RawData.ContainsKey("cancelled_by"));
        Assert.Null(model.CollectionMethod);
        Assert.False(model.RawData.ContainsKey("collection_method"));
        Assert.Null(model.ScheduledChange);
        Assert.False(model.RawData.ContainsKey("scheduled_change"));
        Assert.Null(model.UsageThresholdFailureAction);
        Assert.False(model.RawData.ContainsKey("usage_threshold_failure_action"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Subscription
        {
            Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
            Billing = new()
            {
                Country = CountryCode.Af,
                City = "city",
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            BillingMode = Subscriptions::BillingMode.Normal,
            BrandID = "brand_id",
            CancelAtNextBillingDate = true,
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditEntitlementCart =
            [
                new()
                {
                    AutoTopUp = new()
                    {
                        Enabled = true,
                        Credits = "credits",
                        MaxRefillsPerPeriod = 0,
                        Threshold = "threshold",
                    },
                    CreditEntitlementID = "credit_entitlement_id",
                    CreditEntitlementName = "credit_entitlement_name",
                    CreditsAmount = "credits_amount",
                    ExpiresAtRenewal = true,
                    OverageBalance = "overage_balance",
                    OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                    OverageEnabled = true,
                    ProductID = "product_id",
                    RemainingBalance = "remaining_balance",
                    RolloverEnabled = true,
                    Unit = "unit",
                    AutoTopUpPaused = true,
                    AutoTopUpRefillsThisPeriod = 0,
                    ExpiresAfterDays = 0,
                    LowBalanceThresholdPercent = 0,
                    MaxRolloverCount = 0,
                    OverageLimit = "overage_limit",
                    RolloverPercentage = 0,
                    RolloverTimeframeCount = 0,
                    RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                },
            ],
            Currency = Currency.Aed,
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            HasPaymentMethod = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            MeterCreditEntitlementCart =
            [
                new()
                {
                    CreditEntitlementID = "credit_entitlement_id",
                    MeterID = "meter_id",
                    MeterName = "meter_name",
                    MeterUnitsPerCredit = "meter_units_per_credit",
                    ProductID = "product_id",
                },
            ],
            Meters =
            [
                new()
                {
                    Currency = Currency.Aed,
                    FreeThreshold = 0,
                    MeasurementUnit = "measurement_unit",
                    MeterID = "meter_id",
                    Name = "name",
                    Description = "description",
                    PricePerUnit = "10.50",
                },
            ],
            NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            OnDemand = true,
            PauseAtNextBillingDate = true,
            PaymentFrequencyCount = 0,
            PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
            PreviousBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ProductID = "product_id",
            Quantity = 0,
            RecurringPreTaxAmount = 0,
            Status = Subscriptions::SubscriptionStatus.Pending,
            SubscriptionID = "subscription_id",
            SubscriptionPeriodCount = 0,
            SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
            TaxInclusive = true,
            TrialPeriodDays = 0,
            TrialType = Subscriptions::TrialType.None,
            CancellationComment = "cancellation_comment",
            CancelledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomFieldResponses = [new() { Key = "key", Value = "value" }],
            CustomerBusinessName = "customer_business_name",
            DiscountCyclesRemaining = 0,
            DiscountID = "discount_id",
            Discounts =
            [
                new()
                {
                    Amount = 0,
                    BusinessID = "business_id",
                    Code = "code",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    DiscountID = "discount_id",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    Position = 0,
                    PreserveOnPlanChange = true,
                    RestrictedTo = ["string"],
                    TimesUsed = 0,
                    Type = Discounts::DiscountType.Flat,
                    CyclesRemaining = 0,
                    ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Name = "name",
                    SubscriptionCycles = 0,
                    UsageLimit = 0,
                },
            ],
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PausedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentMethodID = "payment_method_id",
            PaymentTermsDays = 0,
            ResumesAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            TaxID = "tax_id",
            TrialAmount = 0,
            TrialEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            TrialStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            UsageThresholdAmount = 0,
            PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentID = "payment_id",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Subscription
        {
            Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
            Billing = new()
            {
                Country = CountryCode.Af,
                City = "city",
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            BillingMode = Subscriptions::BillingMode.Normal,
            BrandID = "brand_id",
            CancelAtNextBillingDate = true,
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditEntitlementCart =
            [
                new()
                {
                    AutoTopUp = new()
                    {
                        Enabled = true,
                        Credits = "credits",
                        MaxRefillsPerPeriod = 0,
                        Threshold = "threshold",
                    },
                    CreditEntitlementID = "credit_entitlement_id",
                    CreditEntitlementName = "credit_entitlement_name",
                    CreditsAmount = "credits_amount",
                    ExpiresAtRenewal = true,
                    OverageBalance = "overage_balance",
                    OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                    OverageEnabled = true,
                    ProductID = "product_id",
                    RemainingBalance = "remaining_balance",
                    RolloverEnabled = true,
                    Unit = "unit",
                    AutoTopUpPaused = true,
                    AutoTopUpRefillsThisPeriod = 0,
                    ExpiresAfterDays = 0,
                    LowBalanceThresholdPercent = 0,
                    MaxRolloverCount = 0,
                    OverageLimit = "overage_limit",
                    RolloverPercentage = 0,
                    RolloverTimeframeCount = 0,
                    RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                },
            ],
            Currency = Currency.Aed,
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            HasPaymentMethod = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            MeterCreditEntitlementCart =
            [
                new()
                {
                    CreditEntitlementID = "credit_entitlement_id",
                    MeterID = "meter_id",
                    MeterName = "meter_name",
                    MeterUnitsPerCredit = "meter_units_per_credit",
                    ProductID = "product_id",
                },
            ],
            Meters =
            [
                new()
                {
                    Currency = Currency.Aed,
                    FreeThreshold = 0,
                    MeasurementUnit = "measurement_unit",
                    MeterID = "meter_id",
                    Name = "name",
                    Description = "description",
                    PricePerUnit = "10.50",
                },
            ],
            NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            OnDemand = true,
            PauseAtNextBillingDate = true,
            PaymentFrequencyCount = 0,
            PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
            PreviousBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ProductID = "product_id",
            Quantity = 0,
            RecurringPreTaxAmount = 0,
            Status = Subscriptions::SubscriptionStatus.Pending,
            SubscriptionID = "subscription_id",
            SubscriptionPeriodCount = 0,
            SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
            TaxInclusive = true,
            TrialPeriodDays = 0,
            TrialType = Subscriptions::TrialType.None,
            CancellationComment = "cancellation_comment",
            CancelledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomFieldResponses = [new() { Key = "key", Value = "value" }],
            CustomerBusinessName = "customer_business_name",
            DiscountCyclesRemaining = 0,
            DiscountID = "discount_id",
            Discounts =
            [
                new()
                {
                    Amount = 0,
                    BusinessID = "business_id",
                    Code = "code",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    DiscountID = "discount_id",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    Position = 0,
                    PreserveOnPlanChange = true,
                    RestrictedTo = ["string"],
                    TimesUsed = 0,
                    Type = Discounts::DiscountType.Flat,
                    CyclesRemaining = 0,
                    ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Name = "name",
                    SubscriptionCycles = 0,
                    UsageLimit = 0,
                },
            ],
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PausedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentMethodID = "payment_method_id",
            PaymentTermsDays = 0,
            ResumesAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            TaxID = "tax_id",
            TrialAmount = 0,
            TrialEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            TrialStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            UsageThresholdAmount = 0,
            PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentID = "payment_id",

            // Null should be interpreted as omitted for these properties
            CancellationFeedback = null,
            CancelledBy = null,
            CollectionMethod = null,
            ScheduledChange = null,
            UsageThresholdFailureAction = null,
        };

        Assert.Null(model.CancellationFeedback);
        Assert.False(model.RawData.ContainsKey("cancellation_feedback"));
        Assert.Null(model.CancelledBy);
        Assert.False(model.RawData.ContainsKey("cancelled_by"));
        Assert.Null(model.CollectionMethod);
        Assert.False(model.RawData.ContainsKey("collection_method"));
        Assert.Null(model.ScheduledChange);
        Assert.False(model.RawData.ContainsKey("scheduled_change"));
        Assert.Null(model.UsageThresholdFailureAction);
        Assert.False(model.RawData.ContainsKey("usage_threshold_failure_action"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Subscription
        {
            Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
            Billing = new()
            {
                Country = CountryCode.Af,
                City = "city",
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            BillingMode = Subscriptions::BillingMode.Normal,
            BrandID = "brand_id",
            CancelAtNextBillingDate = true,
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditEntitlementCart =
            [
                new()
                {
                    AutoTopUp = new()
                    {
                        Enabled = true,
                        Credits = "credits",
                        MaxRefillsPerPeriod = 0,
                        Threshold = "threshold",
                    },
                    CreditEntitlementID = "credit_entitlement_id",
                    CreditEntitlementName = "credit_entitlement_name",
                    CreditsAmount = "credits_amount",
                    ExpiresAtRenewal = true,
                    OverageBalance = "overage_balance",
                    OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                    OverageEnabled = true,
                    ProductID = "product_id",
                    RemainingBalance = "remaining_balance",
                    RolloverEnabled = true,
                    Unit = "unit",
                    AutoTopUpPaused = true,
                    AutoTopUpRefillsThisPeriod = 0,
                    ExpiresAfterDays = 0,
                    LowBalanceThresholdPercent = 0,
                    MaxRolloverCount = 0,
                    OverageLimit = "overage_limit",
                    RolloverPercentage = 0,
                    RolloverTimeframeCount = 0,
                    RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                },
            ],
            Currency = Currency.Aed,
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            HasPaymentMethod = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            MeterCreditEntitlementCart =
            [
                new()
                {
                    CreditEntitlementID = "credit_entitlement_id",
                    MeterID = "meter_id",
                    MeterName = "meter_name",
                    MeterUnitsPerCredit = "meter_units_per_credit",
                    ProductID = "product_id",
                },
            ],
            Meters =
            [
                new()
                {
                    Currency = Currency.Aed,
                    FreeThreshold = 0,
                    MeasurementUnit = "measurement_unit",
                    MeterID = "meter_id",
                    Name = "name",
                    Description = "description",
                    PricePerUnit = "10.50",
                },
            ],
            NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            OnDemand = true,
            PauseAtNextBillingDate = true,
            PaymentFrequencyCount = 0,
            PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
            PreviousBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ProductID = "product_id",
            Quantity = 0,
            RecurringPreTaxAmount = 0,
            Status = Subscriptions::SubscriptionStatus.Pending,
            SubscriptionID = "subscription_id",
            SubscriptionPeriodCount = 0,
            SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
            TaxInclusive = true,
            TrialPeriodDays = 0,
            TrialType = Subscriptions::TrialType.None,
            CancellationComment = "cancellation_comment",
            CancelledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomFieldResponses = [new() { Key = "key", Value = "value" }],
            CustomerBusinessName = "customer_business_name",
            DiscountCyclesRemaining = 0,
            DiscountID = "discount_id",
            Discounts =
            [
                new()
                {
                    Amount = 0,
                    BusinessID = "business_id",
                    Code = "code",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    DiscountID = "discount_id",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    Position = 0,
                    PreserveOnPlanChange = true,
                    RestrictedTo = ["string"],
                    TimesUsed = 0,
                    Type = Discounts::DiscountType.Flat,
                    CyclesRemaining = 0,
                    ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Name = "name",
                    SubscriptionCycles = 0,
                    UsageLimit = 0,
                },
            ],
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PausedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentMethodID = "payment_method_id",
            PaymentTermsDays = 0,
            ResumesAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            TaxID = "tax_id",
            TrialAmount = 0,
            TrialEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            TrialStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            UsageThresholdAmount = 0,
            PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentID = "payment_id",

            // Null should be interpreted as omitted for these properties
            CancellationFeedback = null,
            CancelledBy = null,
            CollectionMethod = null,
            ScheduledChange = null,
            UsageThresholdFailureAction = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Subscription
        {
            Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
            Billing = new()
            {
                Country = CountryCode.Af,
                City = "city",
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            BillingMode = Subscriptions::BillingMode.Normal,
            BrandID = "brand_id",
            CancelAtNextBillingDate = true,
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditEntitlementCart =
            [
                new()
                {
                    AutoTopUp = new()
                    {
                        Enabled = true,
                        Credits = "credits",
                        MaxRefillsPerPeriod = 0,
                        Threshold = "threshold",
                    },
                    CreditEntitlementID = "credit_entitlement_id",
                    CreditEntitlementName = "credit_entitlement_name",
                    CreditsAmount = "credits_amount",
                    ExpiresAtRenewal = true,
                    OverageBalance = "overage_balance",
                    OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                    OverageEnabled = true,
                    ProductID = "product_id",
                    RemainingBalance = "remaining_balance",
                    RolloverEnabled = true,
                    Unit = "unit",
                    AutoTopUpPaused = true,
                    AutoTopUpRefillsThisPeriod = 0,
                    ExpiresAfterDays = 0,
                    LowBalanceThresholdPercent = 0,
                    MaxRolloverCount = 0,
                    OverageLimit = "overage_limit",
                    RolloverPercentage = 0,
                    RolloverTimeframeCount = 0,
                    RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                },
            ],
            Currency = Currency.Aed,
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            HasPaymentMethod = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            MeterCreditEntitlementCart =
            [
                new()
                {
                    CreditEntitlementID = "credit_entitlement_id",
                    MeterID = "meter_id",
                    MeterName = "meter_name",
                    MeterUnitsPerCredit = "meter_units_per_credit",
                    ProductID = "product_id",
                },
            ],
            Meters =
            [
                new()
                {
                    Currency = Currency.Aed,
                    FreeThreshold = 0,
                    MeasurementUnit = "measurement_unit",
                    MeterID = "meter_id",
                    Name = "name",
                    Description = "description",
                    PricePerUnit = "10.50",
                },
            ],
            NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            OnDemand = true,
            PauseAtNextBillingDate = true,
            PaymentFrequencyCount = 0,
            PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
            PreviousBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ProductID = "product_id",
            Quantity = 0,
            RecurringPreTaxAmount = 0,
            Status = Subscriptions::SubscriptionStatus.Pending,
            SubscriptionID = "subscription_id",
            SubscriptionPeriodCount = 0,
            SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
            TaxInclusive = true,
            TrialPeriodDays = 0,
            TrialType = Subscriptions::TrialType.None,
            CancellationFeedback = Subscriptions::CancellationFeedback.TooExpensive,
            CancelledBy = new()
            {
                ActorType = Subscriptions::ActorType.Customer,
                Email = "email",
                Name = "name",
            },
            CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
            ScheduledChange = new()
            {
                ID = "id",
                Addons =
                [
                    new()
                    {
                        AddonID = "addon_id",
                        Name = "name",
                        Quantity = 0,
                    },
                ],
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentFrequencyCount = 1,
                PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                ProductID = "product_id",
                Quantity = 0,
                RecurringPreTaxAmount = 70797,
                TaxInclusive = false,
                ProductDescription = "product_description",
                ProductName = "product_name",
            },
            UsageThresholdFailureAction = Subscriptions::UsageThresholdFailureAction.Hold,
        };

        Assert.Null(model.CancellationComment);
        Assert.False(model.RawData.ContainsKey("cancellation_comment"));
        Assert.Null(model.CancelledAt);
        Assert.False(model.RawData.ContainsKey("cancelled_at"));
        Assert.Null(model.CustomFieldResponses);
        Assert.False(model.RawData.ContainsKey("custom_field_responses"));
        Assert.Null(model.CustomerBusinessName);
        Assert.False(model.RawData.ContainsKey("customer_business_name"));
        Assert.Null(model.DiscountCyclesRemaining);
        Assert.False(model.RawData.ContainsKey("discount_cycles_remaining"));
        Assert.Null(model.DiscountID);
        Assert.False(model.RawData.ContainsKey("discount_id"));
        Assert.Null(model.Discounts);
        Assert.False(model.RawData.ContainsKey("discounts"));
        Assert.Null(model.ExpiresAt);
        Assert.False(model.RawData.ContainsKey("expires_at"));
        Assert.Null(model.PausedAt);
        Assert.False(model.RawData.ContainsKey("paused_at"));
        Assert.Null(model.PaymentMethodID);
        Assert.False(model.RawData.ContainsKey("payment_method_id"));
        Assert.Null(model.PaymentTermsDays);
        Assert.False(model.RawData.ContainsKey("payment_terms_days"));
        Assert.Null(model.ResumesAt);
        Assert.False(model.RawData.ContainsKey("resumes_at"));
        Assert.Null(model.TaxID);
        Assert.False(model.RawData.ContainsKey("tax_id"));
        Assert.Null(model.TrialAmount);
        Assert.False(model.RawData.ContainsKey("trial_amount"));
        Assert.Null(model.TrialEnd);
        Assert.False(model.RawData.ContainsKey("trial_end"));
        Assert.Null(model.TrialStart);
        Assert.False(model.RawData.ContainsKey("trial_start"));
        Assert.Null(model.UsageThresholdAmount);
        Assert.False(model.RawData.ContainsKey("usage_threshold_amount"));
        Assert.Null(model.PastDueEndsAt);
        Assert.False(model.RawData.ContainsKey("past_due_ends_at"));
        Assert.Null(model.PaymentID);
        Assert.False(model.RawData.ContainsKey("payment_id"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Subscription
        {
            Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
            Billing = new()
            {
                Country = CountryCode.Af,
                City = "city",
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            BillingMode = Subscriptions::BillingMode.Normal,
            BrandID = "brand_id",
            CancelAtNextBillingDate = true,
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditEntitlementCart =
            [
                new()
                {
                    AutoTopUp = new()
                    {
                        Enabled = true,
                        Credits = "credits",
                        MaxRefillsPerPeriod = 0,
                        Threshold = "threshold",
                    },
                    CreditEntitlementID = "credit_entitlement_id",
                    CreditEntitlementName = "credit_entitlement_name",
                    CreditsAmount = "credits_amount",
                    ExpiresAtRenewal = true,
                    OverageBalance = "overage_balance",
                    OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                    OverageEnabled = true,
                    ProductID = "product_id",
                    RemainingBalance = "remaining_balance",
                    RolloverEnabled = true,
                    Unit = "unit",
                    AutoTopUpPaused = true,
                    AutoTopUpRefillsThisPeriod = 0,
                    ExpiresAfterDays = 0,
                    LowBalanceThresholdPercent = 0,
                    MaxRolloverCount = 0,
                    OverageLimit = "overage_limit",
                    RolloverPercentage = 0,
                    RolloverTimeframeCount = 0,
                    RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                },
            ],
            Currency = Currency.Aed,
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            HasPaymentMethod = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            MeterCreditEntitlementCart =
            [
                new()
                {
                    CreditEntitlementID = "credit_entitlement_id",
                    MeterID = "meter_id",
                    MeterName = "meter_name",
                    MeterUnitsPerCredit = "meter_units_per_credit",
                    ProductID = "product_id",
                },
            ],
            Meters =
            [
                new()
                {
                    Currency = Currency.Aed,
                    FreeThreshold = 0,
                    MeasurementUnit = "measurement_unit",
                    MeterID = "meter_id",
                    Name = "name",
                    Description = "description",
                    PricePerUnit = "10.50",
                },
            ],
            NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            OnDemand = true,
            PauseAtNextBillingDate = true,
            PaymentFrequencyCount = 0,
            PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
            PreviousBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ProductID = "product_id",
            Quantity = 0,
            RecurringPreTaxAmount = 0,
            Status = Subscriptions::SubscriptionStatus.Pending,
            SubscriptionID = "subscription_id",
            SubscriptionPeriodCount = 0,
            SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
            TaxInclusive = true,
            TrialPeriodDays = 0,
            TrialType = Subscriptions::TrialType.None,
            CancellationFeedback = Subscriptions::CancellationFeedback.TooExpensive,
            CancelledBy = new()
            {
                ActorType = Subscriptions::ActorType.Customer,
                Email = "email",
                Name = "name",
            },
            CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
            ScheduledChange = new()
            {
                ID = "id",
                Addons =
                [
                    new()
                    {
                        AddonID = "addon_id",
                        Name = "name",
                        Quantity = 0,
                    },
                ],
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentFrequencyCount = 1,
                PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                ProductID = "product_id",
                Quantity = 0,
                RecurringPreTaxAmount = 70797,
                TaxInclusive = false,
                ProductDescription = "product_description",
                ProductName = "product_name",
            },
            UsageThresholdFailureAction = Subscriptions::UsageThresholdFailureAction.Hold,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Subscription
        {
            Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
            Billing = new()
            {
                Country = CountryCode.Af,
                City = "city",
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            BillingMode = Subscriptions::BillingMode.Normal,
            BrandID = "brand_id",
            CancelAtNextBillingDate = true,
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditEntitlementCart =
            [
                new()
                {
                    AutoTopUp = new()
                    {
                        Enabled = true,
                        Credits = "credits",
                        MaxRefillsPerPeriod = 0,
                        Threshold = "threshold",
                    },
                    CreditEntitlementID = "credit_entitlement_id",
                    CreditEntitlementName = "credit_entitlement_name",
                    CreditsAmount = "credits_amount",
                    ExpiresAtRenewal = true,
                    OverageBalance = "overage_balance",
                    OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                    OverageEnabled = true,
                    ProductID = "product_id",
                    RemainingBalance = "remaining_balance",
                    RolloverEnabled = true,
                    Unit = "unit",
                    AutoTopUpPaused = true,
                    AutoTopUpRefillsThisPeriod = 0,
                    ExpiresAfterDays = 0,
                    LowBalanceThresholdPercent = 0,
                    MaxRolloverCount = 0,
                    OverageLimit = "overage_limit",
                    RolloverPercentage = 0,
                    RolloverTimeframeCount = 0,
                    RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                },
            ],
            Currency = Currency.Aed,
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            HasPaymentMethod = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            MeterCreditEntitlementCart =
            [
                new()
                {
                    CreditEntitlementID = "credit_entitlement_id",
                    MeterID = "meter_id",
                    MeterName = "meter_name",
                    MeterUnitsPerCredit = "meter_units_per_credit",
                    ProductID = "product_id",
                },
            ],
            Meters =
            [
                new()
                {
                    Currency = Currency.Aed,
                    FreeThreshold = 0,
                    MeasurementUnit = "measurement_unit",
                    MeterID = "meter_id",
                    Name = "name",
                    Description = "description",
                    PricePerUnit = "10.50",
                },
            ],
            NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            OnDemand = true,
            PauseAtNextBillingDate = true,
            PaymentFrequencyCount = 0,
            PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
            PreviousBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ProductID = "product_id",
            Quantity = 0,
            RecurringPreTaxAmount = 0,
            Status = Subscriptions::SubscriptionStatus.Pending,
            SubscriptionID = "subscription_id",
            SubscriptionPeriodCount = 0,
            SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
            TaxInclusive = true,
            TrialPeriodDays = 0,
            TrialType = Subscriptions::TrialType.None,
            CancellationFeedback = Subscriptions::CancellationFeedback.TooExpensive,
            CancelledBy = new()
            {
                ActorType = Subscriptions::ActorType.Customer,
                Email = "email",
                Name = "name",
            },
            CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
            ScheduledChange = new()
            {
                ID = "id",
                Addons =
                [
                    new()
                    {
                        AddonID = "addon_id",
                        Name = "name",
                        Quantity = 0,
                    },
                ],
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentFrequencyCount = 1,
                PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                ProductID = "product_id",
                Quantity = 0,
                RecurringPreTaxAmount = 70797,
                TaxInclusive = false,
                ProductDescription = "product_description",
                ProductName = "product_name",
            },
            UsageThresholdFailureAction = Subscriptions::UsageThresholdFailureAction.Hold,

            CancellationComment = null,
            CancelledAt = null,
            CustomFieldResponses = null,
            CustomerBusinessName = null,
            DiscountCyclesRemaining = null,
            DiscountID = null,
            Discounts = null,
            ExpiresAt = null,
            PausedAt = null,
            PaymentMethodID = null,
            PaymentTermsDays = null,
            ResumesAt = null,
            TaxID = null,
            TrialAmount = null,
            TrialEnd = null,
            TrialStart = null,
            UsageThresholdAmount = null,
            PastDueEndsAt = null,
            PaymentID = null,
        };

        Assert.Null(model.CancellationComment);
        Assert.True(model.RawData.ContainsKey("cancellation_comment"));
        Assert.Null(model.CancelledAt);
        Assert.True(model.RawData.ContainsKey("cancelled_at"));
        Assert.Null(model.CustomFieldResponses);
        Assert.True(model.RawData.ContainsKey("custom_field_responses"));
        Assert.Null(model.CustomerBusinessName);
        Assert.True(model.RawData.ContainsKey("customer_business_name"));
        Assert.Null(model.DiscountCyclesRemaining);
        Assert.True(model.RawData.ContainsKey("discount_cycles_remaining"));
        Assert.Null(model.DiscountID);
        Assert.True(model.RawData.ContainsKey("discount_id"));
        Assert.Null(model.Discounts);
        Assert.True(model.RawData.ContainsKey("discounts"));
        Assert.Null(model.ExpiresAt);
        Assert.True(model.RawData.ContainsKey("expires_at"));
        Assert.Null(model.PausedAt);
        Assert.True(model.RawData.ContainsKey("paused_at"));
        Assert.Null(model.PaymentMethodID);
        Assert.True(model.RawData.ContainsKey("payment_method_id"));
        Assert.Null(model.PaymentTermsDays);
        Assert.True(model.RawData.ContainsKey("payment_terms_days"));
        Assert.Null(model.ResumesAt);
        Assert.True(model.RawData.ContainsKey("resumes_at"));
        Assert.Null(model.TaxID);
        Assert.True(model.RawData.ContainsKey("tax_id"));
        Assert.Null(model.TrialAmount);
        Assert.True(model.RawData.ContainsKey("trial_amount"));
        Assert.Null(model.TrialEnd);
        Assert.True(model.RawData.ContainsKey("trial_end"));
        Assert.Null(model.TrialStart);
        Assert.True(model.RawData.ContainsKey("trial_start"));
        Assert.Null(model.UsageThresholdAmount);
        Assert.True(model.RawData.ContainsKey("usage_threshold_amount"));
        Assert.Null(model.PastDueEndsAt);
        Assert.True(model.RawData.ContainsKey("past_due_ends_at"));
        Assert.Null(model.PaymentID);
        Assert.True(model.RawData.ContainsKey("payment_id"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Subscription
        {
            Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
            Billing = new()
            {
                Country = CountryCode.Af,
                City = "city",
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            BillingMode = Subscriptions::BillingMode.Normal,
            BrandID = "brand_id",
            CancelAtNextBillingDate = true,
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditEntitlementCart =
            [
                new()
                {
                    AutoTopUp = new()
                    {
                        Enabled = true,
                        Credits = "credits",
                        MaxRefillsPerPeriod = 0,
                        Threshold = "threshold",
                    },
                    CreditEntitlementID = "credit_entitlement_id",
                    CreditEntitlementName = "credit_entitlement_name",
                    CreditsAmount = "credits_amount",
                    ExpiresAtRenewal = true,
                    OverageBalance = "overage_balance",
                    OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                    OverageEnabled = true,
                    ProductID = "product_id",
                    RemainingBalance = "remaining_balance",
                    RolloverEnabled = true,
                    Unit = "unit",
                    AutoTopUpPaused = true,
                    AutoTopUpRefillsThisPeriod = 0,
                    ExpiresAfterDays = 0,
                    LowBalanceThresholdPercent = 0,
                    MaxRolloverCount = 0,
                    OverageLimit = "overage_limit",
                    RolloverPercentage = 0,
                    RolloverTimeframeCount = 0,
                    RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                },
            ],
            Currency = Currency.Aed,
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            HasPaymentMethod = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            MeterCreditEntitlementCart =
            [
                new()
                {
                    CreditEntitlementID = "credit_entitlement_id",
                    MeterID = "meter_id",
                    MeterName = "meter_name",
                    MeterUnitsPerCredit = "meter_units_per_credit",
                    ProductID = "product_id",
                },
            ],
            Meters =
            [
                new()
                {
                    Currency = Currency.Aed,
                    FreeThreshold = 0,
                    MeasurementUnit = "measurement_unit",
                    MeterID = "meter_id",
                    Name = "name",
                    Description = "description",
                    PricePerUnit = "10.50",
                },
            ],
            NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            OnDemand = true,
            PauseAtNextBillingDate = true,
            PaymentFrequencyCount = 0,
            PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
            PreviousBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ProductID = "product_id",
            Quantity = 0,
            RecurringPreTaxAmount = 0,
            Status = Subscriptions::SubscriptionStatus.Pending,
            SubscriptionID = "subscription_id",
            SubscriptionPeriodCount = 0,
            SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
            TaxInclusive = true,
            TrialPeriodDays = 0,
            TrialType = Subscriptions::TrialType.None,
            CancellationFeedback = Subscriptions::CancellationFeedback.TooExpensive,
            CancelledBy = new()
            {
                ActorType = Subscriptions::ActorType.Customer,
                Email = "email",
                Name = "name",
            },
            CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
            ScheduledChange = new()
            {
                ID = "id",
                Addons =
                [
                    new()
                    {
                        AddonID = "addon_id",
                        Name = "name",
                        Quantity = 0,
                    },
                ],
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentFrequencyCount = 1,
                PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                ProductID = "product_id",
                Quantity = 0,
                RecurringPreTaxAmount = 70797,
                TaxInclusive = false,
                ProductDescription = "product_description",
                ProductName = "product_name",
            },
            UsageThresholdFailureAction = Subscriptions::UsageThresholdFailureAction.Hold,

            CancellationComment = null,
            CancelledAt = null,
            CustomFieldResponses = null,
            CustomerBusinessName = null,
            DiscountCyclesRemaining = null,
            DiscountID = null,
            Discounts = null,
            ExpiresAt = null,
            PausedAt = null,
            PaymentMethodID = null,
            PaymentTermsDays = null,
            ResumesAt = null,
            TaxID = null,
            TrialAmount = null,
            TrialEnd = null,
            TrialStart = null,
            UsageThresholdAmount = null,
            PastDueEndsAt = null,
            PaymentID = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Subscription
        {
            Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
            Billing = new()
            {
                Country = CountryCode.Af,
                City = "city",
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            BillingMode = Subscriptions::BillingMode.Normal,
            BrandID = "brand_id",
            CancelAtNextBillingDate = true,
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditEntitlementCart =
            [
                new()
                {
                    AutoTopUp = new()
                    {
                        Enabled = true,
                        Credits = "credits",
                        MaxRefillsPerPeriod = 0,
                        Threshold = "threshold",
                    },
                    CreditEntitlementID = "credit_entitlement_id",
                    CreditEntitlementName = "credit_entitlement_name",
                    CreditsAmount = "credits_amount",
                    ExpiresAtRenewal = true,
                    OverageBalance = "overage_balance",
                    OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                    OverageEnabled = true,
                    ProductID = "product_id",
                    RemainingBalance = "remaining_balance",
                    RolloverEnabled = true,
                    Unit = "unit",
                    AutoTopUpPaused = true,
                    AutoTopUpRefillsThisPeriod = 0,
                    ExpiresAfterDays = 0,
                    LowBalanceThresholdPercent = 0,
                    MaxRolloverCount = 0,
                    OverageLimit = "overage_limit",
                    RolloverPercentage = 0,
                    RolloverTimeframeCount = 0,
                    RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                },
            ],
            Currency = Currency.Aed,
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            HasPaymentMethod = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            MeterCreditEntitlementCart =
            [
                new()
                {
                    CreditEntitlementID = "credit_entitlement_id",
                    MeterID = "meter_id",
                    MeterName = "meter_name",
                    MeterUnitsPerCredit = "meter_units_per_credit",
                    ProductID = "product_id",
                },
            ],
            Meters =
            [
                new()
                {
                    Currency = Currency.Aed,
                    FreeThreshold = 0,
                    MeasurementUnit = "measurement_unit",
                    MeterID = "meter_id",
                    Name = "name",
                    Description = "description",
                    PricePerUnit = "10.50",
                },
            ],
            NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            OnDemand = true,
            PauseAtNextBillingDate = true,
            PaymentFrequencyCount = 0,
            PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
            PreviousBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ProductID = "product_id",
            Quantity = 0,
            RecurringPreTaxAmount = 0,
            Status = Subscriptions::SubscriptionStatus.Pending,
            SubscriptionID = "subscription_id",
            SubscriptionPeriodCount = 0,
            SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
            TaxInclusive = true,
            TrialPeriodDays = 0,
            TrialType = Subscriptions::TrialType.None,
            CancellationComment = "cancellation_comment",
            CancellationFeedback = Subscriptions::CancellationFeedback.TooExpensive,
            CancelledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CancelledBy = new()
            {
                ActorType = Subscriptions::ActorType.Customer,
                Email = "email",
                Name = "name",
            },
            CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
            CustomFieldResponses = [new() { Key = "key", Value = "value" }],
            CustomerBusinessName = "customer_business_name",
            DiscountCyclesRemaining = 0,
            DiscountID = "discount_id",
            Discounts =
            [
                new()
                {
                    Amount = 0,
                    BusinessID = "business_id",
                    Code = "code",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    DiscountID = "discount_id",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    Position = 0,
                    PreserveOnPlanChange = true,
                    RestrictedTo = ["string"],
                    TimesUsed = 0,
                    Type = Discounts::DiscountType.Flat,
                    CyclesRemaining = 0,
                    ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Name = "name",
                    SubscriptionCycles = 0,
                    UsageLimit = 0,
                },
            ],
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PausedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentMethodID = "payment_method_id",
            PaymentTermsDays = 0,
            ResumesAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ScheduledChange = new()
            {
                ID = "id",
                Addons =
                [
                    new()
                    {
                        AddonID = "addon_id",
                        Name = "name",
                        Quantity = 0,
                    },
                ],
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentFrequencyCount = 1,
                PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                ProductID = "product_id",
                Quantity = 0,
                RecurringPreTaxAmount = 70797,
                TaxInclusive = false,
                ProductDescription = "product_description",
                ProductName = "product_name",
            },
            TaxID = "tax_id",
            TrialAmount = 0,
            TrialEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            TrialStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            UsageThresholdAmount = 0,
            UsageThresholdFailureAction = Subscriptions::UsageThresholdFailureAction.Hold,
            PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentID = "payment_id",
        };

        Subscription copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class IntersectionMember1Test : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new IntersectionMember1
        {
            PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentID = "payment_id",
        };

        JsonElement expectedPayloadType = JsonSerializer.SerializeToElement("Subscription");
        DateTimeOffset expectedPastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedPaymentID = "payment_id";

        Assert.True(JsonElement.DeepEquals(expectedPayloadType, model.PayloadType));
        Assert.Equal(expectedPastDueEndsAt, model.PastDueEndsAt);
        Assert.Equal(expectedPaymentID, model.PaymentID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new IntersectionMember1
        {
            PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentID = "payment_id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<IntersectionMember1>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new IntersectionMember1
        {
            PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentID = "payment_id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<IntersectionMember1>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        JsonElement expectedPayloadType = JsonSerializer.SerializeToElement("Subscription");
        DateTimeOffset expectedPastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedPaymentID = "payment_id";

        Assert.True(JsonElement.DeepEquals(expectedPayloadType, deserialized.PayloadType));
        Assert.Equal(expectedPastDueEndsAt, deserialized.PastDueEndsAt);
        Assert.Equal(expectedPaymentID, deserialized.PaymentID);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new IntersectionMember1
        {
            PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentID = "payment_id",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new IntersectionMember1 { };

        Assert.Null(model.PastDueEndsAt);
        Assert.False(model.RawData.ContainsKey("past_due_ends_at"));
        Assert.Null(model.PaymentID);
        Assert.False(model.RawData.ContainsKey("payment_id"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new IntersectionMember1 { };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new IntersectionMember1 { PastDueEndsAt = null, PaymentID = null };

        Assert.Null(model.PastDueEndsAt);
        Assert.True(model.RawData.ContainsKey("past_due_ends_at"));
        Assert.Null(model.PaymentID);
        Assert.True(model.RawData.ContainsKey("payment_id"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new IntersectionMember1 { PastDueEndsAt = null, PaymentID = null };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new IntersectionMember1
        {
            PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentID = "payment_id",
        };

        IntersectionMember1 copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class RefundTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Refund
        {
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            IsPartial = true,
            IsRefundedByEthoca = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PaymentID = "payment_id",
            RefundID = "refund_id",
            Status = Refunds::RefundStatus.Succeeded,
            Amount = 0,
            Currency = Currency.Aed,
            Fee = new() { Amount = 0, Currency = Currency.Aed },
            NetworkReference = "network_reference",
            NetworkReferenceType = Refunds::RefundNetworkReferenceType.AcquirerReferenceNumber,
            NetworkReferenceUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Reason = "reason",
        };

        string expectedBrandID = "brand_id";
        string expectedBusinessID = "business_id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        Payments::CustomerLimitedDetails expectedCustomer = new()
        {
            CustomerID = "customer_id",
            Email = "email",
            Name = "name",
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PhoneNumber = "phone_number",
        };
        bool expectedIsPartial = true;
        bool expectedIsRefundedByEthoca = true;
        Dictionary<string, MetadataItem> expectedMetadata = new() { { "foo", "string" } };
        string expectedPaymentID = "payment_id";
        string expectedRefundID = "refund_id";
        ApiEnum<string, Refunds::RefundStatus> expectedStatus = Refunds::RefundStatus.Succeeded;
        int expectedAmount = 0;
        ApiEnum<string, Currency> expectedCurrency = Currency.Aed;
        FeeAmount expectedFee = new() { Amount = 0, Currency = Currency.Aed };
        string expectedNetworkReference = "network_reference";
        ApiEnum<string, Refunds::RefundNetworkReferenceType> expectedNetworkReferenceType =
            Refunds::RefundNetworkReferenceType.AcquirerReferenceNumber;
        DateTimeOffset expectedNetworkReferenceUpdatedAt = DateTimeOffset.Parse(
            "2019-12-27T18:11:19.117Z"
        );
        string expectedReason = "reason";
        JsonElement expectedPayloadType = JsonSerializer.SerializeToElement("Refund");

        Assert.Equal(expectedBrandID, model.BrandID);
        Assert.Equal(expectedBusinessID, model.BusinessID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedCustomer, model.Customer);
        Assert.Equal(expectedIsPartial, model.IsPartial);
        Assert.Equal(expectedIsRefundedByEthoca, model.IsRefundedByEthoca);
        Assert.Equal(expectedMetadata.Count, model.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(model.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.Metadata[item.Key]);
        }
        Assert.Equal(expectedPaymentID, model.PaymentID);
        Assert.Equal(expectedRefundID, model.RefundID);
        Assert.Equal(expectedStatus, model.Status);
        Assert.Equal(expectedAmount, model.Amount);
        Assert.Equal(expectedCurrency, model.Currency);
        Assert.Equal(expectedFee, model.Fee);
        Assert.Equal(expectedNetworkReference, model.NetworkReference);
        Assert.Equal(expectedNetworkReferenceType, model.NetworkReferenceType);
        Assert.Equal(expectedNetworkReferenceUpdatedAt, model.NetworkReferenceUpdatedAt);
        Assert.Equal(expectedReason, model.Reason);
        Assert.True(JsonElement.DeepEquals(expectedPayloadType, model.PayloadType));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Refund
        {
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            IsPartial = true,
            IsRefundedByEthoca = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PaymentID = "payment_id",
            RefundID = "refund_id",
            Status = Refunds::RefundStatus.Succeeded,
            Amount = 0,
            Currency = Currency.Aed,
            Fee = new() { Amount = 0, Currency = Currency.Aed },
            NetworkReference = "network_reference",
            NetworkReferenceType = Refunds::RefundNetworkReferenceType.AcquirerReferenceNumber,
            NetworkReferenceUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Reason = "reason",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Refund>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Refund
        {
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            IsPartial = true,
            IsRefundedByEthoca = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PaymentID = "payment_id",
            RefundID = "refund_id",
            Status = Refunds::RefundStatus.Succeeded,
            Amount = 0,
            Currency = Currency.Aed,
            Fee = new() { Amount = 0, Currency = Currency.Aed },
            NetworkReference = "network_reference",
            NetworkReferenceType = Refunds::RefundNetworkReferenceType.AcquirerReferenceNumber,
            NetworkReferenceUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Reason = "reason",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Refund>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        string expectedBrandID = "brand_id";
        string expectedBusinessID = "business_id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        Payments::CustomerLimitedDetails expectedCustomer = new()
        {
            CustomerID = "customer_id",
            Email = "email",
            Name = "name",
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PhoneNumber = "phone_number",
        };
        bool expectedIsPartial = true;
        bool expectedIsRefundedByEthoca = true;
        Dictionary<string, MetadataItem> expectedMetadata = new() { { "foo", "string" } };
        string expectedPaymentID = "payment_id";
        string expectedRefundID = "refund_id";
        ApiEnum<string, Refunds::RefundStatus> expectedStatus = Refunds::RefundStatus.Succeeded;
        int expectedAmount = 0;
        ApiEnum<string, Currency> expectedCurrency = Currency.Aed;
        FeeAmount expectedFee = new() { Amount = 0, Currency = Currency.Aed };
        string expectedNetworkReference = "network_reference";
        ApiEnum<string, Refunds::RefundNetworkReferenceType> expectedNetworkReferenceType =
            Refunds::RefundNetworkReferenceType.AcquirerReferenceNumber;
        DateTimeOffset expectedNetworkReferenceUpdatedAt = DateTimeOffset.Parse(
            "2019-12-27T18:11:19.117Z"
        );
        string expectedReason = "reason";
        JsonElement expectedPayloadType = JsonSerializer.SerializeToElement("Refund");

        Assert.Equal(expectedBrandID, deserialized.BrandID);
        Assert.Equal(expectedBusinessID, deserialized.BusinessID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedCustomer, deserialized.Customer);
        Assert.Equal(expectedIsPartial, deserialized.IsPartial);
        Assert.Equal(expectedIsRefundedByEthoca, deserialized.IsRefundedByEthoca);
        Assert.Equal(expectedMetadata.Count, deserialized.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(deserialized.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.Metadata[item.Key]);
        }
        Assert.Equal(expectedPaymentID, deserialized.PaymentID);
        Assert.Equal(expectedRefundID, deserialized.RefundID);
        Assert.Equal(expectedStatus, deserialized.Status);
        Assert.Equal(expectedAmount, deserialized.Amount);
        Assert.Equal(expectedCurrency, deserialized.Currency);
        Assert.Equal(expectedFee, deserialized.Fee);
        Assert.Equal(expectedNetworkReference, deserialized.NetworkReference);
        Assert.Equal(expectedNetworkReferenceType, deserialized.NetworkReferenceType);
        Assert.Equal(expectedNetworkReferenceUpdatedAt, deserialized.NetworkReferenceUpdatedAt);
        Assert.Equal(expectedReason, deserialized.Reason);
        Assert.True(JsonElement.DeepEquals(expectedPayloadType, deserialized.PayloadType));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Refund
        {
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            IsPartial = true,
            IsRefundedByEthoca = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PaymentID = "payment_id",
            RefundID = "refund_id",
            Status = Refunds::RefundStatus.Succeeded,
            Amount = 0,
            Currency = Currency.Aed,
            Fee = new() { Amount = 0, Currency = Currency.Aed },
            NetworkReference = "network_reference",
            NetworkReferenceType = Refunds::RefundNetworkReferenceType.AcquirerReferenceNumber,
            NetworkReferenceUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Reason = "reason",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Refund
        {
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            IsPartial = true,
            IsRefundedByEthoca = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PaymentID = "payment_id",
            RefundID = "refund_id",
            Status = Refunds::RefundStatus.Succeeded,
            Amount = 0,
            NetworkReference = "network_reference",
            NetworkReferenceUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Reason = "reason",
        };

        Assert.Null(model.Currency);
        Assert.False(model.RawData.ContainsKey("currency"));
        Assert.Null(model.Fee);
        Assert.False(model.RawData.ContainsKey("fee"));
        Assert.Null(model.NetworkReferenceType);
        Assert.False(model.RawData.ContainsKey("network_reference_type"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Refund
        {
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            IsPartial = true,
            IsRefundedByEthoca = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PaymentID = "payment_id",
            RefundID = "refund_id",
            Status = Refunds::RefundStatus.Succeeded,
            Amount = 0,
            NetworkReference = "network_reference",
            NetworkReferenceUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Reason = "reason",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Refund
        {
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            IsPartial = true,
            IsRefundedByEthoca = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PaymentID = "payment_id",
            RefundID = "refund_id",
            Status = Refunds::RefundStatus.Succeeded,
            Amount = 0,
            NetworkReference = "network_reference",
            NetworkReferenceUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Reason = "reason",

            // Null should be interpreted as omitted for these properties
            Currency = null,
            Fee = null,
            NetworkReferenceType = null,
        };

        Assert.Null(model.Currency);
        Assert.False(model.RawData.ContainsKey("currency"));
        Assert.Null(model.Fee);
        Assert.False(model.RawData.ContainsKey("fee"));
        Assert.Null(model.NetworkReferenceType);
        Assert.False(model.RawData.ContainsKey("network_reference_type"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Refund
        {
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            IsPartial = true,
            IsRefundedByEthoca = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PaymentID = "payment_id",
            RefundID = "refund_id",
            Status = Refunds::RefundStatus.Succeeded,
            Amount = 0,
            NetworkReference = "network_reference",
            NetworkReferenceUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Reason = "reason",

            // Null should be interpreted as omitted for these properties
            Currency = null,
            Fee = null,
            NetworkReferenceType = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Refund
        {
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            IsPartial = true,
            IsRefundedByEthoca = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PaymentID = "payment_id",
            RefundID = "refund_id",
            Status = Refunds::RefundStatus.Succeeded,
            Currency = Currency.Aed,
            Fee = new() { Amount = 0, Currency = Currency.Aed },
            NetworkReferenceType = Refunds::RefundNetworkReferenceType.AcquirerReferenceNumber,
        };

        Assert.Null(model.Amount);
        Assert.False(model.RawData.ContainsKey("amount"));
        Assert.Null(model.NetworkReference);
        Assert.False(model.RawData.ContainsKey("network_reference"));
        Assert.Null(model.NetworkReferenceUpdatedAt);
        Assert.False(model.RawData.ContainsKey("network_reference_updated_at"));
        Assert.Null(model.Reason);
        Assert.False(model.RawData.ContainsKey("reason"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Refund
        {
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            IsPartial = true,
            IsRefundedByEthoca = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PaymentID = "payment_id",
            RefundID = "refund_id",
            Status = Refunds::RefundStatus.Succeeded,
            Currency = Currency.Aed,
            Fee = new() { Amount = 0, Currency = Currency.Aed },
            NetworkReferenceType = Refunds::RefundNetworkReferenceType.AcquirerReferenceNumber,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Refund
        {
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            IsPartial = true,
            IsRefundedByEthoca = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PaymentID = "payment_id",
            RefundID = "refund_id",
            Status = Refunds::RefundStatus.Succeeded,
            Currency = Currency.Aed,
            Fee = new() { Amount = 0, Currency = Currency.Aed },
            NetworkReferenceType = Refunds::RefundNetworkReferenceType.AcquirerReferenceNumber,

            Amount = null,
            NetworkReference = null,
            NetworkReferenceUpdatedAt = null,
            Reason = null,
        };

        Assert.Null(model.Amount);
        Assert.True(model.RawData.ContainsKey("amount"));
        Assert.Null(model.NetworkReference);
        Assert.True(model.RawData.ContainsKey("network_reference"));
        Assert.Null(model.NetworkReferenceUpdatedAt);
        Assert.True(model.RawData.ContainsKey("network_reference_updated_at"));
        Assert.Null(model.Reason);
        Assert.True(model.RawData.ContainsKey("reason"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Refund
        {
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            IsPartial = true,
            IsRefundedByEthoca = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PaymentID = "payment_id",
            RefundID = "refund_id",
            Status = Refunds::RefundStatus.Succeeded,
            Currency = Currency.Aed,
            Fee = new() { Amount = 0, Currency = Currency.Aed },
            NetworkReferenceType = Refunds::RefundNetworkReferenceType.AcquirerReferenceNumber,

            Amount = null,
            NetworkReference = null,
            NetworkReferenceUpdatedAt = null,
            Reason = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Refund
        {
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            IsPartial = true,
            IsRefundedByEthoca = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PaymentID = "payment_id",
            RefundID = "refund_id",
            Status = Refunds::RefundStatus.Succeeded,
            Amount = 0,
            Currency = Currency.Aed,
            Fee = new() { Amount = 0, Currency = Currency.Aed },
            NetworkReference = "network_reference",
            NetworkReferenceType = Refunds::RefundNetworkReferenceType.AcquirerReferenceNumber,
            NetworkReferenceUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Reason = "reason",
        };

        Refund copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class DisputeTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Dispute
        {
            AcceptedPolicies =
            [
                new()
                {
                    BrandID = "brand_id",
                    TermsOfService = "terms_of_service",
                    PrivacyPolicy = "privacy_policy",
                    RefundPolicy = "refund_policy",
                },
            ],
            Amount = "amount",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = "currency",
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            DisputeID = "dispute_id",
            DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
            DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
            PaymentID = "payment_id",
            PaymentProvider = Disputes::PaymentProvider.Stripe,
            RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DraftUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Fee = new() { Amount = 0, Currency = Currency.Aed },
            IsResolvedByRdr = true,
            Network = "network",
            NetworkReasonCode = "network_reason_code",
            Reason = "reason",
            ReasonTitle = "reason_title",
            Remarks = "remarks",
            TermsAcceptedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        List<Payments::AcceptedPolicy> expectedAcceptedPolicies =
        [
            new()
            {
                BrandID = "brand_id",
                TermsOfService = "terms_of_service",
                PrivacyPolicy = "privacy_policy",
                RefundPolicy = "refund_policy",
            },
        ];
        string expectedAmount = "amount";
        string expectedBrandID = "brand_id";
        string expectedBusinessID = "business_id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedCurrency = "currency";
        Payments::CustomerLimitedDetails expectedCustomer = new()
        {
            CustomerID = "customer_id",
            Email = "email",
            Name = "name",
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PhoneNumber = "phone_number",
        };
        string expectedDisputeID = "dispute_id";
        ApiEnum<string, Disputes::DisputeDisputeStage> expectedDisputeStage =
            Disputes::DisputeDisputeStage.PreDispute;
        ApiEnum<string, Disputes::DisputeDisputeStatus> expectedDisputeStatus =
            Disputes::DisputeDisputeStatus.DisputeOpened;
        string expectedPaymentID = "payment_id";
        ApiEnum<string, Disputes::PaymentProvider> expectedPaymentProvider =
            Disputes::PaymentProvider.Stripe;
        DateTimeOffset expectedRespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        DateTimeOffset expectedDraftUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        FeeAmount expectedFee = new() { Amount = 0, Currency = Currency.Aed };
        bool expectedIsResolvedByRdr = true;
        string expectedNetwork = "network";
        string expectedNetworkReasonCode = "network_reason_code";
        string expectedReason = "reason";
        string expectedReasonTitle = "reason_title";
        string expectedRemarks = "remarks";
        DateTimeOffset expectedTermsAcceptedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        JsonElement expectedPayloadType = JsonSerializer.SerializeToElement("Dispute");

        Assert.Equal(expectedAcceptedPolicies.Count, model.AcceptedPolicies.Count);
        for (int i = 0; i < expectedAcceptedPolicies.Count; i++)
        {
            Assert.Equal(expectedAcceptedPolicies[i], model.AcceptedPolicies[i]);
        }
        Assert.Equal(expectedAmount, model.Amount);
        Assert.Equal(expectedBrandID, model.BrandID);
        Assert.Equal(expectedBusinessID, model.BusinessID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedCurrency, model.Currency);
        Assert.Equal(expectedCustomer, model.Customer);
        Assert.Equal(expectedDisputeID, model.DisputeID);
        Assert.Equal(expectedDisputeStage, model.DisputeStage);
        Assert.Equal(expectedDisputeStatus, model.DisputeStatus);
        Assert.Equal(expectedPaymentID, model.PaymentID);
        Assert.Equal(expectedPaymentProvider, model.PaymentProvider);
        Assert.Equal(expectedRespondBy, model.RespondBy);
        Assert.Equal(expectedDraftUpdatedAt, model.DraftUpdatedAt);
        Assert.Equal(expectedFee, model.Fee);
        Assert.Equal(expectedIsResolvedByRdr, model.IsResolvedByRdr);
        Assert.Equal(expectedNetwork, model.Network);
        Assert.Equal(expectedNetworkReasonCode, model.NetworkReasonCode);
        Assert.Equal(expectedReason, model.Reason);
        Assert.Equal(expectedReasonTitle, model.ReasonTitle);
        Assert.Equal(expectedRemarks, model.Remarks);
        Assert.Equal(expectedTermsAcceptedAt, model.TermsAcceptedAt);
        Assert.True(JsonElement.DeepEquals(expectedPayloadType, model.PayloadType));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Dispute
        {
            AcceptedPolicies =
            [
                new()
                {
                    BrandID = "brand_id",
                    TermsOfService = "terms_of_service",
                    PrivacyPolicy = "privacy_policy",
                    RefundPolicy = "refund_policy",
                },
            ],
            Amount = "amount",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = "currency",
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            DisputeID = "dispute_id",
            DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
            DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
            PaymentID = "payment_id",
            PaymentProvider = Disputes::PaymentProvider.Stripe,
            RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DraftUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Fee = new() { Amount = 0, Currency = Currency.Aed },
            IsResolvedByRdr = true,
            Network = "network",
            NetworkReasonCode = "network_reason_code",
            Reason = "reason",
            ReasonTitle = "reason_title",
            Remarks = "remarks",
            TermsAcceptedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Dispute>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Dispute
        {
            AcceptedPolicies =
            [
                new()
                {
                    BrandID = "brand_id",
                    TermsOfService = "terms_of_service",
                    PrivacyPolicy = "privacy_policy",
                    RefundPolicy = "refund_policy",
                },
            ],
            Amount = "amount",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = "currency",
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            DisputeID = "dispute_id",
            DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
            DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
            PaymentID = "payment_id",
            PaymentProvider = Disputes::PaymentProvider.Stripe,
            RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DraftUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Fee = new() { Amount = 0, Currency = Currency.Aed },
            IsResolvedByRdr = true,
            Network = "network",
            NetworkReasonCode = "network_reason_code",
            Reason = "reason",
            ReasonTitle = "reason_title",
            Remarks = "remarks",
            TermsAcceptedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Dispute>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<Payments::AcceptedPolicy> expectedAcceptedPolicies =
        [
            new()
            {
                BrandID = "brand_id",
                TermsOfService = "terms_of_service",
                PrivacyPolicy = "privacy_policy",
                RefundPolicy = "refund_policy",
            },
        ];
        string expectedAmount = "amount";
        string expectedBrandID = "brand_id";
        string expectedBusinessID = "business_id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedCurrency = "currency";
        Payments::CustomerLimitedDetails expectedCustomer = new()
        {
            CustomerID = "customer_id",
            Email = "email",
            Name = "name",
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PhoneNumber = "phone_number",
        };
        string expectedDisputeID = "dispute_id";
        ApiEnum<string, Disputes::DisputeDisputeStage> expectedDisputeStage =
            Disputes::DisputeDisputeStage.PreDispute;
        ApiEnum<string, Disputes::DisputeDisputeStatus> expectedDisputeStatus =
            Disputes::DisputeDisputeStatus.DisputeOpened;
        string expectedPaymentID = "payment_id";
        ApiEnum<string, Disputes::PaymentProvider> expectedPaymentProvider =
            Disputes::PaymentProvider.Stripe;
        DateTimeOffset expectedRespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        DateTimeOffset expectedDraftUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        FeeAmount expectedFee = new() { Amount = 0, Currency = Currency.Aed };
        bool expectedIsResolvedByRdr = true;
        string expectedNetwork = "network";
        string expectedNetworkReasonCode = "network_reason_code";
        string expectedReason = "reason";
        string expectedReasonTitle = "reason_title";
        string expectedRemarks = "remarks";
        DateTimeOffset expectedTermsAcceptedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        JsonElement expectedPayloadType = JsonSerializer.SerializeToElement("Dispute");

        Assert.Equal(expectedAcceptedPolicies.Count, deserialized.AcceptedPolicies.Count);
        for (int i = 0; i < expectedAcceptedPolicies.Count; i++)
        {
            Assert.Equal(expectedAcceptedPolicies[i], deserialized.AcceptedPolicies[i]);
        }
        Assert.Equal(expectedAmount, deserialized.Amount);
        Assert.Equal(expectedBrandID, deserialized.BrandID);
        Assert.Equal(expectedBusinessID, deserialized.BusinessID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedCurrency, deserialized.Currency);
        Assert.Equal(expectedCustomer, deserialized.Customer);
        Assert.Equal(expectedDisputeID, deserialized.DisputeID);
        Assert.Equal(expectedDisputeStage, deserialized.DisputeStage);
        Assert.Equal(expectedDisputeStatus, deserialized.DisputeStatus);
        Assert.Equal(expectedPaymentID, deserialized.PaymentID);
        Assert.Equal(expectedPaymentProvider, deserialized.PaymentProvider);
        Assert.Equal(expectedRespondBy, deserialized.RespondBy);
        Assert.Equal(expectedDraftUpdatedAt, deserialized.DraftUpdatedAt);
        Assert.Equal(expectedFee, deserialized.Fee);
        Assert.Equal(expectedIsResolvedByRdr, deserialized.IsResolvedByRdr);
        Assert.Equal(expectedNetwork, deserialized.Network);
        Assert.Equal(expectedNetworkReasonCode, deserialized.NetworkReasonCode);
        Assert.Equal(expectedReason, deserialized.Reason);
        Assert.Equal(expectedReasonTitle, deserialized.ReasonTitle);
        Assert.Equal(expectedRemarks, deserialized.Remarks);
        Assert.Equal(expectedTermsAcceptedAt, deserialized.TermsAcceptedAt);
        Assert.True(JsonElement.DeepEquals(expectedPayloadType, deserialized.PayloadType));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Dispute
        {
            AcceptedPolicies =
            [
                new()
                {
                    BrandID = "brand_id",
                    TermsOfService = "terms_of_service",
                    PrivacyPolicy = "privacy_policy",
                    RefundPolicy = "refund_policy",
                },
            ],
            Amount = "amount",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = "currency",
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            DisputeID = "dispute_id",
            DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
            DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
            PaymentID = "payment_id",
            PaymentProvider = Disputes::PaymentProvider.Stripe,
            RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DraftUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Fee = new() { Amount = 0, Currency = Currency.Aed },
            IsResolvedByRdr = true,
            Network = "network",
            NetworkReasonCode = "network_reason_code",
            Reason = "reason",
            ReasonTitle = "reason_title",
            Remarks = "remarks",
            TermsAcceptedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Dispute
        {
            AcceptedPolicies =
            [
                new()
                {
                    BrandID = "brand_id",
                    TermsOfService = "terms_of_service",
                    PrivacyPolicy = "privacy_policy",
                    RefundPolicy = "refund_policy",
                },
            ],
            Amount = "amount",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = "currency",
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            DisputeID = "dispute_id",
            DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
            DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
            PaymentID = "payment_id",
            PaymentProvider = Disputes::PaymentProvider.Stripe,
            RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DraftUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            IsResolvedByRdr = true,
            Network = "network",
            NetworkReasonCode = "network_reason_code",
            Reason = "reason",
            ReasonTitle = "reason_title",
            Remarks = "remarks",
            TermsAcceptedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        Assert.Null(model.Fee);
        Assert.False(model.RawData.ContainsKey("fee"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Dispute
        {
            AcceptedPolicies =
            [
                new()
                {
                    BrandID = "brand_id",
                    TermsOfService = "terms_of_service",
                    PrivacyPolicy = "privacy_policy",
                    RefundPolicy = "refund_policy",
                },
            ],
            Amount = "amount",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = "currency",
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            DisputeID = "dispute_id",
            DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
            DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
            PaymentID = "payment_id",
            PaymentProvider = Disputes::PaymentProvider.Stripe,
            RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DraftUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            IsResolvedByRdr = true,
            Network = "network",
            NetworkReasonCode = "network_reason_code",
            Reason = "reason",
            ReasonTitle = "reason_title",
            Remarks = "remarks",
            TermsAcceptedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Dispute
        {
            AcceptedPolicies =
            [
                new()
                {
                    BrandID = "brand_id",
                    TermsOfService = "terms_of_service",
                    PrivacyPolicy = "privacy_policy",
                    RefundPolicy = "refund_policy",
                },
            ],
            Amount = "amount",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = "currency",
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            DisputeID = "dispute_id",
            DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
            DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
            PaymentID = "payment_id",
            PaymentProvider = Disputes::PaymentProvider.Stripe,
            RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DraftUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            IsResolvedByRdr = true,
            Network = "network",
            NetworkReasonCode = "network_reason_code",
            Reason = "reason",
            ReasonTitle = "reason_title",
            Remarks = "remarks",
            TermsAcceptedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),

            // Null should be interpreted as omitted for these properties
            Fee = null,
        };

        Assert.Null(model.Fee);
        Assert.False(model.RawData.ContainsKey("fee"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Dispute
        {
            AcceptedPolicies =
            [
                new()
                {
                    BrandID = "brand_id",
                    TermsOfService = "terms_of_service",
                    PrivacyPolicy = "privacy_policy",
                    RefundPolicy = "refund_policy",
                },
            ],
            Amount = "amount",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = "currency",
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            DisputeID = "dispute_id",
            DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
            DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
            PaymentID = "payment_id",
            PaymentProvider = Disputes::PaymentProvider.Stripe,
            RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DraftUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            IsResolvedByRdr = true,
            Network = "network",
            NetworkReasonCode = "network_reason_code",
            Reason = "reason",
            ReasonTitle = "reason_title",
            Remarks = "remarks",
            TermsAcceptedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),

            // Null should be interpreted as omitted for these properties
            Fee = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Dispute
        {
            AcceptedPolicies =
            [
                new()
                {
                    BrandID = "brand_id",
                    TermsOfService = "terms_of_service",
                    PrivacyPolicy = "privacy_policy",
                    RefundPolicy = "refund_policy",
                },
            ],
            Amount = "amount",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = "currency",
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            DisputeID = "dispute_id",
            DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
            DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
            PaymentID = "payment_id",
            PaymentProvider = Disputes::PaymentProvider.Stripe,
            RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Fee = new() { Amount = 0, Currency = Currency.Aed },
        };

        Assert.Null(model.DraftUpdatedAt);
        Assert.False(model.RawData.ContainsKey("draft_updated_at"));
        Assert.Null(model.IsResolvedByRdr);
        Assert.False(model.RawData.ContainsKey("is_resolved_by_rdr"));
        Assert.Null(model.Network);
        Assert.False(model.RawData.ContainsKey("network"));
        Assert.Null(model.NetworkReasonCode);
        Assert.False(model.RawData.ContainsKey("network_reason_code"));
        Assert.Null(model.Reason);
        Assert.False(model.RawData.ContainsKey("reason"));
        Assert.Null(model.ReasonTitle);
        Assert.False(model.RawData.ContainsKey("reason_title"));
        Assert.Null(model.Remarks);
        Assert.False(model.RawData.ContainsKey("remarks"));
        Assert.Null(model.TermsAcceptedAt);
        Assert.False(model.RawData.ContainsKey("terms_accepted_at"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Dispute
        {
            AcceptedPolicies =
            [
                new()
                {
                    BrandID = "brand_id",
                    TermsOfService = "terms_of_service",
                    PrivacyPolicy = "privacy_policy",
                    RefundPolicy = "refund_policy",
                },
            ],
            Amount = "amount",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = "currency",
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            DisputeID = "dispute_id",
            DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
            DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
            PaymentID = "payment_id",
            PaymentProvider = Disputes::PaymentProvider.Stripe,
            RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Fee = new() { Amount = 0, Currency = Currency.Aed },
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Dispute
        {
            AcceptedPolicies =
            [
                new()
                {
                    BrandID = "brand_id",
                    TermsOfService = "terms_of_service",
                    PrivacyPolicy = "privacy_policy",
                    RefundPolicy = "refund_policy",
                },
            ],
            Amount = "amount",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = "currency",
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            DisputeID = "dispute_id",
            DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
            DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
            PaymentID = "payment_id",
            PaymentProvider = Disputes::PaymentProvider.Stripe,
            RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Fee = new() { Amount = 0, Currency = Currency.Aed },

            DraftUpdatedAt = null,
            IsResolvedByRdr = null,
            Network = null,
            NetworkReasonCode = null,
            Reason = null,
            ReasonTitle = null,
            Remarks = null,
            TermsAcceptedAt = null,
        };

        Assert.Null(model.DraftUpdatedAt);
        Assert.True(model.RawData.ContainsKey("draft_updated_at"));
        Assert.Null(model.IsResolvedByRdr);
        Assert.True(model.RawData.ContainsKey("is_resolved_by_rdr"));
        Assert.Null(model.Network);
        Assert.True(model.RawData.ContainsKey("network"));
        Assert.Null(model.NetworkReasonCode);
        Assert.True(model.RawData.ContainsKey("network_reason_code"));
        Assert.Null(model.Reason);
        Assert.True(model.RawData.ContainsKey("reason"));
        Assert.Null(model.ReasonTitle);
        Assert.True(model.RawData.ContainsKey("reason_title"));
        Assert.Null(model.Remarks);
        Assert.True(model.RawData.ContainsKey("remarks"));
        Assert.Null(model.TermsAcceptedAt);
        Assert.True(model.RawData.ContainsKey("terms_accepted_at"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Dispute
        {
            AcceptedPolicies =
            [
                new()
                {
                    BrandID = "brand_id",
                    TermsOfService = "terms_of_service",
                    PrivacyPolicy = "privacy_policy",
                    RefundPolicy = "refund_policy",
                },
            ],
            Amount = "amount",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = "currency",
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            DisputeID = "dispute_id",
            DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
            DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
            PaymentID = "payment_id",
            PaymentProvider = Disputes::PaymentProvider.Stripe,
            RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Fee = new() { Amount = 0, Currency = Currency.Aed },

            DraftUpdatedAt = null,
            IsResolvedByRdr = null,
            Network = null,
            NetworkReasonCode = null,
            Reason = null,
            ReasonTitle = null,
            Remarks = null,
            TermsAcceptedAt = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Dispute
        {
            AcceptedPolicies =
            [
                new()
                {
                    BrandID = "brand_id",
                    TermsOfService = "terms_of_service",
                    PrivacyPolicy = "privacy_policy",
                    RefundPolicy = "refund_policy",
                },
            ],
            Amount = "amount",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = "currency",
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            DisputeID = "dispute_id",
            DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
            DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
            PaymentID = "payment_id",
            PaymentProvider = Disputes::PaymentProvider.Stripe,
            RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DraftUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Fee = new() { Amount = 0, Currency = Currency.Aed },
            IsResolvedByRdr = true,
            Network = "network",
            NetworkReasonCode = "network_reason_code",
            Reason = "reason",
            ReasonTitle = "reason_title",
            Remarks = "remarks",
            TermsAcceptedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        Dispute copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class LicenseKeyTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new LicenseKey
        {
            ID = "lic_123",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2024-01-01T00:00:00Z"),
            CustomerID = "cus_123",
            InstancesCount = 0,
            Key = "key",
            ProductID = "product_id",
            Source = LicenseKeys::LicenseKeySource.Auto,
            Status = LicenseKeys::LicenseKeyStatus.Active,
            ActivationsLimit = 5,
            ExpiresAt = DateTimeOffset.Parse("2024-12-31T23:59:59Z"),
            ExternalLicenseID = "external_license_id",
            PaymentID = "payment_id",
            SubscriptionID = "subscription_id",
        };

        string expectedID = "lic_123";
        string expectedBrandID = "brand_id";
        string expectedBusinessID = "business_id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2024-01-01T00:00:00Z");
        string expectedCustomerID = "cus_123";
        int expectedInstancesCount = 0;
        string expectedKey = "key";
        string expectedProductID = "product_id";
        ApiEnum<string, LicenseKeys::LicenseKeySource> expectedSource =
            LicenseKeys::LicenseKeySource.Auto;
        ApiEnum<string, LicenseKeys::LicenseKeyStatus> expectedStatus =
            LicenseKeys::LicenseKeyStatus.Active;
        int expectedActivationsLimit = 5;
        DateTimeOffset expectedExpiresAt = DateTimeOffset.Parse("2024-12-31T23:59:59Z");
        string expectedExternalLicenseID = "external_license_id";
        string expectedPaymentID = "payment_id";
        string expectedSubscriptionID = "subscription_id";
        JsonElement expectedPayloadType = JsonSerializer.SerializeToElement("LicenseKey");

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedBrandID, model.BrandID);
        Assert.Equal(expectedBusinessID, model.BusinessID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedCustomerID, model.CustomerID);
        Assert.Equal(expectedInstancesCount, model.InstancesCount);
        Assert.Equal(expectedKey, model.Key);
        Assert.Equal(expectedProductID, model.ProductID);
        Assert.Equal(expectedSource, model.Source);
        Assert.Equal(expectedStatus, model.Status);
        Assert.Equal(expectedActivationsLimit, model.ActivationsLimit);
        Assert.Equal(expectedExpiresAt, model.ExpiresAt);
        Assert.Equal(expectedExternalLicenseID, model.ExternalLicenseID);
        Assert.Equal(expectedPaymentID, model.PaymentID);
        Assert.Equal(expectedSubscriptionID, model.SubscriptionID);
        Assert.True(JsonElement.DeepEquals(expectedPayloadType, model.PayloadType));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new LicenseKey
        {
            ID = "lic_123",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2024-01-01T00:00:00Z"),
            CustomerID = "cus_123",
            InstancesCount = 0,
            Key = "key",
            ProductID = "product_id",
            Source = LicenseKeys::LicenseKeySource.Auto,
            Status = LicenseKeys::LicenseKeyStatus.Active,
            ActivationsLimit = 5,
            ExpiresAt = DateTimeOffset.Parse("2024-12-31T23:59:59Z"),
            ExternalLicenseID = "external_license_id",
            PaymentID = "payment_id",
            SubscriptionID = "subscription_id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<LicenseKey>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new LicenseKey
        {
            ID = "lic_123",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2024-01-01T00:00:00Z"),
            CustomerID = "cus_123",
            InstancesCount = 0,
            Key = "key",
            ProductID = "product_id",
            Source = LicenseKeys::LicenseKeySource.Auto,
            Status = LicenseKeys::LicenseKeyStatus.Active,
            ActivationsLimit = 5,
            ExpiresAt = DateTimeOffset.Parse("2024-12-31T23:59:59Z"),
            ExternalLicenseID = "external_license_id",
            PaymentID = "payment_id",
            SubscriptionID = "subscription_id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<LicenseKey>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "lic_123";
        string expectedBrandID = "brand_id";
        string expectedBusinessID = "business_id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2024-01-01T00:00:00Z");
        string expectedCustomerID = "cus_123";
        int expectedInstancesCount = 0;
        string expectedKey = "key";
        string expectedProductID = "product_id";
        ApiEnum<string, LicenseKeys::LicenseKeySource> expectedSource =
            LicenseKeys::LicenseKeySource.Auto;
        ApiEnum<string, LicenseKeys::LicenseKeyStatus> expectedStatus =
            LicenseKeys::LicenseKeyStatus.Active;
        int expectedActivationsLimit = 5;
        DateTimeOffset expectedExpiresAt = DateTimeOffset.Parse("2024-12-31T23:59:59Z");
        string expectedExternalLicenseID = "external_license_id";
        string expectedPaymentID = "payment_id";
        string expectedSubscriptionID = "subscription_id";
        JsonElement expectedPayloadType = JsonSerializer.SerializeToElement("LicenseKey");

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedBrandID, deserialized.BrandID);
        Assert.Equal(expectedBusinessID, deserialized.BusinessID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedCustomerID, deserialized.CustomerID);
        Assert.Equal(expectedInstancesCount, deserialized.InstancesCount);
        Assert.Equal(expectedKey, deserialized.Key);
        Assert.Equal(expectedProductID, deserialized.ProductID);
        Assert.Equal(expectedSource, deserialized.Source);
        Assert.Equal(expectedStatus, deserialized.Status);
        Assert.Equal(expectedActivationsLimit, deserialized.ActivationsLimit);
        Assert.Equal(expectedExpiresAt, deserialized.ExpiresAt);
        Assert.Equal(expectedExternalLicenseID, deserialized.ExternalLicenseID);
        Assert.Equal(expectedPaymentID, deserialized.PaymentID);
        Assert.Equal(expectedSubscriptionID, deserialized.SubscriptionID);
        Assert.True(JsonElement.DeepEquals(expectedPayloadType, deserialized.PayloadType));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new LicenseKey
        {
            ID = "lic_123",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2024-01-01T00:00:00Z"),
            CustomerID = "cus_123",
            InstancesCount = 0,
            Key = "key",
            ProductID = "product_id",
            Source = LicenseKeys::LicenseKeySource.Auto,
            Status = LicenseKeys::LicenseKeyStatus.Active,
            ActivationsLimit = 5,
            ExpiresAt = DateTimeOffset.Parse("2024-12-31T23:59:59Z"),
            ExternalLicenseID = "external_license_id",
            PaymentID = "payment_id",
            SubscriptionID = "subscription_id",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new LicenseKey
        {
            ID = "lic_123",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2024-01-01T00:00:00Z"),
            CustomerID = "cus_123",
            InstancesCount = 0,
            Key = "key",
            ProductID = "product_id",
            Source = LicenseKeys::LicenseKeySource.Auto,
            Status = LicenseKeys::LicenseKeyStatus.Active,
        };

        Assert.Null(model.ActivationsLimit);
        Assert.False(model.RawData.ContainsKey("activations_limit"));
        Assert.Null(model.ExpiresAt);
        Assert.False(model.RawData.ContainsKey("expires_at"));
        Assert.Null(model.ExternalLicenseID);
        Assert.False(model.RawData.ContainsKey("external_license_id"));
        Assert.Null(model.PaymentID);
        Assert.False(model.RawData.ContainsKey("payment_id"));
        Assert.Null(model.SubscriptionID);
        Assert.False(model.RawData.ContainsKey("subscription_id"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new LicenseKey
        {
            ID = "lic_123",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2024-01-01T00:00:00Z"),
            CustomerID = "cus_123",
            InstancesCount = 0,
            Key = "key",
            ProductID = "product_id",
            Source = LicenseKeys::LicenseKeySource.Auto,
            Status = LicenseKeys::LicenseKeyStatus.Active,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new LicenseKey
        {
            ID = "lic_123",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2024-01-01T00:00:00Z"),
            CustomerID = "cus_123",
            InstancesCount = 0,
            Key = "key",
            ProductID = "product_id",
            Source = LicenseKeys::LicenseKeySource.Auto,
            Status = LicenseKeys::LicenseKeyStatus.Active,

            ActivationsLimit = null,
            ExpiresAt = null,
            ExternalLicenseID = null,
            PaymentID = null,
            SubscriptionID = null,
        };

        Assert.Null(model.ActivationsLimit);
        Assert.True(model.RawData.ContainsKey("activations_limit"));
        Assert.Null(model.ExpiresAt);
        Assert.True(model.RawData.ContainsKey("expires_at"));
        Assert.Null(model.ExternalLicenseID);
        Assert.True(model.RawData.ContainsKey("external_license_id"));
        Assert.Null(model.PaymentID);
        Assert.True(model.RawData.ContainsKey("payment_id"));
        Assert.Null(model.SubscriptionID);
        Assert.True(model.RawData.ContainsKey("subscription_id"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new LicenseKey
        {
            ID = "lic_123",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2024-01-01T00:00:00Z"),
            CustomerID = "cus_123",
            InstancesCount = 0,
            Key = "key",
            ProductID = "product_id",
            Source = LicenseKeys::LicenseKeySource.Auto,
            Status = LicenseKeys::LicenseKeyStatus.Active,

            ActivationsLimit = null,
            ExpiresAt = null,
            ExternalLicenseID = null,
            PaymentID = null,
            SubscriptionID = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new LicenseKey
        {
            ID = "lic_123",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2024-01-01T00:00:00Z"),
            CustomerID = "cus_123",
            InstancesCount = 0,
            Key = "key",
            ProductID = "product_id",
            Source = LicenseKeys::LicenseKeySource.Auto,
            Status = LicenseKeys::LicenseKeyStatus.Active,
            ActivationsLimit = 5,
            ExpiresAt = DateTimeOffset.Parse("2024-12-31T23:59:59Z"),
            ExternalLicenseID = "external_license_id",
            PaymentID = "payment_id",
            SubscriptionID = "subscription_id",
        };

        LicenseKey copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class PayoutTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Payout
        {
            Amount = 0,
            BusinessID = "business_id",
            Chargebacks = 0,
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = Currency.Aed,
            Fee = 0,
            PaymentMethod = "payment_method",
            PayoutID = "payout_id",
            Refunds = 0,
            Status = Status.NotInitiated,
            Tax = 0,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Name = "name",
            PayoutDocumentUrl = "payout_document_url",
            Remarks = "remarks",
        };

        long expectedAmount = 0;
        string expectedBusinessID = "business_id";
        long expectedChargebacks = 0;
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, Currency> expectedCurrency = Currency.Aed;
        long expectedFee = 0;
        JsonElement expectedPayloadType = JsonSerializer.SerializeToElement("Payout");
        string expectedPaymentMethod = "payment_method";
        string expectedPayoutID = "payout_id";
        long expectedRefunds = 0;
        ApiEnum<string, Status> expectedStatus = Status.NotInitiated;
        long expectedTax = 0;
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedName = "name";
        string expectedPayoutDocumentUrl = "payout_document_url";
        string expectedRemarks = "remarks";

        Assert.Equal(expectedAmount, model.Amount);
        Assert.Equal(expectedBusinessID, model.BusinessID);
        Assert.Equal(expectedChargebacks, model.Chargebacks);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedCurrency, model.Currency);
        Assert.Equal(expectedFee, model.Fee);
        Assert.True(JsonElement.DeepEquals(expectedPayloadType, model.PayloadType));
        Assert.Equal(expectedPaymentMethod, model.PaymentMethod);
        Assert.Equal(expectedPayoutID, model.PayoutID);
        Assert.Equal(expectedRefunds, model.Refunds);
        Assert.Equal(expectedStatus, model.Status);
        Assert.Equal(expectedTax, model.Tax);
        Assert.Equal(expectedUpdatedAt, model.UpdatedAt);
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedPayoutDocumentUrl, model.PayoutDocumentUrl);
        Assert.Equal(expectedRemarks, model.Remarks);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Payout
        {
            Amount = 0,
            BusinessID = "business_id",
            Chargebacks = 0,
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = Currency.Aed,
            Fee = 0,
            PaymentMethod = "payment_method",
            PayoutID = "payout_id",
            Refunds = 0,
            Status = Status.NotInitiated,
            Tax = 0,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Name = "name",
            PayoutDocumentUrl = "payout_document_url",
            Remarks = "remarks",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Payout>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Payout
        {
            Amount = 0,
            BusinessID = "business_id",
            Chargebacks = 0,
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = Currency.Aed,
            Fee = 0,
            PaymentMethod = "payment_method",
            PayoutID = "payout_id",
            Refunds = 0,
            Status = Status.NotInitiated,
            Tax = 0,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Name = "name",
            PayoutDocumentUrl = "payout_document_url",
            Remarks = "remarks",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Payout>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        long expectedAmount = 0;
        string expectedBusinessID = "business_id";
        long expectedChargebacks = 0;
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, Currency> expectedCurrency = Currency.Aed;
        long expectedFee = 0;
        JsonElement expectedPayloadType = JsonSerializer.SerializeToElement("Payout");
        string expectedPaymentMethod = "payment_method";
        string expectedPayoutID = "payout_id";
        long expectedRefunds = 0;
        ApiEnum<string, Status> expectedStatus = Status.NotInitiated;
        long expectedTax = 0;
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedName = "name";
        string expectedPayoutDocumentUrl = "payout_document_url";
        string expectedRemarks = "remarks";

        Assert.Equal(expectedAmount, deserialized.Amount);
        Assert.Equal(expectedBusinessID, deserialized.BusinessID);
        Assert.Equal(expectedChargebacks, deserialized.Chargebacks);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedCurrency, deserialized.Currency);
        Assert.Equal(expectedFee, deserialized.Fee);
        Assert.True(JsonElement.DeepEquals(expectedPayloadType, deserialized.PayloadType));
        Assert.Equal(expectedPaymentMethod, deserialized.PaymentMethod);
        Assert.Equal(expectedPayoutID, deserialized.PayoutID);
        Assert.Equal(expectedRefunds, deserialized.Refunds);
        Assert.Equal(expectedStatus, deserialized.Status);
        Assert.Equal(expectedTax, deserialized.Tax);
        Assert.Equal(expectedUpdatedAt, deserialized.UpdatedAt);
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedPayoutDocumentUrl, deserialized.PayoutDocumentUrl);
        Assert.Equal(expectedRemarks, deserialized.Remarks);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Payout
        {
            Amount = 0,
            BusinessID = "business_id",
            Chargebacks = 0,
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = Currency.Aed,
            Fee = 0,
            PaymentMethod = "payment_method",
            PayoutID = "payout_id",
            Refunds = 0,
            Status = Status.NotInitiated,
            Tax = 0,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Name = "name",
            PayoutDocumentUrl = "payout_document_url",
            Remarks = "remarks",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Payout
        {
            Amount = 0,
            BusinessID = "business_id",
            Chargebacks = 0,
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = Currency.Aed,
            Fee = 0,
            PaymentMethod = "payment_method",
            PayoutID = "payout_id",
            Refunds = 0,
            Status = Status.NotInitiated,
            Tax = 0,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        Assert.Null(model.Name);
        Assert.False(model.RawData.ContainsKey("name"));
        Assert.Null(model.PayoutDocumentUrl);
        Assert.False(model.RawData.ContainsKey("payout_document_url"));
        Assert.Null(model.Remarks);
        Assert.False(model.RawData.ContainsKey("remarks"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Payout
        {
            Amount = 0,
            BusinessID = "business_id",
            Chargebacks = 0,
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = Currency.Aed,
            Fee = 0,
            PaymentMethod = "payment_method",
            PayoutID = "payout_id",
            Refunds = 0,
            Status = Status.NotInitiated,
            Tax = 0,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Payout
        {
            Amount = 0,
            BusinessID = "business_id",
            Chargebacks = 0,
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = Currency.Aed,
            Fee = 0,
            PaymentMethod = "payment_method",
            PayoutID = "payout_id",
            Refunds = 0,
            Status = Status.NotInitiated,
            Tax = 0,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),

            Name = null,
            PayoutDocumentUrl = null,
            Remarks = null,
        };

        Assert.Null(model.Name);
        Assert.True(model.RawData.ContainsKey("name"));
        Assert.Null(model.PayoutDocumentUrl);
        Assert.True(model.RawData.ContainsKey("payout_document_url"));
        Assert.Null(model.Remarks);
        Assert.True(model.RawData.ContainsKey("remarks"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Payout
        {
            Amount = 0,
            BusinessID = "business_id",
            Chargebacks = 0,
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = Currency.Aed,
            Fee = 0,
            PaymentMethod = "payment_method",
            PayoutID = "payout_id",
            Refunds = 0,
            Status = Status.NotInitiated,
            Tax = 0,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),

            Name = null,
            PayoutDocumentUrl = null,
            Remarks = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Payout
        {
            Amount = 0,
            BusinessID = "business_id",
            Chargebacks = 0,
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = Currency.Aed,
            Fee = 0,
            PaymentMethod = "payment_method",
            PayoutID = "payout_id",
            Refunds = 0,
            Status = Status.NotInitiated,
            Tax = 0,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Name = "name",
            PayoutDocumentUrl = "payout_document_url",
            Remarks = "remarks",
        };

        Payout copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class StatusTest : TestBase
{
    [Theory]
    [InlineData(Status.NotInitiated)]
    [InlineData(Status.InProgress)]
    [InlineData(Status.OnHold)]
    [InlineData(Status.Failed)]
    [InlineData(Status.Success)]
    public void Validation_Works(Status rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Status> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Status>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<DodoPaymentsInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Status.NotInitiated)]
    [InlineData(Status.InProgress)]
    [InlineData(Status.OnHold)]
    [InlineData(Status.Failed)]
    [InlineData(Status.Success)]
    public void SerializationRoundtrip_Works(Status rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Status> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Status>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Status>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Status>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class CreditLedgerEntryTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CreditLedgerEntry
        {
            ID = "id",
            Amount = "amount",
            BalanceAfter = "balance_after",
            BalanceBefore = "balance_before",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditEntitlementID = "credit_entitlement_id",
            CustomerID = "customer_id",
            IsCredit = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            OverageAfter = "overage_after",
            OverageBefore = "overage_before",
            TransactionType = Balances::TransactionType.CreditAdded,
            Description = "description",
            GrantID = "grant_id",
            ReferenceID = "reference_id",
            ReferenceType = "reference_type",
        };

        string expectedID = "id";
        string expectedAmount = "amount";
        string expectedBalanceAfter = "balance_after";
        string expectedBalanceBefore = "balance_before";
        string expectedBrandID = "brand_id";
        string expectedBusinessID = "business_id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedCreditEntitlementID = "credit_entitlement_id";
        string expectedCustomerID = "customer_id";
        bool expectedIsCredit = true;
        Dictionary<string, MetadataItem> expectedMetadata = new() { { "foo", "string" } };
        string expectedOverageAfter = "overage_after";
        string expectedOverageBefore = "overage_before";
        ApiEnum<string, Balances::TransactionType> expectedTransactionType =
            Balances::TransactionType.CreditAdded;
        string expectedDescription = "description";
        string expectedGrantID = "grant_id";
        string expectedReferenceID = "reference_id";
        string expectedReferenceType = "reference_type";
        JsonElement expectedPayloadType = JsonSerializer.SerializeToElement("CreditLedgerEntry");

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedAmount, model.Amount);
        Assert.Equal(expectedBalanceAfter, model.BalanceAfter);
        Assert.Equal(expectedBalanceBefore, model.BalanceBefore);
        Assert.Equal(expectedBrandID, model.BrandID);
        Assert.Equal(expectedBusinessID, model.BusinessID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedCreditEntitlementID, model.CreditEntitlementID);
        Assert.Equal(expectedCustomerID, model.CustomerID);
        Assert.Equal(expectedIsCredit, model.IsCredit);
        Assert.Equal(expectedMetadata.Count, model.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(model.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.Metadata[item.Key]);
        }
        Assert.Equal(expectedOverageAfter, model.OverageAfter);
        Assert.Equal(expectedOverageBefore, model.OverageBefore);
        Assert.Equal(expectedTransactionType, model.TransactionType);
        Assert.Equal(expectedDescription, model.Description);
        Assert.Equal(expectedGrantID, model.GrantID);
        Assert.Equal(expectedReferenceID, model.ReferenceID);
        Assert.Equal(expectedReferenceType, model.ReferenceType);
        Assert.True(JsonElement.DeepEquals(expectedPayloadType, model.PayloadType));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CreditLedgerEntry
        {
            ID = "id",
            Amount = "amount",
            BalanceAfter = "balance_after",
            BalanceBefore = "balance_before",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditEntitlementID = "credit_entitlement_id",
            CustomerID = "customer_id",
            IsCredit = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            OverageAfter = "overage_after",
            OverageBefore = "overage_before",
            TransactionType = Balances::TransactionType.CreditAdded,
            Description = "description",
            GrantID = "grant_id",
            ReferenceID = "reference_id",
            ReferenceType = "reference_type",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CreditLedgerEntry>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CreditLedgerEntry
        {
            ID = "id",
            Amount = "amount",
            BalanceAfter = "balance_after",
            BalanceBefore = "balance_before",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditEntitlementID = "credit_entitlement_id",
            CustomerID = "customer_id",
            IsCredit = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            OverageAfter = "overage_after",
            OverageBefore = "overage_before",
            TransactionType = Balances::TransactionType.CreditAdded,
            Description = "description",
            GrantID = "grant_id",
            ReferenceID = "reference_id",
            ReferenceType = "reference_type",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CreditLedgerEntry>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        string expectedAmount = "amount";
        string expectedBalanceAfter = "balance_after";
        string expectedBalanceBefore = "balance_before";
        string expectedBrandID = "brand_id";
        string expectedBusinessID = "business_id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedCreditEntitlementID = "credit_entitlement_id";
        string expectedCustomerID = "customer_id";
        bool expectedIsCredit = true;
        Dictionary<string, MetadataItem> expectedMetadata = new() { { "foo", "string" } };
        string expectedOverageAfter = "overage_after";
        string expectedOverageBefore = "overage_before";
        ApiEnum<string, Balances::TransactionType> expectedTransactionType =
            Balances::TransactionType.CreditAdded;
        string expectedDescription = "description";
        string expectedGrantID = "grant_id";
        string expectedReferenceID = "reference_id";
        string expectedReferenceType = "reference_type";
        JsonElement expectedPayloadType = JsonSerializer.SerializeToElement("CreditLedgerEntry");

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedAmount, deserialized.Amount);
        Assert.Equal(expectedBalanceAfter, deserialized.BalanceAfter);
        Assert.Equal(expectedBalanceBefore, deserialized.BalanceBefore);
        Assert.Equal(expectedBrandID, deserialized.BrandID);
        Assert.Equal(expectedBusinessID, deserialized.BusinessID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedCreditEntitlementID, deserialized.CreditEntitlementID);
        Assert.Equal(expectedCustomerID, deserialized.CustomerID);
        Assert.Equal(expectedIsCredit, deserialized.IsCredit);
        Assert.Equal(expectedMetadata.Count, deserialized.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(deserialized.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.Metadata[item.Key]);
        }
        Assert.Equal(expectedOverageAfter, deserialized.OverageAfter);
        Assert.Equal(expectedOverageBefore, deserialized.OverageBefore);
        Assert.Equal(expectedTransactionType, deserialized.TransactionType);
        Assert.Equal(expectedDescription, deserialized.Description);
        Assert.Equal(expectedGrantID, deserialized.GrantID);
        Assert.Equal(expectedReferenceID, deserialized.ReferenceID);
        Assert.Equal(expectedReferenceType, deserialized.ReferenceType);
        Assert.True(JsonElement.DeepEquals(expectedPayloadType, deserialized.PayloadType));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new CreditLedgerEntry
        {
            ID = "id",
            Amount = "amount",
            BalanceAfter = "balance_after",
            BalanceBefore = "balance_before",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditEntitlementID = "credit_entitlement_id",
            CustomerID = "customer_id",
            IsCredit = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            OverageAfter = "overage_after",
            OverageBefore = "overage_before",
            TransactionType = Balances::TransactionType.CreditAdded,
            Description = "description",
            GrantID = "grant_id",
            ReferenceID = "reference_id",
            ReferenceType = "reference_type",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new CreditLedgerEntry
        {
            ID = "id",
            Amount = "amount",
            BalanceAfter = "balance_after",
            BalanceBefore = "balance_before",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditEntitlementID = "credit_entitlement_id",
            CustomerID = "customer_id",
            IsCredit = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            OverageAfter = "overage_after",
            OverageBefore = "overage_before",
            TransactionType = Balances::TransactionType.CreditAdded,
        };

        Assert.Null(model.Description);
        Assert.False(model.RawData.ContainsKey("description"));
        Assert.Null(model.GrantID);
        Assert.False(model.RawData.ContainsKey("grant_id"));
        Assert.Null(model.ReferenceID);
        Assert.False(model.RawData.ContainsKey("reference_id"));
        Assert.Null(model.ReferenceType);
        Assert.False(model.RawData.ContainsKey("reference_type"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new CreditLedgerEntry
        {
            ID = "id",
            Amount = "amount",
            BalanceAfter = "balance_after",
            BalanceBefore = "balance_before",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditEntitlementID = "credit_entitlement_id",
            CustomerID = "customer_id",
            IsCredit = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            OverageAfter = "overage_after",
            OverageBefore = "overage_before",
            TransactionType = Balances::TransactionType.CreditAdded,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new CreditLedgerEntry
        {
            ID = "id",
            Amount = "amount",
            BalanceAfter = "balance_after",
            BalanceBefore = "balance_before",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditEntitlementID = "credit_entitlement_id",
            CustomerID = "customer_id",
            IsCredit = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            OverageAfter = "overage_after",
            OverageBefore = "overage_before",
            TransactionType = Balances::TransactionType.CreditAdded,

            Description = null,
            GrantID = null,
            ReferenceID = null,
            ReferenceType = null,
        };

        Assert.Null(model.Description);
        Assert.True(model.RawData.ContainsKey("description"));
        Assert.Null(model.GrantID);
        Assert.True(model.RawData.ContainsKey("grant_id"));
        Assert.Null(model.ReferenceID);
        Assert.True(model.RawData.ContainsKey("reference_id"));
        Assert.Null(model.ReferenceType);
        Assert.True(model.RawData.ContainsKey("reference_type"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new CreditLedgerEntry
        {
            ID = "id",
            Amount = "amount",
            BalanceAfter = "balance_after",
            BalanceBefore = "balance_before",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditEntitlementID = "credit_entitlement_id",
            CustomerID = "customer_id",
            IsCredit = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            OverageAfter = "overage_after",
            OverageBefore = "overage_before",
            TransactionType = Balances::TransactionType.CreditAdded,

            Description = null,
            GrantID = null,
            ReferenceID = null,
            ReferenceType = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CreditLedgerEntry
        {
            ID = "id",
            Amount = "amount",
            BalanceAfter = "balance_after",
            BalanceBefore = "balance_before",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditEntitlementID = "credit_entitlement_id",
            CustomerID = "customer_id",
            IsCredit = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            OverageAfter = "overage_after",
            OverageBefore = "overage_before",
            TransactionType = Balances::TransactionType.CreditAdded,
            Description = "description",
            GrantID = "grant_id",
            ReferenceID = "reference_id",
            ReferenceType = "reference_type",
        };

        CreditLedgerEntry copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CreditBalanceLowTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CreditBalanceLow
        {
            AvailableBalance = "available_balance",
            BrandID = "brand_id",
            CreditEntitlementID = "credit_entitlement_id",
            CreditEntitlementName = "credit_entitlement_name",
            CustomerID = "customer_id",
            SubscriptionCreditsAmount = "subscription_credits_amount",
            SubscriptionID = "subscription_id",
            ThresholdAmount = "threshold_amount",
            ThresholdPercent = 0,
        };

        string expectedAvailableBalance = "available_balance";
        string expectedBrandID = "brand_id";
        string expectedCreditEntitlementID = "credit_entitlement_id";
        string expectedCreditEntitlementName = "credit_entitlement_name";
        string expectedCustomerID = "customer_id";
        JsonElement expectedPayloadType = JsonSerializer.SerializeToElement("CreditBalanceLow");
        string expectedSubscriptionCreditsAmount = "subscription_credits_amount";
        string expectedSubscriptionID = "subscription_id";
        string expectedThresholdAmount = "threshold_amount";
        int expectedThresholdPercent = 0;

        Assert.Equal(expectedAvailableBalance, model.AvailableBalance);
        Assert.Equal(expectedBrandID, model.BrandID);
        Assert.Equal(expectedCreditEntitlementID, model.CreditEntitlementID);
        Assert.Equal(expectedCreditEntitlementName, model.CreditEntitlementName);
        Assert.Equal(expectedCustomerID, model.CustomerID);
        Assert.True(JsonElement.DeepEquals(expectedPayloadType, model.PayloadType));
        Assert.Equal(expectedSubscriptionCreditsAmount, model.SubscriptionCreditsAmount);
        Assert.Equal(expectedSubscriptionID, model.SubscriptionID);
        Assert.Equal(expectedThresholdAmount, model.ThresholdAmount);
        Assert.Equal(expectedThresholdPercent, model.ThresholdPercent);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CreditBalanceLow
        {
            AvailableBalance = "available_balance",
            BrandID = "brand_id",
            CreditEntitlementID = "credit_entitlement_id",
            CreditEntitlementName = "credit_entitlement_name",
            CustomerID = "customer_id",
            SubscriptionCreditsAmount = "subscription_credits_amount",
            SubscriptionID = "subscription_id",
            ThresholdAmount = "threshold_amount",
            ThresholdPercent = 0,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CreditBalanceLow>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CreditBalanceLow
        {
            AvailableBalance = "available_balance",
            BrandID = "brand_id",
            CreditEntitlementID = "credit_entitlement_id",
            CreditEntitlementName = "credit_entitlement_name",
            CustomerID = "customer_id",
            SubscriptionCreditsAmount = "subscription_credits_amount",
            SubscriptionID = "subscription_id",
            ThresholdAmount = "threshold_amount",
            ThresholdPercent = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CreditBalanceLow>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedAvailableBalance = "available_balance";
        string expectedBrandID = "brand_id";
        string expectedCreditEntitlementID = "credit_entitlement_id";
        string expectedCreditEntitlementName = "credit_entitlement_name";
        string expectedCustomerID = "customer_id";
        JsonElement expectedPayloadType = JsonSerializer.SerializeToElement("CreditBalanceLow");
        string expectedSubscriptionCreditsAmount = "subscription_credits_amount";
        string expectedSubscriptionID = "subscription_id";
        string expectedThresholdAmount = "threshold_amount";
        int expectedThresholdPercent = 0;

        Assert.Equal(expectedAvailableBalance, deserialized.AvailableBalance);
        Assert.Equal(expectedBrandID, deserialized.BrandID);
        Assert.Equal(expectedCreditEntitlementID, deserialized.CreditEntitlementID);
        Assert.Equal(expectedCreditEntitlementName, deserialized.CreditEntitlementName);
        Assert.Equal(expectedCustomerID, deserialized.CustomerID);
        Assert.True(JsonElement.DeepEquals(expectedPayloadType, deserialized.PayloadType));
        Assert.Equal(expectedSubscriptionCreditsAmount, deserialized.SubscriptionCreditsAmount);
        Assert.Equal(expectedSubscriptionID, deserialized.SubscriptionID);
        Assert.Equal(expectedThresholdAmount, deserialized.ThresholdAmount);
        Assert.Equal(expectedThresholdPercent, deserialized.ThresholdPercent);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new CreditBalanceLow
        {
            AvailableBalance = "available_balance",
            BrandID = "brand_id",
            CreditEntitlementID = "credit_entitlement_id",
            CreditEntitlementName = "credit_entitlement_name",
            CustomerID = "customer_id",
            SubscriptionCreditsAmount = "subscription_credits_amount",
            SubscriptionID = "subscription_id",
            ThresholdAmount = "threshold_amount",
            ThresholdPercent = 0,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CreditBalanceLow
        {
            AvailableBalance = "available_balance",
            BrandID = "brand_id",
            CreditEntitlementID = "credit_entitlement_id",
            CreditEntitlementName = "credit_entitlement_name",
            CustomerID = "customer_id",
            SubscriptionCreditsAmount = "subscription_credits_amount",
            SubscriptionID = "subscription_id",
            ThresholdAmount = "threshold_amount",
            ThresholdPercent = 0,
        };

        CreditBalanceLow copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CreditAutoTopUpTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CreditAutoTopUp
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
        JsonElement expectedPayloadType = JsonSerializer.SerializeToElement("CreditAutoTopUp");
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
        Assert.True(JsonElement.DeepEquals(expectedPayloadType, model.PayloadType));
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
        var model = new CreditAutoTopUp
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
        var deserialized = JsonSerializer.Deserialize<CreditAutoTopUp>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CreditAutoTopUp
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
        var deserialized = JsonSerializer.Deserialize<CreditAutoTopUp>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedBrandID = "brand_id";
        string expectedCreditEntitlementID = "credit_entitlement_id";
        string expectedCreditEntitlementName = "credit_entitlement_name";
        string expectedCustomerID = "customer_id";
        JsonElement expectedPayloadType = JsonSerializer.SerializeToElement("CreditAutoTopUp");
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
        Assert.True(JsonElement.DeepEquals(expectedPayloadType, deserialized.PayloadType));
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
        var model = new CreditAutoTopUp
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
        var model = new CreditAutoTopUp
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
        var model = new CreditAutoTopUp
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
        var model = new CreditAutoTopUp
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
        var model = new CreditAutoTopUp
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
        var model = new CreditAutoTopUp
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

        CreditAutoTopUp copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class AbandonedCheckoutTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new AbandonedCheckout
        {
            AbandonedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            AbandonmentReason = AbandonmentReason.PaymentFailed,
            BrandID = "brand_id",
            CustomerID = "customer_id",
            PaymentID = "payment_id",
            Status = AbandonedCheckoutStatus.Abandoned,
            RecoveredPaymentID = "recovered_payment_id",
        };

        DateTimeOffset expectedAbandonedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, AbandonmentReason> expectedAbandonmentReason =
            AbandonmentReason.PaymentFailed;
        string expectedBrandID = "brand_id";
        string expectedCustomerID = "customer_id";
        JsonElement expectedPayloadType = JsonSerializer.SerializeToElement("AbandonedCheckout");
        string expectedPaymentID = "payment_id";
        ApiEnum<string, AbandonedCheckoutStatus> expectedStatus = AbandonedCheckoutStatus.Abandoned;
        string expectedRecoveredPaymentID = "recovered_payment_id";

        Assert.Equal(expectedAbandonedAt, model.AbandonedAt);
        Assert.Equal(expectedAbandonmentReason, model.AbandonmentReason);
        Assert.Equal(expectedBrandID, model.BrandID);
        Assert.Equal(expectedCustomerID, model.CustomerID);
        Assert.True(JsonElement.DeepEquals(expectedPayloadType, model.PayloadType));
        Assert.Equal(expectedPaymentID, model.PaymentID);
        Assert.Equal(expectedStatus, model.Status);
        Assert.Equal(expectedRecoveredPaymentID, model.RecoveredPaymentID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new AbandonedCheckout
        {
            AbandonedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            AbandonmentReason = AbandonmentReason.PaymentFailed,
            BrandID = "brand_id",
            CustomerID = "customer_id",
            PaymentID = "payment_id",
            Status = AbandonedCheckoutStatus.Abandoned,
            RecoveredPaymentID = "recovered_payment_id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<AbandonedCheckout>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new AbandonedCheckout
        {
            AbandonedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            AbandonmentReason = AbandonmentReason.PaymentFailed,
            BrandID = "brand_id",
            CustomerID = "customer_id",
            PaymentID = "payment_id",
            Status = AbandonedCheckoutStatus.Abandoned,
            RecoveredPaymentID = "recovered_payment_id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<AbandonedCheckout>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        DateTimeOffset expectedAbandonedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, AbandonmentReason> expectedAbandonmentReason =
            AbandonmentReason.PaymentFailed;
        string expectedBrandID = "brand_id";
        string expectedCustomerID = "customer_id";
        JsonElement expectedPayloadType = JsonSerializer.SerializeToElement("AbandonedCheckout");
        string expectedPaymentID = "payment_id";
        ApiEnum<string, AbandonedCheckoutStatus> expectedStatus = AbandonedCheckoutStatus.Abandoned;
        string expectedRecoveredPaymentID = "recovered_payment_id";

        Assert.Equal(expectedAbandonedAt, deserialized.AbandonedAt);
        Assert.Equal(expectedAbandonmentReason, deserialized.AbandonmentReason);
        Assert.Equal(expectedBrandID, deserialized.BrandID);
        Assert.Equal(expectedCustomerID, deserialized.CustomerID);
        Assert.True(JsonElement.DeepEquals(expectedPayloadType, deserialized.PayloadType));
        Assert.Equal(expectedPaymentID, deserialized.PaymentID);
        Assert.Equal(expectedStatus, deserialized.Status);
        Assert.Equal(expectedRecoveredPaymentID, deserialized.RecoveredPaymentID);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new AbandonedCheckout
        {
            AbandonedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            AbandonmentReason = AbandonmentReason.PaymentFailed,
            BrandID = "brand_id",
            CustomerID = "customer_id",
            PaymentID = "payment_id",
            Status = AbandonedCheckoutStatus.Abandoned,
            RecoveredPaymentID = "recovered_payment_id",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new AbandonedCheckout
        {
            AbandonedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            AbandonmentReason = AbandonmentReason.PaymentFailed,
            BrandID = "brand_id",
            CustomerID = "customer_id",
            PaymentID = "payment_id",
            Status = AbandonedCheckoutStatus.Abandoned,
        };

        Assert.Null(model.RecoveredPaymentID);
        Assert.False(model.RawData.ContainsKey("recovered_payment_id"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new AbandonedCheckout
        {
            AbandonedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            AbandonmentReason = AbandonmentReason.PaymentFailed,
            BrandID = "brand_id",
            CustomerID = "customer_id",
            PaymentID = "payment_id",
            Status = AbandonedCheckoutStatus.Abandoned,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new AbandonedCheckout
        {
            AbandonedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            AbandonmentReason = AbandonmentReason.PaymentFailed,
            BrandID = "brand_id",
            CustomerID = "customer_id",
            PaymentID = "payment_id",
            Status = AbandonedCheckoutStatus.Abandoned,

            RecoveredPaymentID = null,
        };

        Assert.Null(model.RecoveredPaymentID);
        Assert.True(model.RawData.ContainsKey("recovered_payment_id"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new AbandonedCheckout
        {
            AbandonedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            AbandonmentReason = AbandonmentReason.PaymentFailed,
            BrandID = "brand_id",
            CustomerID = "customer_id",
            PaymentID = "payment_id",
            Status = AbandonedCheckoutStatus.Abandoned,

            RecoveredPaymentID = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new AbandonedCheckout
        {
            AbandonedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            AbandonmentReason = AbandonmentReason.PaymentFailed,
            BrandID = "brand_id",
            CustomerID = "customer_id",
            PaymentID = "payment_id",
            Status = AbandonedCheckoutStatus.Abandoned,
            RecoveredPaymentID = "recovered_payment_id",
        };

        AbandonedCheckout copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class AbandonmentReasonTest : TestBase
{
    [Theory]
    [InlineData(AbandonmentReason.PaymentFailed)]
    [InlineData(AbandonmentReason.CheckoutIncomplete)]
    public void Validation_Works(AbandonmentReason rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, AbandonmentReason> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, AbandonmentReason>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<DodoPaymentsInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(AbandonmentReason.PaymentFailed)]
    [InlineData(AbandonmentReason.CheckoutIncomplete)]
    public void SerializationRoundtrip_Works(AbandonmentReason rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, AbandonmentReason> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, AbandonmentReason>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, AbandonmentReason>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, AbandonmentReason>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class AbandonedCheckoutStatusTest : TestBase
{
    [Theory]
    [InlineData(AbandonedCheckoutStatus.Abandoned)]
    [InlineData(AbandonedCheckoutStatus.Recovering)]
    [InlineData(AbandonedCheckoutStatus.Recovered)]
    [InlineData(AbandonedCheckoutStatus.Exhausted)]
    [InlineData(AbandonedCheckoutStatus.OptedOut)]
    public void Validation_Works(AbandonedCheckoutStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, AbandonedCheckoutStatus> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, AbandonedCheckoutStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<DodoPaymentsInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(AbandonedCheckoutStatus.Abandoned)]
    [InlineData(AbandonedCheckoutStatus.Recovering)]
    [InlineData(AbandonedCheckoutStatus.Recovered)]
    [InlineData(AbandonedCheckoutStatus.Exhausted)]
    [InlineData(AbandonedCheckoutStatus.OptedOut)]
    public void SerializationRoundtrip_Works(AbandonedCheckoutStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, AbandonedCheckoutStatus> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, AbandonedCheckoutStatus>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, AbandonedCheckoutStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, AbandonedCheckoutStatus>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class DunningAttemptTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new DunningAttempt
        {
            BrandID = "brand_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            Status = DunningAttemptStatus.Recovering,
            SubscriptionID = "subscription_id",
            TriggerState = TriggerState.OnHold,
            PaymentID = "payment_id",
        };

        string expectedBrandID = "brand_id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedCustomerID = "customer_id";
        JsonElement expectedPayloadType = JsonSerializer.SerializeToElement("DunningAttempt");
        ApiEnum<string, DunningAttemptStatus> expectedStatus = DunningAttemptStatus.Recovering;
        string expectedSubscriptionID = "subscription_id";
        ApiEnum<string, TriggerState> expectedTriggerState = TriggerState.OnHold;
        string expectedPaymentID = "payment_id";

        Assert.Equal(expectedBrandID, model.BrandID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedCustomerID, model.CustomerID);
        Assert.True(JsonElement.DeepEquals(expectedPayloadType, model.PayloadType));
        Assert.Equal(expectedStatus, model.Status);
        Assert.Equal(expectedSubscriptionID, model.SubscriptionID);
        Assert.Equal(expectedTriggerState, model.TriggerState);
        Assert.Equal(expectedPaymentID, model.PaymentID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new DunningAttempt
        {
            BrandID = "brand_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            Status = DunningAttemptStatus.Recovering,
            SubscriptionID = "subscription_id",
            TriggerState = TriggerState.OnHold,
            PaymentID = "payment_id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<DunningAttempt>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new DunningAttempt
        {
            BrandID = "brand_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            Status = DunningAttemptStatus.Recovering,
            SubscriptionID = "subscription_id",
            TriggerState = TriggerState.OnHold,
            PaymentID = "payment_id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<DunningAttempt>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedBrandID = "brand_id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedCustomerID = "customer_id";
        JsonElement expectedPayloadType = JsonSerializer.SerializeToElement("DunningAttempt");
        ApiEnum<string, DunningAttemptStatus> expectedStatus = DunningAttemptStatus.Recovering;
        string expectedSubscriptionID = "subscription_id";
        ApiEnum<string, TriggerState> expectedTriggerState = TriggerState.OnHold;
        string expectedPaymentID = "payment_id";

        Assert.Equal(expectedBrandID, deserialized.BrandID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedCustomerID, deserialized.CustomerID);
        Assert.True(JsonElement.DeepEquals(expectedPayloadType, deserialized.PayloadType));
        Assert.Equal(expectedStatus, deserialized.Status);
        Assert.Equal(expectedSubscriptionID, deserialized.SubscriptionID);
        Assert.Equal(expectedTriggerState, deserialized.TriggerState);
        Assert.Equal(expectedPaymentID, deserialized.PaymentID);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new DunningAttempt
        {
            BrandID = "brand_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            Status = DunningAttemptStatus.Recovering,
            SubscriptionID = "subscription_id",
            TriggerState = TriggerState.OnHold,
            PaymentID = "payment_id",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new DunningAttempt
        {
            BrandID = "brand_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            Status = DunningAttemptStatus.Recovering,
            SubscriptionID = "subscription_id",
            TriggerState = TriggerState.OnHold,
        };

        Assert.Null(model.PaymentID);
        Assert.False(model.RawData.ContainsKey("payment_id"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new DunningAttempt
        {
            BrandID = "brand_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            Status = DunningAttemptStatus.Recovering,
            SubscriptionID = "subscription_id",
            TriggerState = TriggerState.OnHold,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new DunningAttempt
        {
            BrandID = "brand_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            Status = DunningAttemptStatus.Recovering,
            SubscriptionID = "subscription_id",
            TriggerState = TriggerState.OnHold,

            PaymentID = null,
        };

        Assert.Null(model.PaymentID);
        Assert.True(model.RawData.ContainsKey("payment_id"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new DunningAttempt
        {
            BrandID = "brand_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            Status = DunningAttemptStatus.Recovering,
            SubscriptionID = "subscription_id",
            TriggerState = TriggerState.OnHold,

            PaymentID = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new DunningAttempt
        {
            BrandID = "brand_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            Status = DunningAttemptStatus.Recovering,
            SubscriptionID = "subscription_id",
            TriggerState = TriggerState.OnHold,
            PaymentID = "payment_id",
        };

        DunningAttempt copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class DunningAttemptStatusTest : TestBase
{
    [Theory]
    [InlineData(DunningAttemptStatus.Recovering)]
    [InlineData(DunningAttemptStatus.Recovered)]
    [InlineData(DunningAttemptStatus.Exhausted)]
    public void Validation_Works(DunningAttemptStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, DunningAttemptStatus> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, DunningAttemptStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<DodoPaymentsInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(DunningAttemptStatus.Recovering)]
    [InlineData(DunningAttemptStatus.Recovered)]
    [InlineData(DunningAttemptStatus.Exhausted)]
    public void SerializationRoundtrip_Works(DunningAttemptStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, DunningAttemptStatus> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, DunningAttemptStatus>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, DunningAttemptStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, DunningAttemptStatus>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class TriggerStateTest : TestBase
{
    [Theory]
    [InlineData(TriggerState.OnHold)]
    [InlineData(TriggerState.Cancelled)]
    [InlineData(TriggerState.PastDue)]
    public void Validation_Works(TriggerState rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, TriggerState> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, TriggerState>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<DodoPaymentsInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(TriggerState.OnHold)]
    [InlineData(TriggerState.Cancelled)]
    [InlineData(TriggerState.PastDue)]
    public void SerializationRoundtrip_Works(TriggerState rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, TriggerState> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, TriggerState>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, TriggerState>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, TriggerState>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class EntitlementGrantTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new EntitlementGrant
        {
            ID = "id",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            EntitlementID = "entitlement_id",
            IntegrationType = EntitlementIntegrationType.Discord,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            Status = Grants::EntitlementGrantStatus.Pending,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DeliveredAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DigitalProductDelivery = new()
            {
                Files =
                [
                    new()
                    {
                        DownloadUrl = "download_url",
                        ExpiresIn = 0,
                        FileID = "file_id",
                        Filename = "filename",
                        ContentType = "content_type",
                        FileSize = 0,
                    },
                ],
                ExternalUrl = "external_url",
                Instructions = "instructions",
            },
            ErrorCode = "error_code",
            ErrorMessage = "error_message",
            Feature = new() { FeatureID = "feature_id", FeatureType = FeatureType.Boolean },
            LicenseKey = new()
            {
                ID = "id",
                ActivationsUsed = 0,
                Key = "key",
                Status = LicenseKeys::LicenseKeyStatus.Active,
                ActivationsLimit = 0,
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ExternalLicenseID = "external_license_id",
            },
            OAuthExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            OAuthUrl = "oauth_url",
            PaymentID = "payment_id",
            RevocationReason = "revocation_reason",
            RevokedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SubscriptionID = "subscription_id",
        };

        string expectedID = "id";
        string expectedBrandID = "brand_id";
        string expectedBusinessID = "business_id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedCustomerID = "customer_id";
        string expectedEntitlementID = "entitlement_id";
        ApiEnum<string, EntitlementIntegrationType> expectedIntegrationType =
            EntitlementIntegrationType.Discord;
        Dictionary<string, MetadataItem> expectedMetadata = new() { { "foo", "string" } };
        ApiEnum<string, Grants::EntitlementGrantStatus> expectedStatus =
            Grants::EntitlementGrantStatus.Pending;
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        DateTimeOffset expectedDeliveredAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        Products::ProductDigitalProductDelivery expectedDigitalProductDelivery = new()
        {
            Files =
            [
                new()
                {
                    DownloadUrl = "download_url",
                    ExpiresIn = 0,
                    FileID = "file_id",
                    Filename = "filename",
                    ContentType = "content_type",
                    FileSize = 0,
                },
            ],
            ExternalUrl = "external_url",
            Instructions = "instructions",
        };
        string expectedErrorCode = "error_code";
        string expectedErrorMessage = "error_message";
        Feature expectedFeature = new()
        {
            FeatureID = "feature_id",
            FeatureType = FeatureType.Boolean,
        };
        Grants::LicenseKeyGrant expectedLicenseKey = new()
        {
            ID = "id",
            ActivationsUsed = 0,
            Key = "key",
            Status = LicenseKeys::LicenseKeyStatus.Active,
            ActivationsLimit = 0,
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExternalLicenseID = "external_license_id",
        };
        DateTimeOffset expectedOAuthExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedOAuthUrl = "oauth_url";
        string expectedPaymentID = "payment_id";
        string expectedRevocationReason = "revocation_reason";
        DateTimeOffset expectedRevokedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedSubscriptionID = "subscription_id";
        JsonElement expectedPayloadType = JsonSerializer.SerializeToElement("EntitlementGrant");

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedBrandID, model.BrandID);
        Assert.Equal(expectedBusinessID, model.BusinessID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedCustomerID, model.CustomerID);
        Assert.Equal(expectedEntitlementID, model.EntitlementID);
        Assert.Equal(expectedIntegrationType, model.IntegrationType);
        Assert.Equal(expectedMetadata.Count, model.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(model.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.Metadata[item.Key]);
        }
        Assert.Equal(expectedStatus, model.Status);
        Assert.Equal(expectedUpdatedAt, model.UpdatedAt);
        Assert.Equal(expectedDeliveredAt, model.DeliveredAt);
        Assert.Equal(expectedDigitalProductDelivery, model.DigitalProductDelivery);
        Assert.Equal(expectedErrorCode, model.ErrorCode);
        Assert.Equal(expectedErrorMessage, model.ErrorMessage);
        Assert.Equal(expectedFeature, model.Feature);
        Assert.Equal(expectedLicenseKey, model.LicenseKey);
        Assert.Equal(expectedOAuthExpiresAt, model.OAuthExpiresAt);
        Assert.Equal(expectedOAuthUrl, model.OAuthUrl);
        Assert.Equal(expectedPaymentID, model.PaymentID);
        Assert.Equal(expectedRevocationReason, model.RevocationReason);
        Assert.Equal(expectedRevokedAt, model.RevokedAt);
        Assert.Equal(expectedSubscriptionID, model.SubscriptionID);
        Assert.True(JsonElement.DeepEquals(expectedPayloadType, model.PayloadType));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new EntitlementGrant
        {
            ID = "id",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            EntitlementID = "entitlement_id",
            IntegrationType = EntitlementIntegrationType.Discord,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            Status = Grants::EntitlementGrantStatus.Pending,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DeliveredAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DigitalProductDelivery = new()
            {
                Files =
                [
                    new()
                    {
                        DownloadUrl = "download_url",
                        ExpiresIn = 0,
                        FileID = "file_id",
                        Filename = "filename",
                        ContentType = "content_type",
                        FileSize = 0,
                    },
                ],
                ExternalUrl = "external_url",
                Instructions = "instructions",
            },
            ErrorCode = "error_code",
            ErrorMessage = "error_message",
            Feature = new() { FeatureID = "feature_id", FeatureType = FeatureType.Boolean },
            LicenseKey = new()
            {
                ID = "id",
                ActivationsUsed = 0,
                Key = "key",
                Status = LicenseKeys::LicenseKeyStatus.Active,
                ActivationsLimit = 0,
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ExternalLicenseID = "external_license_id",
            },
            OAuthExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            OAuthUrl = "oauth_url",
            PaymentID = "payment_id",
            RevocationReason = "revocation_reason",
            RevokedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SubscriptionID = "subscription_id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<EntitlementGrant>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new EntitlementGrant
        {
            ID = "id",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            EntitlementID = "entitlement_id",
            IntegrationType = EntitlementIntegrationType.Discord,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            Status = Grants::EntitlementGrantStatus.Pending,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DeliveredAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DigitalProductDelivery = new()
            {
                Files =
                [
                    new()
                    {
                        DownloadUrl = "download_url",
                        ExpiresIn = 0,
                        FileID = "file_id",
                        Filename = "filename",
                        ContentType = "content_type",
                        FileSize = 0,
                    },
                ],
                ExternalUrl = "external_url",
                Instructions = "instructions",
            },
            ErrorCode = "error_code",
            ErrorMessage = "error_message",
            Feature = new() { FeatureID = "feature_id", FeatureType = FeatureType.Boolean },
            LicenseKey = new()
            {
                ID = "id",
                ActivationsUsed = 0,
                Key = "key",
                Status = LicenseKeys::LicenseKeyStatus.Active,
                ActivationsLimit = 0,
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ExternalLicenseID = "external_license_id",
            },
            OAuthExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            OAuthUrl = "oauth_url",
            PaymentID = "payment_id",
            RevocationReason = "revocation_reason",
            RevokedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SubscriptionID = "subscription_id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<EntitlementGrant>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        string expectedBrandID = "brand_id";
        string expectedBusinessID = "business_id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedCustomerID = "customer_id";
        string expectedEntitlementID = "entitlement_id";
        ApiEnum<string, EntitlementIntegrationType> expectedIntegrationType =
            EntitlementIntegrationType.Discord;
        Dictionary<string, MetadataItem> expectedMetadata = new() { { "foo", "string" } };
        ApiEnum<string, Grants::EntitlementGrantStatus> expectedStatus =
            Grants::EntitlementGrantStatus.Pending;
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        DateTimeOffset expectedDeliveredAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        Products::ProductDigitalProductDelivery expectedDigitalProductDelivery = new()
        {
            Files =
            [
                new()
                {
                    DownloadUrl = "download_url",
                    ExpiresIn = 0,
                    FileID = "file_id",
                    Filename = "filename",
                    ContentType = "content_type",
                    FileSize = 0,
                },
            ],
            ExternalUrl = "external_url",
            Instructions = "instructions",
        };
        string expectedErrorCode = "error_code";
        string expectedErrorMessage = "error_message";
        Feature expectedFeature = new()
        {
            FeatureID = "feature_id",
            FeatureType = FeatureType.Boolean,
        };
        Grants::LicenseKeyGrant expectedLicenseKey = new()
        {
            ID = "id",
            ActivationsUsed = 0,
            Key = "key",
            Status = LicenseKeys::LicenseKeyStatus.Active,
            ActivationsLimit = 0,
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExternalLicenseID = "external_license_id",
        };
        DateTimeOffset expectedOAuthExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedOAuthUrl = "oauth_url";
        string expectedPaymentID = "payment_id";
        string expectedRevocationReason = "revocation_reason";
        DateTimeOffset expectedRevokedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedSubscriptionID = "subscription_id";
        JsonElement expectedPayloadType = JsonSerializer.SerializeToElement("EntitlementGrant");

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedBrandID, deserialized.BrandID);
        Assert.Equal(expectedBusinessID, deserialized.BusinessID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedCustomerID, deserialized.CustomerID);
        Assert.Equal(expectedEntitlementID, deserialized.EntitlementID);
        Assert.Equal(expectedIntegrationType, deserialized.IntegrationType);
        Assert.Equal(expectedMetadata.Count, deserialized.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(deserialized.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.Metadata[item.Key]);
        }
        Assert.Equal(expectedStatus, deserialized.Status);
        Assert.Equal(expectedUpdatedAt, deserialized.UpdatedAt);
        Assert.Equal(expectedDeliveredAt, deserialized.DeliveredAt);
        Assert.Equal(expectedDigitalProductDelivery, deserialized.DigitalProductDelivery);
        Assert.Equal(expectedErrorCode, deserialized.ErrorCode);
        Assert.Equal(expectedErrorMessage, deserialized.ErrorMessage);
        Assert.Equal(expectedFeature, deserialized.Feature);
        Assert.Equal(expectedLicenseKey, deserialized.LicenseKey);
        Assert.Equal(expectedOAuthExpiresAt, deserialized.OAuthExpiresAt);
        Assert.Equal(expectedOAuthUrl, deserialized.OAuthUrl);
        Assert.Equal(expectedPaymentID, deserialized.PaymentID);
        Assert.Equal(expectedRevocationReason, deserialized.RevocationReason);
        Assert.Equal(expectedRevokedAt, deserialized.RevokedAt);
        Assert.Equal(expectedSubscriptionID, deserialized.SubscriptionID);
        Assert.True(JsonElement.DeepEquals(expectedPayloadType, deserialized.PayloadType));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new EntitlementGrant
        {
            ID = "id",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            EntitlementID = "entitlement_id",
            IntegrationType = EntitlementIntegrationType.Discord,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            Status = Grants::EntitlementGrantStatus.Pending,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DeliveredAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DigitalProductDelivery = new()
            {
                Files =
                [
                    new()
                    {
                        DownloadUrl = "download_url",
                        ExpiresIn = 0,
                        FileID = "file_id",
                        Filename = "filename",
                        ContentType = "content_type",
                        FileSize = 0,
                    },
                ],
                ExternalUrl = "external_url",
                Instructions = "instructions",
            },
            ErrorCode = "error_code",
            ErrorMessage = "error_message",
            Feature = new() { FeatureID = "feature_id", FeatureType = FeatureType.Boolean },
            LicenseKey = new()
            {
                ID = "id",
                ActivationsUsed = 0,
                Key = "key",
                Status = LicenseKeys::LicenseKeyStatus.Active,
                ActivationsLimit = 0,
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ExternalLicenseID = "external_license_id",
            },
            OAuthExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            OAuthUrl = "oauth_url",
            PaymentID = "payment_id",
            RevocationReason = "revocation_reason",
            RevokedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SubscriptionID = "subscription_id",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new EntitlementGrant
        {
            ID = "id",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            EntitlementID = "entitlement_id",
            IntegrationType = EntitlementIntegrationType.Discord,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            Status = Grants::EntitlementGrantStatus.Pending,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DeliveredAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ErrorCode = "error_code",
            ErrorMessage = "error_message",
            OAuthExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            OAuthUrl = "oauth_url",
            PaymentID = "payment_id",
            RevocationReason = "revocation_reason",
            RevokedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SubscriptionID = "subscription_id",
        };

        Assert.Null(model.DigitalProductDelivery);
        Assert.False(model.RawData.ContainsKey("digital_product_delivery"));
        Assert.Null(model.Feature);
        Assert.False(model.RawData.ContainsKey("feature"));
        Assert.Null(model.LicenseKey);
        Assert.False(model.RawData.ContainsKey("license_key"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new EntitlementGrant
        {
            ID = "id",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            EntitlementID = "entitlement_id",
            IntegrationType = EntitlementIntegrationType.Discord,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            Status = Grants::EntitlementGrantStatus.Pending,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DeliveredAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ErrorCode = "error_code",
            ErrorMessage = "error_message",
            OAuthExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            OAuthUrl = "oauth_url",
            PaymentID = "payment_id",
            RevocationReason = "revocation_reason",
            RevokedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SubscriptionID = "subscription_id",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new EntitlementGrant
        {
            ID = "id",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            EntitlementID = "entitlement_id",
            IntegrationType = EntitlementIntegrationType.Discord,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            Status = Grants::EntitlementGrantStatus.Pending,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DeliveredAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ErrorCode = "error_code",
            ErrorMessage = "error_message",
            OAuthExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            OAuthUrl = "oauth_url",
            PaymentID = "payment_id",
            RevocationReason = "revocation_reason",
            RevokedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SubscriptionID = "subscription_id",

            // Null should be interpreted as omitted for these properties
            DigitalProductDelivery = null,
            Feature = null,
            LicenseKey = null,
        };

        Assert.Null(model.DigitalProductDelivery);
        Assert.False(model.RawData.ContainsKey("digital_product_delivery"));
        Assert.Null(model.Feature);
        Assert.False(model.RawData.ContainsKey("feature"));
        Assert.Null(model.LicenseKey);
        Assert.False(model.RawData.ContainsKey("license_key"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new EntitlementGrant
        {
            ID = "id",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            EntitlementID = "entitlement_id",
            IntegrationType = EntitlementIntegrationType.Discord,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            Status = Grants::EntitlementGrantStatus.Pending,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DeliveredAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ErrorCode = "error_code",
            ErrorMessage = "error_message",
            OAuthExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            OAuthUrl = "oauth_url",
            PaymentID = "payment_id",
            RevocationReason = "revocation_reason",
            RevokedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SubscriptionID = "subscription_id",

            // Null should be interpreted as omitted for these properties
            DigitalProductDelivery = null,
            Feature = null,
            LicenseKey = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new EntitlementGrant
        {
            ID = "id",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            EntitlementID = "entitlement_id",
            IntegrationType = EntitlementIntegrationType.Discord,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            Status = Grants::EntitlementGrantStatus.Pending,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DigitalProductDelivery = new()
            {
                Files =
                [
                    new()
                    {
                        DownloadUrl = "download_url",
                        ExpiresIn = 0,
                        FileID = "file_id",
                        Filename = "filename",
                        ContentType = "content_type",
                        FileSize = 0,
                    },
                ],
                ExternalUrl = "external_url",
                Instructions = "instructions",
            },
            Feature = new() { FeatureID = "feature_id", FeatureType = FeatureType.Boolean },
            LicenseKey = new()
            {
                ID = "id",
                ActivationsUsed = 0,
                Key = "key",
                Status = LicenseKeys::LicenseKeyStatus.Active,
                ActivationsLimit = 0,
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ExternalLicenseID = "external_license_id",
            },
        };

        Assert.Null(model.DeliveredAt);
        Assert.False(model.RawData.ContainsKey("delivered_at"));
        Assert.Null(model.ErrorCode);
        Assert.False(model.RawData.ContainsKey("error_code"));
        Assert.Null(model.ErrorMessage);
        Assert.False(model.RawData.ContainsKey("error_message"));
        Assert.Null(model.OAuthExpiresAt);
        Assert.False(model.RawData.ContainsKey("oauth_expires_at"));
        Assert.Null(model.OAuthUrl);
        Assert.False(model.RawData.ContainsKey("oauth_url"));
        Assert.Null(model.PaymentID);
        Assert.False(model.RawData.ContainsKey("payment_id"));
        Assert.Null(model.RevocationReason);
        Assert.False(model.RawData.ContainsKey("revocation_reason"));
        Assert.Null(model.RevokedAt);
        Assert.False(model.RawData.ContainsKey("revoked_at"));
        Assert.Null(model.SubscriptionID);
        Assert.False(model.RawData.ContainsKey("subscription_id"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new EntitlementGrant
        {
            ID = "id",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            EntitlementID = "entitlement_id",
            IntegrationType = EntitlementIntegrationType.Discord,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            Status = Grants::EntitlementGrantStatus.Pending,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DigitalProductDelivery = new()
            {
                Files =
                [
                    new()
                    {
                        DownloadUrl = "download_url",
                        ExpiresIn = 0,
                        FileID = "file_id",
                        Filename = "filename",
                        ContentType = "content_type",
                        FileSize = 0,
                    },
                ],
                ExternalUrl = "external_url",
                Instructions = "instructions",
            },
            Feature = new() { FeatureID = "feature_id", FeatureType = FeatureType.Boolean },
            LicenseKey = new()
            {
                ID = "id",
                ActivationsUsed = 0,
                Key = "key",
                Status = LicenseKeys::LicenseKeyStatus.Active,
                ActivationsLimit = 0,
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ExternalLicenseID = "external_license_id",
            },
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new EntitlementGrant
        {
            ID = "id",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            EntitlementID = "entitlement_id",
            IntegrationType = EntitlementIntegrationType.Discord,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            Status = Grants::EntitlementGrantStatus.Pending,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DigitalProductDelivery = new()
            {
                Files =
                [
                    new()
                    {
                        DownloadUrl = "download_url",
                        ExpiresIn = 0,
                        FileID = "file_id",
                        Filename = "filename",
                        ContentType = "content_type",
                        FileSize = 0,
                    },
                ],
                ExternalUrl = "external_url",
                Instructions = "instructions",
            },
            Feature = new() { FeatureID = "feature_id", FeatureType = FeatureType.Boolean },
            LicenseKey = new()
            {
                ID = "id",
                ActivationsUsed = 0,
                Key = "key",
                Status = LicenseKeys::LicenseKeyStatus.Active,
                ActivationsLimit = 0,
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ExternalLicenseID = "external_license_id",
            },

            DeliveredAt = null,
            ErrorCode = null,
            ErrorMessage = null,
            OAuthExpiresAt = null,
            OAuthUrl = null,
            PaymentID = null,
            RevocationReason = null,
            RevokedAt = null,
            SubscriptionID = null,
        };

        Assert.Null(model.DeliveredAt);
        Assert.True(model.RawData.ContainsKey("delivered_at"));
        Assert.Null(model.ErrorCode);
        Assert.True(model.RawData.ContainsKey("error_code"));
        Assert.Null(model.ErrorMessage);
        Assert.True(model.RawData.ContainsKey("error_message"));
        Assert.Null(model.OAuthExpiresAt);
        Assert.True(model.RawData.ContainsKey("oauth_expires_at"));
        Assert.Null(model.OAuthUrl);
        Assert.True(model.RawData.ContainsKey("oauth_url"));
        Assert.Null(model.PaymentID);
        Assert.True(model.RawData.ContainsKey("payment_id"));
        Assert.Null(model.RevocationReason);
        Assert.True(model.RawData.ContainsKey("revocation_reason"));
        Assert.Null(model.RevokedAt);
        Assert.True(model.RawData.ContainsKey("revoked_at"));
        Assert.Null(model.SubscriptionID);
        Assert.True(model.RawData.ContainsKey("subscription_id"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new EntitlementGrant
        {
            ID = "id",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            EntitlementID = "entitlement_id",
            IntegrationType = EntitlementIntegrationType.Discord,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            Status = Grants::EntitlementGrantStatus.Pending,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DigitalProductDelivery = new()
            {
                Files =
                [
                    new()
                    {
                        DownloadUrl = "download_url",
                        ExpiresIn = 0,
                        FileID = "file_id",
                        Filename = "filename",
                        ContentType = "content_type",
                        FileSize = 0,
                    },
                ],
                ExternalUrl = "external_url",
                Instructions = "instructions",
            },
            Feature = new() { FeatureID = "feature_id", FeatureType = FeatureType.Boolean },
            LicenseKey = new()
            {
                ID = "id",
                ActivationsUsed = 0,
                Key = "key",
                Status = LicenseKeys::LicenseKeyStatus.Active,
                ActivationsLimit = 0,
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ExternalLicenseID = "external_license_id",
            },

            DeliveredAt = null,
            ErrorCode = null,
            ErrorMessage = null,
            OAuthExpiresAt = null,
            OAuthUrl = null,
            PaymentID = null,
            RevocationReason = null,
            RevokedAt = null,
            SubscriptionID = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new EntitlementGrant
        {
            ID = "id",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            EntitlementID = "entitlement_id",
            IntegrationType = EntitlementIntegrationType.Discord,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            Status = Grants::EntitlementGrantStatus.Pending,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DeliveredAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DigitalProductDelivery = new()
            {
                Files =
                [
                    new()
                    {
                        DownloadUrl = "download_url",
                        ExpiresIn = 0,
                        FileID = "file_id",
                        Filename = "filename",
                        ContentType = "content_type",
                        FileSize = 0,
                    },
                ],
                ExternalUrl = "external_url",
                Instructions = "instructions",
            },
            ErrorCode = "error_code",
            ErrorMessage = "error_message",
            Feature = new() { FeatureID = "feature_id", FeatureType = FeatureType.Boolean },
            LicenseKey = new()
            {
                ID = "id",
                ActivationsUsed = 0,
                Key = "key",
                Status = LicenseKeys::LicenseKeyStatus.Active,
                ActivationsLimit = 0,
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ExternalLicenseID = "external_license_id",
            },
            OAuthExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            OAuthUrl = "oauth_url",
            PaymentID = "payment_id",
            RevocationReason = "revocation_reason",
            RevokedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SubscriptionID = "subscription_id",
        };

        EntitlementGrant copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class InvoiceTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Invoice
        {
            AllowedActions = [Invoices::AllowedAction.Edit],
            AmountDue = 0,
            AmountPaid = 0,
            AmountRefunded = 0,
            BillingMode = Invoices::BillingMode.Normal,
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Credits = 0,
            Currency = Currency.Aed,
            Customer = new()
            {
                BillingAddress = new()
                {
                    City = "city",
                    Country = CountryCode.Af,
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                CcEmails = ["string"],
                CustomerID = "customer_id",
                Email = "email",
                TaxID = "tax_id",
            },
            DiscountIds = ["string"],
            EditableFields = [Invoices::EditableField.Customer],
            Frequency = new Invoices::OneTime(),
            InvoiceID = "invoice_id",
            Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
            RefundIds = ["string"],
            RetryCount = 0,
            ReviewRequired = true,
            RowVersion = 0,
            Status = Invoices::InvoiceStatus.Open,
            SubscriptionIds = ["string"],
            Tags = [Invoices::InvoiceTag.Refunded],
            Tax = 0,
            TotalAmount = 0,
            CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
            DueAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DunningState = Invoices::DunningState.NotStarted,
            FinalizedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            HostedUrl = "hosted_url",
            Lines =
            [
                new()
                {
                    Amount = 0,
                    Kind = Invoices::Kind.Subscription,
                    Quantity = 0,
                    Tax = 0,
                    TaxInclusive = true,
                    UnitAmount = 0,
                    AddonID = "addon_id",
                    Description = "description",
                    Name = "name",
                    PeriodEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PeriodStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PricingCaption = "pricing_caption",
                    PricingModel = AddonPricingModel.Flat,
                    ProductID = "product_id",
                    SubscriptionID = "subscription_id",
                    TaxRate = 0,
                },
            ],
            Memo = "memo",
            NextReminderAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            NextRetryAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentMethodID = "payment_method_id",
            PaymentTermsDays = 0,
            Payments =
            [
                new()
                {
                    Amount = 0,
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PaymentID = "payment_id",
                    RetryAttempt = 0,
                    Status = Payments::IntentStatus.Succeeded,
                },
            ],
            PdfUrl = "pdf_url",
            ReminderSettings = new Invoices::Snapshot()
            {
                OffsetsMinutes = [0],
                Paused = true,
                RemindersEnabled = true,
            },
            ReviewDeadline = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        List<ApiEnum<string, Invoices::AllowedAction>> expectedAllowedActions =
        [
            Invoices::AllowedAction.Edit,
        ];
        long expectedAmountDue = 0;
        long expectedAmountPaid = 0;
        long expectedAmountRefunded = 0;
        ApiEnum<string, Invoices::BillingMode> expectedBillingMode = Invoices::BillingMode.Normal;
        string expectedBusinessID = "business_id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        long expectedCredits = 0;
        ApiEnum<string, Currency> expectedCurrency = Currency.Aed;
        Invoices::Customer expectedCustomer = new()
        {
            BillingAddress = new()
            {
                City = "city",
                Country = CountryCode.Af,
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            CcEmails = ["string"],
            CustomerID = "customer_id",
            Email = "email",
            TaxID = "tax_id",
        };
        List<string> expectedDiscountIds = ["string"];
        List<ApiEnum<string, Invoices::EditableField>> expectedEditableFields =
        [
            Invoices::EditableField.Customer,
        ];
        Invoices::Frequency expectedFrequency = new Invoices::OneTime();
        string expectedInvoiceID = "invoice_id";
        JsonElement expectedMetadata = JsonSerializer.Deserialize<JsonElement>("{}");
        List<string> expectedRefundIds = ["string"];
        int expectedRetryCount = 0;
        bool expectedReviewRequired = true;
        long expectedRowVersion = 0;
        ApiEnum<string, Invoices::InvoiceStatus> expectedStatus = Invoices::InvoiceStatus.Open;
        List<string> expectedSubscriptionIds = ["string"];
        List<ApiEnum<string, Invoices::InvoiceTag>> expectedTags = [Invoices::InvoiceTag.Refunded];
        int expectedTax = 0;
        int expectedTotalAmount = 0;
        ApiEnum<string, Invoices::InvoiceCollectionMethod> expectedCollectionMethod =
            Invoices::InvoiceCollectionMethod.AutoCharge;
        DateTimeOffset expectedDueAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, Invoices::DunningState> expectedDunningState =
            Invoices::DunningState.NotStarted;
        DateTimeOffset expectedFinalizedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedHostedUrl = "hosted_url";
        List<Invoices::InvoiceLine> expectedLines =
        [
            new()
            {
                Amount = 0,
                Kind = Invoices::Kind.Subscription,
                Quantity = 0,
                Tax = 0,
                TaxInclusive = true,
                UnitAmount = 0,
                AddonID = "addon_id",
                Description = "description",
                Name = "name",
                PeriodEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PeriodStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PricingCaption = "pricing_caption",
                PricingModel = AddonPricingModel.Flat,
                ProductID = "product_id",
                SubscriptionID = "subscription_id",
                TaxRate = 0,
            },
        ];
        string expectedMemo = "memo";
        DateTimeOffset expectedNextReminderAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        DateTimeOffset expectedNextRetryAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedPaymentMethodID = "payment_method_id";
        int expectedPaymentTermsDays = 0;
        List<Invoices::Payment> expectedPayments =
        [
            new()
            {
                Amount = 0,
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentID = "payment_id",
                RetryAttempt = 0,
                Status = Payments::IntentStatus.Succeeded,
            },
        ];
        string expectedPdfUrl = "pdf_url";
        Invoices::ReminderSettings expectedReminderSettings = new Invoices::Snapshot()
        {
            OffsetsMinutes = [0],
            Paused = true,
            RemindersEnabled = true,
        };
        DateTimeOffset expectedReviewDeadline = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        DateTimeOffset expectedSentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        JsonElement expectedPayloadType = JsonSerializer.SerializeToElement("Invoice");

        Assert.Equal(expectedAllowedActions.Count, model.AllowedActions.Count);
        for (int i = 0; i < expectedAllowedActions.Count; i++)
        {
            Assert.Equal(expectedAllowedActions[i], model.AllowedActions[i]);
        }
        Assert.Equal(expectedAmountDue, model.AmountDue);
        Assert.Equal(expectedAmountPaid, model.AmountPaid);
        Assert.Equal(expectedAmountRefunded, model.AmountRefunded);
        Assert.Equal(expectedBillingMode, model.BillingMode);
        Assert.Equal(expectedBusinessID, model.BusinessID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedCredits, model.Credits);
        Assert.Equal(expectedCurrency, model.Currency);
        Assert.Equal(expectedCustomer, model.Customer);
        Assert.Equal(expectedDiscountIds.Count, model.DiscountIds.Count);
        for (int i = 0; i < expectedDiscountIds.Count; i++)
        {
            Assert.Equal(expectedDiscountIds[i], model.DiscountIds[i]);
        }
        Assert.Equal(expectedEditableFields.Count, model.EditableFields.Count);
        for (int i = 0; i < expectedEditableFields.Count; i++)
        {
            Assert.Equal(expectedEditableFields[i], model.EditableFields[i]);
        }
        Assert.Equal(expectedFrequency, model.Frequency);
        Assert.Equal(expectedInvoiceID, model.InvoiceID);
        Assert.True(JsonElement.DeepEquals(expectedMetadata, model.Metadata));
        Assert.Equal(expectedRefundIds.Count, model.RefundIds.Count);
        for (int i = 0; i < expectedRefundIds.Count; i++)
        {
            Assert.Equal(expectedRefundIds[i], model.RefundIds[i]);
        }
        Assert.Equal(expectedRetryCount, model.RetryCount);
        Assert.Equal(expectedReviewRequired, model.ReviewRequired);
        Assert.Equal(expectedRowVersion, model.RowVersion);
        Assert.Equal(expectedStatus, model.Status);
        Assert.Equal(expectedSubscriptionIds.Count, model.SubscriptionIds.Count);
        for (int i = 0; i < expectedSubscriptionIds.Count; i++)
        {
            Assert.Equal(expectedSubscriptionIds[i], model.SubscriptionIds[i]);
        }
        Assert.Equal(expectedTags.Count, model.Tags.Count);
        for (int i = 0; i < expectedTags.Count; i++)
        {
            Assert.Equal(expectedTags[i], model.Tags[i]);
        }
        Assert.Equal(expectedTax, model.Tax);
        Assert.Equal(expectedTotalAmount, model.TotalAmount);
        Assert.Equal(expectedCollectionMethod, model.CollectionMethod);
        Assert.Equal(expectedDueAt, model.DueAt);
        Assert.Equal(expectedDunningState, model.DunningState);
        Assert.Equal(expectedFinalizedAt, model.FinalizedAt);
        Assert.Equal(expectedHostedUrl, model.HostedUrl);
        Assert.NotNull(model.Lines);
        Assert.Equal(expectedLines.Count, model.Lines.Count);
        for (int i = 0; i < expectedLines.Count; i++)
        {
            Assert.Equal(expectedLines[i], model.Lines[i]);
        }
        Assert.Equal(expectedMemo, model.Memo);
        Assert.Equal(expectedNextReminderAt, model.NextReminderAt);
        Assert.Equal(expectedNextRetryAt, model.NextRetryAt);
        Assert.Equal(expectedPaymentMethodID, model.PaymentMethodID);
        Assert.Equal(expectedPaymentTermsDays, model.PaymentTermsDays);
        Assert.NotNull(model.Payments);
        Assert.Equal(expectedPayments.Count, model.Payments.Count);
        for (int i = 0; i < expectedPayments.Count; i++)
        {
            Assert.Equal(expectedPayments[i], model.Payments[i]);
        }
        Assert.Equal(expectedPdfUrl, model.PdfUrl);
        Assert.Equal(expectedReminderSettings, model.ReminderSettings);
        Assert.Equal(expectedReviewDeadline, model.ReviewDeadline);
        Assert.Equal(expectedSentAt, model.SentAt);
        Assert.True(JsonElement.DeepEquals(expectedPayloadType, model.PayloadType));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Invoice
        {
            AllowedActions = [Invoices::AllowedAction.Edit],
            AmountDue = 0,
            AmountPaid = 0,
            AmountRefunded = 0,
            BillingMode = Invoices::BillingMode.Normal,
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Credits = 0,
            Currency = Currency.Aed,
            Customer = new()
            {
                BillingAddress = new()
                {
                    City = "city",
                    Country = CountryCode.Af,
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                CcEmails = ["string"],
                CustomerID = "customer_id",
                Email = "email",
                TaxID = "tax_id",
            },
            DiscountIds = ["string"],
            EditableFields = [Invoices::EditableField.Customer],
            Frequency = new Invoices::OneTime(),
            InvoiceID = "invoice_id",
            Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
            RefundIds = ["string"],
            RetryCount = 0,
            ReviewRequired = true,
            RowVersion = 0,
            Status = Invoices::InvoiceStatus.Open,
            SubscriptionIds = ["string"],
            Tags = [Invoices::InvoiceTag.Refunded],
            Tax = 0,
            TotalAmount = 0,
            CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
            DueAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DunningState = Invoices::DunningState.NotStarted,
            FinalizedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            HostedUrl = "hosted_url",
            Lines =
            [
                new()
                {
                    Amount = 0,
                    Kind = Invoices::Kind.Subscription,
                    Quantity = 0,
                    Tax = 0,
                    TaxInclusive = true,
                    UnitAmount = 0,
                    AddonID = "addon_id",
                    Description = "description",
                    Name = "name",
                    PeriodEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PeriodStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PricingCaption = "pricing_caption",
                    PricingModel = AddonPricingModel.Flat,
                    ProductID = "product_id",
                    SubscriptionID = "subscription_id",
                    TaxRate = 0,
                },
            ],
            Memo = "memo",
            NextReminderAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            NextRetryAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentMethodID = "payment_method_id",
            PaymentTermsDays = 0,
            Payments =
            [
                new()
                {
                    Amount = 0,
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PaymentID = "payment_id",
                    RetryAttempt = 0,
                    Status = Payments::IntentStatus.Succeeded,
                },
            ],
            PdfUrl = "pdf_url",
            ReminderSettings = new Invoices::Snapshot()
            {
                OffsetsMinutes = [0],
                Paused = true,
                RemindersEnabled = true,
            },
            ReviewDeadline = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Invoice>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Invoice
        {
            AllowedActions = [Invoices::AllowedAction.Edit],
            AmountDue = 0,
            AmountPaid = 0,
            AmountRefunded = 0,
            BillingMode = Invoices::BillingMode.Normal,
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Credits = 0,
            Currency = Currency.Aed,
            Customer = new()
            {
                BillingAddress = new()
                {
                    City = "city",
                    Country = CountryCode.Af,
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                CcEmails = ["string"],
                CustomerID = "customer_id",
                Email = "email",
                TaxID = "tax_id",
            },
            DiscountIds = ["string"],
            EditableFields = [Invoices::EditableField.Customer],
            Frequency = new Invoices::OneTime(),
            InvoiceID = "invoice_id",
            Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
            RefundIds = ["string"],
            RetryCount = 0,
            ReviewRequired = true,
            RowVersion = 0,
            Status = Invoices::InvoiceStatus.Open,
            SubscriptionIds = ["string"],
            Tags = [Invoices::InvoiceTag.Refunded],
            Tax = 0,
            TotalAmount = 0,
            CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
            DueAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DunningState = Invoices::DunningState.NotStarted,
            FinalizedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            HostedUrl = "hosted_url",
            Lines =
            [
                new()
                {
                    Amount = 0,
                    Kind = Invoices::Kind.Subscription,
                    Quantity = 0,
                    Tax = 0,
                    TaxInclusive = true,
                    UnitAmount = 0,
                    AddonID = "addon_id",
                    Description = "description",
                    Name = "name",
                    PeriodEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PeriodStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PricingCaption = "pricing_caption",
                    PricingModel = AddonPricingModel.Flat,
                    ProductID = "product_id",
                    SubscriptionID = "subscription_id",
                    TaxRate = 0,
                },
            ],
            Memo = "memo",
            NextReminderAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            NextRetryAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentMethodID = "payment_method_id",
            PaymentTermsDays = 0,
            Payments =
            [
                new()
                {
                    Amount = 0,
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PaymentID = "payment_id",
                    RetryAttempt = 0,
                    Status = Payments::IntentStatus.Succeeded,
                },
            ],
            PdfUrl = "pdf_url",
            ReminderSettings = new Invoices::Snapshot()
            {
                OffsetsMinutes = [0],
                Paused = true,
                RemindersEnabled = true,
            },
            ReviewDeadline = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Invoice>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<ApiEnum<string, Invoices::AllowedAction>> expectedAllowedActions =
        [
            Invoices::AllowedAction.Edit,
        ];
        long expectedAmountDue = 0;
        long expectedAmountPaid = 0;
        long expectedAmountRefunded = 0;
        ApiEnum<string, Invoices::BillingMode> expectedBillingMode = Invoices::BillingMode.Normal;
        string expectedBusinessID = "business_id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        long expectedCredits = 0;
        ApiEnum<string, Currency> expectedCurrency = Currency.Aed;
        Invoices::Customer expectedCustomer = new()
        {
            BillingAddress = new()
            {
                City = "city",
                Country = CountryCode.Af,
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            CcEmails = ["string"],
            CustomerID = "customer_id",
            Email = "email",
            TaxID = "tax_id",
        };
        List<string> expectedDiscountIds = ["string"];
        List<ApiEnum<string, Invoices::EditableField>> expectedEditableFields =
        [
            Invoices::EditableField.Customer,
        ];
        Invoices::Frequency expectedFrequency = new Invoices::OneTime();
        string expectedInvoiceID = "invoice_id";
        JsonElement expectedMetadata = JsonSerializer.Deserialize<JsonElement>("{}");
        List<string> expectedRefundIds = ["string"];
        int expectedRetryCount = 0;
        bool expectedReviewRequired = true;
        long expectedRowVersion = 0;
        ApiEnum<string, Invoices::InvoiceStatus> expectedStatus = Invoices::InvoiceStatus.Open;
        List<string> expectedSubscriptionIds = ["string"];
        List<ApiEnum<string, Invoices::InvoiceTag>> expectedTags = [Invoices::InvoiceTag.Refunded];
        int expectedTax = 0;
        int expectedTotalAmount = 0;
        ApiEnum<string, Invoices::InvoiceCollectionMethod> expectedCollectionMethod =
            Invoices::InvoiceCollectionMethod.AutoCharge;
        DateTimeOffset expectedDueAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, Invoices::DunningState> expectedDunningState =
            Invoices::DunningState.NotStarted;
        DateTimeOffset expectedFinalizedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedHostedUrl = "hosted_url";
        List<Invoices::InvoiceLine> expectedLines =
        [
            new()
            {
                Amount = 0,
                Kind = Invoices::Kind.Subscription,
                Quantity = 0,
                Tax = 0,
                TaxInclusive = true,
                UnitAmount = 0,
                AddonID = "addon_id",
                Description = "description",
                Name = "name",
                PeriodEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PeriodStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PricingCaption = "pricing_caption",
                PricingModel = AddonPricingModel.Flat,
                ProductID = "product_id",
                SubscriptionID = "subscription_id",
                TaxRate = 0,
            },
        ];
        string expectedMemo = "memo";
        DateTimeOffset expectedNextReminderAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        DateTimeOffset expectedNextRetryAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedPaymentMethodID = "payment_method_id";
        int expectedPaymentTermsDays = 0;
        List<Invoices::Payment> expectedPayments =
        [
            new()
            {
                Amount = 0,
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentID = "payment_id",
                RetryAttempt = 0,
                Status = Payments::IntentStatus.Succeeded,
            },
        ];
        string expectedPdfUrl = "pdf_url";
        Invoices::ReminderSettings expectedReminderSettings = new Invoices::Snapshot()
        {
            OffsetsMinutes = [0],
            Paused = true,
            RemindersEnabled = true,
        };
        DateTimeOffset expectedReviewDeadline = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        DateTimeOffset expectedSentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        JsonElement expectedPayloadType = JsonSerializer.SerializeToElement("Invoice");

        Assert.Equal(expectedAllowedActions.Count, deserialized.AllowedActions.Count);
        for (int i = 0; i < expectedAllowedActions.Count; i++)
        {
            Assert.Equal(expectedAllowedActions[i], deserialized.AllowedActions[i]);
        }
        Assert.Equal(expectedAmountDue, deserialized.AmountDue);
        Assert.Equal(expectedAmountPaid, deserialized.AmountPaid);
        Assert.Equal(expectedAmountRefunded, deserialized.AmountRefunded);
        Assert.Equal(expectedBillingMode, deserialized.BillingMode);
        Assert.Equal(expectedBusinessID, deserialized.BusinessID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedCredits, deserialized.Credits);
        Assert.Equal(expectedCurrency, deserialized.Currency);
        Assert.Equal(expectedCustomer, deserialized.Customer);
        Assert.Equal(expectedDiscountIds.Count, deserialized.DiscountIds.Count);
        for (int i = 0; i < expectedDiscountIds.Count; i++)
        {
            Assert.Equal(expectedDiscountIds[i], deserialized.DiscountIds[i]);
        }
        Assert.Equal(expectedEditableFields.Count, deserialized.EditableFields.Count);
        for (int i = 0; i < expectedEditableFields.Count; i++)
        {
            Assert.Equal(expectedEditableFields[i], deserialized.EditableFields[i]);
        }
        Assert.Equal(expectedFrequency, deserialized.Frequency);
        Assert.Equal(expectedInvoiceID, deserialized.InvoiceID);
        Assert.True(JsonElement.DeepEquals(expectedMetadata, deserialized.Metadata));
        Assert.Equal(expectedRefundIds.Count, deserialized.RefundIds.Count);
        for (int i = 0; i < expectedRefundIds.Count; i++)
        {
            Assert.Equal(expectedRefundIds[i], deserialized.RefundIds[i]);
        }
        Assert.Equal(expectedRetryCount, deserialized.RetryCount);
        Assert.Equal(expectedReviewRequired, deserialized.ReviewRequired);
        Assert.Equal(expectedRowVersion, deserialized.RowVersion);
        Assert.Equal(expectedStatus, deserialized.Status);
        Assert.Equal(expectedSubscriptionIds.Count, deserialized.SubscriptionIds.Count);
        for (int i = 0; i < expectedSubscriptionIds.Count; i++)
        {
            Assert.Equal(expectedSubscriptionIds[i], deserialized.SubscriptionIds[i]);
        }
        Assert.Equal(expectedTags.Count, deserialized.Tags.Count);
        for (int i = 0; i < expectedTags.Count; i++)
        {
            Assert.Equal(expectedTags[i], deserialized.Tags[i]);
        }
        Assert.Equal(expectedTax, deserialized.Tax);
        Assert.Equal(expectedTotalAmount, deserialized.TotalAmount);
        Assert.Equal(expectedCollectionMethod, deserialized.CollectionMethod);
        Assert.Equal(expectedDueAt, deserialized.DueAt);
        Assert.Equal(expectedDunningState, deserialized.DunningState);
        Assert.Equal(expectedFinalizedAt, deserialized.FinalizedAt);
        Assert.Equal(expectedHostedUrl, deserialized.HostedUrl);
        Assert.NotNull(deserialized.Lines);
        Assert.Equal(expectedLines.Count, deserialized.Lines.Count);
        for (int i = 0; i < expectedLines.Count; i++)
        {
            Assert.Equal(expectedLines[i], deserialized.Lines[i]);
        }
        Assert.Equal(expectedMemo, deserialized.Memo);
        Assert.Equal(expectedNextReminderAt, deserialized.NextReminderAt);
        Assert.Equal(expectedNextRetryAt, deserialized.NextRetryAt);
        Assert.Equal(expectedPaymentMethodID, deserialized.PaymentMethodID);
        Assert.Equal(expectedPaymentTermsDays, deserialized.PaymentTermsDays);
        Assert.NotNull(deserialized.Payments);
        Assert.Equal(expectedPayments.Count, deserialized.Payments.Count);
        for (int i = 0; i < expectedPayments.Count; i++)
        {
            Assert.Equal(expectedPayments[i], deserialized.Payments[i]);
        }
        Assert.Equal(expectedPdfUrl, deserialized.PdfUrl);
        Assert.Equal(expectedReminderSettings, deserialized.ReminderSettings);
        Assert.Equal(expectedReviewDeadline, deserialized.ReviewDeadline);
        Assert.Equal(expectedSentAt, deserialized.SentAt);
        Assert.True(JsonElement.DeepEquals(expectedPayloadType, deserialized.PayloadType));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Invoice
        {
            AllowedActions = [Invoices::AllowedAction.Edit],
            AmountDue = 0,
            AmountPaid = 0,
            AmountRefunded = 0,
            BillingMode = Invoices::BillingMode.Normal,
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Credits = 0,
            Currency = Currency.Aed,
            Customer = new()
            {
                BillingAddress = new()
                {
                    City = "city",
                    Country = CountryCode.Af,
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                CcEmails = ["string"],
                CustomerID = "customer_id",
                Email = "email",
                TaxID = "tax_id",
            },
            DiscountIds = ["string"],
            EditableFields = [Invoices::EditableField.Customer],
            Frequency = new Invoices::OneTime(),
            InvoiceID = "invoice_id",
            Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
            RefundIds = ["string"],
            RetryCount = 0,
            ReviewRequired = true,
            RowVersion = 0,
            Status = Invoices::InvoiceStatus.Open,
            SubscriptionIds = ["string"],
            Tags = [Invoices::InvoiceTag.Refunded],
            Tax = 0,
            TotalAmount = 0,
            CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
            DueAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DunningState = Invoices::DunningState.NotStarted,
            FinalizedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            HostedUrl = "hosted_url",
            Lines =
            [
                new()
                {
                    Amount = 0,
                    Kind = Invoices::Kind.Subscription,
                    Quantity = 0,
                    Tax = 0,
                    TaxInclusive = true,
                    UnitAmount = 0,
                    AddonID = "addon_id",
                    Description = "description",
                    Name = "name",
                    PeriodEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PeriodStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PricingCaption = "pricing_caption",
                    PricingModel = AddonPricingModel.Flat,
                    ProductID = "product_id",
                    SubscriptionID = "subscription_id",
                    TaxRate = 0,
                },
            ],
            Memo = "memo",
            NextReminderAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            NextRetryAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentMethodID = "payment_method_id",
            PaymentTermsDays = 0,
            Payments =
            [
                new()
                {
                    Amount = 0,
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PaymentID = "payment_id",
                    RetryAttempt = 0,
                    Status = Payments::IntentStatus.Succeeded,
                },
            ],
            PdfUrl = "pdf_url",
            ReminderSettings = new Invoices::Snapshot()
            {
                OffsetsMinutes = [0],
                Paused = true,
                RemindersEnabled = true,
            },
            ReviewDeadline = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Invoice
        {
            AllowedActions = [Invoices::AllowedAction.Edit],
            AmountDue = 0,
            AmountPaid = 0,
            AmountRefunded = 0,
            BillingMode = Invoices::BillingMode.Normal,
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Credits = 0,
            Currency = Currency.Aed,
            Customer = new()
            {
                BillingAddress = new()
                {
                    City = "city",
                    Country = CountryCode.Af,
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                CcEmails = ["string"],
                CustomerID = "customer_id",
                Email = "email",
                TaxID = "tax_id",
            },
            DiscountIds = ["string"],
            EditableFields = [Invoices::EditableField.Customer],
            Frequency = new Invoices::OneTime(),
            InvoiceID = "invoice_id",
            Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
            RefundIds = ["string"],
            RetryCount = 0,
            ReviewRequired = true,
            RowVersion = 0,
            Status = Invoices::InvoiceStatus.Open,
            SubscriptionIds = ["string"],
            Tags = [Invoices::InvoiceTag.Refunded],
            Tax = 0,
            TotalAmount = 0,
            DueAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            FinalizedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            HostedUrl = "hosted_url",
            Lines =
            [
                new()
                {
                    Amount = 0,
                    Kind = Invoices::Kind.Subscription,
                    Quantity = 0,
                    Tax = 0,
                    TaxInclusive = true,
                    UnitAmount = 0,
                    AddonID = "addon_id",
                    Description = "description",
                    Name = "name",
                    PeriodEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PeriodStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PricingCaption = "pricing_caption",
                    PricingModel = AddonPricingModel.Flat,
                    ProductID = "product_id",
                    SubscriptionID = "subscription_id",
                    TaxRate = 0,
                },
            ],
            Memo = "memo",
            NextReminderAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            NextRetryAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentMethodID = "payment_method_id",
            PaymentTermsDays = 0,
            Payments =
            [
                new()
                {
                    Amount = 0,
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PaymentID = "payment_id",
                    RetryAttempt = 0,
                    Status = Payments::IntentStatus.Succeeded,
                },
            ],
            PdfUrl = "pdf_url",
            ReminderSettings = new Invoices::Snapshot()
            {
                OffsetsMinutes = [0],
                Paused = true,
                RemindersEnabled = true,
            },
            ReviewDeadline = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        Assert.Null(model.CollectionMethod);
        Assert.False(model.RawData.ContainsKey("collection_method"));
        Assert.Null(model.DunningState);
        Assert.False(model.RawData.ContainsKey("dunning_state"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Invoice
        {
            AllowedActions = [Invoices::AllowedAction.Edit],
            AmountDue = 0,
            AmountPaid = 0,
            AmountRefunded = 0,
            BillingMode = Invoices::BillingMode.Normal,
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Credits = 0,
            Currency = Currency.Aed,
            Customer = new()
            {
                BillingAddress = new()
                {
                    City = "city",
                    Country = CountryCode.Af,
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                CcEmails = ["string"],
                CustomerID = "customer_id",
                Email = "email",
                TaxID = "tax_id",
            },
            DiscountIds = ["string"],
            EditableFields = [Invoices::EditableField.Customer],
            Frequency = new Invoices::OneTime(),
            InvoiceID = "invoice_id",
            Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
            RefundIds = ["string"],
            RetryCount = 0,
            ReviewRequired = true,
            RowVersion = 0,
            Status = Invoices::InvoiceStatus.Open,
            SubscriptionIds = ["string"],
            Tags = [Invoices::InvoiceTag.Refunded],
            Tax = 0,
            TotalAmount = 0,
            DueAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            FinalizedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            HostedUrl = "hosted_url",
            Lines =
            [
                new()
                {
                    Amount = 0,
                    Kind = Invoices::Kind.Subscription,
                    Quantity = 0,
                    Tax = 0,
                    TaxInclusive = true,
                    UnitAmount = 0,
                    AddonID = "addon_id",
                    Description = "description",
                    Name = "name",
                    PeriodEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PeriodStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PricingCaption = "pricing_caption",
                    PricingModel = AddonPricingModel.Flat,
                    ProductID = "product_id",
                    SubscriptionID = "subscription_id",
                    TaxRate = 0,
                },
            ],
            Memo = "memo",
            NextReminderAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            NextRetryAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentMethodID = "payment_method_id",
            PaymentTermsDays = 0,
            Payments =
            [
                new()
                {
                    Amount = 0,
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PaymentID = "payment_id",
                    RetryAttempt = 0,
                    Status = Payments::IntentStatus.Succeeded,
                },
            ],
            PdfUrl = "pdf_url",
            ReminderSettings = new Invoices::Snapshot()
            {
                OffsetsMinutes = [0],
                Paused = true,
                RemindersEnabled = true,
            },
            ReviewDeadline = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Invoice
        {
            AllowedActions = [Invoices::AllowedAction.Edit],
            AmountDue = 0,
            AmountPaid = 0,
            AmountRefunded = 0,
            BillingMode = Invoices::BillingMode.Normal,
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Credits = 0,
            Currency = Currency.Aed,
            Customer = new()
            {
                BillingAddress = new()
                {
                    City = "city",
                    Country = CountryCode.Af,
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                CcEmails = ["string"],
                CustomerID = "customer_id",
                Email = "email",
                TaxID = "tax_id",
            },
            DiscountIds = ["string"],
            EditableFields = [Invoices::EditableField.Customer],
            Frequency = new Invoices::OneTime(),
            InvoiceID = "invoice_id",
            Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
            RefundIds = ["string"],
            RetryCount = 0,
            ReviewRequired = true,
            RowVersion = 0,
            Status = Invoices::InvoiceStatus.Open,
            SubscriptionIds = ["string"],
            Tags = [Invoices::InvoiceTag.Refunded],
            Tax = 0,
            TotalAmount = 0,
            DueAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            FinalizedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            HostedUrl = "hosted_url",
            Lines =
            [
                new()
                {
                    Amount = 0,
                    Kind = Invoices::Kind.Subscription,
                    Quantity = 0,
                    Tax = 0,
                    TaxInclusive = true,
                    UnitAmount = 0,
                    AddonID = "addon_id",
                    Description = "description",
                    Name = "name",
                    PeriodEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PeriodStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PricingCaption = "pricing_caption",
                    PricingModel = AddonPricingModel.Flat,
                    ProductID = "product_id",
                    SubscriptionID = "subscription_id",
                    TaxRate = 0,
                },
            ],
            Memo = "memo",
            NextReminderAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            NextRetryAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentMethodID = "payment_method_id",
            PaymentTermsDays = 0,
            Payments =
            [
                new()
                {
                    Amount = 0,
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PaymentID = "payment_id",
                    RetryAttempt = 0,
                    Status = Payments::IntentStatus.Succeeded,
                },
            ],
            PdfUrl = "pdf_url",
            ReminderSettings = new Invoices::Snapshot()
            {
                OffsetsMinutes = [0],
                Paused = true,
                RemindersEnabled = true,
            },
            ReviewDeadline = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),

            // Null should be interpreted as omitted for these properties
            CollectionMethod = null,
            DunningState = null,
        };

        Assert.Null(model.CollectionMethod);
        Assert.False(model.RawData.ContainsKey("collection_method"));
        Assert.Null(model.DunningState);
        Assert.False(model.RawData.ContainsKey("dunning_state"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Invoice
        {
            AllowedActions = [Invoices::AllowedAction.Edit],
            AmountDue = 0,
            AmountPaid = 0,
            AmountRefunded = 0,
            BillingMode = Invoices::BillingMode.Normal,
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Credits = 0,
            Currency = Currency.Aed,
            Customer = new()
            {
                BillingAddress = new()
                {
                    City = "city",
                    Country = CountryCode.Af,
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                CcEmails = ["string"],
                CustomerID = "customer_id",
                Email = "email",
                TaxID = "tax_id",
            },
            DiscountIds = ["string"],
            EditableFields = [Invoices::EditableField.Customer],
            Frequency = new Invoices::OneTime(),
            InvoiceID = "invoice_id",
            Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
            RefundIds = ["string"],
            RetryCount = 0,
            ReviewRequired = true,
            RowVersion = 0,
            Status = Invoices::InvoiceStatus.Open,
            SubscriptionIds = ["string"],
            Tags = [Invoices::InvoiceTag.Refunded],
            Tax = 0,
            TotalAmount = 0,
            DueAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            FinalizedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            HostedUrl = "hosted_url",
            Lines =
            [
                new()
                {
                    Amount = 0,
                    Kind = Invoices::Kind.Subscription,
                    Quantity = 0,
                    Tax = 0,
                    TaxInclusive = true,
                    UnitAmount = 0,
                    AddonID = "addon_id",
                    Description = "description",
                    Name = "name",
                    PeriodEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PeriodStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PricingCaption = "pricing_caption",
                    PricingModel = AddonPricingModel.Flat,
                    ProductID = "product_id",
                    SubscriptionID = "subscription_id",
                    TaxRate = 0,
                },
            ],
            Memo = "memo",
            NextReminderAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            NextRetryAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentMethodID = "payment_method_id",
            PaymentTermsDays = 0,
            Payments =
            [
                new()
                {
                    Amount = 0,
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PaymentID = "payment_id",
                    RetryAttempt = 0,
                    Status = Payments::IntentStatus.Succeeded,
                },
            ],
            PdfUrl = "pdf_url",
            ReminderSettings = new Invoices::Snapshot()
            {
                OffsetsMinutes = [0],
                Paused = true,
                RemindersEnabled = true,
            },
            ReviewDeadline = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),

            // Null should be interpreted as omitted for these properties
            CollectionMethod = null,
            DunningState = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Invoice
        {
            AllowedActions = [Invoices::AllowedAction.Edit],
            AmountDue = 0,
            AmountPaid = 0,
            AmountRefunded = 0,
            BillingMode = Invoices::BillingMode.Normal,
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Credits = 0,
            Currency = Currency.Aed,
            Customer = new()
            {
                BillingAddress = new()
                {
                    City = "city",
                    Country = CountryCode.Af,
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                CcEmails = ["string"],
                CustomerID = "customer_id",
                Email = "email",
                TaxID = "tax_id",
            },
            DiscountIds = ["string"],
            EditableFields = [Invoices::EditableField.Customer],
            Frequency = new Invoices::OneTime(),
            InvoiceID = "invoice_id",
            Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
            RefundIds = ["string"],
            RetryCount = 0,
            ReviewRequired = true,
            RowVersion = 0,
            Status = Invoices::InvoiceStatus.Open,
            SubscriptionIds = ["string"],
            Tags = [Invoices::InvoiceTag.Refunded],
            Tax = 0,
            TotalAmount = 0,
            CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
            DunningState = Invoices::DunningState.NotStarted,
        };

        Assert.Null(model.DueAt);
        Assert.False(model.RawData.ContainsKey("due_at"));
        Assert.Null(model.FinalizedAt);
        Assert.False(model.RawData.ContainsKey("finalized_at"));
        Assert.Null(model.HostedUrl);
        Assert.False(model.RawData.ContainsKey("hosted_url"));
        Assert.Null(model.Lines);
        Assert.False(model.RawData.ContainsKey("lines"));
        Assert.Null(model.Memo);
        Assert.False(model.RawData.ContainsKey("memo"));
        Assert.Null(model.NextReminderAt);
        Assert.False(model.RawData.ContainsKey("next_reminder_at"));
        Assert.Null(model.NextRetryAt);
        Assert.False(model.RawData.ContainsKey("next_retry_at"));
        Assert.Null(model.PaymentMethodID);
        Assert.False(model.RawData.ContainsKey("payment_method_id"));
        Assert.Null(model.PaymentTermsDays);
        Assert.False(model.RawData.ContainsKey("payment_terms_days"));
        Assert.Null(model.Payments);
        Assert.False(model.RawData.ContainsKey("payments"));
        Assert.Null(model.PdfUrl);
        Assert.False(model.RawData.ContainsKey("pdf_url"));
        Assert.Null(model.ReminderSettings);
        Assert.False(model.RawData.ContainsKey("reminder_settings"));
        Assert.Null(model.ReviewDeadline);
        Assert.False(model.RawData.ContainsKey("review_deadline"));
        Assert.Null(model.SentAt);
        Assert.False(model.RawData.ContainsKey("sent_at"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Invoice
        {
            AllowedActions = [Invoices::AllowedAction.Edit],
            AmountDue = 0,
            AmountPaid = 0,
            AmountRefunded = 0,
            BillingMode = Invoices::BillingMode.Normal,
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Credits = 0,
            Currency = Currency.Aed,
            Customer = new()
            {
                BillingAddress = new()
                {
                    City = "city",
                    Country = CountryCode.Af,
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                CcEmails = ["string"],
                CustomerID = "customer_id",
                Email = "email",
                TaxID = "tax_id",
            },
            DiscountIds = ["string"],
            EditableFields = [Invoices::EditableField.Customer],
            Frequency = new Invoices::OneTime(),
            InvoiceID = "invoice_id",
            Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
            RefundIds = ["string"],
            RetryCount = 0,
            ReviewRequired = true,
            RowVersion = 0,
            Status = Invoices::InvoiceStatus.Open,
            SubscriptionIds = ["string"],
            Tags = [Invoices::InvoiceTag.Refunded],
            Tax = 0,
            TotalAmount = 0,
            CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
            DunningState = Invoices::DunningState.NotStarted,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Invoice
        {
            AllowedActions = [Invoices::AllowedAction.Edit],
            AmountDue = 0,
            AmountPaid = 0,
            AmountRefunded = 0,
            BillingMode = Invoices::BillingMode.Normal,
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Credits = 0,
            Currency = Currency.Aed,
            Customer = new()
            {
                BillingAddress = new()
                {
                    City = "city",
                    Country = CountryCode.Af,
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                CcEmails = ["string"],
                CustomerID = "customer_id",
                Email = "email",
                TaxID = "tax_id",
            },
            DiscountIds = ["string"],
            EditableFields = [Invoices::EditableField.Customer],
            Frequency = new Invoices::OneTime(),
            InvoiceID = "invoice_id",
            Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
            RefundIds = ["string"],
            RetryCount = 0,
            ReviewRequired = true,
            RowVersion = 0,
            Status = Invoices::InvoiceStatus.Open,
            SubscriptionIds = ["string"],
            Tags = [Invoices::InvoiceTag.Refunded],
            Tax = 0,
            TotalAmount = 0,
            CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
            DunningState = Invoices::DunningState.NotStarted,

            DueAt = null,
            FinalizedAt = null,
            HostedUrl = null,
            Lines = null,
            Memo = null,
            NextReminderAt = null,
            NextRetryAt = null,
            PaymentMethodID = null,
            PaymentTermsDays = null,
            Payments = null,
            PdfUrl = null,
            ReminderSettings = null,
            ReviewDeadline = null,
            SentAt = null,
        };

        Assert.Null(model.DueAt);
        Assert.True(model.RawData.ContainsKey("due_at"));
        Assert.Null(model.FinalizedAt);
        Assert.True(model.RawData.ContainsKey("finalized_at"));
        Assert.Null(model.HostedUrl);
        Assert.True(model.RawData.ContainsKey("hosted_url"));
        Assert.Null(model.Lines);
        Assert.True(model.RawData.ContainsKey("lines"));
        Assert.Null(model.Memo);
        Assert.True(model.RawData.ContainsKey("memo"));
        Assert.Null(model.NextReminderAt);
        Assert.True(model.RawData.ContainsKey("next_reminder_at"));
        Assert.Null(model.NextRetryAt);
        Assert.True(model.RawData.ContainsKey("next_retry_at"));
        Assert.Null(model.PaymentMethodID);
        Assert.True(model.RawData.ContainsKey("payment_method_id"));
        Assert.Null(model.PaymentTermsDays);
        Assert.True(model.RawData.ContainsKey("payment_terms_days"));
        Assert.Null(model.Payments);
        Assert.True(model.RawData.ContainsKey("payments"));
        Assert.Null(model.PdfUrl);
        Assert.True(model.RawData.ContainsKey("pdf_url"));
        Assert.Null(model.ReminderSettings);
        Assert.True(model.RawData.ContainsKey("reminder_settings"));
        Assert.Null(model.ReviewDeadline);
        Assert.True(model.RawData.ContainsKey("review_deadline"));
        Assert.Null(model.SentAt);
        Assert.True(model.RawData.ContainsKey("sent_at"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Invoice
        {
            AllowedActions = [Invoices::AllowedAction.Edit],
            AmountDue = 0,
            AmountPaid = 0,
            AmountRefunded = 0,
            BillingMode = Invoices::BillingMode.Normal,
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Credits = 0,
            Currency = Currency.Aed,
            Customer = new()
            {
                BillingAddress = new()
                {
                    City = "city",
                    Country = CountryCode.Af,
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                CcEmails = ["string"],
                CustomerID = "customer_id",
                Email = "email",
                TaxID = "tax_id",
            },
            DiscountIds = ["string"],
            EditableFields = [Invoices::EditableField.Customer],
            Frequency = new Invoices::OneTime(),
            InvoiceID = "invoice_id",
            Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
            RefundIds = ["string"],
            RetryCount = 0,
            ReviewRequired = true,
            RowVersion = 0,
            Status = Invoices::InvoiceStatus.Open,
            SubscriptionIds = ["string"],
            Tags = [Invoices::InvoiceTag.Refunded],
            Tax = 0,
            TotalAmount = 0,
            CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
            DunningState = Invoices::DunningState.NotStarted,

            DueAt = null,
            FinalizedAt = null,
            HostedUrl = null,
            Lines = null,
            Memo = null,
            NextReminderAt = null,
            NextRetryAt = null,
            PaymentMethodID = null,
            PaymentTermsDays = null,
            Payments = null,
            PdfUrl = null,
            ReminderSettings = null,
            ReviewDeadline = null,
            SentAt = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Invoice
        {
            AllowedActions = [Invoices::AllowedAction.Edit],
            AmountDue = 0,
            AmountPaid = 0,
            AmountRefunded = 0,
            BillingMode = Invoices::BillingMode.Normal,
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Credits = 0,
            Currency = Currency.Aed,
            Customer = new()
            {
                BillingAddress = new()
                {
                    City = "city",
                    Country = CountryCode.Af,
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                CcEmails = ["string"],
                CustomerID = "customer_id",
                Email = "email",
                TaxID = "tax_id",
            },
            DiscountIds = ["string"],
            EditableFields = [Invoices::EditableField.Customer],
            Frequency = new Invoices::OneTime(),
            InvoiceID = "invoice_id",
            Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
            RefundIds = ["string"],
            RetryCount = 0,
            ReviewRequired = true,
            RowVersion = 0,
            Status = Invoices::InvoiceStatus.Open,
            SubscriptionIds = ["string"],
            Tags = [Invoices::InvoiceTag.Refunded],
            Tax = 0,
            TotalAmount = 0,
            CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
            DueAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DunningState = Invoices::DunningState.NotStarted,
            FinalizedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            HostedUrl = "hosted_url",
            Lines =
            [
                new()
                {
                    Amount = 0,
                    Kind = Invoices::Kind.Subscription,
                    Quantity = 0,
                    Tax = 0,
                    TaxInclusive = true,
                    UnitAmount = 0,
                    AddonID = "addon_id",
                    Description = "description",
                    Name = "name",
                    PeriodEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PeriodStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PricingCaption = "pricing_caption",
                    PricingModel = AddonPricingModel.Flat,
                    ProductID = "product_id",
                    SubscriptionID = "subscription_id",
                    TaxRate = 0,
                },
            ],
            Memo = "memo",
            NextReminderAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            NextRetryAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentMethodID = "payment_method_id",
            PaymentTermsDays = 0,
            Payments =
            [
                new()
                {
                    Amount = 0,
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PaymentID = "payment_id",
                    RetryAttempt = 0,
                    Status = Payments::IntentStatus.Succeeded,
                },
            ],
            PdfUrl = "pdf_url",
            ReminderSettings = new Invoices::Snapshot()
            {
                OffsetsMinutes = [0],
                Paused = true,
                RemindersEnabled = true,
            },
            ReviewDeadline = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        Invoice copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CheckoutSessionBlockedTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CheckoutSessionBlocked
        {
            CheckoutSessionID = "checkout_session_id",
            Message = "message",
            Domain = "domain",
        };

        string expectedCheckoutSessionID = "checkout_session_id";
        string expectedMessage = "message";
        JsonElement expectedPayloadType = JsonSerializer.SerializeToElement(
            "CheckoutSessionBlocked"
        );
        string expectedDomain = "domain";

        Assert.Equal(expectedCheckoutSessionID, model.CheckoutSessionID);
        Assert.Equal(expectedMessage, model.Message);
        Assert.True(JsonElement.DeepEquals(expectedPayloadType, model.PayloadType));
        Assert.Equal(expectedDomain, model.Domain);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CheckoutSessionBlocked
        {
            CheckoutSessionID = "checkout_session_id",
            Message = "message",
            Domain = "domain",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CheckoutSessionBlocked>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CheckoutSessionBlocked
        {
            CheckoutSessionID = "checkout_session_id",
            Message = "message",
            Domain = "domain",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CheckoutSessionBlocked>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedCheckoutSessionID = "checkout_session_id";
        string expectedMessage = "message";
        JsonElement expectedPayloadType = JsonSerializer.SerializeToElement(
            "CheckoutSessionBlocked"
        );
        string expectedDomain = "domain";

        Assert.Equal(expectedCheckoutSessionID, deserialized.CheckoutSessionID);
        Assert.Equal(expectedMessage, deserialized.Message);
        Assert.True(JsonElement.DeepEquals(expectedPayloadType, deserialized.PayloadType));
        Assert.Equal(expectedDomain, deserialized.Domain);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new CheckoutSessionBlocked
        {
            CheckoutSessionID = "checkout_session_id",
            Message = "message",
            Domain = "domain",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new CheckoutSessionBlocked
        {
            CheckoutSessionID = "checkout_session_id",
            Message = "message",
        };

        Assert.Null(model.Domain);
        Assert.False(model.RawData.ContainsKey("domain"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new CheckoutSessionBlocked
        {
            CheckoutSessionID = "checkout_session_id",
            Message = "message",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new CheckoutSessionBlocked
        {
            CheckoutSessionID = "checkout_session_id",
            Message = "message",

            Domain = null,
        };

        Assert.Null(model.Domain);
        Assert.True(model.RawData.ContainsKey("domain"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new CheckoutSessionBlocked
        {
            CheckoutSessionID = "checkout_session_id",
            Message = "message",

            Domain = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CheckoutSessionBlocked
        {
            CheckoutSessionID = "checkout_session_id",
            Message = "message",
            Domain = "domain",
        };

        CheckoutSessionBlocked copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CheckoutSessionTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CheckoutSession
        {
            BillingAddress = new()
            {
                City = "city",
                Country = CountryCode.Af,
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            CheckoutSessionID = "checkout_session_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DiscountCodes = ["string"],
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Origin = Origin.Merchant,
            ProductCart =
            [
                new()
                {
                    ProductID = "product_id",
                    Quantity = 0,
                    Amount = 0,
                },
            ],
            SessionType = SessionType.OneTime,
            Status = CheckoutSessionStatus.Open,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            BillingCurrency = Currency.Aed,
            CustomerEmail = "customer_email",
            CustomerID = "customer_id",
            CustomerName = "customer_name",
            Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
            PaymentID = "payment_id",
            PaymentStatus = Payments::IntentStatus.Succeeded,
        };

        BillingAddress expectedBillingAddress = new()
        {
            City = "city",
            Country = CountryCode.Af,
            State = "state",
            Street = "street",
            Zipcode = "zipcode",
        };
        string expectedCheckoutSessionID = "checkout_session_id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        List<string> expectedDiscountCodes = ["string"];
        DateTimeOffset expectedExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, Origin> expectedOrigin = Origin.Merchant;
        JsonElement expectedPayloadType = JsonSerializer.SerializeToElement("CheckoutSession");
        List<ProductCart> expectedProductCart =
        [
            new()
            {
                ProductID = "product_id",
                Quantity = 0,
                Amount = 0,
            },
        ];
        ApiEnum<string, SessionType> expectedSessionType = SessionType.OneTime;
        ApiEnum<string, CheckoutSessionStatus> expectedStatus = CheckoutSessionStatus.Open;
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, Currency> expectedBillingCurrency = Currency.Aed;
        string expectedCustomerEmail = "customer_email";
        string expectedCustomerID = "customer_id";
        string expectedCustomerName = "customer_name";
        JsonElement expectedMetadata = JsonSerializer.Deserialize<JsonElement>("{}");
        string expectedPaymentID = "payment_id";
        ApiEnum<string, Payments::IntentStatus> expectedPaymentStatus =
            Payments::IntentStatus.Succeeded;

        Assert.Equal(expectedBillingAddress, model.BillingAddress);
        Assert.Equal(expectedCheckoutSessionID, model.CheckoutSessionID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedDiscountCodes.Count, model.DiscountCodes.Count);
        for (int i = 0; i < expectedDiscountCodes.Count; i++)
        {
            Assert.Equal(expectedDiscountCodes[i], model.DiscountCodes[i]);
        }
        Assert.Equal(expectedExpiresAt, model.ExpiresAt);
        Assert.Equal(expectedOrigin, model.Origin);
        Assert.True(JsonElement.DeepEquals(expectedPayloadType, model.PayloadType));
        Assert.Equal(expectedProductCart.Count, model.ProductCart.Count);
        for (int i = 0; i < expectedProductCart.Count; i++)
        {
            Assert.Equal(expectedProductCart[i], model.ProductCart[i]);
        }
        Assert.Equal(expectedSessionType, model.SessionType);
        Assert.Equal(expectedStatus, model.Status);
        Assert.Equal(expectedUpdatedAt, model.UpdatedAt);
        Assert.Equal(expectedBillingCurrency, model.BillingCurrency);
        Assert.Equal(expectedCustomerEmail, model.CustomerEmail);
        Assert.Equal(expectedCustomerID, model.CustomerID);
        Assert.Equal(expectedCustomerName, model.CustomerName);
        Assert.NotNull(model.Metadata);
        Assert.True(JsonElement.DeepEquals(expectedMetadata, model.Metadata.Value));
        Assert.Equal(expectedPaymentID, model.PaymentID);
        Assert.Equal(expectedPaymentStatus, model.PaymentStatus);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CheckoutSession
        {
            BillingAddress = new()
            {
                City = "city",
                Country = CountryCode.Af,
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            CheckoutSessionID = "checkout_session_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DiscountCodes = ["string"],
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Origin = Origin.Merchant,
            ProductCart =
            [
                new()
                {
                    ProductID = "product_id",
                    Quantity = 0,
                    Amount = 0,
                },
            ],
            SessionType = SessionType.OneTime,
            Status = CheckoutSessionStatus.Open,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            BillingCurrency = Currency.Aed,
            CustomerEmail = "customer_email",
            CustomerID = "customer_id",
            CustomerName = "customer_name",
            Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
            PaymentID = "payment_id",
            PaymentStatus = Payments::IntentStatus.Succeeded,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CheckoutSession>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CheckoutSession
        {
            BillingAddress = new()
            {
                City = "city",
                Country = CountryCode.Af,
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            CheckoutSessionID = "checkout_session_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DiscountCodes = ["string"],
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Origin = Origin.Merchant,
            ProductCart =
            [
                new()
                {
                    ProductID = "product_id",
                    Quantity = 0,
                    Amount = 0,
                },
            ],
            SessionType = SessionType.OneTime,
            Status = CheckoutSessionStatus.Open,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            BillingCurrency = Currency.Aed,
            CustomerEmail = "customer_email",
            CustomerID = "customer_id",
            CustomerName = "customer_name",
            Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
            PaymentID = "payment_id",
            PaymentStatus = Payments::IntentStatus.Succeeded,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CheckoutSession>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        BillingAddress expectedBillingAddress = new()
        {
            City = "city",
            Country = CountryCode.Af,
            State = "state",
            Street = "street",
            Zipcode = "zipcode",
        };
        string expectedCheckoutSessionID = "checkout_session_id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        List<string> expectedDiscountCodes = ["string"];
        DateTimeOffset expectedExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, Origin> expectedOrigin = Origin.Merchant;
        JsonElement expectedPayloadType = JsonSerializer.SerializeToElement("CheckoutSession");
        List<ProductCart> expectedProductCart =
        [
            new()
            {
                ProductID = "product_id",
                Quantity = 0,
                Amount = 0,
            },
        ];
        ApiEnum<string, SessionType> expectedSessionType = SessionType.OneTime;
        ApiEnum<string, CheckoutSessionStatus> expectedStatus = CheckoutSessionStatus.Open;
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, Currency> expectedBillingCurrency = Currency.Aed;
        string expectedCustomerEmail = "customer_email";
        string expectedCustomerID = "customer_id";
        string expectedCustomerName = "customer_name";
        JsonElement expectedMetadata = JsonSerializer.Deserialize<JsonElement>("{}");
        string expectedPaymentID = "payment_id";
        ApiEnum<string, Payments::IntentStatus> expectedPaymentStatus =
            Payments::IntentStatus.Succeeded;

        Assert.Equal(expectedBillingAddress, deserialized.BillingAddress);
        Assert.Equal(expectedCheckoutSessionID, deserialized.CheckoutSessionID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedDiscountCodes.Count, deserialized.DiscountCodes.Count);
        for (int i = 0; i < expectedDiscountCodes.Count; i++)
        {
            Assert.Equal(expectedDiscountCodes[i], deserialized.DiscountCodes[i]);
        }
        Assert.Equal(expectedExpiresAt, deserialized.ExpiresAt);
        Assert.Equal(expectedOrigin, deserialized.Origin);
        Assert.True(JsonElement.DeepEquals(expectedPayloadType, deserialized.PayloadType));
        Assert.Equal(expectedProductCart.Count, deserialized.ProductCart.Count);
        for (int i = 0; i < expectedProductCart.Count; i++)
        {
            Assert.Equal(expectedProductCart[i], deserialized.ProductCart[i]);
        }
        Assert.Equal(expectedSessionType, deserialized.SessionType);
        Assert.Equal(expectedStatus, deserialized.Status);
        Assert.Equal(expectedUpdatedAt, deserialized.UpdatedAt);
        Assert.Equal(expectedBillingCurrency, deserialized.BillingCurrency);
        Assert.Equal(expectedCustomerEmail, deserialized.CustomerEmail);
        Assert.Equal(expectedCustomerID, deserialized.CustomerID);
        Assert.Equal(expectedCustomerName, deserialized.CustomerName);
        Assert.NotNull(deserialized.Metadata);
        Assert.True(JsonElement.DeepEquals(expectedMetadata, deserialized.Metadata.Value));
        Assert.Equal(expectedPaymentID, deserialized.PaymentID);
        Assert.Equal(expectedPaymentStatus, deserialized.PaymentStatus);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new CheckoutSession
        {
            BillingAddress = new()
            {
                City = "city",
                Country = CountryCode.Af,
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            CheckoutSessionID = "checkout_session_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DiscountCodes = ["string"],
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Origin = Origin.Merchant,
            ProductCart =
            [
                new()
                {
                    ProductID = "product_id",
                    Quantity = 0,
                    Amount = 0,
                },
            ],
            SessionType = SessionType.OneTime,
            Status = CheckoutSessionStatus.Open,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            BillingCurrency = Currency.Aed,
            CustomerEmail = "customer_email",
            CustomerID = "customer_id",
            CustomerName = "customer_name",
            Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
            PaymentID = "payment_id",
            PaymentStatus = Payments::IntentStatus.Succeeded,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new CheckoutSession
        {
            BillingAddress = new()
            {
                City = "city",
                Country = CountryCode.Af,
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            CheckoutSessionID = "checkout_session_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DiscountCodes = ["string"],
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Origin = Origin.Merchant,
            ProductCart =
            [
                new()
                {
                    ProductID = "product_id",
                    Quantity = 0,
                    Amount = 0,
                },
            ],
            SessionType = SessionType.OneTime,
            Status = CheckoutSessionStatus.Open,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            BillingCurrency = Currency.Aed,
            CustomerEmail = "customer_email",
            CustomerID = "customer_id",
            CustomerName = "customer_name",
            PaymentID = "payment_id",
            PaymentStatus = Payments::IntentStatus.Succeeded,
        };

        Assert.Null(model.Metadata);
        Assert.False(model.RawData.ContainsKey("metadata"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new CheckoutSession
        {
            BillingAddress = new()
            {
                City = "city",
                Country = CountryCode.Af,
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            CheckoutSessionID = "checkout_session_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DiscountCodes = ["string"],
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Origin = Origin.Merchant,
            ProductCart =
            [
                new()
                {
                    ProductID = "product_id",
                    Quantity = 0,
                    Amount = 0,
                },
            ],
            SessionType = SessionType.OneTime,
            Status = CheckoutSessionStatus.Open,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            BillingCurrency = Currency.Aed,
            CustomerEmail = "customer_email",
            CustomerID = "customer_id",
            CustomerName = "customer_name",
            PaymentID = "payment_id",
            PaymentStatus = Payments::IntentStatus.Succeeded,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new CheckoutSession
        {
            BillingAddress = new()
            {
                City = "city",
                Country = CountryCode.Af,
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            CheckoutSessionID = "checkout_session_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DiscountCodes = ["string"],
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Origin = Origin.Merchant,
            ProductCart =
            [
                new()
                {
                    ProductID = "product_id",
                    Quantity = 0,
                    Amount = 0,
                },
            ],
            SessionType = SessionType.OneTime,
            Status = CheckoutSessionStatus.Open,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            BillingCurrency = Currency.Aed,
            CustomerEmail = "customer_email",
            CustomerID = "customer_id",
            CustomerName = "customer_name",
            PaymentID = "payment_id",
            PaymentStatus = Payments::IntentStatus.Succeeded,

            // Null should be interpreted as omitted for these properties
            Metadata = null,
        };

        Assert.Null(model.Metadata);
        Assert.False(model.RawData.ContainsKey("metadata"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new CheckoutSession
        {
            BillingAddress = new()
            {
                City = "city",
                Country = CountryCode.Af,
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            CheckoutSessionID = "checkout_session_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DiscountCodes = ["string"],
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Origin = Origin.Merchant,
            ProductCart =
            [
                new()
                {
                    ProductID = "product_id",
                    Quantity = 0,
                    Amount = 0,
                },
            ],
            SessionType = SessionType.OneTime,
            Status = CheckoutSessionStatus.Open,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            BillingCurrency = Currency.Aed,
            CustomerEmail = "customer_email",
            CustomerID = "customer_id",
            CustomerName = "customer_name",
            PaymentID = "payment_id",
            PaymentStatus = Payments::IntentStatus.Succeeded,

            // Null should be interpreted as omitted for these properties
            Metadata = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new CheckoutSession
        {
            BillingAddress = new()
            {
                City = "city",
                Country = CountryCode.Af,
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            CheckoutSessionID = "checkout_session_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DiscountCodes = ["string"],
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Origin = Origin.Merchant,
            ProductCart =
            [
                new()
                {
                    ProductID = "product_id",
                    Quantity = 0,
                    Amount = 0,
                },
            ],
            SessionType = SessionType.OneTime,
            Status = CheckoutSessionStatus.Open,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        Assert.Null(model.BillingCurrency);
        Assert.False(model.RawData.ContainsKey("billing_currency"));
        Assert.Null(model.CustomerEmail);
        Assert.False(model.RawData.ContainsKey("customer_email"));
        Assert.Null(model.CustomerID);
        Assert.False(model.RawData.ContainsKey("customer_id"));
        Assert.Null(model.CustomerName);
        Assert.False(model.RawData.ContainsKey("customer_name"));
        Assert.Null(model.PaymentID);
        Assert.False(model.RawData.ContainsKey("payment_id"));
        Assert.Null(model.PaymentStatus);
        Assert.False(model.RawData.ContainsKey("payment_status"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new CheckoutSession
        {
            BillingAddress = new()
            {
                City = "city",
                Country = CountryCode.Af,
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            CheckoutSessionID = "checkout_session_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DiscountCodes = ["string"],
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Origin = Origin.Merchant,
            ProductCart =
            [
                new()
                {
                    ProductID = "product_id",
                    Quantity = 0,
                    Amount = 0,
                },
            ],
            SessionType = SessionType.OneTime,
            Status = CheckoutSessionStatus.Open,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new CheckoutSession
        {
            BillingAddress = new()
            {
                City = "city",
                Country = CountryCode.Af,
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            CheckoutSessionID = "checkout_session_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DiscountCodes = ["string"],
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Origin = Origin.Merchant,
            ProductCart =
            [
                new()
                {
                    ProductID = "product_id",
                    Quantity = 0,
                    Amount = 0,
                },
            ],
            SessionType = SessionType.OneTime,
            Status = CheckoutSessionStatus.Open,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),

            BillingCurrency = null,
            CustomerEmail = null,
            CustomerID = null,
            CustomerName = null,
            PaymentID = null,
            PaymentStatus = null,
        };

        Assert.Null(model.BillingCurrency);
        Assert.True(model.RawData.ContainsKey("billing_currency"));
        Assert.Null(model.CustomerEmail);
        Assert.True(model.RawData.ContainsKey("customer_email"));
        Assert.Null(model.CustomerID);
        Assert.True(model.RawData.ContainsKey("customer_id"));
        Assert.Null(model.CustomerName);
        Assert.True(model.RawData.ContainsKey("customer_name"));
        Assert.Null(model.PaymentID);
        Assert.True(model.RawData.ContainsKey("payment_id"));
        Assert.Null(model.PaymentStatus);
        Assert.True(model.RawData.ContainsKey("payment_status"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new CheckoutSession
        {
            BillingAddress = new()
            {
                City = "city",
                Country = CountryCode.Af,
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            CheckoutSessionID = "checkout_session_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DiscountCodes = ["string"],
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Origin = Origin.Merchant,
            ProductCart =
            [
                new()
                {
                    ProductID = "product_id",
                    Quantity = 0,
                    Amount = 0,
                },
            ],
            SessionType = SessionType.OneTime,
            Status = CheckoutSessionStatus.Open,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),

            BillingCurrency = null,
            CustomerEmail = null,
            CustomerID = null,
            CustomerName = null,
            PaymentID = null,
            PaymentStatus = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CheckoutSession
        {
            BillingAddress = new()
            {
                City = "city",
                Country = CountryCode.Af,
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            CheckoutSessionID = "checkout_session_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DiscountCodes = ["string"],
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Origin = Origin.Merchant,
            ProductCart =
            [
                new()
                {
                    ProductID = "product_id",
                    Quantity = 0,
                    Amount = 0,
                },
            ],
            SessionType = SessionType.OneTime,
            Status = CheckoutSessionStatus.Open,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            BillingCurrency = Currency.Aed,
            CustomerEmail = "customer_email",
            CustomerID = "customer_id",
            CustomerName = "customer_name",
            Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
            PaymentID = "payment_id",
            PaymentStatus = Payments::IntentStatus.Succeeded,
        };

        CheckoutSession copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class BillingAddressTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BillingAddress
        {
            City = "city",
            Country = CountryCode.Af,
            State = "state",
            Street = "street",
            Zipcode = "zipcode",
        };

        string expectedCity = "city";
        ApiEnum<string, CountryCode> expectedCountry = CountryCode.Af;
        string expectedState = "state";
        string expectedStreet = "street";
        string expectedZipcode = "zipcode";

        Assert.Equal(expectedCity, model.City);
        Assert.Equal(expectedCountry, model.Country);
        Assert.Equal(expectedState, model.State);
        Assert.Equal(expectedStreet, model.Street);
        Assert.Equal(expectedZipcode, model.Zipcode);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BillingAddress
        {
            City = "city",
            Country = CountryCode.Af,
            State = "state",
            Street = "street",
            Zipcode = "zipcode",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BillingAddress>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BillingAddress
        {
            City = "city",
            Country = CountryCode.Af,
            State = "state",
            Street = "street",
            Zipcode = "zipcode",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BillingAddress>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedCity = "city";
        ApiEnum<string, CountryCode> expectedCountry = CountryCode.Af;
        string expectedState = "state";
        string expectedStreet = "street";
        string expectedZipcode = "zipcode";

        Assert.Equal(expectedCity, deserialized.City);
        Assert.Equal(expectedCountry, deserialized.Country);
        Assert.Equal(expectedState, deserialized.State);
        Assert.Equal(expectedStreet, deserialized.Street);
        Assert.Equal(expectedZipcode, deserialized.Zipcode);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BillingAddress
        {
            City = "city",
            Country = CountryCode.Af,
            State = "state",
            Street = "street",
            Zipcode = "zipcode",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new BillingAddress { };

        Assert.Null(model.City);
        Assert.False(model.RawData.ContainsKey("city"));
        Assert.Null(model.Country);
        Assert.False(model.RawData.ContainsKey("country"));
        Assert.Null(model.State);
        Assert.False(model.RawData.ContainsKey("state"));
        Assert.Null(model.Street);
        Assert.False(model.RawData.ContainsKey("street"));
        Assert.Null(model.Zipcode);
        Assert.False(model.RawData.ContainsKey("zipcode"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new BillingAddress { };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new BillingAddress
        {
            City = null,
            Country = null,
            State = null,
            Street = null,
            Zipcode = null,
        };

        Assert.Null(model.City);
        Assert.True(model.RawData.ContainsKey("city"));
        Assert.Null(model.Country);
        Assert.True(model.RawData.ContainsKey("country"));
        Assert.Null(model.State);
        Assert.True(model.RawData.ContainsKey("state"));
        Assert.Null(model.Street);
        Assert.True(model.RawData.ContainsKey("street"));
        Assert.Null(model.Zipcode);
        Assert.True(model.RawData.ContainsKey("zipcode"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new BillingAddress
        {
            City = null,
            Country = null,
            State = null,
            Street = null,
            Zipcode = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BillingAddress
        {
            City = "city",
            Country = CountryCode.Af,
            State = "state",
            Street = "street",
            Zipcode = "zipcode",
        };

        BillingAddress copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class OriginTest : TestBase
{
    [Theory]
    [InlineData(Origin.Merchant)]
    [InlineData(Origin.Recovery)]
    [InlineData(Origin.Dunning)]
    public void Validation_Works(Origin rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Origin> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Origin>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<DodoPaymentsInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Origin.Merchant)]
    [InlineData(Origin.Recovery)]
    [InlineData(Origin.Dunning)]
    public void SerializationRoundtrip_Works(Origin rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Origin> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Origin>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Origin>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Origin>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class ProductCartTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new ProductCart
        {
            ProductID = "product_id",
            Quantity = 0,
            Amount = 0,
        };

        string expectedProductID = "product_id";
        int expectedQuantity = 0;
        int expectedAmount = 0;

        Assert.Equal(expectedProductID, model.ProductID);
        Assert.Equal(expectedQuantity, model.Quantity);
        Assert.Equal(expectedAmount, model.Amount);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new ProductCart
        {
            ProductID = "product_id",
            Quantity = 0,
            Amount = 0,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ProductCart>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new ProductCart
        {
            ProductID = "product_id",
            Quantity = 0,
            Amount = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ProductCart>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedProductID = "product_id";
        int expectedQuantity = 0;
        int expectedAmount = 0;

        Assert.Equal(expectedProductID, deserialized.ProductID);
        Assert.Equal(expectedQuantity, deserialized.Quantity);
        Assert.Equal(expectedAmount, deserialized.Amount);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new ProductCart
        {
            ProductID = "product_id",
            Quantity = 0,
            Amount = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new ProductCart { ProductID = "product_id", Quantity = 0 };

        Assert.Null(model.Amount);
        Assert.False(model.RawData.ContainsKey("amount"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new ProductCart { ProductID = "product_id", Quantity = 0 };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new ProductCart
        {
            ProductID = "product_id",
            Quantity = 0,

            Amount = null,
        };

        Assert.Null(model.Amount);
        Assert.True(model.RawData.ContainsKey("amount"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new ProductCart
        {
            ProductID = "product_id",
            Quantity = 0,

            Amount = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new ProductCart
        {
            ProductID = "product_id",
            Quantity = 0,
            Amount = 0,
        };

        ProductCart copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class SessionTypeTest : TestBase
{
    [Theory]
    [InlineData(SessionType.OneTime)]
    [InlineData(SessionType.Subscription)]
    public void Validation_Works(SessionType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, SessionType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, SessionType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<DodoPaymentsInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(SessionType.OneTime)]
    [InlineData(SessionType.Subscription)]
    public void SerializationRoundtrip_Works(SessionType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, SessionType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, SessionType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, SessionType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, SessionType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class CheckoutSessionStatusTest : TestBase
{
    [Theory]
    [InlineData(CheckoutSessionStatus.Open)]
    [InlineData(CheckoutSessionStatus.Paid)]
    [InlineData(CheckoutSessionStatus.Expired)]
    public void Validation_Works(CheckoutSessionStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CheckoutSessionStatus> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, CheckoutSessionStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<DodoPaymentsInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(CheckoutSessionStatus.Open)]
    [InlineData(CheckoutSessionStatus.Paid)]
    [InlineData(CheckoutSessionStatus.Expired)]
    public void SerializationRoundtrip_Works(CheckoutSessionStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CheckoutSessionStatus> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, CheckoutSessionStatus>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, CheckoutSessionStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, CheckoutSessionStatus>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class CustomerTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Customer
        {
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            Email = "email",
            Name = "name",
            BlockedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            BlocklistEntryID = "blocklist_entry_id",
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PhoneNumber = "phone_number",
            PreferredLocale = Locale.Ar,
        };

        string expectedBusinessID = "business_id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedCustomerID = "customer_id";
        string expectedEmail = "email";
        string expectedName = "name";
        DateTimeOffset expectedBlockedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedBlocklistEntryID = "blocklist_entry_id";
        Dictionary<string, MetadataItem> expectedMetadata = new() { { "foo", "string" } };
        string expectedPhoneNumber = "phone_number";
        ApiEnum<string, Locale> expectedPreferredLocale = Locale.Ar;
        JsonElement expectedPayloadType = JsonSerializer.SerializeToElement("Customer");

        Assert.Equal(expectedBusinessID, model.BusinessID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedCustomerID, model.CustomerID);
        Assert.Equal(expectedEmail, model.Email);
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedBlockedAt, model.BlockedAt);
        Assert.Equal(expectedBlocklistEntryID, model.BlocklistEntryID);
        Assert.NotNull(model.Metadata);
        Assert.Equal(expectedMetadata.Count, model.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(model.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.Metadata[item.Key]);
        }
        Assert.Equal(expectedPhoneNumber, model.PhoneNumber);
        Assert.Equal(expectedPreferredLocale, model.PreferredLocale);
        Assert.True(JsonElement.DeepEquals(expectedPayloadType, model.PayloadType));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Customer
        {
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            Email = "email",
            Name = "name",
            BlockedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            BlocklistEntryID = "blocklist_entry_id",
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PhoneNumber = "phone_number",
            PreferredLocale = Locale.Ar,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Customer>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Customer
        {
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            Email = "email",
            Name = "name",
            BlockedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            BlocklistEntryID = "blocklist_entry_id",
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PhoneNumber = "phone_number",
            PreferredLocale = Locale.Ar,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Customer>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedBusinessID = "business_id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedCustomerID = "customer_id";
        string expectedEmail = "email";
        string expectedName = "name";
        DateTimeOffset expectedBlockedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedBlocklistEntryID = "blocklist_entry_id";
        Dictionary<string, MetadataItem> expectedMetadata = new() { { "foo", "string" } };
        string expectedPhoneNumber = "phone_number";
        ApiEnum<string, Locale> expectedPreferredLocale = Locale.Ar;
        JsonElement expectedPayloadType = JsonSerializer.SerializeToElement("Customer");

        Assert.Equal(expectedBusinessID, deserialized.BusinessID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedCustomerID, deserialized.CustomerID);
        Assert.Equal(expectedEmail, deserialized.Email);
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedBlockedAt, deserialized.BlockedAt);
        Assert.Equal(expectedBlocklistEntryID, deserialized.BlocklistEntryID);
        Assert.NotNull(deserialized.Metadata);
        Assert.Equal(expectedMetadata.Count, deserialized.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(deserialized.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.Metadata[item.Key]);
        }
        Assert.Equal(expectedPhoneNumber, deserialized.PhoneNumber);
        Assert.Equal(expectedPreferredLocale, deserialized.PreferredLocale);
        Assert.True(JsonElement.DeepEquals(expectedPayloadType, deserialized.PayloadType));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Customer
        {
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            Email = "email",
            Name = "name",
            BlockedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            BlocklistEntryID = "blocklist_entry_id",
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PhoneNumber = "phone_number",
            PreferredLocale = Locale.Ar,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Customer
        {
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            Email = "email",
            Name = "name",
            BlockedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            BlocklistEntryID = "blocklist_entry_id",
            PhoneNumber = "phone_number",
        };

        Assert.Null(model.Metadata);
        Assert.False(model.RawData.ContainsKey("metadata"));
        Assert.Null(model.PreferredLocale);
        Assert.False(model.RawData.ContainsKey("preferred_locale"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Customer
        {
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            Email = "email",
            Name = "name",
            BlockedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            BlocklistEntryID = "blocklist_entry_id",
            PhoneNumber = "phone_number",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Customer
        {
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            Email = "email",
            Name = "name",
            BlockedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            BlocklistEntryID = "blocklist_entry_id",
            PhoneNumber = "phone_number",

            // Null should be interpreted as omitted for these properties
            Metadata = null,
            PreferredLocale = null,
        };

        Assert.Null(model.Metadata);
        Assert.False(model.RawData.ContainsKey("metadata"));
        Assert.Null(model.PreferredLocale);
        Assert.False(model.RawData.ContainsKey("preferred_locale"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Customer
        {
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            Email = "email",
            Name = "name",
            BlockedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            BlocklistEntryID = "blocklist_entry_id",
            PhoneNumber = "phone_number",

            // Null should be interpreted as omitted for these properties
            Metadata = null,
            PreferredLocale = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Customer
        {
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            Email = "email",
            Name = "name",
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PreferredLocale = Locale.Ar,
        };

        Assert.Null(model.BlockedAt);
        Assert.False(model.RawData.ContainsKey("blocked_at"));
        Assert.Null(model.BlocklistEntryID);
        Assert.False(model.RawData.ContainsKey("blocklist_entry_id"));
        Assert.Null(model.PhoneNumber);
        Assert.False(model.RawData.ContainsKey("phone_number"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Customer
        {
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            Email = "email",
            Name = "name",
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PreferredLocale = Locale.Ar,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Customer
        {
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            Email = "email",
            Name = "name",
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PreferredLocale = Locale.Ar,

            BlockedAt = null,
            BlocklistEntryID = null,
            PhoneNumber = null,
        };

        Assert.Null(model.BlockedAt);
        Assert.True(model.RawData.ContainsKey("blocked_at"));
        Assert.Null(model.BlocklistEntryID);
        Assert.True(model.RawData.ContainsKey("blocklist_entry_id"));
        Assert.Null(model.PhoneNumber);
        Assert.True(model.RawData.ContainsKey("phone_number"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Customer
        {
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            Email = "email",
            Name = "name",
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PreferredLocale = Locale.Ar,

            BlockedAt = null,
            BlocklistEntryID = null,
            PhoneNumber = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Customer
        {
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            Email = "email",
            Name = "name",
            BlockedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            BlocklistEntryID = "blocklist_entry_id",
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PhoneNumber = "phone_number",
            PreferredLocale = Locale.Ar,
        };

        Customer copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ProductTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Product
        {
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditEntitlements =
            [
                new()
                {
                    ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    AutoTopUp = new()
                    {
                        Enabled = true,
                        Credits = "credits",
                        MaxRefillsPerPeriod = 0,
                        Threshold = "threshold",
                    },
                    CreditEntitlementID = "credit_entitlement_id",
                    CreditEntitlementName = "credit_entitlement_name",
                    CreditEntitlementUnit = "credit_entitlement_unit",
                    CreditsAmount = "credits_amount",
                    ExpiresAtRenewal = true,
                    OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                    OverageEnabled = true,
                    ProrationBehavior = Products::CbbProrationBehavior.Prorate,
                    RolloverEnabled = true,
                    TrialCreditsExpireAfterTrial = true,
                    Currency = Currency.Aed,
                    ExpiresAfterDays = 0,
                    LowBalanceThresholdPercent = 0,
                    MaxRolloverCount = 0,
                    OverageLimit = "overage_limit",
                    PricePerUnit = "price_per_unit",
                    RolloverPercentage = 0,
                    RolloverTimeframeCount = 0,
                    RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                    TrialCredits = "trial_credits",
                },
            ],
            Entitlements =
            [
                new()
                {
                    ID = "id",
                    IntegrationConfig = new IntegrationConfigResponseFeatureFlagConfig()
                    {
                        FeatureID = "feature_id",
                        FeatureType = FeatureType.Boolean,
                    },
                    IntegrationType = EntitlementIntegrationType.Discord,
                    Name = "name",
                    Description = "description",
                },
            ],
            IsRecurring = true,
            LicenseKeyEnabled = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            Price = new Products::OneTimePrice()
            {
                Currency = Currency.Aed,
                PriceValue = 0,
                Discount = 0,
                DiscountBps = 0,
                PayWhatYouWant = true,
                PurchasingPowerParity = true,
                SuggestedPrice = 0,
                TaxInclusive = true,
            },
            ProductID = "product_id",
            TaxCategory = TaxCategory.DigitalProducts,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Addons = ["string"],
            Description = "description",
            DigitalProductDelivery = new()
            {
                Files =
                [
                    new()
                    {
                        DownloadUrl = "download_url",
                        ExpiresIn = 0,
                        FileID = "file_id",
                        Filename = "filename",
                        ContentType = "content_type",
                        FileSize = 0,
                    },
                ],
                ExternalUrl = "external_url",
                Instructions = "instructions",
            },
            Image = "image",
            LicenseKeyActivationMessage = "license_key_activation_message",
            LicenseKeyActivationsLimit = 0,
            LicenseKeyDuration = new() { Count = 0, Interval = Subscriptions::TimeInterval.Day },
            Name = "name",
            PricingMode = PricingMode.ByCurrency,
            ProductCollectionID = "product_collection_id",
            ReceiptNote = "receipt_note",
            IsArchived = true,
        };

        string expectedBrandID = "brand_id";
        string expectedBusinessID = "business_id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        List<Products::CreditEntitlementMappingResponse> expectedCreditEntitlements =
        [
            new()
            {
                ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                AutoTopUp = new()
                {
                    Enabled = true,
                    Credits = "credits",
                    MaxRefillsPerPeriod = 0,
                    Threshold = "threshold",
                },
                CreditEntitlementID = "credit_entitlement_id",
                CreditEntitlementName = "credit_entitlement_name",
                CreditEntitlementUnit = "credit_entitlement_unit",
                CreditsAmount = "credits_amount",
                ExpiresAtRenewal = true,
                OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                OverageEnabled = true,
                ProrationBehavior = Products::CbbProrationBehavior.Prorate,
                RolloverEnabled = true,
                TrialCreditsExpireAfterTrial = true,
                Currency = Currency.Aed,
                ExpiresAfterDays = 0,
                LowBalanceThresholdPercent = 0,
                MaxRolloverCount = 0,
                OverageLimit = "overage_limit",
                PricePerUnit = "price_per_unit",
                RolloverPercentage = 0,
                RolloverTimeframeCount = 0,
                RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                TrialCredits = "trial_credits",
            },
        ];
        List<Products::ProductEntitlementSummary> expectedEntitlements =
        [
            new()
            {
                ID = "id",
                IntegrationConfig = new IntegrationConfigResponseFeatureFlagConfig()
                {
                    FeatureID = "feature_id",
                    FeatureType = FeatureType.Boolean,
                },
                IntegrationType = EntitlementIntegrationType.Discord,
                Name = "name",
                Description = "description",
            },
        ];
        bool expectedIsRecurring = true;
        bool expectedLicenseKeyEnabled = true;
        Dictionary<string, MetadataItem> expectedMetadata = new() { { "foo", "string" } };
        Products::Price expectedPrice = new Products::OneTimePrice()
        {
            Currency = Currency.Aed,
            PriceValue = 0,
            Discount = 0,
            DiscountBps = 0,
            PayWhatYouWant = true,
            PurchasingPowerParity = true,
            SuggestedPrice = 0,
            TaxInclusive = true,
        };
        string expectedProductID = "product_id";
        ApiEnum<string, TaxCategory> expectedTaxCategory = TaxCategory.DigitalProducts;
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        List<string> expectedAddons = ["string"];
        string expectedDescription = "description";
        Products::ProductDigitalProductDelivery expectedDigitalProductDelivery = new()
        {
            Files =
            [
                new()
                {
                    DownloadUrl = "download_url",
                    ExpiresIn = 0,
                    FileID = "file_id",
                    Filename = "filename",
                    ContentType = "content_type",
                    FileSize = 0,
                },
            ],
            ExternalUrl = "external_url",
            Instructions = "instructions",
        };
        string expectedImage = "image";
        string expectedLicenseKeyActivationMessage = "license_key_activation_message";
        int expectedLicenseKeyActivationsLimit = 0;
        Products::LicenseKeyDuration expectedLicenseKeyDuration = new()
        {
            Count = 0,
            Interval = Subscriptions::TimeInterval.Day,
        };
        string expectedName = "name";
        ApiEnum<string, PricingMode> expectedPricingMode = PricingMode.ByCurrency;
        string expectedProductCollectionID = "product_collection_id";
        string expectedReceiptNote = "receipt_note";
        bool expectedIsArchived = true;
        JsonElement expectedPayloadType = JsonSerializer.SerializeToElement("Product");

        Assert.Equal(expectedBrandID, model.BrandID);
        Assert.Equal(expectedBusinessID, model.BusinessID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedCreditEntitlements.Count, model.CreditEntitlements.Count);
        for (int i = 0; i < expectedCreditEntitlements.Count; i++)
        {
            Assert.Equal(expectedCreditEntitlements[i], model.CreditEntitlements[i]);
        }
        Assert.Equal(expectedEntitlements.Count, model.Entitlements.Count);
        for (int i = 0; i < expectedEntitlements.Count; i++)
        {
            Assert.Equal(expectedEntitlements[i], model.Entitlements[i]);
        }
        Assert.Equal(expectedIsRecurring, model.IsRecurring);
        Assert.Equal(expectedLicenseKeyEnabled, model.LicenseKeyEnabled);
        Assert.Equal(expectedMetadata.Count, model.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(model.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.Metadata[item.Key]);
        }
        Assert.Equal(expectedPrice, model.Price);
        Assert.Equal(expectedProductID, model.ProductID);
        Assert.Equal(expectedTaxCategory, model.TaxCategory);
        Assert.Equal(expectedUpdatedAt, model.UpdatedAt);
        Assert.NotNull(model.Addons);
        Assert.Equal(expectedAddons.Count, model.Addons.Count);
        for (int i = 0; i < expectedAddons.Count; i++)
        {
            Assert.Equal(expectedAddons[i], model.Addons[i]);
        }
        Assert.Equal(expectedDescription, model.Description);
        Assert.Equal(expectedDigitalProductDelivery, model.DigitalProductDelivery);
        Assert.Equal(expectedImage, model.Image);
        Assert.Equal(expectedLicenseKeyActivationMessage, model.LicenseKeyActivationMessage);
        Assert.Equal(expectedLicenseKeyActivationsLimit, model.LicenseKeyActivationsLimit);
        Assert.Equal(expectedLicenseKeyDuration, model.LicenseKeyDuration);
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedPricingMode, model.PricingMode);
        Assert.Equal(expectedProductCollectionID, model.ProductCollectionID);
        Assert.Equal(expectedReceiptNote, model.ReceiptNote);
        Assert.Equal(expectedIsArchived, model.IsArchived);
        Assert.True(JsonElement.DeepEquals(expectedPayloadType, model.PayloadType));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Product
        {
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditEntitlements =
            [
                new()
                {
                    ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    AutoTopUp = new()
                    {
                        Enabled = true,
                        Credits = "credits",
                        MaxRefillsPerPeriod = 0,
                        Threshold = "threshold",
                    },
                    CreditEntitlementID = "credit_entitlement_id",
                    CreditEntitlementName = "credit_entitlement_name",
                    CreditEntitlementUnit = "credit_entitlement_unit",
                    CreditsAmount = "credits_amount",
                    ExpiresAtRenewal = true,
                    OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                    OverageEnabled = true,
                    ProrationBehavior = Products::CbbProrationBehavior.Prorate,
                    RolloverEnabled = true,
                    TrialCreditsExpireAfterTrial = true,
                    Currency = Currency.Aed,
                    ExpiresAfterDays = 0,
                    LowBalanceThresholdPercent = 0,
                    MaxRolloverCount = 0,
                    OverageLimit = "overage_limit",
                    PricePerUnit = "price_per_unit",
                    RolloverPercentage = 0,
                    RolloverTimeframeCount = 0,
                    RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                    TrialCredits = "trial_credits",
                },
            ],
            Entitlements =
            [
                new()
                {
                    ID = "id",
                    IntegrationConfig = new IntegrationConfigResponseFeatureFlagConfig()
                    {
                        FeatureID = "feature_id",
                        FeatureType = FeatureType.Boolean,
                    },
                    IntegrationType = EntitlementIntegrationType.Discord,
                    Name = "name",
                    Description = "description",
                },
            ],
            IsRecurring = true,
            LicenseKeyEnabled = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            Price = new Products::OneTimePrice()
            {
                Currency = Currency.Aed,
                PriceValue = 0,
                Discount = 0,
                DiscountBps = 0,
                PayWhatYouWant = true,
                PurchasingPowerParity = true,
                SuggestedPrice = 0,
                TaxInclusive = true,
            },
            ProductID = "product_id",
            TaxCategory = TaxCategory.DigitalProducts,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Addons = ["string"],
            Description = "description",
            DigitalProductDelivery = new()
            {
                Files =
                [
                    new()
                    {
                        DownloadUrl = "download_url",
                        ExpiresIn = 0,
                        FileID = "file_id",
                        Filename = "filename",
                        ContentType = "content_type",
                        FileSize = 0,
                    },
                ],
                ExternalUrl = "external_url",
                Instructions = "instructions",
            },
            Image = "image",
            LicenseKeyActivationMessage = "license_key_activation_message",
            LicenseKeyActivationsLimit = 0,
            LicenseKeyDuration = new() { Count = 0, Interval = Subscriptions::TimeInterval.Day },
            Name = "name",
            PricingMode = PricingMode.ByCurrency,
            ProductCollectionID = "product_collection_id",
            ReceiptNote = "receipt_note",
            IsArchived = true,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Product>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Product
        {
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditEntitlements =
            [
                new()
                {
                    ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    AutoTopUp = new()
                    {
                        Enabled = true,
                        Credits = "credits",
                        MaxRefillsPerPeriod = 0,
                        Threshold = "threshold",
                    },
                    CreditEntitlementID = "credit_entitlement_id",
                    CreditEntitlementName = "credit_entitlement_name",
                    CreditEntitlementUnit = "credit_entitlement_unit",
                    CreditsAmount = "credits_amount",
                    ExpiresAtRenewal = true,
                    OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                    OverageEnabled = true,
                    ProrationBehavior = Products::CbbProrationBehavior.Prorate,
                    RolloverEnabled = true,
                    TrialCreditsExpireAfterTrial = true,
                    Currency = Currency.Aed,
                    ExpiresAfterDays = 0,
                    LowBalanceThresholdPercent = 0,
                    MaxRolloverCount = 0,
                    OverageLimit = "overage_limit",
                    PricePerUnit = "price_per_unit",
                    RolloverPercentage = 0,
                    RolloverTimeframeCount = 0,
                    RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                    TrialCredits = "trial_credits",
                },
            ],
            Entitlements =
            [
                new()
                {
                    ID = "id",
                    IntegrationConfig = new IntegrationConfigResponseFeatureFlagConfig()
                    {
                        FeatureID = "feature_id",
                        FeatureType = FeatureType.Boolean,
                    },
                    IntegrationType = EntitlementIntegrationType.Discord,
                    Name = "name",
                    Description = "description",
                },
            ],
            IsRecurring = true,
            LicenseKeyEnabled = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            Price = new Products::OneTimePrice()
            {
                Currency = Currency.Aed,
                PriceValue = 0,
                Discount = 0,
                DiscountBps = 0,
                PayWhatYouWant = true,
                PurchasingPowerParity = true,
                SuggestedPrice = 0,
                TaxInclusive = true,
            },
            ProductID = "product_id",
            TaxCategory = TaxCategory.DigitalProducts,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Addons = ["string"],
            Description = "description",
            DigitalProductDelivery = new()
            {
                Files =
                [
                    new()
                    {
                        DownloadUrl = "download_url",
                        ExpiresIn = 0,
                        FileID = "file_id",
                        Filename = "filename",
                        ContentType = "content_type",
                        FileSize = 0,
                    },
                ],
                ExternalUrl = "external_url",
                Instructions = "instructions",
            },
            Image = "image",
            LicenseKeyActivationMessage = "license_key_activation_message",
            LicenseKeyActivationsLimit = 0,
            LicenseKeyDuration = new() { Count = 0, Interval = Subscriptions::TimeInterval.Day },
            Name = "name",
            PricingMode = PricingMode.ByCurrency,
            ProductCollectionID = "product_collection_id",
            ReceiptNote = "receipt_note",
            IsArchived = true,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Product>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedBrandID = "brand_id";
        string expectedBusinessID = "business_id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        List<Products::CreditEntitlementMappingResponse> expectedCreditEntitlements =
        [
            new()
            {
                ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                AutoTopUp = new()
                {
                    Enabled = true,
                    Credits = "credits",
                    MaxRefillsPerPeriod = 0,
                    Threshold = "threshold",
                },
                CreditEntitlementID = "credit_entitlement_id",
                CreditEntitlementName = "credit_entitlement_name",
                CreditEntitlementUnit = "credit_entitlement_unit",
                CreditsAmount = "credits_amount",
                ExpiresAtRenewal = true,
                OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                OverageEnabled = true,
                ProrationBehavior = Products::CbbProrationBehavior.Prorate,
                RolloverEnabled = true,
                TrialCreditsExpireAfterTrial = true,
                Currency = Currency.Aed,
                ExpiresAfterDays = 0,
                LowBalanceThresholdPercent = 0,
                MaxRolloverCount = 0,
                OverageLimit = "overage_limit",
                PricePerUnit = "price_per_unit",
                RolloverPercentage = 0,
                RolloverTimeframeCount = 0,
                RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                TrialCredits = "trial_credits",
            },
        ];
        List<Products::ProductEntitlementSummary> expectedEntitlements =
        [
            new()
            {
                ID = "id",
                IntegrationConfig = new IntegrationConfigResponseFeatureFlagConfig()
                {
                    FeatureID = "feature_id",
                    FeatureType = FeatureType.Boolean,
                },
                IntegrationType = EntitlementIntegrationType.Discord,
                Name = "name",
                Description = "description",
            },
        ];
        bool expectedIsRecurring = true;
        bool expectedLicenseKeyEnabled = true;
        Dictionary<string, MetadataItem> expectedMetadata = new() { { "foo", "string" } };
        Products::Price expectedPrice = new Products::OneTimePrice()
        {
            Currency = Currency.Aed,
            PriceValue = 0,
            Discount = 0,
            DiscountBps = 0,
            PayWhatYouWant = true,
            PurchasingPowerParity = true,
            SuggestedPrice = 0,
            TaxInclusive = true,
        };
        string expectedProductID = "product_id";
        ApiEnum<string, TaxCategory> expectedTaxCategory = TaxCategory.DigitalProducts;
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        List<string> expectedAddons = ["string"];
        string expectedDescription = "description";
        Products::ProductDigitalProductDelivery expectedDigitalProductDelivery = new()
        {
            Files =
            [
                new()
                {
                    DownloadUrl = "download_url",
                    ExpiresIn = 0,
                    FileID = "file_id",
                    Filename = "filename",
                    ContentType = "content_type",
                    FileSize = 0,
                },
            ],
            ExternalUrl = "external_url",
            Instructions = "instructions",
        };
        string expectedImage = "image";
        string expectedLicenseKeyActivationMessage = "license_key_activation_message";
        int expectedLicenseKeyActivationsLimit = 0;
        Products::LicenseKeyDuration expectedLicenseKeyDuration = new()
        {
            Count = 0,
            Interval = Subscriptions::TimeInterval.Day,
        };
        string expectedName = "name";
        ApiEnum<string, PricingMode> expectedPricingMode = PricingMode.ByCurrency;
        string expectedProductCollectionID = "product_collection_id";
        string expectedReceiptNote = "receipt_note";
        bool expectedIsArchived = true;
        JsonElement expectedPayloadType = JsonSerializer.SerializeToElement("Product");

        Assert.Equal(expectedBrandID, deserialized.BrandID);
        Assert.Equal(expectedBusinessID, deserialized.BusinessID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedCreditEntitlements.Count, deserialized.CreditEntitlements.Count);
        for (int i = 0; i < expectedCreditEntitlements.Count; i++)
        {
            Assert.Equal(expectedCreditEntitlements[i], deserialized.CreditEntitlements[i]);
        }
        Assert.Equal(expectedEntitlements.Count, deserialized.Entitlements.Count);
        for (int i = 0; i < expectedEntitlements.Count; i++)
        {
            Assert.Equal(expectedEntitlements[i], deserialized.Entitlements[i]);
        }
        Assert.Equal(expectedIsRecurring, deserialized.IsRecurring);
        Assert.Equal(expectedLicenseKeyEnabled, deserialized.LicenseKeyEnabled);
        Assert.Equal(expectedMetadata.Count, deserialized.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(deserialized.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.Metadata[item.Key]);
        }
        Assert.Equal(expectedPrice, deserialized.Price);
        Assert.Equal(expectedProductID, deserialized.ProductID);
        Assert.Equal(expectedTaxCategory, deserialized.TaxCategory);
        Assert.Equal(expectedUpdatedAt, deserialized.UpdatedAt);
        Assert.NotNull(deserialized.Addons);
        Assert.Equal(expectedAddons.Count, deserialized.Addons.Count);
        for (int i = 0; i < expectedAddons.Count; i++)
        {
            Assert.Equal(expectedAddons[i], deserialized.Addons[i]);
        }
        Assert.Equal(expectedDescription, deserialized.Description);
        Assert.Equal(expectedDigitalProductDelivery, deserialized.DigitalProductDelivery);
        Assert.Equal(expectedImage, deserialized.Image);
        Assert.Equal(expectedLicenseKeyActivationMessage, deserialized.LicenseKeyActivationMessage);
        Assert.Equal(expectedLicenseKeyActivationsLimit, deserialized.LicenseKeyActivationsLimit);
        Assert.Equal(expectedLicenseKeyDuration, deserialized.LicenseKeyDuration);
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedPricingMode, deserialized.PricingMode);
        Assert.Equal(expectedProductCollectionID, deserialized.ProductCollectionID);
        Assert.Equal(expectedReceiptNote, deserialized.ReceiptNote);
        Assert.Equal(expectedIsArchived, deserialized.IsArchived);
        Assert.True(JsonElement.DeepEquals(expectedPayloadType, deserialized.PayloadType));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Product
        {
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditEntitlements =
            [
                new()
                {
                    ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    AutoTopUp = new()
                    {
                        Enabled = true,
                        Credits = "credits",
                        MaxRefillsPerPeriod = 0,
                        Threshold = "threshold",
                    },
                    CreditEntitlementID = "credit_entitlement_id",
                    CreditEntitlementName = "credit_entitlement_name",
                    CreditEntitlementUnit = "credit_entitlement_unit",
                    CreditsAmount = "credits_amount",
                    ExpiresAtRenewal = true,
                    OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                    OverageEnabled = true,
                    ProrationBehavior = Products::CbbProrationBehavior.Prorate,
                    RolloverEnabled = true,
                    TrialCreditsExpireAfterTrial = true,
                    Currency = Currency.Aed,
                    ExpiresAfterDays = 0,
                    LowBalanceThresholdPercent = 0,
                    MaxRolloverCount = 0,
                    OverageLimit = "overage_limit",
                    PricePerUnit = "price_per_unit",
                    RolloverPercentage = 0,
                    RolloverTimeframeCount = 0,
                    RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                    TrialCredits = "trial_credits",
                },
            ],
            Entitlements =
            [
                new()
                {
                    ID = "id",
                    IntegrationConfig = new IntegrationConfigResponseFeatureFlagConfig()
                    {
                        FeatureID = "feature_id",
                        FeatureType = FeatureType.Boolean,
                    },
                    IntegrationType = EntitlementIntegrationType.Discord,
                    Name = "name",
                    Description = "description",
                },
            ],
            IsRecurring = true,
            LicenseKeyEnabled = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            Price = new Products::OneTimePrice()
            {
                Currency = Currency.Aed,
                PriceValue = 0,
                Discount = 0,
                DiscountBps = 0,
                PayWhatYouWant = true,
                PurchasingPowerParity = true,
                SuggestedPrice = 0,
                TaxInclusive = true,
            },
            ProductID = "product_id",
            TaxCategory = TaxCategory.DigitalProducts,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Addons = ["string"],
            Description = "description",
            DigitalProductDelivery = new()
            {
                Files =
                [
                    new()
                    {
                        DownloadUrl = "download_url",
                        ExpiresIn = 0,
                        FileID = "file_id",
                        Filename = "filename",
                        ContentType = "content_type",
                        FileSize = 0,
                    },
                ],
                ExternalUrl = "external_url",
                Instructions = "instructions",
            },
            Image = "image",
            LicenseKeyActivationMessage = "license_key_activation_message",
            LicenseKeyActivationsLimit = 0,
            LicenseKeyDuration = new() { Count = 0, Interval = Subscriptions::TimeInterval.Day },
            Name = "name",
            PricingMode = PricingMode.ByCurrency,
            ProductCollectionID = "product_collection_id",
            ReceiptNote = "receipt_note",
            IsArchived = true,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Product
        {
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditEntitlements =
            [
                new()
                {
                    ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    AutoTopUp = new()
                    {
                        Enabled = true,
                        Credits = "credits",
                        MaxRefillsPerPeriod = 0,
                        Threshold = "threshold",
                    },
                    CreditEntitlementID = "credit_entitlement_id",
                    CreditEntitlementName = "credit_entitlement_name",
                    CreditEntitlementUnit = "credit_entitlement_unit",
                    CreditsAmount = "credits_amount",
                    ExpiresAtRenewal = true,
                    OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                    OverageEnabled = true,
                    ProrationBehavior = Products::CbbProrationBehavior.Prorate,
                    RolloverEnabled = true,
                    TrialCreditsExpireAfterTrial = true,
                    Currency = Currency.Aed,
                    ExpiresAfterDays = 0,
                    LowBalanceThresholdPercent = 0,
                    MaxRolloverCount = 0,
                    OverageLimit = "overage_limit",
                    PricePerUnit = "price_per_unit",
                    RolloverPercentage = 0,
                    RolloverTimeframeCount = 0,
                    RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                    TrialCredits = "trial_credits",
                },
            ],
            Entitlements =
            [
                new()
                {
                    ID = "id",
                    IntegrationConfig = new IntegrationConfigResponseFeatureFlagConfig()
                    {
                        FeatureID = "feature_id",
                        FeatureType = FeatureType.Boolean,
                    },
                    IntegrationType = EntitlementIntegrationType.Discord,
                    Name = "name",
                    Description = "description",
                },
            ],
            IsRecurring = true,
            LicenseKeyEnabled = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            Price = new Products::OneTimePrice()
            {
                Currency = Currency.Aed,
                PriceValue = 0,
                Discount = 0,
                DiscountBps = 0,
                PayWhatYouWant = true,
                PurchasingPowerParity = true,
                SuggestedPrice = 0,
                TaxInclusive = true,
            },
            ProductID = "product_id",
            TaxCategory = TaxCategory.DigitalProducts,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Addons = ["string"],
            Description = "description",
            Image = "image",
            LicenseKeyActivationMessage = "license_key_activation_message",
            LicenseKeyActivationsLimit = 0,
            Name = "name",
            ProductCollectionID = "product_collection_id",
            ReceiptNote = "receipt_note",
            IsArchived = true,
        };

        Assert.Null(model.DigitalProductDelivery);
        Assert.False(model.RawData.ContainsKey("digital_product_delivery"));
        Assert.Null(model.LicenseKeyDuration);
        Assert.False(model.RawData.ContainsKey("license_key_duration"));
        Assert.Null(model.PricingMode);
        Assert.False(model.RawData.ContainsKey("pricing_mode"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Product
        {
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditEntitlements =
            [
                new()
                {
                    ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    AutoTopUp = new()
                    {
                        Enabled = true,
                        Credits = "credits",
                        MaxRefillsPerPeriod = 0,
                        Threshold = "threshold",
                    },
                    CreditEntitlementID = "credit_entitlement_id",
                    CreditEntitlementName = "credit_entitlement_name",
                    CreditEntitlementUnit = "credit_entitlement_unit",
                    CreditsAmount = "credits_amount",
                    ExpiresAtRenewal = true,
                    OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                    OverageEnabled = true,
                    ProrationBehavior = Products::CbbProrationBehavior.Prorate,
                    RolloverEnabled = true,
                    TrialCreditsExpireAfterTrial = true,
                    Currency = Currency.Aed,
                    ExpiresAfterDays = 0,
                    LowBalanceThresholdPercent = 0,
                    MaxRolloverCount = 0,
                    OverageLimit = "overage_limit",
                    PricePerUnit = "price_per_unit",
                    RolloverPercentage = 0,
                    RolloverTimeframeCount = 0,
                    RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                    TrialCredits = "trial_credits",
                },
            ],
            Entitlements =
            [
                new()
                {
                    ID = "id",
                    IntegrationConfig = new IntegrationConfigResponseFeatureFlagConfig()
                    {
                        FeatureID = "feature_id",
                        FeatureType = FeatureType.Boolean,
                    },
                    IntegrationType = EntitlementIntegrationType.Discord,
                    Name = "name",
                    Description = "description",
                },
            ],
            IsRecurring = true,
            LicenseKeyEnabled = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            Price = new Products::OneTimePrice()
            {
                Currency = Currency.Aed,
                PriceValue = 0,
                Discount = 0,
                DiscountBps = 0,
                PayWhatYouWant = true,
                PurchasingPowerParity = true,
                SuggestedPrice = 0,
                TaxInclusive = true,
            },
            ProductID = "product_id",
            TaxCategory = TaxCategory.DigitalProducts,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Addons = ["string"],
            Description = "description",
            Image = "image",
            LicenseKeyActivationMessage = "license_key_activation_message",
            LicenseKeyActivationsLimit = 0,
            Name = "name",
            ProductCollectionID = "product_collection_id",
            ReceiptNote = "receipt_note",
            IsArchived = true,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Product
        {
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditEntitlements =
            [
                new()
                {
                    ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    AutoTopUp = new()
                    {
                        Enabled = true,
                        Credits = "credits",
                        MaxRefillsPerPeriod = 0,
                        Threshold = "threshold",
                    },
                    CreditEntitlementID = "credit_entitlement_id",
                    CreditEntitlementName = "credit_entitlement_name",
                    CreditEntitlementUnit = "credit_entitlement_unit",
                    CreditsAmount = "credits_amount",
                    ExpiresAtRenewal = true,
                    OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                    OverageEnabled = true,
                    ProrationBehavior = Products::CbbProrationBehavior.Prorate,
                    RolloverEnabled = true,
                    TrialCreditsExpireAfterTrial = true,
                    Currency = Currency.Aed,
                    ExpiresAfterDays = 0,
                    LowBalanceThresholdPercent = 0,
                    MaxRolloverCount = 0,
                    OverageLimit = "overage_limit",
                    PricePerUnit = "price_per_unit",
                    RolloverPercentage = 0,
                    RolloverTimeframeCount = 0,
                    RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                    TrialCredits = "trial_credits",
                },
            ],
            Entitlements =
            [
                new()
                {
                    ID = "id",
                    IntegrationConfig = new IntegrationConfigResponseFeatureFlagConfig()
                    {
                        FeatureID = "feature_id",
                        FeatureType = FeatureType.Boolean,
                    },
                    IntegrationType = EntitlementIntegrationType.Discord,
                    Name = "name",
                    Description = "description",
                },
            ],
            IsRecurring = true,
            LicenseKeyEnabled = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            Price = new Products::OneTimePrice()
            {
                Currency = Currency.Aed,
                PriceValue = 0,
                Discount = 0,
                DiscountBps = 0,
                PayWhatYouWant = true,
                PurchasingPowerParity = true,
                SuggestedPrice = 0,
                TaxInclusive = true,
            },
            ProductID = "product_id",
            TaxCategory = TaxCategory.DigitalProducts,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Addons = ["string"],
            Description = "description",
            Image = "image",
            LicenseKeyActivationMessage = "license_key_activation_message",
            LicenseKeyActivationsLimit = 0,
            Name = "name",
            ProductCollectionID = "product_collection_id",
            ReceiptNote = "receipt_note",
            IsArchived = true,

            // Null should be interpreted as omitted for these properties
            DigitalProductDelivery = null,
            LicenseKeyDuration = null,
            PricingMode = null,
        };

        Assert.Null(model.DigitalProductDelivery);
        Assert.False(model.RawData.ContainsKey("digital_product_delivery"));
        Assert.Null(model.LicenseKeyDuration);
        Assert.False(model.RawData.ContainsKey("license_key_duration"));
        Assert.Null(model.PricingMode);
        Assert.False(model.RawData.ContainsKey("pricing_mode"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Product
        {
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditEntitlements =
            [
                new()
                {
                    ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    AutoTopUp = new()
                    {
                        Enabled = true,
                        Credits = "credits",
                        MaxRefillsPerPeriod = 0,
                        Threshold = "threshold",
                    },
                    CreditEntitlementID = "credit_entitlement_id",
                    CreditEntitlementName = "credit_entitlement_name",
                    CreditEntitlementUnit = "credit_entitlement_unit",
                    CreditsAmount = "credits_amount",
                    ExpiresAtRenewal = true,
                    OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                    OverageEnabled = true,
                    ProrationBehavior = Products::CbbProrationBehavior.Prorate,
                    RolloverEnabled = true,
                    TrialCreditsExpireAfterTrial = true,
                    Currency = Currency.Aed,
                    ExpiresAfterDays = 0,
                    LowBalanceThresholdPercent = 0,
                    MaxRolloverCount = 0,
                    OverageLimit = "overage_limit",
                    PricePerUnit = "price_per_unit",
                    RolloverPercentage = 0,
                    RolloverTimeframeCount = 0,
                    RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                    TrialCredits = "trial_credits",
                },
            ],
            Entitlements =
            [
                new()
                {
                    ID = "id",
                    IntegrationConfig = new IntegrationConfigResponseFeatureFlagConfig()
                    {
                        FeatureID = "feature_id",
                        FeatureType = FeatureType.Boolean,
                    },
                    IntegrationType = EntitlementIntegrationType.Discord,
                    Name = "name",
                    Description = "description",
                },
            ],
            IsRecurring = true,
            LicenseKeyEnabled = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            Price = new Products::OneTimePrice()
            {
                Currency = Currency.Aed,
                PriceValue = 0,
                Discount = 0,
                DiscountBps = 0,
                PayWhatYouWant = true,
                PurchasingPowerParity = true,
                SuggestedPrice = 0,
                TaxInclusive = true,
            },
            ProductID = "product_id",
            TaxCategory = TaxCategory.DigitalProducts,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Addons = ["string"],
            Description = "description",
            Image = "image",
            LicenseKeyActivationMessage = "license_key_activation_message",
            LicenseKeyActivationsLimit = 0,
            Name = "name",
            ProductCollectionID = "product_collection_id",
            ReceiptNote = "receipt_note",
            IsArchived = true,

            // Null should be interpreted as omitted for these properties
            DigitalProductDelivery = null,
            LicenseKeyDuration = null,
            PricingMode = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Product
        {
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditEntitlements =
            [
                new()
                {
                    ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    AutoTopUp = new()
                    {
                        Enabled = true,
                        Credits = "credits",
                        MaxRefillsPerPeriod = 0,
                        Threshold = "threshold",
                    },
                    CreditEntitlementID = "credit_entitlement_id",
                    CreditEntitlementName = "credit_entitlement_name",
                    CreditEntitlementUnit = "credit_entitlement_unit",
                    CreditsAmount = "credits_amount",
                    ExpiresAtRenewal = true,
                    OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                    OverageEnabled = true,
                    ProrationBehavior = Products::CbbProrationBehavior.Prorate,
                    RolloverEnabled = true,
                    TrialCreditsExpireAfterTrial = true,
                    Currency = Currency.Aed,
                    ExpiresAfterDays = 0,
                    LowBalanceThresholdPercent = 0,
                    MaxRolloverCount = 0,
                    OverageLimit = "overage_limit",
                    PricePerUnit = "price_per_unit",
                    RolloverPercentage = 0,
                    RolloverTimeframeCount = 0,
                    RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                    TrialCredits = "trial_credits",
                },
            ],
            Entitlements =
            [
                new()
                {
                    ID = "id",
                    IntegrationConfig = new IntegrationConfigResponseFeatureFlagConfig()
                    {
                        FeatureID = "feature_id",
                        FeatureType = FeatureType.Boolean,
                    },
                    IntegrationType = EntitlementIntegrationType.Discord,
                    Name = "name",
                    Description = "description",
                },
            ],
            IsRecurring = true,
            LicenseKeyEnabled = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            Price = new Products::OneTimePrice()
            {
                Currency = Currency.Aed,
                PriceValue = 0,
                Discount = 0,
                DiscountBps = 0,
                PayWhatYouWant = true,
                PurchasingPowerParity = true,
                SuggestedPrice = 0,
                TaxInclusive = true,
            },
            ProductID = "product_id",
            TaxCategory = TaxCategory.DigitalProducts,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DigitalProductDelivery = new()
            {
                Files =
                [
                    new()
                    {
                        DownloadUrl = "download_url",
                        ExpiresIn = 0,
                        FileID = "file_id",
                        Filename = "filename",
                        ContentType = "content_type",
                        FileSize = 0,
                    },
                ],
                ExternalUrl = "external_url",
                Instructions = "instructions",
            },
            LicenseKeyDuration = new() { Count = 0, Interval = Subscriptions::TimeInterval.Day },
            PricingMode = PricingMode.ByCurrency,
            IsArchived = true,
        };

        Assert.Null(model.Addons);
        Assert.False(model.RawData.ContainsKey("addons"));
        Assert.Null(model.Description);
        Assert.False(model.RawData.ContainsKey("description"));
        Assert.Null(model.Image);
        Assert.False(model.RawData.ContainsKey("image"));
        Assert.Null(model.LicenseKeyActivationMessage);
        Assert.False(model.RawData.ContainsKey("license_key_activation_message"));
        Assert.Null(model.LicenseKeyActivationsLimit);
        Assert.False(model.RawData.ContainsKey("license_key_activations_limit"));
        Assert.Null(model.Name);
        Assert.False(model.RawData.ContainsKey("name"));
        Assert.Null(model.ProductCollectionID);
        Assert.False(model.RawData.ContainsKey("product_collection_id"));
        Assert.Null(model.ReceiptNote);
        Assert.False(model.RawData.ContainsKey("receipt_note"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Product
        {
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditEntitlements =
            [
                new()
                {
                    ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    AutoTopUp = new()
                    {
                        Enabled = true,
                        Credits = "credits",
                        MaxRefillsPerPeriod = 0,
                        Threshold = "threshold",
                    },
                    CreditEntitlementID = "credit_entitlement_id",
                    CreditEntitlementName = "credit_entitlement_name",
                    CreditEntitlementUnit = "credit_entitlement_unit",
                    CreditsAmount = "credits_amount",
                    ExpiresAtRenewal = true,
                    OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                    OverageEnabled = true,
                    ProrationBehavior = Products::CbbProrationBehavior.Prorate,
                    RolloverEnabled = true,
                    TrialCreditsExpireAfterTrial = true,
                    Currency = Currency.Aed,
                    ExpiresAfterDays = 0,
                    LowBalanceThresholdPercent = 0,
                    MaxRolloverCount = 0,
                    OverageLimit = "overage_limit",
                    PricePerUnit = "price_per_unit",
                    RolloverPercentage = 0,
                    RolloverTimeframeCount = 0,
                    RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                    TrialCredits = "trial_credits",
                },
            ],
            Entitlements =
            [
                new()
                {
                    ID = "id",
                    IntegrationConfig = new IntegrationConfigResponseFeatureFlagConfig()
                    {
                        FeatureID = "feature_id",
                        FeatureType = FeatureType.Boolean,
                    },
                    IntegrationType = EntitlementIntegrationType.Discord,
                    Name = "name",
                    Description = "description",
                },
            ],
            IsRecurring = true,
            LicenseKeyEnabled = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            Price = new Products::OneTimePrice()
            {
                Currency = Currency.Aed,
                PriceValue = 0,
                Discount = 0,
                DiscountBps = 0,
                PayWhatYouWant = true,
                PurchasingPowerParity = true,
                SuggestedPrice = 0,
                TaxInclusive = true,
            },
            ProductID = "product_id",
            TaxCategory = TaxCategory.DigitalProducts,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DigitalProductDelivery = new()
            {
                Files =
                [
                    new()
                    {
                        DownloadUrl = "download_url",
                        ExpiresIn = 0,
                        FileID = "file_id",
                        Filename = "filename",
                        ContentType = "content_type",
                        FileSize = 0,
                    },
                ],
                ExternalUrl = "external_url",
                Instructions = "instructions",
            },
            LicenseKeyDuration = new() { Count = 0, Interval = Subscriptions::TimeInterval.Day },
            PricingMode = PricingMode.ByCurrency,
            IsArchived = true,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Product
        {
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditEntitlements =
            [
                new()
                {
                    ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    AutoTopUp = new()
                    {
                        Enabled = true,
                        Credits = "credits",
                        MaxRefillsPerPeriod = 0,
                        Threshold = "threshold",
                    },
                    CreditEntitlementID = "credit_entitlement_id",
                    CreditEntitlementName = "credit_entitlement_name",
                    CreditEntitlementUnit = "credit_entitlement_unit",
                    CreditsAmount = "credits_amount",
                    ExpiresAtRenewal = true,
                    OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                    OverageEnabled = true,
                    ProrationBehavior = Products::CbbProrationBehavior.Prorate,
                    RolloverEnabled = true,
                    TrialCreditsExpireAfterTrial = true,
                    Currency = Currency.Aed,
                    ExpiresAfterDays = 0,
                    LowBalanceThresholdPercent = 0,
                    MaxRolloverCount = 0,
                    OverageLimit = "overage_limit",
                    PricePerUnit = "price_per_unit",
                    RolloverPercentage = 0,
                    RolloverTimeframeCount = 0,
                    RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                    TrialCredits = "trial_credits",
                },
            ],
            Entitlements =
            [
                new()
                {
                    ID = "id",
                    IntegrationConfig = new IntegrationConfigResponseFeatureFlagConfig()
                    {
                        FeatureID = "feature_id",
                        FeatureType = FeatureType.Boolean,
                    },
                    IntegrationType = EntitlementIntegrationType.Discord,
                    Name = "name",
                    Description = "description",
                },
            ],
            IsRecurring = true,
            LicenseKeyEnabled = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            Price = new Products::OneTimePrice()
            {
                Currency = Currency.Aed,
                PriceValue = 0,
                Discount = 0,
                DiscountBps = 0,
                PayWhatYouWant = true,
                PurchasingPowerParity = true,
                SuggestedPrice = 0,
                TaxInclusive = true,
            },
            ProductID = "product_id",
            TaxCategory = TaxCategory.DigitalProducts,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DigitalProductDelivery = new()
            {
                Files =
                [
                    new()
                    {
                        DownloadUrl = "download_url",
                        ExpiresIn = 0,
                        FileID = "file_id",
                        Filename = "filename",
                        ContentType = "content_type",
                        FileSize = 0,
                    },
                ],
                ExternalUrl = "external_url",
                Instructions = "instructions",
            },
            LicenseKeyDuration = new() { Count = 0, Interval = Subscriptions::TimeInterval.Day },
            PricingMode = PricingMode.ByCurrency,
            IsArchived = true,

            Addons = null,
            Description = null,
            Image = null,
            LicenseKeyActivationMessage = null,
            LicenseKeyActivationsLimit = null,
            Name = null,
            ProductCollectionID = null,
            ReceiptNote = null,
        };

        Assert.Null(model.Addons);
        Assert.True(model.RawData.ContainsKey("addons"));
        Assert.Null(model.Description);
        Assert.True(model.RawData.ContainsKey("description"));
        Assert.Null(model.Image);
        Assert.True(model.RawData.ContainsKey("image"));
        Assert.Null(model.LicenseKeyActivationMessage);
        Assert.True(model.RawData.ContainsKey("license_key_activation_message"));
        Assert.Null(model.LicenseKeyActivationsLimit);
        Assert.True(model.RawData.ContainsKey("license_key_activations_limit"));
        Assert.Null(model.Name);
        Assert.True(model.RawData.ContainsKey("name"));
        Assert.Null(model.ProductCollectionID);
        Assert.True(model.RawData.ContainsKey("product_collection_id"));
        Assert.Null(model.ReceiptNote);
        Assert.True(model.RawData.ContainsKey("receipt_note"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Product
        {
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditEntitlements =
            [
                new()
                {
                    ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    AutoTopUp = new()
                    {
                        Enabled = true,
                        Credits = "credits",
                        MaxRefillsPerPeriod = 0,
                        Threshold = "threshold",
                    },
                    CreditEntitlementID = "credit_entitlement_id",
                    CreditEntitlementName = "credit_entitlement_name",
                    CreditEntitlementUnit = "credit_entitlement_unit",
                    CreditsAmount = "credits_amount",
                    ExpiresAtRenewal = true,
                    OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                    OverageEnabled = true,
                    ProrationBehavior = Products::CbbProrationBehavior.Prorate,
                    RolloverEnabled = true,
                    TrialCreditsExpireAfterTrial = true,
                    Currency = Currency.Aed,
                    ExpiresAfterDays = 0,
                    LowBalanceThresholdPercent = 0,
                    MaxRolloverCount = 0,
                    OverageLimit = "overage_limit",
                    PricePerUnit = "price_per_unit",
                    RolloverPercentage = 0,
                    RolloverTimeframeCount = 0,
                    RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                    TrialCredits = "trial_credits",
                },
            ],
            Entitlements =
            [
                new()
                {
                    ID = "id",
                    IntegrationConfig = new IntegrationConfigResponseFeatureFlagConfig()
                    {
                        FeatureID = "feature_id",
                        FeatureType = FeatureType.Boolean,
                    },
                    IntegrationType = EntitlementIntegrationType.Discord,
                    Name = "name",
                    Description = "description",
                },
            ],
            IsRecurring = true,
            LicenseKeyEnabled = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            Price = new Products::OneTimePrice()
            {
                Currency = Currency.Aed,
                PriceValue = 0,
                Discount = 0,
                DiscountBps = 0,
                PayWhatYouWant = true,
                PurchasingPowerParity = true,
                SuggestedPrice = 0,
                TaxInclusive = true,
            },
            ProductID = "product_id",
            TaxCategory = TaxCategory.DigitalProducts,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DigitalProductDelivery = new()
            {
                Files =
                [
                    new()
                    {
                        DownloadUrl = "download_url",
                        ExpiresIn = 0,
                        FileID = "file_id",
                        Filename = "filename",
                        ContentType = "content_type",
                        FileSize = 0,
                    },
                ],
                ExternalUrl = "external_url",
                Instructions = "instructions",
            },
            LicenseKeyDuration = new() { Count = 0, Interval = Subscriptions::TimeInterval.Day },
            PricingMode = PricingMode.ByCurrency,
            IsArchived = true,

            Addons = null,
            Description = null,
            Image = null,
            LicenseKeyActivationMessage = null,
            LicenseKeyActivationsLimit = null,
            Name = null,
            ProductCollectionID = null,
            ReceiptNote = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Product
        {
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreditEntitlements =
            [
                new()
                {
                    ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                    AutoTopUp = new()
                    {
                        Enabled = true,
                        Credits = "credits",
                        MaxRefillsPerPeriod = 0,
                        Threshold = "threshold",
                    },
                    CreditEntitlementID = "credit_entitlement_id",
                    CreditEntitlementName = "credit_entitlement_name",
                    CreditEntitlementUnit = "credit_entitlement_unit",
                    CreditsAmount = "credits_amount",
                    ExpiresAtRenewal = true,
                    OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                    OverageEnabled = true,
                    ProrationBehavior = Products::CbbProrationBehavior.Prorate,
                    RolloverEnabled = true,
                    TrialCreditsExpireAfterTrial = true,
                    Currency = Currency.Aed,
                    ExpiresAfterDays = 0,
                    LowBalanceThresholdPercent = 0,
                    MaxRolloverCount = 0,
                    OverageLimit = "overage_limit",
                    PricePerUnit = "price_per_unit",
                    RolloverPercentage = 0,
                    RolloverTimeframeCount = 0,
                    RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                    TrialCredits = "trial_credits",
                },
            ],
            Entitlements =
            [
                new()
                {
                    ID = "id",
                    IntegrationConfig = new IntegrationConfigResponseFeatureFlagConfig()
                    {
                        FeatureID = "feature_id",
                        FeatureType = FeatureType.Boolean,
                    },
                    IntegrationType = EntitlementIntegrationType.Discord,
                    Name = "name",
                    Description = "description",
                },
            ],
            IsRecurring = true,
            LicenseKeyEnabled = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            Price = new Products::OneTimePrice()
            {
                Currency = Currency.Aed,
                PriceValue = 0,
                Discount = 0,
                DiscountBps = 0,
                PayWhatYouWant = true,
                PurchasingPowerParity = true,
                SuggestedPrice = 0,
                TaxInclusive = true,
            },
            ProductID = "product_id",
            TaxCategory = TaxCategory.DigitalProducts,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Addons = ["string"],
            Description = "description",
            DigitalProductDelivery = new()
            {
                Files =
                [
                    new()
                    {
                        DownloadUrl = "download_url",
                        ExpiresIn = 0,
                        FileID = "file_id",
                        Filename = "filename",
                        ContentType = "content_type",
                        FileSize = 0,
                    },
                ],
                ExternalUrl = "external_url",
                Instructions = "instructions",
            },
            Image = "image",
            LicenseKeyActivationMessage = "license_key_activation_message",
            LicenseKeyActivationsLimit = 0,
            LicenseKeyDuration = new() { Count = 0, Interval = Subscriptions::TimeInterval.Day },
            Name = "name",
            PricingMode = PricingMode.ByCurrency,
            ProductCollectionID = "product_collection_id",
            ReceiptNote = "receipt_note",
            IsArchived = true,
        };

        Product copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ProductIntersectionMember1Test : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new ProductIntersectionMember1 { IsArchived = true };

        bool expectedIsArchived = true;
        JsonElement expectedPayloadType = JsonSerializer.SerializeToElement("Product");

        Assert.Equal(expectedIsArchived, model.IsArchived);
        Assert.True(JsonElement.DeepEquals(expectedPayloadType, model.PayloadType));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new ProductIntersectionMember1 { IsArchived = true };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ProductIntersectionMember1>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new ProductIntersectionMember1 { IsArchived = true };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ProductIntersectionMember1>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        bool expectedIsArchived = true;
        JsonElement expectedPayloadType = JsonSerializer.SerializeToElement("Product");

        Assert.Equal(expectedIsArchived, deserialized.IsArchived);
        Assert.True(JsonElement.DeepEquals(expectedPayloadType, deserialized.PayloadType));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new ProductIntersectionMember1 { IsArchived = true };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new ProductIntersectionMember1 { IsArchived = true };

        ProductIntersectionMember1 copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class DiscountTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Discount
        {
            Amount = 0,
            BusinessID = "business_id",
            Code = "code",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerEligibility = Discounts::DiscountCustomerEligibility.Any,
            DiscountID = "discount_id",
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PreserveOnPlanChange = true,
            RestrictedTo = ["string"],
            TimesUsed = 0,
            Type = Discounts::DiscountType.Flat,
            CurrencyOptions =
            [
                new()
                {
                    Currency = Currency.Aed,
                    IsDefault = true,
                    MinimumSubtotal = 0,
                    MaxAmountPossible = 0,
                },
            ],
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Name = "name",
            PerCustomerUsageLimit = 0,
            StartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SubscriptionCycles = 0,
            TimesReserved = 0,
            UsageLimit = 0,
            DeletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        int expectedAmount = 0;
        string expectedBusinessID = "business_id";
        string expectedCode = "code";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, Discounts::DiscountCustomerEligibility> expectedCustomerEligibility =
            Discounts::DiscountCustomerEligibility.Any;
        string expectedDiscountID = "discount_id";
        Dictionary<string, MetadataItem> expectedMetadata = new() { { "foo", "string" } };
        bool expectedPreserveOnPlanChange = true;
        List<string> expectedRestrictedTo = ["string"];
        int expectedTimesUsed = 0;
        ApiEnum<string, Discounts::DiscountType> expectedType = Discounts::DiscountType.Flat;
        List<Discounts::DiscountCurrencyOption> expectedCurrencyOptions =
        [
            new()
            {
                Currency = Currency.Aed,
                IsDefault = true,
                MinimumSubtotal = 0,
                MaxAmountPossible = 0,
            },
        ];
        DateTimeOffset expectedExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedName = "name";
        int expectedPerCustomerUsageLimit = 0;
        DateTimeOffset expectedStartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        int expectedSubscriptionCycles = 0;
        int expectedTimesReserved = 0;
        int expectedUsageLimit = 0;
        JsonElement expectedPayloadType = JsonSerializer.SerializeToElement("Discount");
        DateTimeOffset expectedDeletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");

        Assert.Equal(expectedAmount, model.Amount);
        Assert.Equal(expectedBusinessID, model.BusinessID);
        Assert.Equal(expectedCode, model.Code);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedCustomerEligibility, model.CustomerEligibility);
        Assert.Equal(expectedDiscountID, model.DiscountID);
        Assert.Equal(expectedMetadata.Count, model.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(model.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.Metadata[item.Key]);
        }
        Assert.Equal(expectedPreserveOnPlanChange, model.PreserveOnPlanChange);
        Assert.Equal(expectedRestrictedTo.Count, model.RestrictedTo.Count);
        for (int i = 0; i < expectedRestrictedTo.Count; i++)
        {
            Assert.Equal(expectedRestrictedTo[i], model.RestrictedTo[i]);
        }
        Assert.Equal(expectedTimesUsed, model.TimesUsed);
        Assert.Equal(expectedType, model.Type);
        Assert.NotNull(model.CurrencyOptions);
        Assert.Equal(expectedCurrencyOptions.Count, model.CurrencyOptions.Count);
        for (int i = 0; i < expectedCurrencyOptions.Count; i++)
        {
            Assert.Equal(expectedCurrencyOptions[i], model.CurrencyOptions[i]);
        }
        Assert.Equal(expectedExpiresAt, model.ExpiresAt);
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedPerCustomerUsageLimit, model.PerCustomerUsageLimit);
        Assert.Equal(expectedStartsAt, model.StartsAt);
        Assert.Equal(expectedSubscriptionCycles, model.SubscriptionCycles);
        Assert.Equal(expectedTimesReserved, model.TimesReserved);
        Assert.Equal(expectedUsageLimit, model.UsageLimit);
        Assert.True(JsonElement.DeepEquals(expectedPayloadType, model.PayloadType));
        Assert.Equal(expectedDeletedAt, model.DeletedAt);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Discount
        {
            Amount = 0,
            BusinessID = "business_id",
            Code = "code",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerEligibility = Discounts::DiscountCustomerEligibility.Any,
            DiscountID = "discount_id",
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PreserveOnPlanChange = true,
            RestrictedTo = ["string"],
            TimesUsed = 0,
            Type = Discounts::DiscountType.Flat,
            CurrencyOptions =
            [
                new()
                {
                    Currency = Currency.Aed,
                    IsDefault = true,
                    MinimumSubtotal = 0,
                    MaxAmountPossible = 0,
                },
            ],
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Name = "name",
            PerCustomerUsageLimit = 0,
            StartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SubscriptionCycles = 0,
            TimesReserved = 0,
            UsageLimit = 0,
            DeletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Discount>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Discount
        {
            Amount = 0,
            BusinessID = "business_id",
            Code = "code",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerEligibility = Discounts::DiscountCustomerEligibility.Any,
            DiscountID = "discount_id",
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PreserveOnPlanChange = true,
            RestrictedTo = ["string"],
            TimesUsed = 0,
            Type = Discounts::DiscountType.Flat,
            CurrencyOptions =
            [
                new()
                {
                    Currency = Currency.Aed,
                    IsDefault = true,
                    MinimumSubtotal = 0,
                    MaxAmountPossible = 0,
                },
            ],
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Name = "name",
            PerCustomerUsageLimit = 0,
            StartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SubscriptionCycles = 0,
            TimesReserved = 0,
            UsageLimit = 0,
            DeletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Discount>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        int expectedAmount = 0;
        string expectedBusinessID = "business_id";
        string expectedCode = "code";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, Discounts::DiscountCustomerEligibility> expectedCustomerEligibility =
            Discounts::DiscountCustomerEligibility.Any;
        string expectedDiscountID = "discount_id";
        Dictionary<string, MetadataItem> expectedMetadata = new() { { "foo", "string" } };
        bool expectedPreserveOnPlanChange = true;
        List<string> expectedRestrictedTo = ["string"];
        int expectedTimesUsed = 0;
        ApiEnum<string, Discounts::DiscountType> expectedType = Discounts::DiscountType.Flat;
        List<Discounts::DiscountCurrencyOption> expectedCurrencyOptions =
        [
            new()
            {
                Currency = Currency.Aed,
                IsDefault = true,
                MinimumSubtotal = 0,
                MaxAmountPossible = 0,
            },
        ];
        DateTimeOffset expectedExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedName = "name";
        int expectedPerCustomerUsageLimit = 0;
        DateTimeOffset expectedStartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        int expectedSubscriptionCycles = 0;
        int expectedTimesReserved = 0;
        int expectedUsageLimit = 0;
        JsonElement expectedPayloadType = JsonSerializer.SerializeToElement("Discount");
        DateTimeOffset expectedDeletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");

        Assert.Equal(expectedAmount, deserialized.Amount);
        Assert.Equal(expectedBusinessID, deserialized.BusinessID);
        Assert.Equal(expectedCode, deserialized.Code);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedCustomerEligibility, deserialized.CustomerEligibility);
        Assert.Equal(expectedDiscountID, deserialized.DiscountID);
        Assert.Equal(expectedMetadata.Count, deserialized.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(deserialized.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.Metadata[item.Key]);
        }
        Assert.Equal(expectedPreserveOnPlanChange, deserialized.PreserveOnPlanChange);
        Assert.Equal(expectedRestrictedTo.Count, deserialized.RestrictedTo.Count);
        for (int i = 0; i < expectedRestrictedTo.Count; i++)
        {
            Assert.Equal(expectedRestrictedTo[i], deserialized.RestrictedTo[i]);
        }
        Assert.Equal(expectedTimesUsed, deserialized.TimesUsed);
        Assert.Equal(expectedType, deserialized.Type);
        Assert.NotNull(deserialized.CurrencyOptions);
        Assert.Equal(expectedCurrencyOptions.Count, deserialized.CurrencyOptions.Count);
        for (int i = 0; i < expectedCurrencyOptions.Count; i++)
        {
            Assert.Equal(expectedCurrencyOptions[i], deserialized.CurrencyOptions[i]);
        }
        Assert.Equal(expectedExpiresAt, deserialized.ExpiresAt);
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedPerCustomerUsageLimit, deserialized.PerCustomerUsageLimit);
        Assert.Equal(expectedStartsAt, deserialized.StartsAt);
        Assert.Equal(expectedSubscriptionCycles, deserialized.SubscriptionCycles);
        Assert.Equal(expectedTimesReserved, deserialized.TimesReserved);
        Assert.Equal(expectedUsageLimit, deserialized.UsageLimit);
        Assert.True(JsonElement.DeepEquals(expectedPayloadType, deserialized.PayloadType));
        Assert.Equal(expectedDeletedAt, deserialized.DeletedAt);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Discount
        {
            Amount = 0,
            BusinessID = "business_id",
            Code = "code",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerEligibility = Discounts::DiscountCustomerEligibility.Any,
            DiscountID = "discount_id",
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PreserveOnPlanChange = true,
            RestrictedTo = ["string"],
            TimesUsed = 0,
            Type = Discounts::DiscountType.Flat,
            CurrencyOptions =
            [
                new()
                {
                    Currency = Currency.Aed,
                    IsDefault = true,
                    MinimumSubtotal = 0,
                    MaxAmountPossible = 0,
                },
            ],
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Name = "name",
            PerCustomerUsageLimit = 0,
            StartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SubscriptionCycles = 0,
            TimesReserved = 0,
            UsageLimit = 0,
            DeletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Discount
        {
            Amount = 0,
            BusinessID = "business_id",
            Code = "code",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerEligibility = Discounts::DiscountCustomerEligibility.Any,
            DiscountID = "discount_id",
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PreserveOnPlanChange = true,
            RestrictedTo = ["string"],
            TimesUsed = 0,
            Type = Discounts::DiscountType.Flat,
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Name = "name",
            PerCustomerUsageLimit = 0,
            StartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SubscriptionCycles = 0,
            TimesReserved = 0,
            UsageLimit = 0,
            DeletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        Assert.Null(model.CurrencyOptions);
        Assert.False(model.RawData.ContainsKey("currency_options"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Discount
        {
            Amount = 0,
            BusinessID = "business_id",
            Code = "code",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerEligibility = Discounts::DiscountCustomerEligibility.Any,
            DiscountID = "discount_id",
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PreserveOnPlanChange = true,
            RestrictedTo = ["string"],
            TimesUsed = 0,
            Type = Discounts::DiscountType.Flat,
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Name = "name",
            PerCustomerUsageLimit = 0,
            StartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SubscriptionCycles = 0,
            TimesReserved = 0,
            UsageLimit = 0,
            DeletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Discount
        {
            Amount = 0,
            BusinessID = "business_id",
            Code = "code",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerEligibility = Discounts::DiscountCustomerEligibility.Any,
            DiscountID = "discount_id",
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PreserveOnPlanChange = true,
            RestrictedTo = ["string"],
            TimesUsed = 0,
            Type = Discounts::DiscountType.Flat,
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Name = "name",
            PerCustomerUsageLimit = 0,
            StartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SubscriptionCycles = 0,
            TimesReserved = 0,
            UsageLimit = 0,
            DeletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),

            // Null should be interpreted as omitted for these properties
            CurrencyOptions = null,
        };

        Assert.Null(model.CurrencyOptions);
        Assert.False(model.RawData.ContainsKey("currency_options"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Discount
        {
            Amount = 0,
            BusinessID = "business_id",
            Code = "code",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerEligibility = Discounts::DiscountCustomerEligibility.Any,
            DiscountID = "discount_id",
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PreserveOnPlanChange = true,
            RestrictedTo = ["string"],
            TimesUsed = 0,
            Type = Discounts::DiscountType.Flat,
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Name = "name",
            PerCustomerUsageLimit = 0,
            StartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SubscriptionCycles = 0,
            TimesReserved = 0,
            UsageLimit = 0,
            DeletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),

            // Null should be interpreted as omitted for these properties
            CurrencyOptions = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Discount
        {
            Amount = 0,
            BusinessID = "business_id",
            Code = "code",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerEligibility = Discounts::DiscountCustomerEligibility.Any,
            DiscountID = "discount_id",
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PreserveOnPlanChange = true,
            RestrictedTo = ["string"],
            TimesUsed = 0,
            Type = Discounts::DiscountType.Flat,
            CurrencyOptions =
            [
                new()
                {
                    Currency = Currency.Aed,
                    IsDefault = true,
                    MinimumSubtotal = 0,
                    MaxAmountPossible = 0,
                },
            ],
        };

        Assert.Null(model.ExpiresAt);
        Assert.False(model.RawData.ContainsKey("expires_at"));
        Assert.Null(model.Name);
        Assert.False(model.RawData.ContainsKey("name"));
        Assert.Null(model.PerCustomerUsageLimit);
        Assert.False(model.RawData.ContainsKey("per_customer_usage_limit"));
        Assert.Null(model.StartsAt);
        Assert.False(model.RawData.ContainsKey("starts_at"));
        Assert.Null(model.SubscriptionCycles);
        Assert.False(model.RawData.ContainsKey("subscription_cycles"));
        Assert.Null(model.TimesReserved);
        Assert.False(model.RawData.ContainsKey("times_reserved"));
        Assert.Null(model.UsageLimit);
        Assert.False(model.RawData.ContainsKey("usage_limit"));
        Assert.Null(model.DeletedAt);
        Assert.False(model.RawData.ContainsKey("deleted_at"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Discount
        {
            Amount = 0,
            BusinessID = "business_id",
            Code = "code",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerEligibility = Discounts::DiscountCustomerEligibility.Any,
            DiscountID = "discount_id",
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PreserveOnPlanChange = true,
            RestrictedTo = ["string"],
            TimesUsed = 0,
            Type = Discounts::DiscountType.Flat,
            CurrencyOptions =
            [
                new()
                {
                    Currency = Currency.Aed,
                    IsDefault = true,
                    MinimumSubtotal = 0,
                    MaxAmountPossible = 0,
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Discount
        {
            Amount = 0,
            BusinessID = "business_id",
            Code = "code",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerEligibility = Discounts::DiscountCustomerEligibility.Any,
            DiscountID = "discount_id",
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PreserveOnPlanChange = true,
            RestrictedTo = ["string"],
            TimesUsed = 0,
            Type = Discounts::DiscountType.Flat,
            CurrencyOptions =
            [
                new()
                {
                    Currency = Currency.Aed,
                    IsDefault = true,
                    MinimumSubtotal = 0,
                    MaxAmountPossible = 0,
                },
            ],

            ExpiresAt = null,
            Name = null,
            PerCustomerUsageLimit = null,
            StartsAt = null,
            SubscriptionCycles = null,
            TimesReserved = null,
            UsageLimit = null,
            DeletedAt = null,
        };

        Assert.Null(model.ExpiresAt);
        Assert.True(model.RawData.ContainsKey("expires_at"));
        Assert.Null(model.Name);
        Assert.True(model.RawData.ContainsKey("name"));
        Assert.Null(model.PerCustomerUsageLimit);
        Assert.True(model.RawData.ContainsKey("per_customer_usage_limit"));
        Assert.Null(model.StartsAt);
        Assert.True(model.RawData.ContainsKey("starts_at"));
        Assert.Null(model.SubscriptionCycles);
        Assert.True(model.RawData.ContainsKey("subscription_cycles"));
        Assert.Null(model.TimesReserved);
        Assert.True(model.RawData.ContainsKey("times_reserved"));
        Assert.Null(model.UsageLimit);
        Assert.True(model.RawData.ContainsKey("usage_limit"));
        Assert.Null(model.DeletedAt);
        Assert.True(model.RawData.ContainsKey("deleted_at"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Discount
        {
            Amount = 0,
            BusinessID = "business_id",
            Code = "code",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerEligibility = Discounts::DiscountCustomerEligibility.Any,
            DiscountID = "discount_id",
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PreserveOnPlanChange = true,
            RestrictedTo = ["string"],
            TimesUsed = 0,
            Type = Discounts::DiscountType.Flat,
            CurrencyOptions =
            [
                new()
                {
                    Currency = Currency.Aed,
                    IsDefault = true,
                    MinimumSubtotal = 0,
                    MaxAmountPossible = 0,
                },
            ],

            ExpiresAt = null,
            Name = null,
            PerCustomerUsageLimit = null,
            StartsAt = null,
            SubscriptionCycles = null,
            TimesReserved = null,
            UsageLimit = null,
            DeletedAt = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Discount
        {
            Amount = 0,
            BusinessID = "business_id",
            Code = "code",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerEligibility = Discounts::DiscountCustomerEligibility.Any,
            DiscountID = "discount_id",
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PreserveOnPlanChange = true,
            RestrictedTo = ["string"],
            TimesUsed = 0,
            Type = Discounts::DiscountType.Flat,
            CurrencyOptions =
            [
                new()
                {
                    Currency = Currency.Aed,
                    IsDefault = true,
                    MinimumSubtotal = 0,
                    MaxAmountPossible = 0,
                },
            ],
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Name = "name",
            PerCustomerUsageLimit = 0,
            StartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SubscriptionCycles = 0,
            TimesReserved = 0,
            UsageLimit = 0,
            DeletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        Discount copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class DiscountIntersectionMember1Test : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new DiscountIntersectionMember1
        {
            DeletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        JsonElement expectedPayloadType = JsonSerializer.SerializeToElement("Discount");
        DateTimeOffset expectedDeletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");

        Assert.True(JsonElement.DeepEquals(expectedPayloadType, model.PayloadType));
        Assert.Equal(expectedDeletedAt, model.DeletedAt);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new DiscountIntersectionMember1
        {
            DeletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<DiscountIntersectionMember1>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new DiscountIntersectionMember1
        {
            DeletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<DiscountIntersectionMember1>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        JsonElement expectedPayloadType = JsonSerializer.SerializeToElement("Discount");
        DateTimeOffset expectedDeletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");

        Assert.True(JsonElement.DeepEquals(expectedPayloadType, deserialized.PayloadType));
        Assert.Equal(expectedDeletedAt, deserialized.DeletedAt);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new DiscountIntersectionMember1
        {
            DeletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new DiscountIntersectionMember1 { };

        Assert.Null(model.DeletedAt);
        Assert.False(model.RawData.ContainsKey("deleted_at"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new DiscountIntersectionMember1 { };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new DiscountIntersectionMember1 { DeletedAt = null };

        Assert.Null(model.DeletedAt);
        Assert.True(model.RawData.ContainsKey("deleted_at"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new DiscountIntersectionMember1 { DeletedAt = null };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new DiscountIntersectionMember1
        {
            DeletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        DiscountIntersectionMember1 copied = new(model);

        Assert.Equal(model, copied);
    }
}
