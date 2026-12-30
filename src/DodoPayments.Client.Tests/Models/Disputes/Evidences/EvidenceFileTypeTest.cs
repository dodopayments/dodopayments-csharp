using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;
using DodoPayments.Client.Models.Disputes.Evidences;

namespace DodoPayments.Client.Tests.Models.Disputes.Evidences;

public class EvidenceFileTypeTest : TestBase
{
    [Theory]
    [InlineData(EvidenceFileType.Receipt)]
    [InlineData(EvidenceFileType.CustomerCommunication)]
    [InlineData(EvidenceFileType.ShippingDocumentation)]
    [InlineData(EvidenceFileType.ServiceDocumentation)]
    [InlineData(EvidenceFileType.RefundPolicy)]
    [InlineData(EvidenceFileType.CancellationPolicy)]
    [InlineData(EvidenceFileType.TermsOfService)]
    [InlineData(EvidenceFileType.AccessActivityLog)]
    [InlineData(EvidenceFileType.Other)]
    public void Validation_Works(EvidenceFileType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, EvidenceFileType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, EvidenceFileType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<DodoPaymentsInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(EvidenceFileType.Receipt)]
    [InlineData(EvidenceFileType.CustomerCommunication)]
    [InlineData(EvidenceFileType.ShippingDocumentation)]
    [InlineData(EvidenceFileType.ServiceDocumentation)]
    [InlineData(EvidenceFileType.RefundPolicy)]
    [InlineData(EvidenceFileType.CancellationPolicy)]
    [InlineData(EvidenceFileType.TermsOfService)]
    [InlineData(EvidenceFileType.AccessActivityLog)]
    [InlineData(EvidenceFileType.Other)]
    public void SerializationRoundtrip_Works(EvidenceFileType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, EvidenceFileType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, EvidenceFileType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, EvidenceFileType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, EvidenceFileType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
