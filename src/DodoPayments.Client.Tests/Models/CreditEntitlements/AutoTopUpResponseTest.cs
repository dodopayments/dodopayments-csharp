using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.CreditEntitlements;

namespace DodoPayments.Client.Tests.Models.CreditEntitlements;

public class AutoTopUpResponseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new AutoTopUpResponse
        {
            Enabled = true,
            Credits = "credits",
            MaxRefillsPerPeriod = 0,
            Threshold = "threshold",
        };

        bool expectedEnabled = true;
        string expectedCredits = "credits";
        int expectedMaxRefillsPerPeriod = 0;
        string expectedThreshold = "threshold";

        Assert.Equal(expectedEnabled, model.Enabled);
        Assert.Equal(expectedCredits, model.Credits);
        Assert.Equal(expectedMaxRefillsPerPeriod, model.MaxRefillsPerPeriod);
        Assert.Equal(expectedThreshold, model.Threshold);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new AutoTopUpResponse
        {
            Enabled = true,
            Credits = "credits",
            MaxRefillsPerPeriod = 0,
            Threshold = "threshold",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<AutoTopUpResponse>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new AutoTopUpResponse
        {
            Enabled = true,
            Credits = "credits",
            MaxRefillsPerPeriod = 0,
            Threshold = "threshold",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<AutoTopUpResponse>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        bool expectedEnabled = true;
        string expectedCredits = "credits";
        int expectedMaxRefillsPerPeriod = 0;
        string expectedThreshold = "threshold";

        Assert.Equal(expectedEnabled, deserialized.Enabled);
        Assert.Equal(expectedCredits, deserialized.Credits);
        Assert.Equal(expectedMaxRefillsPerPeriod, deserialized.MaxRefillsPerPeriod);
        Assert.Equal(expectedThreshold, deserialized.Threshold);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new AutoTopUpResponse
        {
            Enabled = true,
            Credits = "credits",
            MaxRefillsPerPeriod = 0,
            Threshold = "threshold",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new AutoTopUpResponse { Enabled = true };

        Assert.Null(model.Credits);
        Assert.False(model.RawData.ContainsKey("credits"));
        Assert.Null(model.MaxRefillsPerPeriod);
        Assert.False(model.RawData.ContainsKey("max_refills_per_period"));
        Assert.Null(model.Threshold);
        Assert.False(model.RawData.ContainsKey("threshold"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new AutoTopUpResponse { Enabled = true };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new AutoTopUpResponse
        {
            Enabled = true,

            Credits = null,
            MaxRefillsPerPeriod = null,
            Threshold = null,
        };

        Assert.Null(model.Credits);
        Assert.True(model.RawData.ContainsKey("credits"));
        Assert.Null(model.MaxRefillsPerPeriod);
        Assert.True(model.RawData.ContainsKey("max_refills_per_period"));
        Assert.Null(model.Threshold);
        Assert.True(model.RawData.ContainsKey("threshold"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new AutoTopUpResponse
        {
            Enabled = true,

            Credits = null,
            MaxRefillsPerPeriod = null,
            Threshold = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new AutoTopUpResponse
        {
            Enabled = true,
            Credits = "credits",
            MaxRefillsPerPeriod = 0,
            Threshold = "threshold",
        };

        AutoTopUpResponse copied = new(model);

        Assert.Equal(model, copied);
    }
}
