using System;
using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.Webhooks;

namespace DodoPayments.Client.Tests.Models.Webhooks;

public class CheckoutSessionBlockedWebhookEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CheckoutSessionBlockedWebhookEvent
        {
            BusinessID = "business_id",
            Data = new()
            {
                CheckoutSessionID = "checkout_session_id",
                Message = "message",
                Domain = "domain",
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string expectedBusinessID = "business_id";
        CheckoutSessionBlockedWebhookEventData expectedData = new()
        {
            CheckoutSessionID = "checkout_session_id",
            Message = "message",
            Domain = "domain",
        };
        DateTimeOffset expectedTimestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        JsonElement expectedType = JsonSerializer.SerializeToElement("checkout_session.blocked");

        Assert.Equal(expectedBusinessID, model.BusinessID);
        Assert.Equal(expectedData, model.Data);
        Assert.Equal(expectedTimestamp, model.Timestamp);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CheckoutSessionBlockedWebhookEvent
        {
            BusinessID = "business_id",
            Data = new()
            {
                CheckoutSessionID = "checkout_session_id",
                Message = "message",
                Domain = "domain",
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CheckoutSessionBlockedWebhookEvent>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CheckoutSessionBlockedWebhookEvent
        {
            BusinessID = "business_id",
            Data = new()
            {
                CheckoutSessionID = "checkout_session_id",
                Message = "message",
                Domain = "domain",
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CheckoutSessionBlockedWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedBusinessID = "business_id";
        CheckoutSessionBlockedWebhookEventData expectedData = new()
        {
            CheckoutSessionID = "checkout_session_id",
            Message = "message",
            Domain = "domain",
        };
        DateTimeOffset expectedTimestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        JsonElement expectedType = JsonSerializer.SerializeToElement("checkout_session.blocked");

        Assert.Equal(expectedBusinessID, deserialized.BusinessID);
        Assert.Equal(expectedData, deserialized.Data);
        Assert.Equal(expectedTimestamp, deserialized.Timestamp);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new CheckoutSessionBlockedWebhookEvent
        {
            BusinessID = "business_id",
            Data = new()
            {
                CheckoutSessionID = "checkout_session_id",
                Message = "message",
                Domain = "domain",
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CheckoutSessionBlockedWebhookEvent
        {
            BusinessID = "business_id",
            Data = new()
            {
                CheckoutSessionID = "checkout_session_id",
                Message = "message",
                Domain = "domain",
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        CheckoutSessionBlockedWebhookEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CheckoutSessionBlockedWebhookEventDataTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CheckoutSessionBlockedWebhookEventData
        {
            CheckoutSessionID = "checkout_session_id",
            Message = "message",
            Domain = "domain",
        };

        string expectedCheckoutSessionID = "checkout_session_id";
        string expectedMessage = "message";
        string expectedDomain = "domain";

        Assert.Equal(expectedCheckoutSessionID, model.CheckoutSessionID);
        Assert.Equal(expectedMessage, model.Message);
        Assert.Equal(expectedDomain, model.Domain);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CheckoutSessionBlockedWebhookEventData
        {
            CheckoutSessionID = "checkout_session_id",
            Message = "message",
            Domain = "domain",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CheckoutSessionBlockedWebhookEventData>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CheckoutSessionBlockedWebhookEventData
        {
            CheckoutSessionID = "checkout_session_id",
            Message = "message",
            Domain = "domain",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CheckoutSessionBlockedWebhookEventData>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedCheckoutSessionID = "checkout_session_id";
        string expectedMessage = "message";
        string expectedDomain = "domain";

        Assert.Equal(expectedCheckoutSessionID, deserialized.CheckoutSessionID);
        Assert.Equal(expectedMessage, deserialized.Message);
        Assert.Equal(expectedDomain, deserialized.Domain);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new CheckoutSessionBlockedWebhookEventData
        {
            CheckoutSessionID = "checkout_session_id",
            Message = "message",
            Domain = "domain",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new CheckoutSessionBlockedWebhookEventData
        {
            CheckoutSessionID = "checkout_session_id",
            Message = "message",
        };

        Assert.Null(model.Domain);
        Assert.False(model.RawData.ContainsKey("domain"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new CheckoutSessionBlockedWebhookEventData
        {
            CheckoutSessionID = "checkout_session_id",
            Message = "message",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new CheckoutSessionBlockedWebhookEventData
        {
            CheckoutSessionID = "checkout_session_id",
            Message = "message",

            Domain = null,
        };

        Assert.Null(model.Domain);
        Assert.True(model.RawData.ContainsKey("domain"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new CheckoutSessionBlockedWebhookEventData
        {
            CheckoutSessionID = "checkout_session_id",
            Message = "message",

            Domain = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CheckoutSessionBlockedWebhookEventData
        {
            CheckoutSessionID = "checkout_session_id",
            Message = "message",
            Domain = "domain",
        };

        CheckoutSessionBlockedWebhookEventData copied = new(model);

        Assert.Equal(model, copied);
    }
}
