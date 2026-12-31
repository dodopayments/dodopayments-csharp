using System;
using System.Collections.Generic;
using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;
using DodoPayments.Client.Models.Misc;
using Disputes = DodoPayments.Client.Models.Disputes;
using Payments = DodoPayments.Client.Models.Payments;

namespace DodoPayments.Client.Tests.Models.Disputes;

public class GetDisputeTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Disputes::GetDispute
        {
            AcceptedPolicies =
            [
                new()
                {
                    BrandID = "brand_id",
                    TermsOfService = "terms_of_service",
                    PrivacyPolicy = "privacy_policy",
                    RefundPolicy = "refund_policy",
                },
            ],
            Amount = "amount",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = "currency",
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            DisputeID = "dispute_id",
            DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
            DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
            PaymentID = "payment_id",
            PaymentProvider = Disputes::PaymentProvider.Stripe,
            RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DraftUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Fee = new() { Amount = 0, Currency = Currency.Aed },
            IsResolvedByRdr = true,
            Network = "network",
            NetworkReasonCode = "network_reason_code",
            Reason = "reason",
            ReasonTitle = "reason_title",
            Remarks = "remarks",
            TermsAcceptedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        List<Payments::AcceptedPolicy> expectedAcceptedPolicies =
        [
            new()
            {
                BrandID = "brand_id",
                TermsOfService = "terms_of_service",
                PrivacyPolicy = "privacy_policy",
                RefundPolicy = "refund_policy",
            },
        ];
        string expectedAmount = "amount";
        string expectedBrandID = "brand_id";
        string expectedBusinessID = "business_id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedCurrency = "currency";
        Payments::CustomerLimitedDetails expectedCustomer = new()
        {
            CustomerID = "customer_id",
            Email = "email",
            Name = "name",
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PhoneNumber = "phone_number",
        };
        string expectedDisputeID = "dispute_id";
        ApiEnum<string, Disputes::DisputeDisputeStage> expectedDisputeStage =
            Disputes::DisputeDisputeStage.PreDispute;
        ApiEnum<string, Disputes::DisputeDisputeStatus> expectedDisputeStatus =
            Disputes::DisputeDisputeStatus.DisputeOpened;
        string expectedPaymentID = "payment_id";
        ApiEnum<string, Disputes::PaymentProvider> expectedPaymentProvider =
            Disputes::PaymentProvider.Stripe;
        DateTimeOffset expectedRespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        DateTimeOffset expectedDraftUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        FeeAmount expectedFee = new() { Amount = 0, Currency = Currency.Aed };
        bool expectedIsResolvedByRdr = true;
        string expectedNetwork = "network";
        string expectedNetworkReasonCode = "network_reason_code";
        string expectedReason = "reason";
        string expectedReasonTitle = "reason_title";
        string expectedRemarks = "remarks";
        DateTimeOffset expectedTermsAcceptedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");

        Assert.Equal(expectedAcceptedPolicies.Count, model.AcceptedPolicies.Count);
        for (int i = 0; i < expectedAcceptedPolicies.Count; i++)
        {
            Assert.Equal(expectedAcceptedPolicies[i], model.AcceptedPolicies[i]);
        }
        Assert.Equal(expectedAmount, model.Amount);
        Assert.Equal(expectedBrandID, model.BrandID);
        Assert.Equal(expectedBusinessID, model.BusinessID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedCurrency, model.Currency);
        Assert.Equal(expectedCustomer, model.Customer);
        Assert.Equal(expectedDisputeID, model.DisputeID);
        Assert.Equal(expectedDisputeStage, model.DisputeStage);
        Assert.Equal(expectedDisputeStatus, model.DisputeStatus);
        Assert.Equal(expectedPaymentID, model.PaymentID);
        Assert.Equal(expectedPaymentProvider, model.PaymentProvider);
        Assert.Equal(expectedRespondBy, model.RespondBy);
        Assert.Equal(expectedDraftUpdatedAt, model.DraftUpdatedAt);
        Assert.Equal(expectedFee, model.Fee);
        Assert.Equal(expectedIsResolvedByRdr, model.IsResolvedByRdr);
        Assert.Equal(expectedNetwork, model.Network);
        Assert.Equal(expectedNetworkReasonCode, model.NetworkReasonCode);
        Assert.Equal(expectedReason, model.Reason);
        Assert.Equal(expectedReasonTitle, model.ReasonTitle);
        Assert.Equal(expectedRemarks, model.Remarks);
        Assert.Equal(expectedTermsAcceptedAt, model.TermsAcceptedAt);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Disputes::GetDispute
        {
            AcceptedPolicies =
            [
                new()
                {
                    BrandID = "brand_id",
                    TermsOfService = "terms_of_service",
                    PrivacyPolicy = "privacy_policy",
                    RefundPolicy = "refund_policy",
                },
            ],
            Amount = "amount",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = "currency",
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            DisputeID = "dispute_id",
            DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
            DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
            PaymentID = "payment_id",
            PaymentProvider = Disputes::PaymentProvider.Stripe,
            RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DraftUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Fee = new() { Amount = 0, Currency = Currency.Aed },
            IsResolvedByRdr = true,
            Network = "network",
            NetworkReasonCode = "network_reason_code",
            Reason = "reason",
            ReasonTitle = "reason_title",
            Remarks = "remarks",
            TermsAcceptedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Disputes::GetDispute>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Disputes::GetDispute
        {
            AcceptedPolicies =
            [
                new()
                {
                    BrandID = "brand_id",
                    TermsOfService = "terms_of_service",
                    PrivacyPolicy = "privacy_policy",
                    RefundPolicy = "refund_policy",
                },
            ],
            Amount = "amount",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = "currency",
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            DisputeID = "dispute_id",
            DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
            DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
            PaymentID = "payment_id",
            PaymentProvider = Disputes::PaymentProvider.Stripe,
            RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DraftUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Fee = new() { Amount = 0, Currency = Currency.Aed },
            IsResolvedByRdr = true,
            Network = "network",
            NetworkReasonCode = "network_reason_code",
            Reason = "reason",
            ReasonTitle = "reason_title",
            Remarks = "remarks",
            TermsAcceptedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Disputes::GetDispute>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<Payments::AcceptedPolicy> expectedAcceptedPolicies =
        [
            new()
            {
                BrandID = "brand_id",
                TermsOfService = "terms_of_service",
                PrivacyPolicy = "privacy_policy",
                RefundPolicy = "refund_policy",
            },
        ];
        string expectedAmount = "amount";
        string expectedBrandID = "brand_id";
        string expectedBusinessID = "business_id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedCurrency = "currency";
        Payments::CustomerLimitedDetails expectedCustomer = new()
        {
            CustomerID = "customer_id",
            Email = "email",
            Name = "name",
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PhoneNumber = "phone_number",
        };
        string expectedDisputeID = "dispute_id";
        ApiEnum<string, Disputes::DisputeDisputeStage> expectedDisputeStage =
            Disputes::DisputeDisputeStage.PreDispute;
        ApiEnum<string, Disputes::DisputeDisputeStatus> expectedDisputeStatus =
            Disputes::DisputeDisputeStatus.DisputeOpened;
        string expectedPaymentID = "payment_id";
        ApiEnum<string, Disputes::PaymentProvider> expectedPaymentProvider =
            Disputes::PaymentProvider.Stripe;
        DateTimeOffset expectedRespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        DateTimeOffset expectedDraftUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        FeeAmount expectedFee = new() { Amount = 0, Currency = Currency.Aed };
        bool expectedIsResolvedByRdr = true;
        string expectedNetwork = "network";
        string expectedNetworkReasonCode = "network_reason_code";
        string expectedReason = "reason";
        string expectedReasonTitle = "reason_title";
        string expectedRemarks = "remarks";
        DateTimeOffset expectedTermsAcceptedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");

        Assert.Equal(expectedAcceptedPolicies.Count, deserialized.AcceptedPolicies.Count);
        for (int i = 0; i < expectedAcceptedPolicies.Count; i++)
        {
            Assert.Equal(expectedAcceptedPolicies[i], deserialized.AcceptedPolicies[i]);
        }
        Assert.Equal(expectedAmount, deserialized.Amount);
        Assert.Equal(expectedBrandID, deserialized.BrandID);
        Assert.Equal(expectedBusinessID, deserialized.BusinessID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedCurrency, deserialized.Currency);
        Assert.Equal(expectedCustomer, deserialized.Customer);
        Assert.Equal(expectedDisputeID, deserialized.DisputeID);
        Assert.Equal(expectedDisputeStage, deserialized.DisputeStage);
        Assert.Equal(expectedDisputeStatus, deserialized.DisputeStatus);
        Assert.Equal(expectedPaymentID, deserialized.PaymentID);
        Assert.Equal(expectedPaymentProvider, deserialized.PaymentProvider);
        Assert.Equal(expectedRespondBy, deserialized.RespondBy);
        Assert.Equal(expectedDraftUpdatedAt, deserialized.DraftUpdatedAt);
        Assert.Equal(expectedFee, deserialized.Fee);
        Assert.Equal(expectedIsResolvedByRdr, deserialized.IsResolvedByRdr);
        Assert.Equal(expectedNetwork, deserialized.Network);
        Assert.Equal(expectedNetworkReasonCode, deserialized.NetworkReasonCode);
        Assert.Equal(expectedReason, deserialized.Reason);
        Assert.Equal(expectedReasonTitle, deserialized.ReasonTitle);
        Assert.Equal(expectedRemarks, deserialized.Remarks);
        Assert.Equal(expectedTermsAcceptedAt, deserialized.TermsAcceptedAt);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Disputes::GetDispute
        {
            AcceptedPolicies =
            [
                new()
                {
                    BrandID = "brand_id",
                    TermsOfService = "terms_of_service",
                    PrivacyPolicy = "privacy_policy",
                    RefundPolicy = "refund_policy",
                },
            ],
            Amount = "amount",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = "currency",
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            DisputeID = "dispute_id",
            DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
            DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
            PaymentID = "payment_id",
            PaymentProvider = Disputes::PaymentProvider.Stripe,
            RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DraftUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Fee = new() { Amount = 0, Currency = Currency.Aed },
            IsResolvedByRdr = true,
            Network = "network",
            NetworkReasonCode = "network_reason_code",
            Reason = "reason",
            ReasonTitle = "reason_title",
            Remarks = "remarks",
            TermsAcceptedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Disputes::GetDispute
        {
            AcceptedPolicies =
            [
                new()
                {
                    BrandID = "brand_id",
                    TermsOfService = "terms_of_service",
                    PrivacyPolicy = "privacy_policy",
                    RefundPolicy = "refund_policy",
                },
            ],
            Amount = "amount",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = "currency",
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            DisputeID = "dispute_id",
            DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
            DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
            PaymentID = "payment_id",
            PaymentProvider = Disputes::PaymentProvider.Stripe,
            RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        Assert.Null(model.DraftUpdatedAt);
        Assert.False(model.RawData.ContainsKey("draft_updated_at"));
        Assert.Null(model.Fee);
        Assert.False(model.RawData.ContainsKey("fee"));
        Assert.Null(model.IsResolvedByRdr);
        Assert.False(model.RawData.ContainsKey("is_resolved_by_rdr"));
        Assert.Null(model.Network);
        Assert.False(model.RawData.ContainsKey("network"));
        Assert.Null(model.NetworkReasonCode);
        Assert.False(model.RawData.ContainsKey("network_reason_code"));
        Assert.Null(model.Reason);
        Assert.False(model.RawData.ContainsKey("reason"));
        Assert.Null(model.ReasonTitle);
        Assert.False(model.RawData.ContainsKey("reason_title"));
        Assert.Null(model.Remarks);
        Assert.False(model.RawData.ContainsKey("remarks"));
        Assert.Null(model.TermsAcceptedAt);
        Assert.False(model.RawData.ContainsKey("terms_accepted_at"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Disputes::GetDispute
        {
            AcceptedPolicies =
            [
                new()
                {
                    BrandID = "brand_id",
                    TermsOfService = "terms_of_service",
                    PrivacyPolicy = "privacy_policy",
                    RefundPolicy = "refund_policy",
                },
            ],
            Amount = "amount",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = "currency",
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            DisputeID = "dispute_id",
            DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
            DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
            PaymentID = "payment_id",
            PaymentProvider = Disputes::PaymentProvider.Stripe,
            RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Disputes::GetDispute
        {
            AcceptedPolicies =
            [
                new()
                {
                    BrandID = "brand_id",
                    TermsOfService = "terms_of_service",
                    PrivacyPolicy = "privacy_policy",
                    RefundPolicy = "refund_policy",
                },
            ],
            Amount = "amount",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = "currency",
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            DisputeID = "dispute_id",
            DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
            DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
            PaymentID = "payment_id",
            PaymentProvider = Disputes::PaymentProvider.Stripe,
            RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),

            DraftUpdatedAt = null,
            Fee = null,
            IsResolvedByRdr = null,
            Network = null,
            NetworkReasonCode = null,
            Reason = null,
            ReasonTitle = null,
            Remarks = null,
            TermsAcceptedAt = null,
        };

        Assert.Null(model.DraftUpdatedAt);
        Assert.True(model.RawData.ContainsKey("draft_updated_at"));
        Assert.Null(model.Fee);
        Assert.True(model.RawData.ContainsKey("fee"));
        Assert.Null(model.IsResolvedByRdr);
        Assert.True(model.RawData.ContainsKey("is_resolved_by_rdr"));
        Assert.Null(model.Network);
        Assert.True(model.RawData.ContainsKey("network"));
        Assert.Null(model.NetworkReasonCode);
        Assert.True(model.RawData.ContainsKey("network_reason_code"));
        Assert.Null(model.Reason);
        Assert.True(model.RawData.ContainsKey("reason"));
        Assert.Null(model.ReasonTitle);
        Assert.True(model.RawData.ContainsKey("reason_title"));
        Assert.Null(model.Remarks);
        Assert.True(model.RawData.ContainsKey("remarks"));
        Assert.Null(model.TermsAcceptedAt);
        Assert.True(model.RawData.ContainsKey("terms_accepted_at"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Disputes::GetDispute
        {
            AcceptedPolicies =
            [
                new()
                {
                    BrandID = "brand_id",
                    TermsOfService = "terms_of_service",
                    PrivacyPolicy = "privacy_policy",
                    RefundPolicy = "refund_policy",
                },
            ],
            Amount = "amount",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = "currency",
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            DisputeID = "dispute_id",
            DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
            DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
            PaymentID = "payment_id",
            PaymentProvider = Disputes::PaymentProvider.Stripe,
            RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),

            DraftUpdatedAt = null,
            Fee = null,
            IsResolvedByRdr = null,
            Network = null,
            NetworkReasonCode = null,
            Reason = null,
            ReasonTitle = null,
            Remarks = null,
            TermsAcceptedAt = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Disputes::GetDispute
        {
            AcceptedPolicies =
            [
                new()
                {
                    BrandID = "brand_id",
                    TermsOfService = "terms_of_service",
                    PrivacyPolicy = "privacy_policy",
                    RefundPolicy = "refund_policy",
                },
            ],
            Amount = "amount",
            BrandID = "brand_id",
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Currency = "currency",
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            DisputeID = "dispute_id",
            DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
            DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
            PaymentID = "payment_id",
            PaymentProvider = Disputes::PaymentProvider.Stripe,
            RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DraftUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Fee = new() { Amount = 0, Currency = Currency.Aed },
            IsResolvedByRdr = true,
            Network = "network",
            NetworkReasonCode = "network_reason_code",
            Reason = "reason",
            ReasonTitle = "reason_title",
            Remarks = "remarks",
            TermsAcceptedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        Disputes::GetDispute copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class PaymentProviderTest : TestBase
{
    [Theory]
    [InlineData(Disputes::PaymentProvider.Stripe)]
    [InlineData(Disputes::PaymentProvider.Adyen)]
    [InlineData(Disputes::PaymentProvider.Dodo)]
    public void Validation_Works(Disputes::PaymentProvider rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Disputes::PaymentProvider> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Disputes::PaymentProvider>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<DodoPaymentsInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Disputes::PaymentProvider.Stripe)]
    [InlineData(Disputes::PaymentProvider.Adyen)]
    [InlineData(Disputes::PaymentProvider.Dodo)]
    public void SerializationRoundtrip_Works(Disputes::PaymentProvider rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Disputes::PaymentProvider> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Disputes::PaymentProvider>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Disputes::PaymentProvider>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Disputes::PaymentProvider>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
