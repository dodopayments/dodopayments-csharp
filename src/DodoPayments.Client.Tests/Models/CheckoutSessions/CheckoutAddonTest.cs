using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.CheckoutSessions;

namespace DodoPayments.Client.Tests.Models.CheckoutSessions;

public class CheckoutAddonTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CheckoutAddon
        {
            AddonID = "addon_id",
            Quantity = 0,
            MaxQuantity = 1,
            MinQuantity = 0,
        };

        string expectedAddonID = "addon_id";
        int expectedQuantity = 0;
        int expectedMaxQuantity = 1;
        int expectedMinQuantity = 0;

        Assert.Equal(expectedAddonID, model.AddonID);
        Assert.Equal(expectedQuantity, model.Quantity);
        Assert.Equal(expectedMaxQuantity, model.MaxQuantity);
        Assert.Equal(expectedMinQuantity, model.MinQuantity);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CheckoutAddon
        {
            AddonID = "addon_id",
            Quantity = 0,
            MaxQuantity = 1,
            MinQuantity = 0,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CheckoutAddon>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CheckoutAddon
        {
            AddonID = "addon_id",
            Quantity = 0,
            MaxQuantity = 1,
            MinQuantity = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CheckoutAddon>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedAddonID = "addon_id";
        int expectedQuantity = 0;
        int expectedMaxQuantity = 1;
        int expectedMinQuantity = 0;

        Assert.Equal(expectedAddonID, deserialized.AddonID);
        Assert.Equal(expectedQuantity, deserialized.Quantity);
        Assert.Equal(expectedMaxQuantity, deserialized.MaxQuantity);
        Assert.Equal(expectedMinQuantity, deserialized.MinQuantity);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new CheckoutAddon
        {
            AddonID = "addon_id",
            Quantity = 0,
            MaxQuantity = 1,
            MinQuantity = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new CheckoutAddon { AddonID = "addon_id", Quantity = 0 };

        Assert.Null(model.MaxQuantity);
        Assert.False(model.RawData.ContainsKey("max_quantity"));
        Assert.Null(model.MinQuantity);
        Assert.False(model.RawData.ContainsKey("min_quantity"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new CheckoutAddon { AddonID = "addon_id", Quantity = 0 };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new CheckoutAddon
        {
            AddonID = "addon_id",
            Quantity = 0,

            MaxQuantity = null,
            MinQuantity = null,
        };

        Assert.Null(model.MaxQuantity);
        Assert.True(model.RawData.ContainsKey("max_quantity"));
        Assert.Null(model.MinQuantity);
        Assert.True(model.RawData.ContainsKey("min_quantity"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new CheckoutAddon
        {
            AddonID = "addon_id",
            Quantity = 0,

            MaxQuantity = null,
            MinQuantity = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CheckoutAddon
        {
            AddonID = "addon_id",
            Quantity = 0,
            MaxQuantity = 1,
            MinQuantity = 0,
        };

        CheckoutAddon copied = new(model);

        Assert.Equal(model, copied);
    }
}
