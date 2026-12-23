using System;
using System.Collections.Generic;
using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;
using DodoPayments.Client.Models.Misc;
using DodoPayments.Client.Models.Webhooks;
using Payments = DodoPayments.Client.Models.Payments;

namespace DodoPayments.Client.Tests.Models.Webhooks;

public class CheckoutSessionExpiredWebhookEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CheckoutSessionExpiredWebhookEvent
        {
            BusinessID = "business_id",
            Data = new()
            {
                BillingAddress = new()
                {
                    City = "city",
                    Country = CountryCode.Af,
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                CheckoutSessionID = "checkout_session_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DiscountCodes = ["string"],
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Origin = CheckoutSessionExpiredWebhookEventDataOrigin.Merchant,
                ProductCart =
                [
                    new()
                    {
                        ProductID = "product_id",
                        Quantity = 0,
                        Amount = 0,
                    },
                ],
                SessionType = CheckoutSessionExpiredWebhookEventDataSessionType.OneTime,
                Status = CheckoutSessionExpiredWebhookEventDataStatus.Open,
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                BillingCurrency = Currency.Aed,
                CustomerEmail = "customer_email",
                CustomerID = "customer_id",
                CustomerName = "customer_name",
                Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
                PaymentID = "payment_id",
                PaymentStatus = Payments::IntentStatus.Succeeded,
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string expectedBusinessID = "business_id";
        CheckoutSessionExpiredWebhookEventData expectedData = new()
        {
            BillingAddress = new()
            {
                City = "city",
                Country = CountryCode.Af,
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            CheckoutSessionID = "checkout_session_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DiscountCodes = ["string"],
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Origin = CheckoutSessionExpiredWebhookEventDataOrigin.Merchant,
            ProductCart =
            [
                new()
                {
                    ProductID = "product_id",
                    Quantity = 0,
                    Amount = 0,
                },
            ],
            SessionType = CheckoutSessionExpiredWebhookEventDataSessionType.OneTime,
            Status = CheckoutSessionExpiredWebhookEventDataStatus.Open,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            BillingCurrency = Currency.Aed,
            CustomerEmail = "customer_email",
            CustomerID = "customer_id",
            CustomerName = "customer_name",
            Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
            PaymentID = "payment_id",
            PaymentStatus = Payments::IntentStatus.Succeeded,
        };
        DateTimeOffset expectedTimestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        JsonElement expectedType = JsonSerializer.SerializeToElement("checkout_session.expired");

        Assert.Equal(expectedBusinessID, model.BusinessID);
        Assert.Equal(expectedData, model.Data);
        Assert.Equal(expectedTimestamp, model.Timestamp);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CheckoutSessionExpiredWebhookEvent
        {
            BusinessID = "business_id",
            Data = new()
            {
                BillingAddress = new()
                {
                    City = "city",
                    Country = CountryCode.Af,
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                CheckoutSessionID = "checkout_session_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DiscountCodes = ["string"],
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Origin = CheckoutSessionExpiredWebhookEventDataOrigin.Merchant,
                ProductCart =
                [
                    new()
                    {
                        ProductID = "product_id",
                        Quantity = 0,
                        Amount = 0,
                    },
                ],
                SessionType = CheckoutSessionExpiredWebhookEventDataSessionType.OneTime,
                Status = CheckoutSessionExpiredWebhookEventDataStatus.Open,
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                BillingCurrency = Currency.Aed,
                CustomerEmail = "customer_email",
                CustomerID = "customer_id",
                CustomerName = "customer_name",
                Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
                PaymentID = "payment_id",
                PaymentStatus = Payments::IntentStatus.Succeeded,
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CheckoutSessionExpiredWebhookEvent>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CheckoutSessionExpiredWebhookEvent
        {
            BusinessID = "business_id",
            Data = new()
            {
                BillingAddress = new()
                {
                    City = "city",
                    Country = CountryCode.Af,
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                CheckoutSessionID = "checkout_session_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DiscountCodes = ["string"],
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Origin = CheckoutSessionExpiredWebhookEventDataOrigin.Merchant,
                ProductCart =
                [
                    new()
                    {
                        ProductID = "product_id",
                        Quantity = 0,
                        Amount = 0,
                    },
                ],
                SessionType = CheckoutSessionExpiredWebhookEventDataSessionType.OneTime,
                Status = CheckoutSessionExpiredWebhookEventDataStatus.Open,
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                BillingCurrency = Currency.Aed,
                CustomerEmail = "customer_email",
                CustomerID = "customer_id",
                CustomerName = "customer_name",
                Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
                PaymentID = "payment_id",
                PaymentStatus = Payments::IntentStatus.Succeeded,
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CheckoutSessionExpiredWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedBusinessID = "business_id";
        CheckoutSessionExpiredWebhookEventData expectedData = new()
        {
            BillingAddress = new()
            {
                City = "city",
                Country = CountryCode.Af,
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            CheckoutSessionID = "checkout_session_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DiscountCodes = ["string"],
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Origin = CheckoutSessionExpiredWebhookEventDataOrigin.Merchant,
            ProductCart =
            [
                new()
                {
                    ProductID = "product_id",
                    Quantity = 0,
                    Amount = 0,
                },
            ],
            SessionType = CheckoutSessionExpiredWebhookEventDataSessionType.OneTime,
            Status = CheckoutSessionExpiredWebhookEventDataStatus.Open,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            BillingCurrency = Currency.Aed,
            CustomerEmail = "customer_email",
            CustomerID = "customer_id",
            CustomerName = "customer_name",
            Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
            PaymentID = "payment_id",
            PaymentStatus = Payments::IntentStatus.Succeeded,
        };
        DateTimeOffset expectedTimestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        JsonElement expectedType = JsonSerializer.SerializeToElement("checkout_session.expired");

        Assert.Equal(expectedBusinessID, deserialized.BusinessID);
        Assert.Equal(expectedData, deserialized.Data);
        Assert.Equal(expectedTimestamp, deserialized.Timestamp);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new CheckoutSessionExpiredWebhookEvent
        {
            BusinessID = "business_id",
            Data = new()
            {
                BillingAddress = new()
                {
                    City = "city",
                    Country = CountryCode.Af,
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                CheckoutSessionID = "checkout_session_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DiscountCodes = ["string"],
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Origin = CheckoutSessionExpiredWebhookEventDataOrigin.Merchant,
                ProductCart =
                [
                    new()
                    {
                        ProductID = "product_id",
                        Quantity = 0,
                        Amount = 0,
                    },
                ],
                SessionType = CheckoutSessionExpiredWebhookEventDataSessionType.OneTime,
                Status = CheckoutSessionExpiredWebhookEventDataStatus.Open,
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                BillingCurrency = Currency.Aed,
                CustomerEmail = "customer_email",
                CustomerID = "customer_id",
                CustomerName = "customer_name",
                Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
                PaymentID = "payment_id",
                PaymentStatus = Payments::IntentStatus.Succeeded,
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CheckoutSessionExpiredWebhookEvent
        {
            BusinessID = "business_id",
            Data = new()
            {
                BillingAddress = new()
                {
                    City = "city",
                    Country = CountryCode.Af,
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                CheckoutSessionID = "checkout_session_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DiscountCodes = ["string"],
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Origin = CheckoutSessionExpiredWebhookEventDataOrigin.Merchant,
                ProductCart =
                [
                    new()
                    {
                        ProductID = "product_id",
                        Quantity = 0,
                        Amount = 0,
                    },
                ],
                SessionType = CheckoutSessionExpiredWebhookEventDataSessionType.OneTime,
                Status = CheckoutSessionExpiredWebhookEventDataStatus.Open,
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                BillingCurrency = Currency.Aed,
                CustomerEmail = "customer_email",
                CustomerID = "customer_id",
                CustomerName = "customer_name",
                Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
                PaymentID = "payment_id",
                PaymentStatus = Payments::IntentStatus.Succeeded,
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        CheckoutSessionExpiredWebhookEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CheckoutSessionExpiredWebhookEventDataTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CheckoutSessionExpiredWebhookEventData
        {
            BillingAddress = new()
            {
                City = "city",
                Country = CountryCode.Af,
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            CheckoutSessionID = "checkout_session_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DiscountCodes = ["string"],
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Origin = CheckoutSessionExpiredWebhookEventDataOrigin.Merchant,
            ProductCart =
            [
                new()
                {
                    ProductID = "product_id",
                    Quantity = 0,
                    Amount = 0,
                },
            ],
            SessionType = CheckoutSessionExpiredWebhookEventDataSessionType.OneTime,
            Status = CheckoutSessionExpiredWebhookEventDataStatus.Open,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            BillingCurrency = Currency.Aed,
            CustomerEmail = "customer_email",
            CustomerID = "customer_id",
            CustomerName = "customer_name",
            Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
            PaymentID = "payment_id",
            PaymentStatus = Payments::IntentStatus.Succeeded,
        };

        CheckoutSessionExpiredWebhookEventDataBillingAddress expectedBillingAddress = new()
        {
            City = "city",
            Country = CountryCode.Af,
            State = "state",
            Street = "street",
            Zipcode = "zipcode",
        };
        string expectedCheckoutSessionID = "checkout_session_id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        List<string> expectedDiscountCodes = ["string"];
        DateTimeOffset expectedExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, CheckoutSessionExpiredWebhookEventDataOrigin> expectedOrigin =
            CheckoutSessionExpiredWebhookEventDataOrigin.Merchant;
        List<CheckoutSessionExpiredWebhookEventDataProductCart> expectedProductCart =
        [
            new()
            {
                ProductID = "product_id",
                Quantity = 0,
                Amount = 0,
            },
        ];
        ApiEnum<string, CheckoutSessionExpiredWebhookEventDataSessionType> expectedSessionType =
            CheckoutSessionExpiredWebhookEventDataSessionType.OneTime;
        ApiEnum<string, CheckoutSessionExpiredWebhookEventDataStatus> expectedStatus =
            CheckoutSessionExpiredWebhookEventDataStatus.Open;
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, Currency> expectedBillingCurrency = Currency.Aed;
        string expectedCustomerEmail = "customer_email";
        string expectedCustomerID = "customer_id";
        string expectedCustomerName = "customer_name";
        JsonElement expectedMetadata = JsonSerializer.Deserialize<JsonElement>("{}");
        string expectedPaymentID = "payment_id";
        ApiEnum<string, Payments::IntentStatus> expectedPaymentStatus =
            Payments::IntentStatus.Succeeded;

        Assert.Equal(expectedBillingAddress, model.BillingAddress);
        Assert.Equal(expectedCheckoutSessionID, model.CheckoutSessionID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedDiscountCodes.Count, model.DiscountCodes.Count);
        for (int i = 0; i < expectedDiscountCodes.Count; i++)
        {
            Assert.Equal(expectedDiscountCodes[i], model.DiscountCodes[i]);
        }
        Assert.Equal(expectedExpiresAt, model.ExpiresAt);
        Assert.Equal(expectedOrigin, model.Origin);
        Assert.Equal(expectedProductCart.Count, model.ProductCart.Count);
        for (int i = 0; i < expectedProductCart.Count; i++)
        {
            Assert.Equal(expectedProductCart[i], model.ProductCart[i]);
        }
        Assert.Equal(expectedSessionType, model.SessionType);
        Assert.Equal(expectedStatus, model.Status);
        Assert.Equal(expectedUpdatedAt, model.UpdatedAt);
        Assert.Equal(expectedBillingCurrency, model.BillingCurrency);
        Assert.Equal(expectedCustomerEmail, model.CustomerEmail);
        Assert.Equal(expectedCustomerID, model.CustomerID);
        Assert.Equal(expectedCustomerName, model.CustomerName);
        Assert.NotNull(model.Metadata);
        Assert.True(JsonElement.DeepEquals(expectedMetadata, model.Metadata.Value));
        Assert.Equal(expectedPaymentID, model.PaymentID);
        Assert.Equal(expectedPaymentStatus, model.PaymentStatus);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CheckoutSessionExpiredWebhookEventData
        {
            BillingAddress = new()
            {
                City = "city",
                Country = CountryCode.Af,
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            CheckoutSessionID = "checkout_session_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DiscountCodes = ["string"],
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Origin = CheckoutSessionExpiredWebhookEventDataOrigin.Merchant,
            ProductCart =
            [
                new()
                {
                    ProductID = "product_id",
                    Quantity = 0,
                    Amount = 0,
                },
            ],
            SessionType = CheckoutSessionExpiredWebhookEventDataSessionType.OneTime,
            Status = CheckoutSessionExpiredWebhookEventDataStatus.Open,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            BillingCurrency = Currency.Aed,
            CustomerEmail = "customer_email",
            CustomerID = "customer_id",
            CustomerName = "customer_name",
            Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
            PaymentID = "payment_id",
            PaymentStatus = Payments::IntentStatus.Succeeded,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CheckoutSessionExpiredWebhookEventData>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CheckoutSessionExpiredWebhookEventData
        {
            BillingAddress = new()
            {
                City = "city",
                Country = CountryCode.Af,
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            CheckoutSessionID = "checkout_session_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DiscountCodes = ["string"],
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Origin = CheckoutSessionExpiredWebhookEventDataOrigin.Merchant,
            ProductCart =
            [
                new()
                {
                    ProductID = "product_id",
                    Quantity = 0,
                    Amount = 0,
                },
            ],
            SessionType = CheckoutSessionExpiredWebhookEventDataSessionType.OneTime,
            Status = CheckoutSessionExpiredWebhookEventDataStatus.Open,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            BillingCurrency = Currency.Aed,
            CustomerEmail = "customer_email",
            CustomerID = "customer_id",
            CustomerName = "customer_name",
            Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
            PaymentID = "payment_id",
            PaymentStatus = Payments::IntentStatus.Succeeded,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CheckoutSessionExpiredWebhookEventData>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        CheckoutSessionExpiredWebhookEventDataBillingAddress expectedBillingAddress = new()
        {
            City = "city",
            Country = CountryCode.Af,
            State = "state",
            Street = "street",
            Zipcode = "zipcode",
        };
        string expectedCheckoutSessionID = "checkout_session_id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        List<string> expectedDiscountCodes = ["string"];
        DateTimeOffset expectedExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, CheckoutSessionExpiredWebhookEventDataOrigin> expectedOrigin =
            CheckoutSessionExpiredWebhookEventDataOrigin.Merchant;
        List<CheckoutSessionExpiredWebhookEventDataProductCart> expectedProductCart =
        [
            new()
            {
                ProductID = "product_id",
                Quantity = 0,
                Amount = 0,
            },
        ];
        ApiEnum<string, CheckoutSessionExpiredWebhookEventDataSessionType> expectedSessionType =
            CheckoutSessionExpiredWebhookEventDataSessionType.OneTime;
        ApiEnum<string, CheckoutSessionExpiredWebhookEventDataStatus> expectedStatus =
            CheckoutSessionExpiredWebhookEventDataStatus.Open;
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, Currency> expectedBillingCurrency = Currency.Aed;
        string expectedCustomerEmail = "customer_email";
        string expectedCustomerID = "customer_id";
        string expectedCustomerName = "customer_name";
        JsonElement expectedMetadata = JsonSerializer.Deserialize<JsonElement>("{}");
        string expectedPaymentID = "payment_id";
        ApiEnum<string, Payments::IntentStatus> expectedPaymentStatus =
            Payments::IntentStatus.Succeeded;

        Assert.Equal(expectedBillingAddress, deserialized.BillingAddress);
        Assert.Equal(expectedCheckoutSessionID, deserialized.CheckoutSessionID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedDiscountCodes.Count, deserialized.DiscountCodes.Count);
        for (int i = 0; i < expectedDiscountCodes.Count; i++)
        {
            Assert.Equal(expectedDiscountCodes[i], deserialized.DiscountCodes[i]);
        }
        Assert.Equal(expectedExpiresAt, deserialized.ExpiresAt);
        Assert.Equal(expectedOrigin, deserialized.Origin);
        Assert.Equal(expectedProductCart.Count, deserialized.ProductCart.Count);
        for (int i = 0; i < expectedProductCart.Count; i++)
        {
            Assert.Equal(expectedProductCart[i], deserialized.ProductCart[i]);
        }
        Assert.Equal(expectedSessionType, deserialized.SessionType);
        Assert.Equal(expectedStatus, deserialized.Status);
        Assert.Equal(expectedUpdatedAt, deserialized.UpdatedAt);
        Assert.Equal(expectedBillingCurrency, deserialized.BillingCurrency);
        Assert.Equal(expectedCustomerEmail, deserialized.CustomerEmail);
        Assert.Equal(expectedCustomerID, deserialized.CustomerID);
        Assert.Equal(expectedCustomerName, deserialized.CustomerName);
        Assert.NotNull(deserialized.Metadata);
        Assert.True(JsonElement.DeepEquals(expectedMetadata, deserialized.Metadata.Value));
        Assert.Equal(expectedPaymentID, deserialized.PaymentID);
        Assert.Equal(expectedPaymentStatus, deserialized.PaymentStatus);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new CheckoutSessionExpiredWebhookEventData
        {
            BillingAddress = new()
            {
                City = "city",
                Country = CountryCode.Af,
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            CheckoutSessionID = "checkout_session_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DiscountCodes = ["string"],
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Origin = CheckoutSessionExpiredWebhookEventDataOrigin.Merchant,
            ProductCart =
            [
                new()
                {
                    ProductID = "product_id",
                    Quantity = 0,
                    Amount = 0,
                },
            ],
            SessionType = CheckoutSessionExpiredWebhookEventDataSessionType.OneTime,
            Status = CheckoutSessionExpiredWebhookEventDataStatus.Open,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            BillingCurrency = Currency.Aed,
            CustomerEmail = "customer_email",
            CustomerID = "customer_id",
            CustomerName = "customer_name",
            Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
            PaymentID = "payment_id",
            PaymentStatus = Payments::IntentStatus.Succeeded,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new CheckoutSessionExpiredWebhookEventData
        {
            BillingAddress = new()
            {
                City = "city",
                Country = CountryCode.Af,
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            CheckoutSessionID = "checkout_session_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DiscountCodes = ["string"],
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Origin = CheckoutSessionExpiredWebhookEventDataOrigin.Merchant,
            ProductCart =
            [
                new()
                {
                    ProductID = "product_id",
                    Quantity = 0,
                    Amount = 0,
                },
            ],
            SessionType = CheckoutSessionExpiredWebhookEventDataSessionType.OneTime,
            Status = CheckoutSessionExpiredWebhookEventDataStatus.Open,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            BillingCurrency = Currency.Aed,
            CustomerEmail = "customer_email",
            CustomerID = "customer_id",
            CustomerName = "customer_name",
            PaymentID = "payment_id",
            PaymentStatus = Payments::IntentStatus.Succeeded,
        };

        Assert.Null(model.Metadata);
        Assert.False(model.RawData.ContainsKey("metadata"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new CheckoutSessionExpiredWebhookEventData
        {
            BillingAddress = new()
            {
                City = "city",
                Country = CountryCode.Af,
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            CheckoutSessionID = "checkout_session_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DiscountCodes = ["string"],
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Origin = CheckoutSessionExpiredWebhookEventDataOrigin.Merchant,
            ProductCart =
            [
                new()
                {
                    ProductID = "product_id",
                    Quantity = 0,
                    Amount = 0,
                },
            ],
            SessionType = CheckoutSessionExpiredWebhookEventDataSessionType.OneTime,
            Status = CheckoutSessionExpiredWebhookEventDataStatus.Open,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            BillingCurrency = Currency.Aed,
            CustomerEmail = "customer_email",
            CustomerID = "customer_id",
            CustomerName = "customer_name",
            PaymentID = "payment_id",
            PaymentStatus = Payments::IntentStatus.Succeeded,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new CheckoutSessionExpiredWebhookEventData
        {
            BillingAddress = new()
            {
                City = "city",
                Country = CountryCode.Af,
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            CheckoutSessionID = "checkout_session_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DiscountCodes = ["string"],
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Origin = CheckoutSessionExpiredWebhookEventDataOrigin.Merchant,
            ProductCart =
            [
                new()
                {
                    ProductID = "product_id",
                    Quantity = 0,
                    Amount = 0,
                },
            ],
            SessionType = CheckoutSessionExpiredWebhookEventDataSessionType.OneTime,
            Status = CheckoutSessionExpiredWebhookEventDataStatus.Open,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            BillingCurrency = Currency.Aed,
            CustomerEmail = "customer_email",
            CustomerID = "customer_id",
            CustomerName = "customer_name",
            PaymentID = "payment_id",
            PaymentStatus = Payments::IntentStatus.Succeeded,

            // Null should be interpreted as omitted for these properties
            Metadata = null,
        };

        Assert.Null(model.Metadata);
        Assert.False(model.RawData.ContainsKey("metadata"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new CheckoutSessionExpiredWebhookEventData
        {
            BillingAddress = new()
            {
                City = "city",
                Country = CountryCode.Af,
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            CheckoutSessionID = "checkout_session_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DiscountCodes = ["string"],
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Origin = CheckoutSessionExpiredWebhookEventDataOrigin.Merchant,
            ProductCart =
            [
                new()
                {
                    ProductID = "product_id",
                    Quantity = 0,
                    Amount = 0,
                },
            ],
            SessionType = CheckoutSessionExpiredWebhookEventDataSessionType.OneTime,
            Status = CheckoutSessionExpiredWebhookEventDataStatus.Open,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            BillingCurrency = Currency.Aed,
            CustomerEmail = "customer_email",
            CustomerID = "customer_id",
            CustomerName = "customer_name",
            PaymentID = "payment_id",
            PaymentStatus = Payments::IntentStatus.Succeeded,

            // Null should be interpreted as omitted for these properties
            Metadata = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new CheckoutSessionExpiredWebhookEventData
        {
            BillingAddress = new()
            {
                City = "city",
                Country = CountryCode.Af,
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            CheckoutSessionID = "checkout_session_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DiscountCodes = ["string"],
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Origin = CheckoutSessionExpiredWebhookEventDataOrigin.Merchant,
            ProductCart =
            [
                new()
                {
                    ProductID = "product_id",
                    Quantity = 0,
                    Amount = 0,
                },
            ],
            SessionType = CheckoutSessionExpiredWebhookEventDataSessionType.OneTime,
            Status = CheckoutSessionExpiredWebhookEventDataStatus.Open,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        Assert.Null(model.BillingCurrency);
        Assert.False(model.RawData.ContainsKey("billing_currency"));
        Assert.Null(model.CustomerEmail);
        Assert.False(model.RawData.ContainsKey("customer_email"));
        Assert.Null(model.CustomerID);
        Assert.False(model.RawData.ContainsKey("customer_id"));
        Assert.Null(model.CustomerName);
        Assert.False(model.RawData.ContainsKey("customer_name"));
        Assert.Null(model.PaymentID);
        Assert.False(model.RawData.ContainsKey("payment_id"));
        Assert.Null(model.PaymentStatus);
        Assert.False(model.RawData.ContainsKey("payment_status"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new CheckoutSessionExpiredWebhookEventData
        {
            BillingAddress = new()
            {
                City = "city",
                Country = CountryCode.Af,
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            CheckoutSessionID = "checkout_session_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DiscountCodes = ["string"],
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Origin = CheckoutSessionExpiredWebhookEventDataOrigin.Merchant,
            ProductCart =
            [
                new()
                {
                    ProductID = "product_id",
                    Quantity = 0,
                    Amount = 0,
                },
            ],
            SessionType = CheckoutSessionExpiredWebhookEventDataSessionType.OneTime,
            Status = CheckoutSessionExpiredWebhookEventDataStatus.Open,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new CheckoutSessionExpiredWebhookEventData
        {
            BillingAddress = new()
            {
                City = "city",
                Country = CountryCode.Af,
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            CheckoutSessionID = "checkout_session_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DiscountCodes = ["string"],
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Origin = CheckoutSessionExpiredWebhookEventDataOrigin.Merchant,
            ProductCart =
            [
                new()
                {
                    ProductID = "product_id",
                    Quantity = 0,
                    Amount = 0,
                },
            ],
            SessionType = CheckoutSessionExpiredWebhookEventDataSessionType.OneTime,
            Status = CheckoutSessionExpiredWebhookEventDataStatus.Open,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),

            BillingCurrency = null,
            CustomerEmail = null,
            CustomerID = null,
            CustomerName = null,
            PaymentID = null,
            PaymentStatus = null,
        };

        Assert.Null(model.BillingCurrency);
        Assert.True(model.RawData.ContainsKey("billing_currency"));
        Assert.Null(model.CustomerEmail);
        Assert.True(model.RawData.ContainsKey("customer_email"));
        Assert.Null(model.CustomerID);
        Assert.True(model.RawData.ContainsKey("customer_id"));
        Assert.Null(model.CustomerName);
        Assert.True(model.RawData.ContainsKey("customer_name"));
        Assert.Null(model.PaymentID);
        Assert.True(model.RawData.ContainsKey("payment_id"));
        Assert.Null(model.PaymentStatus);
        Assert.True(model.RawData.ContainsKey("payment_status"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new CheckoutSessionExpiredWebhookEventData
        {
            BillingAddress = new()
            {
                City = "city",
                Country = CountryCode.Af,
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            CheckoutSessionID = "checkout_session_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DiscountCodes = ["string"],
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Origin = CheckoutSessionExpiredWebhookEventDataOrigin.Merchant,
            ProductCart =
            [
                new()
                {
                    ProductID = "product_id",
                    Quantity = 0,
                    Amount = 0,
                },
            ],
            SessionType = CheckoutSessionExpiredWebhookEventDataSessionType.OneTime,
            Status = CheckoutSessionExpiredWebhookEventDataStatus.Open,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),

            BillingCurrency = null,
            CustomerEmail = null,
            CustomerID = null,
            CustomerName = null,
            PaymentID = null,
            PaymentStatus = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CheckoutSessionExpiredWebhookEventData
        {
            BillingAddress = new()
            {
                City = "city",
                Country = CountryCode.Af,
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            CheckoutSessionID = "checkout_session_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DiscountCodes = ["string"],
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Origin = CheckoutSessionExpiredWebhookEventDataOrigin.Merchant,
            ProductCart =
            [
                new()
                {
                    ProductID = "product_id",
                    Quantity = 0,
                    Amount = 0,
                },
            ],
            SessionType = CheckoutSessionExpiredWebhookEventDataSessionType.OneTime,
            Status = CheckoutSessionExpiredWebhookEventDataStatus.Open,
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            BillingCurrency = Currency.Aed,
            CustomerEmail = "customer_email",
            CustomerID = "customer_id",
            CustomerName = "customer_name",
            Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
            PaymentID = "payment_id",
            PaymentStatus = Payments::IntentStatus.Succeeded,
        };

        CheckoutSessionExpiredWebhookEventData copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CheckoutSessionExpiredWebhookEventDataBillingAddressTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CheckoutSessionExpiredWebhookEventDataBillingAddress
        {
            City = "city",
            Country = CountryCode.Af,
            State = "state",
            Street = "street",
            Zipcode = "zipcode",
        };

        string expectedCity = "city";
        ApiEnum<string, CountryCode> expectedCountry = CountryCode.Af;
        string expectedState = "state";
        string expectedStreet = "street";
        string expectedZipcode = "zipcode";

        Assert.Equal(expectedCity, model.City);
        Assert.Equal(expectedCountry, model.Country);
        Assert.Equal(expectedState, model.State);
        Assert.Equal(expectedStreet, model.Street);
        Assert.Equal(expectedZipcode, model.Zipcode);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CheckoutSessionExpiredWebhookEventDataBillingAddress
        {
            City = "city",
            Country = CountryCode.Af,
            State = "state",
            Street = "street",
            Zipcode = "zipcode",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CheckoutSessionExpiredWebhookEventDataBillingAddress>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CheckoutSessionExpiredWebhookEventDataBillingAddress
        {
            City = "city",
            Country = CountryCode.Af,
            State = "state",
            Street = "street",
            Zipcode = "zipcode",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CheckoutSessionExpiredWebhookEventDataBillingAddress>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedCity = "city";
        ApiEnum<string, CountryCode> expectedCountry = CountryCode.Af;
        string expectedState = "state";
        string expectedStreet = "street";
        string expectedZipcode = "zipcode";

        Assert.Equal(expectedCity, deserialized.City);
        Assert.Equal(expectedCountry, deserialized.Country);
        Assert.Equal(expectedState, deserialized.State);
        Assert.Equal(expectedStreet, deserialized.Street);
        Assert.Equal(expectedZipcode, deserialized.Zipcode);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new CheckoutSessionExpiredWebhookEventDataBillingAddress
        {
            City = "city",
            Country = CountryCode.Af,
            State = "state",
            Street = "street",
            Zipcode = "zipcode",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new CheckoutSessionExpiredWebhookEventDataBillingAddress { };

        Assert.Null(model.City);
        Assert.False(model.RawData.ContainsKey("city"));
        Assert.Null(model.Country);
        Assert.False(model.RawData.ContainsKey("country"));
        Assert.Null(model.State);
        Assert.False(model.RawData.ContainsKey("state"));
        Assert.Null(model.Street);
        Assert.False(model.RawData.ContainsKey("street"));
        Assert.Null(model.Zipcode);
        Assert.False(model.RawData.ContainsKey("zipcode"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new CheckoutSessionExpiredWebhookEventDataBillingAddress { };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new CheckoutSessionExpiredWebhookEventDataBillingAddress
        {
            City = null,
            Country = null,
            State = null,
            Street = null,
            Zipcode = null,
        };

        Assert.Null(model.City);
        Assert.True(model.RawData.ContainsKey("city"));
        Assert.Null(model.Country);
        Assert.True(model.RawData.ContainsKey("country"));
        Assert.Null(model.State);
        Assert.True(model.RawData.ContainsKey("state"));
        Assert.Null(model.Street);
        Assert.True(model.RawData.ContainsKey("street"));
        Assert.Null(model.Zipcode);
        Assert.True(model.RawData.ContainsKey("zipcode"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new CheckoutSessionExpiredWebhookEventDataBillingAddress
        {
            City = null,
            Country = null,
            State = null,
            Street = null,
            Zipcode = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CheckoutSessionExpiredWebhookEventDataBillingAddress
        {
            City = "city",
            Country = CountryCode.Af,
            State = "state",
            Street = "street",
            Zipcode = "zipcode",
        };

        CheckoutSessionExpiredWebhookEventDataBillingAddress copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CheckoutSessionExpiredWebhookEventDataOriginTest : TestBase
{
    [Theory]
    [InlineData(CheckoutSessionExpiredWebhookEventDataOrigin.Merchant)]
    [InlineData(CheckoutSessionExpiredWebhookEventDataOrigin.Recovery)]
    [InlineData(CheckoutSessionExpiredWebhookEventDataOrigin.Dunning)]
    public void Validation_Works(CheckoutSessionExpiredWebhookEventDataOrigin rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CheckoutSessionExpiredWebhookEventDataOrigin> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CheckoutSessionExpiredWebhookEventDataOrigin>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<DodoPaymentsInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(CheckoutSessionExpiredWebhookEventDataOrigin.Merchant)]
    [InlineData(CheckoutSessionExpiredWebhookEventDataOrigin.Recovery)]
    [InlineData(CheckoutSessionExpiredWebhookEventDataOrigin.Dunning)]
    public void SerializationRoundtrip_Works(CheckoutSessionExpiredWebhookEventDataOrigin rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CheckoutSessionExpiredWebhookEventDataOrigin> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CheckoutSessionExpiredWebhookEventDataOrigin>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CheckoutSessionExpiredWebhookEventDataOrigin>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CheckoutSessionExpiredWebhookEventDataOrigin>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class CheckoutSessionExpiredWebhookEventDataProductCartTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CheckoutSessionExpiredWebhookEventDataProductCart
        {
            ProductID = "product_id",
            Quantity = 0,
            Amount = 0,
        };

        string expectedProductID = "product_id";
        int expectedQuantity = 0;
        int expectedAmount = 0;

        Assert.Equal(expectedProductID, model.ProductID);
        Assert.Equal(expectedQuantity, model.Quantity);
        Assert.Equal(expectedAmount, model.Amount);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CheckoutSessionExpiredWebhookEventDataProductCart
        {
            ProductID = "product_id",
            Quantity = 0,
            Amount = 0,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CheckoutSessionExpiredWebhookEventDataProductCart>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CheckoutSessionExpiredWebhookEventDataProductCart
        {
            ProductID = "product_id",
            Quantity = 0,
            Amount = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<CheckoutSessionExpiredWebhookEventDataProductCart>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        string expectedProductID = "product_id";
        int expectedQuantity = 0;
        int expectedAmount = 0;

        Assert.Equal(expectedProductID, deserialized.ProductID);
        Assert.Equal(expectedQuantity, deserialized.Quantity);
        Assert.Equal(expectedAmount, deserialized.Amount);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new CheckoutSessionExpiredWebhookEventDataProductCart
        {
            ProductID = "product_id",
            Quantity = 0,
            Amount = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new CheckoutSessionExpiredWebhookEventDataProductCart
        {
            ProductID = "product_id",
            Quantity = 0,
        };

        Assert.Null(model.Amount);
        Assert.False(model.RawData.ContainsKey("amount"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new CheckoutSessionExpiredWebhookEventDataProductCart
        {
            ProductID = "product_id",
            Quantity = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new CheckoutSessionExpiredWebhookEventDataProductCart
        {
            ProductID = "product_id",
            Quantity = 0,

            Amount = null,
        };

        Assert.Null(model.Amount);
        Assert.True(model.RawData.ContainsKey("amount"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new CheckoutSessionExpiredWebhookEventDataProductCart
        {
            ProductID = "product_id",
            Quantity = 0,

            Amount = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CheckoutSessionExpiredWebhookEventDataProductCart
        {
            ProductID = "product_id",
            Quantity = 0,
            Amount = 0,
        };

        CheckoutSessionExpiredWebhookEventDataProductCart copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class CheckoutSessionExpiredWebhookEventDataSessionTypeTest : TestBase
{
    [Theory]
    [InlineData(CheckoutSessionExpiredWebhookEventDataSessionType.OneTime)]
    [InlineData(CheckoutSessionExpiredWebhookEventDataSessionType.Subscription)]
    public void Validation_Works(CheckoutSessionExpiredWebhookEventDataSessionType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CheckoutSessionExpiredWebhookEventDataSessionType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CheckoutSessionExpiredWebhookEventDataSessionType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<DodoPaymentsInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(CheckoutSessionExpiredWebhookEventDataSessionType.OneTime)]
    [InlineData(CheckoutSessionExpiredWebhookEventDataSessionType.Subscription)]
    public void SerializationRoundtrip_Works(
        CheckoutSessionExpiredWebhookEventDataSessionType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CheckoutSessionExpiredWebhookEventDataSessionType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CheckoutSessionExpiredWebhookEventDataSessionType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CheckoutSessionExpiredWebhookEventDataSessionType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CheckoutSessionExpiredWebhookEventDataSessionType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class CheckoutSessionExpiredWebhookEventDataStatusTest : TestBase
{
    [Theory]
    [InlineData(CheckoutSessionExpiredWebhookEventDataStatus.Open)]
    [InlineData(CheckoutSessionExpiredWebhookEventDataStatus.Paid)]
    [InlineData(CheckoutSessionExpiredWebhookEventDataStatus.Expired)]
    public void Validation_Works(CheckoutSessionExpiredWebhookEventDataStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CheckoutSessionExpiredWebhookEventDataStatus> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CheckoutSessionExpiredWebhookEventDataStatus>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<DodoPaymentsInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(CheckoutSessionExpiredWebhookEventDataStatus.Open)]
    [InlineData(CheckoutSessionExpiredWebhookEventDataStatus.Paid)]
    [InlineData(CheckoutSessionExpiredWebhookEventDataStatus.Expired)]
    public void SerializationRoundtrip_Works(CheckoutSessionExpiredWebhookEventDataStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, CheckoutSessionExpiredWebhookEventDataStatus> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CheckoutSessionExpiredWebhookEventDataStatus>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, CheckoutSessionExpiredWebhookEventDataStatus>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, CheckoutSessionExpiredWebhookEventDataStatus>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
