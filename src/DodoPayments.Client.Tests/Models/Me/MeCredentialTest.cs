using System;
using System.Collections.Generic;
using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.Me;

namespace DodoPayments.Client.Tests.Models.Me;

public class MeCredentialTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new MeCredential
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

        List<string> expectedAllowedCidrs = ["string"];
        List<string> expectedScopes = ["string"];
        ApiEnum<string, CredentialKind> expectedType = CredentialKind.ApiKey;
        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        DateTimeOffset expectedExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedName = "name";
        bool expectedNeverExpires = true;

        Assert.Equal(expectedAllowedCidrs.Count, model.AllowedCidrs.Count);
        for (int i = 0; i < expectedAllowedCidrs.Count; i++)
        {
            Assert.Equal(expectedAllowedCidrs[i], model.AllowedCidrs[i]);
        }
        Assert.Equal(expectedScopes.Count, model.Scopes.Count);
        for (int i = 0; i < expectedScopes.Count; i++)
        {
            Assert.Equal(expectedScopes[i], model.Scopes[i]);
        }
        Assert.Equal(expectedType, model.Type);
        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedExpiresAt, model.ExpiresAt);
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedNeverExpires, model.NeverExpires);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new MeCredential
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

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MeCredential>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new MeCredential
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

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MeCredential>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<string> expectedAllowedCidrs = ["string"];
        List<string> expectedScopes = ["string"];
        ApiEnum<string, CredentialKind> expectedType = CredentialKind.ApiKey;
        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        DateTimeOffset expectedExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedName = "name";
        bool expectedNeverExpires = true;

        Assert.Equal(expectedAllowedCidrs.Count, deserialized.AllowedCidrs.Count);
        for (int i = 0; i < expectedAllowedCidrs.Count; i++)
        {
            Assert.Equal(expectedAllowedCidrs[i], deserialized.AllowedCidrs[i]);
        }
        Assert.Equal(expectedScopes.Count, deserialized.Scopes.Count);
        for (int i = 0; i < expectedScopes.Count; i++)
        {
            Assert.Equal(expectedScopes[i], deserialized.Scopes[i]);
        }
        Assert.Equal(expectedType, deserialized.Type);
        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedExpiresAt, deserialized.ExpiresAt);
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedNeverExpires, deserialized.NeverExpires);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new MeCredential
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

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new MeCredential
        {
            AllowedCidrs = ["string"],
            Scopes = ["string"],
            Type = CredentialKind.ApiKey,
        };

        Assert.Null(model.ID);
        Assert.False(model.RawData.ContainsKey("id"));
        Assert.Null(model.CreatedAt);
        Assert.False(model.RawData.ContainsKey("created_at"));
        Assert.Null(model.ExpiresAt);
        Assert.False(model.RawData.ContainsKey("expires_at"));
        Assert.Null(model.Name);
        Assert.False(model.RawData.ContainsKey("name"));
        Assert.Null(model.NeverExpires);
        Assert.False(model.RawData.ContainsKey("never_expires"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new MeCredential
        {
            AllowedCidrs = ["string"],
            Scopes = ["string"],
            Type = CredentialKind.ApiKey,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new MeCredential
        {
            AllowedCidrs = ["string"],
            Scopes = ["string"],
            Type = CredentialKind.ApiKey,

            ID = null,
            CreatedAt = null,
            ExpiresAt = null,
            Name = null,
            NeverExpires = null,
        };

        Assert.Null(model.ID);
        Assert.True(model.RawData.ContainsKey("id"));
        Assert.Null(model.CreatedAt);
        Assert.True(model.RawData.ContainsKey("created_at"));
        Assert.Null(model.ExpiresAt);
        Assert.True(model.RawData.ContainsKey("expires_at"));
        Assert.Null(model.Name);
        Assert.True(model.RawData.ContainsKey("name"));
        Assert.Null(model.NeverExpires);
        Assert.True(model.RawData.ContainsKey("never_expires"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new MeCredential
        {
            AllowedCidrs = ["string"],
            Scopes = ["string"],
            Type = CredentialKind.ApiKey,

            ID = null,
            CreatedAt = null,
            ExpiresAt = null,
            Name = null,
            NeverExpires = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new MeCredential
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

        MeCredential copied = new(model);

        Assert.Equal(model, copied);
    }
}
