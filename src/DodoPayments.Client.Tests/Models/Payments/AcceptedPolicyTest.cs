using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.Payments;

namespace DodoPayments.Client.Tests.Models.Payments;

public class AcceptedPolicyTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new AcceptedPolicy
        {
            BrandID = "brand_id",
            TermsOfService = "terms_of_service",
            PrivacyPolicy = "privacy_policy",
            RefundPolicy = "refund_policy",
        };

        string expectedBrandID = "brand_id";
        string expectedTermsOfService = "terms_of_service";
        string expectedPrivacyPolicy = "privacy_policy";
        string expectedRefundPolicy = "refund_policy";

        Assert.Equal(expectedBrandID, model.BrandID);
        Assert.Equal(expectedTermsOfService, model.TermsOfService);
        Assert.Equal(expectedPrivacyPolicy, model.PrivacyPolicy);
        Assert.Equal(expectedRefundPolicy, model.RefundPolicy);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new AcceptedPolicy
        {
            BrandID = "brand_id",
            TermsOfService = "terms_of_service",
            PrivacyPolicy = "privacy_policy",
            RefundPolicy = "refund_policy",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<AcceptedPolicy>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new AcceptedPolicy
        {
            BrandID = "brand_id",
            TermsOfService = "terms_of_service",
            PrivacyPolicy = "privacy_policy",
            RefundPolicy = "refund_policy",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<AcceptedPolicy>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedBrandID = "brand_id";
        string expectedTermsOfService = "terms_of_service";
        string expectedPrivacyPolicy = "privacy_policy";
        string expectedRefundPolicy = "refund_policy";

        Assert.Equal(expectedBrandID, deserialized.BrandID);
        Assert.Equal(expectedTermsOfService, deserialized.TermsOfService);
        Assert.Equal(expectedPrivacyPolicy, deserialized.PrivacyPolicy);
        Assert.Equal(expectedRefundPolicy, deserialized.RefundPolicy);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new AcceptedPolicy
        {
            BrandID = "brand_id",
            TermsOfService = "terms_of_service",
            PrivacyPolicy = "privacy_policy",
            RefundPolicy = "refund_policy",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new AcceptedPolicy
        {
            BrandID = "brand_id",
            TermsOfService = "terms_of_service",
        };

        Assert.Null(model.PrivacyPolicy);
        Assert.False(model.RawData.ContainsKey("privacy_policy"));
        Assert.Null(model.RefundPolicy);
        Assert.False(model.RawData.ContainsKey("refund_policy"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new AcceptedPolicy
        {
            BrandID = "brand_id",
            TermsOfService = "terms_of_service",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new AcceptedPolicy
        {
            BrandID = "brand_id",
            TermsOfService = "terms_of_service",

            PrivacyPolicy = null,
            RefundPolicy = null,
        };

        Assert.Null(model.PrivacyPolicy);
        Assert.True(model.RawData.ContainsKey("privacy_policy"));
        Assert.Null(model.RefundPolicy);
        Assert.True(model.RawData.ContainsKey("refund_policy"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new AcceptedPolicy
        {
            BrandID = "brand_id",
            TermsOfService = "terms_of_service",

            PrivacyPolicy = null,
            RefundPolicy = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new AcceptedPolicy
        {
            BrandID = "brand_id",
            TermsOfService = "terms_of_service",
            PrivacyPolicy = "privacy_policy",
            RefundPolicy = "refund_policy",
        };

        AcceptedPolicy copied = new(model);

        Assert.Equal(model, copied);
    }
}
