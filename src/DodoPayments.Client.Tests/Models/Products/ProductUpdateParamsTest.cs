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

public class ProductUpdateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new ProductUpdateParams
        {
            ID = "pdt_R8AWMPiV8RyJElcCKvAID",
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
                Files = ["182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e"],
                Instructions = "instructions",
            },
            Entitlements = [new("entitlement_id")],
            ImageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            LicenseKeyActivationMessage = "license_key_activation_message",
            LicenseKeyActivationsLimit = 0,
            LicenseKeyDuration = new() { Count = 0, Interval = Subscriptions::TimeInterval.Day },
            LicenseKeyEnabled = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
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
            PricingMode = PricingMode.ByCurrency,
            ReceiptNote = "receipt_note",
            TaxCategory = TaxCategory.DigitalProducts,
        };

        string expectedID = "pdt_R8AWMPiV8RyJElcCKvAID";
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
        ProductUpdateParamsDigitalProductDelivery expectedDigitalProductDelivery = new()
        {
            ExternalUrl = "external_url",
            Files = ["182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e"],
            Instructions = "instructions",
        };
        List<AttachProductEntitlement> expectedEntitlements = [new("entitlement_id")];
        string expectedImageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        string expectedLicenseKeyActivationMessage = "license_key_activation_message";
        int expectedLicenseKeyActivationsLimit = 0;
        LicenseKeyDuration expectedLicenseKeyDuration = new()
        {
            Count = 0,
            Interval = Subscriptions::TimeInterval.Day,
        };
        bool expectedLicenseKeyEnabled = true;
        Dictionary<string, MetadataItem> expectedMetadata = new() { { "foo", "string" } };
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
        ApiEnum<string, PricingMode> expectedPricingMode = PricingMode.ByCurrency;
        string expectedReceiptNote = "receipt_note";
        ApiEnum<string, TaxCategory> expectedTaxCategory = TaxCategory.DigitalProducts;

        Assert.Equal(expectedID, parameters.ID);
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
        Assert.Equal(expectedImageID, parameters.ImageID);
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
        Assert.Equal(expectedName, parameters.Name);
        Assert.Equal(expectedPrice, parameters.Price);
        Assert.Equal(expectedPricingMode, parameters.PricingMode);
        Assert.Equal(expectedReceiptNote, parameters.ReceiptNote);
        Assert.Equal(expectedTaxCategory, parameters.TaxCategory);
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new ProductUpdateParams { ID = "pdt_R8AWMPiV8RyJElcCKvAID" };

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
        Assert.Null(parameters.ImageID);
        Assert.False(parameters.RawBodyData.ContainsKey("image_id"));
        Assert.Null(parameters.LicenseKeyActivationMessage);
        Assert.False(parameters.RawBodyData.ContainsKey("license_key_activation_message"));
        Assert.Null(parameters.LicenseKeyActivationsLimit);
        Assert.False(parameters.RawBodyData.ContainsKey("license_key_activations_limit"));
        Assert.Null(parameters.LicenseKeyDuration);
        Assert.False(parameters.RawBodyData.ContainsKey("license_key_duration"));
        Assert.Null(parameters.LicenseKeyEnabled);
        Assert.False(parameters.RawBodyData.ContainsKey("license_key_enabled"));
        Assert.Null(parameters.Metadata);
        Assert.False(parameters.RawBodyData.ContainsKey("metadata"));
        Assert.Null(parameters.Name);
        Assert.False(parameters.RawBodyData.ContainsKey("name"));
        Assert.Null(parameters.Price);
        Assert.False(parameters.RawBodyData.ContainsKey("price"));
        Assert.Null(parameters.PricingMode);
        Assert.False(parameters.RawBodyData.ContainsKey("pricing_mode"));
        Assert.Null(parameters.ReceiptNote);
        Assert.False(parameters.RawBodyData.ContainsKey("receipt_note"));
        Assert.Null(parameters.TaxCategory);
        Assert.False(parameters.RawBodyData.ContainsKey("tax_category"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new ProductUpdateParams
        {
            ID = "pdt_R8AWMPiV8RyJElcCKvAID",

            Addons = null,
            BrandID = null,
            CreditEntitlements = null,
            Description = null,
            DigitalProductDelivery = null,
            Entitlements = null,
            ImageID = null,
            LicenseKeyActivationMessage = null,
            LicenseKeyActivationsLimit = null,
            LicenseKeyDuration = null,
            LicenseKeyEnabled = null,
            Metadata = null,
            Name = null,
            Price = null,
            PricingMode = null,
            ReceiptNote = null,
            TaxCategory = null,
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
        Assert.Null(parameters.ImageID);
        Assert.True(parameters.RawBodyData.ContainsKey("image_id"));
        Assert.Null(parameters.LicenseKeyActivationMessage);
        Assert.True(parameters.RawBodyData.ContainsKey("license_key_activation_message"));
        Assert.Null(parameters.LicenseKeyActivationsLimit);
        Assert.True(parameters.RawBodyData.ContainsKey("license_key_activations_limit"));
        Assert.Null(parameters.LicenseKeyDuration);
        Assert.True(parameters.RawBodyData.ContainsKey("license_key_duration"));
        Assert.Null(parameters.LicenseKeyEnabled);
        Assert.True(parameters.RawBodyData.ContainsKey("license_key_enabled"));
        Assert.Null(parameters.Metadata);
        Assert.True(parameters.RawBodyData.ContainsKey("metadata"));
        Assert.Null(parameters.Name);
        Assert.True(parameters.RawBodyData.ContainsKey("name"));
        Assert.Null(parameters.Price);
        Assert.True(parameters.RawBodyData.ContainsKey("price"));
        Assert.Null(parameters.PricingMode);
        Assert.True(parameters.RawBodyData.ContainsKey("pricing_mode"));
        Assert.Null(parameters.ReceiptNote);
        Assert.True(parameters.RawBodyData.ContainsKey("receipt_note"));
        Assert.Null(parameters.TaxCategory);
        Assert.True(parameters.RawBodyData.ContainsKey("tax_category"));
    }

    [Fact]
    public void Url_Works()
    {
        ProductUpdateParams parameters = new() { ID = "pdt_R8AWMPiV8RyJElcCKvAID" };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://live.dodopayments.com/products/pdt_R8AWMPiV8RyJElcCKvAID"),
                url
            )
        );
    }

    [Fact]
    public void Url_EscapesPathParams()
    {
        ProductUpdateParams parameters = new() { ID = "../a b?c" };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://live.dodopayments.com/products/..%2Fa%20b%3Fc"),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new ProductUpdateParams
        {
            ID = "pdt_R8AWMPiV8RyJElcCKvAID",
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
                Files = ["182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e"],
                Instructions = "instructions",
            },
            Entitlements = [new("entitlement_id")],
            ImageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            LicenseKeyActivationMessage = "license_key_activation_message",
            LicenseKeyActivationsLimit = 0,
            LicenseKeyDuration = new() { Count = 0, Interval = Subscriptions::TimeInterval.Day },
            LicenseKeyEnabled = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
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
            PricingMode = PricingMode.ByCurrency,
            ReceiptNote = "receipt_note",
            TaxCategory = TaxCategory.DigitalProducts,
        };

        ProductUpdateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class ProductUpdateParamsDigitalProductDeliveryTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new ProductUpdateParamsDigitalProductDelivery
        {
            ExternalUrl = "external_url",
            Files = ["182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e"],
            Instructions = "instructions",
        };

        string expectedExternalUrl = "external_url";
        List<string> expectedFiles = ["182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e"];
        string expectedInstructions = "instructions";

        Assert.Equal(expectedExternalUrl, model.ExternalUrl);
        Assert.NotNull(model.Files);
        Assert.Equal(expectedFiles.Count, model.Files.Count);
        for (int i = 0; i < expectedFiles.Count; i++)
        {
            Assert.Equal(expectedFiles[i], model.Files[i]);
        }
        Assert.Equal(expectedInstructions, model.Instructions);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new ProductUpdateParamsDigitalProductDelivery
        {
            ExternalUrl = "external_url",
            Files = ["182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e"],
            Instructions = "instructions",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ProductUpdateParamsDigitalProductDelivery>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new ProductUpdateParamsDigitalProductDelivery
        {
            ExternalUrl = "external_url",
            Files = ["182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e"],
            Instructions = "instructions",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ProductUpdateParamsDigitalProductDelivery>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedExternalUrl = "external_url";
        List<string> expectedFiles = ["182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e"];
        string expectedInstructions = "instructions";

        Assert.Equal(expectedExternalUrl, deserialized.ExternalUrl);
        Assert.NotNull(deserialized.Files);
        Assert.Equal(expectedFiles.Count, deserialized.Files.Count);
        for (int i = 0; i < expectedFiles.Count; i++)
        {
            Assert.Equal(expectedFiles[i], deserialized.Files[i]);
        }
        Assert.Equal(expectedInstructions, deserialized.Instructions);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new ProductUpdateParamsDigitalProductDelivery
        {
            ExternalUrl = "external_url",
            Files = ["182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e"],
            Instructions = "instructions",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new ProductUpdateParamsDigitalProductDelivery { };

        Assert.Null(model.ExternalUrl);
        Assert.False(model.RawData.ContainsKey("external_url"));
        Assert.Null(model.Files);
        Assert.False(model.RawData.ContainsKey("files"));
        Assert.Null(model.Instructions);
        Assert.False(model.RawData.ContainsKey("instructions"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new ProductUpdateParamsDigitalProductDelivery { };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new ProductUpdateParamsDigitalProductDelivery
        {
            ExternalUrl = null,
            Files = null,
            Instructions = null,
        };

        Assert.Null(model.ExternalUrl);
        Assert.True(model.RawData.ContainsKey("external_url"));
        Assert.Null(model.Files);
        Assert.True(model.RawData.ContainsKey("files"));
        Assert.Null(model.Instructions);
        Assert.True(model.RawData.ContainsKey("instructions"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new ProductUpdateParamsDigitalProductDelivery
        {
            ExternalUrl = null,
            Files = null,
            Instructions = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new ProductUpdateParamsDigitalProductDelivery
        {
            ExternalUrl = "external_url",
            Files = ["182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e"],
            Instructions = "instructions",
        };

        ProductUpdateParamsDigitalProductDelivery copied = new(model);

        Assert.Equal(model, copied);
    }
}
