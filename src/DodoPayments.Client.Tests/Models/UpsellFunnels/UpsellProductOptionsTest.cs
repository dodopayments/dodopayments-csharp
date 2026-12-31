using System.Collections.Generic;
using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.UpsellFunnels;

namespace DodoPayments.Client.Tests.Models.UpsellFunnels;

public class UpsellProductOptionsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new UpsellProductOptions
        {
            LiveCollections =
            [
                new()
                {
                    CollectionID = "collection_id",
                    FunnelID = "funnel_id",
                    FunnelName = "funnel_name",
                },
            ],
            LiveProducts =
            [
                new()
                {
                    FunnelID = "funnel_id",
                    FunnelName = "funnel_name",
                    ProductID = "product_id",
                    CollectionID = "collection_id",
                },
            ],
            UpgradeProducts = [new() { ProductID = "product_id", Name = "name" }],
        };

        List<UpsellLiveCollection> expectedLiveCollections =
        [
            new()
            {
                CollectionID = "collection_id",
                FunnelID = "funnel_id",
                FunnelName = "funnel_name",
            },
        ];
        List<UpsellLiveProduct> expectedLiveProducts =
        [
            new()
            {
                FunnelID = "funnel_id",
                FunnelName = "funnel_name",
                ProductID = "product_id",
                CollectionID = "collection_id",
            },
        ];
        List<UpsellUpgradeProduct> expectedUpgradeProducts =
        [
            new() { ProductID = "product_id", Name = "name" },
        ];

        Assert.Equal(expectedLiveCollections.Count, model.LiveCollections.Count);
        for (int i = 0; i < expectedLiveCollections.Count; i++)
        {
            Assert.Equal(expectedLiveCollections[i], model.LiveCollections[i]);
        }
        Assert.Equal(expectedLiveProducts.Count, model.LiveProducts.Count);
        for (int i = 0; i < expectedLiveProducts.Count; i++)
        {
            Assert.Equal(expectedLiveProducts[i], model.LiveProducts[i]);
        }
        Assert.Equal(expectedUpgradeProducts.Count, model.UpgradeProducts.Count);
        for (int i = 0; i < expectedUpgradeProducts.Count; i++)
        {
            Assert.Equal(expectedUpgradeProducts[i], model.UpgradeProducts[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new UpsellProductOptions
        {
            LiveCollections =
            [
                new()
                {
                    CollectionID = "collection_id",
                    FunnelID = "funnel_id",
                    FunnelName = "funnel_name",
                },
            ],
            LiveProducts =
            [
                new()
                {
                    FunnelID = "funnel_id",
                    FunnelName = "funnel_name",
                    ProductID = "product_id",
                    CollectionID = "collection_id",
                },
            ],
            UpgradeProducts = [new() { ProductID = "product_id", Name = "name" }],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UpsellProductOptions>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new UpsellProductOptions
        {
            LiveCollections =
            [
                new()
                {
                    CollectionID = "collection_id",
                    FunnelID = "funnel_id",
                    FunnelName = "funnel_name",
                },
            ],
            LiveProducts =
            [
                new()
                {
                    FunnelID = "funnel_id",
                    FunnelName = "funnel_name",
                    ProductID = "product_id",
                    CollectionID = "collection_id",
                },
            ],
            UpgradeProducts = [new() { ProductID = "product_id", Name = "name" }],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UpsellProductOptions>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<UpsellLiveCollection> expectedLiveCollections =
        [
            new()
            {
                CollectionID = "collection_id",
                FunnelID = "funnel_id",
                FunnelName = "funnel_name",
            },
        ];
        List<UpsellLiveProduct> expectedLiveProducts =
        [
            new()
            {
                FunnelID = "funnel_id",
                FunnelName = "funnel_name",
                ProductID = "product_id",
                CollectionID = "collection_id",
            },
        ];
        List<UpsellUpgradeProduct> expectedUpgradeProducts =
        [
            new() { ProductID = "product_id", Name = "name" },
        ];

        Assert.Equal(expectedLiveCollections.Count, deserialized.LiveCollections.Count);
        for (int i = 0; i < expectedLiveCollections.Count; i++)
        {
            Assert.Equal(expectedLiveCollections[i], deserialized.LiveCollections[i]);
        }
        Assert.Equal(expectedLiveProducts.Count, deserialized.LiveProducts.Count);
        for (int i = 0; i < expectedLiveProducts.Count; i++)
        {
            Assert.Equal(expectedLiveProducts[i], deserialized.LiveProducts[i]);
        }
        Assert.Equal(expectedUpgradeProducts.Count, deserialized.UpgradeProducts.Count);
        for (int i = 0; i < expectedUpgradeProducts.Count; i++)
        {
            Assert.Equal(expectedUpgradeProducts[i], deserialized.UpgradeProducts[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new UpsellProductOptions
        {
            LiveCollections =
            [
                new()
                {
                    CollectionID = "collection_id",
                    FunnelID = "funnel_id",
                    FunnelName = "funnel_name",
                },
            ],
            LiveProducts =
            [
                new()
                {
                    FunnelID = "funnel_id",
                    FunnelName = "funnel_name",
                    ProductID = "product_id",
                    CollectionID = "collection_id",
                },
            ],
            UpgradeProducts = [new() { ProductID = "product_id", Name = "name" }],
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new UpsellProductOptions
        {
            LiveCollections =
            [
                new()
                {
                    CollectionID = "collection_id",
                    FunnelID = "funnel_id",
                    FunnelName = "funnel_name",
                },
            ],
            LiveProducts =
            [
                new()
                {
                    FunnelID = "funnel_id",
                    FunnelName = "funnel_name",
                    ProductID = "product_id",
                    CollectionID = "collection_id",
                },
            ],
            UpgradeProducts = [new() { ProductID = "product_id", Name = "name" }],
        };

        UpsellProductOptions copied = new(model);

        Assert.Equal(model, copied);
    }
}
