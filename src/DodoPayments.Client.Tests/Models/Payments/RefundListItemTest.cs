using System;
using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.Payments;
using DodoPayments.Client.Models.Refunds;
using Misc = DodoPayments.Client.Models.Misc;

namespace DodoPayments.Client.Tests.Models.Payments;

public class RefundListItemTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new RefundListItem
        {
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            IsPartial = true,
            IsRefundedByEthoca = true,
            PaymentID = "payment_id",
            RefundID = "refund_id",
            Status = RefundStatus.Succeeded,
            Amount = 0,
            Currency = Misc::Currency.Aed,
            NetworkReference = "network_reference",
            NetworkReferenceType = RefundNetworkReferenceType.AcquirerReferenceNumber,
            NetworkReferenceUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Reason = "reason",
        };

        string expectedBusinessID = "business_id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        bool expectedIsPartial = true;
        bool expectedIsRefundedByEthoca = true;
        string expectedPaymentID = "payment_id";
        string expectedRefundID = "refund_id";
        ApiEnum<string, RefundStatus> expectedStatus = RefundStatus.Succeeded;
        int expectedAmount = 0;
        ApiEnum<string, Misc::Currency> expectedCurrency = Misc::Currency.Aed;
        string expectedNetworkReference = "network_reference";
        ApiEnum<string, RefundNetworkReferenceType> expectedNetworkReferenceType =
            RefundNetworkReferenceType.AcquirerReferenceNumber;
        DateTimeOffset expectedNetworkReferenceUpdatedAt = DateTimeOffset.Parse(
            "2019-12-27T18:11:19.117Z"
        );
        string expectedReason = "reason";

        Assert.Equal(expectedBusinessID, model.BusinessID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedIsPartial, model.IsPartial);
        Assert.Equal(expectedIsRefundedByEthoca, model.IsRefundedByEthoca);
        Assert.Equal(expectedPaymentID, model.PaymentID);
        Assert.Equal(expectedRefundID, model.RefundID);
        Assert.Equal(expectedStatus, model.Status);
        Assert.Equal(expectedAmount, model.Amount);
        Assert.Equal(expectedCurrency, model.Currency);
        Assert.Equal(expectedNetworkReference, model.NetworkReference);
        Assert.Equal(expectedNetworkReferenceType, model.NetworkReferenceType);
        Assert.Equal(expectedNetworkReferenceUpdatedAt, model.NetworkReferenceUpdatedAt);
        Assert.Equal(expectedReason, model.Reason);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new RefundListItem
        {
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            IsPartial = true,
            IsRefundedByEthoca = true,
            PaymentID = "payment_id",
            RefundID = "refund_id",
            Status = RefundStatus.Succeeded,
            Amount = 0,
            Currency = Misc::Currency.Aed,
            NetworkReference = "network_reference",
            NetworkReferenceType = RefundNetworkReferenceType.AcquirerReferenceNumber,
            NetworkReferenceUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Reason = "reason",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<RefundListItem>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new RefundListItem
        {
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            IsPartial = true,
            IsRefundedByEthoca = true,
            PaymentID = "payment_id",
            RefundID = "refund_id",
            Status = RefundStatus.Succeeded,
            Amount = 0,
            Currency = Misc::Currency.Aed,
            NetworkReference = "network_reference",
            NetworkReferenceType = RefundNetworkReferenceType.AcquirerReferenceNumber,
            NetworkReferenceUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Reason = "reason",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<RefundListItem>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedBusinessID = "business_id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        bool expectedIsPartial = true;
        bool expectedIsRefundedByEthoca = true;
        string expectedPaymentID = "payment_id";
        string expectedRefundID = "refund_id";
        ApiEnum<string, RefundStatus> expectedStatus = RefundStatus.Succeeded;
        int expectedAmount = 0;
        ApiEnum<string, Misc::Currency> expectedCurrency = Misc::Currency.Aed;
        string expectedNetworkReference = "network_reference";
        ApiEnum<string, RefundNetworkReferenceType> expectedNetworkReferenceType =
            RefundNetworkReferenceType.AcquirerReferenceNumber;
        DateTimeOffset expectedNetworkReferenceUpdatedAt = DateTimeOffset.Parse(
            "2019-12-27T18:11:19.117Z"
        );
        string expectedReason = "reason";

        Assert.Equal(expectedBusinessID, deserialized.BusinessID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedIsPartial, deserialized.IsPartial);
        Assert.Equal(expectedIsRefundedByEthoca, deserialized.IsRefundedByEthoca);
        Assert.Equal(expectedPaymentID, deserialized.PaymentID);
        Assert.Equal(expectedRefundID, deserialized.RefundID);
        Assert.Equal(expectedStatus, deserialized.Status);
        Assert.Equal(expectedAmount, deserialized.Amount);
        Assert.Equal(expectedCurrency, deserialized.Currency);
        Assert.Equal(expectedNetworkReference, deserialized.NetworkReference);
        Assert.Equal(expectedNetworkReferenceType, deserialized.NetworkReferenceType);
        Assert.Equal(expectedNetworkReferenceUpdatedAt, deserialized.NetworkReferenceUpdatedAt);
        Assert.Equal(expectedReason, deserialized.Reason);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new RefundListItem
        {
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            IsPartial = true,
            IsRefundedByEthoca = true,
            PaymentID = "payment_id",
            RefundID = "refund_id",
            Status = RefundStatus.Succeeded,
            Amount = 0,
            Currency = Misc::Currency.Aed,
            NetworkReference = "network_reference",
            NetworkReferenceType = RefundNetworkReferenceType.AcquirerReferenceNumber,
            NetworkReferenceUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Reason = "reason",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new RefundListItem
        {
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            IsPartial = true,
            IsRefundedByEthoca = true,
            PaymentID = "payment_id",
            RefundID = "refund_id",
            Status = RefundStatus.Succeeded,
        };

        Assert.Null(model.Amount);
        Assert.False(model.RawData.ContainsKey("amount"));
        Assert.Null(model.Currency);
        Assert.False(model.RawData.ContainsKey("currency"));
        Assert.Null(model.NetworkReference);
        Assert.False(model.RawData.ContainsKey("network_reference"));
        Assert.Null(model.NetworkReferenceType);
        Assert.False(model.RawData.ContainsKey("network_reference_type"));
        Assert.Null(model.NetworkReferenceUpdatedAt);
        Assert.False(model.RawData.ContainsKey("network_reference_updated_at"));
        Assert.Null(model.Reason);
        Assert.False(model.RawData.ContainsKey("reason"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new RefundListItem
        {
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            IsPartial = true,
            IsRefundedByEthoca = true,
            PaymentID = "payment_id",
            RefundID = "refund_id",
            Status = RefundStatus.Succeeded,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new RefundListItem
        {
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            IsPartial = true,
            IsRefundedByEthoca = true,
            PaymentID = "payment_id",
            RefundID = "refund_id",
            Status = RefundStatus.Succeeded,

            Amount = null,
            Currency = null,
            NetworkReference = null,
            NetworkReferenceType = null,
            NetworkReferenceUpdatedAt = null,
            Reason = null,
        };

        Assert.Null(model.Amount);
        Assert.True(model.RawData.ContainsKey("amount"));
        Assert.Null(model.Currency);
        Assert.True(model.RawData.ContainsKey("currency"));
        Assert.Null(model.NetworkReference);
        Assert.True(model.RawData.ContainsKey("network_reference"));
        Assert.Null(model.NetworkReferenceType);
        Assert.True(model.RawData.ContainsKey("network_reference_type"));
        Assert.Null(model.NetworkReferenceUpdatedAt);
        Assert.True(model.RawData.ContainsKey("network_reference_updated_at"));
        Assert.Null(model.Reason);
        Assert.True(model.RawData.ContainsKey("reason"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new RefundListItem
        {
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            IsPartial = true,
            IsRefundedByEthoca = true,
            PaymentID = "payment_id",
            RefundID = "refund_id",
            Status = RefundStatus.Succeeded,

            Amount = null,
            Currency = null,
            NetworkReference = null,
            NetworkReferenceType = null,
            NetworkReferenceUpdatedAt = null,
            Reason = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new RefundListItem
        {
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            IsPartial = true,
            IsRefundedByEthoca = true,
            PaymentID = "payment_id",
            RefundID = "refund_id",
            Status = RefundStatus.Succeeded,
            Amount = 0,
            Currency = Misc::Currency.Aed,
            NetworkReference = "network_reference",
            NetworkReferenceType = RefundNetworkReferenceType.AcquirerReferenceNumber,
            NetworkReferenceUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Reason = "reason",
        };

        RefundListItem copied = new(model);

        Assert.Equal(model, copied);
    }
}
