using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.Subscriptions;

namespace DodoPayments.Client.Tests.Models.Subscriptions;

public class FuturePaymentTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new FuturePayment
        {
            Amount = 0,
            StartsAt = "2026-11-22",
            Tax = 0,
            Cycles = 0,
        };

        long expectedAmount = 0;
        string expectedStartsAt = "2026-11-22";
        long expectedTax = 0;
        int expectedCycles = 0;

        Assert.Equal(expectedAmount, model.Amount);
        Assert.Equal(expectedStartsAt, model.StartsAt);
        Assert.Equal(expectedTax, model.Tax);
        Assert.Equal(expectedCycles, model.Cycles);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new FuturePayment
        {
            Amount = 0,
            StartsAt = "2026-11-22",
            Tax = 0,
            Cycles = 0,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<FuturePayment>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new FuturePayment
        {
            Amount = 0,
            StartsAt = "2026-11-22",
            Tax = 0,
            Cycles = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<FuturePayment>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        long expectedAmount = 0;
        string expectedStartsAt = "2026-11-22";
        long expectedTax = 0;
        int expectedCycles = 0;

        Assert.Equal(expectedAmount, deserialized.Amount);
        Assert.Equal(expectedStartsAt, deserialized.StartsAt);
        Assert.Equal(expectedTax, deserialized.Tax);
        Assert.Equal(expectedCycles, deserialized.Cycles);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new FuturePayment
        {
            Amount = 0,
            StartsAt = "2026-11-22",
            Tax = 0,
            Cycles = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new FuturePayment
        {
            Amount = 0,
            StartsAt = "2026-11-22",
            Tax = 0,
        };

        Assert.Null(model.Cycles);
        Assert.False(model.RawData.ContainsKey("cycles"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new FuturePayment
        {
            Amount = 0,
            StartsAt = "2026-11-22",
            Tax = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new FuturePayment
        {
            Amount = 0,
            StartsAt = "2026-11-22",
            Tax = 0,

            Cycles = null,
        };

        Assert.Null(model.Cycles);
        Assert.True(model.RawData.ContainsKey("cycles"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new FuturePayment
        {
            Amount = 0,
            StartsAt = "2026-11-22",
            Tax = 0,

            Cycles = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new FuturePayment
        {
            Amount = 0,
            StartsAt = "2026-11-22",
            Tax = 0,
            Cycles = 0,
        };

        FuturePayment copied = new(model);

        Assert.Equal(model, copied);
    }
}
