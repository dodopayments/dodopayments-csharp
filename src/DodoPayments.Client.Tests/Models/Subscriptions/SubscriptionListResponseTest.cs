using System;
using System.Collections.Generic;
using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;
using DodoPayments.Client.Models.Invoices;
using DodoPayments.Client.Models.Misc;
using Payments = DodoPayments.Client.Models.Payments;
using Subscriptions = DodoPayments.Client.Models.Subscriptions;

namespace DodoPayments.Client.Tests.Models.Subscriptions;

public class SubscriptionListResponseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Subscriptions::SubscriptionListResponse
        {
            Billing = new()
            {
                Country = CountryCode.Af,
                City = "city",
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            BillingMode = Subscriptions::SubscriptionListResponseBillingMode.Normal,
            CancelAtNextBillingDate = true,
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
            Discounts = [new() { DiscountID = "discount_id", DiscountCyclesRemaining = 0 }],
            HasPaymentMethod = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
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
            CancelledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CancelledBy = new()
            {
                ActorType = Subscriptions::ActorType.Customer,
                Email = "email",
                Name = "name",
            },
            CollectionMethod = InvoiceCollectionMethod.AutoCharge,
            CustomerBusinessName = "customer_business_name",
            DiscountCyclesRemaining = 0,
            DiscountID = "discount_id",
            PausedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentMethodID = "payment_method_id",
            PaymentTermsDays = 0,
            ProductName = "product_name",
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
        };

        Payments::BillingAddress expectedBilling = new()
        {
            Country = CountryCode.Af,
            City = "city",
            State = "state",
            Street = "street",
            Zipcode = "zipcode",
        };
        ApiEnum<string, Subscriptions::SubscriptionListResponseBillingMode> expectedBillingMode =
            Subscriptions::SubscriptionListResponseBillingMode.Normal;
        bool expectedCancelAtNextBillingDate = true;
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
        List<Subscriptions::Discount> expectedDiscounts =
        [
            new() { DiscountID = "discount_id", DiscountCyclesRemaining = 0 },
        ];
        bool expectedHasPaymentMethod = true;
        Dictionary<string, MetadataItem> expectedMetadata = new() { { "foo", "string" } };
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
        DateTimeOffset expectedCancelledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        Subscriptions::SubscriptionCancelledBy expectedCancelledBy = new()
        {
            ActorType = Subscriptions::ActorType.Customer,
            Email = "email",
            Name = "name",
        };
        ApiEnum<string, InvoiceCollectionMethod> expectedCollectionMethod =
            InvoiceCollectionMethod.AutoCharge;
        string expectedCustomerBusinessName = "customer_business_name";
        int expectedDiscountCyclesRemaining = 0;
        string expectedDiscountID = "discount_id";
        DateTimeOffset expectedPausedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedPaymentMethodID = "payment_method_id";
        int expectedPaymentTermsDays = 0;
        string expectedProductName = "product_name";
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

        Assert.Equal(expectedBilling, model.Billing);
        Assert.Equal(expectedBillingMode, model.BillingMode);
        Assert.Equal(expectedCancelAtNextBillingDate, model.CancelAtNextBillingDate);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedCurrency, model.Currency);
        Assert.Equal(expectedCustomer, model.Customer);
        Assert.Equal(expectedDiscounts.Count, model.Discounts.Count);
        for (int i = 0; i < expectedDiscounts.Count; i++)
        {
            Assert.Equal(expectedDiscounts[i], model.Discounts[i]);
        }
        Assert.Equal(expectedHasPaymentMethod, model.HasPaymentMethod);
        Assert.Equal(expectedMetadata.Count, model.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(model.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.Metadata[item.Key]);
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
        Assert.Equal(expectedCancelledAt, model.CancelledAt);
        Assert.Equal(expectedCancelledBy, model.CancelledBy);
        Assert.Equal(expectedCollectionMethod, model.CollectionMethod);
        Assert.Equal(expectedCustomerBusinessName, model.CustomerBusinessName);
        Assert.Equal(expectedDiscountCyclesRemaining, model.DiscountCyclesRemaining);
        Assert.Equal(expectedDiscountID, model.DiscountID);
        Assert.Equal(expectedPausedAt, model.PausedAt);
        Assert.Equal(expectedPaymentMethodID, model.PaymentMethodID);
        Assert.Equal(expectedPaymentTermsDays, model.PaymentTermsDays);
        Assert.Equal(expectedProductName, model.ProductName);
        Assert.Equal(expectedResumesAt, model.ResumesAt);
        Assert.Equal(expectedScheduledChange, model.ScheduledChange);
        Assert.Equal(expectedTaxID, model.TaxID);
        Assert.Equal(expectedTrialAmount, model.TrialAmount);
        Assert.Equal(expectedTrialEnd, model.TrialEnd);
        Assert.Equal(expectedTrialStart, model.TrialStart);
        Assert.Equal(expectedUsageThresholdAmount, model.UsageThresholdAmount);
        Assert.Equal(expectedUsageThresholdFailureAction, model.UsageThresholdFailureAction);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Subscriptions::SubscriptionListResponse
        {
            Billing = new()
            {
                Country = CountryCode.Af,
                City = "city",
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            BillingMode = Subscriptions::SubscriptionListResponseBillingMode.Normal,
            CancelAtNextBillingDate = true,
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
            Discounts = [new() { DiscountID = "discount_id", DiscountCyclesRemaining = 0 }],
            HasPaymentMethod = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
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
            CancelledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CancelledBy = new()
            {
                ActorType = Subscriptions::ActorType.Customer,
                Email = "email",
                Name = "name",
            },
            CollectionMethod = InvoiceCollectionMethod.AutoCharge,
            CustomerBusinessName = "customer_business_name",
            DiscountCyclesRemaining = 0,
            DiscountID = "discount_id",
            PausedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentMethodID = "payment_method_id",
            PaymentTermsDays = 0,
            ProductName = "product_name",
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
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::SubscriptionListResponse>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Subscriptions::SubscriptionListResponse
        {
            Billing = new()
            {
                Country = CountryCode.Af,
                City = "city",
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            BillingMode = Subscriptions::SubscriptionListResponseBillingMode.Normal,
            CancelAtNextBillingDate = true,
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
            Discounts = [new() { DiscountID = "discount_id", DiscountCyclesRemaining = 0 }],
            HasPaymentMethod = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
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
            CancelledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CancelledBy = new()
            {
                ActorType = Subscriptions::ActorType.Customer,
                Email = "email",
                Name = "name",
            },
            CollectionMethod = InvoiceCollectionMethod.AutoCharge,
            CustomerBusinessName = "customer_business_name",
            DiscountCyclesRemaining = 0,
            DiscountID = "discount_id",
            PausedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentMethodID = "payment_method_id",
            PaymentTermsDays = 0,
            ProductName = "product_name",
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
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::SubscriptionListResponse>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        Payments::BillingAddress expectedBilling = new()
        {
            Country = CountryCode.Af,
            City = "city",
            State = "state",
            Street = "street",
            Zipcode = "zipcode",
        };
        ApiEnum<string, Subscriptions::SubscriptionListResponseBillingMode> expectedBillingMode =
            Subscriptions::SubscriptionListResponseBillingMode.Normal;
        bool expectedCancelAtNextBillingDate = true;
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
        List<Subscriptions::Discount> expectedDiscounts =
        [
            new() { DiscountID = "discount_id", DiscountCyclesRemaining = 0 },
        ];
        bool expectedHasPaymentMethod = true;
        Dictionary<string, MetadataItem> expectedMetadata = new() { { "foo", "string" } };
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
        DateTimeOffset expectedCancelledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        Subscriptions::SubscriptionCancelledBy expectedCancelledBy = new()
        {
            ActorType = Subscriptions::ActorType.Customer,
            Email = "email",
            Name = "name",
        };
        ApiEnum<string, InvoiceCollectionMethod> expectedCollectionMethod =
            InvoiceCollectionMethod.AutoCharge;
        string expectedCustomerBusinessName = "customer_business_name";
        int expectedDiscountCyclesRemaining = 0;
        string expectedDiscountID = "discount_id";
        DateTimeOffset expectedPausedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedPaymentMethodID = "payment_method_id";
        int expectedPaymentTermsDays = 0;
        string expectedProductName = "product_name";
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

        Assert.Equal(expectedBilling, deserialized.Billing);
        Assert.Equal(expectedBillingMode, deserialized.BillingMode);
        Assert.Equal(expectedCancelAtNextBillingDate, deserialized.CancelAtNextBillingDate);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedCurrency, deserialized.Currency);
        Assert.Equal(expectedCustomer, deserialized.Customer);
        Assert.Equal(expectedDiscounts.Count, deserialized.Discounts.Count);
        for (int i = 0; i < expectedDiscounts.Count; i++)
        {
            Assert.Equal(expectedDiscounts[i], deserialized.Discounts[i]);
        }
        Assert.Equal(expectedHasPaymentMethod, deserialized.HasPaymentMethod);
        Assert.Equal(expectedMetadata.Count, deserialized.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(deserialized.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.Metadata[item.Key]);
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
        Assert.Equal(expectedCancelledAt, deserialized.CancelledAt);
        Assert.Equal(expectedCancelledBy, deserialized.CancelledBy);
        Assert.Equal(expectedCollectionMethod, deserialized.CollectionMethod);
        Assert.Equal(expectedCustomerBusinessName, deserialized.CustomerBusinessName);
        Assert.Equal(expectedDiscountCyclesRemaining, deserialized.DiscountCyclesRemaining);
        Assert.Equal(expectedDiscountID, deserialized.DiscountID);
        Assert.Equal(expectedPausedAt, deserialized.PausedAt);
        Assert.Equal(expectedPaymentMethodID, deserialized.PaymentMethodID);
        Assert.Equal(expectedPaymentTermsDays, deserialized.PaymentTermsDays);
        Assert.Equal(expectedProductName, deserialized.ProductName);
        Assert.Equal(expectedResumesAt, deserialized.ResumesAt);
        Assert.Equal(expectedScheduledChange, deserialized.ScheduledChange);
        Assert.Equal(expectedTaxID, deserialized.TaxID);
        Assert.Equal(expectedTrialAmount, deserialized.TrialAmount);
        Assert.Equal(expectedTrialEnd, deserialized.TrialEnd);
        Assert.Equal(expectedTrialStart, deserialized.TrialStart);
        Assert.Equal(expectedUsageThresholdAmount, deserialized.UsageThresholdAmount);
        Assert.Equal(expectedUsageThresholdFailureAction, deserialized.UsageThresholdFailureAction);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Subscriptions::SubscriptionListResponse
        {
            Billing = new()
            {
                Country = CountryCode.Af,
                City = "city",
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            BillingMode = Subscriptions::SubscriptionListResponseBillingMode.Normal,
            CancelAtNextBillingDate = true,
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
            Discounts = [new() { DiscountID = "discount_id", DiscountCyclesRemaining = 0 }],
            HasPaymentMethod = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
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
            CancelledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CancelledBy = new()
            {
                ActorType = Subscriptions::ActorType.Customer,
                Email = "email",
                Name = "name",
            },
            CollectionMethod = InvoiceCollectionMethod.AutoCharge,
            CustomerBusinessName = "customer_business_name",
            DiscountCyclesRemaining = 0,
            DiscountID = "discount_id",
            PausedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentMethodID = "payment_method_id",
            PaymentTermsDays = 0,
            ProductName = "product_name",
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
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Subscriptions::SubscriptionListResponse
        {
            Billing = new()
            {
                Country = CountryCode.Af,
                City = "city",
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            BillingMode = Subscriptions::SubscriptionListResponseBillingMode.Normal,
            CancelAtNextBillingDate = true,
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
            Discounts = [new() { DiscountID = "discount_id", DiscountCyclesRemaining = 0 }],
            HasPaymentMethod = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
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
        };

        Assert.Null(model.CancelledAt);
        Assert.False(model.RawData.ContainsKey("cancelled_at"));
        Assert.Null(model.CancelledBy);
        Assert.False(model.RawData.ContainsKey("cancelled_by"));
        Assert.Null(model.CollectionMethod);
        Assert.False(model.RawData.ContainsKey("collection_method"));
        Assert.Null(model.CustomerBusinessName);
        Assert.False(model.RawData.ContainsKey("customer_business_name"));
        Assert.Null(model.DiscountCyclesRemaining);
        Assert.False(model.RawData.ContainsKey("discount_cycles_remaining"));
        Assert.Null(model.DiscountID);
        Assert.False(model.RawData.ContainsKey("discount_id"));
        Assert.Null(model.PausedAt);
        Assert.False(model.RawData.ContainsKey("paused_at"));
        Assert.Null(model.PaymentMethodID);
        Assert.False(model.RawData.ContainsKey("payment_method_id"));
        Assert.Null(model.PaymentTermsDays);
        Assert.False(model.RawData.ContainsKey("payment_terms_days"));
        Assert.Null(model.ProductName);
        Assert.False(model.RawData.ContainsKey("product_name"));
        Assert.Null(model.ResumesAt);
        Assert.False(model.RawData.ContainsKey("resumes_at"));
        Assert.Null(model.ScheduledChange);
        Assert.False(model.RawData.ContainsKey("scheduled_change"));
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
        Assert.Null(model.UsageThresholdFailureAction);
        Assert.False(model.RawData.ContainsKey("usage_threshold_failure_action"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Subscriptions::SubscriptionListResponse
        {
            Billing = new()
            {
                Country = CountryCode.Af,
                City = "city",
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            BillingMode = Subscriptions::SubscriptionListResponseBillingMode.Normal,
            CancelAtNextBillingDate = true,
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
            Discounts = [new() { DiscountID = "discount_id", DiscountCyclesRemaining = 0 }],
            HasPaymentMethod = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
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
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Subscriptions::SubscriptionListResponse
        {
            Billing = new()
            {
                Country = CountryCode.Af,
                City = "city",
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            BillingMode = Subscriptions::SubscriptionListResponseBillingMode.Normal,
            CancelAtNextBillingDate = true,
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
            Discounts = [new() { DiscountID = "discount_id", DiscountCyclesRemaining = 0 }],
            HasPaymentMethod = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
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

            CancelledAt = null,
            CancelledBy = null,
            CollectionMethod = null,
            CustomerBusinessName = null,
            DiscountCyclesRemaining = null,
            DiscountID = null,
            PausedAt = null,
            PaymentMethodID = null,
            PaymentTermsDays = null,
            ProductName = null,
            ResumesAt = null,
            ScheduledChange = null,
            TaxID = null,
            TrialAmount = null,
            TrialEnd = null,
            TrialStart = null,
            UsageThresholdAmount = null,
            UsageThresholdFailureAction = null,
        };

        Assert.Null(model.CancelledAt);
        Assert.True(model.RawData.ContainsKey("cancelled_at"));
        Assert.Null(model.CancelledBy);
        Assert.True(model.RawData.ContainsKey("cancelled_by"));
        Assert.Null(model.CollectionMethod);
        Assert.True(model.RawData.ContainsKey("collection_method"));
        Assert.Null(model.CustomerBusinessName);
        Assert.True(model.RawData.ContainsKey("customer_business_name"));
        Assert.Null(model.DiscountCyclesRemaining);
        Assert.True(model.RawData.ContainsKey("discount_cycles_remaining"));
        Assert.Null(model.DiscountID);
        Assert.True(model.RawData.ContainsKey("discount_id"));
        Assert.Null(model.PausedAt);
        Assert.True(model.RawData.ContainsKey("paused_at"));
        Assert.Null(model.PaymentMethodID);
        Assert.True(model.RawData.ContainsKey("payment_method_id"));
        Assert.Null(model.PaymentTermsDays);
        Assert.True(model.RawData.ContainsKey("payment_terms_days"));
        Assert.Null(model.ProductName);
        Assert.True(model.RawData.ContainsKey("product_name"));
        Assert.Null(model.ResumesAt);
        Assert.True(model.RawData.ContainsKey("resumes_at"));
        Assert.Null(model.ScheduledChange);
        Assert.True(model.RawData.ContainsKey("scheduled_change"));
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
        Assert.Null(model.UsageThresholdFailureAction);
        Assert.True(model.RawData.ContainsKey("usage_threshold_failure_action"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Subscriptions::SubscriptionListResponse
        {
            Billing = new()
            {
                Country = CountryCode.Af,
                City = "city",
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            BillingMode = Subscriptions::SubscriptionListResponseBillingMode.Normal,
            CancelAtNextBillingDate = true,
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
            Discounts = [new() { DiscountID = "discount_id", DiscountCyclesRemaining = 0 }],
            HasPaymentMethod = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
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

            CancelledAt = null,
            CancelledBy = null,
            CollectionMethod = null,
            CustomerBusinessName = null,
            DiscountCyclesRemaining = null,
            DiscountID = null,
            PausedAt = null,
            PaymentMethodID = null,
            PaymentTermsDays = null,
            ProductName = null,
            ResumesAt = null,
            ScheduledChange = null,
            TaxID = null,
            TrialAmount = null,
            TrialEnd = null,
            TrialStart = null,
            UsageThresholdAmount = null,
            UsageThresholdFailureAction = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Subscriptions::SubscriptionListResponse
        {
            Billing = new()
            {
                Country = CountryCode.Af,
                City = "city",
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            BillingMode = Subscriptions::SubscriptionListResponseBillingMode.Normal,
            CancelAtNextBillingDate = true,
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
            Discounts = [new() { DiscountID = "discount_id", DiscountCyclesRemaining = 0 }],
            HasPaymentMethod = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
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
            CancelledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CancelledBy = new()
            {
                ActorType = Subscriptions::ActorType.Customer,
                Email = "email",
                Name = "name",
            },
            CollectionMethod = InvoiceCollectionMethod.AutoCharge,
            CustomerBusinessName = "customer_business_name",
            DiscountCyclesRemaining = 0,
            DiscountID = "discount_id",
            PausedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PaymentMethodID = "payment_method_id",
            PaymentTermsDays = 0,
            ProductName = "product_name",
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
        };

        Subscriptions::SubscriptionListResponse copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class SubscriptionListResponseBillingModeTest : TestBase
{
    [Theory]
    [InlineData(Subscriptions::SubscriptionListResponseBillingMode.Normal)]
    [InlineData(Subscriptions::SubscriptionListResponseBillingMode.InvoiceLed)]
    public void Validation_Works(Subscriptions::SubscriptionListResponseBillingMode rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Subscriptions::SubscriptionListResponseBillingMode> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Subscriptions::SubscriptionListResponseBillingMode>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<DodoPaymentsInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Subscriptions::SubscriptionListResponseBillingMode.Normal)]
    [InlineData(Subscriptions::SubscriptionListResponseBillingMode.InvoiceLed)]
    public void SerializationRoundtrip_Works(
        Subscriptions::SubscriptionListResponseBillingMode rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Subscriptions::SubscriptionListResponseBillingMode> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Subscriptions::SubscriptionListResponseBillingMode>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, Subscriptions::SubscriptionListResponseBillingMode>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, Subscriptions::SubscriptionListResponseBillingMode>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class DiscountTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Subscriptions::Discount
        {
            DiscountID = "discount_id",
            DiscountCyclesRemaining = 0,
        };

        string expectedDiscountID = "discount_id";
        int expectedDiscountCyclesRemaining = 0;

        Assert.Equal(expectedDiscountID, model.DiscountID);
        Assert.Equal(expectedDiscountCyclesRemaining, model.DiscountCyclesRemaining);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Subscriptions::Discount
        {
            DiscountID = "discount_id",
            DiscountCyclesRemaining = 0,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::Discount>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Subscriptions::Discount
        {
            DiscountID = "discount_id",
            DiscountCyclesRemaining = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::Discount>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedDiscountID = "discount_id";
        int expectedDiscountCyclesRemaining = 0;

        Assert.Equal(expectedDiscountID, deserialized.DiscountID);
        Assert.Equal(expectedDiscountCyclesRemaining, deserialized.DiscountCyclesRemaining);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Subscriptions::Discount
        {
            DiscountID = "discount_id",
            DiscountCyclesRemaining = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Subscriptions::Discount { DiscountID = "discount_id" };

        Assert.Null(model.DiscountCyclesRemaining);
        Assert.False(model.RawData.ContainsKey("discount_cycles_remaining"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Subscriptions::Discount { DiscountID = "discount_id" };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Subscriptions::Discount
        {
            DiscountID = "discount_id",

            DiscountCyclesRemaining = null,
        };

        Assert.Null(model.DiscountCyclesRemaining);
        Assert.True(model.RawData.ContainsKey("discount_cycles_remaining"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Subscriptions::Discount
        {
            DiscountID = "discount_id",

            DiscountCyclesRemaining = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Subscriptions::Discount
        {
            DiscountID = "discount_id",
            DiscountCyclesRemaining = 0,
        };

        Subscriptions::Discount copied = new(model);

        Assert.Equal(model, copied);
    }
}
