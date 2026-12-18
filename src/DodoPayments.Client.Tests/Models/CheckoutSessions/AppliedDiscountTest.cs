using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.CheckoutSessions;
using DodoPayments.Client.Models.Discounts;

namespace DodoPayments.Client.Tests.Models.CheckoutSessions;

public class AppliedDiscountTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new AppliedDiscount
        {
            Amount = 0,
            AmountSaved = 0,
            Code = "code",
            DiscountID = "discount_id",
            Type = DiscountType.Flat,
            Cycles = 0,
        };

        int expectedAmount = 0;
        long expectedAmountSaved = 0;
        string expectedCode = "code";
        string expectedDiscountID = "discount_id";
        ApiEnum<string, DiscountType> expectedType = DiscountType.Flat;
        int expectedCycles = 0;

        Assert.Equal(expectedAmount, model.Amount);
        Assert.Equal(expectedAmountSaved, model.AmountSaved);
        Assert.Equal(expectedCode, model.Code);
        Assert.Equal(expectedDiscountID, model.DiscountID);
        Assert.Equal(expectedType, model.Type);
        Assert.Equal(expectedCycles, model.Cycles);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new AppliedDiscount
        {
            Amount = 0,
            AmountSaved = 0,
            Code = "code",
            DiscountID = "discount_id",
            Type = DiscountType.Flat,
            Cycles = 0,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<AppliedDiscount>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new AppliedDiscount
        {
            Amount = 0,
            AmountSaved = 0,
            Code = "code",
            DiscountID = "discount_id",
            Type = DiscountType.Flat,
            Cycles = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<AppliedDiscount>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        int expectedAmount = 0;
        long expectedAmountSaved = 0;
        string expectedCode = "code";
        string expectedDiscountID = "discount_id";
        ApiEnum<string, DiscountType> expectedType = DiscountType.Flat;
        int expectedCycles = 0;

        Assert.Equal(expectedAmount, deserialized.Amount);
        Assert.Equal(expectedAmountSaved, deserialized.AmountSaved);
        Assert.Equal(expectedCode, deserialized.Code);
        Assert.Equal(expectedDiscountID, deserialized.DiscountID);
        Assert.Equal(expectedType, deserialized.Type);
        Assert.Equal(expectedCycles, deserialized.Cycles);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new AppliedDiscount
        {
            Amount = 0,
            AmountSaved = 0,
            Code = "code",
            DiscountID = "discount_id",
            Type = DiscountType.Flat,
            Cycles = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new AppliedDiscount
        {
            Amount = 0,
            AmountSaved = 0,
            Code = "code",
            DiscountID = "discount_id",
            Type = DiscountType.Flat,
        };

        Assert.Null(model.Cycles);
        Assert.False(model.RawData.ContainsKey("cycles"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new AppliedDiscount
        {
            Amount = 0,
            AmountSaved = 0,
            Code = "code",
            DiscountID = "discount_id",
            Type = DiscountType.Flat,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new AppliedDiscount
        {
            Amount = 0,
            AmountSaved = 0,
            Code = "code",
            DiscountID = "discount_id",
            Type = DiscountType.Flat,

            Cycles = null,
        };

        Assert.Null(model.Cycles);
        Assert.True(model.RawData.ContainsKey("cycles"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new AppliedDiscount
        {
            Amount = 0,
            AmountSaved = 0,
            Code = "code",
            DiscountID = "discount_id",
            Type = DiscountType.Flat,

            Cycles = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new AppliedDiscount
        {
            Amount = 0,
            AmountSaved = 0,
            Code = "code",
            DiscountID = "discount_id",
            Type = DiscountType.Flat,
            Cycles = 0,
        };

        AppliedDiscount copied = new(model);

        Assert.Equal(model, copied);
    }
}
