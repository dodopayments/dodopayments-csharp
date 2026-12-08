using System;
using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.Brands.Policies;

namespace DodoPayments.Client.Tests.Models.Brands.Policies;

public class BrandPoliciesTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BrandPolicies
        {
            BrandID = "brand_id",
            Policies = new()
            {
                TermsOfService = "terms_of_service",
                PrivacyPolicy = "privacy_policy",
                RefundPolicy = "refund_policy",
            },
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string expectedBrandID = "brand_id";
        BrandPoliciesPolicies expectedPolicies = new()
        {
            TermsOfService = "terms_of_service",
            PrivacyPolicy = "privacy_policy",
            RefundPolicy = "refund_policy",
        };
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");

        Assert.Equal(expectedBrandID, model.BrandID);
        Assert.Equal(expectedPolicies, model.Policies);
        Assert.Equal(expectedUpdatedAt, model.UpdatedAt);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BrandPolicies
        {
            BrandID = "brand_id",
            Policies = new()
            {
                TermsOfService = "terms_of_service",
                PrivacyPolicy = "privacy_policy",
                RefundPolicy = "refund_policy",
            },
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BrandPolicies>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BrandPolicies
        {
            BrandID = "brand_id",
            Policies = new()
            {
                TermsOfService = "terms_of_service",
                PrivacyPolicy = "privacy_policy",
                RefundPolicy = "refund_policy",
            },
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BrandPolicies>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedBrandID = "brand_id";
        BrandPoliciesPolicies expectedPolicies = new()
        {
            TermsOfService = "terms_of_service",
            PrivacyPolicy = "privacy_policy",
            RefundPolicy = "refund_policy",
        };
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");

        Assert.Equal(expectedBrandID, deserialized.BrandID);
        Assert.Equal(expectedPolicies, deserialized.Policies);
        Assert.Equal(expectedUpdatedAt, deserialized.UpdatedAt);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BrandPolicies
        {
            BrandID = "brand_id",
            Policies = new()
            {
                TermsOfService = "terms_of_service",
                PrivacyPolicy = "privacy_policy",
                RefundPolicy = "refund_policy",
            },
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BrandPolicies
        {
            BrandID = "brand_id",
            Policies = new()
            {
                TermsOfService = "terms_of_service",
                PrivacyPolicy = "privacy_policy",
                RefundPolicy = "refund_policy",
            },
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        BrandPolicies copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class BrandPoliciesPoliciesTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BrandPoliciesPolicies
        {
            TermsOfService = "terms_of_service",
            PrivacyPolicy = "privacy_policy",
            RefundPolicy = "refund_policy",
        };

        string expectedTermsOfService = "terms_of_service";
        string expectedPrivacyPolicy = "privacy_policy";
        string expectedRefundPolicy = "refund_policy";

        Assert.Equal(expectedTermsOfService, model.TermsOfService);
        Assert.Equal(expectedPrivacyPolicy, model.PrivacyPolicy);
        Assert.Equal(expectedRefundPolicy, model.RefundPolicy);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BrandPoliciesPolicies
        {
            TermsOfService = "terms_of_service",
            PrivacyPolicy = "privacy_policy",
            RefundPolicy = "refund_policy",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BrandPoliciesPolicies>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BrandPoliciesPolicies
        {
            TermsOfService = "terms_of_service",
            PrivacyPolicy = "privacy_policy",
            RefundPolicy = "refund_policy",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BrandPoliciesPolicies>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedTermsOfService = "terms_of_service";
        string expectedPrivacyPolicy = "privacy_policy";
        string expectedRefundPolicy = "refund_policy";

        Assert.Equal(expectedTermsOfService, deserialized.TermsOfService);
        Assert.Equal(expectedPrivacyPolicy, deserialized.PrivacyPolicy);
        Assert.Equal(expectedRefundPolicy, deserialized.RefundPolicy);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BrandPoliciesPolicies
        {
            TermsOfService = "terms_of_service",
            PrivacyPolicy = "privacy_policy",
            RefundPolicy = "refund_policy",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new BrandPoliciesPolicies { TermsOfService = "terms_of_service" };

        Assert.Null(model.PrivacyPolicy);
        Assert.False(model.RawData.ContainsKey("privacy_policy"));
        Assert.Null(model.RefundPolicy);
        Assert.False(model.RawData.ContainsKey("refund_policy"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new BrandPoliciesPolicies { TermsOfService = "terms_of_service" };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new BrandPoliciesPolicies
        {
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
        var model = new BrandPoliciesPolicies
        {
            TermsOfService = "terms_of_service",

            PrivacyPolicy = null,
            RefundPolicy = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BrandPoliciesPolicies
        {
            TermsOfService = "terms_of_service",
            PrivacyPolicy = "privacy_policy",
            RefundPolicy = "refund_policy",
        };

        BrandPoliciesPolicies copied = new(model);

        Assert.Equal(model, copied);
    }
}
