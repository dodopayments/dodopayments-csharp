using System;
using System.Collections.Generic;
using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;
using DodoPayments.Client.Models.Misc;
using DodoPayments.Client.Models.Subscriptions;
using Invoices = DodoPayments.Client.Models.Invoices;

namespace DodoPayments.Client.Tests.Models.Subscriptions;

public class SubscriptionChangePlanParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new SubscriptionChangePlanParams
        {
            SubscriptionID = "sub_Iuaq622bbmmfOGrVTqdXv",
            ProductID = "product_id",
            ProrationBillingMode = ProrationBillingMode.ProratedImmediately,
            Quantity = 0,
            AdaptiveCurrencyFeesInclusive = true,
            Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
            CancelOlderPaymentLink = true,
            CancelScheduledChangePlan = true,
            CollectViaPaymentLink = true,
            Credit = Credit.CustomerBalance,
            DiscountCode = "discount_code",
            DiscountCodes = ["string"],
            EffectiveAt = EffectiveAt.Immediately,
            Invoice = new()
            {
                CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
                Finalize = true,
                PaymentTerms = new DueOnReceipt(),
            },
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            OnPaymentFailure = OnPaymentFailure.PreventChange,
            ReturnUrl = "return_url",
        };

        string expectedSubscriptionID = "sub_Iuaq622bbmmfOGrVTqdXv";
        string expectedProductID = "product_id";
        ApiEnum<string, ProrationBillingMode> expectedProrationBillingMode =
            ProrationBillingMode.ProratedImmediately;
        int expectedQuantity = 0;
        bool expectedAdaptiveCurrencyFeesInclusive = true;
        List<AttachAddon> expectedAddons = [new() { AddonID = "addon_id", Quantity = 0 }];
        bool expectedCancelOlderPaymentLink = true;
        bool expectedCancelScheduledChangePlan = true;
        bool expectedCollectViaPaymentLink = true;
        ApiEnum<string, Credit> expectedCredit = Credit.CustomerBalance;
        string expectedDiscountCode = "discount_code";
        List<string> expectedDiscountCodes = ["string"];
        ApiEnum<string, EffectiveAt> expectedEffectiveAt = EffectiveAt.Immediately;
        Invoice expectedInvoice = new()
        {
            CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
            Finalize = true,
            PaymentTerms = new DueOnReceipt(),
        };
        Dictionary<string, MetadataItem> expectedMetadata = new() { { "foo", "string" } };
        ApiEnum<string, OnPaymentFailure> expectedOnPaymentFailure = OnPaymentFailure.PreventChange;
        string expectedReturnUrl = "return_url";

        Assert.Equal(expectedSubscriptionID, parameters.SubscriptionID);
        Assert.Equal(expectedProductID, parameters.ProductID);
        Assert.Equal(expectedProrationBillingMode, parameters.ProrationBillingMode);
        Assert.Equal(expectedQuantity, parameters.Quantity);
        Assert.Equal(
            expectedAdaptiveCurrencyFeesInclusive,
            parameters.AdaptiveCurrencyFeesInclusive
        );
        Assert.NotNull(parameters.Addons);
        Assert.Equal(expectedAddons.Count, parameters.Addons.Count);
        for (int i = 0; i < expectedAddons.Count; i++)
        {
            Assert.Equal(expectedAddons[i], parameters.Addons[i]);
        }
        Assert.Equal(expectedCancelOlderPaymentLink, parameters.CancelOlderPaymentLink);
        Assert.Equal(expectedCancelScheduledChangePlan, parameters.CancelScheduledChangePlan);
        Assert.Equal(expectedCollectViaPaymentLink, parameters.CollectViaPaymentLink);
        Assert.Equal(expectedCredit, parameters.Credit);
        Assert.Equal(expectedDiscountCode, parameters.DiscountCode);
        Assert.NotNull(parameters.DiscountCodes);
        Assert.Equal(expectedDiscountCodes.Count, parameters.DiscountCodes.Count);
        for (int i = 0; i < expectedDiscountCodes.Count; i++)
        {
            Assert.Equal(expectedDiscountCodes[i], parameters.DiscountCodes[i]);
        }
        Assert.Equal(expectedEffectiveAt, parameters.EffectiveAt);
        Assert.Equal(expectedInvoice, parameters.Invoice);
        Assert.NotNull(parameters.Metadata);
        Assert.Equal(expectedMetadata.Count, parameters.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(parameters.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, parameters.Metadata[item.Key]);
        }
        Assert.Equal(expectedOnPaymentFailure, parameters.OnPaymentFailure);
        Assert.Equal(expectedReturnUrl, parameters.ReturnUrl);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new SubscriptionChangePlanParams
        {
            SubscriptionID = "sub_Iuaq622bbmmfOGrVTqdXv",
            ProductID = "product_id",
            ProrationBillingMode = ProrationBillingMode.ProratedImmediately,
            Quantity = 0,
            AdaptiveCurrencyFeesInclusive = true,
            Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
            Credit = Credit.CustomerBalance,
            DiscountCode = "discount_code",
            DiscountCodes = ["string"],
            Invoice = new()
            {
                CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
                Finalize = true,
                PaymentTerms = new DueOnReceipt(),
            },
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            OnPaymentFailure = OnPaymentFailure.PreventChange,
            ReturnUrl = "return_url",
        };

        Assert.Null(parameters.CancelOlderPaymentLink);
        Assert.False(parameters.RawBodyData.ContainsKey("cancel_older_payment_link"));
        Assert.Null(parameters.CancelScheduledChangePlan);
        Assert.False(parameters.RawBodyData.ContainsKey("cancel_scheduled_change_plan"));
        Assert.Null(parameters.CollectViaPaymentLink);
        Assert.False(parameters.RawBodyData.ContainsKey("collect_via_payment_link"));
        Assert.Null(parameters.EffectiveAt);
        Assert.False(parameters.RawBodyData.ContainsKey("effective_at"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new SubscriptionChangePlanParams
        {
            SubscriptionID = "sub_Iuaq622bbmmfOGrVTqdXv",
            ProductID = "product_id",
            ProrationBillingMode = ProrationBillingMode.ProratedImmediately,
            Quantity = 0,
            AdaptiveCurrencyFeesInclusive = true,
            Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
            Credit = Credit.CustomerBalance,
            DiscountCode = "discount_code",
            DiscountCodes = ["string"],
            Invoice = new()
            {
                CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
                Finalize = true,
                PaymentTerms = new DueOnReceipt(),
            },
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            OnPaymentFailure = OnPaymentFailure.PreventChange,
            ReturnUrl = "return_url",

            // Null should be interpreted as omitted for these properties
            CancelOlderPaymentLink = null,
            CancelScheduledChangePlan = null,
            CollectViaPaymentLink = null,
            EffectiveAt = null,
        };

        Assert.Null(parameters.CancelOlderPaymentLink);
        Assert.False(parameters.RawBodyData.ContainsKey("cancel_older_payment_link"));
        Assert.Null(parameters.CancelScheduledChangePlan);
        Assert.False(parameters.RawBodyData.ContainsKey("cancel_scheduled_change_plan"));
        Assert.Null(parameters.CollectViaPaymentLink);
        Assert.False(parameters.RawBodyData.ContainsKey("collect_via_payment_link"));
        Assert.Null(parameters.EffectiveAt);
        Assert.False(parameters.RawBodyData.ContainsKey("effective_at"));
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new SubscriptionChangePlanParams
        {
            SubscriptionID = "sub_Iuaq622bbmmfOGrVTqdXv",
            ProductID = "product_id",
            ProrationBillingMode = ProrationBillingMode.ProratedImmediately,
            Quantity = 0,
            CancelOlderPaymentLink = true,
            CancelScheduledChangePlan = true,
            CollectViaPaymentLink = true,
            EffectiveAt = EffectiveAt.Immediately,
        };

        Assert.Null(parameters.AdaptiveCurrencyFeesInclusive);
        Assert.False(parameters.RawBodyData.ContainsKey("adaptive_currency_fees_inclusive"));
        Assert.Null(parameters.Addons);
        Assert.False(parameters.RawBodyData.ContainsKey("addons"));
        Assert.Null(parameters.Credit);
        Assert.False(parameters.RawBodyData.ContainsKey("credit"));
        Assert.Null(parameters.DiscountCode);
        Assert.False(parameters.RawBodyData.ContainsKey("discount_code"));
        Assert.Null(parameters.DiscountCodes);
        Assert.False(parameters.RawBodyData.ContainsKey("discount_codes"));
        Assert.Null(parameters.Invoice);
        Assert.False(parameters.RawBodyData.ContainsKey("invoice"));
        Assert.Null(parameters.Metadata);
        Assert.False(parameters.RawBodyData.ContainsKey("metadata"));
        Assert.Null(parameters.OnPaymentFailure);
        Assert.False(parameters.RawBodyData.ContainsKey("on_payment_failure"));
        Assert.Null(parameters.ReturnUrl);
        Assert.False(parameters.RawBodyData.ContainsKey("return_url"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new SubscriptionChangePlanParams
        {
            SubscriptionID = "sub_Iuaq622bbmmfOGrVTqdXv",
            ProductID = "product_id",
            ProrationBillingMode = ProrationBillingMode.ProratedImmediately,
            Quantity = 0,
            CancelOlderPaymentLink = true,
            CancelScheduledChangePlan = true,
            CollectViaPaymentLink = true,
            EffectiveAt = EffectiveAt.Immediately,

            AdaptiveCurrencyFeesInclusive = null,
            Addons = null,
            Credit = null,
            DiscountCode = null,
            DiscountCodes = null,
            Invoice = null,
            Metadata = null,
            OnPaymentFailure = null,
            ReturnUrl = null,
        };

        Assert.Null(parameters.AdaptiveCurrencyFeesInclusive);
        Assert.True(parameters.RawBodyData.ContainsKey("adaptive_currency_fees_inclusive"));
        Assert.Null(parameters.Addons);
        Assert.True(parameters.RawBodyData.ContainsKey("addons"));
        Assert.Null(parameters.Credit);
        Assert.True(parameters.RawBodyData.ContainsKey("credit"));
        Assert.Null(parameters.DiscountCode);
        Assert.True(parameters.RawBodyData.ContainsKey("discount_code"));
        Assert.Null(parameters.DiscountCodes);
        Assert.True(parameters.RawBodyData.ContainsKey("discount_codes"));
        Assert.Null(parameters.Invoice);
        Assert.True(parameters.RawBodyData.ContainsKey("invoice"));
        Assert.Null(parameters.Metadata);
        Assert.True(parameters.RawBodyData.ContainsKey("metadata"));
        Assert.Null(parameters.OnPaymentFailure);
        Assert.True(parameters.RawBodyData.ContainsKey("on_payment_failure"));
        Assert.Null(parameters.ReturnUrl);
        Assert.True(parameters.RawBodyData.ContainsKey("return_url"));
    }

    [Fact]
    public void Url_Works()
    {
        SubscriptionChangePlanParams parameters = new()
        {
            SubscriptionID = "sub_Iuaq622bbmmfOGrVTqdXv",
            ProductID = "product_id",
            ProrationBillingMode = ProrationBillingMode.ProratedImmediately,
            Quantity = 0,
        };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://live.dodopayments.com/subscriptions/sub_Iuaq622bbmmfOGrVTqdXv/change-plan"
                ),
                url
            )
        );
    }

    [Fact]
    public void Url_EscapesPathParams()
    {
        SubscriptionChangePlanParams parameters = new()
        {
            SubscriptionID = "../a b?c",
            ProductID = "product_id",
            ProrationBillingMode = ProrationBillingMode.ProratedImmediately,
            Quantity = 0,
        };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://live.dodopayments.com/subscriptions/..%2Fa%20b%3Fc/change-plan"),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new SubscriptionChangePlanParams
        {
            SubscriptionID = "sub_Iuaq622bbmmfOGrVTqdXv",
            ProductID = "product_id",
            ProrationBillingMode = ProrationBillingMode.ProratedImmediately,
            Quantity = 0,
            AdaptiveCurrencyFeesInclusive = true,
            Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
            CancelOlderPaymentLink = true,
            CancelScheduledChangePlan = true,
            CollectViaPaymentLink = true,
            Credit = Credit.CustomerBalance,
            DiscountCode = "discount_code",
            DiscountCodes = ["string"],
            EffectiveAt = EffectiveAt.Immediately,
            Invoice = new()
            {
                CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
                Finalize = true,
                PaymentTerms = new DueOnReceipt(),
            },
            Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
            OnPaymentFailure = OnPaymentFailure.PreventChange,
            ReturnUrl = "return_url",
        };

        SubscriptionChangePlanParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class ProrationBillingModeTest : TestBase
{
    [Theory]
    [InlineData(ProrationBillingMode.ProratedImmediately)]
    [InlineData(ProrationBillingMode.FullImmediately)]
    [InlineData(ProrationBillingMode.DifferenceImmediately)]
    [InlineData(ProrationBillingMode.DoNotBill)]
    [InlineData(ProrationBillingMode.ProratedImmediatelyKeepCycle)]
    public void Validation_Works(ProrationBillingMode rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ProrationBillingMode> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, ProrationBillingMode>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<DodoPaymentsInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(ProrationBillingMode.ProratedImmediately)]
    [InlineData(ProrationBillingMode.FullImmediately)]
    [InlineData(ProrationBillingMode.DifferenceImmediately)]
    [InlineData(ProrationBillingMode.DoNotBill)]
    [InlineData(ProrationBillingMode.ProratedImmediatelyKeepCycle)]
    public void SerializationRoundtrip_Works(ProrationBillingMode rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ProrationBillingMode> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, ProrationBillingMode>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, ProrationBillingMode>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, ProrationBillingMode>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class CreditTest : TestBase
{
    [Theory]
    [InlineData(Credit.CustomerBalance)]
    [InlineData(Credit.Refund)]
    public void Validation_Works(Credit rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Credit> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Credit>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<DodoPaymentsInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Credit.CustomerBalance)]
    [InlineData(Credit.Refund)]
    public void SerializationRoundtrip_Works(Credit rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Credit> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Credit>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Credit>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Credit>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class EffectiveAtTest : TestBase
{
    [Theory]
    [InlineData(EffectiveAt.Immediately)]
    [InlineData(EffectiveAt.NextBillingDate)]
    public void Validation_Works(EffectiveAt rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, EffectiveAt> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, EffectiveAt>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<DodoPaymentsInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(EffectiveAt.Immediately)]
    [InlineData(EffectiveAt.NextBillingDate)]
    public void SerializationRoundtrip_Works(EffectiveAt rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, EffectiveAt> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, EffectiveAt>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, EffectiveAt>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, EffectiveAt>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class InvoiceTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Invoice
        {
            CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
            Finalize = true,
            PaymentTerms = new DueOnReceipt(),
        };

        ApiEnum<string, Invoices::InvoiceCollectionMethod> expectedCollectionMethod =
            Invoices::InvoiceCollectionMethod.AutoCharge;
        bool expectedFinalize = true;
        PaymentTerms expectedPaymentTerms = new DueOnReceipt();

        Assert.Equal(expectedCollectionMethod, model.CollectionMethod);
        Assert.Equal(expectedFinalize, model.Finalize);
        Assert.Equal(expectedPaymentTerms, model.PaymentTerms);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Invoice
        {
            CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
            Finalize = true,
            PaymentTerms = new DueOnReceipt(),
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Invoice>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Invoice
        {
            CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
            Finalize = true,
            PaymentTerms = new DueOnReceipt(),
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Invoice>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        ApiEnum<string, Invoices::InvoiceCollectionMethod> expectedCollectionMethod =
            Invoices::InvoiceCollectionMethod.AutoCharge;
        bool expectedFinalize = true;
        PaymentTerms expectedPaymentTerms = new DueOnReceipt();

        Assert.Equal(expectedCollectionMethod, deserialized.CollectionMethod);
        Assert.Equal(expectedFinalize, deserialized.Finalize);
        Assert.Equal(expectedPaymentTerms, deserialized.PaymentTerms);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Invoice
        {
            CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
            Finalize = true,
            PaymentTerms = new DueOnReceipt(),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Invoice
        {
            CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
            PaymentTerms = new DueOnReceipt(),
        };

        Assert.Null(model.Finalize);
        Assert.False(model.RawData.ContainsKey("finalize"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new Invoice
        {
            CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
            PaymentTerms = new DueOnReceipt(),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new Invoice
        {
            CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
            PaymentTerms = new DueOnReceipt(),

            // Null should be interpreted as omitted for these properties
            Finalize = null,
        };

        Assert.Null(model.Finalize);
        Assert.False(model.RawData.ContainsKey("finalize"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Invoice
        {
            CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
            PaymentTerms = new DueOnReceipt(),

            // Null should be interpreted as omitted for these properties
            Finalize = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Invoice { Finalize = true };

        Assert.Null(model.CollectionMethod);
        Assert.False(model.RawData.ContainsKey("collection_method"));
        Assert.Null(model.PaymentTerms);
        Assert.False(model.RawData.ContainsKey("payment_terms"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Invoice { Finalize = true };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Invoice
        {
            Finalize = true,

            CollectionMethod = null,
            PaymentTerms = null,
        };

        Assert.Null(model.CollectionMethod);
        Assert.True(model.RawData.ContainsKey("collection_method"));
        Assert.Null(model.PaymentTerms);
        Assert.True(model.RawData.ContainsKey("payment_terms"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Invoice
        {
            Finalize = true,

            CollectionMethod = null,
            PaymentTerms = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Invoice
        {
            CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
            Finalize = true,
            PaymentTerms = new DueOnReceipt(),
        };

        Invoice copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class PaymentTermsTest : TestBase
{
    [Fact]
    public void DueOnReceiptValidationWorks()
    {
        PaymentTerms value = new DueOnReceipt();
        value.Validate();
    }

    [Fact]
    public void NetValidationWorks()
    {
        PaymentTerms value = new Net(0);
        value.Validate();
    }

    [Fact]
    public void DueOnReceiptSerializationRoundtripWorks()
    {
        PaymentTerms value = new DueOnReceipt();
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PaymentTerms>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void NetSerializationRoundtripWorks()
    {
        PaymentTerms value = new Net(0);
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<PaymentTerms>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class DueOnReceiptTest : TestBase
{
    [Fact]
    public void DefaultValidation_Works()
    {
        var constant = new DueOnReceipt();
        constant.Validate();
    }

    [Fact]
    public void ValidConstantValidation_Works()
    {
        var constant = JsonSerializer.Deserialize<DueOnReceipt>(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "due_on_receipt"
                }
                """
            ),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(constant);
        constant.Validate();
    }

    [Fact]
    public void InvalidConstantValidationThrows_Works()
    {
        var constant = JsonSerializer.Deserialize<DueOnReceipt>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(constant);
        Assert.Throws<DodoPaymentsInvalidDataException>(() => constant.Validate());
    }

    [Fact]
    public void DefaultRoundtrip_Works()
    {
        var constant = new DueOnReceipt();
        string element = JsonSerializer.Serialize(constant, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<DueOnReceipt>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(constant, deserialized);
    }

    [Fact]
    public void ValidConstantRoundtrip_Works()
    {
        var constant = JsonSerializer.Deserialize<DueOnReceipt>(
            JsonSerializer.Deserialize<JsonElement>(
                """
                {
                  "type": "due_on_receipt"
                }
                """
            ),
            ModelBase.SerializerOptions
        );
        string element = JsonSerializer.Serialize(constant, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<DueOnReceipt>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(constant, deserialized);
    }

    [Fact]
    public void InvalidConstantRoundtrip_Works()
    {
        var constant = JsonSerializer.Deserialize<DueOnReceipt>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string element = JsonSerializer.Serialize(constant, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<DueOnReceipt>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(constant, deserialized);
    }
}

public class NetTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Net { Days = 0 };

        int expectedDays = 0;
        JsonElement expectedType = JsonSerializer.SerializeToElement("net");

        Assert.Equal(expectedDays, model.Days);
        Assert.True(JsonElement.DeepEquals(expectedType, model.Type));
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Net { Days = 0 };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Net>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Net { Days = 0 };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Net>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        int expectedDays = 0;
        JsonElement expectedType = JsonSerializer.SerializeToElement("net");

        Assert.Equal(expectedDays, deserialized.Days);
        Assert.True(JsonElement.DeepEquals(expectedType, deserialized.Type));
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Net { Days = 0 };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Net { Days = 0 };

        Net copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class OnPaymentFailureTest : TestBase
{
    [Theory]
    [InlineData(OnPaymentFailure.PreventChange)]
    [InlineData(OnPaymentFailure.ApplyChange)]
    public void Validation_Works(OnPaymentFailure rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, OnPaymentFailure> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, OnPaymentFailure>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<DodoPaymentsInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(OnPaymentFailure.PreventChange)]
    [InlineData(OnPaymentFailure.ApplyChange)]
    public void SerializationRoundtrip_Works(OnPaymentFailure rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, OnPaymentFailure> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, OnPaymentFailure>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, OnPaymentFailure>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, OnPaymentFailure>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
