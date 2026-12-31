using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;

namespace DodoPayments.Client.Models.CheckoutSessions;

[JsonConverter(typeof(JsonModelConverter<CheckoutSessionFlags, CheckoutSessionFlagsFromRaw>))]
public sealed record class CheckoutSessionFlags : JsonModel
{
    /// <summary>
    /// if customer is allowed to change currency, set it to true
    ///
    /// <para>Default is true</para>
    /// </summary>
    public bool? AllowCurrencySelection
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("allow_currency_selection");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("allow_currency_selection", value);
        }
    }

    /// <summary>
    /// If true, the customer can supply or edit the business name associated with
    /// the tax id during checkout. Works independently of `allow_customer_editing_tax_id`
    /// — either flag (or `allow_tax_id`) is sufficient to let the customer override
    /// the session's business name. Typically set together with `allow_customer_editing_tax_id`.
    ///
    /// <para>Default is false</para>
    /// </summary>
    public bool? AllowCustomerEditingBusinessName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("allow_customer_editing_business_name");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("allow_customer_editing_business_name", value);
        }
    }

    public bool? AllowCustomerEditingCity
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("allow_customer_editing_city");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("allow_customer_editing_city", value);
        }
    }

    public bool? AllowCustomerEditingCountry
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("allow_customer_editing_country");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("allow_customer_editing_country", value);
        }
    }

    public bool? AllowCustomerEditingEmail
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("allow_customer_editing_email");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("allow_customer_editing_email", value);
        }
    }

    public bool? AllowCustomerEditingName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("allow_customer_editing_name");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("allow_customer_editing_name", value);
        }
    }

    public bool? AllowCustomerEditingState
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("allow_customer_editing_state");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("allow_customer_editing_state", value);
        }
    }

    public bool? AllowCustomerEditingStreet
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("allow_customer_editing_street");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("allow_customer_editing_street", value);
        }
    }

    public bool? AllowCustomerEditingTaxID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("allow_customer_editing_tax_id");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("allow_customer_editing_tax_id", value);
        }
    }

    public bool? AllowCustomerEditingZipcode
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("allow_customer_editing_zipcode");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("allow_customer_editing_zipcode", value);
        }
    }

    /// <summary>
    /// If the customer is allowed to apply discount code, set it to true.
    ///
    /// <para>If this flag is false, the customer cannot change the discount codes.
    /// The discount codes that you give when you create the session still apply.</para>
    ///
    /// <para>Default is true</para>
    /// </summary>
    public bool? AllowDiscountCode
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("allow_discount_code");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("allow_discount_code", value);
        }
    }

    /// <summary>
    /// If true, the customer can add or remove addons on a subscription product during checkout.
    ///
    /// <para>Default is false</para>
    /// </summary>
    public bool? AllowEditingAddons
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("allow_editing_addons");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("allow_editing_addons", value);
        }
    }

    /// <summary>
    /// If phone number is collected from customer, set it to rue
    ///
    /// <para>Default is true</para>
    /// </summary>
    public bool? AllowPhoneNumberCollection
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("allow_phone_number_collection");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("allow_phone_number_collection", value);
        }
    }

    /// <summary>
    /// If the customer is allowed to add tax id, set it to true
    ///
    /// <para>Default is true</para>
    /// </summary>
    public bool? AllowTaxID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("allow_tax_id");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("allow_tax_id", value);
        }
    }

    /// <summary>
    /// If false, the customer gets no upsell offers after this purchase.
    ///
    /// <para>The offers come from the live upsell funnel of a product in the cart.</para>
    ///
    /// <para>Default is true</para>
    /// </summary>
    public bool? AllowUpsell
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("allow_upsell");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("allow_upsell", value);
        }
    }

    /// <summary>
    /// Set to true if a new customer object should be created. By default email
    /// is used to find an existing customer to attach the session to
    ///
    /// <para>Default is false</para>
    /// </summary>
    public bool? AlwaysCreateNewCustomer
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("always_create_new_customer");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("always_create_new_customer", value);
        }
    }

    /// <summary>
    /// If true, redirects the customer immediately after payment completion
    ///
    /// <para>Default is false</para>
    /// </summary>
    public bool? RedirectImmediately
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("redirect_immediately");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("redirect_immediately", value);
        }
    }

    /// <summary>
    /// If true, the customer must give the name on the card to pay by card. Apple
    /// Pay and Google Pay also collect the payer name, and the payment stores it
    /// as the card holder name. The checkout page enforces this. Other payment methods
    /// ignore it.
    ///
    /// <para>Default is false</para>
    /// </summary>
    public bool? RequireCardholderName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("require_cardholder_name");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("require_cardholder_name", value);
        }
    }

    /// <summary>
    /// If true, the customer must provide a phone number to complete checkout. Requires
    /// `allow_phone_number_collection` to also be true.
    ///
    /// <para>Default is false</para>
    /// </summary>
    public bool? RequirePhoneNumber
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("require_phone_number");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("require_phone_number", value);
        }
    }

    /// <summary>
    /// If true, the customer must give a tax id to check out as a business. A tax
    /// id is the GST number in India, or the VAT number in the EU. You must also
    /// set `allow_tax_id` to true.
    ///
    /// <para>On the checkout page, this field does not change checkout for a customer
    /// who buys as an individual.</para>
    ///
    /// <para>A `confirm: true` request skips the checkout page. The request must
    /// contain `tax_id`.</para>
    ///
    /// <para>Default is false</para>
    /// </summary>
    public bool? RequireTaxID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("require_tax_id");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("require_tax_id", value);
        }
    }

    /// <summary>
    /// If true, the checkout page shows a checkbox for each brand of the purchase
    /// with policy links. Set the links with `PUT /brands/{id}/policies`. The customer
    /// must tick each checkbox before the payment. Dodo records each acceptance
    /// with the payment.
    ///
    /// <para>A minimum of one brand of the checkout must have policy links. You cannot
    /// use this flag with `confirm: true`.</para>
    ///
    /// <para>Default is false</para>
    /// </summary>
    public bool? RequireTermsAcceptance
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("require_terms_acceptance");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("require_terms_acceptance", value);
        }
    }

    /// <summary>
    /// If true, the session uses the single-page checkout flow. The page initializes
    /// the payment at load time and confirms it in place, with no separate payment page.
    ///
    /// <para>If false, the session uses the two-page flow.</para>
    ///
    /// <para>If you do not set it, Dodo Payments selects the flow for the session.</para>
    /// </summary>
    public bool? SinglePage
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("single_page");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("single_page", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.AllowCurrencySelection;
        _ = this.AllowCustomerEditingBusinessName;
        _ = this.AllowCustomerEditingCity;
        _ = this.AllowCustomerEditingCountry;
        _ = this.AllowCustomerEditingEmail;
        _ = this.AllowCustomerEditingName;
        _ = this.AllowCustomerEditingState;
        _ = this.AllowCustomerEditingStreet;
        _ = this.AllowCustomerEditingTaxID;
        _ = this.AllowCustomerEditingZipcode;
        _ = this.AllowDiscountCode;
        _ = this.AllowEditingAddons;
        _ = this.AllowPhoneNumberCollection;
        _ = this.AllowTaxID;
        _ = this.AllowUpsell;
        _ = this.AlwaysCreateNewCustomer;
        _ = this.RedirectImmediately;
        _ = this.RequireCardholderName;
        _ = this.RequirePhoneNumber;
        _ = this.RequireTaxID;
        _ = this.RequireTermsAcceptance;
        _ = this.SinglePage;
    }

    public CheckoutSessionFlags() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CheckoutSessionFlags(CheckoutSessionFlags checkoutSessionFlags)
        : base(checkoutSessionFlags) { }
#pragma warning restore CS8618

    public CheckoutSessionFlags(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CheckoutSessionFlags(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CheckoutSessionFlagsFromRaw.FromRawUnchecked"/>
    public static CheckoutSessionFlags FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CheckoutSessionFlagsFromRaw : IFromRawJson<CheckoutSessionFlags>
{
    /// <inheritdoc/>
    public CheckoutSessionFlags FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CheckoutSessionFlags.FromRawUnchecked(rawData);
}
