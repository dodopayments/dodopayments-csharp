using System;
using System.Collections.Generic;
using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.Discounts;
using DodoPayments.Client.Models.Misc;
using DodoPayments.Client.Models.Webhooks;

namespace DodoPayments.Client.Tests.Models.Webhooks;

public class DiscountUpdatedWebhookEventTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new DiscountUpdatedWebhookEvent
        {
            BusinessID = "business_id",
            Data = new()
            {
                Amount = 0,
                BusinessID = "business_id",
                Code = "code",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerEligibility = DiscountCustomerEligibility.Any,
                DiscountID = "discount_id",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PreserveOnPlanChange = true,
                RestrictedTo = ["string"],
                TimesUsed = 0,
                Type = DiscountType.Flat,
                CurrencyOptions =
                [
                    new()
                    {
                        Currency = Currency.Aed,
                        IsDefault = true,
                        MinimumSubtotal = 0,
                        MaxAmountPossible = 0,
                    },
                ],
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Name = "name",
                PerCustomerUsageLimit = 0,
                StartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SubscriptionCycles = 0,
                TimesReserved = 0,
                UsageLimit = 0,
                DeletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string expectedBusinessID = "business_id";
        DiscountUpdatedWebhookEventData expectedData = new()
        {
            Amount = 0,
            BusinessID = "business_id",
            Code = "code",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerEligibility = DiscountCustomerEligibility.Any,
            DiscountID = "discount_id",
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PreserveOnPlanChange = true,
            RestrictedTo = ["string"],
            TimesUsed = 0,
            Type = DiscountType.Flat,
            CurrencyOptions =
            [
                new()
                {
                    Currency = Currency.Aed,
                    IsDefault = true,
                    MinimumSubtotal = 0,
                    MaxAmountPossible = 0,
                },
            ],
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Name = "name",
            PerCustomerUsageLimit = 0,
            StartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SubscriptionCycles = 0,
            TimesReserved = 0,
            UsageLimit = 0,
            DeletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        DateTimeOffset expectedTimestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        JsonElement expectedType = JsonSerializer.SerializeToElement("discount.updated");

        Assert.Equal(expectedBusinessID, model.BusinessID);
        Assert.Equal(expectedData, model.Data);
        Assert.Equal(expectedTimestamp, model.Timestamp);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new DiscountUpdatedWebhookEvent
        {
            BusinessID = "business_id",
            Data = new()
            {
                Amount = 0,
                BusinessID = "business_id",
                Code = "code",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerEligibility = DiscountCustomerEligibility.Any,
                DiscountID = "discount_id",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PreserveOnPlanChange = true,
                RestrictedTo = ["string"],
                TimesUsed = 0,
                Type = DiscountType.Flat,
                CurrencyOptions =
                [
                    new()
                    {
                        Currency = Currency.Aed,
                        IsDefault = true,
                        MinimumSubtotal = 0,
                        MaxAmountPossible = 0,
                    },
                ],
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Name = "name",
                PerCustomerUsageLimit = 0,
                StartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SubscriptionCycles = 0,
                TimesReserved = 0,
                UsageLimit = 0,
                DeletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<DiscountUpdatedWebhookEvent>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new DiscountUpdatedWebhookEvent
        {
            BusinessID = "business_id",
            Data = new()
            {
                Amount = 0,
                BusinessID = "business_id",
                Code = "code",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerEligibility = DiscountCustomerEligibility.Any,
                DiscountID = "discount_id",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PreserveOnPlanChange = true,
                RestrictedTo = ["string"],
                TimesUsed = 0,
                Type = DiscountType.Flat,
                CurrencyOptions =
                [
                    new()
                    {
                        Currency = Currency.Aed,
                        IsDefault = true,
                        MinimumSubtotal = 0,
                        MaxAmountPossible = 0,
                    },
                ],
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Name = "name",
                PerCustomerUsageLimit = 0,
                StartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SubscriptionCycles = 0,
                TimesReserved = 0,
                UsageLimit = 0,
                DeletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<DiscountUpdatedWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedBusinessID = "business_id";
        DiscountUpdatedWebhookEventData expectedData = new()
        {
            Amount = 0,
            BusinessID = "business_id",
            Code = "code",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerEligibility = DiscountCustomerEligibility.Any,
            DiscountID = "discount_id",
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PreserveOnPlanChange = true,
            RestrictedTo = ["string"],
            TimesUsed = 0,
            Type = DiscountType.Flat,
            CurrencyOptions =
            [
                new()
                {
                    Currency = Currency.Aed,
                    IsDefault = true,
                    MinimumSubtotal = 0,
                    MaxAmountPossible = 0,
                },
            ],
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Name = "name",
            PerCustomerUsageLimit = 0,
            StartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SubscriptionCycles = 0,
            TimesReserved = 0,
            UsageLimit = 0,
            DeletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        DateTimeOffset expectedTimestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        JsonElement expectedType = JsonSerializer.SerializeToElement("discount.updated");

        Assert.Equal(expectedBusinessID, deserialized.BusinessID);
        Assert.Equal(expectedData, deserialized.Data);
        Assert.Equal(expectedTimestamp, deserialized.Timestamp);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new DiscountUpdatedWebhookEvent
        {
            BusinessID = "business_id",
            Data = new()
            {
                Amount = 0,
                BusinessID = "business_id",
                Code = "code",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerEligibility = DiscountCustomerEligibility.Any,
                DiscountID = "discount_id",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PreserveOnPlanChange = true,
                RestrictedTo = ["string"],
                TimesUsed = 0,
                Type = DiscountType.Flat,
                CurrencyOptions =
                [
                    new()
                    {
                        Currency = Currency.Aed,
                        IsDefault = true,
                        MinimumSubtotal = 0,
                        MaxAmountPossible = 0,
                    },
                ],
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Name = "name",
                PerCustomerUsageLimit = 0,
                StartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SubscriptionCycles = 0,
                TimesReserved = 0,
                UsageLimit = 0,
                DeletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new DiscountUpdatedWebhookEvent
        {
            BusinessID = "business_id",
            Data = new()
            {
                Amount = 0,
                BusinessID = "business_id",
                Code = "code",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerEligibility = DiscountCustomerEligibility.Any,
                DiscountID = "discount_id",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PreserveOnPlanChange = true,
                RestrictedTo = ["string"],
                TimesUsed = 0,
                Type = DiscountType.Flat,
                CurrencyOptions =
                [
                    new()
                    {
                        Currency = Currency.Aed,
                        IsDefault = true,
                        MinimumSubtotal = 0,
                        MaxAmountPossible = 0,
                    },
                ],
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Name = "name",
                PerCustomerUsageLimit = 0,
                StartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SubscriptionCycles = 0,
                TimesReserved = 0,
                UsageLimit = 0,
                DeletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        DiscountUpdatedWebhookEvent copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class DiscountUpdatedWebhookEventDataTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new DiscountUpdatedWebhookEventData
        {
            Amount = 0,
            BusinessID = "business_id",
            Code = "code",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerEligibility = DiscountCustomerEligibility.Any,
            DiscountID = "discount_id",
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PreserveOnPlanChange = true,
            RestrictedTo = ["string"],
            TimesUsed = 0,
            Type = DiscountType.Flat,
            CurrencyOptions =
            [
                new()
                {
                    Currency = Currency.Aed,
                    IsDefault = true,
                    MinimumSubtotal = 0,
                    MaxAmountPossible = 0,
                },
            ],
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Name = "name",
            PerCustomerUsageLimit = 0,
            StartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SubscriptionCycles = 0,
            TimesReserved = 0,
            UsageLimit = 0,
            DeletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        int expectedAmount = 0;
        string expectedBusinessID = "business_id";
        string expectedCode = "code";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, DiscountCustomerEligibility> expectedCustomerEligibility =
            DiscountCustomerEligibility.Any;
        string expectedDiscountID = "discount_id";
        Dictionary<string, MetadataItem> expectedMetadata = new() { { "foo", "string" } };
        bool expectedPreserveOnPlanChange = true;
        List<string> expectedRestrictedTo = ["string"];
        int expectedTimesUsed = 0;
        ApiEnum<string, DiscountType> expectedType = DiscountType.Flat;
        List<DiscountCurrencyOption> expectedCurrencyOptions =
        [
            new()
            {
                Currency = Currency.Aed,
                IsDefault = true,
                MinimumSubtotal = 0,
                MaxAmountPossible = 0,
            },
        ];
        DateTimeOffset expectedExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedName = "name";
        int expectedPerCustomerUsageLimit = 0;
        DateTimeOffset expectedStartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        int expectedSubscriptionCycles = 0;
        int expectedTimesReserved = 0;
        int expectedUsageLimit = 0;
        DateTimeOffset expectedDeletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");

        Assert.Equal(expectedAmount, model.Amount);
        Assert.Equal(expectedBusinessID, model.BusinessID);
        Assert.Equal(expectedCode, model.Code);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedCustomerEligibility, model.CustomerEligibility);
        Assert.Equal(expectedDiscountID, model.DiscountID);
        Assert.Equal(expectedMetadata.Count, model.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(model.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.Metadata[item.Key]);
        }
        Assert.Equal(expectedPreserveOnPlanChange, model.PreserveOnPlanChange);
        Assert.Equal(expectedRestrictedTo.Count, model.RestrictedTo.Count);
        for (int i = 0; i < expectedRestrictedTo.Count; i++)
        {
            Assert.Equal(expectedRestrictedTo[i], model.RestrictedTo[i]);
        }
        Assert.Equal(expectedTimesUsed, model.TimesUsed);
        Assert.Equal(expectedType, model.Type);
        Assert.NotNull(model.CurrencyOptions);
        Assert.Equal(expectedCurrencyOptions.Count, model.CurrencyOptions.Count);
        for (int i = 0; i < expectedCurrencyOptions.Count; i++)
        {
            Assert.Equal(expectedCurrencyOptions[i], model.CurrencyOptions[i]);
        }
        Assert.Equal(expectedExpiresAt, model.ExpiresAt);
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedPerCustomerUsageLimit, model.PerCustomerUsageLimit);
        Assert.Equal(expectedStartsAt, model.StartsAt);
        Assert.Equal(expectedSubscriptionCycles, model.SubscriptionCycles);
        Assert.Equal(expectedTimesReserved, model.TimesReserved);
        Assert.Equal(expectedUsageLimit, model.UsageLimit);
        Assert.Equal(expectedDeletedAt, model.DeletedAt);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new DiscountUpdatedWebhookEventData
        {
            Amount = 0,
            BusinessID = "business_id",
            Code = "code",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerEligibility = DiscountCustomerEligibility.Any,
            DiscountID = "discount_id",
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PreserveOnPlanChange = true,
            RestrictedTo = ["string"],
            TimesUsed = 0,
            Type = DiscountType.Flat,
            CurrencyOptions =
            [
                new()
                {
                    Currency = Currency.Aed,
                    IsDefault = true,
                    MinimumSubtotal = 0,
                    MaxAmountPossible = 0,
                },
            ],
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Name = "name",
            PerCustomerUsageLimit = 0,
            StartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SubscriptionCycles = 0,
            TimesReserved = 0,
            UsageLimit = 0,
            DeletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<DiscountUpdatedWebhookEventData>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new DiscountUpdatedWebhookEventData
        {
            Amount = 0,
            BusinessID = "business_id",
            Code = "code",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerEligibility = DiscountCustomerEligibility.Any,
            DiscountID = "discount_id",
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PreserveOnPlanChange = true,
            RestrictedTo = ["string"],
            TimesUsed = 0,
            Type = DiscountType.Flat,
            CurrencyOptions =
            [
                new()
                {
                    Currency = Currency.Aed,
                    IsDefault = true,
                    MinimumSubtotal = 0,
                    MaxAmountPossible = 0,
                },
            ],
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Name = "name",
            PerCustomerUsageLimit = 0,
            StartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SubscriptionCycles = 0,
            TimesReserved = 0,
            UsageLimit = 0,
            DeletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<DiscountUpdatedWebhookEventData>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        int expectedAmount = 0;
        string expectedBusinessID = "business_id";
        string expectedCode = "code";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, DiscountCustomerEligibility> expectedCustomerEligibility =
            DiscountCustomerEligibility.Any;
        string expectedDiscountID = "discount_id";
        Dictionary<string, MetadataItem> expectedMetadata = new() { { "foo", "string" } };
        bool expectedPreserveOnPlanChange = true;
        List<string> expectedRestrictedTo = ["string"];
        int expectedTimesUsed = 0;
        ApiEnum<string, DiscountType> expectedType = DiscountType.Flat;
        List<DiscountCurrencyOption> expectedCurrencyOptions =
        [
            new()
            {
                Currency = Currency.Aed,
                IsDefault = true,
                MinimumSubtotal = 0,
                MaxAmountPossible = 0,
            },
        ];
        DateTimeOffset expectedExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedName = "name";
        int expectedPerCustomerUsageLimit = 0;
        DateTimeOffset expectedStartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        int expectedSubscriptionCycles = 0;
        int expectedTimesReserved = 0;
        int expectedUsageLimit = 0;
        DateTimeOffset expectedDeletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");

        Assert.Equal(expectedAmount, deserialized.Amount);
        Assert.Equal(expectedBusinessID, deserialized.BusinessID);
        Assert.Equal(expectedCode, deserialized.Code);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedCustomerEligibility, deserialized.CustomerEligibility);
        Assert.Equal(expectedDiscountID, deserialized.DiscountID);
        Assert.Equal(expectedMetadata.Count, deserialized.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(deserialized.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.Metadata[item.Key]);
        }
        Assert.Equal(expectedPreserveOnPlanChange, deserialized.PreserveOnPlanChange);
        Assert.Equal(expectedRestrictedTo.Count, deserialized.RestrictedTo.Count);
        for (int i = 0; i < expectedRestrictedTo.Count; i++)
        {
            Assert.Equal(expectedRestrictedTo[i], deserialized.RestrictedTo[i]);
        }
        Assert.Equal(expectedTimesUsed, deserialized.TimesUsed);
        Assert.Equal(expectedType, deserialized.Type);
        Assert.NotNull(deserialized.CurrencyOptions);
        Assert.Equal(expectedCurrencyOptions.Count, deserialized.CurrencyOptions.Count);
        for (int i = 0; i < expectedCurrencyOptions.Count; i++)
        {
            Assert.Equal(expectedCurrencyOptions[i], deserialized.CurrencyOptions[i]);
        }
        Assert.Equal(expectedExpiresAt, deserialized.ExpiresAt);
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedPerCustomerUsageLimit, deserialized.PerCustomerUsageLimit);
        Assert.Equal(expectedStartsAt, deserialized.StartsAt);
        Assert.Equal(expectedSubscriptionCycles, deserialized.SubscriptionCycles);
        Assert.Equal(expectedTimesReserved, deserialized.TimesReserved);
        Assert.Equal(expectedUsageLimit, deserialized.UsageLimit);
        Assert.Equal(expectedDeletedAt, deserialized.DeletedAt);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new DiscountUpdatedWebhookEventData
        {
            Amount = 0,
            BusinessID = "business_id",
            Code = "code",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerEligibility = DiscountCustomerEligibility.Any,
            DiscountID = "discount_id",
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PreserveOnPlanChange = true,
            RestrictedTo = ["string"],
            TimesUsed = 0,
            Type = DiscountType.Flat,
            CurrencyOptions =
            [
                new()
                {
                    Currency = Currency.Aed,
                    IsDefault = true,
                    MinimumSubtotal = 0,
                    MaxAmountPossible = 0,
                },
            ],
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Name = "name",
            PerCustomerUsageLimit = 0,
            StartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SubscriptionCycles = 0,
            TimesReserved = 0,
            UsageLimit = 0,
            DeletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new DiscountUpdatedWebhookEventData
        {
            Amount = 0,
            BusinessID = "business_id",
            Code = "code",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerEligibility = DiscountCustomerEligibility.Any,
            DiscountID = "discount_id",
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PreserveOnPlanChange = true,
            RestrictedTo = ["string"],
            TimesUsed = 0,
            Type = DiscountType.Flat,
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Name = "name",
            PerCustomerUsageLimit = 0,
            StartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SubscriptionCycles = 0,
            TimesReserved = 0,
            UsageLimit = 0,
            DeletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        Assert.Null(model.CurrencyOptions);
        Assert.False(model.RawData.ContainsKey("currency_options"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new DiscountUpdatedWebhookEventData
        {
            Amount = 0,
            BusinessID = "business_id",
            Code = "code",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerEligibility = DiscountCustomerEligibility.Any,
            DiscountID = "discount_id",
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PreserveOnPlanChange = true,
            RestrictedTo = ["string"],
            TimesUsed = 0,
            Type = DiscountType.Flat,
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Name = "name",
            PerCustomerUsageLimit = 0,
            StartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SubscriptionCycles = 0,
            TimesReserved = 0,
            UsageLimit = 0,
            DeletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new DiscountUpdatedWebhookEventData
        {
            Amount = 0,
            BusinessID = "business_id",
            Code = "code",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerEligibility = DiscountCustomerEligibility.Any,
            DiscountID = "discount_id",
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PreserveOnPlanChange = true,
            RestrictedTo = ["string"],
            TimesUsed = 0,
            Type = DiscountType.Flat,
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Name = "name",
            PerCustomerUsageLimit = 0,
            StartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SubscriptionCycles = 0,
            TimesReserved = 0,
            UsageLimit = 0,
            DeletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),

            // Null should be interpreted as omitted for these properties
            CurrencyOptions = null,
        };

        Assert.Null(model.CurrencyOptions);
        Assert.False(model.RawData.ContainsKey("currency_options"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new DiscountUpdatedWebhookEventData
        {
            Amount = 0,
            BusinessID = "business_id",
            Code = "code",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerEligibility = DiscountCustomerEligibility.Any,
            DiscountID = "discount_id",
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PreserveOnPlanChange = true,
            RestrictedTo = ["string"],
            TimesUsed = 0,
            Type = DiscountType.Flat,
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Name = "name",
            PerCustomerUsageLimit = 0,
            StartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SubscriptionCycles = 0,
            TimesReserved = 0,
            UsageLimit = 0,
            DeletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),

            // Null should be interpreted as omitted for these properties
            CurrencyOptions = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new DiscountUpdatedWebhookEventData
        {
            Amount = 0,
            BusinessID = "business_id",
            Code = "code",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerEligibility = DiscountCustomerEligibility.Any,
            DiscountID = "discount_id",
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PreserveOnPlanChange = true,
            RestrictedTo = ["string"],
            TimesUsed = 0,
            Type = DiscountType.Flat,
            CurrencyOptions =
            [
                new()
                {
                    Currency = Currency.Aed,
                    IsDefault = true,
                    MinimumSubtotal = 0,
                    MaxAmountPossible = 0,
                },
            ],
        };

        Assert.Null(model.ExpiresAt);
        Assert.False(model.RawData.ContainsKey("expires_at"));
        Assert.Null(model.Name);
        Assert.False(model.RawData.ContainsKey("name"));
        Assert.Null(model.PerCustomerUsageLimit);
        Assert.False(model.RawData.ContainsKey("per_customer_usage_limit"));
        Assert.Null(model.StartsAt);
        Assert.False(model.RawData.ContainsKey("starts_at"));
        Assert.Null(model.SubscriptionCycles);
        Assert.False(model.RawData.ContainsKey("subscription_cycles"));
        Assert.Null(model.TimesReserved);
        Assert.False(model.RawData.ContainsKey("times_reserved"));
        Assert.Null(model.UsageLimit);
        Assert.False(model.RawData.ContainsKey("usage_limit"));
        Assert.Null(model.DeletedAt);
        Assert.False(model.RawData.ContainsKey("deleted_at"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new DiscountUpdatedWebhookEventData
        {
            Amount = 0,
            BusinessID = "business_id",
            Code = "code",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerEligibility = DiscountCustomerEligibility.Any,
            DiscountID = "discount_id",
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PreserveOnPlanChange = true,
            RestrictedTo = ["string"],
            TimesUsed = 0,
            Type = DiscountType.Flat,
            CurrencyOptions =
            [
                new()
                {
                    Currency = Currency.Aed,
                    IsDefault = true,
                    MinimumSubtotal = 0,
                    MaxAmountPossible = 0,
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new DiscountUpdatedWebhookEventData
        {
            Amount = 0,
            BusinessID = "business_id",
            Code = "code",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerEligibility = DiscountCustomerEligibility.Any,
            DiscountID = "discount_id",
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PreserveOnPlanChange = true,
            RestrictedTo = ["string"],
            TimesUsed = 0,
            Type = DiscountType.Flat,
            CurrencyOptions =
            [
                new()
                {
                    Currency = Currency.Aed,
                    IsDefault = true,
                    MinimumSubtotal = 0,
                    MaxAmountPossible = 0,
                },
            ],

            ExpiresAt = null,
            Name = null,
            PerCustomerUsageLimit = null,
            StartsAt = null,
            SubscriptionCycles = null,
            TimesReserved = null,
            UsageLimit = null,
            DeletedAt = null,
        };

        Assert.Null(model.ExpiresAt);
        Assert.True(model.RawData.ContainsKey("expires_at"));
        Assert.Null(model.Name);
        Assert.True(model.RawData.ContainsKey("name"));
        Assert.Null(model.PerCustomerUsageLimit);
        Assert.True(model.RawData.ContainsKey("per_customer_usage_limit"));
        Assert.Null(model.StartsAt);
        Assert.True(model.RawData.ContainsKey("starts_at"));
        Assert.Null(model.SubscriptionCycles);
        Assert.True(model.RawData.ContainsKey("subscription_cycles"));
        Assert.Null(model.TimesReserved);
        Assert.True(model.RawData.ContainsKey("times_reserved"));
        Assert.Null(model.UsageLimit);
        Assert.True(model.RawData.ContainsKey("usage_limit"));
        Assert.Null(model.DeletedAt);
        Assert.True(model.RawData.ContainsKey("deleted_at"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new DiscountUpdatedWebhookEventData
        {
            Amount = 0,
            BusinessID = "business_id",
            Code = "code",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerEligibility = DiscountCustomerEligibility.Any,
            DiscountID = "discount_id",
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PreserveOnPlanChange = true,
            RestrictedTo = ["string"],
            TimesUsed = 0,
            Type = DiscountType.Flat,
            CurrencyOptions =
            [
                new()
                {
                    Currency = Currency.Aed,
                    IsDefault = true,
                    MinimumSubtotal = 0,
                    MaxAmountPossible = 0,
                },
            ],

            ExpiresAt = null,
            Name = null,
            PerCustomerUsageLimit = null,
            StartsAt = null,
            SubscriptionCycles = null,
            TimesReserved = null,
            UsageLimit = null,
            DeletedAt = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new DiscountUpdatedWebhookEventData
        {
            Amount = 0,
            BusinessID = "business_id",
            Code = "code",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CustomerEligibility = DiscountCustomerEligibility.Any,
            DiscountID = "discount_id",
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            PreserveOnPlanChange = true,
            RestrictedTo = ["string"],
            TimesUsed = 0,
            Type = DiscountType.Flat,
            CurrencyOptions =
            [
                new()
                {
                    Currency = Currency.Aed,
                    IsDefault = true,
                    MinimumSubtotal = 0,
                    MaxAmountPossible = 0,
                },
            ],
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Name = "name",
            PerCustomerUsageLimit = 0,
            StartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            SubscriptionCycles = 0,
            TimesReserved = 0,
            UsageLimit = 0,
            DeletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        DiscountUpdatedWebhookEventData copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class DiscountUpdatedWebhookEventDataIntersectionMember1Test : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new DiscountUpdatedWebhookEventDataIntersectionMember1
        {
            DeletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        DateTimeOffset expectedDeletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");

        Assert.Equal(expectedDeletedAt, model.DeletedAt);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new DiscountUpdatedWebhookEventDataIntersectionMember1
        {
            DeletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<DiscountUpdatedWebhookEventDataIntersectionMember1>(
                json,
                ModelBase.SerializerOptions
            );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new DiscountUpdatedWebhookEventDataIntersectionMember1
        {
            DeletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized =
            JsonSerializer.Deserialize<DiscountUpdatedWebhookEventDataIntersectionMember1>(
                element,
                ModelBase.SerializerOptions
            );
        Assert.NotNull(deserialized);

        DateTimeOffset expectedDeletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");

        Assert.Equal(expectedDeletedAt, deserialized.DeletedAt);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new DiscountUpdatedWebhookEventDataIntersectionMember1
        {
            DeletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new DiscountUpdatedWebhookEventDataIntersectionMember1 { };

        Assert.Null(model.DeletedAt);
        Assert.False(model.RawData.ContainsKey("deleted_at"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new DiscountUpdatedWebhookEventDataIntersectionMember1 { };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new DiscountUpdatedWebhookEventDataIntersectionMember1 { DeletedAt = null };

        Assert.Null(model.DeletedAt);
        Assert.True(model.RawData.ContainsKey("deleted_at"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new DiscountUpdatedWebhookEventDataIntersectionMember1 { DeletedAt = null };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new DiscountUpdatedWebhookEventDataIntersectionMember1
        {
            DeletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        DiscountUpdatedWebhookEventDataIntersectionMember1 copied = new(model);

        Assert.Equal(model, copied);
    }
}
