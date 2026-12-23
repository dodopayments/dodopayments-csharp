using System;
using System.Collections.Generic;
using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.Entitlements;
using DodoPayments.Client.Models.Misc;
using DodoPayments.Client.Models.Products;
using DodoPayments.Client.Models.Products.LocalizedPrices;

namespace DodoPayments.Client.Tests.Models.Products;

public class ProductListPageResponseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new ProductListPageResponse
        {
            Items =
            [
                new()
                {
                    BrandID = "brand_id",
                    BusinessID = "business_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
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
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    ProductID = "product_id",
                    TaxCategory = TaxCategory.DigitalProducts,
                    UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Currency = Currency.Aed,
                    Description = "description",
                    Image = "image",
                    Name = "name",
                    Price = 0,
                    PriceDetail = new OneTimePrice()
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
                    TaxInclusive = true,
                },
            ],
        };

        List<ProductListResponse> expectedItems =
        [
            new()
            {
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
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
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                ProductID = "product_id",
                TaxCategory = TaxCategory.DigitalProducts,
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Currency = Currency.Aed,
                Description = "description",
                Image = "image",
                Name = "name",
                Price = 0,
                PriceDetail = new OneTimePrice()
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
                TaxInclusive = true,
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
        var model = new ProductListPageResponse
        {
            Items =
            [
                new()
                {
                    BrandID = "brand_id",
                    BusinessID = "business_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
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
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    ProductID = "product_id",
                    TaxCategory = TaxCategory.DigitalProducts,
                    UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Currency = Currency.Aed,
                    Description = "description",
                    Image = "image",
                    Name = "name",
                    Price = 0,
                    PriceDetail = new OneTimePrice()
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
                    TaxInclusive = true,
                },
            ],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ProductListPageResponse>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new ProductListPageResponse
        {
            Items =
            [
                new()
                {
                    BrandID = "brand_id",
                    BusinessID = "business_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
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
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    ProductID = "product_id",
                    TaxCategory = TaxCategory.DigitalProducts,
                    UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Currency = Currency.Aed,
                    Description = "description",
                    Image = "image",
                    Name = "name",
                    Price = 0,
                    PriceDetail = new OneTimePrice()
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
                    TaxInclusive = true,
                },
            ],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ProductListPageResponse>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<ProductListResponse> expectedItems =
        [
            new()
            {
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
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
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                ProductID = "product_id",
                TaxCategory = TaxCategory.DigitalProducts,
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Currency = Currency.Aed,
                Description = "description",
                Image = "image",
                Name = "name",
                Price = 0,
                PriceDetail = new OneTimePrice()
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
                TaxInclusive = true,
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
        var model = new ProductListPageResponse
        {
            Items =
            [
                new()
                {
                    BrandID = "brand_id",
                    BusinessID = "business_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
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
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    ProductID = "product_id",
                    TaxCategory = TaxCategory.DigitalProducts,
                    UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Currency = Currency.Aed,
                    Description = "description",
                    Image = "image",
                    Name = "name",
                    Price = 0,
                    PriceDetail = new OneTimePrice()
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
                    TaxInclusive = true,
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new ProductListPageResponse
        {
            Items =
            [
                new()
                {
                    BrandID = "brand_id",
                    BusinessID = "business_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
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
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    ProductID = "product_id",
                    TaxCategory = TaxCategory.DigitalProducts,
                    UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Currency = Currency.Aed,
                    Description = "description",
                    Image = "image",
                    Name = "name",
                    Price = 0,
                    PriceDetail = new OneTimePrice()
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
                    TaxInclusive = true,
                },
            ],
        };

        ProductListPageResponse copied = new(model);

        Assert.Equal(model, copied);
    }
}
