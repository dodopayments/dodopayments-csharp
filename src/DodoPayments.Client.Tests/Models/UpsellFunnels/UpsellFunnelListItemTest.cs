using System;
using System.Collections.Generic;
using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.UpsellFunnels;

namespace DodoPayments.Client.Tests.Models.UpsellFunnels;

public class UpsellFunnelListItemTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new UpsellFunnelListItem
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            HasDraft = true,
            Name = "name",
            OfferCount = 0,
            Status = UpsellFunnelStatus.Draft,
            Triggers =
            [
                new()
                {
                    RefID = "ref_id",
                    Scope = UpsellTriggerScope.Product,
                    Name = "name",
                },
            ],
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            LiveVersionID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        bool expectedHasDraft = true;
        string expectedName = "name";
        long expectedOfferCount = 0;
        ApiEnum<string, UpsellFunnelStatus> expectedStatus = UpsellFunnelStatus.Draft;
        List<UpsellTriggerSummary> expectedTriggers =
        [
            new()
            {
                RefID = "ref_id",
                Scope = UpsellTriggerScope.Product,
                Name = "name",
            },
        ];
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedLiveVersionID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedHasDraft, model.HasDraft);
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedOfferCount, model.OfferCount);
        Assert.Equal(expectedStatus, model.Status);
        Assert.Equal(expectedTriggers.Count, model.Triggers.Count);
        for (int i = 0; i < expectedTriggers.Count; i++)
        {
            Assert.Equal(expectedTriggers[i], model.Triggers[i]);
        }
        Assert.Equal(expectedUpdatedAt, model.UpdatedAt);
        Assert.Equal(expectedLiveVersionID, model.LiveVersionID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new UpsellFunnelListItem
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            HasDraft = true,
            Name = "name",
            OfferCount = 0,
            Status = UpsellFunnelStatus.Draft,
            Triggers =
            [
                new()
                {
                    RefID = "ref_id",
                    Scope = UpsellTriggerScope.Product,
                    Name = "name",
                },
            ],
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            LiveVersionID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UpsellFunnelListItem>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new UpsellFunnelListItem
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            HasDraft = true,
            Name = "name",
            OfferCount = 0,
            Status = UpsellFunnelStatus.Draft,
            Triggers =
            [
                new()
                {
                    RefID = "ref_id",
                    Scope = UpsellTriggerScope.Product,
                    Name = "name",
                },
            ],
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            LiveVersionID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UpsellFunnelListItem>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        bool expectedHasDraft = true;
        string expectedName = "name";
        long expectedOfferCount = 0;
        ApiEnum<string, UpsellFunnelStatus> expectedStatus = UpsellFunnelStatus.Draft;
        List<UpsellTriggerSummary> expectedTriggers =
        [
            new()
            {
                RefID = "ref_id",
                Scope = UpsellTriggerScope.Product,
                Name = "name",
            },
        ];
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedLiveVersionID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedHasDraft, deserialized.HasDraft);
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedOfferCount, deserialized.OfferCount);
        Assert.Equal(expectedStatus, deserialized.Status);
        Assert.Equal(expectedTriggers.Count, deserialized.Triggers.Count);
        for (int i = 0; i < expectedTriggers.Count; i++)
        {
            Assert.Equal(expectedTriggers[i], deserialized.Triggers[i]);
        }
        Assert.Equal(expectedUpdatedAt, deserialized.UpdatedAt);
        Assert.Equal(expectedLiveVersionID, deserialized.LiveVersionID);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new UpsellFunnelListItem
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            HasDraft = true,
            Name = "name",
            OfferCount = 0,
            Status = UpsellFunnelStatus.Draft,
            Triggers =
            [
                new()
                {
                    RefID = "ref_id",
                    Scope = UpsellTriggerScope.Product,
                    Name = "name",
                },
            ],
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            LiveVersionID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new UpsellFunnelListItem
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            HasDraft = true,
            Name = "name",
            OfferCount = 0,
            Status = UpsellFunnelStatus.Draft,
            Triggers =
            [
                new()
                {
                    RefID = "ref_id",
                    Scope = UpsellTriggerScope.Product,
                    Name = "name",
                },
            ],
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        Assert.Null(model.LiveVersionID);
        Assert.False(model.RawData.ContainsKey("live_version_id"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new UpsellFunnelListItem
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            HasDraft = true,
            Name = "name",
            OfferCount = 0,
            Status = UpsellFunnelStatus.Draft,
            Triggers =
            [
                new()
                {
                    RefID = "ref_id",
                    Scope = UpsellTriggerScope.Product,
                    Name = "name",
                },
            ],
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new UpsellFunnelListItem
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            HasDraft = true,
            Name = "name",
            OfferCount = 0,
            Status = UpsellFunnelStatus.Draft,
            Triggers =
            [
                new()
                {
                    RefID = "ref_id",
                    Scope = UpsellTriggerScope.Product,
                    Name = "name",
                },
            ],
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),

            LiveVersionID = null,
        };

        Assert.Null(model.LiveVersionID);
        Assert.True(model.RawData.ContainsKey("live_version_id"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new UpsellFunnelListItem
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            HasDraft = true,
            Name = "name",
            OfferCount = 0,
            Status = UpsellFunnelStatus.Draft,
            Triggers =
            [
                new()
                {
                    RefID = "ref_id",
                    Scope = UpsellTriggerScope.Product,
                    Name = "name",
                },
            ],
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),

            LiveVersionID = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new UpsellFunnelListItem
        {
            ID = "id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            HasDraft = true,
            Name = "name",
            OfferCount = 0,
            Status = UpsellFunnelStatus.Draft,
            Triggers =
            [
                new()
                {
                    RefID = "ref_id",
                    Scope = UpsellTriggerScope.Product,
                    Name = "name",
                },
            ],
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            LiveVersionID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
        };

        UpsellFunnelListItem copied = new(model);

        Assert.Equal(model, copied);
    }
}
