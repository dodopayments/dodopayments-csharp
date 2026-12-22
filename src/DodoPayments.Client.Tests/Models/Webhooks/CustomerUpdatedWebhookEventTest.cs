using System;
using System.Collections.Generic;
using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.Customers;
using DodoPayments.Client.Models.Misc;
using DodoPayments.Client.Models.Webhooks;

namespace DodoPayments.Client.Tests.Models.Webhooks;

public class CustomerUpdatedWebhookEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CustomerUpdatedWebhookEvent
        {
            BusinessID = "business_id",
            Data = new()
            {
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                BlockedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                BlocklistEntryID = "blocklist_entry_id",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
                PreferredLocale = Locale.Ar,
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string expectedBusinessID = "business_id";
        Customer expectedData = new()
        {
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            Email = "email",
            Name = "name",
            BlockedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            BlocklistEntryID = "blocklist_entry_id",
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PhoneNumber = "phone_number",
            PreferredLocale = Locale.Ar,
        };
        DateTimeOffset expectedTimestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        JsonElement expectedType = JsonSerializer.SerializeToElement("customer.updated");

        Assert.Equal(expectedBusinessID, model.BusinessID);
        Assert.Equal(expectedData, model.Data);
        Assert.Equal(expectedTimestamp, model.Timestamp);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CustomerUpdatedWebhookEvent
        {
            BusinessID = "business_id",
            Data = new()
            {
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                BlockedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                BlocklistEntryID = "blocklist_entry_id",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
                PreferredLocale = Locale.Ar,
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CustomerUpdatedWebhookEvent>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CustomerUpdatedWebhookEvent
        {
            BusinessID = "business_id",
            Data = new()
            {
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                BlockedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                BlocklistEntryID = "blocklist_entry_id",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
                PreferredLocale = Locale.Ar,
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CustomerUpdatedWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedBusinessID = "business_id";
        Customer expectedData = new()
        {
            BusinessID = "business_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerID = "customer_id",
            Email = "email",
            Name = "name",
            BlockedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            BlocklistEntryID = "blocklist_entry_id",
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PhoneNumber = "phone_number",
            PreferredLocale = Locale.Ar,
        };
        DateTimeOffset expectedTimestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        JsonElement expectedType = JsonSerializer.SerializeToElement("customer.updated");

        Assert.Equal(expectedBusinessID, deserialized.BusinessID);
        Assert.Equal(expectedData, deserialized.Data);
        Assert.Equal(expectedTimestamp, deserialized.Timestamp);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new CustomerUpdatedWebhookEvent
        {
            BusinessID = "business_id",
            Data = new()
            {
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                BlockedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                BlocklistEntryID = "blocklist_entry_id",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
                PreferredLocale = Locale.Ar,
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CustomerUpdatedWebhookEvent
        {
            BusinessID = "business_id",
            Data = new()
            {
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                BlockedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                BlocklistEntryID = "blocklist_entry_id",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
                PreferredLocale = Locale.Ar,
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        CustomerUpdatedWebhookEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}
