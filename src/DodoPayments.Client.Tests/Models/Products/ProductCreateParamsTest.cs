using System;
using System.Collections.Generic;
using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.CreditEntitlements;
using DodoPayments.Client.Models.Misc;
using DodoPayments.Client.Models.Products;
using DodoPayments.Client.Models.Products.LocalizedPrices;
using Subscriptions = DodoPayments.Client.Models.Subscriptions;

namespace DodoPayments.Client.Tests.Models.Products;

public class ProductCreateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new ProductCreateParams
        {
            Name = "name",
            Price = new OneTimePrice()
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
            TaxCategory = TaxCategory.DigitalProducts,
            Addons = ["string"],
            BrandID = "brand_id",
            CreditEntitlements =
            [
                new()
                {
                    CreditEntitlementID = "credit_entitlement_id",
                    CreditsAmount = "credits_amount",
                    AutoTopUp = new()
                    {
                        Enabled = true,
                        Credits = "credits",
                        MaxRefillsPerPeriod = 0,
                        Threshold = "threshold",
                    },
                    Currency = Currency.Aed,
                    ExpiresAfterDays = 0,
                    ExpiresAtRenewal = true,
                    LowBalanceThresholdPercent = 0,
                    MaxRolloverCount = 0,
                    OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                    OverageEnabled = true,
                    OverageLimit = "overage_limit",
                    PricePerUnit = "price_per_unit",
                    ProrationBehavior = CbbProrationBehavior.Prorate,
                    RolloverEnabled = true,
                    RolloverPercentage = 0,
                    RolloverTimeframeCount = 0,
                    RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                    TrialCredits = "trial_credits",
                    TrialCreditsExpireAfterTrial = true,
                },
            ],
            Description = "description",
            DigitalProductDelivery = new()
            {
                ExternalUrl = "external_url",
                Instructions = "instructions",
            },
            Entitlements = [new("entitlement_id")],
            LicenseKeyActivationMessage = "license_key_activation_message",
            LicenseKeyActivationsLimit = 0,
            LicenseKeyDuration = new() { Count = 0, Interval = Subscriptions::TimeInterval.Day },
            LicenseKeyEnabled = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PricingMode = PricingMode.ByCurrency,
            ReceiptNote = "receipt_note",
        };

        string expectedName = "name";
        Price expectedPrice = new OneTimePrice()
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
        ApiEnum<string, TaxCategory> expectedTaxCategory = TaxCategory.DigitalProducts;
        List<string> expectedAddons = ["string"];
        string expectedBrandID = "brand_id";
        List<AttachCreditEntitlement> expectedCreditEntitlements =
        [
            new()
            {
                CreditEntitlementID = "credit_entitlement_id",
                CreditsAmount = "credits_amount",
                AutoTopUp = new()
                {
                    Enabled = true,
                    Credits = "credits",
                    MaxRefillsPerPeriod = 0,
                    Threshold = "threshold",
                },
                Currency = Currency.Aed,
                ExpiresAfterDays = 0,
                ExpiresAtRenewal = true,
                LowBalanceThresholdPercent = 0,
                MaxRolloverCount = 0,
                OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                OverageEnabled = true,
                OverageLimit = "overage_limit",
                PricePerUnit = "price_per_unit",
                ProrationBehavior = CbbProrationBehavior.Prorate,
                RolloverEnabled = true,
                RolloverPercentage = 0,
                RolloverTimeframeCount = 0,
                RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                TrialCredits = "trial_credits",
                TrialCreditsExpireAfterTrial = true,
            },
        ];
        string expectedDescription = "description";
        DigitalProductDelivery expectedDigitalProductDelivery = new()
        {
            ExternalUrl = "external_url",
            Instructions = "instructions",
        };
        List<AttachProductEntitlement> expectedEntitlements = [new("entitlement_id")];
        string expectedLicenseKeyActivationMessage = "license_key_activation_message";
        int expectedLicenseKeyActivationsLimit = 0;
        LicenseKeyDuration expectedLicenseKeyDuration = new()
        {
            Count = 0,
            Interval = Subscriptions::TimeInterval.Day,
        };
        bool expectedLicenseKeyEnabled = true;
        Dictionary<string, MetadataItem> expectedMetadata = new() { { "foo", "string" } };
        ApiEnum<string, PricingMode> expectedPricingMode = PricingMode.ByCurrency;
        string expectedReceiptNote = "receipt_note";

        Assert.Equal(expectedName, parameters.Name);
        Assert.Equal(expectedPrice, parameters.Price);
        Assert.Equal(expectedTaxCategory, parameters.TaxCategory);
        Assert.NotNull(parameters.Addons);
        Assert.Equal(expectedAddons.Count, parameters.Addons.Count);
        for (int i = 0; i < expectedAddons.Count; i++)
        {
            Assert.Equal(expectedAddons[i], parameters.Addons[i]);
        }
        Assert.Equal(expectedBrandID, parameters.BrandID);
        Assert.NotNull(parameters.CreditEntitlements);
        Assert.Equal(expectedCreditEntitlements.Count, parameters.CreditEntitlements.Count);
        for (int i = 0; i < expectedCreditEntitlements.Count; i++)
        {
            Assert.Equal(expectedCreditEntitlements[i], parameters.CreditEntitlements[i]);
        }
        Assert.Equal(expectedDescription, parameters.Description);
        Assert.Equal(expectedDigitalProductDelivery, parameters.DigitalProductDelivery);
        Assert.NotNull(parameters.Entitlements);
        Assert.Equal(expectedEntitlements.Count, parameters.Entitlements.Count);
        for (int i = 0; i < expectedEntitlements.Count; i++)
        {
            Assert.Equal(expectedEntitlements[i], parameters.Entitlements[i]);
        }
        Assert.Equal(expectedLicenseKeyActivationMessage, parameters.LicenseKeyActivationMessage);
        Assert.Equal(expectedLicenseKeyActivationsLimit, parameters.LicenseKeyActivationsLimit);
        Assert.Equal(expectedLicenseKeyDuration, parameters.LicenseKeyDuration);
        Assert.Equal(expectedLicenseKeyEnabled, parameters.LicenseKeyEnabled);
        Assert.NotNull(parameters.Metadata);
        Assert.Equal(expectedMetadata.Count, parameters.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(parameters.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, parameters.Metadata[item.Key]);
        }
        Assert.Equal(expectedPricingMode, parameters.PricingMode);
        Assert.Equal(expectedReceiptNote, parameters.ReceiptNote);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new ProductCreateParams
        {
            Name = "name",
            Price = new OneTimePrice()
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
            TaxCategory = TaxCategory.DigitalProducts,
            Addons = ["string"],
            BrandID = "brand_id",
            CreditEntitlements =
            [
                new()
                {
                    CreditEntitlementID = "credit_entitlement_id",
                    CreditsAmount = "credits_amount",
                    AutoTopUp = new()
                    {
                        Enabled = true,
                        Credits = "credits",
                        MaxRefillsPerPeriod = 0,
                        Threshold = "threshold",
                    },
                    Currency = Currency.Aed,
                    ExpiresAfterDays = 0,
                    ExpiresAtRenewal = true,
                    LowBalanceThresholdPercent = 0,
                    MaxRolloverCount = 0,
                    OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                    OverageEnabled = true,
                    OverageLimit = "overage_limit",
                    PricePerUnit = "price_per_unit",
                    ProrationBehavior = CbbProrationBehavior.Prorate,
                    RolloverEnabled = true,
                    RolloverPercentage = 0,
                    RolloverTimeframeCount = 0,
                    RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                    TrialCredits = "trial_credits",
                    TrialCreditsExpireAfterTrial = true,
                },
            ],
            Description = "description",
            DigitalProductDelivery = new()
            {
                ExternalUrl = "external_url",
                Instructions = "instructions",
            },
            Entitlements = [new("entitlement_id")],
            LicenseKeyActivationMessage = "license_key_activation_message",
            LicenseKeyActivationsLimit = 0,
            LicenseKeyDuration = new() { Count = 0, Interval = Subscriptions::TimeInterval.Day },
            LicenseKeyEnabled = true,
            PricingMode = PricingMode.ByCurrency,
            ReceiptNote = "receipt_note",
        };

        Assert.Null(parameters.Metadata);
        Assert.False(parameters.RawBodyData.ContainsKey("metadata"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new ProductCreateParams
        {
            Name = "name",
            Price = new OneTimePrice()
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
            TaxCategory = TaxCategory.DigitalProducts,
            Addons = ["string"],
            BrandID = "brand_id",
            CreditEntitlements =
            [
                new()
                {
                    CreditEntitlementID = "credit_entitlement_id",
                    CreditsAmount = "credits_amount",
                    AutoTopUp = new()
                    {
                        Enabled = true,
                        Credits = "credits",
                        MaxRefillsPerPeriod = 0,
                        Threshold = "threshold",
                    },
                    Currency = Currency.Aed,
                    ExpiresAfterDays = 0,
                    ExpiresAtRenewal = true,
                    LowBalanceThresholdPercent = 0,
                    MaxRolloverCount = 0,
                    OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                    OverageEnabled = true,
                    OverageLimit = "overage_limit",
                    PricePerUnit = "price_per_unit",
                    ProrationBehavior = CbbProrationBehavior.Prorate,
                    RolloverEnabled = true,
                    RolloverPercentage = 0,
                    RolloverTimeframeCount = 0,
                    RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                    TrialCredits = "trial_credits",
                    TrialCreditsExpireAfterTrial = true,
                },
            ],
            Description = "description",
            DigitalProductDelivery = new()
            {
                ExternalUrl = "external_url",
                Instructions = "instructions",
            },
            Entitlements = [new("entitlement_id")],
            LicenseKeyActivationMessage = "license_key_activation_message",
            LicenseKeyActivationsLimit = 0,
            LicenseKeyDuration = new() { Count = 0, Interval = Subscriptions::TimeInterval.Day },
            LicenseKeyEnabled = true,
            PricingMode = PricingMode.ByCurrency,
            ReceiptNote = "receipt_note",

            // Null should be interpreted as omitted for these properties
            Metadata = null,
        };

        Assert.Null(parameters.Metadata);
        Assert.False(parameters.RawBodyData.ContainsKey("metadata"));
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new ProductCreateParams
        {
            Name = "name",
            Price = new OneTimePrice()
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
            TaxCategory = TaxCategory.DigitalProducts,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
        };

        Assert.Null(parameters.Addons);
        Assert.False(parameters.RawBodyData.ContainsKey("addons"));
        Assert.Null(parameters.BrandID);
        Assert.False(parameters.RawBodyData.ContainsKey("brand_id"));
        Assert.Null(parameters.CreditEntitlements);
        Assert.False(parameters.RawBodyData.ContainsKey("credit_entitlements"));
        Assert.Null(parameters.Description);
        Assert.False(parameters.RawBodyData.ContainsKey("description"));
        Assert.Null(parameters.DigitalProductDelivery);
        Assert.False(parameters.RawBodyData.ContainsKey("digital_product_delivery"));
        Assert.Null(parameters.Entitlements);
        Assert.False(parameters.RawBodyData.ContainsKey("entitlements"));
        Assert.Null(parameters.LicenseKeyActivationMessage);
        Assert.False(parameters.RawBodyData.ContainsKey("license_key_activation_message"));
        Assert.Null(parameters.LicenseKeyActivationsLimit);
        Assert.False(parameters.RawBodyData.ContainsKey("license_key_activations_limit"));
        Assert.Null(parameters.LicenseKeyDuration);
        Assert.False(parameters.RawBodyData.ContainsKey("license_key_duration"));
        Assert.Null(parameters.LicenseKeyEnabled);
        Assert.False(parameters.RawBodyData.ContainsKey("license_key_enabled"));
        Assert.Null(parameters.PricingMode);
        Assert.False(parameters.RawBodyData.ContainsKey("pricing_mode"));
        Assert.Null(parameters.ReceiptNote);
        Assert.False(parameters.RawBodyData.ContainsKey("receipt_note"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new ProductCreateParams
        {
            Name = "name",
            Price = new OneTimePrice()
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
            TaxCategory = TaxCategory.DigitalProducts,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },

            Addons = null,
            BrandID = null,
            CreditEntitlements = null,
            Description = null,
            DigitalProductDelivery = null,
            Entitlements = null,
            LicenseKeyActivationMessage = null,
            LicenseKeyActivationsLimit = null,
            LicenseKeyDuration = null,
            LicenseKeyEnabled = null,
            PricingMode = null,
            ReceiptNote = null,
        };

        Assert.Null(parameters.Addons);
        Assert.True(parameters.RawBodyData.ContainsKey("addons"));
        Assert.Null(parameters.BrandID);
        Assert.True(parameters.RawBodyData.ContainsKey("brand_id"));
        Assert.Null(parameters.CreditEntitlements);
        Assert.True(parameters.RawBodyData.ContainsKey("credit_entitlements"));
        Assert.Null(parameters.Description);
        Assert.True(parameters.RawBodyData.ContainsKey("description"));
        Assert.Null(parameters.DigitalProductDelivery);
        Assert.True(parameters.RawBodyData.ContainsKey("digital_product_delivery"));
        Assert.Null(parameters.Entitlements);
        Assert.True(parameters.RawBodyData.ContainsKey("entitlements"));
        Assert.Null(parameters.LicenseKeyActivationMessage);
        Assert.True(parameters.RawBodyData.ContainsKey("license_key_activation_message"));
        Assert.Null(parameters.LicenseKeyActivationsLimit);
        Assert.True(parameters.RawBodyData.ContainsKey("license_key_activations_limit"));
        Assert.Null(parameters.LicenseKeyDuration);
        Assert.True(parameters.RawBodyData.ContainsKey("license_key_duration"));
        Assert.Null(parameters.LicenseKeyEnabled);
        Assert.True(parameters.RawBodyData.ContainsKey("license_key_enabled"));
        Assert.Null(parameters.PricingMode);
        Assert.True(parameters.RawBodyData.ContainsKey("pricing_mode"));
        Assert.Null(parameters.ReceiptNote);
        Assert.True(parameters.RawBodyData.ContainsKey("receipt_note"));
    }

    [Fact]
    public void Url_Works()
    {
        ProductCreateParams parameters = new()
        {
            Name = "name",
            Price = new OneTimePrice()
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
            TaxCategory = TaxCategory.DigitalProducts,
        };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(TestBase.UrisEqual(new Uri("https://live.dodopayments.com/products"), url));
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new ProductCreateParams
        {
            Name = "name",
            Price = new OneTimePrice()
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
            TaxCategory = TaxCategory.DigitalProducts,
            Addons = ["string"],
            BrandID = "brand_id",
            CreditEntitlements =
            [
                new()
                {
                    CreditEntitlementID = "credit_entitlement_id",
                    CreditsAmount = "credits_amount",
                    AutoTopUp = new()
                    {
                        Enabled = true,
                        Credits = "credits",
                        MaxRefillsPerPeriod = 0,
                        Threshold = "threshold",
                    },
                    Currency = Currency.Aed,
                    ExpiresAfterDays = 0,
                    ExpiresAtRenewal = true,
                    LowBalanceThresholdPercent = 0,
                    MaxRolloverCount = 0,
                    OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                    OverageEnabled = true,
                    OverageLimit = "overage_limit",
                    PricePerUnit = "price_per_unit",
                    ProrationBehavior = CbbProrationBehavior.Prorate,
                    RolloverEnabled = true,
                    RolloverPercentage = 0,
                    RolloverTimeframeCount = 0,
                    RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                    TrialCredits = "trial_credits",
                    TrialCreditsExpireAfterTrial = true,
                },
            ],
            Description = "description",
            DigitalProductDelivery = new()
            {
                ExternalUrl = "external_url",
                Instructions = "instructions",
            },
            Entitlements = [new("entitlement_id")],
            LicenseKeyActivationMessage = "license_key_activation_message",
            LicenseKeyActivationsLimit = 0,
            LicenseKeyDuration = new() { Count = 0, Interval = Subscriptions::TimeInterval.Day },
            LicenseKeyEnabled = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PricingMode = PricingMode.ByCurrency,
            ReceiptNote = "receipt_note",
        };

        ProductCreateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class DigitalProductDeliveryTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new DigitalProductDelivery
        {
            ExternalUrl = "external_url",
            Instructions = "instructions",
        };

        string expectedExternalUrl = "external_url";
        string expectedInstructions = "instructions";

        Assert.Equal(expectedExternalUrl, model.ExternalUrl);
        Assert.Equal(expectedInstructions, model.Instructions);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new DigitalProductDelivery
        {
            ExternalUrl = "external_url",
            Instructions = "instructions",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<DigitalProductDelivery>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new DigitalProductDelivery
        {
            ExternalUrl = "external_url",
            Instructions = "instructions",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<DigitalProductDelivery>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedExternalUrl = "external_url";
        string expectedInstructions = "instructions";

        Assert.Equal(expectedExternalUrl, deserialized.ExternalUrl);
        Assert.Equal(expectedInstructions, deserialized.Instructions);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new DigitalProductDelivery
        {
            ExternalUrl = "external_url",
            Instructions = "instructions",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new DigitalProductDelivery { };

        Assert.Null(model.ExternalUrl);
        Assert.False(model.RawData.ContainsKey("external_url"));
        Assert.Null(model.Instructions);
        Assert.False(model.RawData.ContainsKey("instructions"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new DigitalProductDelivery { };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new DigitalProductDelivery { ExternalUrl = null, Instructions = null };

        Assert.Null(model.ExternalUrl);
        Assert.True(model.RawData.ContainsKey("external_url"));
        Assert.Null(model.Instructions);
        Assert.True(model.RawData.ContainsKey("instructions"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new DigitalProductDelivery { ExternalUrl = null, Instructions = null };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new DigitalProductDelivery
        {
            ExternalUrl = "external_url",
            Instructions = "instructions",
        };

        DigitalProductDelivery copied = new(model);

        Assert.Equal(model, copied);
    }
}
