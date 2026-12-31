using System;
using System.Collections.Generic;
using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.Disputes;

namespace DodoPayments.Client.Tests.Models.Disputes;

public class DisputeListPageResponseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new DisputeListPageResponse
        {
            Items =
            [
                new()
                {
                    Amount = "amount",
                    BusinessID = "business_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Currency = "currency",
                    DisputeID = "dispute_id",
                    DisputeStage = DisputeDisputeStage.PreDispute,
                    DisputeStatus = DisputeDisputeStatus.DisputeOpened,
                    PaymentID = "payment_id",
                    PaymentProvider = DisputeListResponsePaymentProvider.Stripe,
                    RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    CustomerEmail = "customer_email",
                    DraftUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    IsResolvedByRdr = true,
                    Network = "network",
                    NetworkReasonCode = "network_reason_code",
                    ReasonTitle = "reason_title",
                },
            ],
        };

        List<DisputeListResponse> expectedItems =
        [
            new()
            {
                Amount = "amount",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Currency = "currency",
                DisputeID = "dispute_id",
                DisputeStage = DisputeDisputeStage.PreDispute,
                DisputeStatus = DisputeDisputeStatus.DisputeOpened,
                PaymentID = "payment_id",
                PaymentProvider = DisputeListResponsePaymentProvider.Stripe,
                RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerEmail = "customer_email",
                DraftUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                IsResolvedByRdr = true,
                Network = "network",
                NetworkReasonCode = "network_reason_code",
                ReasonTitle = "reason_title",
            },
        ];

        Assert.Equal(expectedItems.Count, model.Items.Count);
        for (int i = 0; i < expectedItems.Count; i++)
        {
            Assert.Equal(expectedItems[i], model.Items[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new DisputeListPageResponse
        {
            Items =
            [
                new()
                {
                    Amount = "amount",
                    BusinessID = "business_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Currency = "currency",
                    DisputeID = "dispute_id",
                    DisputeStage = DisputeDisputeStage.PreDispute,
                    DisputeStatus = DisputeDisputeStatus.DisputeOpened,
                    PaymentID = "payment_id",
                    PaymentProvider = DisputeListResponsePaymentProvider.Stripe,
                    RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    CustomerEmail = "customer_email",
                    DraftUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    IsResolvedByRdr = true,
                    Network = "network",
                    NetworkReasonCode = "network_reason_code",
                    ReasonTitle = "reason_title",
                },
            ],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<DisputeListPageResponse>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new DisputeListPageResponse
        {
            Items =
            [
                new()
                {
                    Amount = "amount",
                    BusinessID = "business_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Currency = "currency",
                    DisputeID = "dispute_id",
                    DisputeStage = DisputeDisputeStage.PreDispute,
                    DisputeStatus = DisputeDisputeStatus.DisputeOpened,
                    PaymentID = "payment_id",
                    PaymentProvider = DisputeListResponsePaymentProvider.Stripe,
                    RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    CustomerEmail = "customer_email",
                    DraftUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    IsResolvedByRdr = true,
                    Network = "network",
                    NetworkReasonCode = "network_reason_code",
                    ReasonTitle = "reason_title",
                },
            ],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<DisputeListPageResponse>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<DisputeListResponse> expectedItems =
        [
            new()
            {
                Amount = "amount",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Currency = "currency",
                DisputeID = "dispute_id",
                DisputeStage = DisputeDisputeStage.PreDispute,
                DisputeStatus = DisputeDisputeStatus.DisputeOpened,
                PaymentID = "payment_id",
                PaymentProvider = DisputeListResponsePaymentProvider.Stripe,
                RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerEmail = "customer_email",
                DraftUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                IsResolvedByRdr = true,
                Network = "network",
                NetworkReasonCode = "network_reason_code",
                ReasonTitle = "reason_title",
            },
        ];

        Assert.Equal(expectedItems.Count, deserialized.Items.Count);
        for (int i = 0; i < expectedItems.Count; i++)
        {
            Assert.Equal(expectedItems[i], deserialized.Items[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new DisputeListPageResponse
        {
            Items =
            [
                new()
                {
                    Amount = "amount",
                    BusinessID = "business_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Currency = "currency",
                    DisputeID = "dispute_id",
                    DisputeStage = DisputeDisputeStage.PreDispute,
                    DisputeStatus = DisputeDisputeStatus.DisputeOpened,
                    PaymentID = "payment_id",
                    PaymentProvider = DisputeListResponsePaymentProvider.Stripe,
                    RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    CustomerEmail = "customer_email",
                    DraftUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    IsResolvedByRdr = true,
                    Network = "network",
                    NetworkReasonCode = "network_reason_code",
                    ReasonTitle = "reason_title",
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new DisputeListPageResponse
        {
            Items =
            [
                new()
                {
                    Amount = "amount",
                    BusinessID = "business_id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Currency = "currency",
                    DisputeID = "dispute_id",
                    DisputeStage = DisputeDisputeStage.PreDispute,
                    DisputeStatus = DisputeDisputeStatus.DisputeOpened,
                    PaymentID = "payment_id",
                    PaymentProvider = DisputeListResponsePaymentProvider.Stripe,
                    RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    CustomerEmail = "customer_email",
                    DraftUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    IsResolvedByRdr = true,
                    Network = "network",
                    NetworkReasonCode = "network_reason_code",
                    ReasonTitle = "reason_title",
                },
            ],
        };

        DisputeListPageResponse copied = new(model);

        Assert.Equal(model, copied);
    }
}
