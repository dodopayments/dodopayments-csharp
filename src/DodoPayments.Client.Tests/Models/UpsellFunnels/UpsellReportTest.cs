using System.Collections.Generic;
using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.UpsellFunnels;

namespace DodoPayments.Client.Tests.Models.UpsellFunnels;

public class UpsellReportTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new UpsellReport
        {
            Edges =
            [
                new()
                {
                    Count = 0,
                    From = "from",
                    To = "to",
                    Outcome = "outcome",
                },
            ],
            Journeys = 0,
            Offers =
            [
                new()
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
                    Condition = new OneClickAvailable(
                        JsonSerializer.Deserialize<JsonElement>("{}")
                    ),
                    ProductName = "product_name",
                    TakeRate = 0,
                },
            ],
            VersionNo = 0,
        };

        List<UpsellReportEdge> expectedEdges =
        [
            new()
            {
                Count = 0,
                From = "from",
                To = "to",
                Outcome = "outcome",
            },
        ];
        long expectedJourneys = 0;
        List<UpsellReportOffer> expectedOffers =
        [
            new()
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
            },
        ];
        int expectedVersionNo = 0;

        Assert.Equal(expectedEdges.Count, model.Edges.Count);
        for (int i = 0; i < expectedEdges.Count; i++)
        {
            Assert.Equal(expectedEdges[i], model.Edges[i]);
        }
        Assert.Equal(expectedJourneys, model.Journeys);
        Assert.Equal(expectedOffers.Count, model.Offers.Count);
        for (int i = 0; i < expectedOffers.Count; i++)
        {
            Assert.Equal(expectedOffers[i], model.Offers[i]);
        }
        Assert.Equal(expectedVersionNo, model.VersionNo);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new UpsellReport
        {
            Edges =
            [
                new()
                {
                    Count = 0,
                    From = "from",
                    To = "to",
                    Outcome = "outcome",
                },
            ],
            Journeys = 0,
            Offers =
            [
                new()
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
                    Condition = new OneClickAvailable(
                        JsonSerializer.Deserialize<JsonElement>("{}")
                    ),
                    ProductName = "product_name",
                    TakeRate = 0,
                },
            ],
            VersionNo = 0,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UpsellReport>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new UpsellReport
        {
            Edges =
            [
                new()
                {
                    Count = 0,
                    From = "from",
                    To = "to",
                    Outcome = "outcome",
                },
            ],
            Journeys = 0,
            Offers =
            [
                new()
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
                    Condition = new OneClickAvailable(
                        JsonSerializer.Deserialize<JsonElement>("{}")
                    ),
                    ProductName = "product_name",
                    TakeRate = 0,
                },
            ],
            VersionNo = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UpsellReport>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<UpsellReportEdge> expectedEdges =
        [
            new()
            {
                Count = 0,
                From = "from",
                To = "to",
                Outcome = "outcome",
            },
        ];
        long expectedJourneys = 0;
        List<UpsellReportOffer> expectedOffers =
        [
            new()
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
            },
        ];
        int expectedVersionNo = 0;

        Assert.Equal(expectedEdges.Count, deserialized.Edges.Count);
        for (int i = 0; i < expectedEdges.Count; i++)
        {
            Assert.Equal(expectedEdges[i], deserialized.Edges[i]);
        }
        Assert.Equal(expectedJourneys, deserialized.Journeys);
        Assert.Equal(expectedOffers.Count, deserialized.Offers.Count);
        for (int i = 0; i < expectedOffers.Count; i++)
        {
            Assert.Equal(expectedOffers[i], deserialized.Offers[i]);
        }
        Assert.Equal(expectedVersionNo, deserialized.VersionNo);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new UpsellReport
        {
            Edges =
            [
                new()
                {
                    Count = 0,
                    From = "from",
                    To = "to",
                    Outcome = "outcome",
                },
            ],
            Journeys = 0,
            Offers =
            [
                new()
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
                    Condition = new OneClickAvailable(
                        JsonSerializer.Deserialize<JsonElement>("{}")
                    ),
                    ProductName = "product_name",
                    TakeRate = 0,
                },
            ],
            VersionNo = 0,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new UpsellReport
        {
            Edges =
            [
                new()
                {
                    Count = 0,
                    From = "from",
                    To = "to",
                    Outcome = "outcome",
                },
            ],
            Journeys = 0,
            Offers =
            [
                new()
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
                    Condition = new OneClickAvailable(
                        JsonSerializer.Deserialize<JsonElement>("{}")
                    ),
                    ProductName = "product_name",
                    TakeRate = 0,
                },
            ],
            VersionNo = 0,
        };

        UpsellReport copied = new(model);

        Assert.Equal(model, copied);
    }
}
