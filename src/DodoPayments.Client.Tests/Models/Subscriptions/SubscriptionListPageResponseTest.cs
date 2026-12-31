using System;
using System.Collections.Generic;
using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.Invoices;
using DodoPayments.Client.Models.Misc;
using Subscriptions = DodoPayments.Client.Models.Subscriptions;

namespace DodoPayments.Client.Tests.Models.Subscriptions;

public class SubscriptionListPageResponseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Subscriptions::SubscriptionListPageResponse
        {
            Items =
            [
                new()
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
                },
            ],
        };

        List<Subscriptions::SubscriptionListResponse> expectedItems =
        [
            new()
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
        var model = new Subscriptions::SubscriptionListPageResponse
        {
            Items =
            [
                new()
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
                },
            ],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::SubscriptionListPageResponse>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Subscriptions::SubscriptionListPageResponse
        {
            Items =
            [
                new()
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
                },
            ],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::SubscriptionListPageResponse>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<Subscriptions::SubscriptionListResponse> expectedItems =
        [
            new()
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
        var model = new Subscriptions::SubscriptionListPageResponse
        {
            Items =
            [
                new()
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
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Subscriptions::SubscriptionListPageResponse
        {
            Items =
            [
                new()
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
                },
            ],
        };

        Subscriptions::SubscriptionListPageResponse copied = new(model);

        Assert.Equal(model, copied);
    }
}
