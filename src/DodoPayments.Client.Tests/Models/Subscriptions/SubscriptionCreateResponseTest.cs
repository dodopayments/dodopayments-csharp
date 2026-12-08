using System;
using System.Collections.Generic;
using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.Misc;
using DodoPayments.Client.Models.Payments;
using DodoPayments.Client.Models.Subscriptions;

namespace DodoPayments.Client.Tests.Models.Subscriptions;

public class SubscriptionCreateResponseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SubscriptionCreateResponse
        {
            Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PaymentID = "payment_id",
            PaymentMethodRequired = true,
            RecurringPreTaxAmount = 0,
            SubscriptionID = "subscription_id",
            ClientSecret = "client_secret",
            DiscountID = "discount_id",
            DiscountIds = ["string"],
            ExpiresOn = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            OneTimeProductCart =
            [
                new()
                {
                    ProductID = "product_id",
                    Quantity = 0,
                    Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                },
            ],
            PaymentLink = "payment_link",
            TrialAmount = 0,
        };

        List<AddonCartResponseItem> expectedAddons = [new() { AddonID = "addon_id", Quantity = 0 }];
        CustomerLimitedDetails expectedCustomer = new()
        {
            CustomerID = "customer_id",
            Email = "email",
            Name = "name",
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PhoneNumber = "phone_number",
        };
        Dictionary<string, MetadataItem> expectedMetadata = new() { { "foo", "string" } };
        string expectedPaymentID = "payment_id";
        bool expectedPaymentMethodRequired = true;
        int expectedRecurringPreTaxAmount = 0;
        string expectedSubscriptionID = "subscription_id";
        string expectedClientSecret = "client_secret";
        string expectedDiscountID = "discount_id";
        List<string> expectedDiscountIds = ["string"];
        DateTimeOffset expectedExpiresOn = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        List<OneTimeProductCart> expectedOneTimeProductCart =
        [
            new()
            {
                ProductID = "product_id",
                Quantity = 0,
                Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
            },
        ];
        string expectedPaymentLink = "payment_link";
        int expectedTrialAmount = 0;

        Assert.Equal(expectedAddons.Count, model.Addons.Count);
        for (int i = 0; i < expectedAddons.Count; i++)
        {
            Assert.Equal(expectedAddons[i], model.Addons[i]);
        }
        Assert.Equal(expectedCustomer, model.Customer);
        Assert.Equal(expectedMetadata.Count, model.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(model.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.Metadata[item.Key]);
        }
        Assert.Equal(expectedPaymentID, model.PaymentID);
        Assert.Equal(expectedPaymentMethodRequired, model.PaymentMethodRequired);
        Assert.Equal(expectedRecurringPreTaxAmount, model.RecurringPreTaxAmount);
        Assert.Equal(expectedSubscriptionID, model.SubscriptionID);
        Assert.Equal(expectedClientSecret, model.ClientSecret);
        Assert.Equal(expectedDiscountID, model.DiscountID);
        Assert.NotNull(model.DiscountIds);
        Assert.Equal(expectedDiscountIds.Count, model.DiscountIds.Count);
        for (int i = 0; i < expectedDiscountIds.Count; i++)
        {
            Assert.Equal(expectedDiscountIds[i], model.DiscountIds[i]);
        }
        Assert.Equal(expectedExpiresOn, model.ExpiresOn);
        Assert.NotNull(model.OneTimeProductCart);
        Assert.Equal(expectedOneTimeProductCart.Count, model.OneTimeProductCart.Count);
        for (int i = 0; i < expectedOneTimeProductCart.Count; i++)
        {
            Assert.Equal(expectedOneTimeProductCart[i], model.OneTimeProductCart[i]);
        }
        Assert.Equal(expectedPaymentLink, model.PaymentLink);
        Assert.Equal(expectedTrialAmount, model.TrialAmount);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SubscriptionCreateResponse
        {
            Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PaymentID = "payment_id",
            PaymentMethodRequired = true,
            RecurringPreTaxAmount = 0,
            SubscriptionID = "subscription_id",
            ClientSecret = "client_secret",
            DiscountID = "discount_id",
            DiscountIds = ["string"],
            ExpiresOn = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            OneTimeProductCart =
            [
                new()
                {
                    ProductID = "product_id",
                    Quantity = 0,
                    Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                },
            ],
            PaymentLink = "payment_link",
            TrialAmount = 0,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SubscriptionCreateResponse>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SubscriptionCreateResponse
        {
            Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PaymentID = "payment_id",
            PaymentMethodRequired = true,
            RecurringPreTaxAmount = 0,
            SubscriptionID = "subscription_id",
            ClientSecret = "client_secret",
            DiscountID = "discount_id",
            DiscountIds = ["string"],
            ExpiresOn = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            OneTimeProductCart =
            [
                new()
                {
                    ProductID = "product_id",
                    Quantity = 0,
                    Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                },
            ],
            PaymentLink = "payment_link",
            TrialAmount = 0,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SubscriptionCreateResponse>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<AddonCartResponseItem> expectedAddons = [new() { AddonID = "addon_id", Quantity = 0 }];
        CustomerLimitedDetails expectedCustomer = new()
        {
            CustomerID = "customer_id",
            Email = "email",
            Name = "name",
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PhoneNumber = "phone_number",
        };
        Dictionary<string, MetadataItem> expectedMetadata = new() { { "foo", "string" } };
        string expectedPaymentID = "payment_id";
        bool expectedPaymentMethodRequired = true;
        int expectedRecurringPreTaxAmount = 0;
        string expectedSubscriptionID = "subscription_id";
        string expectedClientSecret = "client_secret";
        string expectedDiscountID = "discount_id";
        List<string> expectedDiscountIds = ["string"];
        DateTimeOffset expectedExpiresOn = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        List<OneTimeProductCart> expectedOneTimeProductCart =
        [
            new()
            {
                ProductID = "product_id",
                Quantity = 0,
                Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
            },
        ];
        string expectedPaymentLink = "payment_link";
        int expectedTrialAmount = 0;

        Assert.Equal(expectedAddons.Count, deserialized.Addons.Count);
        for (int i = 0; i < expectedAddons.Count; i++)
        {
            Assert.Equal(expectedAddons[i], deserialized.Addons[i]);
        }
        Assert.Equal(expectedCustomer, deserialized.Customer);
        Assert.Equal(expectedMetadata.Count, deserialized.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(deserialized.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.Metadata[item.Key]);
        }
        Assert.Equal(expectedPaymentID, deserialized.PaymentID);
        Assert.Equal(expectedPaymentMethodRequired, deserialized.PaymentMethodRequired);
        Assert.Equal(expectedRecurringPreTaxAmount, deserialized.RecurringPreTaxAmount);
        Assert.Equal(expectedSubscriptionID, deserialized.SubscriptionID);
        Assert.Equal(expectedClientSecret, deserialized.ClientSecret);
        Assert.Equal(expectedDiscountID, deserialized.DiscountID);
        Assert.NotNull(deserialized.DiscountIds);
        Assert.Equal(expectedDiscountIds.Count, deserialized.DiscountIds.Count);
        for (int i = 0; i < expectedDiscountIds.Count; i++)
        {
            Assert.Equal(expectedDiscountIds[i], deserialized.DiscountIds[i]);
        }
        Assert.Equal(expectedExpiresOn, deserialized.ExpiresOn);
        Assert.NotNull(deserialized.OneTimeProductCart);
        Assert.Equal(expectedOneTimeProductCart.Count, deserialized.OneTimeProductCart.Count);
        for (int i = 0; i < expectedOneTimeProductCart.Count; i++)
        {
            Assert.Equal(expectedOneTimeProductCart[i], deserialized.OneTimeProductCart[i]);
        }
        Assert.Equal(expectedPaymentLink, deserialized.PaymentLink);
        Assert.Equal(expectedTrialAmount, deserialized.TrialAmount);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new SubscriptionCreateResponse
        {
            Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PaymentID = "payment_id",
            PaymentMethodRequired = true,
            RecurringPreTaxAmount = 0,
            SubscriptionID = "subscription_id",
            ClientSecret = "client_secret",
            DiscountID = "discount_id",
            DiscountIds = ["string"],
            ExpiresOn = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            OneTimeProductCart =
            [
                new()
                {
                    ProductID = "product_id",
                    Quantity = 0,
                    Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                },
            ],
            PaymentLink = "payment_link",
            TrialAmount = 0,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new SubscriptionCreateResponse
        {
            Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PaymentID = "payment_id",
            PaymentMethodRequired = true,
            RecurringPreTaxAmount = 0,
            SubscriptionID = "subscription_id",
        };

        Assert.Null(model.ClientSecret);
        Assert.False(model.RawData.ContainsKey("client_secret"));
        Assert.Null(model.DiscountID);
        Assert.False(model.RawData.ContainsKey("discount_id"));
        Assert.Null(model.DiscountIds);
        Assert.False(model.RawData.ContainsKey("discount_ids"));
        Assert.Null(model.ExpiresOn);
        Assert.False(model.RawData.ContainsKey("expires_on"));
        Assert.Null(model.OneTimeProductCart);
        Assert.False(model.RawData.ContainsKey("one_time_product_cart"));
        Assert.Null(model.PaymentLink);
        Assert.False(model.RawData.ContainsKey("payment_link"));
        Assert.Null(model.TrialAmount);
        Assert.False(model.RawData.ContainsKey("trial_amount"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new SubscriptionCreateResponse
        {
            Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PaymentID = "payment_id",
            PaymentMethodRequired = true,
            RecurringPreTaxAmount = 0,
            SubscriptionID = "subscription_id",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new SubscriptionCreateResponse
        {
            Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PaymentID = "payment_id",
            PaymentMethodRequired = true,
            RecurringPreTaxAmount = 0,
            SubscriptionID = "subscription_id",

            ClientSecret = null,
            DiscountID = null,
            DiscountIds = null,
            ExpiresOn = null,
            OneTimeProductCart = null,
            PaymentLink = null,
            TrialAmount = null,
        };

        Assert.Null(model.ClientSecret);
        Assert.True(model.RawData.ContainsKey("client_secret"));
        Assert.Null(model.DiscountID);
        Assert.True(model.RawData.ContainsKey("discount_id"));
        Assert.Null(model.DiscountIds);
        Assert.True(model.RawData.ContainsKey("discount_ids"));
        Assert.Null(model.ExpiresOn);
        Assert.True(model.RawData.ContainsKey("expires_on"));
        Assert.Null(model.OneTimeProductCart);
        Assert.True(model.RawData.ContainsKey("one_time_product_cart"));
        Assert.Null(model.PaymentLink);
        Assert.True(model.RawData.ContainsKey("payment_link"));
        Assert.Null(model.TrialAmount);
        Assert.True(model.RawData.ContainsKey("trial_amount"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new SubscriptionCreateResponse
        {
            Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PaymentID = "payment_id",
            PaymentMethodRequired = true,
            RecurringPreTaxAmount = 0,
            SubscriptionID = "subscription_id",

            ClientSecret = null,
            DiscountID = null,
            DiscountIds = null,
            ExpiresOn = null,
            OneTimeProductCart = null,
            PaymentLink = null,
            TrialAmount = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SubscriptionCreateResponse
        {
            Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
            Customer = new()
            {
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
            },
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PaymentID = "payment_id",
            PaymentMethodRequired = true,
            RecurringPreTaxAmount = 0,
            SubscriptionID = "subscription_id",
            ClientSecret = "client_secret",
            DiscountID = "discount_id",
            DiscountIds = ["string"],
            ExpiresOn = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            OneTimeProductCart =
            [
                new()
                {
                    ProductID = "product_id",
                    Quantity = 0,
                    Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                },
            ],
            PaymentLink = "payment_link",
            TrialAmount = 0,
        };

        SubscriptionCreateResponse copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class OneTimeProductCartTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new OneTimeProductCart
        {
            ProductID = "product_id",
            Quantity = 0,
            Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
        };

        string expectedProductID = "product_id";
        int expectedQuantity = 0;
        List<AddonCartResponseItem> expectedAddons = [new() { AddonID = "addon_id", Quantity = 0 }];

        Assert.Equal(expectedProductID, model.ProductID);
        Assert.Equal(expectedQuantity, model.Quantity);
        Assert.NotNull(model.Addons);
        Assert.Equal(expectedAddons.Count, model.Addons.Count);
        for (int i = 0; i < expectedAddons.Count; i++)
        {
            Assert.Equal(expectedAddons[i], model.Addons[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new OneTimeProductCart
        {
            ProductID = "product_id",
            Quantity = 0,
            Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<OneTimeProductCart>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new OneTimeProductCart
        {
            ProductID = "product_id",
            Quantity = 0,
            Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<OneTimeProductCart>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedProductID = "product_id";
        int expectedQuantity = 0;
        List<AddonCartResponseItem> expectedAddons = [new() { AddonID = "addon_id", Quantity = 0 }];

        Assert.Equal(expectedProductID, deserialized.ProductID);
        Assert.Equal(expectedQuantity, deserialized.Quantity);
        Assert.NotNull(deserialized.Addons);
        Assert.Equal(expectedAddons.Count, deserialized.Addons.Count);
        for (int i = 0; i < expectedAddons.Count; i++)
        {
            Assert.Equal(expectedAddons[i], deserialized.Addons[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new OneTimeProductCart
        {
            ProductID = "product_id",
            Quantity = 0,
            Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new OneTimeProductCart { ProductID = "product_id", Quantity = 0 };

        Assert.Null(model.Addons);
        Assert.False(model.RawData.ContainsKey("addons"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new OneTimeProductCart { ProductID = "product_id", Quantity = 0 };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new OneTimeProductCart
        {
            ProductID = "product_id",
            Quantity = 0,

            // Null should be interpreted as omitted for these properties
            Addons = null,
        };

        Assert.Null(model.Addons);
        Assert.False(model.RawData.ContainsKey("addons"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new OneTimeProductCart
        {
            ProductID = "product_id",
            Quantity = 0,

            // Null should be interpreted as omitted for these properties
            Addons = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new OneTimeProductCart
        {
            ProductID = "product_id",
            Quantity = 0,
            Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
        };

        OneTimeProductCart copied = new(model);

        Assert.Equal(model, copied);
    }
}
