using System;
using System.Collections.Generic;
using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.Addons;
using DodoPayments.Client.Models.Misc;

namespace DodoPayments.Client.Tests.Models.Addons;

public class AddonListPageResponseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new AddonListPageResponse
        {
            Items =
            [
                new()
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
                },
            ],
        };

        List<AddonResponse> expectedItems =
        [
            new()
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
        var model = new AddonListPageResponse
        {
            Items =
            [
                new()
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
                },
            ],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<AddonListPageResponse>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new AddonListPageResponse
        {
            Items =
            [
                new()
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
                },
            ],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<AddonListPageResponse>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<AddonResponse> expectedItems =
        [
            new()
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
        var model = new AddonListPageResponse
        {
            Items =
            [
                new()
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
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new AddonListPageResponse
        {
            Items =
            [
                new()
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
                },
            ],
        };

        AddonListPageResponse copied = new(model);

        Assert.Equal(model, copied);
    }
}
