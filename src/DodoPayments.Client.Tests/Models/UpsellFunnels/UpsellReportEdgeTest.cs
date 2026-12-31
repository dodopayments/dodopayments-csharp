using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.UpsellFunnels;

namespace DodoPayments.Client.Tests.Models.UpsellFunnels;

public class UpsellReportEdgeTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new UpsellReportEdge
        {
            Count = 0,
            From = "from",
            To = "to",
            Outcome = "outcome",
        };

        long expectedCount = 0;
        string expectedFrom = "from";
        string expectedTo = "to";
        string expectedOutcome = "outcome";

        Assert.Equal(expectedCount, model.Count);
        Assert.Equal(expectedFrom, model.From);
        Assert.Equal(expectedTo, model.To);
        Assert.Equal(expectedOutcome, model.Outcome);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new UpsellReportEdge
        {
            Count = 0,
            From = "from",
            To = "to",
            Outcome = "outcome",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UpsellReportEdge>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new UpsellReportEdge
        {
            Count = 0,
            From = "from",
            To = "to",
            Outcome = "outcome",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UpsellReportEdge>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        long expectedCount = 0;
        string expectedFrom = "from";
        string expectedTo = "to";
        string expectedOutcome = "outcome";

        Assert.Equal(expectedCount, deserialized.Count);
        Assert.Equal(expectedFrom, deserialized.From);
        Assert.Equal(expectedTo, deserialized.To);
        Assert.Equal(expectedOutcome, deserialized.Outcome);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new UpsellReportEdge
        {
            Count = 0,
            From = "from",
            To = "to",
            Outcome = "outcome",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new UpsellReportEdge
        {
            Count = 0,
            From = "from",
            To = "to",
        };

        Assert.Null(model.Outcome);
        Assert.False(model.RawData.ContainsKey("outcome"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new UpsellReportEdge
        {
            Count = 0,
            From = "from",
            To = "to",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new UpsellReportEdge
        {
            Count = 0,
            From = "from",
            To = "to",

            Outcome = null,
        };

        Assert.Null(model.Outcome);
        Assert.True(model.RawData.ContainsKey("outcome"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new UpsellReportEdge
        {
            Count = 0,
            From = "from",
            To = "to",

            Outcome = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new UpsellReportEdge
        {
            Count = 0,
            From = "from",
            To = "to",
            Outcome = "outcome",
        };

        UpsellReportEdge copied = new(model);

        Assert.Equal(model, copied);
    }
}
