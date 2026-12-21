using System.Collections.Generic;
using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.Misc;
using DodoPayments.Client.Models.Products;
using Subscriptions = DodoPayments.Client.Models.Subscriptions;

namespace DodoPayments.Client.Tests.Models.Products;

public class PriceTest : TestBase
{
    [Fact]
    public void OneTimeValidationWorks()
    {
        Price value = new OneTimePrice()
        {
            Currency = Currency.Aed,
            PriceValue = 0,
            Discount = 0,
            DiscountBps = 0,
            PayWhatYouWant = true,
            PurchasingPowerParity = true,
            SuggestedPrice = 0,
            TaxInclusive = true,
        };
        value.Validate();
    }

    [Fact]
    public void RecurringValidationWorks()
    {
        Price value = new RecurringPrice()
        {
            Currency = Currency.Aed,
            PaymentFrequencyCount = 0,
            PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
            Price = 0,
            SubscriptionPeriodCount = 0,
            SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
            Discount = 0,
            DiscountBps = 0,
            PurchasingPowerParity = true,
            TaxInclusive = true,
            TrialAmount = 0,
            TrialApplyDiscounts = true,
            TrialPaymentMethodOptional = true,
            TrialPeriodDays = 0,
            ZeroAmountPaymentMethodOptional = true,
        };
        value.Validate();
    }

    [Fact]
    public void UsageBasedValidationWorks()
    {
        Price value = new UsageBasedPrice()
        {
            Currency = Currency.Aed,
            FixedPrice = 0,
            PaymentFrequencyCount = 0,
            PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
            SubscriptionPeriodCount = 0,
            SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
            Discount = 0,
            DiscountBps = 0,
            Meters =
            [
                new()
                {
                    MeterID = "meter_id",
                    CreditEntitlementID = "credit_entitlement_id",
                    Description = "description",
                    FreeThreshold = 0,
                    MeasurementUnit = "measurement_unit",
                    MeterUnitsPerCredit = "meter_units_per_credit",
                    Name = "name",
                    PricePerUnit = "10.50",
                },
            ],
            PurchasingPowerParity = true,
            TaxInclusive = true,
            UsageThresholdAmount = 0,
            UsageThresholdFailureAction = Subscriptions::UsageThresholdFailureAction.Hold,
        };
        value.Validate();
    }

    [Fact]
    public void OneTimeSerializationRoundtripWorks()
    {
        Price value = new OneTimePrice()
        {
            Currency = Currency.Aed,
            PriceValue = 0,
            Discount = 0,
            DiscountBps = 0,
            PayWhatYouWant = true,
            PurchasingPowerParity = true,
            SuggestedPrice = 0,
            TaxInclusive = true,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Price>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void RecurringSerializationRoundtripWorks()
    {
        Price value = new RecurringPrice()
        {
            Currency = Currency.Aed,
            PaymentFrequencyCount = 0,
            PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
            Price = 0,
            SubscriptionPeriodCount = 0,
            SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
            Discount = 0,
            DiscountBps = 0,
            PurchasingPowerParity = true,
            TaxInclusive = true,
            TrialAmount = 0,
            TrialApplyDiscounts = true,
            TrialPaymentMethodOptional = true,
            TrialPeriodDays = 0,
            ZeroAmountPaymentMethodOptional = true,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Price>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UsageBasedSerializationRoundtripWorks()
    {
        Price value = new UsageBasedPrice()
        {
            Currency = Currency.Aed,
            FixedPrice = 0,
            PaymentFrequencyCount = 0,
            PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
            SubscriptionPeriodCount = 0,
            SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
            Discount = 0,
            DiscountBps = 0,
            Meters =
            [
                new()
                {
                    MeterID = "meter_id",
                    CreditEntitlementID = "credit_entitlement_id",
                    Description = "description",
                    FreeThreshold = 0,
                    MeasurementUnit = "measurement_unit",
                    MeterUnitsPerCredit = "meter_units_per_credit",
                    Name = "name",
                    PricePerUnit = "10.50",
                },
            ],
            PurchasingPowerParity = true,
            TaxInclusive = true,
            UsageThresholdAmount = 0,
            UsageThresholdFailureAction = Subscriptions::UsageThresholdFailureAction.Hold,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Price>(element, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class OneTimePriceTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new OneTimePrice
        {
            Currency = Currency.Aed,
            PriceValue = 0,
            Discount = 0,
            DiscountBps = 0,
            PayWhatYouWant = true,
            PurchasingPowerParity = true,
            SuggestedPrice = 0,
            TaxInclusive = true,
        };

        ApiEnum<string, Currency> expectedCurrency = Currency.Aed;
        int expectedPriceValue = 0;
        JsonElement expectedType = JsonSerializer.SerializeToElement("one_time_price");
        long expectedDiscount = 0;
        int expectedDiscountBps = 0;
        bool expectedPayWhatYouWant = true;
        bool expectedPurchasingPowerParity = true;
        int expectedSuggestedPrice = 0;
        bool expectedTaxInclusive = true;

        Assert.Equal(expectedCurrency, model.Currency);
        Assert.Equal(expectedPriceValue, model.PriceValue);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
        Assert.Equal(expectedDiscount, model.Discount);
        Assert.Equal(expectedDiscountBps, model.DiscountBps);
        Assert.Equal(expectedPayWhatYouWant, model.PayWhatYouWant);
        Assert.Equal(expectedPurchasingPowerParity, model.PurchasingPowerParity);
        Assert.Equal(expectedSuggestedPrice, model.SuggestedPrice);
        Assert.Equal(expectedTaxInclusive, model.TaxInclusive);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new OneTimePrice
        {
            Currency = Currency.Aed,
            PriceValue = 0,
            Discount = 0,
            DiscountBps = 0,
            PayWhatYouWant = true,
            PurchasingPowerParity = true,
            SuggestedPrice = 0,
            TaxInclusive = true,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<OneTimePrice>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new OneTimePrice
        {
            Currency = Currency.Aed,
            PriceValue = 0,
            Discount = 0,
            DiscountBps = 0,
            PayWhatYouWant = true,
            PurchasingPowerParity = true,
            SuggestedPrice = 0,
            TaxInclusive = true,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<OneTimePrice>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        ApiEnum<string, Currency> expectedCurrency = Currency.Aed;
        int expectedPriceValue = 0;
        JsonElement expectedType = JsonSerializer.SerializeToElement("one_time_price");
        long expectedDiscount = 0;
        int expectedDiscountBps = 0;
        bool expectedPayWhatYouWant = true;
        bool expectedPurchasingPowerParity = true;
        int expectedSuggestedPrice = 0;
        bool expectedTaxInclusive = true;

        Assert.Equal(expectedCurrency, deserialized.Currency);
        Assert.Equal(expectedPriceValue, deserialized.PriceValue);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
        Assert.Equal(expectedDiscount, deserialized.Discount);
        Assert.Equal(expectedDiscountBps, deserialized.DiscountBps);
        Assert.Equal(expectedPayWhatYouWant, deserialized.PayWhatYouWant);
        Assert.Equal(expectedPurchasingPowerParity, deserialized.PurchasingPowerParity);
        Assert.Equal(expectedSuggestedPrice, deserialized.SuggestedPrice);
        Assert.Equal(expectedTaxInclusive, deserialized.TaxInclusive);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new OneTimePrice
        {
            Currency = Currency.Aed,
            PriceValue = 0,
            Discount = 0,
            DiscountBps = 0,
            PayWhatYouWant = true,
            PurchasingPowerParity = true,
            SuggestedPrice = 0,
            TaxInclusive = true,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new OneTimePrice
        {
            Currency = Currency.Aed,
            PriceValue = 0,
            DiscountBps = 0,
            SuggestedPrice = 0,
            TaxInclusive = true,
        };

        Assert.Null(model.Discount);
        Assert.False(model.RawData.ContainsKey("discount"));
        Assert.Null(model.PayWhatYouWant);
        Assert.False(model.RawData.ContainsKey("pay_what_you_want"));
        Assert.Null(model.PurchasingPowerParity);
        Assert.False(model.RawData.ContainsKey("purchasing_power_parity"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new OneTimePrice
        {
            Currency = Currency.Aed,
            PriceValue = 0,
            DiscountBps = 0,
            SuggestedPrice = 0,
            TaxInclusive = true,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new OneTimePrice
        {
            Currency = Currency.Aed,
            PriceValue = 0,
            DiscountBps = 0,
            SuggestedPrice = 0,
            TaxInclusive = true,

            // Null should be interpreted as omitted for these properties
            Discount = null,
            PayWhatYouWant = null,
            PurchasingPowerParity = null,
        };

        Assert.Null(model.Discount);
        Assert.False(model.RawData.ContainsKey("discount"));
        Assert.Null(model.PayWhatYouWant);
        Assert.False(model.RawData.ContainsKey("pay_what_you_want"));
        Assert.Null(model.PurchasingPowerParity);
        Assert.False(model.RawData.ContainsKey("purchasing_power_parity"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new OneTimePrice
        {
            Currency = Currency.Aed,
            PriceValue = 0,
            DiscountBps = 0,
            SuggestedPrice = 0,
            TaxInclusive = true,

            // Null should be interpreted as omitted for these properties
            Discount = null,
            PayWhatYouWant = null,
            PurchasingPowerParity = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new OneTimePrice
        {
            Currency = Currency.Aed,
            PriceValue = 0,
            Discount = 0,
            PayWhatYouWant = true,
            PurchasingPowerParity = true,
        };

        Assert.Null(model.DiscountBps);
        Assert.False(model.RawData.ContainsKey("discount_bps"));
        Assert.Null(model.SuggestedPrice);
        Assert.False(model.RawData.ContainsKey("suggested_price"));
        Assert.Null(model.TaxInclusive);
        Assert.False(model.RawData.ContainsKey("tax_inclusive"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new OneTimePrice
        {
            Currency = Currency.Aed,
            PriceValue = 0,
            Discount = 0,
            PayWhatYouWant = true,
            PurchasingPowerParity = true,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new OneTimePrice
        {
            Currency = Currency.Aed,
            PriceValue = 0,
            Discount = 0,
            PayWhatYouWant = true,
            PurchasingPowerParity = true,

            DiscountBps = null,
            SuggestedPrice = null,
            TaxInclusive = null,
        };

        Assert.Null(model.DiscountBps);
        Assert.True(model.RawData.ContainsKey("discount_bps"));
        Assert.Null(model.SuggestedPrice);
        Assert.True(model.RawData.ContainsKey("suggested_price"));
        Assert.Null(model.TaxInclusive);
        Assert.True(model.RawData.ContainsKey("tax_inclusive"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new OneTimePrice
        {
            Currency = Currency.Aed,
            PriceValue = 0,
            Discount = 0,
            PayWhatYouWant = true,
            PurchasingPowerParity = true,

            DiscountBps = null,
            SuggestedPrice = null,
            TaxInclusive = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new OneTimePrice
        {
            Currency = Currency.Aed,
            PriceValue = 0,
            Discount = 0,
            DiscountBps = 0,
            PayWhatYouWant = true,
            PurchasingPowerParity = true,
            SuggestedPrice = 0,
            TaxInclusive = true,
        };

        OneTimePrice copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class RecurringPriceTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new RecurringPrice
        {
            Currency = Currency.Aed,
            PaymentFrequencyCount = 0,
            PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
            Price = 0,
            SubscriptionPeriodCount = 0,
            SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
            Discount = 0,
            DiscountBps = 0,
            PurchasingPowerParity = true,
            TaxInclusive = true,
            TrialAmount = 0,
            TrialApplyDiscounts = true,
            TrialPaymentMethodOptional = true,
            TrialPeriodDays = 0,
            ZeroAmountPaymentMethodOptional = true,
        };

        ApiEnum<string, Currency> expectedCurrency = Currency.Aed;
        int expectedPaymentFrequencyCount = 0;
        ApiEnum<string, Subscriptions::TimeInterval> expectedPaymentFrequencyInterval =
            Subscriptions::TimeInterval.Day;
        int expectedPrice = 0;
        int expectedSubscriptionPeriodCount = 0;
        ApiEnum<string, Subscriptions::TimeInterval> expectedSubscriptionPeriodInterval =
            Subscriptions::TimeInterval.Day;
        JsonElement expectedType = JsonSerializer.SerializeToElement("recurring_price");
        long expectedDiscount = 0;
        int expectedDiscountBps = 0;
        bool expectedPurchasingPowerParity = true;
        bool expectedTaxInclusive = true;
        int expectedTrialAmount = 0;
        bool expectedTrialApplyDiscounts = true;
        bool expectedTrialPaymentMethodOptional = true;
        int expectedTrialPeriodDays = 0;
        bool expectedZeroAmountPaymentMethodOptional = true;

        Assert.Equal(expectedCurrency, model.Currency);
        Assert.Equal(expectedPaymentFrequencyCount, model.PaymentFrequencyCount);
        Assert.Equal(expectedPaymentFrequencyInterval, model.PaymentFrequencyInterval);
        Assert.Equal(expectedPrice, model.Price);
        Assert.Equal(expectedSubscriptionPeriodCount, model.SubscriptionPeriodCount);
        Assert.Equal(expectedSubscriptionPeriodInterval, model.SubscriptionPeriodInterval);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
        Assert.Equal(expectedDiscount, model.Discount);
        Assert.Equal(expectedDiscountBps, model.DiscountBps);
        Assert.Equal(expectedPurchasingPowerParity, model.PurchasingPowerParity);
        Assert.Equal(expectedTaxInclusive, model.TaxInclusive);
        Assert.Equal(expectedTrialAmount, model.TrialAmount);
        Assert.Equal(expectedTrialApplyDiscounts, model.TrialApplyDiscounts);
        Assert.Equal(expectedTrialPaymentMethodOptional, model.TrialPaymentMethodOptional);
        Assert.Equal(expectedTrialPeriodDays, model.TrialPeriodDays);
        Assert.Equal(
            expectedZeroAmountPaymentMethodOptional,
            model.ZeroAmountPaymentMethodOptional
        );
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new RecurringPrice
        {
            Currency = Currency.Aed,
            PaymentFrequencyCount = 0,
            PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
            Price = 0,
            SubscriptionPeriodCount = 0,
            SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
            Discount = 0,
            DiscountBps = 0,
            PurchasingPowerParity = true,
            TaxInclusive = true,
            TrialAmount = 0,
            TrialApplyDiscounts = true,
            TrialPaymentMethodOptional = true,
            TrialPeriodDays = 0,
            ZeroAmountPaymentMethodOptional = true,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<RecurringPrice>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new RecurringPrice
        {
            Currency = Currency.Aed,
            PaymentFrequencyCount = 0,
            PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
            Price = 0,
            SubscriptionPeriodCount = 0,
            SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
            Discount = 0,
            DiscountBps = 0,
            PurchasingPowerParity = true,
            TaxInclusive = true,
            TrialAmount = 0,
            TrialApplyDiscounts = true,
            TrialPaymentMethodOptional = true,
            TrialPeriodDays = 0,
            ZeroAmountPaymentMethodOptional = true,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<RecurringPrice>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        ApiEnum<string, Currency> expectedCurrency = Currency.Aed;
        int expectedPaymentFrequencyCount = 0;
        ApiEnum<string, Subscriptions::TimeInterval> expectedPaymentFrequencyInterval =
            Subscriptions::TimeInterval.Day;
        int expectedPrice = 0;
        int expectedSubscriptionPeriodCount = 0;
        ApiEnum<string, Subscriptions::TimeInterval> expectedSubscriptionPeriodInterval =
            Subscriptions::TimeInterval.Day;
        JsonElement expectedType = JsonSerializer.SerializeToElement("recurring_price");
        long expectedDiscount = 0;
        int expectedDiscountBps = 0;
        bool expectedPurchasingPowerParity = true;
        bool expectedTaxInclusive = true;
        int expectedTrialAmount = 0;
        bool expectedTrialApplyDiscounts = true;
        bool expectedTrialPaymentMethodOptional = true;
        int expectedTrialPeriodDays = 0;
        bool expectedZeroAmountPaymentMethodOptional = true;

        Assert.Equal(expectedCurrency, deserialized.Currency);
        Assert.Equal(expectedPaymentFrequencyCount, deserialized.PaymentFrequencyCount);
        Assert.Equal(expectedPaymentFrequencyInterval, deserialized.PaymentFrequencyInterval);
        Assert.Equal(expectedPrice, deserialized.Price);
        Assert.Equal(expectedSubscriptionPeriodCount, deserialized.SubscriptionPeriodCount);
        Assert.Equal(expectedSubscriptionPeriodInterval, deserialized.SubscriptionPeriodInterval);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
        Assert.Equal(expectedDiscount, deserialized.Discount);
        Assert.Equal(expectedDiscountBps, deserialized.DiscountBps);
        Assert.Equal(expectedPurchasingPowerParity, deserialized.PurchasingPowerParity);
        Assert.Equal(expectedTaxInclusive, deserialized.TaxInclusive);
        Assert.Equal(expectedTrialAmount, deserialized.TrialAmount);
        Assert.Equal(expectedTrialApplyDiscounts, deserialized.TrialApplyDiscounts);
        Assert.Equal(expectedTrialPaymentMethodOptional, deserialized.TrialPaymentMethodOptional);
        Assert.Equal(expectedTrialPeriodDays, deserialized.TrialPeriodDays);
        Assert.Equal(
            expectedZeroAmountPaymentMethodOptional,
            deserialized.ZeroAmountPaymentMethodOptional
        );
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new RecurringPrice
        {
            Currency = Currency.Aed,
            PaymentFrequencyCount = 0,
            PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
            Price = 0,
            SubscriptionPeriodCount = 0,
            SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
            Discount = 0,
            DiscountBps = 0,
            PurchasingPowerParity = true,
            TaxInclusive = true,
            TrialAmount = 0,
            TrialApplyDiscounts = true,
            TrialPaymentMethodOptional = true,
            TrialPeriodDays = 0,
            ZeroAmountPaymentMethodOptional = true,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new RecurringPrice
        {
            Currency = Currency.Aed,
            PaymentFrequencyCount = 0,
            PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
            Price = 0,
            SubscriptionPeriodCount = 0,
            SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
            DiscountBps = 0,
            TaxInclusive = true,
            TrialAmount = 0,
            TrialApplyDiscounts = true,
        };

        Assert.Null(model.Discount);
        Assert.False(model.RawData.ContainsKey("discount"));
        Assert.Null(model.PurchasingPowerParity);
        Assert.False(model.RawData.ContainsKey("purchasing_power_parity"));
        Assert.Null(model.TrialPaymentMethodOptional);
        Assert.False(model.RawData.ContainsKey("trial_payment_method_optional"));
        Assert.Null(model.TrialPeriodDays);
        Assert.False(model.RawData.ContainsKey("trial_period_days"));
        Assert.Null(model.ZeroAmountPaymentMethodOptional);
        Assert.False(model.RawData.ContainsKey("zero_amount_payment_method_optional"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new RecurringPrice
        {
            Currency = Currency.Aed,
            PaymentFrequencyCount = 0,
            PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
            Price = 0,
            SubscriptionPeriodCount = 0,
            SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
            DiscountBps = 0,
            TaxInclusive = true,
            TrialAmount = 0,
            TrialApplyDiscounts = true,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new RecurringPrice
        {
            Currency = Currency.Aed,
            PaymentFrequencyCount = 0,
            PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
            Price = 0,
            SubscriptionPeriodCount = 0,
            SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
            DiscountBps = 0,
            TaxInclusive = true,
            TrialAmount = 0,
            TrialApplyDiscounts = true,

            // Null should be interpreted as omitted for these properties
            Discount = null,
            PurchasingPowerParity = null,
            TrialPaymentMethodOptional = null,
            TrialPeriodDays = null,
            ZeroAmountPaymentMethodOptional = null,
        };

        Assert.Null(model.Discount);
        Assert.False(model.RawData.ContainsKey("discount"));
        Assert.Null(model.PurchasingPowerParity);
        Assert.False(model.RawData.ContainsKey("purchasing_power_parity"));
        Assert.Null(model.TrialPaymentMethodOptional);
        Assert.False(model.RawData.ContainsKey("trial_payment_method_optional"));
        Assert.Null(model.TrialPeriodDays);
        Assert.False(model.RawData.ContainsKey("trial_period_days"));
        Assert.Null(model.ZeroAmountPaymentMethodOptional);
        Assert.False(model.RawData.ContainsKey("zero_amount_payment_method_optional"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new RecurringPrice
        {
            Currency = Currency.Aed,
            PaymentFrequencyCount = 0,
            PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
            Price = 0,
            SubscriptionPeriodCount = 0,
            SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
            DiscountBps = 0,
            TaxInclusive = true,
            TrialAmount = 0,
            TrialApplyDiscounts = true,

            // Null should be interpreted as omitted for these properties
            Discount = null,
            PurchasingPowerParity = null,
            TrialPaymentMethodOptional = null,
            TrialPeriodDays = null,
            ZeroAmountPaymentMethodOptional = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new RecurringPrice
        {
            Currency = Currency.Aed,
            PaymentFrequencyCount = 0,
            PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
            Price = 0,
            SubscriptionPeriodCount = 0,
            SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
            Discount = 0,
            PurchasingPowerParity = true,
            TrialPaymentMethodOptional = true,
            TrialPeriodDays = 0,
            ZeroAmountPaymentMethodOptional = true,
        };

        Assert.Null(model.DiscountBps);
        Assert.False(model.RawData.ContainsKey("discount_bps"));
        Assert.Null(model.TaxInclusive);
        Assert.False(model.RawData.ContainsKey("tax_inclusive"));
        Assert.Null(model.TrialAmount);
        Assert.False(model.RawData.ContainsKey("trial_amount"));
        Assert.Null(model.TrialApplyDiscounts);
        Assert.False(model.RawData.ContainsKey("trial_apply_discounts"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new RecurringPrice
        {
            Currency = Currency.Aed,
            PaymentFrequencyCount = 0,
            PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
            Price = 0,
            SubscriptionPeriodCount = 0,
            SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
            Discount = 0,
            PurchasingPowerParity = true,
            TrialPaymentMethodOptional = true,
            TrialPeriodDays = 0,
            ZeroAmountPaymentMethodOptional = true,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new RecurringPrice
        {
            Currency = Currency.Aed,
            PaymentFrequencyCount = 0,
            PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
            Price = 0,
            SubscriptionPeriodCount = 0,
            SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
            Discount = 0,
            PurchasingPowerParity = true,
            TrialPaymentMethodOptional = true,
            TrialPeriodDays = 0,
            ZeroAmountPaymentMethodOptional = true,

            DiscountBps = null,
            TaxInclusive = null,
            TrialAmount = null,
            TrialApplyDiscounts = null,
        };

        Assert.Null(model.DiscountBps);
        Assert.True(model.RawData.ContainsKey("discount_bps"));
        Assert.Null(model.TaxInclusive);
        Assert.True(model.RawData.ContainsKey("tax_inclusive"));
        Assert.Null(model.TrialAmount);
        Assert.True(model.RawData.ContainsKey("trial_amount"));
        Assert.Null(model.TrialApplyDiscounts);
        Assert.True(model.RawData.ContainsKey("trial_apply_discounts"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new RecurringPrice
        {
            Currency = Currency.Aed,
            PaymentFrequencyCount = 0,
            PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
            Price = 0,
            SubscriptionPeriodCount = 0,
            SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
            Discount = 0,
            PurchasingPowerParity = true,
            TrialPaymentMethodOptional = true,
            TrialPeriodDays = 0,
            ZeroAmountPaymentMethodOptional = true,

            DiscountBps = null,
            TaxInclusive = null,
            TrialAmount = null,
            TrialApplyDiscounts = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new RecurringPrice
        {
            Currency = Currency.Aed,
            PaymentFrequencyCount = 0,
            PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
            Price = 0,
            SubscriptionPeriodCount = 0,
            SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
            Discount = 0,
            DiscountBps = 0,
            PurchasingPowerParity = true,
            TaxInclusive = true,
            TrialAmount = 0,
            TrialApplyDiscounts = true,
            TrialPaymentMethodOptional = true,
            TrialPeriodDays = 0,
            ZeroAmountPaymentMethodOptional = true,
        };

        RecurringPrice copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class UsageBasedPriceTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new UsageBasedPrice
        {
            Currency = Currency.Aed,
            FixedPrice = 0,
            PaymentFrequencyCount = 0,
            PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
            SubscriptionPeriodCount = 0,
            SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
            Discount = 0,
            DiscountBps = 0,
            Meters =
            [
                new()
                {
                    MeterID = "meter_id",
                    CreditEntitlementID = "credit_entitlement_id",
                    Description = "description",
                    FreeThreshold = 0,
                    MeasurementUnit = "measurement_unit",
                    MeterUnitsPerCredit = "meter_units_per_credit",
                    Name = "name",
                    PricePerUnit = "10.50",
                },
            ],
            PurchasingPowerParity = true,
            TaxInclusive = true,
            UsageThresholdAmount = 0,
            UsageThresholdFailureAction = Subscriptions::UsageThresholdFailureAction.Hold,
        };

        ApiEnum<string, Currency> expectedCurrency = Currency.Aed;
        int expectedFixedPrice = 0;
        int expectedPaymentFrequencyCount = 0;
        ApiEnum<string, Subscriptions::TimeInterval> expectedPaymentFrequencyInterval =
            Subscriptions::TimeInterval.Day;
        int expectedSubscriptionPeriodCount = 0;
        ApiEnum<string, Subscriptions::TimeInterval> expectedSubscriptionPeriodInterval =
            Subscriptions::TimeInterval.Day;
        JsonElement expectedType = JsonSerializer.SerializeToElement("usage_based_price");
        long expectedDiscount = 0;
        int expectedDiscountBps = 0;
        List<AddMeterToPrice> expectedMeters =
        [
            new()
            {
                MeterID = "meter_id",
                CreditEntitlementID = "credit_entitlement_id",
                Description = "description",
                FreeThreshold = 0,
                MeasurementUnit = "measurement_unit",
                MeterUnitsPerCredit = "meter_units_per_credit",
                Name = "name",
                PricePerUnit = "10.50",
            },
        ];
        bool expectedPurchasingPowerParity = true;
        bool expectedTaxInclusive = true;
        long expectedUsageThresholdAmount = 0;
        ApiEnum<
            string,
            Subscriptions::UsageThresholdFailureAction
        > expectedUsageThresholdFailureAction = Subscriptions::UsageThresholdFailureAction.Hold;

        Assert.Equal(expectedCurrency, model.Currency);
        Assert.Equal(expectedFixedPrice, model.FixedPrice);
        Assert.Equal(expectedPaymentFrequencyCount, model.PaymentFrequencyCount);
        Assert.Equal(expectedPaymentFrequencyInterval, model.PaymentFrequencyInterval);
        Assert.Equal(expectedSubscriptionPeriodCount, model.SubscriptionPeriodCount);
        Assert.Equal(expectedSubscriptionPeriodInterval, model.SubscriptionPeriodInterval);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
        Assert.Equal(expectedDiscount, model.Discount);
        Assert.Equal(expectedDiscountBps, model.DiscountBps);
        Assert.NotNull(model.Meters);
        Assert.Equal(expectedMeters.Count, model.Meters.Count);
        for (int i = 0; i < expectedMeters.Count; i++)
        {
            Assert.Equal(expectedMeters[i], model.Meters[i]);
        }
        Assert.Equal(expectedPurchasingPowerParity, model.PurchasingPowerParity);
        Assert.Equal(expectedTaxInclusive, model.TaxInclusive);
        Assert.Equal(expectedUsageThresholdAmount, model.UsageThresholdAmount);
        Assert.Equal(expectedUsageThresholdFailureAction, model.UsageThresholdFailureAction);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new UsageBasedPrice
        {
            Currency = Currency.Aed,
            FixedPrice = 0,
            PaymentFrequencyCount = 0,
            PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
            SubscriptionPeriodCount = 0,
            SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
            Discount = 0,
            DiscountBps = 0,
            Meters =
            [
                new()
                {
                    MeterID = "meter_id",
                    CreditEntitlementID = "credit_entitlement_id",
                    Description = "description",
                    FreeThreshold = 0,
                    MeasurementUnit = "measurement_unit",
                    MeterUnitsPerCredit = "meter_units_per_credit",
                    Name = "name",
                    PricePerUnit = "10.50",
                },
            ],
            PurchasingPowerParity = true,
            TaxInclusive = true,
            UsageThresholdAmount = 0,
            UsageThresholdFailureAction = Subscriptions::UsageThresholdFailureAction.Hold,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UsageBasedPrice>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new UsageBasedPrice
        {
            Currency = Currency.Aed,
            FixedPrice = 0,
            PaymentFrequencyCount = 0,
            PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
            SubscriptionPeriodCount = 0,
            SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
            Discount = 0,
            DiscountBps = 0,
            Meters =
            [
                new()
                {
                    MeterID = "meter_id",
                    CreditEntitlementID = "credit_entitlement_id",
                    Description = "description",
                    FreeThreshold = 0,
                    MeasurementUnit = "measurement_unit",
                    MeterUnitsPerCredit = "meter_units_per_credit",
                    Name = "name",
                    PricePerUnit = "10.50",
                },
            ],
            PurchasingPowerParity = true,
            TaxInclusive = true,
            UsageThresholdAmount = 0,
            UsageThresholdFailureAction = Subscriptions::UsageThresholdFailureAction.Hold,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UsageBasedPrice>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        ApiEnum<string, Currency> expectedCurrency = Currency.Aed;
        int expectedFixedPrice = 0;
        int expectedPaymentFrequencyCount = 0;
        ApiEnum<string, Subscriptions::TimeInterval> expectedPaymentFrequencyInterval =
            Subscriptions::TimeInterval.Day;
        int expectedSubscriptionPeriodCount = 0;
        ApiEnum<string, Subscriptions::TimeInterval> expectedSubscriptionPeriodInterval =
            Subscriptions::TimeInterval.Day;
        JsonElement expectedType = JsonSerializer.SerializeToElement("usage_based_price");
        long expectedDiscount = 0;
        int expectedDiscountBps = 0;
        List<AddMeterToPrice> expectedMeters =
        [
            new()
            {
                MeterID = "meter_id",
                CreditEntitlementID = "credit_entitlement_id",
                Description = "description",
                FreeThreshold = 0,
                MeasurementUnit = "measurement_unit",
                MeterUnitsPerCredit = "meter_units_per_credit",
                Name = "name",
                PricePerUnit = "10.50",
            },
        ];
        bool expectedPurchasingPowerParity = true;
        bool expectedTaxInclusive = true;
        long expectedUsageThresholdAmount = 0;
        ApiEnum<
            string,
            Subscriptions::UsageThresholdFailureAction
        > expectedUsageThresholdFailureAction = Subscriptions::UsageThresholdFailureAction.Hold;

        Assert.Equal(expectedCurrency, deserialized.Currency);
        Assert.Equal(expectedFixedPrice, deserialized.FixedPrice);
        Assert.Equal(expectedPaymentFrequencyCount, deserialized.PaymentFrequencyCount);
        Assert.Equal(expectedPaymentFrequencyInterval, deserialized.PaymentFrequencyInterval);
        Assert.Equal(expectedSubscriptionPeriodCount, deserialized.SubscriptionPeriodCount);
        Assert.Equal(expectedSubscriptionPeriodInterval, deserialized.SubscriptionPeriodInterval);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
        Assert.Equal(expectedDiscount, deserialized.Discount);
        Assert.Equal(expectedDiscountBps, deserialized.DiscountBps);
        Assert.NotNull(deserialized.Meters);
        Assert.Equal(expectedMeters.Count, deserialized.Meters.Count);
        for (int i = 0; i < expectedMeters.Count; i++)
        {
            Assert.Equal(expectedMeters[i], deserialized.Meters[i]);
        }
        Assert.Equal(expectedPurchasingPowerParity, deserialized.PurchasingPowerParity);
        Assert.Equal(expectedTaxInclusive, deserialized.TaxInclusive);
        Assert.Equal(expectedUsageThresholdAmount, deserialized.UsageThresholdAmount);
        Assert.Equal(expectedUsageThresholdFailureAction, deserialized.UsageThresholdFailureAction);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new UsageBasedPrice
        {
            Currency = Currency.Aed,
            FixedPrice = 0,
            PaymentFrequencyCount = 0,
            PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
            SubscriptionPeriodCount = 0,
            SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
            Discount = 0,
            DiscountBps = 0,
            Meters =
            [
                new()
                {
                    MeterID = "meter_id",
                    CreditEntitlementID = "credit_entitlement_id",
                    Description = "description",
                    FreeThreshold = 0,
                    MeasurementUnit = "measurement_unit",
                    MeterUnitsPerCredit = "meter_units_per_credit",
                    Name = "name",
                    PricePerUnit = "10.50",
                },
            ],
            PurchasingPowerParity = true,
            TaxInclusive = true,
            UsageThresholdAmount = 0,
            UsageThresholdFailureAction = Subscriptions::UsageThresholdFailureAction.Hold,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new UsageBasedPrice
        {
            Currency = Currency.Aed,
            FixedPrice = 0,
            PaymentFrequencyCount = 0,
            PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
            SubscriptionPeriodCount = 0,
            SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
            DiscountBps = 0,
            Meters =
            [
                new()
                {
                    MeterID = "meter_id",
                    CreditEntitlementID = "credit_entitlement_id",
                    Description = "description",
                    FreeThreshold = 0,
                    MeasurementUnit = "measurement_unit",
                    MeterUnitsPerCredit = "meter_units_per_credit",
                    Name = "name",
                    PricePerUnit = "10.50",
                },
            ],
            TaxInclusive = true,
            UsageThresholdAmount = 0,
            UsageThresholdFailureAction = Subscriptions::UsageThresholdFailureAction.Hold,
        };

        Assert.Null(model.Discount);
        Assert.False(model.RawData.ContainsKey("discount"));
        Assert.Null(model.PurchasingPowerParity);
        Assert.False(model.RawData.ContainsKey("purchasing_power_parity"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new UsageBasedPrice
        {
            Currency = Currency.Aed,
            FixedPrice = 0,
            PaymentFrequencyCount = 0,
            PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
            SubscriptionPeriodCount = 0,
            SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
            DiscountBps = 0,
            Meters =
            [
                new()
                {
                    MeterID = "meter_id",
                    CreditEntitlementID = "credit_entitlement_id",
                    Description = "description",
                    FreeThreshold = 0,
                    MeasurementUnit = "measurement_unit",
                    MeterUnitsPerCredit = "meter_units_per_credit",
                    Name = "name",
                    PricePerUnit = "10.50",
                },
            ],
            TaxInclusive = true,
            UsageThresholdAmount = 0,
            UsageThresholdFailureAction = Subscriptions::UsageThresholdFailureAction.Hold,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new UsageBasedPrice
        {
            Currency = Currency.Aed,
            FixedPrice = 0,
            PaymentFrequencyCount = 0,
            PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
            SubscriptionPeriodCount = 0,
            SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
            DiscountBps = 0,
            Meters =
            [
                new()
                {
                    MeterID = "meter_id",
                    CreditEntitlementID = "credit_entitlement_id",
                    Description = "description",
                    FreeThreshold = 0,
                    MeasurementUnit = "measurement_unit",
                    MeterUnitsPerCredit = "meter_units_per_credit",
                    Name = "name",
                    PricePerUnit = "10.50",
                },
            ],
            TaxInclusive = true,
            UsageThresholdAmount = 0,
            UsageThresholdFailureAction = Subscriptions::UsageThresholdFailureAction.Hold,

            // Null should be interpreted as omitted for these properties
            Discount = null,
            PurchasingPowerParity = null,
        };

        Assert.Null(model.Discount);
        Assert.False(model.RawData.ContainsKey("discount"));
        Assert.Null(model.PurchasingPowerParity);
        Assert.False(model.RawData.ContainsKey("purchasing_power_parity"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new UsageBasedPrice
        {
            Currency = Currency.Aed,
            FixedPrice = 0,
            PaymentFrequencyCount = 0,
            PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
            SubscriptionPeriodCount = 0,
            SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
            DiscountBps = 0,
            Meters =
            [
                new()
                {
                    MeterID = "meter_id",
                    CreditEntitlementID = "credit_entitlement_id",
                    Description = "description",
                    FreeThreshold = 0,
                    MeasurementUnit = "measurement_unit",
                    MeterUnitsPerCredit = "meter_units_per_credit",
                    Name = "name",
                    PricePerUnit = "10.50",
                },
            ],
            TaxInclusive = true,
            UsageThresholdAmount = 0,
            UsageThresholdFailureAction = Subscriptions::UsageThresholdFailureAction.Hold,

            // Null should be interpreted as omitted for these properties
            Discount = null,
            PurchasingPowerParity = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new UsageBasedPrice
        {
            Currency = Currency.Aed,
            FixedPrice = 0,
            PaymentFrequencyCount = 0,
            PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
            SubscriptionPeriodCount = 0,
            SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
            Discount = 0,
            PurchasingPowerParity = true,
        };

        Assert.Null(model.DiscountBps);
        Assert.False(model.RawData.ContainsKey("discount_bps"));
        Assert.Null(model.Meters);
        Assert.False(model.RawData.ContainsKey("meters"));
        Assert.Null(model.TaxInclusive);
        Assert.False(model.RawData.ContainsKey("tax_inclusive"));
        Assert.Null(model.UsageThresholdAmount);
        Assert.False(model.RawData.ContainsKey("usage_threshold_amount"));
        Assert.Null(model.UsageThresholdFailureAction);
        Assert.False(model.RawData.ContainsKey("usage_threshold_failure_action"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new UsageBasedPrice
        {
            Currency = Currency.Aed,
            FixedPrice = 0,
            PaymentFrequencyCount = 0,
            PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
            SubscriptionPeriodCount = 0,
            SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
            Discount = 0,
            PurchasingPowerParity = true,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new UsageBasedPrice
        {
            Currency = Currency.Aed,
            FixedPrice = 0,
            PaymentFrequencyCount = 0,
            PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
            SubscriptionPeriodCount = 0,
            SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
            Discount = 0,
            PurchasingPowerParity = true,

            DiscountBps = null,
            Meters = null,
            TaxInclusive = null,
            UsageThresholdAmount = null,
            UsageThresholdFailureAction = null,
        };

        Assert.Null(model.DiscountBps);
        Assert.True(model.RawData.ContainsKey("discount_bps"));
        Assert.Null(model.Meters);
        Assert.True(model.RawData.ContainsKey("meters"));
        Assert.Null(model.TaxInclusive);
        Assert.True(model.RawData.ContainsKey("tax_inclusive"));
        Assert.Null(model.UsageThresholdAmount);
        Assert.True(model.RawData.ContainsKey("usage_threshold_amount"));
        Assert.Null(model.UsageThresholdFailureAction);
        Assert.True(model.RawData.ContainsKey("usage_threshold_failure_action"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new UsageBasedPrice
        {
            Currency = Currency.Aed,
            FixedPrice = 0,
            PaymentFrequencyCount = 0,
            PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
            SubscriptionPeriodCount = 0,
            SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
            Discount = 0,
            PurchasingPowerParity = true,

            DiscountBps = null,
            Meters = null,
            TaxInclusive = null,
            UsageThresholdAmount = null,
            UsageThresholdFailureAction = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new UsageBasedPrice
        {
            Currency = Currency.Aed,
            FixedPrice = 0,
            PaymentFrequencyCount = 0,
            PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
            SubscriptionPeriodCount = 0,
            SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
            Discount = 0,
            DiscountBps = 0,
            Meters =
            [
                new()
                {
                    MeterID = "meter_id",
                    CreditEntitlementID = "credit_entitlement_id",
                    Description = "description",
                    FreeThreshold = 0,
                    MeasurementUnit = "measurement_unit",
                    MeterUnitsPerCredit = "meter_units_per_credit",
                    Name = "name",
                    PricePerUnit = "10.50",
                },
            ],
            PurchasingPowerParity = true,
            TaxInclusive = true,
            UsageThresholdAmount = 0,
            UsageThresholdFailureAction = Subscriptions::UsageThresholdFailureAction.Hold,
        };

        UsageBasedPrice copied = new(model);

        Assert.Equal(model, copied);
    }
}
