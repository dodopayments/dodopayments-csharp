using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;
using DodoPayments.Client.Models.Me;

namespace DodoPayments.Client.Tests.Models.Me;

public class CredentialKindTest : TestBase
{
    [Theory]
    [InlineData(CredentialKind.ApiKey)]
    [InlineData(CredentialKind.OAuth)]
    [InlineData(CredentialKind.Workload)]
    public void Validation_Works(CredentialKind rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CredentialKind> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, CredentialKind>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<DodoPaymentsInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(CredentialKind.ApiKey)]
    [InlineData(CredentialKind.OAuth)]
    [InlineData(CredentialKind.Workload)]
    public void SerializationRoundtrip_Works(CredentialKind rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CredentialKind> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, CredentialKind>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, CredentialKind>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, CredentialKind>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
