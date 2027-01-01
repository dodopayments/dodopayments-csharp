using System;
using System.Collections.Generic;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.Addons;
using DodoPayments.Client.Models.Misc;

namespace DodoPayments.Client.Tests.Models.Addons;

public class AddonUpdateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new AddonUpdateParams
        {
            ID = "adn_NX1zdqW4Hbivsqz8vI9dc",
            Currency = Currency.Aed,
            Description = "description",
            ImageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            MaxQuantity = 0,
            MinQuantity = 0,
            Name = "name",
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
            TaxCategory = TaxCategory.DigitalProducts,
            TrialBilling = AddonTrialBilling.AtTrialEnd,
        };

        string expectedID = "adn_NX1zdqW4Hbivsqz8vI9dc";
        ApiEnum<string, Currency> expectedCurrency = Currency.Aed;
        string expectedDescription = "description";
        string expectedImageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        int expectedMaxQuantity = 0;
        int expectedMinQuantity = 0;
        string expectedName = "name";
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
        ApiEnum<string, TaxCategory> expectedTaxCategory = TaxCategory.DigitalProducts;
        ApiEnum<string, AddonTrialBilling> expectedTrialBilling = AddonTrialBilling.AtTrialEnd;

        Assert.Equal(expectedID, parameters.ID);
        Assert.Equal(expectedCurrency, parameters.Currency);
        Assert.Equal(expectedDescription, parameters.Description);
        Assert.Equal(expectedImageID, parameters.ImageID);
        Assert.Equal(expectedMaxQuantity, parameters.MaxQuantity);
        Assert.Equal(expectedMinQuantity, parameters.MinQuantity);
        Assert.Equal(expectedName, parameters.Name);
        Assert.Equal(expectedPrice, parameters.Price);
        Assert.NotNull(parameters.PriceTiers);
        Assert.Equal(expectedPriceTiers.Count, parameters.PriceTiers.Count);
        for (int i = 0; i < expectedPriceTiers.Count; i++)
        {
            Assert.Equal(expectedPriceTiers[i], parameters.PriceTiers[i]);
        }
        Assert.Equal(expectedPricingModel, parameters.PricingModel);
        Assert.Equal(expectedTaxCategory, parameters.TaxCategory);
        Assert.Equal(expectedTrialBilling, parameters.TrialBilling);
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new AddonUpdateParams { ID = "adn_NX1zdqW4Hbivsqz8vI9dc" };

        Assert.Null(parameters.Currency);
        Assert.False(parameters.RawBodyData.ContainsKey("currency"));
        Assert.Null(parameters.Description);
        Assert.False(parameters.RawBodyData.ContainsKey("description"));
        Assert.Null(parameters.ImageID);
        Assert.False(parameters.RawBodyData.ContainsKey("image_id"));
        Assert.Null(parameters.MaxQuantity);
        Assert.False(parameters.RawBodyData.ContainsKey("max_quantity"));
        Assert.Null(parameters.MinQuantity);
        Assert.False(parameters.RawBodyData.ContainsKey("min_quantity"));
        Assert.Null(parameters.Name);
        Assert.False(parameters.RawBodyData.ContainsKey("name"));
        Assert.Null(parameters.Price);
        Assert.False(parameters.RawBodyData.ContainsKey("price"));
        Assert.Null(parameters.PriceTiers);
        Assert.False(parameters.RawBodyData.ContainsKey("price_tiers"));
        Assert.Null(parameters.PricingModel);
        Assert.False(parameters.RawBodyData.ContainsKey("pricing_model"));
        Assert.Null(parameters.TaxCategory);
        Assert.False(parameters.RawBodyData.ContainsKey("tax_category"));
        Assert.Null(parameters.TrialBilling);
        Assert.False(parameters.RawBodyData.ContainsKey("trial_billing"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new AddonUpdateParams
        {
            ID = "adn_NX1zdqW4Hbivsqz8vI9dc",

            Currency = null,
            Description = null,
            ImageID = null,
            MaxQuantity = null,
            MinQuantity = null,
            Name = null,
            Price = null,
            PriceTiers = null,
            PricingModel = null,
            TaxCategory = null,
            TrialBilling = null,
        };

        Assert.Null(parameters.Currency);
        Assert.True(parameters.RawBodyData.ContainsKey("currency"));
        Assert.Null(parameters.Description);
        Assert.True(parameters.RawBodyData.ContainsKey("description"));
        Assert.Null(parameters.ImageID);
        Assert.True(parameters.RawBodyData.ContainsKey("image_id"));
        Assert.Null(parameters.MaxQuantity);
        Assert.True(parameters.RawBodyData.ContainsKey("max_quantity"));
        Assert.Null(parameters.MinQuantity);
        Assert.True(parameters.RawBodyData.ContainsKey("min_quantity"));
        Assert.Null(parameters.Name);
        Assert.True(parameters.RawBodyData.ContainsKey("name"));
        Assert.Null(parameters.Price);
        Assert.True(parameters.RawBodyData.ContainsKey("price"));
        Assert.Null(parameters.PriceTiers);
        Assert.True(parameters.RawBodyData.ContainsKey("price_tiers"));
        Assert.Null(parameters.PricingModel);
        Assert.True(parameters.RawBodyData.ContainsKey("pricing_model"));
        Assert.Null(parameters.TaxCategory);
        Assert.True(parameters.RawBodyData.ContainsKey("tax_category"));
        Assert.Null(parameters.TrialBilling);
        Assert.True(parameters.RawBodyData.ContainsKey("trial_billing"));
    }

    [Fact]
    public void Url_Works()
    {
        AddonUpdateParams parameters = new() { ID = "adn_NX1zdqW4Hbivsqz8vI9dc" };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://live.dodopayments.com/addons/adn_NX1zdqW4Hbivsqz8vI9dc"),
                url
            )
        );
    }

    [Fact]
    public void Url_EscapesPathParams()
    {
        AddonUpdateParams parameters = new() { ID = "../a b?c" };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(new Uri("https://live.dodopayments.com/addons/..%2Fa%20b%3Fc"), url)
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new AddonUpdateParams
        {
            ID = "adn_NX1zdqW4Hbivsqz8vI9dc",
            Currency = Currency.Aed,
            Description = "description",
            ImageID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            MaxQuantity = 0,
            MinQuantity = 0,
            Name = "name",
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
            TaxCategory = TaxCategory.DigitalProducts,
            TrialBilling = AddonTrialBilling.AtTrialEnd,
        };

        AddonUpdateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
