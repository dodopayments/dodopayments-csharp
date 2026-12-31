using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.UpsellFunnels;

namespace DodoPayments.Client.Tests.Models.UpsellFunnels;

public class UpsellLiveCollectionTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new UpsellLiveCollection
        {
            CollectionID = "collection_id",
            FunnelID = "funnel_id",
            FunnelName = "funnel_name",
        };

        string expectedCollectionID = "collection_id";
        string expectedFunnelID = "funnel_id";
        string expectedFunnelName = "funnel_name";

        Assert.Equal(expectedCollectionID, model.CollectionID);
        Assert.Equal(expectedFunnelID, model.FunnelID);
        Assert.Equal(expectedFunnelName, model.FunnelName);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new UpsellLiveCollection
        {
            CollectionID = "collection_id",
            FunnelID = "funnel_id",
            FunnelName = "funnel_name",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UpsellLiveCollection>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new UpsellLiveCollection
        {
            CollectionID = "collection_id",
            FunnelID = "funnel_id",
            FunnelName = "funnel_name",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UpsellLiveCollection>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedCollectionID = "collection_id";
        string expectedFunnelID = "funnel_id";
        string expectedFunnelName = "funnel_name";

        Assert.Equal(expectedCollectionID, deserialized.CollectionID);
        Assert.Equal(expectedFunnelID, deserialized.FunnelID);
        Assert.Equal(expectedFunnelName, deserialized.FunnelName);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new UpsellLiveCollection
        {
            CollectionID = "collection_id",
            FunnelID = "funnel_id",
            FunnelName = "funnel_name",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new UpsellLiveCollection
        {
            CollectionID = "collection_id",
            FunnelID = "funnel_id",
            FunnelName = "funnel_name",
        };

        UpsellLiveCollection copied = new(model);

        Assert.Equal(model, copied);
    }
}
