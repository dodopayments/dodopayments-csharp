using System;
using System.Collections.Generic;
using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.Addons;
using DodoPayments.Client.Models.CheckoutSessions;
using DodoPayments.Client.Models.Discounts;
using DodoPayments.Client.Models.Misc;
using Subscriptions = DodoPayments.Client.Models.Subscriptions;

namespace DodoPayments.Client.Tests.Models.CheckoutSessions;

public class CheckoutSessionPreviewResponseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CheckoutSessionPreviewResponse
        {
            BillingCountry = CountryCode.Af,
            Currency = Currency.Aed,
            CurrentBreakup = new()
            {
                Discount = 0,
                Subtotal = 0,
                TotalAmount = 0,
                Tax = 0,
            },
            IsByop = true,
            PaymentMethodRequired = true,
            ProductCart =
            [
                new()
                {
                    CreditEntitlements =
                    [
                        new()
                        {
                            CreditEntitlementID = "credit_entitlement_id",
                            CreditEntitlementName = "credit_entitlement_name",
                            CreditEntitlementUnit = "credit_entitlement_unit",
                            CreditsAmount = "credits_amount",
                            Overage = new() { Currency = Currency.Aed, PricePerUnit = "2" },
                        },
                    ],
                    Currency = Currency.Aed,
                    DiscountedPrice = 0,
                    IsSubscription = true,
                    IsUsageBased = true,
                    Meters =
                    [
                        new()
                        {
                            MeasurementUnit = "measurement_unit",
                            Name = "name",
                            PricePerUnit = "10.50",
                            CreditEntitlementID = "credit_entitlement_id",
                            Description = "description",
                            FreeThreshold = 0,
                            MeterUnitsPerCredit = "1",
                        },
                    ],
                    OgCurrency = Currency.Aed,
                    OgPrice = 0,
                    ProductID = "product_id",
                    Quantity = 0,
                    TaxCategory = TaxCategory.DigitalProducts,
                    TaxInclusive = true,
                    TaxRate = 0,
                    Addons =
                    [
                        new()
                        {
                            AddonID = "addon_id",
                            Currency = Currency.Aed,
                            DiscountedPrice = 0,
                            MaxQuantityReached = true,
                            Name = "name",
                            OgCurrency = Currency.Aed,
                            OgPrice = 0,
                            PricingModel = AddonPricingModel.Flat,
                            Quantity = 0,
                            SingleQuantityPrice = 0,
                            TaxCategory = TaxCategory.DigitalProducts,
                            TaxInclusive = true,
                            TaxRate = 0,
                            AppliedDiscounts =
                            [
                                new()
                                {
                                    Amount = 0,
                                    AmountSaved = 0,
                                    Code = "code",
                                    DiscountID = "discount_id",
                                    Type = DiscountType.Flat,
                                    Cycles = 0,
                                },
                            ],
                            BillingStartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Description = "description",
                            DiscountAmount = 0,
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
                        },
                    ],
                    AppliedDiscounts =
                    [
                        new()
                        {
                            Amount = 0,
                            AmountSaved = 0,
                            Code = "code",
                            DiscountID = "discount_id",
                            Type = DiscountType.Flat,
                            Cycles = 0,
                        },
                    ],
                    Description = "description",
                    DiscountAmount = 0,
                    DiscountCycle = 0,
                    MonthlyEquivalent = 0,
                    Name = "name",
                    StackedDiscountBps = 0,
                    Tax = 0,
                },
            ],
            TotalPrice = 0,
            DiscountCoverage = [new() { Code = "code", Covers = Covers.All }],
            DiscountHolds =
            [
                new()
                {
                    Code = "code",
                    DiscountID = "discount_id",
                    TimesReserved = 0,
                    TimesUsed = 0,
                    UsageLimit = 0,
                },
            ],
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
            NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            RecurringBreakup = new()
            {
                Discount = 0,
                Subtotal = 0,
                TotalAmount = 0,
                Tax = 0,
            },
            Subscriptions =
            [
                new()
                {
                    AmountDueNow = 0,
                    ProductID = "product_id",
                    RecurringAmount = 0,
                    DiscountCoverage = [new() { Code = "code", Covers = Covers.All }],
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
                    NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    RecurringTax = 0,
                    TaxDueNow = 0,
                    TrialPeriodDays = 0,
                },
            ],
            TaxIDBusinessName = "tax_id_business_name",
            TaxIDErrMsg = "tax_id_err_msg",
            TaxIDFormatName = "tax_id_format_name",
            TotalTax = 0,
            TrialAmount = 0,
            TrialPeriodDays = 0,
        };

        ApiEnum<string, CountryCode> expectedBillingCountry = CountryCode.Af;
        ApiEnum<string, Currency> expectedCurrency = Currency.Aed;
        CurrentBreakup expectedCurrentBreakup = new()
        {
            Discount = 0,
            Subtotal = 0,
            TotalAmount = 0,
            Tax = 0,
        };
        bool expectedIsByop = true;
        bool expectedPaymentMethodRequired = true;
        List<ProductCart> expectedProductCart =
        [
            new()
            {
                CreditEntitlements =
                [
                    new()
                    {
                        CreditEntitlementID = "credit_entitlement_id",
                        CreditEntitlementName = "credit_entitlement_name",
                        CreditEntitlementUnit = "credit_entitlement_unit",
                        CreditsAmount = "credits_amount",
                        Overage = new() { Currency = Currency.Aed, PricePerUnit = "2" },
                    },
                ],
                Currency = Currency.Aed,
                DiscountedPrice = 0,
                IsSubscription = true,
                IsUsageBased = true,
                Meters =
                [
                    new()
                    {
                        MeasurementUnit = "measurement_unit",
                        Name = "name",
                        PricePerUnit = "10.50",
                        CreditEntitlementID = "credit_entitlement_id",
                        Description = "description",
                        FreeThreshold = 0,
                        MeterUnitsPerCredit = "1",
                    },
                ],
                OgCurrency = Currency.Aed,
                OgPrice = 0,
                ProductID = "product_id",
                Quantity = 0,
                TaxCategory = TaxCategory.DigitalProducts,
                TaxInclusive = true,
                TaxRate = 0,
                Addons =
                [
                    new()
                    {
                        AddonID = "addon_id",
                        Currency = Currency.Aed,
                        DiscountedPrice = 0,
                        MaxQuantityReached = true,
                        Name = "name",
                        OgCurrency = Currency.Aed,
                        OgPrice = 0,
                        PricingModel = AddonPricingModel.Flat,
                        Quantity = 0,
                        SingleQuantityPrice = 0,
                        TaxCategory = TaxCategory.DigitalProducts,
                        TaxInclusive = true,
                        TaxRate = 0,
                        AppliedDiscounts =
                        [
                            new()
                            {
                                Amount = 0,
                                AmountSaved = 0,
                                Code = "code",
                                DiscountID = "discount_id",
                                Type = DiscountType.Flat,
                                Cycles = 0,
                            },
                        ],
                        BillingStartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Description = "description",
                        DiscountAmount = 0,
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
                    },
                ],
                AppliedDiscounts =
                [
                    new()
                    {
                        Amount = 0,
                        AmountSaved = 0,
                        Code = "code",
                        DiscountID = "discount_id",
                        Type = DiscountType.Flat,
                        Cycles = 0,
                    },
                ],
                Description = "description",
                DiscountAmount = 0,
                DiscountCycle = 0,
                MonthlyEquivalent = 0,
                Name = "name",
                StackedDiscountBps = 0,
                Tax = 0,
            },
        ];
        int expectedTotalPrice = 0;
        List<DiscountCoverage> expectedDiscountCoverage =
        [
            new() { Code = "code", Covers = Covers.All },
        ];
        List<DiscountHold> expectedDiscountHolds =
        [
            new()
            {
                Code = "code",
                DiscountID = "discount_id",
                TimesReserved = 0,
                TimesUsed = 0,
                UsageLimit = 0,
            },
        ];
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
        DateTimeOffset expectedNextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        RecurringBreakup expectedRecurringBreakup = new()
        {
            Discount = 0,
            Subtotal = 0,
            TotalAmount = 0,
            Tax = 0,
        };
        List<Subscription> expectedSubscriptions =
        [
            new()
            {
                AmountDueNow = 0,
                ProductID = "product_id",
                RecurringAmount = 0,
                DiscountCoverage = [new() { Code = "code", Covers = Covers.All }],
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
                NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                RecurringTax = 0,
                TaxDueNow = 0,
                TrialPeriodDays = 0,
            },
        ];
        string expectedTaxIDBusinessName = "tax_id_business_name";
        string expectedTaxIDErrMsg = "tax_id_err_msg";
        string expectedTaxIDFormatName = "tax_id_format_name";
        int expectedTotalTax = 0;
        int expectedTrialAmount = 0;
        int expectedTrialPeriodDays = 0;

        Assert.Equal(expectedBillingCountry, model.BillingCountry);
        Assert.Equal(expectedCurrency, model.Currency);
        Assert.Equal(expectedCurrentBreakup, model.CurrentBreakup);
        Assert.Equal(expectedIsByop, model.IsByop);
        Assert.Equal(expectedPaymentMethodRequired, model.PaymentMethodRequired);
        Assert.Equal(expectedProductCart.Count, model.ProductCart.Count);
        for (int i = 0; i < expectedProductCart.Count; i++)
        {
            Assert.Equal(expectedProductCart[i], model.ProductCart[i]);
        }
        Assert.Equal(expectedTotalPrice, model.TotalPrice);
        Assert.NotNull(model.DiscountCoverage);
        Assert.Equal(expectedDiscountCoverage.Count, model.DiscountCoverage.Count);
        for (int i = 0; i < expectedDiscountCoverage.Count; i++)
        {
            Assert.Equal(expectedDiscountCoverage[i], model.DiscountCoverage[i]);
        }
        Assert.NotNull(model.DiscountHolds);
        Assert.Equal(expectedDiscountHolds.Count, model.DiscountHolds.Count);
        for (int i = 0; i < expectedDiscountHolds.Count; i++)
        {
            Assert.Equal(expectedDiscountHolds[i], model.DiscountHolds[i]);
        }
        Assert.NotNull(model.FuturePayments);
        Assert.Equal(expectedFuturePayments.Count, model.FuturePayments.Count);
        for (int i = 0; i < expectedFuturePayments.Count; i++)
        {
            Assert.Equal(expectedFuturePayments[i], model.FuturePayments[i]);
        }
        Assert.Equal(expectedNextBillingDate, model.NextBillingDate);
        Assert.Equal(expectedRecurringBreakup, model.RecurringBreakup);
        Assert.NotNull(model.Subscriptions);
        Assert.Equal(expectedSubscriptions.Count, model.Subscriptions.Count);
        for (int i = 0; i < expectedSubscriptions.Count; i++)
        {
            Assert.Equal(expectedSubscriptions[i], model.Subscriptions[i]);
        }
        Assert.Equal(expectedTaxIDBusinessName, model.TaxIDBusinessName);
        Assert.Equal(expectedTaxIDErrMsg, model.TaxIDErrMsg);
        Assert.Equal(expectedTaxIDFormatName, model.TaxIDFormatName);
        Assert.Equal(expectedTotalTax, model.TotalTax);
        Assert.Equal(expectedTrialAmount, model.TrialAmount);
        Assert.Equal(expectedTrialPeriodDays, model.TrialPeriodDays);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CheckoutSessionPreviewResponse
        {
            BillingCountry = CountryCode.Af,
            Currency = Currency.Aed,
            CurrentBreakup = new()
            {
                Discount = 0,
                Subtotal = 0,
                TotalAmount = 0,
                Tax = 0,
            },
            IsByop = true,
            PaymentMethodRequired = true,
            ProductCart =
            [
                new()
                {
                    CreditEntitlements =
                    [
                        new()
                        {
                            CreditEntitlementID = "credit_entitlement_id",
                            CreditEntitlementName = "credit_entitlement_name",
                            CreditEntitlementUnit = "credit_entitlement_unit",
                            CreditsAmount = "credits_amount",
                            Overage = new() { Currency = Currency.Aed, PricePerUnit = "2" },
                        },
                    ],
                    Currency = Currency.Aed,
                    DiscountedPrice = 0,
                    IsSubscription = true,
                    IsUsageBased = true,
                    Meters =
                    [
                        new()
                        {
                            MeasurementUnit = "measurement_unit",
                            Name = "name",
                            PricePerUnit = "10.50",
                            CreditEntitlementID = "credit_entitlement_id",
                            Description = "description",
                            FreeThreshold = 0,
                            MeterUnitsPerCredit = "1",
                        },
                    ],
                    OgCurrency = Currency.Aed,
                    OgPrice = 0,
                    ProductID = "product_id",
                    Quantity = 0,
                    TaxCategory = TaxCategory.DigitalProducts,
                    TaxInclusive = true,
                    TaxRate = 0,
                    Addons =
                    [
                        new()
                        {
                            AddonID = "addon_id",
                            Currency = Currency.Aed,
                            DiscountedPrice = 0,
                            MaxQuantityReached = true,
                            Name = "name",
                            OgCurrency = Currency.Aed,
                            OgPrice = 0,
                            PricingModel = AddonPricingModel.Flat,
                            Quantity = 0,
                            SingleQuantityPrice = 0,
                            TaxCategory = TaxCategory.DigitalProducts,
                            TaxInclusive = true,
                            TaxRate = 0,
                            AppliedDiscounts =
                            [
                                new()
                                {
                                    Amount = 0,
                                    AmountSaved = 0,
                                    Code = "code",
                                    DiscountID = "discount_id",
                                    Type = DiscountType.Flat,
                                    Cycles = 0,
                                },
                            ],
                            BillingStartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Description = "description",
                            DiscountAmount = 0,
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
                        },
                    ],
                    AppliedDiscounts =
                    [
                        new()
                        {
                            Amount = 0,
                            AmountSaved = 0,
                            Code = "code",
                            DiscountID = "discount_id",
                            Type = DiscountType.Flat,
                            Cycles = 0,
                        },
                    ],
                    Description = "description",
                    DiscountAmount = 0,
                    DiscountCycle = 0,
                    MonthlyEquivalent = 0,
                    Name = "name",
                    StackedDiscountBps = 0,
                    Tax = 0,
                },
            ],
            TotalPrice = 0,
            DiscountCoverage = [new() { Code = "code", Covers = Covers.All }],
            DiscountHolds =
            [
                new()
                {
                    Code = "code",
                    DiscountID = "discount_id",
                    TimesReserved = 0,
                    TimesUsed = 0,
                    UsageLimit = 0,
                },
            ],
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
            NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            RecurringBreakup = new()
            {
                Discount = 0,
                Subtotal = 0,
                TotalAmount = 0,
                Tax = 0,
            },
            Subscriptions =
            [
                new()
                {
                    AmountDueNow = 0,
                    ProductID = "product_id",
                    RecurringAmount = 0,
                    DiscountCoverage = [new() { Code = "code", Covers = Covers.All }],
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
                    NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    RecurringTax = 0,
                    TaxDueNow = 0,
                    TrialPeriodDays = 0,
                },
            ],
            TaxIDBusinessName = "tax_id_business_name",
            TaxIDErrMsg = "tax_id_err_msg",
            TaxIDFormatName = "tax_id_format_name",
            TotalTax = 0,
            TrialAmount = 0,
            TrialPeriodDays = 0,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CheckoutSessionPreviewResponse>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CheckoutSessionPreviewResponse
        {
            BillingCountry = CountryCode.Af,
            Currency = Currency.Aed,
            CurrentBreakup = new()
            {
                Discount = 0,
                Subtotal = 0,
                TotalAmount = 0,
                Tax = 0,
            },
            IsByop = true,
            PaymentMethodRequired = true,
            ProductCart =
            [
                new()
                {
                    CreditEntitlements =
                    [
                        new()
                        {
                            CreditEntitlementID = "credit_entitlement_id",
                            CreditEntitlementName = "credit_entitlement_name",
                            CreditEntitlementUnit = "credit_entitlement_unit",
                            CreditsAmount = "credits_amount",
                            Overage = new() { Currency = Currency.Aed, PricePerUnit = "2" },
                        },
                    ],
                    Currency = Currency.Aed,
                    DiscountedPrice = 0,
                    IsSubscription = true,
                    IsUsageBased = true,
                    Meters =
                    [
                        new()
                        {
                            MeasurementUnit = "measurement_unit",
                            Name = "name",
                            PricePerUnit = "10.50",
                            CreditEntitlementID = "credit_entitlement_id",
                            Description = "description",
                            FreeThreshold = 0,
                            MeterUnitsPerCredit = "1",
                        },
                    ],
                    OgCurrency = Currency.Aed,
                    OgPrice = 0,
                    ProductID = "product_id",
                    Quantity = 0,
                    TaxCategory = TaxCategory.DigitalProducts,
                    TaxInclusive = true,
                    TaxRate = 0,
                    Addons =
                    [
                        new()
                        {
                            AddonID = "addon_id",
                            Currency = Currency.Aed,
                            DiscountedPrice = 0,
                            MaxQuantityReached = true,
                            Name = "name",
                            OgCurrency = Currency.Aed,
                            OgPrice = 0,
                            PricingModel = AddonPricingModel.Flat,
                            Quantity = 0,
                            SingleQuantityPrice = 0,
                            TaxCategory = TaxCategory.DigitalProducts,
                            TaxInclusive = true,
                            TaxRate = 0,
                            AppliedDiscounts =
                            [
                                new()
                                {
                                    Amount = 0,
                                    AmountSaved = 0,
                                    Code = "code",
                                    DiscountID = "discount_id",
                                    Type = DiscountType.Flat,
                                    Cycles = 0,
                                },
                            ],
                            BillingStartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Description = "description",
                            DiscountAmount = 0,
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
                        },
                    ],
                    AppliedDiscounts =
                    [
                        new()
                        {
                            Amount = 0,
                            AmountSaved = 0,
                            Code = "code",
                            DiscountID = "discount_id",
                            Type = DiscountType.Flat,
                            Cycles = 0,
                        },
                    ],
                    Description = "description",
                    DiscountAmount = 0,
                    DiscountCycle = 0,
                    MonthlyEquivalent = 0,
                    Name = "name",
                    StackedDiscountBps = 0,
                    Tax = 0,
                },
            ],
            TotalPrice = 0,
            DiscountCoverage = [new() { Code = "code", Covers = Covers.All }],
            DiscountHolds =
            [
                new()
                {
                    Code = "code",
                    DiscountID = "discount_id",
                    TimesReserved = 0,
                    TimesUsed = 0,
                    UsageLimit = 0,
                },
            ],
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
            NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            RecurringBreakup = new()
            {
                Discount = 0,
                Subtotal = 0,
                TotalAmount = 0,
                Tax = 0,
            },
            Subscriptions =
            [
                new()
                {
                    AmountDueNow = 0,
                    ProductID = "product_id",
                    RecurringAmount = 0,
                    DiscountCoverage = [new() { Code = "code", Covers = Covers.All }],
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
                    NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    RecurringTax = 0,
                    TaxDueNow = 0,
                    TrialPeriodDays = 0,
                },
            ],
            TaxIDBusinessName = "tax_id_business_name",
            TaxIDErrMsg = "tax_id_err_msg",
            TaxIDFormatName = "tax_id_format_name",
            TotalTax = 0,
            TrialAmount = 0,
            TrialPeriodDays = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CheckoutSessionPreviewResponse>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        ApiEnum<string, CountryCode> expectedBillingCountry = CountryCode.Af;
        ApiEnum<string, Currency> expectedCurrency = Currency.Aed;
        CurrentBreakup expectedCurrentBreakup = new()
        {
            Discount = 0,
            Subtotal = 0,
            TotalAmount = 0,
            Tax = 0,
        };
        bool expectedIsByop = true;
        bool expectedPaymentMethodRequired = true;
        List<ProductCart> expectedProductCart =
        [
            new()
            {
                CreditEntitlements =
                [
                    new()
                    {
                        CreditEntitlementID = "credit_entitlement_id",
                        CreditEntitlementName = "credit_entitlement_name",
                        CreditEntitlementUnit = "credit_entitlement_unit",
                        CreditsAmount = "credits_amount",
                        Overage = new() { Currency = Currency.Aed, PricePerUnit = "2" },
                    },
                ],
                Currency = Currency.Aed,
                DiscountedPrice = 0,
                IsSubscription = true,
                IsUsageBased = true,
                Meters =
                [
                    new()
                    {
                        MeasurementUnit = "measurement_unit",
                        Name = "name",
                        PricePerUnit = "10.50",
                        CreditEntitlementID = "credit_entitlement_id",
                        Description = "description",
                        FreeThreshold = 0,
                        MeterUnitsPerCredit = "1",
                    },
                ],
                OgCurrency = Currency.Aed,
                OgPrice = 0,
                ProductID = "product_id",
                Quantity = 0,
                TaxCategory = TaxCategory.DigitalProducts,
                TaxInclusive = true,
                TaxRate = 0,
                Addons =
                [
                    new()
                    {
                        AddonID = "addon_id",
                        Currency = Currency.Aed,
                        DiscountedPrice = 0,
                        MaxQuantityReached = true,
                        Name = "name",
                        OgCurrency = Currency.Aed,
                        OgPrice = 0,
                        PricingModel = AddonPricingModel.Flat,
                        Quantity = 0,
                        SingleQuantityPrice = 0,
                        TaxCategory = TaxCategory.DigitalProducts,
                        TaxInclusive = true,
                        TaxRate = 0,
                        AppliedDiscounts =
                        [
                            new()
                            {
                                Amount = 0,
                                AmountSaved = 0,
                                Code = "code",
                                DiscountID = "discount_id",
                                Type = DiscountType.Flat,
                                Cycles = 0,
                            },
                        ],
                        BillingStartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Description = "description",
                        DiscountAmount = 0,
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
                    },
                ],
                AppliedDiscounts =
                [
                    new()
                    {
                        Amount = 0,
                        AmountSaved = 0,
                        Code = "code",
                        DiscountID = "discount_id",
                        Type = DiscountType.Flat,
                        Cycles = 0,
                    },
                ],
                Description = "description",
                DiscountAmount = 0,
                DiscountCycle = 0,
                MonthlyEquivalent = 0,
                Name = "name",
                StackedDiscountBps = 0,
                Tax = 0,
            },
        ];
        int expectedTotalPrice = 0;
        List<DiscountCoverage> expectedDiscountCoverage =
        [
            new() { Code = "code", Covers = Covers.All },
        ];
        List<DiscountHold> expectedDiscountHolds =
        [
            new()
            {
                Code = "code",
                DiscountID = "discount_id",
                TimesReserved = 0,
                TimesUsed = 0,
                UsageLimit = 0,
            },
        ];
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
        DateTimeOffset expectedNextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        RecurringBreakup expectedRecurringBreakup = new()
        {
            Discount = 0,
            Subtotal = 0,
            TotalAmount = 0,
            Tax = 0,
        };
        List<Subscription> expectedSubscriptions =
        [
            new()
            {
                AmountDueNow = 0,
                ProductID = "product_id",
                RecurringAmount = 0,
                DiscountCoverage = [new() { Code = "code", Covers = Covers.All }],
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
                NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                RecurringTax = 0,
                TaxDueNow = 0,
                TrialPeriodDays = 0,
            },
        ];
        string expectedTaxIDBusinessName = "tax_id_business_name";
        string expectedTaxIDErrMsg = "tax_id_err_msg";
        string expectedTaxIDFormatName = "tax_id_format_name";
        int expectedTotalTax = 0;
        int expectedTrialAmount = 0;
        int expectedTrialPeriodDays = 0;

        Assert.Equal(expectedBillingCountry, deserialized.BillingCountry);
        Assert.Equal(expectedCurrency, deserialized.Currency);
        Assert.Equal(expectedCurrentBreakup, deserialized.CurrentBreakup);
        Assert.Equal(expectedIsByop, deserialized.IsByop);
        Assert.Equal(expectedPaymentMethodRequired, deserialized.PaymentMethodRequired);
        Assert.Equal(expectedProductCart.Count, deserialized.ProductCart.Count);
        for (int i = 0; i < expectedProductCart.Count; i++)
        {
            Assert.Equal(expectedProductCart[i], deserialized.ProductCart[i]);
        }
        Assert.Equal(expectedTotalPrice, deserialized.TotalPrice);
        Assert.NotNull(deserialized.DiscountCoverage);
        Assert.Equal(expectedDiscountCoverage.Count, deserialized.DiscountCoverage.Count);
        for (int i = 0; i < expectedDiscountCoverage.Count; i++)
        {
            Assert.Equal(expectedDiscountCoverage[i], deserialized.DiscountCoverage[i]);
        }
        Assert.NotNull(deserialized.DiscountHolds);
        Assert.Equal(expectedDiscountHolds.Count, deserialized.DiscountHolds.Count);
        for (int i = 0; i < expectedDiscountHolds.Count; i++)
        {
            Assert.Equal(expectedDiscountHolds[i], deserialized.DiscountHolds[i]);
        }
        Assert.NotNull(deserialized.FuturePayments);
        Assert.Equal(expectedFuturePayments.Count, deserialized.FuturePayments.Count);
        for (int i = 0; i < expectedFuturePayments.Count; i++)
        {
            Assert.Equal(expectedFuturePayments[i], deserialized.FuturePayments[i]);
        }
        Assert.Equal(expectedNextBillingDate, deserialized.NextBillingDate);
        Assert.Equal(expectedRecurringBreakup, deserialized.RecurringBreakup);
        Assert.NotNull(deserialized.Subscriptions);
        Assert.Equal(expectedSubscriptions.Count, deserialized.Subscriptions.Count);
        for (int i = 0; i < expectedSubscriptions.Count; i++)
        {
            Assert.Equal(expectedSubscriptions[i], deserialized.Subscriptions[i]);
        }
        Assert.Equal(expectedTaxIDBusinessName, deserialized.TaxIDBusinessName);
        Assert.Equal(expectedTaxIDErrMsg, deserialized.TaxIDErrMsg);
        Assert.Equal(expectedTaxIDFormatName, deserialized.TaxIDFormatName);
        Assert.Equal(expectedTotalTax, deserialized.TotalTax);
        Assert.Equal(expectedTrialAmount, deserialized.TrialAmount);
        Assert.Equal(expectedTrialPeriodDays, deserialized.TrialPeriodDays);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new CheckoutSessionPreviewResponse
        {
            BillingCountry = CountryCode.Af,
            Currency = Currency.Aed,
            CurrentBreakup = new()
            {
                Discount = 0,
                Subtotal = 0,
                TotalAmount = 0,
                Tax = 0,
            },
            IsByop = true,
            PaymentMethodRequired = true,
            ProductCart =
            [
                new()
                {
                    CreditEntitlements =
                    [
                        new()
                        {
                            CreditEntitlementID = "credit_entitlement_id",
                            CreditEntitlementName = "credit_entitlement_name",
                            CreditEntitlementUnit = "credit_entitlement_unit",
                            CreditsAmount = "credits_amount",
                            Overage = new() { Currency = Currency.Aed, PricePerUnit = "2" },
                        },
                    ],
                    Currency = Currency.Aed,
                    DiscountedPrice = 0,
                    IsSubscription = true,
                    IsUsageBased = true,
                    Meters =
                    [
                        new()
                        {
                            MeasurementUnit = "measurement_unit",
                            Name = "name",
                            PricePerUnit = "10.50",
                            CreditEntitlementID = "credit_entitlement_id",
                            Description = "description",
                            FreeThreshold = 0,
                            MeterUnitsPerCredit = "1",
                        },
                    ],
                    OgCurrency = Currency.Aed,
                    OgPrice = 0,
                    ProductID = "product_id",
                    Quantity = 0,
                    TaxCategory = TaxCategory.DigitalProducts,
                    TaxInclusive = true,
                    TaxRate = 0,
                    Addons =
                    [
                        new()
                        {
                            AddonID = "addon_id",
                            Currency = Currency.Aed,
                            DiscountedPrice = 0,
                            MaxQuantityReached = true,
                            Name = "name",
                            OgCurrency = Currency.Aed,
                            OgPrice = 0,
                            PricingModel = AddonPricingModel.Flat,
                            Quantity = 0,
                            SingleQuantityPrice = 0,
                            TaxCategory = TaxCategory.DigitalProducts,
                            TaxInclusive = true,
                            TaxRate = 0,
                            AppliedDiscounts =
                            [
                                new()
                                {
                                    Amount = 0,
                                    AmountSaved = 0,
                                    Code = "code",
                                    DiscountID = "discount_id",
                                    Type = DiscountType.Flat,
                                    Cycles = 0,
                                },
                            ],
                            BillingStartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Description = "description",
                            DiscountAmount = 0,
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
                        },
                    ],
                    AppliedDiscounts =
                    [
                        new()
                        {
                            Amount = 0,
                            AmountSaved = 0,
                            Code = "code",
                            DiscountID = "discount_id",
                            Type = DiscountType.Flat,
                            Cycles = 0,
                        },
                    ],
                    Description = "description",
                    DiscountAmount = 0,
                    DiscountCycle = 0,
                    MonthlyEquivalent = 0,
                    Name = "name",
                    StackedDiscountBps = 0,
                    Tax = 0,
                },
            ],
            TotalPrice = 0,
            DiscountCoverage = [new() { Code = "code", Covers = Covers.All }],
            DiscountHolds =
            [
                new()
                {
                    Code = "code",
                    DiscountID = "discount_id",
                    TimesReserved = 0,
                    TimesUsed = 0,
                    UsageLimit = 0,
                },
            ],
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
            NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            RecurringBreakup = new()
            {
                Discount = 0,
                Subtotal = 0,
                TotalAmount = 0,
                Tax = 0,
            },
            Subscriptions =
            [
                new()
                {
                    AmountDueNow = 0,
                    ProductID = "product_id",
                    RecurringAmount = 0,
                    DiscountCoverage = [new() { Code = "code", Covers = Covers.All }],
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
                    NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    RecurringTax = 0,
                    TaxDueNow = 0,
                    TrialPeriodDays = 0,
                },
            ],
            TaxIDBusinessName = "tax_id_business_name",
            TaxIDErrMsg = "tax_id_err_msg",
            TaxIDFormatName = "tax_id_format_name",
            TotalTax = 0,
            TrialAmount = 0,
            TrialPeriodDays = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new CheckoutSessionPreviewResponse
        {
            BillingCountry = CountryCode.Af,
            Currency = Currency.Aed,
            CurrentBreakup = new()
            {
                Discount = 0,
                Subtotal = 0,
                TotalAmount = 0,
                Tax = 0,
            },
            IsByop = true,
            PaymentMethodRequired = true,
            ProductCart =
            [
                new()
                {
                    CreditEntitlements =
                    [
                        new()
                        {
                            CreditEntitlementID = "credit_entitlement_id",
                            CreditEntitlementName = "credit_entitlement_name",
                            CreditEntitlementUnit = "credit_entitlement_unit",
                            CreditsAmount = "credits_amount",
                            Overage = new() { Currency = Currency.Aed, PricePerUnit = "2" },
                        },
                    ],
                    Currency = Currency.Aed,
                    DiscountedPrice = 0,
                    IsSubscription = true,
                    IsUsageBased = true,
                    Meters =
                    [
                        new()
                        {
                            MeasurementUnit = "measurement_unit",
                            Name = "name",
                            PricePerUnit = "10.50",
                            CreditEntitlementID = "credit_entitlement_id",
                            Description = "description",
                            FreeThreshold = 0,
                            MeterUnitsPerCredit = "1",
                        },
                    ],
                    OgCurrency = Currency.Aed,
                    OgPrice = 0,
                    ProductID = "product_id",
                    Quantity = 0,
                    TaxCategory = TaxCategory.DigitalProducts,
                    TaxInclusive = true,
                    TaxRate = 0,
                    Addons =
                    [
                        new()
                        {
                            AddonID = "addon_id",
                            Currency = Currency.Aed,
                            DiscountedPrice = 0,
                            MaxQuantityReached = true,
                            Name = "name",
                            OgCurrency = Currency.Aed,
                            OgPrice = 0,
                            PricingModel = AddonPricingModel.Flat,
                            Quantity = 0,
                            SingleQuantityPrice = 0,
                            TaxCategory = TaxCategory.DigitalProducts,
                            TaxInclusive = true,
                            TaxRate = 0,
                            AppliedDiscounts =
                            [
                                new()
                                {
                                    Amount = 0,
                                    AmountSaved = 0,
                                    Code = "code",
                                    DiscountID = "discount_id",
                                    Type = DiscountType.Flat,
                                    Cycles = 0,
                                },
                            ],
                            BillingStartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Description = "description",
                            DiscountAmount = 0,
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
                        },
                    ],
                    AppliedDiscounts =
                    [
                        new()
                        {
                            Amount = 0,
                            AmountSaved = 0,
                            Code = "code",
                            DiscountID = "discount_id",
                            Type = DiscountType.Flat,
                            Cycles = 0,
                        },
                    ],
                    Description = "description",
                    DiscountAmount = 0,
                    DiscountCycle = 0,
                    MonthlyEquivalent = 0,
                    Name = "name",
                    StackedDiscountBps = 0,
                    Tax = 0,
                },
            ],
            TotalPrice = 0,
            DiscountCoverage = [new() { Code = "code", Covers = Covers.All }],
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
            NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            RecurringBreakup = new()
            {
                Discount = 0,
                Subtotal = 0,
                TotalAmount = 0,
                Tax = 0,
            },
            Subscriptions =
            [
                new()
                {
                    AmountDueNow = 0,
                    ProductID = "product_id",
                    RecurringAmount = 0,
                    DiscountCoverage = [new() { Code = "code", Covers = Covers.All }],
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
                    NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    RecurringTax = 0,
                    TaxDueNow = 0,
                    TrialPeriodDays = 0,
                },
            ],
            TaxIDBusinessName = "tax_id_business_name",
            TaxIDErrMsg = "tax_id_err_msg",
            TaxIDFormatName = "tax_id_format_name",
            TotalTax = 0,
            TrialAmount = 0,
            TrialPeriodDays = 0,
        };

        Assert.Null(model.DiscountHolds);
        Assert.False(model.RawData.ContainsKey("discount_holds"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new CheckoutSessionPreviewResponse
        {
            BillingCountry = CountryCode.Af,
            Currency = Currency.Aed,
            CurrentBreakup = new()
            {
                Discount = 0,
                Subtotal = 0,
                TotalAmount = 0,
                Tax = 0,
            },
            IsByop = true,
            PaymentMethodRequired = true,
            ProductCart =
            [
                new()
                {
                    CreditEntitlements =
                    [
                        new()
                        {
                            CreditEntitlementID = "credit_entitlement_id",
                            CreditEntitlementName = "credit_entitlement_name",
                            CreditEntitlementUnit = "credit_entitlement_unit",
                            CreditsAmount = "credits_amount",
                            Overage = new() { Currency = Currency.Aed, PricePerUnit = "2" },
                        },
                    ],
                    Currency = Currency.Aed,
                    DiscountedPrice = 0,
                    IsSubscription = true,
                    IsUsageBased = true,
                    Meters =
                    [
                        new()
                        {
                            MeasurementUnit = "measurement_unit",
                            Name = "name",
                            PricePerUnit = "10.50",
                            CreditEntitlementID = "credit_entitlement_id",
                            Description = "description",
                            FreeThreshold = 0,
                            MeterUnitsPerCredit = "1",
                        },
                    ],
                    OgCurrency = Currency.Aed,
                    OgPrice = 0,
                    ProductID = "product_id",
                    Quantity = 0,
                    TaxCategory = TaxCategory.DigitalProducts,
                    TaxInclusive = true,
                    TaxRate = 0,
                    Addons =
                    [
                        new()
                        {
                            AddonID = "addon_id",
                            Currency = Currency.Aed,
                            DiscountedPrice = 0,
                            MaxQuantityReached = true,
                            Name = "name",
                            OgCurrency = Currency.Aed,
                            OgPrice = 0,
                            PricingModel = AddonPricingModel.Flat,
                            Quantity = 0,
                            SingleQuantityPrice = 0,
                            TaxCategory = TaxCategory.DigitalProducts,
                            TaxInclusive = true,
                            TaxRate = 0,
                            AppliedDiscounts =
                            [
                                new()
                                {
                                    Amount = 0,
                                    AmountSaved = 0,
                                    Code = "code",
                                    DiscountID = "discount_id",
                                    Type = DiscountType.Flat,
                                    Cycles = 0,
                                },
                            ],
                            BillingStartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Description = "description",
                            DiscountAmount = 0,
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
                        },
                    ],
                    AppliedDiscounts =
                    [
                        new()
                        {
                            Amount = 0,
                            AmountSaved = 0,
                            Code = "code",
                            DiscountID = "discount_id",
                            Type = DiscountType.Flat,
                            Cycles = 0,
                        },
                    ],
                    Description = "description",
                    DiscountAmount = 0,
                    DiscountCycle = 0,
                    MonthlyEquivalent = 0,
                    Name = "name",
                    StackedDiscountBps = 0,
                    Tax = 0,
                },
            ],
            TotalPrice = 0,
            DiscountCoverage = [new() { Code = "code", Covers = Covers.All }],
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
            NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            RecurringBreakup = new()
            {
                Discount = 0,
                Subtotal = 0,
                TotalAmount = 0,
                Tax = 0,
            },
            Subscriptions =
            [
                new()
                {
                    AmountDueNow = 0,
                    ProductID = "product_id",
                    RecurringAmount = 0,
                    DiscountCoverage = [new() { Code = "code", Covers = Covers.All }],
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
                    NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    RecurringTax = 0,
                    TaxDueNow = 0,
                    TrialPeriodDays = 0,
                },
            ],
            TaxIDBusinessName = "tax_id_business_name",
            TaxIDErrMsg = "tax_id_err_msg",
            TaxIDFormatName = "tax_id_format_name",
            TotalTax = 0,
            TrialAmount = 0,
            TrialPeriodDays = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new CheckoutSessionPreviewResponse
        {
            BillingCountry = CountryCode.Af,
            Currency = Currency.Aed,
            CurrentBreakup = new()
            {
                Discount = 0,
                Subtotal = 0,
                TotalAmount = 0,
                Tax = 0,
            },
            IsByop = true,
            PaymentMethodRequired = true,
            ProductCart =
            [
                new()
                {
                    CreditEntitlements =
                    [
                        new()
                        {
                            CreditEntitlementID = "credit_entitlement_id",
                            CreditEntitlementName = "credit_entitlement_name",
                            CreditEntitlementUnit = "credit_entitlement_unit",
                            CreditsAmount = "credits_amount",
                            Overage = new() { Currency = Currency.Aed, PricePerUnit = "2" },
                        },
                    ],
                    Currency = Currency.Aed,
                    DiscountedPrice = 0,
                    IsSubscription = true,
                    IsUsageBased = true,
                    Meters =
                    [
                        new()
                        {
                            MeasurementUnit = "measurement_unit",
                            Name = "name",
                            PricePerUnit = "10.50",
                            CreditEntitlementID = "credit_entitlement_id",
                            Description = "description",
                            FreeThreshold = 0,
                            MeterUnitsPerCredit = "1",
                        },
                    ],
                    OgCurrency = Currency.Aed,
                    OgPrice = 0,
                    ProductID = "product_id",
                    Quantity = 0,
                    TaxCategory = TaxCategory.DigitalProducts,
                    TaxInclusive = true,
                    TaxRate = 0,
                    Addons =
                    [
                        new()
                        {
                            AddonID = "addon_id",
                            Currency = Currency.Aed,
                            DiscountedPrice = 0,
                            MaxQuantityReached = true,
                            Name = "name",
                            OgCurrency = Currency.Aed,
                            OgPrice = 0,
                            PricingModel = AddonPricingModel.Flat,
                            Quantity = 0,
                            SingleQuantityPrice = 0,
                            TaxCategory = TaxCategory.DigitalProducts,
                            TaxInclusive = true,
                            TaxRate = 0,
                            AppliedDiscounts =
                            [
                                new()
                                {
                                    Amount = 0,
                                    AmountSaved = 0,
                                    Code = "code",
                                    DiscountID = "discount_id",
                                    Type = DiscountType.Flat,
                                    Cycles = 0,
                                },
                            ],
                            BillingStartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Description = "description",
                            DiscountAmount = 0,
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
                        },
                    ],
                    AppliedDiscounts =
                    [
                        new()
                        {
                            Amount = 0,
                            AmountSaved = 0,
                            Code = "code",
                            DiscountID = "discount_id",
                            Type = DiscountType.Flat,
                            Cycles = 0,
                        },
                    ],
                    Description = "description",
                    DiscountAmount = 0,
                    DiscountCycle = 0,
                    MonthlyEquivalent = 0,
                    Name = "name",
                    StackedDiscountBps = 0,
                    Tax = 0,
                },
            ],
            TotalPrice = 0,
            DiscountCoverage = [new() { Code = "code", Covers = Covers.All }],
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
            NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            RecurringBreakup = new()
            {
                Discount = 0,
                Subtotal = 0,
                TotalAmount = 0,
                Tax = 0,
            },
            Subscriptions =
            [
                new()
                {
                    AmountDueNow = 0,
                    ProductID = "product_id",
                    RecurringAmount = 0,
                    DiscountCoverage = [new() { Code = "code", Covers = Covers.All }],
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
                    NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    RecurringTax = 0,
                    TaxDueNow = 0,
                    TrialPeriodDays = 0,
                },
            ],
            TaxIDBusinessName = "tax_id_business_name",
            TaxIDErrMsg = "tax_id_err_msg",
            TaxIDFormatName = "tax_id_format_name",
            TotalTax = 0,
            TrialAmount = 0,
            TrialPeriodDays = 0,

            // Null should be interpreted as omitted for these properties
            DiscountHolds = null,
        };

        Assert.Null(model.DiscountHolds);
        Assert.False(model.RawData.ContainsKey("discount_holds"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new CheckoutSessionPreviewResponse
        {
            BillingCountry = CountryCode.Af,
            Currency = Currency.Aed,
            CurrentBreakup = new()
            {
                Discount = 0,
                Subtotal = 0,
                TotalAmount = 0,
                Tax = 0,
            },
            IsByop = true,
            PaymentMethodRequired = true,
            ProductCart =
            [
                new()
                {
                    CreditEntitlements =
                    [
                        new()
                        {
                            CreditEntitlementID = "credit_entitlement_id",
                            CreditEntitlementName = "credit_entitlement_name",
                            CreditEntitlementUnit = "credit_entitlement_unit",
                            CreditsAmount = "credits_amount",
                            Overage = new() { Currency = Currency.Aed, PricePerUnit = "2" },
                        },
                    ],
                    Currency = Currency.Aed,
                    DiscountedPrice = 0,
                    IsSubscription = true,
                    IsUsageBased = true,
                    Meters =
                    [
                        new()
                        {
                            MeasurementUnit = "measurement_unit",
                            Name = "name",
                            PricePerUnit = "10.50",
                            CreditEntitlementID = "credit_entitlement_id",
                            Description = "description",
                            FreeThreshold = 0,
                            MeterUnitsPerCredit = "1",
                        },
                    ],
                    OgCurrency = Currency.Aed,
                    OgPrice = 0,
                    ProductID = "product_id",
                    Quantity = 0,
                    TaxCategory = TaxCategory.DigitalProducts,
                    TaxInclusive = true,
                    TaxRate = 0,
                    Addons =
                    [
                        new()
                        {
                            AddonID = "addon_id",
                            Currency = Currency.Aed,
                            DiscountedPrice = 0,
                            MaxQuantityReached = true,
                            Name = "name",
                            OgCurrency = Currency.Aed,
                            OgPrice = 0,
                            PricingModel = AddonPricingModel.Flat,
                            Quantity = 0,
                            SingleQuantityPrice = 0,
                            TaxCategory = TaxCategory.DigitalProducts,
                            TaxInclusive = true,
                            TaxRate = 0,
                            AppliedDiscounts =
                            [
                                new()
                                {
                                    Amount = 0,
                                    AmountSaved = 0,
                                    Code = "code",
                                    DiscountID = "discount_id",
                                    Type = DiscountType.Flat,
                                    Cycles = 0,
                                },
                            ],
                            BillingStartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Description = "description",
                            DiscountAmount = 0,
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
                        },
                    ],
                    AppliedDiscounts =
                    [
                        new()
                        {
                            Amount = 0,
                            AmountSaved = 0,
                            Code = "code",
                            DiscountID = "discount_id",
                            Type = DiscountType.Flat,
                            Cycles = 0,
                        },
                    ],
                    Description = "description",
                    DiscountAmount = 0,
                    DiscountCycle = 0,
                    MonthlyEquivalent = 0,
                    Name = "name",
                    StackedDiscountBps = 0,
                    Tax = 0,
                },
            ],
            TotalPrice = 0,
            DiscountCoverage = [new() { Code = "code", Covers = Covers.All }],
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
            NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            RecurringBreakup = new()
            {
                Discount = 0,
                Subtotal = 0,
                TotalAmount = 0,
                Tax = 0,
            },
            Subscriptions =
            [
                new()
                {
                    AmountDueNow = 0,
                    ProductID = "product_id",
                    RecurringAmount = 0,
                    DiscountCoverage = [new() { Code = "code", Covers = Covers.All }],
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
                    NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    RecurringTax = 0,
                    TaxDueNow = 0,
                    TrialPeriodDays = 0,
                },
            ],
            TaxIDBusinessName = "tax_id_business_name",
            TaxIDErrMsg = "tax_id_err_msg",
            TaxIDFormatName = "tax_id_format_name",
            TotalTax = 0,
            TrialAmount = 0,
            TrialPeriodDays = 0,

            // Null should be interpreted as omitted for these properties
            DiscountHolds = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new CheckoutSessionPreviewResponse
        {
            BillingCountry = CountryCode.Af,
            Currency = Currency.Aed,
            CurrentBreakup = new()
            {
                Discount = 0,
                Subtotal = 0,
                TotalAmount = 0,
                Tax = 0,
            },
            IsByop = true,
            PaymentMethodRequired = true,
            ProductCart =
            [
                new()
                {
                    CreditEntitlements =
                    [
                        new()
                        {
                            CreditEntitlementID = "credit_entitlement_id",
                            CreditEntitlementName = "credit_entitlement_name",
                            CreditEntitlementUnit = "credit_entitlement_unit",
                            CreditsAmount = "credits_amount",
                            Overage = new() { Currency = Currency.Aed, PricePerUnit = "2" },
                        },
                    ],
                    Currency = Currency.Aed,
                    DiscountedPrice = 0,
                    IsSubscription = true,
                    IsUsageBased = true,
                    Meters =
                    [
                        new()
                        {
                            MeasurementUnit = "measurement_unit",
                            Name = "name",
                            PricePerUnit = "10.50",
                            CreditEntitlementID = "credit_entitlement_id",
                            Description = "description",
                            FreeThreshold = 0,
                            MeterUnitsPerCredit = "1",
                        },
                    ],
                    OgCurrency = Currency.Aed,
                    OgPrice = 0,
                    ProductID = "product_id",
                    Quantity = 0,
                    TaxCategory = TaxCategory.DigitalProducts,
                    TaxInclusive = true,
                    TaxRate = 0,
                    Addons =
                    [
                        new()
                        {
                            AddonID = "addon_id",
                            Currency = Currency.Aed,
                            DiscountedPrice = 0,
                            MaxQuantityReached = true,
                            Name = "name",
                            OgCurrency = Currency.Aed,
                            OgPrice = 0,
                            PricingModel = AddonPricingModel.Flat,
                            Quantity = 0,
                            SingleQuantityPrice = 0,
                            TaxCategory = TaxCategory.DigitalProducts,
                            TaxInclusive = true,
                            TaxRate = 0,
                            AppliedDiscounts =
                            [
                                new()
                                {
                                    Amount = 0,
                                    AmountSaved = 0,
                                    Code = "code",
                                    DiscountID = "discount_id",
                                    Type = DiscountType.Flat,
                                    Cycles = 0,
                                },
                            ],
                            BillingStartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Description = "description",
                            DiscountAmount = 0,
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
                        },
                    ],
                    AppliedDiscounts =
                    [
                        new()
                        {
                            Amount = 0,
                            AmountSaved = 0,
                            Code = "code",
                            DiscountID = "discount_id",
                            Type = DiscountType.Flat,
                            Cycles = 0,
                        },
                    ],
                    Description = "description",
                    DiscountAmount = 0,
                    DiscountCycle = 0,
                    MonthlyEquivalent = 0,
                    Name = "name",
                    StackedDiscountBps = 0,
                    Tax = 0,
                },
            ],
            TotalPrice = 0,
            DiscountHolds =
            [
                new()
                {
                    Code = "code",
                    DiscountID = "discount_id",
                    TimesReserved = 0,
                    TimesUsed = 0,
                    UsageLimit = 0,
                },
            ],
        };

        Assert.Null(model.DiscountCoverage);
        Assert.False(model.RawData.ContainsKey("discount_coverage"));
        Assert.Null(model.FuturePayments);
        Assert.False(model.RawData.ContainsKey("future_payments"));
        Assert.Null(model.NextBillingDate);
        Assert.False(model.RawData.ContainsKey("next_billing_date"));
        Assert.Null(model.RecurringBreakup);
        Assert.False(model.RawData.ContainsKey("recurring_breakup"));
        Assert.Null(model.Subscriptions);
        Assert.False(model.RawData.ContainsKey("subscriptions"));
        Assert.Null(model.TaxIDBusinessName);
        Assert.False(model.RawData.ContainsKey("tax_id_business_name"));
        Assert.Null(model.TaxIDErrMsg);
        Assert.False(model.RawData.ContainsKey("tax_id_err_msg"));
        Assert.Null(model.TaxIDFormatName);
        Assert.False(model.RawData.ContainsKey("tax_id_format_name"));
        Assert.Null(model.TotalTax);
        Assert.False(model.RawData.ContainsKey("total_tax"));
        Assert.Null(model.TrialAmount);
        Assert.False(model.RawData.ContainsKey("trial_amount"));
        Assert.Null(model.TrialPeriodDays);
        Assert.False(model.RawData.ContainsKey("trial_period_days"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new CheckoutSessionPreviewResponse
        {
            BillingCountry = CountryCode.Af,
            Currency = Currency.Aed,
            CurrentBreakup = new()
            {
                Discount = 0,
                Subtotal = 0,
                TotalAmount = 0,
                Tax = 0,
            },
            IsByop = true,
            PaymentMethodRequired = true,
            ProductCart =
            [
                new()
                {
                    CreditEntitlements =
                    [
                        new()
                        {
                            CreditEntitlementID = "credit_entitlement_id",
                            CreditEntitlementName = "credit_entitlement_name",
                            CreditEntitlementUnit = "credit_entitlement_unit",
                            CreditsAmount = "credits_amount",
                            Overage = new() { Currency = Currency.Aed, PricePerUnit = "2" },
                        },
                    ],
                    Currency = Currency.Aed,
                    DiscountedPrice = 0,
                    IsSubscription = true,
                    IsUsageBased = true,
                    Meters =
                    [
                        new()
                        {
                            MeasurementUnit = "measurement_unit",
                            Name = "name",
                            PricePerUnit = "10.50",
                            CreditEntitlementID = "credit_entitlement_id",
                            Description = "description",
                            FreeThreshold = 0,
                            MeterUnitsPerCredit = "1",
                        },
                    ],
                    OgCurrency = Currency.Aed,
                    OgPrice = 0,
                    ProductID = "product_id",
                    Quantity = 0,
                    TaxCategory = TaxCategory.DigitalProducts,
                    TaxInclusive = true,
                    TaxRate = 0,
                    Addons =
                    [
                        new()
                        {
                            AddonID = "addon_id",
                            Currency = Currency.Aed,
                            DiscountedPrice = 0,
                            MaxQuantityReached = true,
                            Name = "name",
                            OgCurrency = Currency.Aed,
                            OgPrice = 0,
                            PricingModel = AddonPricingModel.Flat,
                            Quantity = 0,
                            SingleQuantityPrice = 0,
                            TaxCategory = TaxCategory.DigitalProducts,
                            TaxInclusive = true,
                            TaxRate = 0,
                            AppliedDiscounts =
                            [
                                new()
                                {
                                    Amount = 0,
                                    AmountSaved = 0,
                                    Code = "code",
                                    DiscountID = "discount_id",
                                    Type = DiscountType.Flat,
                                    Cycles = 0,
                                },
                            ],
                            BillingStartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Description = "description",
                            DiscountAmount = 0,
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
                        },
                    ],
                    AppliedDiscounts =
                    [
                        new()
                        {
                            Amount = 0,
                            AmountSaved = 0,
                            Code = "code",
                            DiscountID = "discount_id",
                            Type = DiscountType.Flat,
                            Cycles = 0,
                        },
                    ],
                    Description = "description",
                    DiscountAmount = 0,
                    DiscountCycle = 0,
                    MonthlyEquivalent = 0,
                    Name = "name",
                    StackedDiscountBps = 0,
                    Tax = 0,
                },
            ],
            TotalPrice = 0,
            DiscountHolds =
            [
                new()
                {
                    Code = "code",
                    DiscountID = "discount_id",
                    TimesReserved = 0,
                    TimesUsed = 0,
                    UsageLimit = 0,
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new CheckoutSessionPreviewResponse
        {
            BillingCountry = CountryCode.Af,
            Currency = Currency.Aed,
            CurrentBreakup = new()
            {
                Discount = 0,
                Subtotal = 0,
                TotalAmount = 0,
                Tax = 0,
            },
            IsByop = true,
            PaymentMethodRequired = true,
            ProductCart =
            [
                new()
                {
                    CreditEntitlements =
                    [
                        new()
                        {
                            CreditEntitlementID = "credit_entitlement_id",
                            CreditEntitlementName = "credit_entitlement_name",
                            CreditEntitlementUnit = "credit_entitlement_unit",
                            CreditsAmount = "credits_amount",
                            Overage = new() { Currency = Currency.Aed, PricePerUnit = "2" },
                        },
                    ],
                    Currency = Currency.Aed,
                    DiscountedPrice = 0,
                    IsSubscription = true,
                    IsUsageBased = true,
                    Meters =
                    [
                        new()
                        {
                            MeasurementUnit = "measurement_unit",
                            Name = "name",
                            PricePerUnit = "10.50",
                            CreditEntitlementID = "credit_entitlement_id",
                            Description = "description",
                            FreeThreshold = 0,
                            MeterUnitsPerCredit = "1",
                        },
                    ],
                    OgCurrency = Currency.Aed,
                    OgPrice = 0,
                    ProductID = "product_id",
                    Quantity = 0,
                    TaxCategory = TaxCategory.DigitalProducts,
                    TaxInclusive = true,
                    TaxRate = 0,
                    Addons =
                    [
                        new()
                        {
                            AddonID = "addon_id",
                            Currency = Currency.Aed,
                            DiscountedPrice = 0,
                            MaxQuantityReached = true,
                            Name = "name",
                            OgCurrency = Currency.Aed,
                            OgPrice = 0,
                            PricingModel = AddonPricingModel.Flat,
                            Quantity = 0,
                            SingleQuantityPrice = 0,
                            TaxCategory = TaxCategory.DigitalProducts,
                            TaxInclusive = true,
                            TaxRate = 0,
                            AppliedDiscounts =
                            [
                                new()
                                {
                                    Amount = 0,
                                    AmountSaved = 0,
                                    Code = "code",
                                    DiscountID = "discount_id",
                                    Type = DiscountType.Flat,
                                    Cycles = 0,
                                },
                            ],
                            BillingStartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Description = "description",
                            DiscountAmount = 0,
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
                        },
                    ],
                    AppliedDiscounts =
                    [
                        new()
                        {
                            Amount = 0,
                            AmountSaved = 0,
                            Code = "code",
                            DiscountID = "discount_id",
                            Type = DiscountType.Flat,
                            Cycles = 0,
                        },
                    ],
                    Description = "description",
                    DiscountAmount = 0,
                    DiscountCycle = 0,
                    MonthlyEquivalent = 0,
                    Name = "name",
                    StackedDiscountBps = 0,
                    Tax = 0,
                },
            ],
            TotalPrice = 0,
            DiscountHolds =
            [
                new()
                {
                    Code = "code",
                    DiscountID = "discount_id",
                    TimesReserved = 0,
                    TimesUsed = 0,
                    UsageLimit = 0,
                },
            ],

            DiscountCoverage = null,
            FuturePayments = null,
            NextBillingDate = null,
            RecurringBreakup = null,
            Subscriptions = null,
            TaxIDBusinessName = null,
            TaxIDErrMsg = null,
            TaxIDFormatName = null,
            TotalTax = null,
            TrialAmount = null,
            TrialPeriodDays = null,
        };

        Assert.Null(model.DiscountCoverage);
        Assert.True(model.RawData.ContainsKey("discount_coverage"));
        Assert.Null(model.FuturePayments);
        Assert.True(model.RawData.ContainsKey("future_payments"));
        Assert.Null(model.NextBillingDate);
        Assert.True(model.RawData.ContainsKey("next_billing_date"));
        Assert.Null(model.RecurringBreakup);
        Assert.True(model.RawData.ContainsKey("recurring_breakup"));
        Assert.Null(model.Subscriptions);
        Assert.True(model.RawData.ContainsKey("subscriptions"));
        Assert.Null(model.TaxIDBusinessName);
        Assert.True(model.RawData.ContainsKey("tax_id_business_name"));
        Assert.Null(model.TaxIDErrMsg);
        Assert.True(model.RawData.ContainsKey("tax_id_err_msg"));
        Assert.Null(model.TaxIDFormatName);
        Assert.True(model.RawData.ContainsKey("tax_id_format_name"));
        Assert.Null(model.TotalTax);
        Assert.True(model.RawData.ContainsKey("total_tax"));
        Assert.Null(model.TrialAmount);
        Assert.True(model.RawData.ContainsKey("trial_amount"));
        Assert.Null(model.TrialPeriodDays);
        Assert.True(model.RawData.ContainsKey("trial_period_days"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new CheckoutSessionPreviewResponse
        {
            BillingCountry = CountryCode.Af,
            Currency = Currency.Aed,
            CurrentBreakup = new()
            {
                Discount = 0,
                Subtotal = 0,
                TotalAmount = 0,
                Tax = 0,
            },
            IsByop = true,
            PaymentMethodRequired = true,
            ProductCart =
            [
                new()
                {
                    CreditEntitlements =
                    [
                        new()
                        {
                            CreditEntitlementID = "credit_entitlement_id",
                            CreditEntitlementName = "credit_entitlement_name",
                            CreditEntitlementUnit = "credit_entitlement_unit",
                            CreditsAmount = "credits_amount",
                            Overage = new() { Currency = Currency.Aed, PricePerUnit = "2" },
                        },
                    ],
                    Currency = Currency.Aed,
                    DiscountedPrice = 0,
                    IsSubscription = true,
                    IsUsageBased = true,
                    Meters =
                    [
                        new()
                        {
                            MeasurementUnit = "measurement_unit",
                            Name = "name",
                            PricePerUnit = "10.50",
                            CreditEntitlementID = "credit_entitlement_id",
                            Description = "description",
                            FreeThreshold = 0,
                            MeterUnitsPerCredit = "1",
                        },
                    ],
                    OgCurrency = Currency.Aed,
                    OgPrice = 0,
                    ProductID = "product_id",
                    Quantity = 0,
                    TaxCategory = TaxCategory.DigitalProducts,
                    TaxInclusive = true,
                    TaxRate = 0,
                    Addons =
                    [
                        new()
                        {
                            AddonID = "addon_id",
                            Currency = Currency.Aed,
                            DiscountedPrice = 0,
                            MaxQuantityReached = true,
                            Name = "name",
                            OgCurrency = Currency.Aed,
                            OgPrice = 0,
                            PricingModel = AddonPricingModel.Flat,
                            Quantity = 0,
                            SingleQuantityPrice = 0,
                            TaxCategory = TaxCategory.DigitalProducts,
                            TaxInclusive = true,
                            TaxRate = 0,
                            AppliedDiscounts =
                            [
                                new()
                                {
                                    Amount = 0,
                                    AmountSaved = 0,
                                    Code = "code",
                                    DiscountID = "discount_id",
                                    Type = DiscountType.Flat,
                                    Cycles = 0,
                                },
                            ],
                            BillingStartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Description = "description",
                            DiscountAmount = 0,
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
                        },
                    ],
                    AppliedDiscounts =
                    [
                        new()
                        {
                            Amount = 0,
                            AmountSaved = 0,
                            Code = "code",
                            DiscountID = "discount_id",
                            Type = DiscountType.Flat,
                            Cycles = 0,
                        },
                    ],
                    Description = "description",
                    DiscountAmount = 0,
                    DiscountCycle = 0,
                    MonthlyEquivalent = 0,
                    Name = "name",
                    StackedDiscountBps = 0,
                    Tax = 0,
                },
            ],
            TotalPrice = 0,
            DiscountHolds =
            [
                new()
                {
                    Code = "code",
                    DiscountID = "discount_id",
                    TimesReserved = 0,
                    TimesUsed = 0,
                    UsageLimit = 0,
                },
            ],

            DiscountCoverage = null,
            FuturePayments = null,
            NextBillingDate = null,
            RecurringBreakup = null,
            Subscriptions = null,
            TaxIDBusinessName = null,
            TaxIDErrMsg = null,
            TaxIDFormatName = null,
            TotalTax = null,
            TrialAmount = null,
            TrialPeriodDays = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CheckoutSessionPreviewResponse
        {
            BillingCountry = CountryCode.Af,
            Currency = Currency.Aed,
            CurrentBreakup = new()
            {
                Discount = 0,
                Subtotal = 0,
                TotalAmount = 0,
                Tax = 0,
            },
            IsByop = true,
            PaymentMethodRequired = true,
            ProductCart =
            [
                new()
                {
                    CreditEntitlements =
                    [
                        new()
                        {
                            CreditEntitlementID = "credit_entitlement_id",
                            CreditEntitlementName = "credit_entitlement_name",
                            CreditEntitlementUnit = "credit_entitlement_unit",
                            CreditsAmount = "credits_amount",
                            Overage = new() { Currency = Currency.Aed, PricePerUnit = "2" },
                        },
                    ],
                    Currency = Currency.Aed,
                    DiscountedPrice = 0,
                    IsSubscription = true,
                    IsUsageBased = true,
                    Meters =
                    [
                        new()
                        {
                            MeasurementUnit = "measurement_unit",
                            Name = "name",
                            PricePerUnit = "10.50",
                            CreditEntitlementID = "credit_entitlement_id",
                            Description = "description",
                            FreeThreshold = 0,
                            MeterUnitsPerCredit = "1",
                        },
                    ],
                    OgCurrency = Currency.Aed,
                    OgPrice = 0,
                    ProductID = "product_id",
                    Quantity = 0,
                    TaxCategory = TaxCategory.DigitalProducts,
                    TaxInclusive = true,
                    TaxRate = 0,
                    Addons =
                    [
                        new()
                        {
                            AddonID = "addon_id",
                            Currency = Currency.Aed,
                            DiscountedPrice = 0,
                            MaxQuantityReached = true,
                            Name = "name",
                            OgCurrency = Currency.Aed,
                            OgPrice = 0,
                            PricingModel = AddonPricingModel.Flat,
                            Quantity = 0,
                            SingleQuantityPrice = 0,
                            TaxCategory = TaxCategory.DigitalProducts,
                            TaxInclusive = true,
                            TaxRate = 0,
                            AppliedDiscounts =
                            [
                                new()
                                {
                                    Amount = 0,
                                    AmountSaved = 0,
                                    Code = "code",
                                    DiscountID = "discount_id",
                                    Type = DiscountType.Flat,
                                    Cycles = 0,
                                },
                            ],
                            BillingStartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                            Description = "description",
                            DiscountAmount = 0,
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
                        },
                    ],
                    AppliedDiscounts =
                    [
                        new()
                        {
                            Amount = 0,
                            AmountSaved = 0,
                            Code = "code",
                            DiscountID = "discount_id",
                            Type = DiscountType.Flat,
                            Cycles = 0,
                        },
                    ],
                    Description = "description",
                    DiscountAmount = 0,
                    DiscountCycle = 0,
                    MonthlyEquivalent = 0,
                    Name = "name",
                    StackedDiscountBps = 0,
                    Tax = 0,
                },
            ],
            TotalPrice = 0,
            DiscountCoverage = [new() { Code = "code", Covers = Covers.All }],
            DiscountHolds =
            [
                new()
                {
                    Code = "code",
                    DiscountID = "discount_id",
                    TimesReserved = 0,
                    TimesUsed = 0,
                    UsageLimit = 0,
                },
            ],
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
            NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            RecurringBreakup = new()
            {
                Discount = 0,
                Subtotal = 0,
                TotalAmount = 0,
                Tax = 0,
            },
            Subscriptions =
            [
                new()
                {
                    AmountDueNow = 0,
                    ProductID = "product_id",
                    RecurringAmount = 0,
                    DiscountCoverage = [new() { Code = "code", Covers = Covers.All }],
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
                    NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    RecurringTax = 0,
                    TaxDueNow = 0,
                    TrialPeriodDays = 0,
                },
            ],
            TaxIDBusinessName = "tax_id_business_name",
            TaxIDErrMsg = "tax_id_err_msg",
            TaxIDFormatName = "tax_id_format_name",
            TotalTax = 0,
            TrialAmount = 0,
            TrialPeriodDays = 0,
        };

        CheckoutSessionPreviewResponse copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CurrentBreakupTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CurrentBreakup
        {
            Discount = 0,
            Subtotal = 0,
            TotalAmount = 0,
            Tax = 0,
        };

        int expectedDiscount = 0;
        int expectedSubtotal = 0;
        int expectedTotalAmount = 0;
        int expectedTax = 0;

        Assert.Equal(expectedDiscount, model.Discount);
        Assert.Equal(expectedSubtotal, model.Subtotal);
        Assert.Equal(expectedTotalAmount, model.TotalAmount);
        Assert.Equal(expectedTax, model.Tax);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CurrentBreakup
        {
            Discount = 0,
            Subtotal = 0,
            TotalAmount = 0,
            Tax = 0,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CurrentBreakup>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CurrentBreakup
        {
            Discount = 0,
            Subtotal = 0,
            TotalAmount = 0,
            Tax = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CurrentBreakup>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        int expectedDiscount = 0;
        int expectedSubtotal = 0;
        int expectedTotalAmount = 0;
        int expectedTax = 0;

        Assert.Equal(expectedDiscount, deserialized.Discount);
        Assert.Equal(expectedSubtotal, deserialized.Subtotal);
        Assert.Equal(expectedTotalAmount, deserialized.TotalAmount);
        Assert.Equal(expectedTax, deserialized.Tax);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new CurrentBreakup
        {
            Discount = 0,
            Subtotal = 0,
            TotalAmount = 0,
            Tax = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new CurrentBreakup
        {
            Discount = 0,
            Subtotal = 0,
            TotalAmount = 0,
        };

        Assert.Null(model.Tax);
        Assert.False(model.RawData.ContainsKey("tax"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new CurrentBreakup
        {
            Discount = 0,
            Subtotal = 0,
            TotalAmount = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new CurrentBreakup
        {
            Discount = 0,
            Subtotal = 0,
            TotalAmount = 0,

            Tax = null,
        };

        Assert.Null(model.Tax);
        Assert.True(model.RawData.ContainsKey("tax"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new CurrentBreakup
        {
            Discount = 0,
            Subtotal = 0,
            TotalAmount = 0,

            Tax = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CurrentBreakup
        {
            Discount = 0,
            Subtotal = 0,
            TotalAmount = 0,
            Tax = 0,
        };

        CurrentBreakup copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ProductCartTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new ProductCart
        {
            CreditEntitlements =
            [
                new()
                {
                    CreditEntitlementID = "credit_entitlement_id",
                    CreditEntitlementName = "credit_entitlement_name",
                    CreditEntitlementUnit = "credit_entitlement_unit",
                    CreditsAmount = "credits_amount",
                    Overage = new() { Currency = Currency.Aed, PricePerUnit = "2" },
                },
            ],
            Currency = Currency.Aed,
            DiscountedPrice = 0,
            IsSubscription = true,
            IsUsageBased = true,
            Meters =
            [
                new()
                {
                    MeasurementUnit = "measurement_unit",
                    Name = "name",
                    PricePerUnit = "10.50",
                    CreditEntitlementID = "credit_entitlement_id",
                    Description = "description",
                    FreeThreshold = 0,
                    MeterUnitsPerCredit = "1",
                },
            ],
            OgCurrency = Currency.Aed,
            OgPrice = 0,
            ProductID = "product_id",
            Quantity = 0,
            TaxCategory = TaxCategory.DigitalProducts,
            TaxInclusive = true,
            TaxRate = 0,
            Addons =
            [
                new()
                {
                    AddonID = "addon_id",
                    Currency = Currency.Aed,
                    DiscountedPrice = 0,
                    MaxQuantityReached = true,
                    Name = "name",
                    OgCurrency = Currency.Aed,
                    OgPrice = 0,
                    PricingModel = AddonPricingModel.Flat,
                    Quantity = 0,
                    SingleQuantityPrice = 0,
                    TaxCategory = TaxCategory.DigitalProducts,
                    TaxInclusive = true,
                    TaxRate = 0,
                    AppliedDiscounts =
                    [
                        new()
                        {
                            Amount = 0,
                            AmountSaved = 0,
                            Code = "code",
                            DiscountID = "discount_id",
                            Type = DiscountType.Flat,
                            Cycles = 0,
                        },
                    ],
                    BillingStartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Description = "description",
                    DiscountAmount = 0,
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
                },
            ],
            AppliedDiscounts =
            [
                new()
                {
                    Amount = 0,
                    AmountSaved = 0,
                    Code = "code",
                    DiscountID = "discount_id",
                    Type = DiscountType.Flat,
                    Cycles = 0,
                },
            ],
            Description = "description",
            DiscountAmount = 0,
            DiscountCycle = 0,
            MonthlyEquivalent = 0,
            Name = "name",
            StackedDiscountBps = 0,
            Tax = 0,
        };

        List<ProductCartCreditEntitlement> expectedCreditEntitlements =
        [
            new()
            {
                CreditEntitlementID = "credit_entitlement_id",
                CreditEntitlementName = "credit_entitlement_name",
                CreditEntitlementUnit = "credit_entitlement_unit",
                CreditsAmount = "credits_amount",
                Overage = new() { Currency = Currency.Aed, PricePerUnit = "2" },
            },
        ];
        ApiEnum<string, Currency> expectedCurrency = Currency.Aed;
        int expectedDiscountedPrice = 0;
        bool expectedIsSubscription = true;
        bool expectedIsUsageBased = true;
        List<Meter> expectedMeters =
        [
            new()
            {
                MeasurementUnit = "measurement_unit",
                Name = "name",
                PricePerUnit = "10.50",
                CreditEntitlementID = "credit_entitlement_id",
                Description = "description",
                FreeThreshold = 0,
                MeterUnitsPerCredit = "1",
            },
        ];
        ApiEnum<string, Currency> expectedOgCurrency = Currency.Aed;
        int expectedOgPrice = 0;
        string expectedProductID = "product_id";
        int expectedQuantity = 0;
        ApiEnum<string, TaxCategory> expectedTaxCategory = TaxCategory.DigitalProducts;
        bool expectedTaxInclusive = true;
        int expectedTaxRate = 0;
        List<Addon> expectedAddons =
        [
            new()
            {
                AddonID = "addon_id",
                Currency = Currency.Aed,
                DiscountedPrice = 0,
                MaxQuantityReached = true,
                Name = "name",
                OgCurrency = Currency.Aed,
                OgPrice = 0,
                PricingModel = AddonPricingModel.Flat,
                Quantity = 0,
                SingleQuantityPrice = 0,
                TaxCategory = TaxCategory.DigitalProducts,
                TaxInclusive = true,
                TaxRate = 0,
                AppliedDiscounts =
                [
                    new()
                    {
                        Amount = 0,
                        AmountSaved = 0,
                        Code = "code",
                        DiscountID = "discount_id",
                        Type = DiscountType.Flat,
                        Cycles = 0,
                    },
                ],
                BillingStartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Description = "description",
                DiscountAmount = 0,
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
            },
        ];
        List<AppliedDiscount> expectedAppliedDiscounts =
        [
            new()
            {
                Amount = 0,
                AmountSaved = 0,
                Code = "code",
                DiscountID = "discount_id",
                Type = DiscountType.Flat,
                Cycles = 0,
            },
        ];
        string expectedDescription = "description";
        int expectedDiscountAmount = 0;
        int expectedDiscountCycle = 0;
        int expectedMonthlyEquivalent = 0;
        string expectedName = "name";
        int expectedStackedDiscountBps = 0;
        int expectedTax = 0;

        Assert.Equal(expectedCreditEntitlements.Count, model.CreditEntitlements.Count);
        for (int i = 0; i < expectedCreditEntitlements.Count; i++)
        {
            Assert.Equal(expectedCreditEntitlements[i], model.CreditEntitlements[i]);
        }
        Assert.Equal(expectedCurrency, model.Currency);
        Assert.Equal(expectedDiscountedPrice, model.DiscountedPrice);
        Assert.Equal(expectedIsSubscription, model.IsSubscription);
        Assert.Equal(expectedIsUsageBased, model.IsUsageBased);
        Assert.Equal(expectedMeters.Count, model.Meters.Count);
        for (int i = 0; i < expectedMeters.Count; i++)
        {
            Assert.Equal(expectedMeters[i], model.Meters[i]);
        }
        Assert.Equal(expectedOgCurrency, model.OgCurrency);
        Assert.Equal(expectedOgPrice, model.OgPrice);
        Assert.Equal(expectedProductID, model.ProductID);
        Assert.Equal(expectedQuantity, model.Quantity);
        Assert.Equal(expectedTaxCategory, model.TaxCategory);
        Assert.Equal(expectedTaxInclusive, model.TaxInclusive);
        Assert.Equal(expectedTaxRate, model.TaxRate);
        Assert.NotNull(model.Addons);
        Assert.Equal(expectedAddons.Count, model.Addons.Count);
        for (int i = 0; i < expectedAddons.Count; i++)
        {
            Assert.Equal(expectedAddons[i], model.Addons[i]);
        }
        Assert.NotNull(model.AppliedDiscounts);
        Assert.Equal(expectedAppliedDiscounts.Count, model.AppliedDiscounts.Count);
        for (int i = 0; i < expectedAppliedDiscounts.Count; i++)
        {
            Assert.Equal(expectedAppliedDiscounts[i], model.AppliedDiscounts[i]);
        }
        Assert.Equal(expectedDescription, model.Description);
        Assert.Equal(expectedDiscountAmount, model.DiscountAmount);
        Assert.Equal(expectedDiscountCycle, model.DiscountCycle);
        Assert.Equal(expectedMonthlyEquivalent, model.MonthlyEquivalent);
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedStackedDiscountBps, model.StackedDiscountBps);
        Assert.Equal(expectedTax, model.Tax);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new ProductCart
        {
            CreditEntitlements =
            [
                new()
                {
                    CreditEntitlementID = "credit_entitlement_id",
                    CreditEntitlementName = "credit_entitlement_name",
                    CreditEntitlementUnit = "credit_entitlement_unit",
                    CreditsAmount = "credits_amount",
                    Overage = new() { Currency = Currency.Aed, PricePerUnit = "2" },
                },
            ],
            Currency = Currency.Aed,
            DiscountedPrice = 0,
            IsSubscription = true,
            IsUsageBased = true,
            Meters =
            [
                new()
                {
                    MeasurementUnit = "measurement_unit",
                    Name = "name",
                    PricePerUnit = "10.50",
                    CreditEntitlementID = "credit_entitlement_id",
                    Description = "description",
                    FreeThreshold = 0,
                    MeterUnitsPerCredit = "1",
                },
            ],
            OgCurrency = Currency.Aed,
            OgPrice = 0,
            ProductID = "product_id",
            Quantity = 0,
            TaxCategory = TaxCategory.DigitalProducts,
            TaxInclusive = true,
            TaxRate = 0,
            Addons =
            [
                new()
                {
                    AddonID = "addon_id",
                    Currency = Currency.Aed,
                    DiscountedPrice = 0,
                    MaxQuantityReached = true,
                    Name = "name",
                    OgCurrency = Currency.Aed,
                    OgPrice = 0,
                    PricingModel = AddonPricingModel.Flat,
                    Quantity = 0,
                    SingleQuantityPrice = 0,
                    TaxCategory = TaxCategory.DigitalProducts,
                    TaxInclusive = true,
                    TaxRate = 0,
                    AppliedDiscounts =
                    [
                        new()
                        {
                            Amount = 0,
                            AmountSaved = 0,
                            Code = "code",
                            DiscountID = "discount_id",
                            Type = DiscountType.Flat,
                            Cycles = 0,
                        },
                    ],
                    BillingStartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Description = "description",
                    DiscountAmount = 0,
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
                },
            ],
            AppliedDiscounts =
            [
                new()
                {
                    Amount = 0,
                    AmountSaved = 0,
                    Code = "code",
                    DiscountID = "discount_id",
                    Type = DiscountType.Flat,
                    Cycles = 0,
                },
            ],
            Description = "description",
            DiscountAmount = 0,
            DiscountCycle = 0,
            MonthlyEquivalent = 0,
            Name = "name",
            StackedDiscountBps = 0,
            Tax = 0,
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
            CreditEntitlements =
            [
                new()
                {
                    CreditEntitlementID = "credit_entitlement_id",
                    CreditEntitlementName = "credit_entitlement_name",
                    CreditEntitlementUnit = "credit_entitlement_unit",
                    CreditsAmount = "credits_amount",
                    Overage = new() { Currency = Currency.Aed, PricePerUnit = "2" },
                },
            ],
            Currency = Currency.Aed,
            DiscountedPrice = 0,
            IsSubscription = true,
            IsUsageBased = true,
            Meters =
            [
                new()
                {
                    MeasurementUnit = "measurement_unit",
                    Name = "name",
                    PricePerUnit = "10.50",
                    CreditEntitlementID = "credit_entitlement_id",
                    Description = "description",
                    FreeThreshold = 0,
                    MeterUnitsPerCredit = "1",
                },
            ],
            OgCurrency = Currency.Aed,
            OgPrice = 0,
            ProductID = "product_id",
            Quantity = 0,
            TaxCategory = TaxCategory.DigitalProducts,
            TaxInclusive = true,
            TaxRate = 0,
            Addons =
            [
                new()
                {
                    AddonID = "addon_id",
                    Currency = Currency.Aed,
                    DiscountedPrice = 0,
                    MaxQuantityReached = true,
                    Name = "name",
                    OgCurrency = Currency.Aed,
                    OgPrice = 0,
                    PricingModel = AddonPricingModel.Flat,
                    Quantity = 0,
                    SingleQuantityPrice = 0,
                    TaxCategory = TaxCategory.DigitalProducts,
                    TaxInclusive = true,
                    TaxRate = 0,
                    AppliedDiscounts =
                    [
                        new()
                        {
                            Amount = 0,
                            AmountSaved = 0,
                            Code = "code",
                            DiscountID = "discount_id",
                            Type = DiscountType.Flat,
                            Cycles = 0,
                        },
                    ],
                    BillingStartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Description = "description",
                    DiscountAmount = 0,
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
                },
            ],
            AppliedDiscounts =
            [
                new()
                {
                    Amount = 0,
                    AmountSaved = 0,
                    Code = "code",
                    DiscountID = "discount_id",
                    Type = DiscountType.Flat,
                    Cycles = 0,
                },
            ],
            Description = "description",
            DiscountAmount = 0,
            DiscountCycle = 0,
            MonthlyEquivalent = 0,
            Name = "name",
            StackedDiscountBps = 0,
            Tax = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ProductCart>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<ProductCartCreditEntitlement> expectedCreditEntitlements =
        [
            new()
            {
                CreditEntitlementID = "credit_entitlement_id",
                CreditEntitlementName = "credit_entitlement_name",
                CreditEntitlementUnit = "credit_entitlement_unit",
                CreditsAmount = "credits_amount",
                Overage = new() { Currency = Currency.Aed, PricePerUnit = "2" },
            },
        ];
        ApiEnum<string, Currency> expectedCurrency = Currency.Aed;
        int expectedDiscountedPrice = 0;
        bool expectedIsSubscription = true;
        bool expectedIsUsageBased = true;
        List<Meter> expectedMeters =
        [
            new()
            {
                MeasurementUnit = "measurement_unit",
                Name = "name",
                PricePerUnit = "10.50",
                CreditEntitlementID = "credit_entitlement_id",
                Description = "description",
                FreeThreshold = 0,
                MeterUnitsPerCredit = "1",
            },
        ];
        ApiEnum<string, Currency> expectedOgCurrency = Currency.Aed;
        int expectedOgPrice = 0;
        string expectedProductID = "product_id";
        int expectedQuantity = 0;
        ApiEnum<string, TaxCategory> expectedTaxCategory = TaxCategory.DigitalProducts;
        bool expectedTaxInclusive = true;
        int expectedTaxRate = 0;
        List<Addon> expectedAddons =
        [
            new()
            {
                AddonID = "addon_id",
                Currency = Currency.Aed,
                DiscountedPrice = 0,
                MaxQuantityReached = true,
                Name = "name",
                OgCurrency = Currency.Aed,
                OgPrice = 0,
                PricingModel = AddonPricingModel.Flat,
                Quantity = 0,
                SingleQuantityPrice = 0,
                TaxCategory = TaxCategory.DigitalProducts,
                TaxInclusive = true,
                TaxRate = 0,
                AppliedDiscounts =
                [
                    new()
                    {
                        Amount = 0,
                        AmountSaved = 0,
                        Code = "code",
                        DiscountID = "discount_id",
                        Type = DiscountType.Flat,
                        Cycles = 0,
                    },
                ],
                BillingStartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Description = "description",
                DiscountAmount = 0,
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
            },
        ];
        List<AppliedDiscount> expectedAppliedDiscounts =
        [
            new()
            {
                Amount = 0,
                AmountSaved = 0,
                Code = "code",
                DiscountID = "discount_id",
                Type = DiscountType.Flat,
                Cycles = 0,
            },
        ];
        string expectedDescription = "description";
        int expectedDiscountAmount = 0;
        int expectedDiscountCycle = 0;
        int expectedMonthlyEquivalent = 0;
        string expectedName = "name";
        int expectedStackedDiscountBps = 0;
        int expectedTax = 0;

        Assert.Equal(expectedCreditEntitlements.Count, deserialized.CreditEntitlements.Count);
        for (int i = 0; i < expectedCreditEntitlements.Count; i++)
        {
            Assert.Equal(expectedCreditEntitlements[i], deserialized.CreditEntitlements[i]);
        }
        Assert.Equal(expectedCurrency, deserialized.Currency);
        Assert.Equal(expectedDiscountedPrice, deserialized.DiscountedPrice);
        Assert.Equal(expectedIsSubscription, deserialized.IsSubscription);
        Assert.Equal(expectedIsUsageBased, deserialized.IsUsageBased);
        Assert.Equal(expectedMeters.Count, deserialized.Meters.Count);
        for (int i = 0; i < expectedMeters.Count; i++)
        {
            Assert.Equal(expectedMeters[i], deserialized.Meters[i]);
        }
        Assert.Equal(expectedOgCurrency, deserialized.OgCurrency);
        Assert.Equal(expectedOgPrice, deserialized.OgPrice);
        Assert.Equal(expectedProductID, deserialized.ProductID);
        Assert.Equal(expectedQuantity, deserialized.Quantity);
        Assert.Equal(expectedTaxCategory, deserialized.TaxCategory);
        Assert.Equal(expectedTaxInclusive, deserialized.TaxInclusive);
        Assert.Equal(expectedTaxRate, deserialized.TaxRate);
        Assert.NotNull(deserialized.Addons);
        Assert.Equal(expectedAddons.Count, deserialized.Addons.Count);
        for (int i = 0; i < expectedAddons.Count; i++)
        {
            Assert.Equal(expectedAddons[i], deserialized.Addons[i]);
        }
        Assert.NotNull(deserialized.AppliedDiscounts);
        Assert.Equal(expectedAppliedDiscounts.Count, deserialized.AppliedDiscounts.Count);
        for (int i = 0; i < expectedAppliedDiscounts.Count; i++)
        {
            Assert.Equal(expectedAppliedDiscounts[i], deserialized.AppliedDiscounts[i]);
        }
        Assert.Equal(expectedDescription, deserialized.Description);
        Assert.Equal(expectedDiscountAmount, deserialized.DiscountAmount);
        Assert.Equal(expectedDiscountCycle, deserialized.DiscountCycle);
        Assert.Equal(expectedMonthlyEquivalent, deserialized.MonthlyEquivalent);
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedStackedDiscountBps, deserialized.StackedDiscountBps);
        Assert.Equal(expectedTax, deserialized.Tax);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new ProductCart
        {
            CreditEntitlements =
            [
                new()
                {
                    CreditEntitlementID = "credit_entitlement_id",
                    CreditEntitlementName = "credit_entitlement_name",
                    CreditEntitlementUnit = "credit_entitlement_unit",
                    CreditsAmount = "credits_amount",
                    Overage = new() { Currency = Currency.Aed, PricePerUnit = "2" },
                },
            ],
            Currency = Currency.Aed,
            DiscountedPrice = 0,
            IsSubscription = true,
            IsUsageBased = true,
            Meters =
            [
                new()
                {
                    MeasurementUnit = "measurement_unit",
                    Name = "name",
                    PricePerUnit = "10.50",
                    CreditEntitlementID = "credit_entitlement_id",
                    Description = "description",
                    FreeThreshold = 0,
                    MeterUnitsPerCredit = "1",
                },
            ],
            OgCurrency = Currency.Aed,
            OgPrice = 0,
            ProductID = "product_id",
            Quantity = 0,
            TaxCategory = TaxCategory.DigitalProducts,
            TaxInclusive = true,
            TaxRate = 0,
            Addons =
            [
                new()
                {
                    AddonID = "addon_id",
                    Currency = Currency.Aed,
                    DiscountedPrice = 0,
                    MaxQuantityReached = true,
                    Name = "name",
                    OgCurrency = Currency.Aed,
                    OgPrice = 0,
                    PricingModel = AddonPricingModel.Flat,
                    Quantity = 0,
                    SingleQuantityPrice = 0,
                    TaxCategory = TaxCategory.DigitalProducts,
                    TaxInclusive = true,
                    TaxRate = 0,
                    AppliedDiscounts =
                    [
                        new()
                        {
                            Amount = 0,
                            AmountSaved = 0,
                            Code = "code",
                            DiscountID = "discount_id",
                            Type = DiscountType.Flat,
                            Cycles = 0,
                        },
                    ],
                    BillingStartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Description = "description",
                    DiscountAmount = 0,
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
                },
            ],
            AppliedDiscounts =
            [
                new()
                {
                    Amount = 0,
                    AmountSaved = 0,
                    Code = "code",
                    DiscountID = "discount_id",
                    Type = DiscountType.Flat,
                    Cycles = 0,
                },
            ],
            Description = "description",
            DiscountAmount = 0,
            DiscountCycle = 0,
            MonthlyEquivalent = 0,
            Name = "name",
            StackedDiscountBps = 0,
            Tax = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new ProductCart
        {
            CreditEntitlements =
            [
                new()
                {
                    CreditEntitlementID = "credit_entitlement_id",
                    CreditEntitlementName = "credit_entitlement_name",
                    CreditEntitlementUnit = "credit_entitlement_unit",
                    CreditsAmount = "credits_amount",
                    Overage = new() { Currency = Currency.Aed, PricePerUnit = "2" },
                },
            ],
            Currency = Currency.Aed,
            DiscountedPrice = 0,
            IsSubscription = true,
            IsUsageBased = true,
            Meters =
            [
                new()
                {
                    MeasurementUnit = "measurement_unit",
                    Name = "name",
                    PricePerUnit = "10.50",
                    CreditEntitlementID = "credit_entitlement_id",
                    Description = "description",
                    FreeThreshold = 0,
                    MeterUnitsPerCredit = "1",
                },
            ],
            OgCurrency = Currency.Aed,
            OgPrice = 0,
            ProductID = "product_id",
            Quantity = 0,
            TaxCategory = TaxCategory.DigitalProducts,
            TaxInclusive = true,
            TaxRate = 0,
        };

        Assert.Null(model.Addons);
        Assert.False(model.RawData.ContainsKey("addons"));
        Assert.Null(model.AppliedDiscounts);
        Assert.False(model.RawData.ContainsKey("applied_discounts"));
        Assert.Null(model.Description);
        Assert.False(model.RawData.ContainsKey("description"));
        Assert.Null(model.DiscountAmount);
        Assert.False(model.RawData.ContainsKey("discount_amount"));
        Assert.Null(model.DiscountCycle);
        Assert.False(model.RawData.ContainsKey("discount_cycle"));
        Assert.Null(model.MonthlyEquivalent);
        Assert.False(model.RawData.ContainsKey("monthly_equivalent"));
        Assert.Null(model.Name);
        Assert.False(model.RawData.ContainsKey("name"));
        Assert.Null(model.StackedDiscountBps);
        Assert.False(model.RawData.ContainsKey("stacked_discount_bps"));
        Assert.Null(model.Tax);
        Assert.False(model.RawData.ContainsKey("tax"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new ProductCart
        {
            CreditEntitlements =
            [
                new()
                {
                    CreditEntitlementID = "credit_entitlement_id",
                    CreditEntitlementName = "credit_entitlement_name",
                    CreditEntitlementUnit = "credit_entitlement_unit",
                    CreditsAmount = "credits_amount",
                    Overage = new() { Currency = Currency.Aed, PricePerUnit = "2" },
                },
            ],
            Currency = Currency.Aed,
            DiscountedPrice = 0,
            IsSubscription = true,
            IsUsageBased = true,
            Meters =
            [
                new()
                {
                    MeasurementUnit = "measurement_unit",
                    Name = "name",
                    PricePerUnit = "10.50",
                    CreditEntitlementID = "credit_entitlement_id",
                    Description = "description",
                    FreeThreshold = 0,
                    MeterUnitsPerCredit = "1",
                },
            ],
            OgCurrency = Currency.Aed,
            OgPrice = 0,
            ProductID = "product_id",
            Quantity = 0,
            TaxCategory = TaxCategory.DigitalProducts,
            TaxInclusive = true,
            TaxRate = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new ProductCart
        {
            CreditEntitlements =
            [
                new()
                {
                    CreditEntitlementID = "credit_entitlement_id",
                    CreditEntitlementName = "credit_entitlement_name",
                    CreditEntitlementUnit = "credit_entitlement_unit",
                    CreditsAmount = "credits_amount",
                    Overage = new() { Currency = Currency.Aed, PricePerUnit = "2" },
                },
            ],
            Currency = Currency.Aed,
            DiscountedPrice = 0,
            IsSubscription = true,
            IsUsageBased = true,
            Meters =
            [
                new()
                {
                    MeasurementUnit = "measurement_unit",
                    Name = "name",
                    PricePerUnit = "10.50",
                    CreditEntitlementID = "credit_entitlement_id",
                    Description = "description",
                    FreeThreshold = 0,
                    MeterUnitsPerCredit = "1",
                },
            ],
            OgCurrency = Currency.Aed,
            OgPrice = 0,
            ProductID = "product_id",
            Quantity = 0,
            TaxCategory = TaxCategory.DigitalProducts,
            TaxInclusive = true,
            TaxRate = 0,

            Addons = null,
            AppliedDiscounts = null,
            Description = null,
            DiscountAmount = null,
            DiscountCycle = null,
            MonthlyEquivalent = null,
            Name = null,
            StackedDiscountBps = null,
            Tax = null,
        };

        Assert.Null(model.Addons);
        Assert.True(model.RawData.ContainsKey("addons"));
        Assert.Null(model.AppliedDiscounts);
        Assert.True(model.RawData.ContainsKey("applied_discounts"));
        Assert.Null(model.Description);
        Assert.True(model.RawData.ContainsKey("description"));
        Assert.Null(model.DiscountAmount);
        Assert.True(model.RawData.ContainsKey("discount_amount"));
        Assert.Null(model.DiscountCycle);
        Assert.True(model.RawData.ContainsKey("discount_cycle"));
        Assert.Null(model.MonthlyEquivalent);
        Assert.True(model.RawData.ContainsKey("monthly_equivalent"));
        Assert.Null(model.Name);
        Assert.True(model.RawData.ContainsKey("name"));
        Assert.Null(model.StackedDiscountBps);
        Assert.True(model.RawData.ContainsKey("stacked_discount_bps"));
        Assert.Null(model.Tax);
        Assert.True(model.RawData.ContainsKey("tax"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new ProductCart
        {
            CreditEntitlements =
            [
                new()
                {
                    CreditEntitlementID = "credit_entitlement_id",
                    CreditEntitlementName = "credit_entitlement_name",
                    CreditEntitlementUnit = "credit_entitlement_unit",
                    CreditsAmount = "credits_amount",
                    Overage = new() { Currency = Currency.Aed, PricePerUnit = "2" },
                },
            ],
            Currency = Currency.Aed,
            DiscountedPrice = 0,
            IsSubscription = true,
            IsUsageBased = true,
            Meters =
            [
                new()
                {
                    MeasurementUnit = "measurement_unit",
                    Name = "name",
                    PricePerUnit = "10.50",
                    CreditEntitlementID = "credit_entitlement_id",
                    Description = "description",
                    FreeThreshold = 0,
                    MeterUnitsPerCredit = "1",
                },
            ],
            OgCurrency = Currency.Aed,
            OgPrice = 0,
            ProductID = "product_id",
            Quantity = 0,
            TaxCategory = TaxCategory.DigitalProducts,
            TaxInclusive = true,
            TaxRate = 0,

            Addons = null,
            AppliedDiscounts = null,
            Description = null,
            DiscountAmount = null,
            DiscountCycle = null,
            MonthlyEquivalent = null,
            Name = null,
            StackedDiscountBps = null,
            Tax = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new ProductCart
        {
            CreditEntitlements =
            [
                new()
                {
                    CreditEntitlementID = "credit_entitlement_id",
                    CreditEntitlementName = "credit_entitlement_name",
                    CreditEntitlementUnit = "credit_entitlement_unit",
                    CreditsAmount = "credits_amount",
                    Overage = new() { Currency = Currency.Aed, PricePerUnit = "2" },
                },
            ],
            Currency = Currency.Aed,
            DiscountedPrice = 0,
            IsSubscription = true,
            IsUsageBased = true,
            Meters =
            [
                new()
                {
                    MeasurementUnit = "measurement_unit",
                    Name = "name",
                    PricePerUnit = "10.50",
                    CreditEntitlementID = "credit_entitlement_id",
                    Description = "description",
                    FreeThreshold = 0,
                    MeterUnitsPerCredit = "1",
                },
            ],
            OgCurrency = Currency.Aed,
            OgPrice = 0,
            ProductID = "product_id",
            Quantity = 0,
            TaxCategory = TaxCategory.DigitalProducts,
            TaxInclusive = true,
            TaxRate = 0,
            Addons =
            [
                new()
                {
                    AddonID = "addon_id",
                    Currency = Currency.Aed,
                    DiscountedPrice = 0,
                    MaxQuantityReached = true,
                    Name = "name",
                    OgCurrency = Currency.Aed,
                    OgPrice = 0,
                    PricingModel = AddonPricingModel.Flat,
                    Quantity = 0,
                    SingleQuantityPrice = 0,
                    TaxCategory = TaxCategory.DigitalProducts,
                    TaxInclusive = true,
                    TaxRate = 0,
                    AppliedDiscounts =
                    [
                        new()
                        {
                            Amount = 0,
                            AmountSaved = 0,
                            Code = "code",
                            DiscountID = "discount_id",
                            Type = DiscountType.Flat,
                            Cycles = 0,
                        },
                    ],
                    BillingStartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Description = "description",
                    DiscountAmount = 0,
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
                },
            ],
            AppliedDiscounts =
            [
                new()
                {
                    Amount = 0,
                    AmountSaved = 0,
                    Code = "code",
                    DiscountID = "discount_id",
                    Type = DiscountType.Flat,
                    Cycles = 0,
                },
            ],
            Description = "description",
            DiscountAmount = 0,
            DiscountCycle = 0,
            MonthlyEquivalent = 0,
            Name = "name",
            StackedDiscountBps = 0,
            Tax = 0,
        };

        ProductCart copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ProductCartCreditEntitlementTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new ProductCartCreditEntitlement
        {
            CreditEntitlementID = "credit_entitlement_id",
            CreditEntitlementName = "credit_entitlement_name",
            CreditEntitlementUnit = "credit_entitlement_unit",
            CreditsAmount = "credits_amount",
            Overage = new() { Currency = Currency.Aed, PricePerUnit = "2" },
        };

        string expectedCreditEntitlementID = "credit_entitlement_id";
        string expectedCreditEntitlementName = "credit_entitlement_name";
        string expectedCreditEntitlementUnit = "credit_entitlement_unit";
        string expectedCreditsAmount = "credits_amount";
        Overage expectedOverage = new() { Currency = Currency.Aed, PricePerUnit = "2" };

        Assert.Equal(expectedCreditEntitlementID, model.CreditEntitlementID);
        Assert.Equal(expectedCreditEntitlementName, model.CreditEntitlementName);
        Assert.Equal(expectedCreditEntitlementUnit, model.CreditEntitlementUnit);
        Assert.Equal(expectedCreditsAmount, model.CreditsAmount);
        Assert.Equal(expectedOverage, model.Overage);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new ProductCartCreditEntitlement
        {
            CreditEntitlementID = "credit_entitlement_id",
            CreditEntitlementName = "credit_entitlement_name",
            CreditEntitlementUnit = "credit_entitlement_unit",
            CreditsAmount = "credits_amount",
            Overage = new() { Currency = Currency.Aed, PricePerUnit = "2" },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ProductCartCreditEntitlement>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new ProductCartCreditEntitlement
        {
            CreditEntitlementID = "credit_entitlement_id",
            CreditEntitlementName = "credit_entitlement_name",
            CreditEntitlementUnit = "credit_entitlement_unit",
            CreditsAmount = "credits_amount",
            Overage = new() { Currency = Currency.Aed, PricePerUnit = "2" },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ProductCartCreditEntitlement>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedCreditEntitlementID = "credit_entitlement_id";
        string expectedCreditEntitlementName = "credit_entitlement_name";
        string expectedCreditEntitlementUnit = "credit_entitlement_unit";
        string expectedCreditsAmount = "credits_amount";
        Overage expectedOverage = new() { Currency = Currency.Aed, PricePerUnit = "2" };

        Assert.Equal(expectedCreditEntitlementID, deserialized.CreditEntitlementID);
        Assert.Equal(expectedCreditEntitlementName, deserialized.CreditEntitlementName);
        Assert.Equal(expectedCreditEntitlementUnit, deserialized.CreditEntitlementUnit);
        Assert.Equal(expectedCreditsAmount, deserialized.CreditsAmount);
        Assert.Equal(expectedOverage, deserialized.Overage);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new ProductCartCreditEntitlement
        {
            CreditEntitlementID = "credit_entitlement_id",
            CreditEntitlementName = "credit_entitlement_name",
            CreditEntitlementUnit = "credit_entitlement_unit",
            CreditsAmount = "credits_amount",
            Overage = new() { Currency = Currency.Aed, PricePerUnit = "2" },
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new ProductCartCreditEntitlement
        {
            CreditEntitlementID = "credit_entitlement_id",
            CreditEntitlementName = "credit_entitlement_name",
            CreditEntitlementUnit = "credit_entitlement_unit",
            CreditsAmount = "credits_amount",
        };

        Assert.Null(model.Overage);
        Assert.False(model.RawData.ContainsKey("overage"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new ProductCartCreditEntitlement
        {
            CreditEntitlementID = "credit_entitlement_id",
            CreditEntitlementName = "credit_entitlement_name",
            CreditEntitlementUnit = "credit_entitlement_unit",
            CreditsAmount = "credits_amount",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new ProductCartCreditEntitlement
        {
            CreditEntitlementID = "credit_entitlement_id",
            CreditEntitlementName = "credit_entitlement_name",
            CreditEntitlementUnit = "credit_entitlement_unit",
            CreditsAmount = "credits_amount",

            Overage = null,
        };

        Assert.Null(model.Overage);
        Assert.True(model.RawData.ContainsKey("overage"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new ProductCartCreditEntitlement
        {
            CreditEntitlementID = "credit_entitlement_id",
            CreditEntitlementName = "credit_entitlement_name",
            CreditEntitlementUnit = "credit_entitlement_unit",
            CreditsAmount = "credits_amount",

            Overage = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new ProductCartCreditEntitlement
        {
            CreditEntitlementID = "credit_entitlement_id",
            CreditEntitlementName = "credit_entitlement_name",
            CreditEntitlementUnit = "credit_entitlement_unit",
            CreditsAmount = "credits_amount",
            Overage = new() { Currency = Currency.Aed, PricePerUnit = "2" },
        };

        ProductCartCreditEntitlement copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class OverageTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Overage { Currency = Currency.Aed, PricePerUnit = "2" };

        ApiEnum<string, Currency> expectedCurrency = Currency.Aed;
        string expectedPricePerUnit = "2";

        Assert.Equal(expectedCurrency, model.Currency);
        Assert.Equal(expectedPricePerUnit, model.PricePerUnit);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Overage { Currency = Currency.Aed, PricePerUnit = "2" };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Overage>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Overage { Currency = Currency.Aed, PricePerUnit = "2" };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Overage>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        ApiEnum<string, Currency> expectedCurrency = Currency.Aed;
        string expectedPricePerUnit = "2";

        Assert.Equal(expectedCurrency, deserialized.Currency);
        Assert.Equal(expectedPricePerUnit, deserialized.PricePerUnit);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Overage { Currency = Currency.Aed, PricePerUnit = "2" };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Overage { Currency = Currency.Aed, PricePerUnit = "2" };

        Overage copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class MeterTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Meter
        {
            MeasurementUnit = "measurement_unit",
            Name = "name",
            PricePerUnit = "10.50",
            CreditEntitlementID = "credit_entitlement_id",
            Description = "description",
            FreeThreshold = 0,
            MeterUnitsPerCredit = "1",
        };

        string expectedMeasurementUnit = "measurement_unit";
        string expectedName = "name";
        string expectedPricePerUnit = "10.50";
        string expectedCreditEntitlementID = "credit_entitlement_id";
        string expectedDescription = "description";
        long expectedFreeThreshold = 0;
        string expectedMeterUnitsPerCredit = "1";

        Assert.Equal(expectedMeasurementUnit, model.MeasurementUnit);
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedPricePerUnit, model.PricePerUnit);
        Assert.Equal(expectedCreditEntitlementID, model.CreditEntitlementID);
        Assert.Equal(expectedDescription, model.Description);
        Assert.Equal(expectedFreeThreshold, model.FreeThreshold);
        Assert.Equal(expectedMeterUnitsPerCredit, model.MeterUnitsPerCredit);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Meter
        {
            MeasurementUnit = "measurement_unit",
            Name = "name",
            PricePerUnit = "10.50",
            CreditEntitlementID = "credit_entitlement_id",
            Description = "description",
            FreeThreshold = 0,
            MeterUnitsPerCredit = "1",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Meter>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Meter
        {
            MeasurementUnit = "measurement_unit",
            Name = "name",
            PricePerUnit = "10.50",
            CreditEntitlementID = "credit_entitlement_id",
            Description = "description",
            FreeThreshold = 0,
            MeterUnitsPerCredit = "1",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Meter>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        string expectedMeasurementUnit = "measurement_unit";
        string expectedName = "name";
        string expectedPricePerUnit = "10.50";
        string expectedCreditEntitlementID = "credit_entitlement_id";
        string expectedDescription = "description";
        long expectedFreeThreshold = 0;
        string expectedMeterUnitsPerCredit = "1";

        Assert.Equal(expectedMeasurementUnit, deserialized.MeasurementUnit);
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedPricePerUnit, deserialized.PricePerUnit);
        Assert.Equal(expectedCreditEntitlementID, deserialized.CreditEntitlementID);
        Assert.Equal(expectedDescription, deserialized.Description);
        Assert.Equal(expectedFreeThreshold, deserialized.FreeThreshold);
        Assert.Equal(expectedMeterUnitsPerCredit, deserialized.MeterUnitsPerCredit);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Meter
        {
            MeasurementUnit = "measurement_unit",
            Name = "name",
            PricePerUnit = "10.50",
            CreditEntitlementID = "credit_entitlement_id",
            Description = "description",
            FreeThreshold = 0,
            MeterUnitsPerCredit = "1",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Meter
        {
            MeasurementUnit = "measurement_unit",
            Name = "name",
            PricePerUnit = "10.50",
        };

        Assert.Null(model.CreditEntitlementID);
        Assert.False(model.RawData.ContainsKey("credit_entitlement_id"));
        Assert.Null(model.Description);
        Assert.False(model.RawData.ContainsKey("description"));
        Assert.Null(model.FreeThreshold);
        Assert.False(model.RawData.ContainsKey("free_threshold"));
        Assert.Null(model.MeterUnitsPerCredit);
        Assert.False(model.RawData.ContainsKey("meter_units_per_credit"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Meter
        {
            MeasurementUnit = "measurement_unit",
            Name = "name",
            PricePerUnit = "10.50",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Meter
        {
            MeasurementUnit = "measurement_unit",
            Name = "name",
            PricePerUnit = "10.50",

            CreditEntitlementID = null,
            Description = null,
            FreeThreshold = null,
            MeterUnitsPerCredit = null,
        };

        Assert.Null(model.CreditEntitlementID);
        Assert.True(model.RawData.ContainsKey("credit_entitlement_id"));
        Assert.Null(model.Description);
        Assert.True(model.RawData.ContainsKey("description"));
        Assert.Null(model.FreeThreshold);
        Assert.True(model.RawData.ContainsKey("free_threshold"));
        Assert.Null(model.MeterUnitsPerCredit);
        Assert.True(model.RawData.ContainsKey("meter_units_per_credit"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Meter
        {
            MeasurementUnit = "measurement_unit",
            Name = "name",
            PricePerUnit = "10.50",

            CreditEntitlementID = null,
            Description = null,
            FreeThreshold = null,
            MeterUnitsPerCredit = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Meter
        {
            MeasurementUnit = "measurement_unit",
            Name = "name",
            PricePerUnit = "10.50",
            CreditEntitlementID = "credit_entitlement_id",
            Description = "description",
            FreeThreshold = 0,
            MeterUnitsPerCredit = "1",
        };

        Meter copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class AddonTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Addon
        {
            AddonID = "addon_id",
            Currency = Currency.Aed,
            DiscountedPrice = 0,
            MaxQuantityReached = true,
            Name = "name",
            OgCurrency = Currency.Aed,
            OgPrice = 0,
            PricingModel = AddonPricingModel.Flat,
            Quantity = 0,
            SingleQuantityPrice = 0,
            TaxCategory = TaxCategory.DigitalProducts,
            TaxInclusive = true,
            TaxRate = 0,
            AppliedDiscounts =
            [
                new()
                {
                    Amount = 0,
                    AmountSaved = 0,
                    Code = "code",
                    DiscountID = "discount_id",
                    Type = DiscountType.Flat,
                    Cycles = 0,
                },
            ],
            BillingStartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Description = "description",
            DiscountAmount = 0,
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

        string expectedAddonID = "addon_id";
        ApiEnum<string, Currency> expectedCurrency = Currency.Aed;
        int expectedDiscountedPrice = 0;
        bool expectedMaxQuantityReached = true;
        string expectedName = "name";
        ApiEnum<string, Currency> expectedOgCurrency = Currency.Aed;
        int expectedOgPrice = 0;
        ApiEnum<string, AddonPricingModel> expectedPricingModel = AddonPricingModel.Flat;
        int expectedQuantity = 0;
        int expectedSingleQuantityPrice = 0;
        ApiEnum<string, TaxCategory> expectedTaxCategory = TaxCategory.DigitalProducts;
        bool expectedTaxInclusive = true;
        int expectedTaxRate = 0;
        List<AppliedDiscount> expectedAppliedDiscounts =
        [
            new()
            {
                Amount = 0,
                AmountSaved = 0,
                Code = "code",
                DiscountID = "discount_id",
                Type = DiscountType.Flat,
                Cycles = 0,
            },
        ];
        DateTimeOffset expectedBillingStartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedDescription = "description";
        int expectedDiscountAmount = 0;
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

        Assert.Equal(expectedAddonID, model.AddonID);
        Assert.Equal(expectedCurrency, model.Currency);
        Assert.Equal(expectedDiscountedPrice, model.DiscountedPrice);
        Assert.Equal(expectedMaxQuantityReached, model.MaxQuantityReached);
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedOgCurrency, model.OgCurrency);
        Assert.Equal(expectedOgPrice, model.OgPrice);
        Assert.Equal(expectedPricingModel, model.PricingModel);
        Assert.Equal(expectedQuantity, model.Quantity);
        Assert.Equal(expectedSingleQuantityPrice, model.SingleQuantityPrice);
        Assert.Equal(expectedTaxCategory, model.TaxCategory);
        Assert.Equal(expectedTaxInclusive, model.TaxInclusive);
        Assert.Equal(expectedTaxRate, model.TaxRate);
        Assert.NotNull(model.AppliedDiscounts);
        Assert.Equal(expectedAppliedDiscounts.Count, model.AppliedDiscounts.Count);
        for (int i = 0; i < expectedAppliedDiscounts.Count; i++)
        {
            Assert.Equal(expectedAppliedDiscounts[i], model.AppliedDiscounts[i]);
        }
        Assert.Equal(expectedBillingStartsAt, model.BillingStartsAt);
        Assert.Equal(expectedDescription, model.Description);
        Assert.Equal(expectedDiscountAmount, model.DiscountAmount);
        Assert.Equal(expectedPriceBreakdown, model.PriceBreakdown);
        Assert.Equal(expectedTax, model.Tax);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Addon
        {
            AddonID = "addon_id",
            Currency = Currency.Aed,
            DiscountedPrice = 0,
            MaxQuantityReached = true,
            Name = "name",
            OgCurrency = Currency.Aed,
            OgPrice = 0,
            PricingModel = AddonPricingModel.Flat,
            Quantity = 0,
            SingleQuantityPrice = 0,
            TaxCategory = TaxCategory.DigitalProducts,
            TaxInclusive = true,
            TaxRate = 0,
            AppliedDiscounts =
            [
                new()
                {
                    Amount = 0,
                    AmountSaved = 0,
                    Code = "code",
                    DiscountID = "discount_id",
                    Type = DiscountType.Flat,
                    Cycles = 0,
                },
            ],
            BillingStartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Description = "description",
            DiscountAmount = 0,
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
        var deserialized = JsonSerializer.Deserialize<Addon>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Addon
        {
            AddonID = "addon_id",
            Currency = Currency.Aed,
            DiscountedPrice = 0,
            MaxQuantityReached = true,
            Name = "name",
            OgCurrency = Currency.Aed,
            OgPrice = 0,
            PricingModel = AddonPricingModel.Flat,
            Quantity = 0,
            SingleQuantityPrice = 0,
            TaxCategory = TaxCategory.DigitalProducts,
            TaxInclusive = true,
            TaxRate = 0,
            AppliedDiscounts =
            [
                new()
                {
                    Amount = 0,
                    AmountSaved = 0,
                    Code = "code",
                    DiscountID = "discount_id",
                    Type = DiscountType.Flat,
                    Cycles = 0,
                },
            ],
            BillingStartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Description = "description",
            DiscountAmount = 0,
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
        var deserialized = JsonSerializer.Deserialize<Addon>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        string expectedAddonID = "addon_id";
        ApiEnum<string, Currency> expectedCurrency = Currency.Aed;
        int expectedDiscountedPrice = 0;
        bool expectedMaxQuantityReached = true;
        string expectedName = "name";
        ApiEnum<string, Currency> expectedOgCurrency = Currency.Aed;
        int expectedOgPrice = 0;
        ApiEnum<string, AddonPricingModel> expectedPricingModel = AddonPricingModel.Flat;
        int expectedQuantity = 0;
        int expectedSingleQuantityPrice = 0;
        ApiEnum<string, TaxCategory> expectedTaxCategory = TaxCategory.DigitalProducts;
        bool expectedTaxInclusive = true;
        int expectedTaxRate = 0;
        List<AppliedDiscount> expectedAppliedDiscounts =
        [
            new()
            {
                Amount = 0,
                AmountSaved = 0,
                Code = "code",
                DiscountID = "discount_id",
                Type = DiscountType.Flat,
                Cycles = 0,
            },
        ];
        DateTimeOffset expectedBillingStartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedDescription = "description";
        int expectedDiscountAmount = 0;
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

        Assert.Equal(expectedAddonID, deserialized.AddonID);
        Assert.Equal(expectedCurrency, deserialized.Currency);
        Assert.Equal(expectedDiscountedPrice, deserialized.DiscountedPrice);
        Assert.Equal(expectedMaxQuantityReached, deserialized.MaxQuantityReached);
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedOgCurrency, deserialized.OgCurrency);
        Assert.Equal(expectedOgPrice, deserialized.OgPrice);
        Assert.Equal(expectedPricingModel, deserialized.PricingModel);
        Assert.Equal(expectedQuantity, deserialized.Quantity);
        Assert.Equal(expectedSingleQuantityPrice, deserialized.SingleQuantityPrice);
        Assert.Equal(expectedTaxCategory, deserialized.TaxCategory);
        Assert.Equal(expectedTaxInclusive, deserialized.TaxInclusive);
        Assert.Equal(expectedTaxRate, deserialized.TaxRate);
        Assert.NotNull(deserialized.AppliedDiscounts);
        Assert.Equal(expectedAppliedDiscounts.Count, deserialized.AppliedDiscounts.Count);
        for (int i = 0; i < expectedAppliedDiscounts.Count; i++)
        {
            Assert.Equal(expectedAppliedDiscounts[i], deserialized.AppliedDiscounts[i]);
        }
        Assert.Equal(expectedBillingStartsAt, deserialized.BillingStartsAt);
        Assert.Equal(expectedDescription, deserialized.Description);
        Assert.Equal(expectedDiscountAmount, deserialized.DiscountAmount);
        Assert.Equal(expectedPriceBreakdown, deserialized.PriceBreakdown);
        Assert.Equal(expectedTax, deserialized.Tax);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Addon
        {
            AddonID = "addon_id",
            Currency = Currency.Aed,
            DiscountedPrice = 0,
            MaxQuantityReached = true,
            Name = "name",
            OgCurrency = Currency.Aed,
            OgPrice = 0,
            PricingModel = AddonPricingModel.Flat,
            Quantity = 0,
            SingleQuantityPrice = 0,
            TaxCategory = TaxCategory.DigitalProducts,
            TaxInclusive = true,
            TaxRate = 0,
            AppliedDiscounts =
            [
                new()
                {
                    Amount = 0,
                    AmountSaved = 0,
                    Code = "code",
                    DiscountID = "discount_id",
                    Type = DiscountType.Flat,
                    Cycles = 0,
                },
            ],
            BillingStartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Description = "description",
            DiscountAmount = 0,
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
        var model = new Addon
        {
            AddonID = "addon_id",
            Currency = Currency.Aed,
            DiscountedPrice = 0,
            MaxQuantityReached = true,
            Name = "name",
            OgCurrency = Currency.Aed,
            OgPrice = 0,
            PricingModel = AddonPricingModel.Flat,
            Quantity = 0,
            SingleQuantityPrice = 0,
            TaxCategory = TaxCategory.DigitalProducts,
            TaxInclusive = true,
            TaxRate = 0,
        };

        Assert.Null(model.AppliedDiscounts);
        Assert.False(model.RawData.ContainsKey("applied_discounts"));
        Assert.Null(model.BillingStartsAt);
        Assert.False(model.RawData.ContainsKey("billing_starts_at"));
        Assert.Null(model.Description);
        Assert.False(model.RawData.ContainsKey("description"));
        Assert.Null(model.DiscountAmount);
        Assert.False(model.RawData.ContainsKey("discount_amount"));
        Assert.Null(model.PriceBreakdown);
        Assert.False(model.RawData.ContainsKey("price_breakdown"));
        Assert.Null(model.Tax);
        Assert.False(model.RawData.ContainsKey("tax"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Addon
        {
            AddonID = "addon_id",
            Currency = Currency.Aed,
            DiscountedPrice = 0,
            MaxQuantityReached = true,
            Name = "name",
            OgCurrency = Currency.Aed,
            OgPrice = 0,
            PricingModel = AddonPricingModel.Flat,
            Quantity = 0,
            SingleQuantityPrice = 0,
            TaxCategory = TaxCategory.DigitalProducts,
            TaxInclusive = true,
            TaxRate = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Addon
        {
            AddonID = "addon_id",
            Currency = Currency.Aed,
            DiscountedPrice = 0,
            MaxQuantityReached = true,
            Name = "name",
            OgCurrency = Currency.Aed,
            OgPrice = 0,
            PricingModel = AddonPricingModel.Flat,
            Quantity = 0,
            SingleQuantityPrice = 0,
            TaxCategory = TaxCategory.DigitalProducts,
            TaxInclusive = true,
            TaxRate = 0,

            AppliedDiscounts = null,
            BillingStartsAt = null,
            Description = null,
            DiscountAmount = null,
            PriceBreakdown = null,
            Tax = null,
        };

        Assert.Null(model.AppliedDiscounts);
        Assert.True(model.RawData.ContainsKey("applied_discounts"));
        Assert.Null(model.BillingStartsAt);
        Assert.True(model.RawData.ContainsKey("billing_starts_at"));
        Assert.Null(model.Description);
        Assert.True(model.RawData.ContainsKey("description"));
        Assert.Null(model.DiscountAmount);
        Assert.True(model.RawData.ContainsKey("discount_amount"));
        Assert.Null(model.PriceBreakdown);
        Assert.True(model.RawData.ContainsKey("price_breakdown"));
        Assert.Null(model.Tax);
        Assert.True(model.RawData.ContainsKey("tax"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Addon
        {
            AddonID = "addon_id",
            Currency = Currency.Aed,
            DiscountedPrice = 0,
            MaxQuantityReached = true,
            Name = "name",
            OgCurrency = Currency.Aed,
            OgPrice = 0,
            PricingModel = AddonPricingModel.Flat,
            Quantity = 0,
            SingleQuantityPrice = 0,
            TaxCategory = TaxCategory.DigitalProducts,
            TaxInclusive = true,
            TaxRate = 0,

            AppliedDiscounts = null,
            BillingStartsAt = null,
            Description = null,
            DiscountAmount = null,
            PriceBreakdown = null,
            Tax = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Addon
        {
            AddonID = "addon_id",
            Currency = Currency.Aed,
            DiscountedPrice = 0,
            MaxQuantityReached = true,
            Name = "name",
            OgCurrency = Currency.Aed,
            OgPrice = 0,
            PricingModel = AddonPricingModel.Flat,
            Quantity = 0,
            SingleQuantityPrice = 0,
            TaxCategory = TaxCategory.DigitalProducts,
            TaxInclusive = true,
            TaxRate = 0,
            AppliedDiscounts =
            [
                new()
                {
                    Amount = 0,
                    AmountSaved = 0,
                    Code = "code",
                    DiscountID = "discount_id",
                    Type = DiscountType.Flat,
                    Cycles = 0,
                },
            ],
            BillingStartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Description = "description",
            DiscountAmount = 0,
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

        Addon copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class DiscountHoldTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new DiscountHold
        {
            Code = "code",
            DiscountID = "discount_id",
            TimesReserved = 0,
            TimesUsed = 0,
            UsageLimit = 0,
        };

        string expectedCode = "code";
        string expectedDiscountID = "discount_id";
        int expectedTimesReserved = 0;
        int expectedTimesUsed = 0;
        int expectedUsageLimit = 0;

        Assert.Equal(expectedCode, model.Code);
        Assert.Equal(expectedDiscountID, model.DiscountID);
        Assert.Equal(expectedTimesReserved, model.TimesReserved);
        Assert.Equal(expectedTimesUsed, model.TimesUsed);
        Assert.Equal(expectedUsageLimit, model.UsageLimit);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new DiscountHold
        {
            Code = "code",
            DiscountID = "discount_id",
            TimesReserved = 0,
            TimesUsed = 0,
            UsageLimit = 0,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<DiscountHold>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new DiscountHold
        {
            Code = "code",
            DiscountID = "discount_id",
            TimesReserved = 0,
            TimesUsed = 0,
            UsageLimit = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<DiscountHold>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedCode = "code";
        string expectedDiscountID = "discount_id";
        int expectedTimesReserved = 0;
        int expectedTimesUsed = 0;
        int expectedUsageLimit = 0;

        Assert.Equal(expectedCode, deserialized.Code);
        Assert.Equal(expectedDiscountID, deserialized.DiscountID);
        Assert.Equal(expectedTimesReserved, deserialized.TimesReserved);
        Assert.Equal(expectedTimesUsed, deserialized.TimesUsed);
        Assert.Equal(expectedUsageLimit, deserialized.UsageLimit);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new DiscountHold
        {
            Code = "code",
            DiscountID = "discount_id",
            TimesReserved = 0,
            TimesUsed = 0,
            UsageLimit = 0,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new DiscountHold
        {
            Code = "code",
            DiscountID = "discount_id",
            TimesReserved = 0,
            TimesUsed = 0,
            UsageLimit = 0,
        };

        DiscountHold copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class RecurringBreakupTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new RecurringBreakup
        {
            Discount = 0,
            Subtotal = 0,
            TotalAmount = 0,
            Tax = 0,
        };

        int expectedDiscount = 0;
        int expectedSubtotal = 0;
        int expectedTotalAmount = 0;
        int expectedTax = 0;

        Assert.Equal(expectedDiscount, model.Discount);
        Assert.Equal(expectedSubtotal, model.Subtotal);
        Assert.Equal(expectedTotalAmount, model.TotalAmount);
        Assert.Equal(expectedTax, model.Tax);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new RecurringBreakup
        {
            Discount = 0,
            Subtotal = 0,
            TotalAmount = 0,
            Tax = 0,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<RecurringBreakup>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new RecurringBreakup
        {
            Discount = 0,
            Subtotal = 0,
            TotalAmount = 0,
            Tax = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<RecurringBreakup>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        int expectedDiscount = 0;
        int expectedSubtotal = 0;
        int expectedTotalAmount = 0;
        int expectedTax = 0;

        Assert.Equal(expectedDiscount, deserialized.Discount);
        Assert.Equal(expectedSubtotal, deserialized.Subtotal);
        Assert.Equal(expectedTotalAmount, deserialized.TotalAmount);
        Assert.Equal(expectedTax, deserialized.Tax);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new RecurringBreakup
        {
            Discount = 0,
            Subtotal = 0,
            TotalAmount = 0,
            Tax = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new RecurringBreakup
        {
            Discount = 0,
            Subtotal = 0,
            TotalAmount = 0,
        };

        Assert.Null(model.Tax);
        Assert.False(model.RawData.ContainsKey("tax"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new RecurringBreakup
        {
            Discount = 0,
            Subtotal = 0,
            TotalAmount = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new RecurringBreakup
        {
            Discount = 0,
            Subtotal = 0,
            TotalAmount = 0,

            Tax = null,
        };

        Assert.Null(model.Tax);
        Assert.True(model.RawData.ContainsKey("tax"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new RecurringBreakup
        {
            Discount = 0,
            Subtotal = 0,
            TotalAmount = 0,

            Tax = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new RecurringBreakup
        {
            Discount = 0,
            Subtotal = 0,
            TotalAmount = 0,
            Tax = 0,
        };

        RecurringBreakup copied = new(model);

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
            AmountDueNow = 0,
            ProductID = "product_id",
            RecurringAmount = 0,
            DiscountCoverage = [new() { Code = "code", Covers = Covers.All }],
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
            NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            RecurringTax = 0,
            TaxDueNow = 0,
            TrialPeriodDays = 0,
        };

        int expectedAmountDueNow = 0;
        string expectedProductID = "product_id";
        int expectedRecurringAmount = 0;
        List<DiscountCoverage> expectedDiscountCoverage =
        [
            new() { Code = "code", Covers = Covers.All },
        ];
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
        DateTimeOffset expectedNextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        int expectedRecurringTax = 0;
        int expectedTaxDueNow = 0;
        int expectedTrialPeriodDays = 0;

        Assert.Equal(expectedAmountDueNow, model.AmountDueNow);
        Assert.Equal(expectedProductID, model.ProductID);
        Assert.Equal(expectedRecurringAmount, model.RecurringAmount);
        Assert.NotNull(model.DiscountCoverage);
        Assert.Equal(expectedDiscountCoverage.Count, model.DiscountCoverage.Count);
        for (int i = 0; i < expectedDiscountCoverage.Count; i++)
        {
            Assert.Equal(expectedDiscountCoverage[i], model.DiscountCoverage[i]);
        }
        Assert.NotNull(model.FuturePayments);
        Assert.Equal(expectedFuturePayments.Count, model.FuturePayments.Count);
        for (int i = 0; i < expectedFuturePayments.Count; i++)
        {
            Assert.Equal(expectedFuturePayments[i], model.FuturePayments[i]);
        }
        Assert.Equal(expectedNextBillingDate, model.NextBillingDate);
        Assert.Equal(expectedRecurringTax, model.RecurringTax);
        Assert.Equal(expectedTaxDueNow, model.TaxDueNow);
        Assert.Equal(expectedTrialPeriodDays, model.TrialPeriodDays);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Subscription
        {
            AmountDueNow = 0,
            ProductID = "product_id",
            RecurringAmount = 0,
            DiscountCoverage = [new() { Code = "code", Covers = Covers.All }],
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
            NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            RecurringTax = 0,
            TaxDueNow = 0,
            TrialPeriodDays = 0,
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
            AmountDueNow = 0,
            ProductID = "product_id",
            RecurringAmount = 0,
            DiscountCoverage = [new() { Code = "code", Covers = Covers.All }],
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
            NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            RecurringTax = 0,
            TaxDueNow = 0,
            TrialPeriodDays = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Subscription>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        int expectedAmountDueNow = 0;
        string expectedProductID = "product_id";
        int expectedRecurringAmount = 0;
        List<DiscountCoverage> expectedDiscountCoverage =
        [
            new() { Code = "code", Covers = Covers.All },
        ];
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
        DateTimeOffset expectedNextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        int expectedRecurringTax = 0;
        int expectedTaxDueNow = 0;
        int expectedTrialPeriodDays = 0;

        Assert.Equal(expectedAmountDueNow, deserialized.AmountDueNow);
        Assert.Equal(expectedProductID, deserialized.ProductID);
        Assert.Equal(expectedRecurringAmount, deserialized.RecurringAmount);
        Assert.NotNull(deserialized.DiscountCoverage);
        Assert.Equal(expectedDiscountCoverage.Count, deserialized.DiscountCoverage.Count);
        for (int i = 0; i < expectedDiscountCoverage.Count; i++)
        {
            Assert.Equal(expectedDiscountCoverage[i], deserialized.DiscountCoverage[i]);
        }
        Assert.NotNull(deserialized.FuturePayments);
        Assert.Equal(expectedFuturePayments.Count, deserialized.FuturePayments.Count);
        for (int i = 0; i < expectedFuturePayments.Count; i++)
        {
            Assert.Equal(expectedFuturePayments[i], deserialized.FuturePayments[i]);
        }
        Assert.Equal(expectedNextBillingDate, deserialized.NextBillingDate);
        Assert.Equal(expectedRecurringTax, deserialized.RecurringTax);
        Assert.Equal(expectedTaxDueNow, deserialized.TaxDueNow);
        Assert.Equal(expectedTrialPeriodDays, deserialized.TrialPeriodDays);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Subscription
        {
            AmountDueNow = 0,
            ProductID = "product_id",
            RecurringAmount = 0,
            DiscountCoverage = [new() { Code = "code", Covers = Covers.All }],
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
            NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            RecurringTax = 0,
            TaxDueNow = 0,
            TrialPeriodDays = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Subscription
        {
            AmountDueNow = 0,
            ProductID = "product_id",
            RecurringAmount = 0,
        };

        Assert.Null(model.DiscountCoverage);
        Assert.False(model.RawData.ContainsKey("discount_coverage"));
        Assert.Null(model.FuturePayments);
        Assert.False(model.RawData.ContainsKey("future_payments"));
        Assert.Null(model.NextBillingDate);
        Assert.False(model.RawData.ContainsKey("next_billing_date"));
        Assert.Null(model.RecurringTax);
        Assert.False(model.RawData.ContainsKey("recurring_tax"));
        Assert.Null(model.TaxDueNow);
        Assert.False(model.RawData.ContainsKey("tax_due_now"));
        Assert.Null(model.TrialPeriodDays);
        Assert.False(model.RawData.ContainsKey("trial_period_days"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Subscription
        {
            AmountDueNow = 0,
            ProductID = "product_id",
            RecurringAmount = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Subscription
        {
            AmountDueNow = 0,
            ProductID = "product_id",
            RecurringAmount = 0,

            DiscountCoverage = null,
            FuturePayments = null,
            NextBillingDate = null,
            RecurringTax = null,
            TaxDueNow = null,
            TrialPeriodDays = null,
        };

        Assert.Null(model.DiscountCoverage);
        Assert.True(model.RawData.ContainsKey("discount_coverage"));
        Assert.Null(model.FuturePayments);
        Assert.True(model.RawData.ContainsKey("future_payments"));
        Assert.Null(model.NextBillingDate);
        Assert.True(model.RawData.ContainsKey("next_billing_date"));
        Assert.Null(model.RecurringTax);
        Assert.True(model.RawData.ContainsKey("recurring_tax"));
        Assert.Null(model.TaxDueNow);
        Assert.True(model.RawData.ContainsKey("tax_due_now"));
        Assert.Null(model.TrialPeriodDays);
        Assert.True(model.RawData.ContainsKey("trial_period_days"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Subscription
        {
            AmountDueNow = 0,
            ProductID = "product_id",
            RecurringAmount = 0,

            DiscountCoverage = null,
            FuturePayments = null,
            NextBillingDate = null,
            RecurringTax = null,
            TaxDueNow = null,
            TrialPeriodDays = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Subscription
        {
            AmountDueNow = 0,
            ProductID = "product_id",
            RecurringAmount = 0,
            DiscountCoverage = [new() { Code = "code", Covers = Covers.All }],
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
            NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            RecurringTax = 0,
            TaxDueNow = 0,
            TrialPeriodDays = 0,
        };

        Subscription copied = new(model);

        Assert.Equal(model, copied);
    }
}
