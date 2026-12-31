using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.UpsellFunnels;

namespace DodoPayments.Client.Tests.Models.UpsellFunnels;

public class UpsellTriggerSummaryTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new UpsellTriggerSummary
        {
            RefID = "ref_id",
            Scope = UpsellTriggerScope.Product,
            Name = "name",
        };

        string expectedRefID = "ref_id";
        ApiEnum<string, UpsellTriggerScope> expectedScope = UpsellTriggerScope.Product;
        string expectedName = "name";

        Assert.Equal(expectedRefID, model.RefID);
        Assert.Equal(expectedScope, model.Scope);
        Assert.Equal(expectedName, model.Name);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new UpsellTriggerSummary
        {
            RefID = "ref_id",
            Scope = UpsellTriggerScope.Product,
            Name = "name",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UpsellTriggerSummary>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new UpsellTriggerSummary
        {
            RefID = "ref_id",
            Scope = UpsellTriggerScope.Product,
            Name = "name",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UpsellTriggerSummary>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedRefID = "ref_id";
        ApiEnum<string, UpsellTriggerScope> expectedScope = UpsellTriggerScope.Product;
        string expectedName = "name";

        Assert.Equal(expectedRefID, deserialized.RefID);
        Assert.Equal(expectedScope, deserialized.Scope);
        Assert.Equal(expectedName, deserialized.Name);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new UpsellTriggerSummary
        {
            RefID = "ref_id",
            Scope = UpsellTriggerScope.Product,
            Name = "name",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new UpsellTriggerSummary
        {
            RefID = "ref_id",
            Scope = UpsellTriggerScope.Product,
        };

        Assert.Null(model.Name);
        Assert.False(model.RawData.ContainsKey("name"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new UpsellTriggerSummary
        {
            RefID = "ref_id",
            Scope = UpsellTriggerScope.Product,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new UpsellTriggerSummary
        {
            RefID = "ref_id",
            Scope = UpsellTriggerScope.Product,

            Name = null,
        };

        Assert.Null(model.Name);
        Assert.True(model.RawData.ContainsKey("name"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new UpsellTriggerSummary
        {
            RefID = "ref_id",
            Scope = UpsellTriggerScope.Product,

            Name = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new UpsellTriggerSummary
        {
            RefID = "ref_id",
            Scope = UpsellTriggerScope.Product,
            Name = "name",
        };

        UpsellTriggerSummary copied = new(model);

        Assert.Equal(model, copied);
    }
}
