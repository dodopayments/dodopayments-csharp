using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.CheckoutSessions;

namespace DodoPayments.Client.Tests.Models.CheckoutSessions;

public class CheckoutSessionFlagsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CheckoutSessionFlags
        {
            AllowCurrencySelection = true,
            AllowCustomerEditingBusinessName = true,
            AllowCustomerEditingCity = true,
            AllowCustomerEditingCountry = true,
            AllowCustomerEditingEmail = true,
            AllowCustomerEditingName = true,
            AllowCustomerEditingState = true,
            AllowCustomerEditingStreet = true,
            AllowCustomerEditingTaxID = true,
            AllowCustomerEditingZipcode = true,
            AllowDiscountCode = true,
            AllowEditingAddons = true,
            AllowPhoneNumberCollection = true,
            AllowTaxID = true,
            AllowUpsell = true,
            AlwaysCreateNewCustomer = true,
            RedirectImmediately = true,
            RequireCardholderName = true,
            RequirePhoneNumber = true,
            RequireTaxID = true,
            RequireTermsAcceptance = true,
            SinglePage = true,
        };

        bool expectedAllowCurrencySelection = true;
        bool expectedAllowCustomerEditingBusinessName = true;
        bool expectedAllowCustomerEditingCity = true;
        bool expectedAllowCustomerEditingCountry = true;
        bool expectedAllowCustomerEditingEmail = true;
        bool expectedAllowCustomerEditingName = true;
        bool expectedAllowCustomerEditingState = true;
        bool expectedAllowCustomerEditingStreet = true;
        bool expectedAllowCustomerEditingTaxID = true;
        bool expectedAllowCustomerEditingZipcode = true;
        bool expectedAllowDiscountCode = true;
        bool expectedAllowEditingAddons = true;
        bool expectedAllowPhoneNumberCollection = true;
        bool expectedAllowTaxID = true;
        bool expectedAllowUpsell = true;
        bool expectedAlwaysCreateNewCustomer = true;
        bool expectedRedirectImmediately = true;
        bool expectedRequireCardholderName = true;
        bool expectedRequirePhoneNumber = true;
        bool expectedRequireTaxID = true;
        bool expectedRequireTermsAcceptance = true;
        bool expectedSinglePage = true;

        Assert.Equal(expectedAllowCurrencySelection, model.AllowCurrencySelection);
        Assert.Equal(
            expectedAllowCustomerEditingBusinessName,
            model.AllowCustomerEditingBusinessName
        );
        Assert.Equal(expectedAllowCustomerEditingCity, model.AllowCustomerEditingCity);
        Assert.Equal(expectedAllowCustomerEditingCountry, model.AllowCustomerEditingCountry);
        Assert.Equal(expectedAllowCustomerEditingEmail, model.AllowCustomerEditingEmail);
        Assert.Equal(expectedAllowCustomerEditingName, model.AllowCustomerEditingName);
        Assert.Equal(expectedAllowCustomerEditingState, model.AllowCustomerEditingState);
        Assert.Equal(expectedAllowCustomerEditingStreet, model.AllowCustomerEditingStreet);
        Assert.Equal(expectedAllowCustomerEditingTaxID, model.AllowCustomerEditingTaxID);
        Assert.Equal(expectedAllowCustomerEditingZipcode, model.AllowCustomerEditingZipcode);
        Assert.Equal(expectedAllowDiscountCode, model.AllowDiscountCode);
        Assert.Equal(expectedAllowEditingAddons, model.AllowEditingAddons);
        Assert.Equal(expectedAllowPhoneNumberCollection, model.AllowPhoneNumberCollection);
        Assert.Equal(expectedAllowTaxID, model.AllowTaxID);
        Assert.Equal(expectedAllowUpsell, model.AllowUpsell);
        Assert.Equal(expectedAlwaysCreateNewCustomer, model.AlwaysCreateNewCustomer);
        Assert.Equal(expectedRedirectImmediately, model.RedirectImmediately);
        Assert.Equal(expectedRequireCardholderName, model.RequireCardholderName);
        Assert.Equal(expectedRequirePhoneNumber, model.RequirePhoneNumber);
        Assert.Equal(expectedRequireTaxID, model.RequireTaxID);
        Assert.Equal(expectedRequireTermsAcceptance, model.RequireTermsAcceptance);
        Assert.Equal(expectedSinglePage, model.SinglePage);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CheckoutSessionFlags
        {
            AllowCurrencySelection = true,
            AllowCustomerEditingBusinessName = true,
            AllowCustomerEditingCity = true,
            AllowCustomerEditingCountry = true,
            AllowCustomerEditingEmail = true,
            AllowCustomerEditingName = true,
            AllowCustomerEditingState = true,
            AllowCustomerEditingStreet = true,
            AllowCustomerEditingTaxID = true,
            AllowCustomerEditingZipcode = true,
            AllowDiscountCode = true,
            AllowEditingAddons = true,
            AllowPhoneNumberCollection = true,
            AllowTaxID = true,
            AllowUpsell = true,
            AlwaysCreateNewCustomer = true,
            RedirectImmediately = true,
            RequireCardholderName = true,
            RequirePhoneNumber = true,
            RequireTaxID = true,
            RequireTermsAcceptance = true,
            SinglePage = true,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CheckoutSessionFlags>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CheckoutSessionFlags
        {
            AllowCurrencySelection = true,
            AllowCustomerEditingBusinessName = true,
            AllowCustomerEditingCity = true,
            AllowCustomerEditingCountry = true,
            AllowCustomerEditingEmail = true,
            AllowCustomerEditingName = true,
            AllowCustomerEditingState = true,
            AllowCustomerEditingStreet = true,
            AllowCustomerEditingTaxID = true,
            AllowCustomerEditingZipcode = true,
            AllowDiscountCode = true,
            AllowEditingAddons = true,
            AllowPhoneNumberCollection = true,
            AllowTaxID = true,
            AllowUpsell = true,
            AlwaysCreateNewCustomer = true,
            RedirectImmediately = true,
            RequireCardholderName = true,
            RequirePhoneNumber = true,
            RequireTaxID = true,
            RequireTermsAcceptance = true,
            SinglePage = true,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CheckoutSessionFlags>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        bool expectedAllowCurrencySelection = true;
        bool expectedAllowCustomerEditingBusinessName = true;
        bool expectedAllowCustomerEditingCity = true;
        bool expectedAllowCustomerEditingCountry = true;
        bool expectedAllowCustomerEditingEmail = true;
        bool expectedAllowCustomerEditingName = true;
        bool expectedAllowCustomerEditingState = true;
        bool expectedAllowCustomerEditingStreet = true;
        bool expectedAllowCustomerEditingTaxID = true;
        bool expectedAllowCustomerEditingZipcode = true;
        bool expectedAllowDiscountCode = true;
        bool expectedAllowEditingAddons = true;
        bool expectedAllowPhoneNumberCollection = true;
        bool expectedAllowTaxID = true;
        bool expectedAllowUpsell = true;
        bool expectedAlwaysCreateNewCustomer = true;
        bool expectedRedirectImmediately = true;
        bool expectedRequireCardholderName = true;
        bool expectedRequirePhoneNumber = true;
        bool expectedRequireTaxID = true;
        bool expectedRequireTermsAcceptance = true;
        bool expectedSinglePage = true;

        Assert.Equal(expectedAllowCurrencySelection, deserialized.AllowCurrencySelection);
        Assert.Equal(
            expectedAllowCustomerEditingBusinessName,
            deserialized.AllowCustomerEditingBusinessName
        );
        Assert.Equal(expectedAllowCustomerEditingCity, deserialized.AllowCustomerEditingCity);
        Assert.Equal(expectedAllowCustomerEditingCountry, deserialized.AllowCustomerEditingCountry);
        Assert.Equal(expectedAllowCustomerEditingEmail, deserialized.AllowCustomerEditingEmail);
        Assert.Equal(expectedAllowCustomerEditingName, deserialized.AllowCustomerEditingName);
        Assert.Equal(expectedAllowCustomerEditingState, deserialized.AllowCustomerEditingState);
        Assert.Equal(expectedAllowCustomerEditingStreet, deserialized.AllowCustomerEditingStreet);
        Assert.Equal(expectedAllowCustomerEditingTaxID, deserialized.AllowCustomerEditingTaxID);
        Assert.Equal(expectedAllowCustomerEditingZipcode, deserialized.AllowCustomerEditingZipcode);
        Assert.Equal(expectedAllowDiscountCode, deserialized.AllowDiscountCode);
        Assert.Equal(expectedAllowEditingAddons, deserialized.AllowEditingAddons);
        Assert.Equal(expectedAllowPhoneNumberCollection, deserialized.AllowPhoneNumberCollection);
        Assert.Equal(expectedAllowTaxID, deserialized.AllowTaxID);
        Assert.Equal(expectedAllowUpsell, deserialized.AllowUpsell);
        Assert.Equal(expectedAlwaysCreateNewCustomer, deserialized.AlwaysCreateNewCustomer);
        Assert.Equal(expectedRedirectImmediately, deserialized.RedirectImmediately);
        Assert.Equal(expectedRequireCardholderName, deserialized.RequireCardholderName);
        Assert.Equal(expectedRequirePhoneNumber, deserialized.RequirePhoneNumber);
        Assert.Equal(expectedRequireTaxID, deserialized.RequireTaxID);
        Assert.Equal(expectedRequireTermsAcceptance, deserialized.RequireTermsAcceptance);
        Assert.Equal(expectedSinglePage, deserialized.SinglePage);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new CheckoutSessionFlags
        {
            AllowCurrencySelection = true,
            AllowCustomerEditingBusinessName = true,
            AllowCustomerEditingCity = true,
            AllowCustomerEditingCountry = true,
            AllowCustomerEditingEmail = true,
            AllowCustomerEditingName = true,
            AllowCustomerEditingState = true,
            AllowCustomerEditingStreet = true,
            AllowCustomerEditingTaxID = true,
            AllowCustomerEditingZipcode = true,
            AllowDiscountCode = true,
            AllowEditingAddons = true,
            AllowPhoneNumberCollection = true,
            AllowTaxID = true,
            AllowUpsell = true,
            AlwaysCreateNewCustomer = true,
            RedirectImmediately = true,
            RequireCardholderName = true,
            RequirePhoneNumber = true,
            RequireTaxID = true,
            RequireTermsAcceptance = true,
            SinglePage = true,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new CheckoutSessionFlags { };

        Assert.Null(model.AllowCurrencySelection);
        Assert.False(model.RawData.ContainsKey("allow_currency_selection"));
        Assert.Null(model.AllowCustomerEditingBusinessName);
        Assert.False(model.RawData.ContainsKey("allow_customer_editing_business_name"));
        Assert.Null(model.AllowCustomerEditingCity);
        Assert.False(model.RawData.ContainsKey("allow_customer_editing_city"));
        Assert.Null(model.AllowCustomerEditingCountry);
        Assert.False(model.RawData.ContainsKey("allow_customer_editing_country"));
        Assert.Null(model.AllowCustomerEditingEmail);
        Assert.False(model.RawData.ContainsKey("allow_customer_editing_email"));
        Assert.Null(model.AllowCustomerEditingName);
        Assert.False(model.RawData.ContainsKey("allow_customer_editing_name"));
        Assert.Null(model.AllowCustomerEditingState);
        Assert.False(model.RawData.ContainsKey("allow_customer_editing_state"));
        Assert.Null(model.AllowCustomerEditingStreet);
        Assert.False(model.RawData.ContainsKey("allow_customer_editing_street"));
        Assert.Null(model.AllowCustomerEditingTaxID);
        Assert.False(model.RawData.ContainsKey("allow_customer_editing_tax_id"));
        Assert.Null(model.AllowCustomerEditingZipcode);
        Assert.False(model.RawData.ContainsKey("allow_customer_editing_zipcode"));
        Assert.Null(model.AllowDiscountCode);
        Assert.False(model.RawData.ContainsKey("allow_discount_code"));
        Assert.Null(model.AllowEditingAddons);
        Assert.False(model.RawData.ContainsKey("allow_editing_addons"));
        Assert.Null(model.AllowPhoneNumberCollection);
        Assert.False(model.RawData.ContainsKey("allow_phone_number_collection"));
        Assert.Null(model.AllowTaxID);
        Assert.False(model.RawData.ContainsKey("allow_tax_id"));
        Assert.Null(model.AllowUpsell);
        Assert.False(model.RawData.ContainsKey("allow_upsell"));
        Assert.Null(model.AlwaysCreateNewCustomer);
        Assert.False(model.RawData.ContainsKey("always_create_new_customer"));
        Assert.Null(model.RedirectImmediately);
        Assert.False(model.RawData.ContainsKey("redirect_immediately"));
        Assert.Null(model.RequireCardholderName);
        Assert.False(model.RawData.ContainsKey("require_cardholder_name"));
        Assert.Null(model.RequirePhoneNumber);
        Assert.False(model.RawData.ContainsKey("require_phone_number"));
        Assert.Null(model.RequireTaxID);
        Assert.False(model.RawData.ContainsKey("require_tax_id"));
        Assert.Null(model.RequireTermsAcceptance);
        Assert.False(model.RawData.ContainsKey("require_terms_acceptance"));
        Assert.Null(model.SinglePage);
        Assert.False(model.RawData.ContainsKey("single_page"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new CheckoutSessionFlags { };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new CheckoutSessionFlags
        {
            // Null should be interpreted as omitted for these properties
            AllowCurrencySelection = null,
            AllowCustomerEditingBusinessName = null,
            AllowCustomerEditingCity = null,
            AllowCustomerEditingCountry = null,
            AllowCustomerEditingEmail = null,
            AllowCustomerEditingName = null,
            AllowCustomerEditingState = null,
            AllowCustomerEditingStreet = null,
            AllowCustomerEditingTaxID = null,
            AllowCustomerEditingZipcode = null,
            AllowDiscountCode = null,
            AllowEditingAddons = null,
            AllowPhoneNumberCollection = null,
            AllowTaxID = null,
            AllowUpsell = null,
            AlwaysCreateNewCustomer = null,
            RedirectImmediately = null,
            RequireCardholderName = null,
            RequirePhoneNumber = null,
            RequireTaxID = null,
            RequireTermsAcceptance = null,
            SinglePage = null,
        };

        Assert.Null(model.AllowCurrencySelection);
        Assert.False(model.RawData.ContainsKey("allow_currency_selection"));
        Assert.Null(model.AllowCustomerEditingBusinessName);
        Assert.False(model.RawData.ContainsKey("allow_customer_editing_business_name"));
        Assert.Null(model.AllowCustomerEditingCity);
        Assert.False(model.RawData.ContainsKey("allow_customer_editing_city"));
        Assert.Null(model.AllowCustomerEditingCountry);
        Assert.False(model.RawData.ContainsKey("allow_customer_editing_country"));
        Assert.Null(model.AllowCustomerEditingEmail);
        Assert.False(model.RawData.ContainsKey("allow_customer_editing_email"));
        Assert.Null(model.AllowCustomerEditingName);
        Assert.False(model.RawData.ContainsKey("allow_customer_editing_name"));
        Assert.Null(model.AllowCustomerEditingState);
        Assert.False(model.RawData.ContainsKey("allow_customer_editing_state"));
        Assert.Null(model.AllowCustomerEditingStreet);
        Assert.False(model.RawData.ContainsKey("allow_customer_editing_street"));
        Assert.Null(model.AllowCustomerEditingTaxID);
        Assert.False(model.RawData.ContainsKey("allow_customer_editing_tax_id"));
        Assert.Null(model.AllowCustomerEditingZipcode);
        Assert.False(model.RawData.ContainsKey("allow_customer_editing_zipcode"));
        Assert.Null(model.AllowDiscountCode);
        Assert.False(model.RawData.ContainsKey("allow_discount_code"));
        Assert.Null(model.AllowEditingAddons);
        Assert.False(model.RawData.ContainsKey("allow_editing_addons"));
        Assert.Null(model.AllowPhoneNumberCollection);
        Assert.False(model.RawData.ContainsKey("allow_phone_number_collection"));
        Assert.Null(model.AllowTaxID);
        Assert.False(model.RawData.ContainsKey("allow_tax_id"));
        Assert.Null(model.AllowUpsell);
        Assert.False(model.RawData.ContainsKey("allow_upsell"));
        Assert.Null(model.AlwaysCreateNewCustomer);
        Assert.False(model.RawData.ContainsKey("always_create_new_customer"));
        Assert.Null(model.RedirectImmediately);
        Assert.False(model.RawData.ContainsKey("redirect_immediately"));
        Assert.Null(model.RequireCardholderName);
        Assert.False(model.RawData.ContainsKey("require_cardholder_name"));
        Assert.Null(model.RequirePhoneNumber);
        Assert.False(model.RawData.ContainsKey("require_phone_number"));
        Assert.Null(model.RequireTaxID);
        Assert.False(model.RawData.ContainsKey("require_tax_id"));
        Assert.Null(model.RequireTermsAcceptance);
        Assert.False(model.RawData.ContainsKey("require_terms_acceptance"));
        Assert.Null(model.SinglePage);
        Assert.False(model.RawData.ContainsKey("single_page"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new CheckoutSessionFlags
        {
            // Null should be interpreted as omitted for these properties
            AllowCurrencySelection = null,
            AllowCustomerEditingBusinessName = null,
            AllowCustomerEditingCity = null,
            AllowCustomerEditingCountry = null,
            AllowCustomerEditingEmail = null,
            AllowCustomerEditingName = null,
            AllowCustomerEditingState = null,
            AllowCustomerEditingStreet = null,
            AllowCustomerEditingTaxID = null,
            AllowCustomerEditingZipcode = null,
            AllowDiscountCode = null,
            AllowEditingAddons = null,
            AllowPhoneNumberCollection = null,
            AllowTaxID = null,
            AllowUpsell = null,
            AlwaysCreateNewCustomer = null,
            RedirectImmediately = null,
            RequireCardholderName = null,
            RequirePhoneNumber = null,
            RequireTaxID = null,
            RequireTermsAcceptance = null,
            SinglePage = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CheckoutSessionFlags
        {
            AllowCurrencySelection = true,
            AllowCustomerEditingBusinessName = true,
            AllowCustomerEditingCity = true,
            AllowCustomerEditingCountry = true,
            AllowCustomerEditingEmail = true,
            AllowCustomerEditingName = true,
            AllowCustomerEditingState = true,
            AllowCustomerEditingStreet = true,
            AllowCustomerEditingTaxID = true,
            AllowCustomerEditingZipcode = true,
            AllowDiscountCode = true,
            AllowEditingAddons = true,
            AllowPhoneNumberCollection = true,
            AllowTaxID = true,
            AllowUpsell = true,
            AlwaysCreateNewCustomer = true,
            RedirectImmediately = true,
            RequireCardholderName = true,
            RequirePhoneNumber = true,
            RequireTaxID = true,
            RequireTermsAcceptance = true,
            SinglePage = true,
        };

        CheckoutSessionFlags copied = new(model);

        Assert.Equal(model, copied);
    }
}
