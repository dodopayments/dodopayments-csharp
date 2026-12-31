using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.UpsellFunnels;

namespace DodoPayments.Client.Tests.Models.UpsellFunnels;

public class UpsellOfferAddonTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new UpsellOfferAddon
        {
            AddonID = "addon_id",
            DefaultQuantity = 0,
            MaxQuantity = 0,
        };

        string expectedAddonID = "addon_id";
        int expectedDefaultQuantity = 0;
        int expectedMaxQuantity = 0;

        Assert.Equal(expectedAddonID, model.AddonID);
        Assert.Equal(expectedDefaultQuantity, model.DefaultQuantity);
        Assert.Equal(expectedMaxQuantity, model.MaxQuantity);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new UpsellOfferAddon
        {
            AddonID = "addon_id",
            DefaultQuantity = 0,
            MaxQuantity = 0,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UpsellOfferAddon>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new UpsellOfferAddon
        {
            AddonID = "addon_id",
            DefaultQuantity = 0,
            MaxQuantity = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UpsellOfferAddon>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedAddonID = "addon_id";
        int expectedDefaultQuantity = 0;
        int expectedMaxQuantity = 0;

        Assert.Equal(expectedAddonID, deserialized.AddonID);
        Assert.Equal(expectedDefaultQuantity, deserialized.DefaultQuantity);
        Assert.Equal(expectedMaxQuantity, deserialized.MaxQuantity);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new UpsellOfferAddon
        {
            AddonID = "addon_id",
            DefaultQuantity = 0,
            MaxQuantity = 0,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new UpsellOfferAddon
        {
            AddonID = "addon_id",
            DefaultQuantity = 0,
            MaxQuantity = 0,
        };

        UpsellOfferAddon copied = new(model);

        Assert.Equal(model, copied);
    }
}
