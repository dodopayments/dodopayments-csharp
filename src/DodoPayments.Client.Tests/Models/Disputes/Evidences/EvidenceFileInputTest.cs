using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.Disputes.Evidences;

namespace DodoPayments.Client.Tests.Models.Disputes.Evidences;

public class EvidenceFileInputTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new EvidenceFileInput
        {
            FileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            FileName = "file_name",
            EvidenceType = EvidenceFileType.Receipt,
        };

        string expectedFileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        string expectedFileName = "file_name";
        ApiEnum<string, EvidenceFileType> expectedEvidenceType = EvidenceFileType.Receipt;

        Assert.Equal(expectedFileID, model.FileID);
        Assert.Equal(expectedFileName, model.FileName);
        Assert.Equal(expectedEvidenceType, model.EvidenceType);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new EvidenceFileInput
        {
            FileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            FileName = "file_name",
            EvidenceType = EvidenceFileType.Receipt,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<EvidenceFileInput>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new EvidenceFileInput
        {
            FileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            FileName = "file_name",
            EvidenceType = EvidenceFileType.Receipt,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<EvidenceFileInput>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedFileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        string expectedFileName = "file_name";
        ApiEnum<string, EvidenceFileType> expectedEvidenceType = EvidenceFileType.Receipt;

        Assert.Equal(expectedFileID, deserialized.FileID);
        Assert.Equal(expectedFileName, deserialized.FileName);
        Assert.Equal(expectedEvidenceType, deserialized.EvidenceType);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new EvidenceFileInput
        {
            FileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            FileName = "file_name",
            EvidenceType = EvidenceFileType.Receipt,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new EvidenceFileInput
        {
            FileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            FileName = "file_name",
        };

        Assert.Null(model.EvidenceType);
        Assert.False(model.RawData.ContainsKey("evidence_type"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new EvidenceFileInput
        {
            FileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            FileName = "file_name",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new EvidenceFileInput
        {
            FileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            FileName = "file_name",

            EvidenceType = null,
        };

        Assert.Null(model.EvidenceType);
        Assert.True(model.RawData.ContainsKey("evidence_type"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new EvidenceFileInput
        {
            FileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            FileName = "file_name",

            EvidenceType = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new EvidenceFileInput
        {
            FileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            FileName = "file_name",
            EvidenceType = EvidenceFileType.Receipt,
        };

        EvidenceFileInput copied = new(model);

        Assert.Equal(model, copied);
    }
}
