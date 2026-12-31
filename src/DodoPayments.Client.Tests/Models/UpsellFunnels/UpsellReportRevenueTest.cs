using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.UpsellFunnels;

namespace DodoPayments.Client.Tests.Models.UpsellFunnels;

public class UpsellReportRevenueTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new UpsellReportRevenue
        {
            Amount = 0,
            Currency = "currency",
            Payments = 0,
        };

        long expectedAmount = 0;
        string expectedCurrency = "currency";
        long expectedPayments = 0;

        Assert.Equal(expectedAmount, model.Amount);
        Assert.Equal(expectedCurrency, model.Currency);
        Assert.Equal(expectedPayments, model.Payments);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new UpsellReportRevenue
        {
            Amount = 0,
            Currency = "currency",
            Payments = 0,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UpsellReportRevenue>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new UpsellReportRevenue
        {
            Amount = 0,
            Currency = "currency",
            Payments = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UpsellReportRevenue>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        long expectedAmount = 0;
        string expectedCurrency = "currency";
        long expectedPayments = 0;

        Assert.Equal(expectedAmount, deserialized.Amount);
        Assert.Equal(expectedCurrency, deserialized.Currency);
        Assert.Equal(expectedPayments, deserialized.Payments);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new UpsellReportRevenue
        {
            Amount = 0,
            Currency = "currency",
            Payments = 0,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new UpsellReportRevenue
        {
            Amount = 0,
            Currency = "currency",
            Payments = 0,
        };

        UpsellReportRevenue copied = new(model);

        Assert.Equal(model, copied);
    }
}
