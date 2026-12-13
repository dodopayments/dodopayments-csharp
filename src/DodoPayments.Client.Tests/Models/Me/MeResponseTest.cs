using System;
using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.Me;

namespace DodoPayments.Client.Tests.Models.Me;

public class MeResponseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new MeResponse
        {
            BusinessID = "business_id",
            Credential = new()
            {
                AllowedCidrs = ["string"],
                Scopes = ["string"],
                Type = CredentialKind.ApiKey,
                ID = "id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Name = "name",
                NeverExpires = true,
            },
            LiveMode = true,
            BusinessName = "business_name",
        };

        string expectedBusinessID = "business_id";
        MeCredential expectedCredential = new()
        {
            AllowedCidrs = ["string"],
            Scopes = ["string"],
            Type = CredentialKind.ApiKey,
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Name = "name",
            NeverExpires = true,
        };
        bool expectedLiveMode = true;
        string expectedBusinessName = "business_name";

        Assert.Equal(expectedBusinessID, model.BusinessID);
        Assert.Equal(expectedCredential, model.Credential);
        Assert.Equal(expectedLiveMode, model.LiveMode);
        Assert.Equal(expectedBusinessName, model.BusinessName);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new MeResponse
        {
            BusinessID = "business_id",
            Credential = new()
            {
                AllowedCidrs = ["string"],
                Scopes = ["string"],
                Type = CredentialKind.ApiKey,
                ID = "id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Name = "name",
                NeverExpires = true,
            },
            LiveMode = true,
            BusinessName = "business_name",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MeResponse>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new MeResponse
        {
            BusinessID = "business_id",
            Credential = new()
            {
                AllowedCidrs = ["string"],
                Scopes = ["string"],
                Type = CredentialKind.ApiKey,
                ID = "id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Name = "name",
                NeverExpires = true,
            },
            LiveMode = true,
            BusinessName = "business_name",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MeResponse>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedBusinessID = "business_id";
        MeCredential expectedCredential = new()
        {
            AllowedCidrs = ["string"],
            Scopes = ["string"],
            Type = CredentialKind.ApiKey,
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Name = "name",
            NeverExpires = true,
        };
        bool expectedLiveMode = true;
        string expectedBusinessName = "business_name";

        Assert.Equal(expectedBusinessID, deserialized.BusinessID);
        Assert.Equal(expectedCredential, deserialized.Credential);
        Assert.Equal(expectedLiveMode, deserialized.LiveMode);
        Assert.Equal(expectedBusinessName, deserialized.BusinessName);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new MeResponse
        {
            BusinessID = "business_id",
            Credential = new()
            {
                AllowedCidrs = ["string"],
                Scopes = ["string"],
                Type = CredentialKind.ApiKey,
                ID = "id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Name = "name",
                NeverExpires = true,
            },
            LiveMode = true,
            BusinessName = "business_name",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new MeResponse
        {
            BusinessID = "business_id",
            Credential = new()
            {
                AllowedCidrs = ["string"],
                Scopes = ["string"],
                Type = CredentialKind.ApiKey,
                ID = "id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Name = "name",
                NeverExpires = true,
            },
            LiveMode = true,
        };

        Assert.Null(model.BusinessName);
        Assert.False(model.RawData.ContainsKey("business_name"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new MeResponse
        {
            BusinessID = "business_id",
            Credential = new()
            {
                AllowedCidrs = ["string"],
                Scopes = ["string"],
                Type = CredentialKind.ApiKey,
                ID = "id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Name = "name",
                NeverExpires = true,
            },
            LiveMode = true,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new MeResponse
        {
            BusinessID = "business_id",
            Credential = new()
            {
                AllowedCidrs = ["string"],
                Scopes = ["string"],
                Type = CredentialKind.ApiKey,
                ID = "id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Name = "name",
                NeverExpires = true,
            },
            LiveMode = true,

            BusinessName = null,
        };

        Assert.Null(model.BusinessName);
        Assert.True(model.RawData.ContainsKey("business_name"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new MeResponse
        {
            BusinessID = "business_id",
            Credential = new()
            {
                AllowedCidrs = ["string"],
                Scopes = ["string"],
                Type = CredentialKind.ApiKey,
                ID = "id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Name = "name",
                NeverExpires = true,
            },
            LiveMode = true,

            BusinessName = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new MeResponse
        {
            BusinessID = "business_id",
            Credential = new()
            {
                AllowedCidrs = ["string"],
                Scopes = ["string"],
                Type = CredentialKind.ApiKey,
                ID = "id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Name = "name",
                NeverExpires = true,
            },
            LiveMode = true,
            BusinessName = "business_name",
        };

        MeResponse copied = new(model);

        Assert.Equal(model, copied);
    }
}
