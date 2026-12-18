using System;
using System.Collections.Generic;
using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.Addons;
using DodoPayments.Client.Models.Misc;

namespace DodoPayments.Client.Tests.Models.Addons;

public class AddonResponseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new AddonResponse
        {
            ID = "id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = Currency.Aed,
            MinQuantity = 0,
            Name = "name",
            Price = 0,
            PricingModel = AddonPricingModel.Flat,
            TaxCategory = TaxCategory.DigitalProducts,
            TrialBilling = AddonTrialBilling.AtTrialEnd,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Description = "description",
            Image = "image",
            MaxQuantity = 0,
            PriceTiers =
            [
                new()
                {
                    Min = 0,
                    UnitPrice = 0,
                    Max = 0,
                },
            ],
        };

        string expectedID = "id";
        string expectedBusinessID = "business_id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, Currency> expectedCurrency = Currency.Aed;
        int expectedMinQuantity = 0;
        string expectedName = "name";
        int expectedPrice = 0;
        ApiEnum<string, AddonPricingModel> expectedPricingModel = AddonPricingModel.Flat;
        ApiEnum<string, TaxCategory> expectedTaxCategory = TaxCategory.DigitalProducts;
        ApiEnum<string, AddonTrialBilling> expectedTrialBilling = AddonTrialBilling.AtTrialEnd;
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedDescription = "description";
        string expectedImage = "image";
        int expectedMaxQuantity = 0;
        List<AddonPriceTier> expectedPriceTiers =
        [
            new()
            {
                Min = 0,
                UnitPrice = 0,
                Max = 0,
            },
        ];

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedBusinessID, model.BusinessID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedCurrency, model.Currency);
        Assert.Equal(expectedMinQuantity, model.MinQuantity);
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedPrice, model.Price);
        Assert.Equal(expectedPricingModel, model.PricingModel);
        Assert.Equal(expectedTaxCategory, model.TaxCategory);
        Assert.Equal(expectedTrialBilling, model.TrialBilling);
        Assert.Equal(expectedUpdatedAt, model.UpdatedAt);
        Assert.Equal(expectedDescription, model.Description);
        Assert.Equal(expectedImage, model.Image);
        Assert.Equal(expectedMaxQuantity, model.MaxQuantity);
        Assert.NotNull(model.PriceTiers);
        Assert.Equal(expectedPriceTiers.Count, model.PriceTiers.Count);
        for (int i = 0; i < expectedPriceTiers.Count; i++)
        {
            Assert.Equal(expectedPriceTiers[i], model.PriceTiers[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new AddonResponse
        {
            ID = "id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = Currency.Aed,
            MinQuantity = 0,
            Name = "name",
            Price = 0,
            PricingModel = AddonPricingModel.Flat,
            TaxCategory = TaxCategory.DigitalProducts,
            TrialBilling = AddonTrialBilling.AtTrialEnd,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Description = "description",
            Image = "image",
            MaxQuantity = 0,
            PriceTiers =
            [
                new()
                {
                    Min = 0,
                    UnitPrice = 0,
                    Max = 0,
                },
            ],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<AddonResponse>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new AddonResponse
        {
            ID = "id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = Currency.Aed,
            MinQuantity = 0,
            Name = "name",
            Price = 0,
            PricingModel = AddonPricingModel.Flat,
            TaxCategory = TaxCategory.DigitalProducts,
            TrialBilling = AddonTrialBilling.AtTrialEnd,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Description = "description",
            Image = "image",
            MaxQuantity = 0,
            PriceTiers =
            [
                new()
                {
                    Min = 0,
                    UnitPrice = 0,
                    Max = 0,
                },
            ],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<AddonResponse>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        string expectedBusinessID = "business_id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, Currency> expectedCurrency = Currency.Aed;
        int expectedMinQuantity = 0;
        string expectedName = "name";
        int expectedPrice = 0;
        ApiEnum<string, AddonPricingModel> expectedPricingModel = AddonPricingModel.Flat;
        ApiEnum<string, TaxCategory> expectedTaxCategory = TaxCategory.DigitalProducts;
        ApiEnum<string, AddonTrialBilling> expectedTrialBilling = AddonTrialBilling.AtTrialEnd;
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedDescription = "description";
        string expectedImage = "image";
        int expectedMaxQuantity = 0;
        List<AddonPriceTier> expectedPriceTiers =
        [
            new()
            {
                Min = 0,
                UnitPrice = 0,
                Max = 0,
            },
        ];

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedBusinessID, deserialized.BusinessID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedCurrency, deserialized.Currency);
        Assert.Equal(expectedMinQuantity, deserialized.MinQuantity);
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedPrice, deserialized.Price);
        Assert.Equal(expectedPricingModel, deserialized.PricingModel);
        Assert.Equal(expectedTaxCategory, deserialized.TaxCategory);
        Assert.Equal(expectedTrialBilling, deserialized.TrialBilling);
        Assert.Equal(expectedUpdatedAt, deserialized.UpdatedAt);
        Assert.Equal(expectedDescription, deserialized.Description);
        Assert.Equal(expectedImage, deserialized.Image);
        Assert.Equal(expectedMaxQuantity, deserialized.MaxQuantity);
        Assert.NotNull(deserialized.PriceTiers);
        Assert.Equal(expectedPriceTiers.Count, deserialized.PriceTiers.Count);
        for (int i = 0; i < expectedPriceTiers.Count; i++)
        {
            Assert.Equal(expectedPriceTiers[i], deserialized.PriceTiers[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new AddonResponse
        {
            ID = "id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = Currency.Aed,
            MinQuantity = 0,
            Name = "name",
            Price = 0,
            PricingModel = AddonPricingModel.Flat,
            TaxCategory = TaxCategory.DigitalProducts,
            TrialBilling = AddonTrialBilling.AtTrialEnd,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Description = "description",
            Image = "image",
            MaxQuantity = 0,
            PriceTiers =
            [
                new()
                {
                    Min = 0,
                    UnitPrice = 0,
                    Max = 0,
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new AddonResponse
        {
            ID = "id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = Currency.Aed,
            MinQuantity = 0,
            Name = "name",
            Price = 0,
            PricingModel = AddonPricingModel.Flat,
            TaxCategory = TaxCategory.DigitalProducts,
            TrialBilling = AddonTrialBilling.AtTrialEnd,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        Assert.Null(model.Description);
        Assert.False(model.RawData.ContainsKey("description"));
        Assert.Null(model.Image);
        Assert.False(model.RawData.ContainsKey("image"));
        Assert.Null(model.MaxQuantity);
        Assert.False(model.RawData.ContainsKey("max_quantity"));
        Assert.Null(model.PriceTiers);
        Assert.False(model.RawData.ContainsKey("price_tiers"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new AddonResponse
        {
            ID = "id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = Currency.Aed,
            MinQuantity = 0,
            Name = "name",
            Price = 0,
            PricingModel = AddonPricingModel.Flat,
            TaxCategory = TaxCategory.DigitalProducts,
            TrialBilling = AddonTrialBilling.AtTrialEnd,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new AddonResponse
        {
            ID = "id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = Currency.Aed,
            MinQuantity = 0,
            Name = "name",
            Price = 0,
            PricingModel = AddonPricingModel.Flat,
            TaxCategory = TaxCategory.DigitalProducts,
            TrialBilling = AddonTrialBilling.AtTrialEnd,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),

            Description = null,
            Image = null,
            MaxQuantity = null,
            PriceTiers = null,
        };

        Assert.Null(model.Description);
        Assert.True(model.RawData.ContainsKey("description"));
        Assert.Null(model.Image);
        Assert.True(model.RawData.ContainsKey("image"));
        Assert.Null(model.MaxQuantity);
        Assert.True(model.RawData.ContainsKey("max_quantity"));
        Assert.Null(model.PriceTiers);
        Assert.True(model.RawData.ContainsKey("price_tiers"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new AddonResponse
        {
            ID = "id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = Currency.Aed,
            MinQuantity = 0,
            Name = "name",
            Price = 0,
            PricingModel = AddonPricingModel.Flat,
            TaxCategory = TaxCategory.DigitalProducts,
            TrialBilling = AddonTrialBilling.AtTrialEnd,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),

            Description = null,
            Image = null,
            MaxQuantity = null,
            PriceTiers = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new AddonResponse
        {
            ID = "id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = Currency.Aed,
            MinQuantity = 0,
            Name = "name",
            Price = 0,
            PricingModel = AddonPricingModel.Flat,
            TaxCategory = TaxCategory.DigitalProducts,
            TrialBilling = AddonTrialBilling.AtTrialEnd,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Description = "description",
            Image = "image",
            MaxQuantity = 0,
            PriceTiers =
            [
                new()
                {
                    Min = 0,
                    UnitPrice = 0,
                    Max = 0,
                },
            ],
        };

        AddonResponse copied = new(model);

        Assert.Equal(model, copied);
    }
}
