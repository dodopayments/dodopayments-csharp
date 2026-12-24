using System;
using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.Disputes.EvidenceFiles;

namespace DodoPayments.Client.Tests.Models.Disputes.EvidenceFiles;

public class EvidenceFileUploadTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new EvidenceFileUpload
        {
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            FileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            UploadUrl = "upload_url",
        };

        DateTimeOffset expectedExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedFileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        string expectedUploadUrl = "upload_url";

        Assert.Equal(expectedExpiresAt, model.ExpiresAt);
        Assert.Equal(expectedFileID, model.FileID);
        Assert.Equal(expectedUploadUrl, model.UploadUrl);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new EvidenceFileUpload
        {
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            FileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            UploadUrl = "upload_url",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<EvidenceFileUpload>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new EvidenceFileUpload
        {
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            FileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            UploadUrl = "upload_url",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<EvidenceFileUpload>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        DateTimeOffset expectedExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedFileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        string expectedUploadUrl = "upload_url";

        Assert.Equal(expectedExpiresAt, deserialized.ExpiresAt);
        Assert.Equal(expectedFileID, deserialized.FileID);
        Assert.Equal(expectedUploadUrl, deserialized.UploadUrl);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new EvidenceFileUpload
        {
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            FileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            UploadUrl = "upload_url",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new EvidenceFileUpload
        {
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            FileID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            UploadUrl = "upload_url",
        };

        EvidenceFileUpload copied = new(model);

        Assert.Equal(model, copied);
    }
}
