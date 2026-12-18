using System;
using System.Collections.Generic;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.Addons;
using DodoPayments.Client.Models.Misc;

namespace DodoPayments.Client.Tests.Models.Addons;

public class AddonCreateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new AddonCreateParams
        {
            Currency = Currency.Aed,
            Name = "name",
            TaxCategory = TaxCategory.DigitalProducts,
            Description = "description",
            MaxQuantity = 0,
            MinQuantity = 0,
            Price = 0,
            PriceTiers =
            [
                new()
                {
                    Min = 0,
                    UnitPrice = 0,
                    Max = 0,
                },
            ],
            PricingModel = AddonPricingModel.Flat,
            TrialBilling = AddonTrialBilling.AtTrialEnd,
        };

        ApiEnum<string, Currency> expectedCurrency = Currency.Aed;
        string expectedName = "name";
        ApiEnum<string, TaxCategory> expectedTaxCategory = TaxCategory.DigitalProducts;
        string expectedDescription = "description";
        int expectedMaxQuantity = 0;
        int expectedMinQuantity = 0;
        int expectedPrice = 0;
        List<AddonPriceTier> expectedPriceTiers =
        [
            new()
            {
                Min = 0,
                UnitPrice = 0,
                Max = 0,
            },
        ];
        ApiEnum<string, AddonPricingModel> expectedPricingModel = AddonPricingModel.Flat;
        ApiEnum<string, AddonTrialBilling> expectedTrialBilling = AddonTrialBilling.AtTrialEnd;

        Assert.Equal(expectedCurrency, parameters.Currency);
        Assert.Equal(expectedName, parameters.Name);
        Assert.Equal(expectedTaxCategory, parameters.TaxCategory);
        Assert.Equal(expectedDescription, parameters.Description);
        Assert.Equal(expectedMaxQuantity, parameters.MaxQuantity);
        Assert.Equal(expectedMinQuantity, parameters.MinQuantity);
        Assert.Equal(expectedPrice, parameters.Price);
        Assert.NotNull(parameters.PriceTiers);
        Assert.Equal(expectedPriceTiers.Count, parameters.PriceTiers.Count);
        for (int i = 0; i < expectedPriceTiers.Count; i++)
        {
            Assert.Equal(expectedPriceTiers[i], parameters.PriceTiers[i]);
        }
        Assert.Equal(expectedPricingModel, parameters.PricingModel);
        Assert.Equal(expectedTrialBilling, parameters.TrialBilling);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new AddonCreateParams
        {
            Currency = Currency.Aed,
            Name = "name",
            TaxCategory = TaxCategory.DigitalProducts,
            Description = "description",
            MaxQuantity = 0,
            Price = 0,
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

        Assert.Null(parameters.MinQuantity);
        Assert.False(parameters.RawBodyData.ContainsKey("min_quantity"));
        Assert.Null(parameters.PricingModel);
        Assert.False(parameters.RawBodyData.ContainsKey("pricing_model"));
        Assert.Null(parameters.TrialBilling);
        Assert.False(parameters.RawBodyData.ContainsKey("trial_billing"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new AddonCreateParams
        {
            Currency = Currency.Aed,
            Name = "name",
            TaxCategory = TaxCategory.DigitalProducts,
            Description = "description",
            MaxQuantity = 0,
            Price = 0,
            PriceTiers =
            [
                new()
                {
                    Min = 0,
                    UnitPrice = 0,
                    Max = 0,
                },
            ],

            // Null should be interpreted as omitted for these properties
            MinQuantity = null,
            PricingModel = null,
            TrialBilling = null,
        };

        Assert.Null(parameters.MinQuantity);
        Assert.False(parameters.RawBodyData.ContainsKey("min_quantity"));
        Assert.Null(parameters.PricingModel);
        Assert.False(parameters.RawBodyData.ContainsKey("pricing_model"));
        Assert.Null(parameters.TrialBilling);
        Assert.False(parameters.RawBodyData.ContainsKey("trial_billing"));
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new AddonCreateParams
        {
            Currency = Currency.Aed,
            Name = "name",
            TaxCategory = TaxCategory.DigitalProducts,
            MinQuantity = 0,
            PricingModel = AddonPricingModel.Flat,
            TrialBilling = AddonTrialBilling.AtTrialEnd,
        };

        Assert.Null(parameters.Description);
        Assert.False(parameters.RawBodyData.ContainsKey("description"));
        Assert.Null(parameters.MaxQuantity);
        Assert.False(parameters.RawBodyData.ContainsKey("max_quantity"));
        Assert.Null(parameters.Price);
        Assert.False(parameters.RawBodyData.ContainsKey("price"));
        Assert.Null(parameters.PriceTiers);
        Assert.False(parameters.RawBodyData.ContainsKey("price_tiers"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new AddonCreateParams
        {
            Currency = Currency.Aed,
            Name = "name",
            TaxCategory = TaxCategory.DigitalProducts,
            MinQuantity = 0,
            PricingModel = AddonPricingModel.Flat,
            TrialBilling = AddonTrialBilling.AtTrialEnd,

            Description = null,
            MaxQuantity = null,
            Price = null,
            PriceTiers = null,
        };

        Assert.Null(parameters.Description);
        Assert.True(parameters.RawBodyData.ContainsKey("description"));
        Assert.Null(parameters.MaxQuantity);
        Assert.True(parameters.RawBodyData.ContainsKey("max_quantity"));
        Assert.Null(parameters.Price);
        Assert.True(parameters.RawBodyData.ContainsKey("price"));
        Assert.Null(parameters.PriceTiers);
        Assert.True(parameters.RawBodyData.ContainsKey("price_tiers"));
    }

    [Fact]
    public void Url_Works()
    {
        AddonCreateParams parameters = new()
        {
            Currency = Currency.Aed,
            Name = "name",
            TaxCategory = TaxCategory.DigitalProducts,
        };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(TestBase.UrisEqual(new Uri("https://live.dodopayments.com/addons"), url));
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new AddonCreateParams
        {
            Currency = Currency.Aed,
            Name = "name",
            TaxCategory = TaxCategory.DigitalProducts,
            Description = "description",
            MaxQuantity = 0,
            MinQuantity = 0,
            Price = 0,
            PriceTiers =
            [
                new()
                {
                    Min = 0,
                    UnitPrice = 0,
                    Max = 0,
                },
            ],
            PricingModel = AddonPricingModel.Flat,
            TrialBilling = AddonTrialBilling.AtTrialEnd,
        };

        AddonCreateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
