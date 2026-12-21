using System;
using System.Collections.Generic;
using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.Misc;
using DodoPayments.Client.Models.Webhooks;
using Refunds = DodoPayments.Client.Models.Refunds;

namespace DodoPayments.Client.Tests.Models.Webhooks;

public class RefundSucceededWebhookEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new RefundSucceededWebhookEvent
        {
            BusinessID = "business_id",
            Data = new()
            {
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Customer = new()
                {
                    CustomerID = "customer_id",
                    Email = "email",
                    Name = "name",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    PhoneNumber = "phone_number",
                },
                IsPartial = true,
                IsRefundedByEthoca = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PaymentID = "payment_id",
                RefundID = "refund_id",
                Status = Refunds::RefundStatus.Succeeded,
                Amount = 0,
                Currency = Currency.Aed,
                Fee = new() { Amount = 0, Currency = Currency.Aed },
                NetworkReference = "network_reference",
                NetworkReferenceType = Refunds::RefundNetworkReferenceType.AcquirerReferenceNumber,
                NetworkReferenceUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Reason = "reason",
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string expectedBusinessID = "business_id";
        Refunds::Refund expectedData = new()
        {
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            IsPartial = true,
            IsRefundedByEthoca = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PaymentID = "payment_id",
            RefundID = "refund_id",
            Status = Refunds::RefundStatus.Succeeded,
            Amount = 0,
            Currency = Currency.Aed,
            Fee = new() { Amount = 0, Currency = Currency.Aed },
            NetworkReference = "network_reference",
            NetworkReferenceType = Refunds::RefundNetworkReferenceType.AcquirerReferenceNumber,
            NetworkReferenceUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Reason = "reason",
        };
        DateTimeOffset expectedTimestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        JsonElement expectedType = JsonSerializer.SerializeToElement("refund.succeeded");

        Assert.Equal(expectedBusinessID, model.BusinessID);
        Assert.Equal(expectedData, model.Data);
        Assert.Equal(expectedTimestamp, model.Timestamp);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new RefundSucceededWebhookEvent
        {
            BusinessID = "business_id",
            Data = new()
            {
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Customer = new()
                {
                    CustomerID = "customer_id",
                    Email = "email",
                    Name = "name",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    PhoneNumber = "phone_number",
                },
                IsPartial = true,
                IsRefundedByEthoca = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PaymentID = "payment_id",
                RefundID = "refund_id",
                Status = Refunds::RefundStatus.Succeeded,
                Amount = 0,
                Currency = Currency.Aed,
                Fee = new() { Amount = 0, Currency = Currency.Aed },
                NetworkReference = "network_reference",
                NetworkReferenceType = Refunds::RefundNetworkReferenceType.AcquirerReferenceNumber,
                NetworkReferenceUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Reason = "reason",
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<RefundSucceededWebhookEvent>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new RefundSucceededWebhookEvent
        {
            BusinessID = "business_id",
            Data = new()
            {
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Customer = new()
                {
                    CustomerID = "customer_id",
                    Email = "email",
                    Name = "name",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    PhoneNumber = "phone_number",
                },
                IsPartial = true,
                IsRefundedByEthoca = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PaymentID = "payment_id",
                RefundID = "refund_id",
                Status = Refunds::RefundStatus.Succeeded,
                Amount = 0,
                Currency = Currency.Aed,
                Fee = new() { Amount = 0, Currency = Currency.Aed },
                NetworkReference = "network_reference",
                NetworkReferenceType = Refunds::RefundNetworkReferenceType.AcquirerReferenceNumber,
                NetworkReferenceUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Reason = "reason",
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<RefundSucceededWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedBusinessID = "business_id";
        Refunds::Refund expectedData = new()
        {
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            IsPartial = true,
            IsRefundedByEthoca = true,
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PaymentID = "payment_id",
            RefundID = "refund_id",
            Status = Refunds::RefundStatus.Succeeded,
            Amount = 0,
            Currency = Currency.Aed,
            Fee = new() { Amount = 0, Currency = Currency.Aed },
            NetworkReference = "network_reference",
            NetworkReferenceType = Refunds::RefundNetworkReferenceType.AcquirerReferenceNumber,
            NetworkReferenceUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Reason = "reason",
        };
        DateTimeOffset expectedTimestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        JsonElement expectedType = JsonSerializer.SerializeToElement("refund.succeeded");

        Assert.Equal(expectedBusinessID, deserialized.BusinessID);
        Assert.Equal(expectedData, deserialized.Data);
        Assert.Equal(expectedTimestamp, deserialized.Timestamp);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new RefundSucceededWebhookEvent
        {
            BusinessID = "business_id",
            Data = new()
            {
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Customer = new()
                {
                    CustomerID = "customer_id",
                    Email = "email",
                    Name = "name",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    PhoneNumber = "phone_number",
                },
                IsPartial = true,
                IsRefundedByEthoca = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PaymentID = "payment_id",
                RefundID = "refund_id",
                Status = Refunds::RefundStatus.Succeeded,
                Amount = 0,
                Currency = Currency.Aed,
                Fee = new() { Amount = 0, Currency = Currency.Aed },
                NetworkReference = "network_reference",
                NetworkReferenceType = Refunds::RefundNetworkReferenceType.AcquirerReferenceNumber,
                NetworkReferenceUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Reason = "reason",
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new RefundSucceededWebhookEvent
        {
            BusinessID = "business_id",
            Data = new()
            {
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Customer = new()
                {
                    CustomerID = "customer_id",
                    Email = "email",
                    Name = "name",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    PhoneNumber = "phone_number",
                },
                IsPartial = true,
                IsRefundedByEthoca = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PaymentID = "payment_id",
                RefundID = "refund_id",
                Status = Refunds::RefundStatus.Succeeded,
                Amount = 0,
                Currency = Currency.Aed,
                Fee = new() { Amount = 0, Currency = Currency.Aed },
                NetworkReference = "network_reference",
                NetworkReferenceType = Refunds::RefundNetworkReferenceType.AcquirerReferenceNumber,
                NetworkReferenceUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Reason = "reason",
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        RefundSucceededWebhookEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}
