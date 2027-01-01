using System;
using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.Entitlements.Grants;

namespace DodoPayments.Client.Tests.Models.Entitlements.Grants;

public class GrantUpdateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new GrantUpdateParams
        {
            ID = "ent_jt7jcvI79Xh8eehqgWdcm",
            GrantID = "entg_w0ZCJZgNXuNDdMVzvja6p",
            LicenseKey = new() { ExternalLicenseID = "external_license_id" },
            SubscriptionID = "subscription_id",
        };

        string expectedID = "ent_jt7jcvI79Xh8eehqgWdcm";
        string expectedGrantID = "entg_w0ZCJZgNXuNDdMVzvja6p";
        LicenseKey expectedLicenseKey = new() { ExternalLicenseID = "external_license_id" };
        string expectedSubscriptionID = "subscription_id";

        Assert.Equal(expectedID, parameters.ID);
        Assert.Equal(expectedGrantID, parameters.GrantID);
        Assert.Equal(expectedLicenseKey, parameters.LicenseKey);
        Assert.Equal(expectedSubscriptionID, parameters.SubscriptionID);
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new GrantUpdateParams
        {
            ID = "ent_jt7jcvI79Xh8eehqgWdcm",
            GrantID = "entg_w0ZCJZgNXuNDdMVzvja6p",
        };

        Assert.Null(parameters.LicenseKey);
        Assert.False(parameters.RawBodyData.ContainsKey("license_key"));
        Assert.Null(parameters.SubscriptionID);
        Assert.False(parameters.RawBodyData.ContainsKey("subscription_id"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new GrantUpdateParams
        {
            ID = "ent_jt7jcvI79Xh8eehqgWdcm",
            GrantID = "entg_w0ZCJZgNXuNDdMVzvja6p",

            LicenseKey = null,
            SubscriptionID = null,
        };

        Assert.Null(parameters.LicenseKey);
        Assert.True(parameters.RawBodyData.ContainsKey("license_key"));
        Assert.Null(parameters.SubscriptionID);
        Assert.True(parameters.RawBodyData.ContainsKey("subscription_id"));
    }

    [Fact]
    public void Url_Works()
    {
        GrantUpdateParams parameters = new()
        {
            ID = "ent_jt7jcvI79Xh8eehqgWdcm",
            GrantID = "entg_w0ZCJZgNXuNDdMVzvja6p",
        };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://live.dodopayments.com/entitlements/ent_jt7jcvI79Xh8eehqgWdcm/grants/entg_w0ZCJZgNXuNDdMVzvja6p"
                ),
                url
            )
        );
    }

    [Fact]
    public void Url_EscapesPathParams()
    {
        GrantUpdateParams parameters = new() { ID = "../a b?c", GrantID = "../a b?c" };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://live.dodopayments.com/entitlements/..%2Fa%20b%3Fc/grants/..%2Fa%20b%3Fc"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new GrantUpdateParams
        {
            ID = "ent_jt7jcvI79Xh8eehqgWdcm",
            GrantID = "entg_w0ZCJZgNXuNDdMVzvja6p",
            LicenseKey = new() { ExternalLicenseID = "external_license_id" },
            SubscriptionID = "subscription_id",
        };

        GrantUpdateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class LicenseKeyTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new LicenseKey { ExternalLicenseID = "external_license_id" };

        string expectedExternalLicenseID = "external_license_id";

        Assert.Equal(expectedExternalLicenseID, model.ExternalLicenseID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new LicenseKey { ExternalLicenseID = "external_license_id" };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<LicenseKey>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new LicenseKey { ExternalLicenseID = "external_license_id" };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<LicenseKey>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedExternalLicenseID = "external_license_id";

        Assert.Equal(expectedExternalLicenseID, deserialized.ExternalLicenseID);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new LicenseKey { ExternalLicenseID = "external_license_id" };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new LicenseKey { };

        Assert.Null(model.ExternalLicenseID);
        Assert.False(model.RawData.ContainsKey("external_license_id"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new LicenseKey { };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new LicenseKey { ExternalLicenseID = null };

        Assert.Null(model.ExternalLicenseID);
        Assert.True(model.RawData.ContainsKey("external_license_id"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new LicenseKey { ExternalLicenseID = null };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new LicenseKey { ExternalLicenseID = "external_license_id" };

        LicenseKey copied = new(model);

        Assert.Equal(model, copied);
    }
}
