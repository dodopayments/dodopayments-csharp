using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;
using DodoPayments.Client.Models.CheckoutSessions;

namespace DodoPayments.Client.Tests.Models.CheckoutSessions;

public class DiscountCoverageTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new DiscountCoverage { Code = "code", Covers = Covers.All };

        string expectedCode = "code";
        ApiEnum<string, Covers> expectedCovers = Covers.All;

        Assert.Equal(expectedCode, model.Code);
        Assert.Equal(expectedCovers, model.Covers);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new DiscountCoverage { Code = "code", Covers = Covers.All };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<DiscountCoverage>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new DiscountCoverage { Code = "code", Covers = Covers.All };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<DiscountCoverage>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedCode = "code";
        ApiEnum<string, Covers> expectedCovers = Covers.All;

        Assert.Equal(expectedCode, deserialized.Code);
        Assert.Equal(expectedCovers, deserialized.Covers);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new DiscountCoverage { Code = "code", Covers = Covers.All };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new DiscountCoverage { Code = "code", Covers = Covers.All };

        DiscountCoverage copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CoversTest : TestBase
{
    [Theory]
    [InlineData(Covers.All)]
    [InlineData(Covers.Some)]
    public void Validation_Works(Covers rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Covers> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Covers>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<DodoPaymentsInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Covers.All)]
    [InlineData(Covers.Some)]
    public void SerializationRoundtrip_Works(Covers rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Covers> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Covers>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Covers>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Covers>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
