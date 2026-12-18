using System;
using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.Entitlements.Grants;
using DodoPayments.Client.Models.LicenseKeys;

namespace DodoPayments.Client.Tests.Models.Entitlements.Grants;

public class LicenseKeyGrantTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new LicenseKeyGrant
        {
            ID = "id",
            ActivationsUsed = 0,
            Key = "key",
            Status = LicenseKeyStatus.Active,
            ActivationsLimit = 0,
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExternalLicenseID = "external_license_id",
        };

        string expectedID = "id";
        int expectedActivationsUsed = 0;
        string expectedKey = "key";
        ApiEnum<string, LicenseKeyStatus> expectedStatus = LicenseKeyStatus.Active;
        int expectedActivationsLimit = 0;
        DateTimeOffset expectedExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedExternalLicenseID = "external_license_id";

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedActivationsUsed, model.ActivationsUsed);
        Assert.Equal(expectedKey, model.Key);
        Assert.Equal(expectedStatus, model.Status);
        Assert.Equal(expectedActivationsLimit, model.ActivationsLimit);
        Assert.Equal(expectedExpiresAt, model.ExpiresAt);
        Assert.Equal(expectedExternalLicenseID, model.ExternalLicenseID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new LicenseKeyGrant
        {
            ID = "id",
            ActivationsUsed = 0,
            Key = "key",
            Status = LicenseKeyStatus.Active,
            ActivationsLimit = 0,
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExternalLicenseID = "external_license_id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<LicenseKeyGrant>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new LicenseKeyGrant
        {
            ID = "id",
            ActivationsUsed = 0,
            Key = "key",
            Status = LicenseKeyStatus.Active,
            ActivationsLimit = 0,
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExternalLicenseID = "external_license_id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<LicenseKeyGrant>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        int expectedActivationsUsed = 0;
        string expectedKey = "key";
        ApiEnum<string, LicenseKeyStatus> expectedStatus = LicenseKeyStatus.Active;
        int expectedActivationsLimit = 0;
        DateTimeOffset expectedExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedExternalLicenseID = "external_license_id";

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedActivationsUsed, deserialized.ActivationsUsed);
        Assert.Equal(expectedKey, deserialized.Key);
        Assert.Equal(expectedStatus, deserialized.Status);
        Assert.Equal(expectedActivationsLimit, deserialized.ActivationsLimit);
        Assert.Equal(expectedExpiresAt, deserialized.ExpiresAt);
        Assert.Equal(expectedExternalLicenseID, deserialized.ExternalLicenseID);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new LicenseKeyGrant
        {
            ID = "id",
            ActivationsUsed = 0,
            Key = "key",
            Status = LicenseKeyStatus.Active,
            ActivationsLimit = 0,
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExternalLicenseID = "external_license_id",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new LicenseKeyGrant
        {
            ID = "id",
            ActivationsUsed = 0,
            Key = "key",
            Status = LicenseKeyStatus.Active,
        };

        Assert.Null(model.ActivationsLimit);
        Assert.False(model.RawData.ContainsKey("activations_limit"));
        Assert.Null(model.ExpiresAt);
        Assert.False(model.RawData.ContainsKey("expires_at"));
        Assert.Null(model.ExternalLicenseID);
        Assert.False(model.RawData.ContainsKey("external_license_id"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new LicenseKeyGrant
        {
            ID = "id",
            ActivationsUsed = 0,
            Key = "key",
            Status = LicenseKeyStatus.Active,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new LicenseKeyGrant
        {
            ID = "id",
            ActivationsUsed = 0,
            Key = "key",
            Status = LicenseKeyStatus.Active,

            ActivationsLimit = null,
            ExpiresAt = null,
            ExternalLicenseID = null,
        };

        Assert.Null(model.ActivationsLimit);
        Assert.True(model.RawData.ContainsKey("activations_limit"));
        Assert.Null(model.ExpiresAt);
        Assert.True(model.RawData.ContainsKey("expires_at"));
        Assert.Null(model.ExternalLicenseID);
        Assert.True(model.RawData.ContainsKey("external_license_id"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new LicenseKeyGrant
        {
            ID = "id",
            ActivationsUsed = 0,
            Key = "key",
            Status = LicenseKeyStatus.Active,

            ActivationsLimit = null,
            ExpiresAt = null,
            ExternalLicenseID = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new LicenseKeyGrant
        {
            ID = "id",
            ActivationsUsed = 0,
            Key = "key",
            Status = LicenseKeyStatus.Active,
            ActivationsLimit = 0,
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExternalLicenseID = "external_license_id",
        };

        LicenseKeyGrant copied = new(model);

        Assert.Equal(model, copied);
    }
}
