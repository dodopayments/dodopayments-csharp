using System;
using System.Collections.Generic;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.Subscriptions;
using Misc = DodoPayments.Client.Models.Misc;
using Payments = DodoPayments.Client.Models.Payments;

namespace DodoPayments.Client.Tests.Models.Subscriptions;

public class SubscriptionCreateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new SubscriptionCreateParams
        {
            Billing = new()
            {
                Country = Misc::CountryCode.Af,
                City = "city",
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            Customer = new Payments::AttachExistingCustomer("customer_id"),
            ProductID = "product_id",
            Quantity = 0,
            Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
            AllowUpsell = true,
            AllowedPaymentMethodTypes = [Payments::PaymentMethodTypes.Ach],
            BillingCurrency = Misc::Currency.Aed,
            CustomerBusinessName = "customer_business_name",
            DiscountCode = "discount_code",
            DiscountCodes = ["string"],
            Force3ds = true,
            MandateMinAmountInrPaise = 0,
            Metadata = new Dictionary<string, Misc::MetadataItem>() { { "foo", "string" } },
            OnDemand = new()
            {
                MandateOnly = true,
                AdaptiveCurrencyFeesInclusive = true,
                ProductCurrency = Misc::Currency.Aed,
                ProductDescription = "product_description",
                ProductPrice = 0,
            },
            OneTimeProductCart =
            [
                new()
                {
                    ProductID = "product_id",
                    Quantity = 0,
                    Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                    Amount = 0,
                },
            ],
            PaymentLink = true,
            PaymentMethodID = "payment_method_id",
            RedirectImmediately = true,
            RequirePhoneNumber = true,
            ReturnUrl = "return_url",
            ShortLink = true,
            ShowSavedPaymentMethods = true,
            TaxID = "tax_id",
            TrialPeriodDays = 0,
        };

        Payments::BillingAddress expectedBilling = new()
        {
            Country = Misc::CountryCode.Af,
            City = "city",
            State = "state",
            Street = "street",
            Zipcode = "zipcode",
        };
        Payments::CustomerRequest expectedCustomer = new Payments::AttachExistingCustomer(
            "customer_id"
        );
        string expectedProductID = "product_id";
        int expectedQuantity = 0;
        List<AttachAddon> expectedAddons = [new() { AddonID = "addon_id", Quantity = 0 }];
        bool expectedAllowUpsell = true;
        List<ApiEnum<string, Payments::PaymentMethodTypes>> expectedAllowedPaymentMethodTypes =
        [
            Payments::PaymentMethodTypes.Ach,
        ];
        ApiEnum<string, Misc::Currency> expectedBillingCurrency = Misc::Currency.Aed;
        string expectedCustomerBusinessName = "customer_business_name";
        string expectedDiscountCode = "discount_code";
        List<string> expectedDiscountCodes = ["string"];
        bool expectedForce3ds = true;
        int expectedMandateMinAmountInrPaise = 0;
        Dictionary<string, Misc::MetadataItem> expectedMetadata = new() { { "foo", "string" } };
        OnDemandSubscription expectedOnDemand = new()
        {
            MandateOnly = true,
            AdaptiveCurrencyFeesInclusive = true,
            ProductCurrency = Misc::Currency.Aed,
            ProductDescription = "product_description",
            ProductPrice = 0,
        };
        List<Payments::OneTimeProductCartItem> expectedOneTimeProductCart =
        [
            new()
            {
                ProductID = "product_id",
                Quantity = 0,
                Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                Amount = 0,
            },
        ];
        bool expectedPaymentLink = true;
        string expectedPaymentMethodID = "payment_method_id";
        bool expectedRedirectImmediately = true;
        bool expectedRequirePhoneNumber = true;
        string expectedReturnUrl = "return_url";
        bool expectedShortLink = true;
        bool expectedShowSavedPaymentMethods = true;
        string expectedTaxID = "tax_id";
        int expectedTrialPeriodDays = 0;

        Assert.Equal(expectedBilling, parameters.Billing);
        Assert.Equal(expectedCustomer, parameters.Customer);
        Assert.Equal(expectedProductID, parameters.ProductID);
        Assert.Equal(expectedQuantity, parameters.Quantity);
        Assert.NotNull(parameters.Addons);
        Assert.Equal(expectedAddons.Count, parameters.Addons.Count);
        for (int i = 0; i < expectedAddons.Count; i++)
        {
            Assert.Equal(expectedAddons[i], parameters.Addons[i]);
        }
        Assert.Equal(expectedAllowUpsell, parameters.AllowUpsell);
        Assert.NotNull(parameters.AllowedPaymentMethodTypes);
        Assert.Equal(
            expectedAllowedPaymentMethodTypes.Count,
            parameters.AllowedPaymentMethodTypes.Count
        );
        for (int i = 0; i < expectedAllowedPaymentMethodTypes.Count; i++)
        {
            Assert.Equal(
                expectedAllowedPaymentMethodTypes[i],
                parameters.AllowedPaymentMethodTypes[i]
            );
        }
        Assert.Equal(expectedBillingCurrency, parameters.BillingCurrency);
        Assert.Equal(expectedCustomerBusinessName, parameters.CustomerBusinessName);
        Assert.Equal(expectedDiscountCode, parameters.DiscountCode);
        Assert.NotNull(parameters.DiscountCodes);
        Assert.Equal(expectedDiscountCodes.Count, parameters.DiscountCodes.Count);
        for (int i = 0; i < expectedDiscountCodes.Count; i++)
        {
            Assert.Equal(expectedDiscountCodes[i], parameters.DiscountCodes[i]);
        }
        Assert.Equal(expectedForce3ds, parameters.Force3ds);
        Assert.Equal(expectedMandateMinAmountInrPaise, parameters.MandateMinAmountInrPaise);
        Assert.NotNull(parameters.Metadata);
        Assert.Equal(expectedMetadata.Count, parameters.Metadata.Count);
        foreach (var item in expectedMetadata)
        {
            Assert.True(parameters.Metadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, parameters.Metadata[item.Key]);
        }
        Assert.Equal(expectedOnDemand, parameters.OnDemand);
        Assert.NotNull(parameters.OneTimeProductCart);
        Assert.Equal(expectedOneTimeProductCart.Count, parameters.OneTimeProductCart.Count);
        for (int i = 0; i < expectedOneTimeProductCart.Count; i++)
        {
            Assert.Equal(expectedOneTimeProductCart[i], parameters.OneTimeProductCart[i]);
        }
        Assert.Equal(expectedPaymentLink, parameters.PaymentLink);
        Assert.Equal(expectedPaymentMethodID, parameters.PaymentMethodID);
        Assert.Equal(expectedRedirectImmediately, parameters.RedirectImmediately);
        Assert.Equal(expectedRequirePhoneNumber, parameters.RequirePhoneNumber);
        Assert.Equal(expectedReturnUrl, parameters.ReturnUrl);
        Assert.Equal(expectedShortLink, parameters.ShortLink);
        Assert.Equal(expectedShowSavedPaymentMethods, parameters.ShowSavedPaymentMethods);
        Assert.Equal(expectedTaxID, parameters.TaxID);
        Assert.Equal(expectedTrialPeriodDays, parameters.TrialPeriodDays);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new SubscriptionCreateParams
        {
            Billing = new()
            {
                Country = Misc::CountryCode.Af,
                City = "city",
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            Customer = new Payments::AttachExistingCustomer("customer_id"),
            ProductID = "product_id",
            Quantity = 0,
            Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
            AllowUpsell = true,
            AllowedPaymentMethodTypes = [Payments::PaymentMethodTypes.Ach],
            BillingCurrency = Misc::Currency.Aed,
            CustomerBusinessName = "customer_business_name",
            DiscountCode = "discount_code",
            DiscountCodes = ["string"],
            Force3ds = true,
            MandateMinAmountInrPaise = 0,
            OnDemand = new()
            {
                MandateOnly = true,
                AdaptiveCurrencyFeesInclusive = true,
                ProductCurrency = Misc::Currency.Aed,
                ProductDescription = "product_description",
                ProductPrice = 0,
            },
            OneTimeProductCart =
            [
                new()
                {
                    ProductID = "product_id",
                    Quantity = 0,
                    Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                    Amount = 0,
                },
            ],
            PaymentLink = true,
            PaymentMethodID = "payment_method_id",
            ReturnUrl = "return_url",
            ShortLink = true,
            TaxID = "tax_id",
            TrialPeriodDays = 0,
        };

        Assert.Null(parameters.Metadata);
        Assert.False(parameters.RawBodyData.ContainsKey("metadata"));
        Assert.Null(parameters.RedirectImmediately);
        Assert.False(parameters.RawBodyData.ContainsKey("redirect_immediately"));
        Assert.Null(parameters.RequirePhoneNumber);
        Assert.False(parameters.RawBodyData.ContainsKey("require_phone_number"));
        Assert.Null(parameters.ShowSavedPaymentMethods);
        Assert.False(parameters.RawBodyData.ContainsKey("show_saved_payment_methods"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new SubscriptionCreateParams
        {
            Billing = new()
            {
                Country = Misc::CountryCode.Af,
                City = "city",
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            Customer = new Payments::AttachExistingCustomer("customer_id"),
            ProductID = "product_id",
            Quantity = 0,
            Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
            AllowUpsell = true,
            AllowedPaymentMethodTypes = [Payments::PaymentMethodTypes.Ach],
            BillingCurrency = Misc::Currency.Aed,
            CustomerBusinessName = "customer_business_name",
            DiscountCode = "discount_code",
            DiscountCodes = ["string"],
            Force3ds = true,
            MandateMinAmountInrPaise = 0,
            OnDemand = new()
            {
                MandateOnly = true,
                AdaptiveCurrencyFeesInclusive = true,
                ProductCurrency = Misc::Currency.Aed,
                ProductDescription = "product_description",
                ProductPrice = 0,
            },
            OneTimeProductCart =
            [
                new()
                {
                    ProductID = "product_id",
                    Quantity = 0,
                    Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                    Amount = 0,
                },
            ],
            PaymentLink = true,
            PaymentMethodID = "payment_method_id",
            ReturnUrl = "return_url",
            ShortLink = true,
            TaxID = "tax_id",
            TrialPeriodDays = 0,

            // Null should be interpreted as omitted for these properties
            Metadata = null,
            RedirectImmediately = null,
            RequirePhoneNumber = null,
            ShowSavedPaymentMethods = null,
        };

        Assert.Null(parameters.Metadata);
        Assert.False(parameters.RawBodyData.ContainsKey("metadata"));
        Assert.Null(parameters.RedirectImmediately);
        Assert.False(parameters.RawBodyData.ContainsKey("redirect_immediately"));
        Assert.Null(parameters.RequirePhoneNumber);
        Assert.False(parameters.RawBodyData.ContainsKey("require_phone_number"));
        Assert.Null(parameters.ShowSavedPaymentMethods);
        Assert.False(parameters.RawBodyData.ContainsKey("show_saved_payment_methods"));
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new SubscriptionCreateParams
        {
            Billing = new()
            {
                Country = Misc::CountryCode.Af,
                City = "city",
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            Customer = new Payments::AttachExistingCustomer("customer_id"),
            ProductID = "product_id",
            Quantity = 0,
            Metadata = new Dictionary<string, Misc::MetadataItem>() { { "foo", "string" } },
            RedirectImmediately = true,
            RequirePhoneNumber = true,
            ShowSavedPaymentMethods = true,
        };

        Assert.Null(parameters.Addons);
        Assert.False(parameters.RawBodyData.ContainsKey("addons"));
        Assert.Null(parameters.AllowUpsell);
        Assert.False(parameters.RawBodyData.ContainsKey("allow_upsell"));
        Assert.Null(parameters.AllowedPaymentMethodTypes);
        Assert.False(parameters.RawBodyData.ContainsKey("allowed_payment_method_types"));
        Assert.Null(parameters.BillingCurrency);
        Assert.False(parameters.RawBodyData.ContainsKey("billing_currency"));
        Assert.Null(parameters.CustomerBusinessName);
        Assert.False(parameters.RawBodyData.ContainsKey("customer_business_name"));
        Assert.Null(parameters.DiscountCode);
        Assert.False(parameters.RawBodyData.ContainsKey("discount_code"));
        Assert.Null(parameters.DiscountCodes);
        Assert.False(parameters.RawBodyData.ContainsKey("discount_codes"));
        Assert.Null(parameters.Force3ds);
        Assert.False(parameters.RawBodyData.ContainsKey("force_3ds"));
        Assert.Null(parameters.MandateMinAmountInrPaise);
        Assert.False(parameters.RawBodyData.ContainsKey("mandate_min_amount_inr_paise"));
        Assert.Null(parameters.OnDemand);
        Assert.False(parameters.RawBodyData.ContainsKey("on_demand"));
        Assert.Null(parameters.OneTimeProductCart);
        Assert.False(parameters.RawBodyData.ContainsKey("one_time_product_cart"));
        Assert.Null(parameters.PaymentLink);
        Assert.False(parameters.RawBodyData.ContainsKey("payment_link"));
        Assert.Null(parameters.PaymentMethodID);
        Assert.False(parameters.RawBodyData.ContainsKey("payment_method_id"));
        Assert.Null(parameters.ReturnUrl);
        Assert.False(parameters.RawBodyData.ContainsKey("return_url"));
        Assert.Null(parameters.ShortLink);
        Assert.False(parameters.RawBodyData.ContainsKey("short_link"));
        Assert.Null(parameters.TaxID);
        Assert.False(parameters.RawBodyData.ContainsKey("tax_id"));
        Assert.Null(parameters.TrialPeriodDays);
        Assert.False(parameters.RawBodyData.ContainsKey("trial_period_days"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new SubscriptionCreateParams
        {
            Billing = new()
            {
                Country = Misc::CountryCode.Af,
                City = "city",
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            Customer = new Payments::AttachExistingCustomer("customer_id"),
            ProductID = "product_id",
            Quantity = 0,
            Metadata = new Dictionary<string, Misc::MetadataItem>() { { "foo", "string" } },
            RedirectImmediately = true,
            RequirePhoneNumber = true,
            ShowSavedPaymentMethods = true,

            Addons = null,
            AllowUpsell = null,
            AllowedPaymentMethodTypes = null,
            BillingCurrency = null,
            CustomerBusinessName = null,
            DiscountCode = null,
            DiscountCodes = null,
            Force3ds = null,
            MandateMinAmountInrPaise = null,
            OnDemand = null,
            OneTimeProductCart = null,
            PaymentLink = null,
            PaymentMethodID = null,
            ReturnUrl = null,
            ShortLink = null,
            TaxID = null,
            TrialPeriodDays = null,
        };

        Assert.Null(parameters.Addons);
        Assert.True(parameters.RawBodyData.ContainsKey("addons"));
        Assert.Null(parameters.AllowUpsell);
        Assert.True(parameters.RawBodyData.ContainsKey("allow_upsell"));
        Assert.Null(parameters.AllowedPaymentMethodTypes);
        Assert.True(parameters.RawBodyData.ContainsKey("allowed_payment_method_types"));
        Assert.Null(parameters.BillingCurrency);
        Assert.True(parameters.RawBodyData.ContainsKey("billing_currency"));
        Assert.Null(parameters.CustomerBusinessName);
        Assert.True(parameters.RawBodyData.ContainsKey("customer_business_name"));
        Assert.Null(parameters.DiscountCode);
        Assert.True(parameters.RawBodyData.ContainsKey("discount_code"));
        Assert.Null(parameters.DiscountCodes);
        Assert.True(parameters.RawBodyData.ContainsKey("discount_codes"));
        Assert.Null(parameters.Force3ds);
        Assert.True(parameters.RawBodyData.ContainsKey("force_3ds"));
        Assert.Null(parameters.MandateMinAmountInrPaise);
        Assert.True(parameters.RawBodyData.ContainsKey("mandate_min_amount_inr_paise"));
        Assert.Null(parameters.OnDemand);
        Assert.True(parameters.RawBodyData.ContainsKey("on_demand"));
        Assert.Null(parameters.OneTimeProductCart);
        Assert.True(parameters.RawBodyData.ContainsKey("one_time_product_cart"));
        Assert.Null(parameters.PaymentLink);
        Assert.True(parameters.RawBodyData.ContainsKey("payment_link"));
        Assert.Null(parameters.PaymentMethodID);
        Assert.True(parameters.RawBodyData.ContainsKey("payment_method_id"));
        Assert.Null(parameters.ReturnUrl);
        Assert.True(parameters.RawBodyData.ContainsKey("return_url"));
        Assert.Null(parameters.ShortLink);
        Assert.True(parameters.RawBodyData.ContainsKey("short_link"));
        Assert.Null(parameters.TaxID);
        Assert.True(parameters.RawBodyData.ContainsKey("tax_id"));
        Assert.Null(parameters.TrialPeriodDays);
        Assert.True(parameters.RawBodyData.ContainsKey("trial_period_days"));
    }

    [Fact]
    public void Url_Works()
    {
        SubscriptionCreateParams parameters = new()
        {
            Billing = new()
            {
                Country = Misc::CountryCode.Af,
                City = "city",
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            Customer = new Payments::AttachExistingCustomer("customer_id"),
            ProductID = "product_id",
            Quantity = 0,
        };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(new Uri("https://live.dodopayments.com/subscriptions"), url)
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new SubscriptionCreateParams
        {
            Billing = new()
            {
                Country = Misc::CountryCode.Af,
                City = "city",
                State = "state",
                Street = "street",
                Zipcode = "zipcode",
            },
            Customer = new Payments::AttachExistingCustomer("customer_id"),
            ProductID = "product_id",
            Quantity = 0,
            Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
            AllowUpsell = true,
            AllowedPaymentMethodTypes = [Payments::PaymentMethodTypes.Ach],
            BillingCurrency = Misc::Currency.Aed,
            CustomerBusinessName = "customer_business_name",
            DiscountCode = "discount_code",
            DiscountCodes = ["string"],
            Force3ds = true,
            MandateMinAmountInrPaise = 0,
            Metadata = new Dictionary<string, Misc::MetadataItem>() { { "foo", "string" } },
            OnDemand = new()
            {
                MandateOnly = true,
                AdaptiveCurrencyFeesInclusive = true,
                ProductCurrency = Misc::Currency.Aed,
                ProductDescription = "product_description",
                ProductPrice = 0,
            },
            OneTimeProductCart =
            [
                new()
                {
                    ProductID = "product_id",
                    Quantity = 0,
                    Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                    Amount = 0,
                },
            ],
            PaymentLink = true,
            PaymentMethodID = "payment_method_id",
            RedirectImmediately = true,
            RequirePhoneNumber = true,
            ReturnUrl = "return_url",
            ShortLink = true,
            ShowSavedPaymentMethods = true,
            TaxID = "tax_id",
            TrialPeriodDays = 0,
        };

        SubscriptionCreateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
