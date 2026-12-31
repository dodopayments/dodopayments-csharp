using System;
using System.Collections.Generic;
using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.Misc;
using DodoPayments.Client.Models.UpsellJourneys;

namespace DodoPayments.Client.Tests.Models.UpsellJourneys;

public class UpsellJourneyStepTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new UpsellJourneyStep
        {
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = Currency.Aed,
            OfferID = "offer_id",
            Outcome = UpsellStepOutcome.Shown,
            PaymentIds = ["string"],
            Seq = 0,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayMode = UpsellPayMode.OneClick,
            QuoteTotal = 0,
        };

        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, Currency> expectedCurrency = Currency.Aed;
        string expectedOfferID = "offer_id";
        ApiEnum<string, UpsellStepOutcome> expectedOutcome = UpsellStepOutcome.Shown;
        List<string> expectedPaymentIds = ["string"];
        int expectedSeq = 0;
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, UpsellPayMode> expectedPayMode = UpsellPayMode.OneClick;
        long expectedQuoteTotal = 0;

        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedCurrency, model.Currency);
        Assert.Equal(expectedOfferID, model.OfferID);
        Assert.Equal(expectedOutcome, model.Outcome);
        Assert.Equal(expectedPaymentIds.Count, model.PaymentIds.Count);
        for (int i = 0; i < expectedPaymentIds.Count; i++)
        {
            Assert.Equal(expectedPaymentIds[i], model.PaymentIds[i]);
        }
        Assert.Equal(expectedSeq, model.Seq);
        Assert.Equal(expectedUpdatedAt, model.UpdatedAt);
        Assert.Equal(expectedPayMode, model.PayMode);
        Assert.Equal(expectedQuoteTotal, model.QuoteTotal);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new UpsellJourneyStep
        {
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = Currency.Aed,
            OfferID = "offer_id",
            Outcome = UpsellStepOutcome.Shown,
            PaymentIds = ["string"],
            Seq = 0,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayMode = UpsellPayMode.OneClick,
            QuoteTotal = 0,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UpsellJourneyStep>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new UpsellJourneyStep
        {
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = Currency.Aed,
            OfferID = "offer_id",
            Outcome = UpsellStepOutcome.Shown,
            PaymentIds = ["string"],
            Seq = 0,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayMode = UpsellPayMode.OneClick,
            QuoteTotal = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UpsellJourneyStep>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, Currency> expectedCurrency = Currency.Aed;
        string expectedOfferID = "offer_id";
        ApiEnum<string, UpsellStepOutcome> expectedOutcome = UpsellStepOutcome.Shown;
        List<string> expectedPaymentIds = ["string"];
        int expectedSeq = 0;
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, UpsellPayMode> expectedPayMode = UpsellPayMode.OneClick;
        long expectedQuoteTotal = 0;

        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedCurrency, deserialized.Currency);
        Assert.Equal(expectedOfferID, deserialized.OfferID);
        Assert.Equal(expectedOutcome, deserialized.Outcome);
        Assert.Equal(expectedPaymentIds.Count, deserialized.PaymentIds.Count);
        for (int i = 0; i < expectedPaymentIds.Count; i++)
        {
            Assert.Equal(expectedPaymentIds[i], deserialized.PaymentIds[i]);
        }
        Assert.Equal(expectedSeq, deserialized.Seq);
        Assert.Equal(expectedUpdatedAt, deserialized.UpdatedAt);
        Assert.Equal(expectedPayMode, deserialized.PayMode);
        Assert.Equal(expectedQuoteTotal, deserialized.QuoteTotal);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new UpsellJourneyStep
        {
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = Currency.Aed,
            OfferID = "offer_id",
            Outcome = UpsellStepOutcome.Shown,
            PaymentIds = ["string"],
            Seq = 0,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayMode = UpsellPayMode.OneClick,
            QuoteTotal = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new UpsellJourneyStep
        {
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = Currency.Aed,
            OfferID = "offer_id",
            Outcome = UpsellStepOutcome.Shown,
            PaymentIds = ["string"],
            Seq = 0,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        Assert.Null(model.PayMode);
        Assert.False(model.RawData.ContainsKey("pay_mode"));
        Assert.Null(model.QuoteTotal);
        Assert.False(model.RawData.ContainsKey("quote_total"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new UpsellJourneyStep
        {
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = Currency.Aed,
            OfferID = "offer_id",
            Outcome = UpsellStepOutcome.Shown,
            PaymentIds = ["string"],
            Seq = 0,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new UpsellJourneyStep
        {
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = Currency.Aed,
            OfferID = "offer_id",
            Outcome = UpsellStepOutcome.Shown,
            PaymentIds = ["string"],
            Seq = 0,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),

            PayMode = null,
            QuoteTotal = null,
        };

        Assert.Null(model.PayMode);
        Assert.True(model.RawData.ContainsKey("pay_mode"));
        Assert.Null(model.QuoteTotal);
        Assert.True(model.RawData.ContainsKey("quote_total"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new UpsellJourneyStep
        {
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = Currency.Aed,
            OfferID = "offer_id",
            Outcome = UpsellStepOutcome.Shown,
            PaymentIds = ["string"],
            Seq = 0,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),

            PayMode = null,
            QuoteTotal = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new UpsellJourneyStep
        {
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = Currency.Aed,
            OfferID = "offer_id",
            Outcome = UpsellStepOutcome.Shown,
            PaymentIds = ["string"],
            Seq = 0,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            PayMode = UpsellPayMode.OneClick,
            QuoteTotal = 0,
        };

        UpsellJourneyStep copied = new(model);

        Assert.Equal(model, copied);
    }
}
