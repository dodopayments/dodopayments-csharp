using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.UpsellFunnels;

namespace DodoPayments.Client.Tests.Models.UpsellFunnels;

public class UpsellLiveProductTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new UpsellLiveProduct
        {
            FunnelID = "funnel_id",
            FunnelName = "funnel_name",
            ProductID = "product_id",
            CollectionID = "collection_id",
        };

        string expectedFunnelID = "funnel_id";
        string expectedFunnelName = "funnel_name";
        string expectedProductID = "product_id";
        string expectedCollectionID = "collection_id";

        Assert.Equal(expectedFunnelID, model.FunnelID);
        Assert.Equal(expectedFunnelName, model.FunnelName);
        Assert.Equal(expectedProductID, model.ProductID);
        Assert.Equal(expectedCollectionID, model.CollectionID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new UpsellLiveProduct
        {
            FunnelID = "funnel_id",
            FunnelName = "funnel_name",
            ProductID = "product_id",
            CollectionID = "collection_id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UpsellLiveProduct>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new UpsellLiveProduct
        {
            FunnelID = "funnel_id",
            FunnelName = "funnel_name",
            ProductID = "product_id",
            CollectionID = "collection_id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UpsellLiveProduct>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedFunnelID = "funnel_id";
        string expectedFunnelName = "funnel_name";
        string expectedProductID = "product_id";
        string expectedCollectionID = "collection_id";

        Assert.Equal(expectedFunnelID, deserialized.FunnelID);
        Assert.Equal(expectedFunnelName, deserialized.FunnelName);
        Assert.Equal(expectedProductID, deserialized.ProductID);
        Assert.Equal(expectedCollectionID, deserialized.CollectionID);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new UpsellLiveProduct
        {
            FunnelID = "funnel_id",
            FunnelName = "funnel_name",
            ProductID = "product_id",
            CollectionID = "collection_id",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new UpsellLiveProduct
        {
            FunnelID = "funnel_id",
            FunnelName = "funnel_name",
            ProductID = "product_id",
        };

        Assert.Null(model.CollectionID);
        Assert.False(model.RawData.ContainsKey("collection_id"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new UpsellLiveProduct
        {
            FunnelID = "funnel_id",
            FunnelName = "funnel_name",
            ProductID = "product_id",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new UpsellLiveProduct
        {
            FunnelID = "funnel_id",
            FunnelName = "funnel_name",
            ProductID = "product_id",

            CollectionID = null,
        };

        Assert.Null(model.CollectionID);
        Assert.True(model.RawData.ContainsKey("collection_id"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new UpsellLiveProduct
        {
            FunnelID = "funnel_id",
            FunnelName = "funnel_name",
            ProductID = "product_id",

            CollectionID = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new UpsellLiveProduct
        {
            FunnelID = "funnel_id",
            FunnelName = "funnel_name",
            ProductID = "product_id",
            CollectionID = "collection_id",
        };

        UpsellLiveProduct copied = new(model);

        Assert.Equal(model, copied);
    }
}
