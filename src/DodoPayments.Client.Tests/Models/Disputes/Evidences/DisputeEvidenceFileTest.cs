using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.Disputes.Evidences;

namespace DodoPayments.Client.Tests.Models.Disputes.Evidences;

public class DisputeEvidenceFileTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new DisputeEvidenceFile
        {
            FileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            ContentType = "content_type",
            EvidenceType = EvidenceFileType.Receipt,
            FileName = "file_name",
            SizeBytes = 0,
        };

        string expectedFileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        string expectedContentType = "content_type";
        ApiEnum<string, EvidenceFileType> expectedEvidenceType = EvidenceFileType.Receipt;
        string expectedFileName = "file_name";
        long expectedSizeBytes = 0;

        Assert.Equal(expectedFileID, model.FileID);
        Assert.Equal(expectedContentType, model.ContentType);
        Assert.Equal(expectedEvidenceType, model.EvidenceType);
        Assert.Equal(expectedFileName, model.FileName);
        Assert.Equal(expectedSizeBytes, model.SizeBytes);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new DisputeEvidenceFile
        {
            FileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            ContentType = "content_type",
            EvidenceType = EvidenceFileType.Receipt,
            FileName = "file_name",
            SizeBytes = 0,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<DisputeEvidenceFile>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new DisputeEvidenceFile
        {
            FileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            ContentType = "content_type",
            EvidenceType = EvidenceFileType.Receipt,
            FileName = "file_name",
            SizeBytes = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<DisputeEvidenceFile>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedFileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        string expectedContentType = "content_type";
        ApiEnum<string, EvidenceFileType> expectedEvidenceType = EvidenceFileType.Receipt;
        string expectedFileName = "file_name";
        long expectedSizeBytes = 0;

        Assert.Equal(expectedFileID, deserialized.FileID);
        Assert.Equal(expectedContentType, deserialized.ContentType);
        Assert.Equal(expectedEvidenceType, deserialized.EvidenceType);
        Assert.Equal(expectedFileName, deserialized.FileName);
        Assert.Equal(expectedSizeBytes, deserialized.SizeBytes);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new DisputeEvidenceFile
        {
            FileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            ContentType = "content_type",
            EvidenceType = EvidenceFileType.Receipt,
            FileName = "file_name",
            SizeBytes = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new DisputeEvidenceFile { FileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e" };

        Assert.Null(model.ContentType);
        Assert.False(model.RawData.ContainsKey("content_type"));
        Assert.Null(model.EvidenceType);
        Assert.False(model.RawData.ContainsKey("evidence_type"));
        Assert.Null(model.FileName);
        Assert.False(model.RawData.ContainsKey("file_name"));
        Assert.Null(model.SizeBytes);
        Assert.False(model.RawData.ContainsKey("size_bytes"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new DisputeEvidenceFile { FileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e" };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new DisputeEvidenceFile
        {
            FileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",

            ContentType = null,
            EvidenceType = null,
            FileName = null,
            SizeBytes = null,
        };

        Assert.Null(model.ContentType);
        Assert.True(model.RawData.ContainsKey("content_type"));
        Assert.Null(model.EvidenceType);
        Assert.True(model.RawData.ContainsKey("evidence_type"));
        Assert.Null(model.FileName);
        Assert.True(model.RawData.ContainsKey("file_name"));
        Assert.Null(model.SizeBytes);
        Assert.True(model.RawData.ContainsKey("size_bytes"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new DisputeEvidenceFile
        {
            FileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",

            ContentType = null,
            EvidenceType = null,
            FileName = null,
            SizeBytes = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new DisputeEvidenceFile
        {
            FileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            ContentType = "content_type",
            EvidenceType = EvidenceFileType.Receipt,
            FileName = "file_name",
            SizeBytes = 0,
        };

        DisputeEvidenceFile copied = new(model);

        Assert.Equal(model, copied);
    }
}
