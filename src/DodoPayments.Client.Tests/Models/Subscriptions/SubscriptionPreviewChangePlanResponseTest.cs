using System;
using System.Collections.Generic;
using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.Addons;
using DodoPayments.Client.Models.CreditEntitlements;
using DodoPayments.Client.Models.Discounts;
using DodoPayments.Client.Models.Invoices;
using DodoPayments.Client.Models.Misc;
using Subscriptions = DodoPayments.Client.Models.Subscriptions;

namespace DodoPayments.Client.Tests.Models.Subscriptions;

public class SubscriptionPreviewChangePlanResponseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Subscriptions::SubscriptionPreviewChangePlanResponse
        {
            ImmediateCharge = new()
            {
                EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                LineItems =
                [
                    new Subscriptions::LineItemSubscription()
                    {
                        ID = "id",
                        Currency = Currency.Aed,
                        ProductID = "product_id",
                        ProrationFactor = 0,
                        Quantity = 0,
                        TaxInclusive = true,
                        UnitPrice = 0,
                        Description = "description",
                        Name = "name",
                        Tax = 0,
                        TaxRate = 0,
                    },
                ],
                Summary = new()
                {
                    Currency = Currency.Aed,
                    CustomerCredits = 0,
                    CustomerCreditsCurrency = Currency.Aed,
                    SettlementAmount = 0,
                    SettlementCurrency = Currency.Aed,
                    TotalAmount = 0,
                    SettlementTax = 0,
                    Tax = 0,
                },
            },
            NewPlan = new()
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
                CollectionMethod = InvoiceCollectionMethod.AutoCharge,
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
                        Type = DiscountType.Flat,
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
            },
            FuturePayments =
            [
                new()
                {
                    Amount = 0,
                    StartsAt = "2026-11-22",
                    Tax = 0,
                    Cycles = 0,
                },
            ],
        };

        Subscriptions::ImmediateCharge expectedImmediateCharge = new()
        {
            EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            LineItems =
            [
                new Subscriptions::LineItemSubscription()
                {
                    ID = "id",
                    Currency = Currency.Aed,
                    ProductID = "product_id",
                    ProrationFactor = 0,
                    Quantity = 0,
                    TaxInclusive = true,
                    UnitPrice = 0,
                    Description = "description",
                    Name = "name",
                    Tax = 0,
                    TaxRate = 0,
                },
            ],
            Summary = new()
            {
                Currency = Currency.Aed,
                CustomerCredits = 0,
                CustomerCreditsCurrency = Currency.Aed,
                SettlementAmount = 0,
                SettlementCurrency = Currency.Aed,
                TotalAmount = 0,
                SettlementTax = 0,
                Tax = 0,
            },
        };
        Subscriptions::Subscription expectedNewPlan = new()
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
            CollectionMethod = InvoiceCollectionMethod.AutoCharge,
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
                    Type = DiscountType.Flat,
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
        };
        List<Subscriptions::FuturePayment> expectedFuturePayments =
        [
            new()
            {
                Amount = 0,
                StartsAt = "2026-11-22",
                Tax = 0,
                Cycles = 0,
            },
        ];

        Assert.Equal(expectedImmediateCharge, model.ImmediateCharge);
        Assert.Equal(expectedNewPlan, model.NewPlan);
        Assert.NotNull(model.FuturePayments);
        Assert.Equal(expectedFuturePayments.Count, model.FuturePayments.Count);
        for (int i = 0; i < expectedFuturePayments.Count; i++)
        {
            Assert.Equal(expectedFuturePayments[i], model.FuturePayments[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Subscriptions::SubscriptionPreviewChangePlanResponse
        {
            ImmediateCharge = new()
            {
                EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                LineItems =
                [
                    new Subscriptions::LineItemSubscription()
                    {
                        ID = "id",
                        Currency = Currency.Aed,
                        ProductID = "product_id",
                        ProrationFactor = 0,
                        Quantity = 0,
                        TaxInclusive = true,
                        UnitPrice = 0,
                        Description = "description",
                        Name = "name",
                        Tax = 0,
                        TaxRate = 0,
                    },
                ],
                Summary = new()
                {
                    Currency = Currency.Aed,
                    CustomerCredits = 0,
                    CustomerCreditsCurrency = Currency.Aed,
                    SettlementAmount = 0,
                    SettlementCurrency = Currency.Aed,
                    TotalAmount = 0,
                    SettlementTax = 0,
                    Tax = 0,
                },
            },
            NewPlan = new()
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
                CollectionMethod = InvoiceCollectionMethod.AutoCharge,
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
                        Type = DiscountType.Flat,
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
            },
            FuturePayments =
            [
                new()
                {
                    Amount = 0,
                    StartsAt = "2026-11-22",
                    Tax = 0,
                    Cycles = 0,
                },
            ],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::SubscriptionPreviewChangePlanResponse>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Subscriptions::SubscriptionPreviewChangePlanResponse
        {
            ImmediateCharge = new()
            {
                EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                LineItems =
                [
                    new Subscriptions::LineItemSubscription()
                    {
                        ID = "id",
                        Currency = Currency.Aed,
                        ProductID = "product_id",
                        ProrationFactor = 0,
                        Quantity = 0,
                        TaxInclusive = true,
                        UnitPrice = 0,
                        Description = "description",
                        Name = "name",
                        Tax = 0,
                        TaxRate = 0,
                    },
                ],
                Summary = new()
                {
                    Currency = Currency.Aed,
                    CustomerCredits = 0,
                    CustomerCreditsCurrency = Currency.Aed,
                    SettlementAmount = 0,
                    SettlementCurrency = Currency.Aed,
                    TotalAmount = 0,
                    SettlementTax = 0,
                    Tax = 0,
                },
            },
            NewPlan = new()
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
                CollectionMethod = InvoiceCollectionMethod.AutoCharge,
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
                        Type = DiscountType.Flat,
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
            },
            FuturePayments =
            [
                new()
                {
                    Amount = 0,
                    StartsAt = "2026-11-22",
                    Tax = 0,
                    Cycles = 0,
                },
            ],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<Subscriptions::SubscriptionPreviewChangePlanResponse>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        Subscriptions::ImmediateCharge expectedImmediateCharge = new()
        {
            EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            LineItems =
            [
                new Subscriptions::LineItemSubscription()
                {
                    ID = "id",
                    Currency = Currency.Aed,
                    ProductID = "product_id",
                    ProrationFactor = 0,
                    Quantity = 0,
                    TaxInclusive = true,
                    UnitPrice = 0,
                    Description = "description",
                    Name = "name",
                    Tax = 0,
                    TaxRate = 0,
                },
            ],
            Summary = new()
            {
                Currency = Currency.Aed,
                CustomerCredits = 0,
                CustomerCreditsCurrency = Currency.Aed,
                SettlementAmount = 0,
                SettlementCurrency = Currency.Aed,
                TotalAmount = 0,
                SettlementTax = 0,
                Tax = 0,
            },
        };
        Subscriptions::Subscription expectedNewPlan = new()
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
            CollectionMethod = InvoiceCollectionMethod.AutoCharge,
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
                    Type = DiscountType.Flat,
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
        };
        List<Subscriptions::FuturePayment> expectedFuturePayments =
        [
            new()
            {
                Amount = 0,
                StartsAt = "2026-11-22",
                Tax = 0,
                Cycles = 0,
            },
        ];

        Assert.Equal(expectedImmediateCharge, deserialized.ImmediateCharge);
        Assert.Equal(expectedNewPlan, deserialized.NewPlan);
        Assert.NotNull(deserialized.FuturePayments);
        Assert.Equal(expectedFuturePayments.Count, deserialized.FuturePayments.Count);
        for (int i = 0; i < expectedFuturePayments.Count; i++)
        {
            Assert.Equal(expectedFuturePayments[i], deserialized.FuturePayments[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Subscriptions::SubscriptionPreviewChangePlanResponse
        {
            ImmediateCharge = new()
            {
                EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                LineItems =
                [
                    new Subscriptions::LineItemSubscription()
                    {
                        ID = "id",
                        Currency = Currency.Aed,
                        ProductID = "product_id",
                        ProrationFactor = 0,
                        Quantity = 0,
                        TaxInclusive = true,
                        UnitPrice = 0,
                        Description = "description",
                        Name = "name",
                        Tax = 0,
                        TaxRate = 0,
                    },
                ],
                Summary = new()
                {
                    Currency = Currency.Aed,
                    CustomerCredits = 0,
                    CustomerCreditsCurrency = Currency.Aed,
                    SettlementAmount = 0,
                    SettlementCurrency = Currency.Aed,
                    TotalAmount = 0,
                    SettlementTax = 0,
                    Tax = 0,
                },
            },
            NewPlan = new()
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
                CollectionMethod = InvoiceCollectionMethod.AutoCharge,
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
                        Type = DiscountType.Flat,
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
            },
            FuturePayments =
            [
                new()
                {
                    Amount = 0,
                    StartsAt = "2026-11-22",
                    Tax = 0,
                    Cycles = 0,
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Subscriptions::SubscriptionPreviewChangePlanResponse
        {
            ImmediateCharge = new()
            {
                EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                LineItems =
                [
                    new Subscriptions::LineItemSubscription()
                    {
                        ID = "id",
                        Currency = Currency.Aed,
                        ProductID = "product_id",
                        ProrationFactor = 0,
                        Quantity = 0,
                        TaxInclusive = true,
                        UnitPrice = 0,
                        Description = "description",
                        Name = "name",
                        Tax = 0,
                        TaxRate = 0,
                    },
                ],
                Summary = new()
                {
                    Currency = Currency.Aed,
                    CustomerCredits = 0,
                    CustomerCreditsCurrency = Currency.Aed,
                    SettlementAmount = 0,
                    SettlementCurrency = Currency.Aed,
                    TotalAmount = 0,
                    SettlementTax = 0,
                    Tax = 0,
                },
            },
            NewPlan = new()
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
                CollectionMethod = InvoiceCollectionMethod.AutoCharge,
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
                        Type = DiscountType.Flat,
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
            },
        };

        Assert.Null(model.FuturePayments);
        Assert.False(model.RawData.ContainsKey("future_payments"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Subscriptions::SubscriptionPreviewChangePlanResponse
        {
            ImmediateCharge = new()
            {
                EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                LineItems =
                [
                    new Subscriptions::LineItemSubscription()
                    {
                        ID = "id",
                        Currency = Currency.Aed,
                        ProductID = "product_id",
                        ProrationFactor = 0,
                        Quantity = 0,
                        TaxInclusive = true,
                        UnitPrice = 0,
                        Description = "description",
                        Name = "name",
                        Tax = 0,
                        TaxRate = 0,
                    },
                ],
                Summary = new()
                {
                    Currency = Currency.Aed,
                    CustomerCredits = 0,
                    CustomerCreditsCurrency = Currency.Aed,
                    SettlementAmount = 0,
                    SettlementCurrency = Currency.Aed,
                    TotalAmount = 0,
                    SettlementTax = 0,
                    Tax = 0,
                },
            },
            NewPlan = new()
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
                CollectionMethod = InvoiceCollectionMethod.AutoCharge,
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
                        Type = DiscountType.Flat,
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
            },
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Subscriptions::SubscriptionPreviewChangePlanResponse
        {
            ImmediateCharge = new()
            {
                EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                LineItems =
                [
                    new Subscriptions::LineItemSubscription()
                    {
                        ID = "id",
                        Currency = Currency.Aed,
                        ProductID = "product_id",
                        ProrationFactor = 0,
                        Quantity = 0,
                        TaxInclusive = true,
                        UnitPrice = 0,
                        Description = "description",
                        Name = "name",
                        Tax = 0,
                        TaxRate = 0,
                    },
                ],
                Summary = new()
                {
                    Currency = Currency.Aed,
                    CustomerCredits = 0,
                    CustomerCreditsCurrency = Currency.Aed,
                    SettlementAmount = 0,
                    SettlementCurrency = Currency.Aed,
                    TotalAmount = 0,
                    SettlementTax = 0,
                    Tax = 0,
                },
            },
            NewPlan = new()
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
                CollectionMethod = InvoiceCollectionMethod.AutoCharge,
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
                        Type = DiscountType.Flat,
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
            },

            FuturePayments = null,
        };

        Assert.Null(model.FuturePayments);
        Assert.True(model.RawData.ContainsKey("future_payments"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Subscriptions::SubscriptionPreviewChangePlanResponse
        {
            ImmediateCharge = new()
            {
                EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                LineItems =
                [
                    new Subscriptions::LineItemSubscription()
                    {
                        ID = "id",
                        Currency = Currency.Aed,
                        ProductID = "product_id",
                        ProrationFactor = 0,
                        Quantity = 0,
                        TaxInclusive = true,
                        UnitPrice = 0,
                        Description = "description",
                        Name = "name",
                        Tax = 0,
                        TaxRate = 0,
                    },
                ],
                Summary = new()
                {
                    Currency = Currency.Aed,
                    CustomerCredits = 0,
                    CustomerCreditsCurrency = Currency.Aed,
                    SettlementAmount = 0,
                    SettlementCurrency = Currency.Aed,
                    TotalAmount = 0,
                    SettlementTax = 0,
                    Tax = 0,
                },
            },
            NewPlan = new()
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
                CollectionMethod = InvoiceCollectionMethod.AutoCharge,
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
                        Type = DiscountType.Flat,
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
            },

            FuturePayments = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Subscriptions::SubscriptionPreviewChangePlanResponse
        {
            ImmediateCharge = new()
            {
                EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                LineItems =
                [
                    new Subscriptions::LineItemSubscription()
                    {
                        ID = "id",
                        Currency = Currency.Aed,
                        ProductID = "product_id",
                        ProrationFactor = 0,
                        Quantity = 0,
                        TaxInclusive = true,
                        UnitPrice = 0,
                        Description = "description",
                        Name = "name",
                        Tax = 0,
                        TaxRate = 0,
                    },
                ],
                Summary = new()
                {
                    Currency = Currency.Aed,
                    CustomerCredits = 0,
                    CustomerCreditsCurrency = Currency.Aed,
                    SettlementAmount = 0,
                    SettlementCurrency = Currency.Aed,
                    TotalAmount = 0,
                    SettlementTax = 0,
                    Tax = 0,
                },
            },
            NewPlan = new()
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
                CollectionMethod = InvoiceCollectionMethod.AutoCharge,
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
                        Type = DiscountType.Flat,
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
            },
            FuturePayments =
            [
                new()
                {
                    Amount = 0,
                    StartsAt = "2026-11-22",
                    Tax = 0,
                    Cycles = 0,
                },
            ],
        };

        Subscriptions::SubscriptionPreviewChangePlanResponse copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ImmediateChargeTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Subscriptions::ImmediateCharge
        {
            EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            LineItems =
            [
                new Subscriptions::LineItemSubscription()
                {
                    ID = "id",
                    Currency = Currency.Aed,
                    ProductID = "product_id",
                    ProrationFactor = 0,
                    Quantity = 0,
                    TaxInclusive = true,
                    UnitPrice = 0,
                    Description = "description",
                    Name = "name",
                    Tax = 0,
                    TaxRate = 0,
                },
            ],
            Summary = new()
            {
                Currency = Currency.Aed,
                CustomerCredits = 0,
                CustomerCreditsCurrency = Currency.Aed,
                SettlementAmount = 0,
                SettlementCurrency = Currency.Aed,
                TotalAmount = 0,
                SettlementTax = 0,
                Tax = 0,
            },
        };

        DateTimeOffset expectedEffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        List<Subscriptions::LineItem> expectedLineItems =
        [
            new Subscriptions::LineItemSubscription()
            {
                ID = "id",
                Currency = Currency.Aed,
                ProductID = "product_id",
                ProrationFactor = 0,
                Quantity = 0,
                TaxInclusive = true,
                UnitPrice = 0,
                Description = "description",
                Name = "name",
                Tax = 0,
                TaxRate = 0,
            },
        ];
        Subscriptions::Summary expectedSummary = new()
        {
            Currency = Currency.Aed,
            CustomerCredits = 0,
            CustomerCreditsCurrency = Currency.Aed,
            SettlementAmount = 0,
            SettlementCurrency = Currency.Aed,
            TotalAmount = 0,
            SettlementTax = 0,
            Tax = 0,
        };

        Assert.Equal(expectedEffectiveAt, model.EffectiveAt);
        Assert.Equal(expectedLineItems.Count, model.LineItems.Count);
        for (int i = 0; i < expectedLineItems.Count; i++)
        {
            Assert.Equal(expectedLineItems[i], model.LineItems[i]);
        }
        Assert.Equal(expectedSummary, model.Summary);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Subscriptions::ImmediateCharge
        {
            EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            LineItems =
            [
                new Subscriptions::LineItemSubscription()
                {
                    ID = "id",
                    Currency = Currency.Aed,
                    ProductID = "product_id",
                    ProrationFactor = 0,
                    Quantity = 0,
                    TaxInclusive = true,
                    UnitPrice = 0,
                    Description = "description",
                    Name = "name",
                    Tax = 0,
                    TaxRate = 0,
                },
            ],
            Summary = new()
            {
                Currency = Currency.Aed,
                CustomerCredits = 0,
                CustomerCreditsCurrency = Currency.Aed,
                SettlementAmount = 0,
                SettlementCurrency = Currency.Aed,
                TotalAmount = 0,
                SettlementTax = 0,
                Tax = 0,
            },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::ImmediateCharge>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Subscriptions::ImmediateCharge
        {
            EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            LineItems =
            [
                new Subscriptions::LineItemSubscription()
                {
                    ID = "id",
                    Currency = Currency.Aed,
                    ProductID = "product_id",
                    ProrationFactor = 0,
                    Quantity = 0,
                    TaxInclusive = true,
                    UnitPrice = 0,
                    Description = "description",
                    Name = "name",
                    Tax = 0,
                    TaxRate = 0,
                },
            ],
            Summary = new()
            {
                Currency = Currency.Aed,
                CustomerCredits = 0,
                CustomerCreditsCurrency = Currency.Aed,
                SettlementAmount = 0,
                SettlementCurrency = Currency.Aed,
                TotalAmount = 0,
                SettlementTax = 0,
                Tax = 0,
            },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::ImmediateCharge>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        DateTimeOffset expectedEffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        List<Subscriptions::LineItem> expectedLineItems =
        [
            new Subscriptions::LineItemSubscription()
            {
                ID = "id",
                Currency = Currency.Aed,
                ProductID = "product_id",
                ProrationFactor = 0,
                Quantity = 0,
                TaxInclusive = true,
                UnitPrice = 0,
                Description = "description",
                Name = "name",
                Tax = 0,
                TaxRate = 0,
            },
        ];
        Subscriptions::Summary expectedSummary = new()
        {
            Currency = Currency.Aed,
            CustomerCredits = 0,
            CustomerCreditsCurrency = Currency.Aed,
            SettlementAmount = 0,
            SettlementCurrency = Currency.Aed,
            TotalAmount = 0,
            SettlementTax = 0,
            Tax = 0,
        };

        Assert.Equal(expectedEffectiveAt, deserialized.EffectiveAt);
        Assert.Equal(expectedLineItems.Count, deserialized.LineItems.Count);
        for (int i = 0; i < expectedLineItems.Count; i++)
        {
            Assert.Equal(expectedLineItems[i], deserialized.LineItems[i]);
        }
        Assert.Equal(expectedSummary, deserialized.Summary);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Subscriptions::ImmediateCharge
        {
            EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            LineItems =
            [
                new Subscriptions::LineItemSubscription()
                {
                    ID = "id",
                    Currency = Currency.Aed,
                    ProductID = "product_id",
                    ProrationFactor = 0,
                    Quantity = 0,
                    TaxInclusive = true,
                    UnitPrice = 0,
                    Description = "description",
                    Name = "name",
                    Tax = 0,
                    TaxRate = 0,
                },
            ],
            Summary = new()
            {
                Currency = Currency.Aed,
                CustomerCredits = 0,
                CustomerCreditsCurrency = Currency.Aed,
                SettlementAmount = 0,
                SettlementCurrency = Currency.Aed,
                TotalAmount = 0,
                SettlementTax = 0,
                Tax = 0,
            },
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Subscriptions::ImmediateCharge
        {
            EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            LineItems =
            [
                new Subscriptions::LineItemSubscription()
                {
                    ID = "id",
                    Currency = Currency.Aed,
                    ProductID = "product_id",
                    ProrationFactor = 0,
                    Quantity = 0,
                    TaxInclusive = true,
                    UnitPrice = 0,
                    Description = "description",
                    Name = "name",
                    Tax = 0,
                    TaxRate = 0,
                },
            ],
            Summary = new()
            {
                Currency = Currency.Aed,
                CustomerCredits = 0,
                CustomerCreditsCurrency = Currency.Aed,
                SettlementAmount = 0,
                SettlementCurrency = Currency.Aed,
                TotalAmount = 0,
                SettlementTax = 0,
                Tax = 0,
            },
        };

        Subscriptions::ImmediateCharge copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class LineItemTest : TestBase
{
    [Fact]
    public void SubscriptionValidationWorks()
    {
        Subscriptions::LineItem value = new Subscriptions::LineItemSubscription()
        {
            ID = "id",
            Currency = Currency.Aed,
            ProductID = "product_id",
            ProrationFactor = 0,
            Quantity = 0,
            TaxInclusive = true,
            UnitPrice = 0,
            Description = "description",
            Name = "name",
            Tax = 0,
            TaxRate = 0,
        };
        value.Validate();
    }

    [Fact]
    public void AddonValidationWorks()
    {
        Subscriptions::LineItem value = new Subscriptions::LineItemAddon()
        {
            ID = "id",
            Currency = Currency.Aed,
            Name = "name",
            PricingModel = AddonPricingModel.Flat,
            ProrationFactor = 0,
            Quantity = 0,
            TaxCategory = TaxCategory.DigitalProducts,
            TaxInclusive = true,
            TaxRate = 0,
            UnitPrice = 0,
            Description = "description",
            LineTotal = 0,
            PriceBreakdown = new()
            {
                Currency = Currency.Aed,
                Model = AddonPricingModel.Flat,
                Tiers =
                [
                    new()
                    {
                        Amount = 0,
                        Min = 0,
                        Quantity = 0,
                        UnitPrice = 0,
                        Max = 0,
                    },
                ],
            },
            Tax = 0,
        };
        value.Validate();
    }

    [Fact]
    public void MeterValidationWorks()
    {
        Subscriptions::LineItem value = new Subscriptions::Meter()
        {
            ID = "id",
            ChargeableUnits = "chargeable_units",
            Currency = Currency.Aed,
            FreeThreshold = 0,
            Name = "name",
            PricePerUnit = "price_per_unit",
            Subtotal = 0,
            TaxInclusive = true,
            TaxRate = 0,
            UnitsConsumed = "units_consumed",
            Description = "description",
            Tax = 0,
        };
        value.Validate();
    }

    [Fact]
    public void SubscriptionSerializationRoundtripWorks()
    {
        Subscriptions::LineItem value = new Subscriptions::LineItemSubscription()
        {
            ID = "id",
            Currency = Currency.Aed,
            ProductID = "product_id",
            ProrationFactor = 0,
            Quantity = 0,
            TaxInclusive = true,
            UnitPrice = 0,
            Description = "description",
            Name = "name",
            Tax = 0,
            TaxRate = 0,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::LineItem>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AddonSerializationRoundtripWorks()
    {
        Subscriptions::LineItem value = new Subscriptions::LineItemAddon()
        {
            ID = "id",
            Currency = Currency.Aed,
            Name = "name",
            PricingModel = AddonPricingModel.Flat,
            ProrationFactor = 0,
            Quantity = 0,
            TaxCategory = TaxCategory.DigitalProducts,
            TaxInclusive = true,
            TaxRate = 0,
            UnitPrice = 0,
            Description = "description",
            LineTotal = 0,
            PriceBreakdown = new()
            {
                Currency = Currency.Aed,
                Model = AddonPricingModel.Flat,
                Tiers =
                [
                    new()
                    {
                        Amount = 0,
                        Min = 0,
                        Quantity = 0,
                        UnitPrice = 0,
                        Max = 0,
                    },
                ],
            },
            Tax = 0,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::LineItem>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void MeterSerializationRoundtripWorks()
    {
        Subscriptions::LineItem value = new Subscriptions::Meter()
        {
            ID = "id",
            ChargeableUnits = "chargeable_units",
            Currency = Currency.Aed,
            FreeThreshold = 0,
            Name = "name",
            PricePerUnit = "price_per_unit",
            Subtotal = 0,
            TaxInclusive = true,
            TaxRate = 0,
            UnitsConsumed = "units_consumed",
            Description = "description",
            Tax = 0,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::LineItem>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class LineItemSubscriptionTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Subscriptions::LineItemSubscription
        {
            ID = "id",
            Currency = Currency.Aed,
            ProductID = "product_id",
            ProrationFactor = 0,
            Quantity = 0,
            TaxInclusive = true,
            UnitPrice = 0,
            Description = "description",
            Name = "name",
            Tax = 0,
            TaxRate = 0,
        };

        string expectedID = "id";
        ApiEnum<string, Currency> expectedCurrency = Currency.Aed;
        string expectedProductID = "product_id";
        double expectedProrationFactor = 0;
        int expectedQuantity = 0;
        bool expectedTaxInclusive = true;
        JsonElement expectedType = JsonSerializer.SerializeToElement("subscription");
        int expectedUnitPrice = 0;
        string expectedDescription = "description";
        string expectedName = "name";
        int expectedTax = 0;
        double expectedTaxRate = 0;

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedCurrency, model.Currency);
        Assert.Equal(expectedProductID, model.ProductID);
        Assert.Equal(expectedProrationFactor, model.ProrationFactor);
        Assert.Equal(expectedQuantity, model.Quantity);
        Assert.Equal(expectedTaxInclusive, model.TaxInclusive);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
        Assert.Equal(expectedUnitPrice, model.UnitPrice);
        Assert.Equal(expectedDescription, model.Description);
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedTax, model.Tax);
        Assert.Equal(expectedTaxRate, model.TaxRate);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Subscriptions::LineItemSubscription
        {
            ID = "id",
            Currency = Currency.Aed,
            ProductID = "product_id",
            ProrationFactor = 0,
            Quantity = 0,
            TaxInclusive = true,
            UnitPrice = 0,
            Description = "description",
            Name = "name",
            Tax = 0,
            TaxRate = 0,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::LineItemSubscription>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Subscriptions::LineItemSubscription
        {
            ID = "id",
            Currency = Currency.Aed,
            ProductID = "product_id",
            ProrationFactor = 0,
            Quantity = 0,
            TaxInclusive = true,
            UnitPrice = 0,
            Description = "description",
            Name = "name",
            Tax = 0,
            TaxRate = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::LineItemSubscription>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        ApiEnum<string, Currency> expectedCurrency = Currency.Aed;
        string expectedProductID = "product_id";
        double expectedProrationFactor = 0;
        int expectedQuantity = 0;
        bool expectedTaxInclusive = true;
        JsonElement expectedType = JsonSerializer.SerializeToElement("subscription");
        int expectedUnitPrice = 0;
        string expectedDescription = "description";
        string expectedName = "name";
        int expectedTax = 0;
        double expectedTaxRate = 0;

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedCurrency, deserialized.Currency);
        Assert.Equal(expectedProductID, deserialized.ProductID);
        Assert.Equal(expectedProrationFactor, deserialized.ProrationFactor);
        Assert.Equal(expectedQuantity, deserialized.Quantity);
        Assert.Equal(expectedTaxInclusive, deserialized.TaxInclusive);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
        Assert.Equal(expectedUnitPrice, deserialized.UnitPrice);
        Assert.Equal(expectedDescription, deserialized.Description);
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedTax, deserialized.Tax);
        Assert.Equal(expectedTaxRate, deserialized.TaxRate);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Subscriptions::LineItemSubscription
        {
            ID = "id",
            Currency = Currency.Aed,
            ProductID = "product_id",
            ProrationFactor = 0,
            Quantity = 0,
            TaxInclusive = true,
            UnitPrice = 0,
            Description = "description",
            Name = "name",
            Tax = 0,
            TaxRate = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Subscriptions::LineItemSubscription
        {
            ID = "id",
            Currency = Currency.Aed,
            ProductID = "product_id",
            ProrationFactor = 0,
            Quantity = 0,
            TaxInclusive = true,
            UnitPrice = 0,
        };

        Assert.Null(model.Description);
        Assert.False(model.RawData.ContainsKey("description"));
        Assert.Null(model.Name);
        Assert.False(model.RawData.ContainsKey("name"));
        Assert.Null(model.Tax);
        Assert.False(model.RawData.ContainsKey("tax"));
        Assert.Null(model.TaxRate);
        Assert.False(model.RawData.ContainsKey("tax_rate"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Subscriptions::LineItemSubscription
        {
            ID = "id",
            Currency = Currency.Aed,
            ProductID = "product_id",
            ProrationFactor = 0,
            Quantity = 0,
            TaxInclusive = true,
            UnitPrice = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Subscriptions::LineItemSubscription
        {
            ID = "id",
            Currency = Currency.Aed,
            ProductID = "product_id",
            ProrationFactor = 0,
            Quantity = 0,
            TaxInclusive = true,
            UnitPrice = 0,

            Description = null,
            Name = null,
            Tax = null,
            TaxRate = null,
        };

        Assert.Null(model.Description);
        Assert.True(model.RawData.ContainsKey("description"));
        Assert.Null(model.Name);
        Assert.True(model.RawData.ContainsKey("name"));
        Assert.Null(model.Tax);
        Assert.True(model.RawData.ContainsKey("tax"));
        Assert.Null(model.TaxRate);
        Assert.True(model.RawData.ContainsKey("tax_rate"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Subscriptions::LineItemSubscription
        {
            ID = "id",
            Currency = Currency.Aed,
            ProductID = "product_id",
            ProrationFactor = 0,
            Quantity = 0,
            TaxInclusive = true,
            UnitPrice = 0,

            Description = null,
            Name = null,
            Tax = null,
            TaxRate = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Subscriptions::LineItemSubscription
        {
            ID = "id",
            Currency = Currency.Aed,
            ProductID = "product_id",
            ProrationFactor = 0,
            Quantity = 0,
            TaxInclusive = true,
            UnitPrice = 0,
            Description = "description",
            Name = "name",
            Tax = 0,
            TaxRate = 0,
        };

        Subscriptions::LineItemSubscription copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class LineItemAddonTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Subscriptions::LineItemAddon
        {
            ID = "id",
            Currency = Currency.Aed,
            Name = "name",
            PricingModel = AddonPricingModel.Flat,
            ProrationFactor = 0,
            Quantity = 0,
            TaxCategory = TaxCategory.DigitalProducts,
            TaxInclusive = true,
            TaxRate = 0,
            UnitPrice = 0,
            Description = "description",
            LineTotal = 0,
            PriceBreakdown = new()
            {
                Currency = Currency.Aed,
                Model = AddonPricingModel.Flat,
                Tiers =
                [
                    new()
                    {
                        Amount = 0,
                        Min = 0,
                        Quantity = 0,
                        UnitPrice = 0,
                        Max = 0,
                    },
                ],
            },
            Tax = 0,
        };

        string expectedID = "id";
        ApiEnum<string, Currency> expectedCurrency = Currency.Aed;
        string expectedName = "name";
        ApiEnum<string, AddonPricingModel> expectedPricingModel = AddonPricingModel.Flat;
        double expectedProrationFactor = 0;
        int expectedQuantity = 0;
        ApiEnum<string, TaxCategory> expectedTaxCategory = TaxCategory.DigitalProducts;
        bool expectedTaxInclusive = true;
        double expectedTaxRate = 0;
        JsonElement expectedType = JsonSerializer.SerializeToElement("addon");
        int expectedUnitPrice = 0;
        string expectedDescription = "description";
        int expectedLineTotal = 0;
        PriceBreakdown expectedPriceBreakdown = new()
        {
            Currency = Currency.Aed,
            Model = AddonPricingModel.Flat,
            Tiers =
            [
                new()
                {
                    Amount = 0,
                    Min = 0,
                    Quantity = 0,
                    UnitPrice = 0,
                    Max = 0,
                },
            ],
        };
        int expectedTax = 0;

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedCurrency, model.Currency);
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedPricingModel, model.PricingModel);
        Assert.Equal(expectedProrationFactor, model.ProrationFactor);
        Assert.Equal(expectedQuantity, model.Quantity);
        Assert.Equal(expectedTaxCategory, model.TaxCategory);
        Assert.Equal(expectedTaxInclusive, model.TaxInclusive);
        Assert.Equal(expectedTaxRate, model.TaxRate);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
        Assert.Equal(expectedUnitPrice, model.UnitPrice);
        Assert.Equal(expectedDescription, model.Description);
        Assert.Equal(expectedLineTotal, model.LineTotal);
        Assert.Equal(expectedPriceBreakdown, model.PriceBreakdown);
        Assert.Equal(expectedTax, model.Tax);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Subscriptions::LineItemAddon
        {
            ID = "id",
            Currency = Currency.Aed,
            Name = "name",
            PricingModel = AddonPricingModel.Flat,
            ProrationFactor = 0,
            Quantity = 0,
            TaxCategory = TaxCategory.DigitalProducts,
            TaxInclusive = true,
            TaxRate = 0,
            UnitPrice = 0,
            Description = "description",
            LineTotal = 0,
            PriceBreakdown = new()
            {
                Currency = Currency.Aed,
                Model = AddonPricingModel.Flat,
                Tiers =
                [
                    new()
                    {
                        Amount = 0,
                        Min = 0,
                        Quantity = 0,
                        UnitPrice = 0,
                        Max = 0,
                    },
                ],
            },
            Tax = 0,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::LineItemAddon>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Subscriptions::LineItemAddon
        {
            ID = "id",
            Currency = Currency.Aed,
            Name = "name",
            PricingModel = AddonPricingModel.Flat,
            ProrationFactor = 0,
            Quantity = 0,
            TaxCategory = TaxCategory.DigitalProducts,
            TaxInclusive = true,
            TaxRate = 0,
            UnitPrice = 0,
            Description = "description",
            LineTotal = 0,
            PriceBreakdown = new()
            {
                Currency = Currency.Aed,
                Model = AddonPricingModel.Flat,
                Tiers =
                [
                    new()
                    {
                        Amount = 0,
                        Min = 0,
                        Quantity = 0,
                        UnitPrice = 0,
                        Max = 0,
                    },
                ],
            },
            Tax = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::LineItemAddon>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        ApiEnum<string, Currency> expectedCurrency = Currency.Aed;
        string expectedName = "name";
        ApiEnum<string, AddonPricingModel> expectedPricingModel = AddonPricingModel.Flat;
        double expectedProrationFactor = 0;
        int expectedQuantity = 0;
        ApiEnum<string, TaxCategory> expectedTaxCategory = TaxCategory.DigitalProducts;
        bool expectedTaxInclusive = true;
        double expectedTaxRate = 0;
        JsonElement expectedType = JsonSerializer.SerializeToElement("addon");
        int expectedUnitPrice = 0;
        string expectedDescription = "description";
        int expectedLineTotal = 0;
        PriceBreakdown expectedPriceBreakdown = new()
        {
            Currency = Currency.Aed,
            Model = AddonPricingModel.Flat,
            Tiers =
            [
                new()
                {
                    Amount = 0,
                    Min = 0,
                    Quantity = 0,
                    UnitPrice = 0,
                    Max = 0,
                },
            ],
        };
        int expectedTax = 0;

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedCurrency, deserialized.Currency);
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedPricingModel, deserialized.PricingModel);
        Assert.Equal(expectedProrationFactor, deserialized.ProrationFactor);
        Assert.Equal(expectedQuantity, deserialized.Quantity);
        Assert.Equal(expectedTaxCategory, deserialized.TaxCategory);
        Assert.Equal(expectedTaxInclusive, deserialized.TaxInclusive);
        Assert.Equal(expectedTaxRate, deserialized.TaxRate);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
        Assert.Equal(expectedUnitPrice, deserialized.UnitPrice);
        Assert.Equal(expectedDescription, deserialized.Description);
        Assert.Equal(expectedLineTotal, deserialized.LineTotal);
        Assert.Equal(expectedPriceBreakdown, deserialized.PriceBreakdown);
        Assert.Equal(expectedTax, deserialized.Tax);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Subscriptions::LineItemAddon
        {
            ID = "id",
            Currency = Currency.Aed,
            Name = "name",
            PricingModel = AddonPricingModel.Flat,
            ProrationFactor = 0,
            Quantity = 0,
            TaxCategory = TaxCategory.DigitalProducts,
            TaxInclusive = true,
            TaxRate = 0,
            UnitPrice = 0,
            Description = "description",
            LineTotal = 0,
            PriceBreakdown = new()
            {
                Currency = Currency.Aed,
                Model = AddonPricingModel.Flat,
                Tiers =
                [
                    new()
                    {
                        Amount = 0,
                        Min = 0,
                        Quantity = 0,
                        UnitPrice = 0,
                        Max = 0,
                    },
                ],
            },
            Tax = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Subscriptions::LineItemAddon
        {
            ID = "id",
            Currency = Currency.Aed,
            Name = "name",
            PricingModel = AddonPricingModel.Flat,
            ProrationFactor = 0,
            Quantity = 0,
            TaxCategory = TaxCategory.DigitalProducts,
            TaxInclusive = true,
            TaxRate = 0,
            UnitPrice = 0,
        };

        Assert.Null(model.Description);
        Assert.False(model.RawData.ContainsKey("description"));
        Assert.Null(model.LineTotal);
        Assert.False(model.RawData.ContainsKey("line_total"));
        Assert.Null(model.PriceBreakdown);
        Assert.False(model.RawData.ContainsKey("price_breakdown"));
        Assert.Null(model.Tax);
        Assert.False(model.RawData.ContainsKey("tax"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Subscriptions::LineItemAddon
        {
            ID = "id",
            Currency = Currency.Aed,
            Name = "name",
            PricingModel = AddonPricingModel.Flat,
            ProrationFactor = 0,
            Quantity = 0,
            TaxCategory = TaxCategory.DigitalProducts,
            TaxInclusive = true,
            TaxRate = 0,
            UnitPrice = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Subscriptions::LineItemAddon
        {
            ID = "id",
            Currency = Currency.Aed,
            Name = "name",
            PricingModel = AddonPricingModel.Flat,
            ProrationFactor = 0,
            Quantity = 0,
            TaxCategory = TaxCategory.DigitalProducts,
            TaxInclusive = true,
            TaxRate = 0,
            UnitPrice = 0,

            Description = null,
            LineTotal = null,
            PriceBreakdown = null,
            Tax = null,
        };

        Assert.Null(model.Description);
        Assert.True(model.RawData.ContainsKey("description"));
        Assert.Null(model.LineTotal);
        Assert.True(model.RawData.ContainsKey("line_total"));
        Assert.Null(model.PriceBreakdown);
        Assert.True(model.RawData.ContainsKey("price_breakdown"));
        Assert.Null(model.Tax);
        Assert.True(model.RawData.ContainsKey("tax"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Subscriptions::LineItemAddon
        {
            ID = "id",
            Currency = Currency.Aed,
            Name = "name",
            PricingModel = AddonPricingModel.Flat,
            ProrationFactor = 0,
            Quantity = 0,
            TaxCategory = TaxCategory.DigitalProducts,
            TaxInclusive = true,
            TaxRate = 0,
            UnitPrice = 0,

            Description = null,
            LineTotal = null,
            PriceBreakdown = null,
            Tax = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Subscriptions::LineItemAddon
        {
            ID = "id",
            Currency = Currency.Aed,
            Name = "name",
            PricingModel = AddonPricingModel.Flat,
            ProrationFactor = 0,
            Quantity = 0,
            TaxCategory = TaxCategory.DigitalProducts,
            TaxInclusive = true,
            TaxRate = 0,
            UnitPrice = 0,
            Description = "description",
            LineTotal = 0,
            PriceBreakdown = new()
            {
                Currency = Currency.Aed,
                Model = AddonPricingModel.Flat,
                Tiers =
                [
                    new()
                    {
                        Amount = 0,
                        Min = 0,
                        Quantity = 0,
                        UnitPrice = 0,
                        Max = 0,
                    },
                ],
            },
            Tax = 0,
        };

        Subscriptions::LineItemAddon copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class MeterTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Subscriptions::Meter
        {
            ID = "id",
            ChargeableUnits = "chargeable_units",
            Currency = Currency.Aed,
            FreeThreshold = 0,
            Name = "name",
            PricePerUnit = "price_per_unit",
            Subtotal = 0,
            TaxInclusive = true,
            TaxRate = 0,
            UnitsConsumed = "units_consumed",
            Description = "description",
            Tax = 0,
        };

        string expectedID = "id";
        string expectedChargeableUnits = "chargeable_units";
        ApiEnum<string, Currency> expectedCurrency = Currency.Aed;
        long expectedFreeThreshold = 0;
        string expectedName = "name";
        string expectedPricePerUnit = "price_per_unit";
        int expectedSubtotal = 0;
        bool expectedTaxInclusive = true;
        double expectedTaxRate = 0;
        JsonElement expectedType = JsonSerializer.SerializeToElement("meter");
        string expectedUnitsConsumed = "units_consumed";
        string expectedDescription = "description";
        int expectedTax = 0;

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedChargeableUnits, model.ChargeableUnits);
        Assert.Equal(expectedCurrency, model.Currency);
        Assert.Equal(expectedFreeThreshold, model.FreeThreshold);
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedPricePerUnit, model.PricePerUnit);
        Assert.Equal(expectedSubtotal, model.Subtotal);
        Assert.Equal(expectedTaxInclusive, model.TaxInclusive);
        Assert.Equal(expectedTaxRate, model.TaxRate);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
        Assert.Equal(expectedUnitsConsumed, model.UnitsConsumed);
        Assert.Equal(expectedDescription, model.Description);
        Assert.Equal(expectedTax, model.Tax);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Subscriptions::Meter
        {
            ID = "id",
            ChargeableUnits = "chargeable_units",
            Currency = Currency.Aed,
            FreeThreshold = 0,
            Name = "name",
            PricePerUnit = "price_per_unit",
            Subtotal = 0,
            TaxInclusive = true,
            TaxRate = 0,
            UnitsConsumed = "units_consumed",
            Description = "description",
            Tax = 0,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::Meter>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Subscriptions::Meter
        {
            ID = "id",
            ChargeableUnits = "chargeable_units",
            Currency = Currency.Aed,
            FreeThreshold = 0,
            Name = "name",
            PricePerUnit = "price_per_unit",
            Subtotal = 0,
            TaxInclusive = true,
            TaxRate = 0,
            UnitsConsumed = "units_consumed",
            Description = "description",
            Tax = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::Meter>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        string expectedChargeableUnits = "chargeable_units";
        ApiEnum<string, Currency> expectedCurrency = Currency.Aed;
        long expectedFreeThreshold = 0;
        string expectedName = "name";
        string expectedPricePerUnit = "price_per_unit";
        int expectedSubtotal = 0;
        bool expectedTaxInclusive = true;
        double expectedTaxRate = 0;
        JsonElement expectedType = JsonSerializer.SerializeToElement("meter");
        string expectedUnitsConsumed = "units_consumed";
        string expectedDescription = "description";
        int expectedTax = 0;

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedChargeableUnits, deserialized.ChargeableUnits);
        Assert.Equal(expectedCurrency, deserialized.Currency);
        Assert.Equal(expectedFreeThreshold, deserialized.FreeThreshold);
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedPricePerUnit, deserialized.PricePerUnit);
        Assert.Equal(expectedSubtotal, deserialized.Subtotal);
        Assert.Equal(expectedTaxInclusive, deserialized.TaxInclusive);
        Assert.Equal(expectedTaxRate, deserialized.TaxRate);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
        Assert.Equal(expectedUnitsConsumed, deserialized.UnitsConsumed);
        Assert.Equal(expectedDescription, deserialized.Description);
        Assert.Equal(expectedTax, deserialized.Tax);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Subscriptions::Meter
        {
            ID = "id",
            ChargeableUnits = "chargeable_units",
            Currency = Currency.Aed,
            FreeThreshold = 0,
            Name = "name",
            PricePerUnit = "price_per_unit",
            Subtotal = 0,
            TaxInclusive = true,
            TaxRate = 0,
            UnitsConsumed = "units_consumed",
            Description = "description",
            Tax = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Subscriptions::Meter
        {
            ID = "id",
            ChargeableUnits = "chargeable_units",
            Currency = Currency.Aed,
            FreeThreshold = 0,
            Name = "name",
            PricePerUnit = "price_per_unit",
            Subtotal = 0,
            TaxInclusive = true,
            TaxRate = 0,
            UnitsConsumed = "units_consumed",
        };

        Assert.Null(model.Description);
        Assert.False(model.RawData.ContainsKey("description"));
        Assert.Null(model.Tax);
        Assert.False(model.RawData.ContainsKey("tax"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Subscriptions::Meter
        {
            ID = "id",
            ChargeableUnits = "chargeable_units",
            Currency = Currency.Aed,
            FreeThreshold = 0,
            Name = "name",
            PricePerUnit = "price_per_unit",
            Subtotal = 0,
            TaxInclusive = true,
            TaxRate = 0,
            UnitsConsumed = "units_consumed",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Subscriptions::Meter
        {
            ID = "id",
            ChargeableUnits = "chargeable_units",
            Currency = Currency.Aed,
            FreeThreshold = 0,
            Name = "name",
            PricePerUnit = "price_per_unit",
            Subtotal = 0,
            TaxInclusive = true,
            TaxRate = 0,
            UnitsConsumed = "units_consumed",

            Description = null,
            Tax = null,
        };

        Assert.Null(model.Description);
        Assert.True(model.RawData.ContainsKey("description"));
        Assert.Null(model.Tax);
        Assert.True(model.RawData.ContainsKey("tax"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Subscriptions::Meter
        {
            ID = "id",
            ChargeableUnits = "chargeable_units",
            Currency = Currency.Aed,
            FreeThreshold = 0,
            Name = "name",
            PricePerUnit = "price_per_unit",
            Subtotal = 0,
            TaxInclusive = true,
            TaxRate = 0,
            UnitsConsumed = "units_consumed",

            Description = null,
            Tax = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Subscriptions::Meter
        {
            ID = "id",
            ChargeableUnits = "chargeable_units",
            Currency = Currency.Aed,
            FreeThreshold = 0,
            Name = "name",
            PricePerUnit = "price_per_unit",
            Subtotal = 0,
            TaxInclusive = true,
            TaxRate = 0,
            UnitsConsumed = "units_consumed",
            Description = "description",
            Tax = 0,
        };

        Subscriptions::Meter copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class SummaryTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Subscriptions::Summary
        {
            Currency = Currency.Aed,
            CustomerCredits = 0,
            CustomerCreditsCurrency = Currency.Aed,
            SettlementAmount = 0,
            SettlementCurrency = Currency.Aed,
            TotalAmount = 0,
            SettlementTax = 0,
            Tax = 0,
        };

        ApiEnum<string, Currency> expectedCurrency = Currency.Aed;
        long expectedCustomerCredits = 0;
        ApiEnum<string, Currency> expectedCustomerCreditsCurrency = Currency.Aed;
        int expectedSettlementAmount = 0;
        ApiEnum<string, Currency> expectedSettlementCurrency = Currency.Aed;
        int expectedTotalAmount = 0;
        int expectedSettlementTax = 0;
        int expectedTax = 0;

        Assert.Equal(expectedCurrency, model.Currency);
        Assert.Equal(expectedCustomerCredits, model.CustomerCredits);
        Assert.Equal(expectedCustomerCreditsCurrency, model.CustomerCreditsCurrency);
        Assert.Equal(expectedSettlementAmount, model.SettlementAmount);
        Assert.Equal(expectedSettlementCurrency, model.SettlementCurrency);
        Assert.Equal(expectedTotalAmount, model.TotalAmount);
        Assert.Equal(expectedSettlementTax, model.SettlementTax);
        Assert.Equal(expectedTax, model.Tax);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Subscriptions::Summary
        {
            Currency = Currency.Aed,
            CustomerCredits = 0,
            CustomerCreditsCurrency = Currency.Aed,
            SettlementAmount = 0,
            SettlementCurrency = Currency.Aed,
            TotalAmount = 0,
            SettlementTax = 0,
            Tax = 0,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::Summary>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Subscriptions::Summary
        {
            Currency = Currency.Aed,
            CustomerCredits = 0,
            CustomerCreditsCurrency = Currency.Aed,
            SettlementAmount = 0,
            SettlementCurrency = Currency.Aed,
            TotalAmount = 0,
            SettlementTax = 0,
            Tax = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscriptions::Summary>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        ApiEnum<string, Currency> expectedCurrency = Currency.Aed;
        long expectedCustomerCredits = 0;
        ApiEnum<string, Currency> expectedCustomerCreditsCurrency = Currency.Aed;
        int expectedSettlementAmount = 0;
        ApiEnum<string, Currency> expectedSettlementCurrency = Currency.Aed;
        int expectedTotalAmount = 0;
        int expectedSettlementTax = 0;
        int expectedTax = 0;

        Assert.Equal(expectedCurrency, deserialized.Currency);
        Assert.Equal(expectedCustomerCredits, deserialized.CustomerCredits);
        Assert.Equal(expectedCustomerCreditsCurrency, deserialized.CustomerCreditsCurrency);
        Assert.Equal(expectedSettlementAmount, deserialized.SettlementAmount);
        Assert.Equal(expectedSettlementCurrency, deserialized.SettlementCurrency);
        Assert.Equal(expectedTotalAmount, deserialized.TotalAmount);
        Assert.Equal(expectedSettlementTax, deserialized.SettlementTax);
        Assert.Equal(expectedTax, deserialized.Tax);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Subscriptions::Summary
        {
            Currency = Currency.Aed,
            CustomerCredits = 0,
            CustomerCreditsCurrency = Currency.Aed,
            SettlementAmount = 0,
            SettlementCurrency = Currency.Aed,
            TotalAmount = 0,
            SettlementTax = 0,
            Tax = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Subscriptions::Summary
        {
            Currency = Currency.Aed,
            CustomerCredits = 0,
            CustomerCreditsCurrency = Currency.Aed,
            SettlementAmount = 0,
            SettlementCurrency = Currency.Aed,
            TotalAmount = 0,
        };

        Assert.Null(model.SettlementTax);
        Assert.False(model.RawData.ContainsKey("settlement_tax"));
        Assert.Null(model.Tax);
        Assert.False(model.RawData.ContainsKey("tax"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Subscriptions::Summary
        {
            Currency = Currency.Aed,
            CustomerCredits = 0,
            CustomerCreditsCurrency = Currency.Aed,
            SettlementAmount = 0,
            SettlementCurrency = Currency.Aed,
            TotalAmount = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Subscriptions::Summary
        {
            Currency = Currency.Aed,
            CustomerCredits = 0,
            CustomerCreditsCurrency = Currency.Aed,
            SettlementAmount = 0,
            SettlementCurrency = Currency.Aed,
            TotalAmount = 0,

            SettlementTax = null,
            Tax = null,
        };

        Assert.Null(model.SettlementTax);
        Assert.True(model.RawData.ContainsKey("settlement_tax"));
        Assert.Null(model.Tax);
        Assert.True(model.RawData.ContainsKey("tax"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Subscriptions::Summary
        {
            Currency = Currency.Aed,
            CustomerCredits = 0,
            CustomerCreditsCurrency = Currency.Aed,
            SettlementAmount = 0,
            SettlementCurrency = Currency.Aed,
            TotalAmount = 0,

            SettlementTax = null,
            Tax = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Subscriptions::Summary
        {
            Currency = Currency.Aed,
            CustomerCredits = 0,
            CustomerCreditsCurrency = Currency.Aed,
            SettlementAmount = 0,
            SettlementCurrency = Currency.Aed,
            TotalAmount = 0,
            SettlementTax = 0,
            Tax = 0,
        };

        Subscriptions::Summary copied = new(model);

        Assert.Equal(model, copied);
    }
}
