using System;
using System.Collections.Generic;
using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.Misc;
using DodoPayments.Client.Models.UpsellJourneys;

namespace DodoPayments.Client.Tests.Models.UpsellJourneys;

public class UpsellJourneyTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new UpsellJourney
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            FirstPaymentID = "first_payment_id",
            FunnelID = "funnel_id",
            Status = UpsellJourneyStatus.Active,
            Steps =
            [
                new()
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
                },
            ],
            VersionNo = 0,
        };

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedCustomerID = "customer_id";
        DateTimeOffset expectedExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedFirstPaymentID = "first_payment_id";
        string expectedFunnelID = "funnel_id";
        ApiEnum<string, UpsellJourneyStatus> expectedStatus = UpsellJourneyStatus.Active;
        List<UpsellJourneyStep> expectedSteps =
        [
            new()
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
            },
        ];
        int expectedVersionNo = 0;

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedCustomerID, model.CustomerID);
        Assert.Equal(expectedExpiresAt, model.ExpiresAt);
        Assert.Equal(expectedFirstPaymentID, model.FirstPaymentID);
        Assert.Equal(expectedFunnelID, model.FunnelID);
        Assert.Equal(expectedStatus, model.Status);
        Assert.Equal(expectedSteps.Count, model.Steps.Count);
        for (int i = 0; i < expectedSteps.Count; i++)
        {
            Assert.Equal(expectedSteps[i], model.Steps[i]);
        }
        Assert.Equal(expectedVersionNo, model.VersionNo);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new UpsellJourney
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            FirstPaymentID = "first_payment_id",
            FunnelID = "funnel_id",
            Status = UpsellJourneyStatus.Active,
            Steps =
            [
                new()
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
                },
            ],
            VersionNo = 0,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UpsellJourney>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new UpsellJourney
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            FirstPaymentID = "first_payment_id",
            FunnelID = "funnel_id",
            Status = UpsellJourneyStatus.Active,
            Steps =
            [
                new()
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
                },
            ],
            VersionNo = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UpsellJourney>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedCustomerID = "customer_id";
        DateTimeOffset expectedExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedFirstPaymentID = "first_payment_id";
        string expectedFunnelID = "funnel_id";
        ApiEnum<string, UpsellJourneyStatus> expectedStatus = UpsellJourneyStatus.Active;
        List<UpsellJourneyStep> expectedSteps =
        [
            new()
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
            },
        ];
        int expectedVersionNo = 0;

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedCustomerID, deserialized.CustomerID);
        Assert.Equal(expectedExpiresAt, deserialized.ExpiresAt);
        Assert.Equal(expectedFirstPaymentID, deserialized.FirstPaymentID);
        Assert.Equal(expectedFunnelID, deserialized.FunnelID);
        Assert.Equal(expectedStatus, deserialized.Status);
        Assert.Equal(expectedSteps.Count, deserialized.Steps.Count);
        for (int i = 0; i < expectedSteps.Count; i++)
        {
            Assert.Equal(expectedSteps[i], deserialized.Steps[i]);
        }
        Assert.Equal(expectedVersionNo, deserialized.VersionNo);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new UpsellJourney
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            FirstPaymentID = "first_payment_id",
            FunnelID = "funnel_id",
            Status = UpsellJourneyStatus.Active,
            Steps =
            [
                new()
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
                },
            ],
            VersionNo = 0,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new UpsellJourney
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            FirstPaymentID = "first_payment_id",
            FunnelID = "funnel_id",
            Status = UpsellJourneyStatus.Active,
            Steps =
            [
                new()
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
                },
            ],
            VersionNo = 0,
        };

        UpsellJourney copied = new(model);

        Assert.Equal(model, copied);
    }
}
