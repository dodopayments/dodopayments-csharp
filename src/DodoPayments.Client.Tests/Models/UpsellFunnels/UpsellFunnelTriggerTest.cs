using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.UpsellFunnels;

namespace DodoPayments.Client.Tests.Models.UpsellFunnels;

public class UpsellFunnelTriggerTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new UpsellFunnelTrigger
        {
            RefID = "ref_id",
            Scope = UpsellTriggerScope.Product,
        };

        string expectedRefID = "ref_id";
        ApiEnum<string, UpsellTriggerScope> expectedScope = UpsellTriggerScope.Product;

        Assert.Equal(expectedRefID, model.RefID);
        Assert.Equal(expectedScope, model.Scope);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new UpsellFunnelTrigger
        {
            RefID = "ref_id",
            Scope = UpsellTriggerScope.Product,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UpsellFunnelTrigger>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new UpsellFunnelTrigger
        {
            RefID = "ref_id",
            Scope = UpsellTriggerScope.Product,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UpsellFunnelTrigger>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedRefID = "ref_id";
        ApiEnum<string, UpsellTriggerScope> expectedScope = UpsellTriggerScope.Product;

        Assert.Equal(expectedRefID, deserialized.RefID);
        Assert.Equal(expectedScope, deserialized.Scope);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new UpsellFunnelTrigger
        {
            RefID = "ref_id",
            Scope = UpsellTriggerScope.Product,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new UpsellFunnelTrigger
        {
            RefID = "ref_id",
            Scope = UpsellTriggerScope.Product,
        };

        UpsellFunnelTrigger copied = new(model);

        Assert.Equal(model, copied);
    }
}
