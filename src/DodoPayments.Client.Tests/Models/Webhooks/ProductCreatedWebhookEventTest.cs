using System;
using System.Collections.Generic;
using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.CreditEntitlements;
using DodoPayments.Client.Models.Entitlements;
using DodoPayments.Client.Models.Misc;
using DodoPayments.Client.Models.Products;
using DodoPayments.Client.Models.Products.LocalizedPrices;
using DodoPayments.Client.Models.Webhooks;
using Subscriptions = DodoPayments.Client.Models.Subscriptions;

namespace DodoPayments.Client.Tests.Models.Webhooks;

public class ProductCreatedWebhookEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new ProductCreatedWebhookEvent
        {
            BusinessID = "business_id",
            Data = new()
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
                        ProrationBehavior = CbbProrationBehavior.Prorate,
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
                LicenseKeyDuration = new()
                {
                    Count = 0,
                    Interval = Subscriptions::TimeInterval.Day,
                },
                Name = "name",
                PricingMode = PricingMode.ByCurrency,
                ProductCollectionID = "product_collection_id",
                ReceiptNote = "receipt_note",
                IsArchived = true,
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string expectedBusinessID = "business_id";
        ProductCreatedWebhookEventData expectedData = new()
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
                    ProrationBehavior = CbbProrationBehavior.Prorate,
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
        DateTimeOffset expectedTimestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        JsonElement expectedType = JsonSerializer.SerializeToElement("product.created");

        Assert.Equal(expectedBusinessID, model.BusinessID);
        Assert.Equal(expectedData, model.Data);
        Assert.Equal(expectedTimestamp, model.Timestamp);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new ProductCreatedWebhookEvent
        {
            BusinessID = "business_id",
            Data = new()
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
                        ProrationBehavior = CbbProrationBehavior.Prorate,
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
                LicenseKeyDuration = new()
                {
                    Count = 0,
                    Interval = Subscriptions::TimeInterval.Day,
                },
                Name = "name",
                PricingMode = PricingMode.ByCurrency,
                ProductCollectionID = "product_collection_id",
                ReceiptNote = "receipt_note",
                IsArchived = true,
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ProductCreatedWebhookEvent>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new ProductCreatedWebhookEvent
        {
            BusinessID = "business_id",
            Data = new()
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
                        ProrationBehavior = CbbProrationBehavior.Prorate,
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
                LicenseKeyDuration = new()
                {
                    Count = 0,
                    Interval = Subscriptions::TimeInterval.Day,
                },
                Name = "name",
                PricingMode = PricingMode.ByCurrency,
                ProductCollectionID = "product_collection_id",
                ReceiptNote = "receipt_note",
                IsArchived = true,
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ProductCreatedWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedBusinessID = "business_id";
        ProductCreatedWebhookEventData expectedData = new()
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
                    ProrationBehavior = CbbProrationBehavior.Prorate,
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
        DateTimeOffset expectedTimestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        JsonElement expectedType = JsonSerializer.SerializeToElement("product.created");

        Assert.Equal(expectedBusinessID, deserialized.BusinessID);
        Assert.Equal(expectedData, deserialized.Data);
        Assert.Equal(expectedTimestamp, deserialized.Timestamp);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new ProductCreatedWebhookEvent
        {
            BusinessID = "business_id",
            Data = new()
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
                        ProrationBehavior = CbbProrationBehavior.Prorate,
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
                LicenseKeyDuration = new()
                {
                    Count = 0,
                    Interval = Subscriptions::TimeInterval.Day,
                },
                Name = "name",
                PricingMode = PricingMode.ByCurrency,
                ProductCollectionID = "product_collection_id",
                ReceiptNote = "receipt_note",
                IsArchived = true,
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new ProductCreatedWebhookEvent
        {
            BusinessID = "business_id",
            Data = new()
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
                        ProrationBehavior = CbbProrationBehavior.Prorate,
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
                LicenseKeyDuration = new()
                {
                    Count = 0,
                    Interval = Subscriptions::TimeInterval.Day,
                },
                Name = "name",
                PricingMode = PricingMode.ByCurrency,
                ProductCollectionID = "product_collection_id",
                ReceiptNote = "receipt_note",
                IsArchived = true,
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        ProductCreatedWebhookEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ProductCreatedWebhookEventDataTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new ProductCreatedWebhookEventData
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
                    ProrationBehavior = CbbProrationBehavior.Prorate,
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
        List<CreditEntitlementMappingResponse> expectedCreditEntitlements =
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
                ProrationBehavior = CbbProrationBehavior.Prorate,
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
        List<ProductEntitlementSummary> expectedEntitlements =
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
        string expectedProductID = "product_id";
        ApiEnum<string, TaxCategory> expectedTaxCategory = TaxCategory.DigitalProducts;
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        List<string> expectedAddons = ["string"];
        string expectedDescription = "description";
        ProductDigitalProductDelivery expectedDigitalProductDelivery = new()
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
        LicenseKeyDuration expectedLicenseKeyDuration = new()
        {
            Count = 0,
            Interval = Subscriptions::TimeInterval.Day,
        };
        string expectedName = "name";
        ApiEnum<string, PricingMode> expectedPricingMode = PricingMode.ByCurrency;
        string expectedProductCollectionID = "product_collection_id";
        string expectedReceiptNote = "receipt_note";
        bool expectedIsArchived = true;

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
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new ProductCreatedWebhookEventData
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
                    ProrationBehavior = CbbProrationBehavior.Prorate,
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
        var deserialized = JsonSerializer.Deserialize<ProductCreatedWebhookEventData>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new ProductCreatedWebhookEventData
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
                    ProrationBehavior = CbbProrationBehavior.Prorate,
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
        var deserialized = JsonSerializer.Deserialize<ProductCreatedWebhookEventData>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedBrandID = "brand_id";
        string expectedBusinessID = "business_id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        List<CreditEntitlementMappingResponse> expectedCreditEntitlements =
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
                ProrationBehavior = CbbProrationBehavior.Prorate,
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
        List<ProductEntitlementSummary> expectedEntitlements =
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
        string expectedProductID = "product_id";
        ApiEnum<string, TaxCategory> expectedTaxCategory = TaxCategory.DigitalProducts;
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        List<string> expectedAddons = ["string"];
        string expectedDescription = "description";
        ProductDigitalProductDelivery expectedDigitalProductDelivery = new()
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
        LicenseKeyDuration expectedLicenseKeyDuration = new()
        {
            Count = 0,
            Interval = Subscriptions::TimeInterval.Day,
        };
        string expectedName = "name";
        ApiEnum<string, PricingMode> expectedPricingMode = PricingMode.ByCurrency;
        string expectedProductCollectionID = "product_collection_id";
        string expectedReceiptNote = "receipt_note";
        bool expectedIsArchived = true;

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
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new ProductCreatedWebhookEventData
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
                    ProrationBehavior = CbbProrationBehavior.Prorate,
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
        var model = new ProductCreatedWebhookEventData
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
                    ProrationBehavior = CbbProrationBehavior.Prorate,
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
        var model = new ProductCreatedWebhookEventData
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
                    ProrationBehavior = CbbProrationBehavior.Prorate,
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
        var model = new ProductCreatedWebhookEventData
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
                    ProrationBehavior = CbbProrationBehavior.Prorate,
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
        var model = new ProductCreatedWebhookEventData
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
                    ProrationBehavior = CbbProrationBehavior.Prorate,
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
        var model = new ProductCreatedWebhookEventData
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
                    ProrationBehavior = CbbProrationBehavior.Prorate,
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
        var model = new ProductCreatedWebhookEventData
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
                    ProrationBehavior = CbbProrationBehavior.Prorate,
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
        var model = new ProductCreatedWebhookEventData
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
                    ProrationBehavior = CbbProrationBehavior.Prorate,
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
        var model = new ProductCreatedWebhookEventData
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
                    ProrationBehavior = CbbProrationBehavior.Prorate,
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
        var model = new ProductCreatedWebhookEventData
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
                    ProrationBehavior = CbbProrationBehavior.Prorate,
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

        ProductCreatedWebhookEventData copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ProductCreatedWebhookEventDataIntersectionMember1Test : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new ProductCreatedWebhookEventDataIntersectionMember1 { IsArchived = true };

        bool expectedIsArchived = true;

        Assert.Equal(expectedIsArchived, model.IsArchived);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new ProductCreatedWebhookEventDataIntersectionMember1 { IsArchived = true };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<ProductCreatedWebhookEventDataIntersectionMember1>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new ProductCreatedWebhookEventDataIntersectionMember1 { IsArchived = true };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<ProductCreatedWebhookEventDataIntersectionMember1>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        bool expectedIsArchived = true;

        Assert.Equal(expectedIsArchived, deserialized.IsArchived);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new ProductCreatedWebhookEventDataIntersectionMember1 { IsArchived = true };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new ProductCreatedWebhookEventDataIntersectionMember1 { IsArchived = true };

        ProductCreatedWebhookEventDataIntersectionMember1 copied = new(model);

        Assert.Equal(model, copied);
    }
}
