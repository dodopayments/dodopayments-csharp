using System.Collections.Generic;
using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.UpsellFunnels;

namespace DodoPayments.Client.Tests.Models.UpsellFunnels;

public class UpsellReportOfferTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new UpsellReportOffer
        {
            Accepted = 0,
            Declined = 0,
            Failed = 0,
            Kind = UpsellOfferKind.Purchase,
            OfferID = "offer_id",
            Open = 0,
            ProductID = "product_id",
            Revenue =
            [
                new()
                {
                    Amount = 0,
                    Currency = "currency",
                    Payments = 0,
                },
            ],
            Shown = 0,
            Skipped = 0,
            TimedOut = 0,
            Condition = new OneClickAvailable(JsonSerializer.Deserialize<JsonElement>("{}")),
            ProductName = "product_name",
            TakeRate = 0,
        };

        long expectedAccepted = 0;
        long expectedDeclined = 0;
        long expectedFailed = 0;
        ApiEnum<string, UpsellOfferKind> expectedKind = UpsellOfferKind.Purchase;
        string expectedOfferID = "offer_id";
        long expectedOpen = 0;
        string expectedProductID = "product_id";
        List<UpsellReportRevenue> expectedRevenue =
        [
            new()
            {
                Amount = 0,
                Currency = "currency",
                Payments = 0,
            },
        ];
        long expectedShown = 0;
        long expectedSkipped = 0;
        long expectedTimedOut = 0;
        UpsellOfferCondition expectedCondition = new OneClickAvailable(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );
        string expectedProductName = "product_name";
        double expectedTakeRate = 0;

        Assert.Equal(expectedAccepted, model.Accepted);
        Assert.Equal(expectedDeclined, model.Declined);
        Assert.Equal(expectedFailed, model.Failed);
        Assert.Equal(expectedKind, model.Kind);
        Assert.Equal(expectedOfferID, model.OfferID);
        Assert.Equal(expectedOpen, model.Open);
        Assert.Equal(expectedProductID, model.ProductID);
        Assert.Equal(expectedRevenue.Count, model.Revenue.Count);
        for (int i = 0; i < expectedRevenue.Count; i++)
        {
            Assert.Equal(expectedRevenue[i], model.Revenue[i]);
        }
        Assert.Equal(expectedShown, model.Shown);
        Assert.Equal(expectedSkipped, model.Skipped);
        Assert.Equal(expectedTimedOut, model.TimedOut);
        Assert.Equal(expectedCondition, model.Condition);
        Assert.Equal(expectedProductName, model.ProductName);
        Assert.Equal(expectedTakeRate, model.TakeRate);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new UpsellReportOffer
        {
            Accepted = 0,
            Declined = 0,
            Failed = 0,
            Kind = UpsellOfferKind.Purchase,
            OfferID = "offer_id",
            Open = 0,
            ProductID = "product_id",
            Revenue =
            [
                new()
                {
                    Amount = 0,
                    Currency = "currency",
                    Payments = 0,
                },
            ],
            Shown = 0,
            Skipped = 0,
            TimedOut = 0,
            Condition = new OneClickAvailable(JsonSerializer.Deserialize<JsonElement>("{}")),
            ProductName = "product_name",
            TakeRate = 0,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UpsellReportOffer>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new UpsellReportOffer
        {
            Accepted = 0,
            Declined = 0,
            Failed = 0,
            Kind = UpsellOfferKind.Purchase,
            OfferID = "offer_id",
            Open = 0,
            ProductID = "product_id",
            Revenue =
            [
                new()
                {
                    Amount = 0,
                    Currency = "currency",
                    Payments = 0,
                },
            ],
            Shown = 0,
            Skipped = 0,
            TimedOut = 0,
            Condition = new OneClickAvailable(JsonSerializer.Deserialize<JsonElement>("{}")),
            ProductName = "product_name",
            TakeRate = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UpsellReportOffer>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        long expectedAccepted = 0;
        long expectedDeclined = 0;
        long expectedFailed = 0;
        ApiEnum<string, UpsellOfferKind> expectedKind = UpsellOfferKind.Purchase;
        string expectedOfferID = "offer_id";
        long expectedOpen = 0;
        string expectedProductID = "product_id";
        List<UpsellReportRevenue> expectedRevenue =
        [
            new()
            {
                Amount = 0,
                Currency = "currency",
                Payments = 0,
            },
        ];
        long expectedShown = 0;
        long expectedSkipped = 0;
        long expectedTimedOut = 0;
        UpsellOfferCondition expectedCondition = new OneClickAvailable(
            JsonSerializer.Deserialize<JsonElement>("{}")
        );
        string expectedProductName = "product_name";
        double expectedTakeRate = 0;

        Assert.Equal(expectedAccepted, deserialized.Accepted);
        Assert.Equal(expectedDeclined, deserialized.Declined);
        Assert.Equal(expectedFailed, deserialized.Failed);
        Assert.Equal(expectedKind, deserialized.Kind);
        Assert.Equal(expectedOfferID, deserialized.OfferID);
        Assert.Equal(expectedOpen, deserialized.Open);
        Assert.Equal(expectedProductID, deserialized.ProductID);
        Assert.Equal(expectedRevenue.Count, deserialized.Revenue.Count);
        for (int i = 0; i < expectedRevenue.Count; i++)
        {
            Assert.Equal(expectedRevenue[i], deserialized.Revenue[i]);
        }
        Assert.Equal(expectedShown, deserialized.Shown);
        Assert.Equal(expectedSkipped, deserialized.Skipped);
        Assert.Equal(expectedTimedOut, deserialized.TimedOut);
        Assert.Equal(expectedCondition, deserialized.Condition);
        Assert.Equal(expectedProductName, deserialized.ProductName);
        Assert.Equal(expectedTakeRate, deserialized.TakeRate);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new UpsellReportOffer
        {
            Accepted = 0,
            Declined = 0,
            Failed = 0,
            Kind = UpsellOfferKind.Purchase,
            OfferID = "offer_id",
            Open = 0,
            ProductID = "product_id",
            Revenue =
            [
                new()
                {
                    Amount = 0,
                    Currency = "currency",
                    Payments = 0,
                },
            ],
            Shown = 0,
            Skipped = 0,
            TimedOut = 0,
            Condition = new OneClickAvailable(JsonSerializer.Deserialize<JsonElement>("{}")),
            ProductName = "product_name",
            TakeRate = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new UpsellReportOffer
        {
            Accepted = 0,
            Declined = 0,
            Failed = 0,
            Kind = UpsellOfferKind.Purchase,
            OfferID = "offer_id",
            Open = 0,
            ProductID = "product_id",
            Revenue =
            [
                new()
                {
                    Amount = 0,
                    Currency = "currency",
                    Payments = 0,
                },
            ],
            Shown = 0,
            Skipped = 0,
            TimedOut = 0,
        };

        Assert.Null(model.Condition);
        Assert.False(model.RawData.ContainsKey("condition"));
        Assert.Null(model.ProductName);
        Assert.False(model.RawData.ContainsKey("product_name"));
        Assert.Null(model.TakeRate);
        Assert.False(model.RawData.ContainsKey("take_rate"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new UpsellReportOffer
        {
            Accepted = 0,
            Declined = 0,
            Failed = 0,
            Kind = UpsellOfferKind.Purchase,
            OfferID = "offer_id",
            Open = 0,
            ProductID = "product_id",
            Revenue =
            [
                new()
                {
                    Amount = 0,
                    Currency = "currency",
                    Payments = 0,
                },
            ],
            Shown = 0,
            Skipped = 0,
            TimedOut = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new UpsellReportOffer
        {
            Accepted = 0,
            Declined = 0,
            Failed = 0,
            Kind = UpsellOfferKind.Purchase,
            OfferID = "offer_id",
            Open = 0,
            ProductID = "product_id",
            Revenue =
            [
                new()
                {
                    Amount = 0,
                    Currency = "currency",
                    Payments = 0,
                },
            ],
            Shown = 0,
            Skipped = 0,
            TimedOut = 0,

            Condition = null,
            ProductName = null,
            TakeRate = null,
        };

        Assert.Null(model.Condition);
        Assert.True(model.RawData.ContainsKey("condition"));
        Assert.Null(model.ProductName);
        Assert.True(model.RawData.ContainsKey("product_name"));
        Assert.Null(model.TakeRate);
        Assert.True(model.RawData.ContainsKey("take_rate"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new UpsellReportOffer
        {
            Accepted = 0,
            Declined = 0,
            Failed = 0,
            Kind = UpsellOfferKind.Purchase,
            OfferID = "offer_id",
            Open = 0,
            ProductID = "product_id",
            Revenue =
            [
                new()
                {
                    Amount = 0,
                    Currency = "currency",
                    Payments = 0,
                },
            ],
            Shown = 0,
            Skipped = 0,
            TimedOut = 0,

            Condition = null,
            ProductName = null,
            TakeRate = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new UpsellReportOffer
        {
            Accepted = 0,
            Declined = 0,
            Failed = 0,
            Kind = UpsellOfferKind.Purchase,
            OfferID = "offer_id",
            Open = 0,
            ProductID = "product_id",
            Revenue =
            [
                new()
                {
                    Amount = 0,
                    Currency = "currency",
                    Payments = 0,
                },
            ],
            Shown = 0,
            Skipped = 0,
            TimedOut = 0,
            Condition = new OneClickAvailable(JsonSerializer.Deserialize<JsonElement>("{}")),
            ProductName = "product_name",
            TakeRate = 0,
        };

        UpsellReportOffer copied = new(model);

        Assert.Equal(model, copied);
    }
}
