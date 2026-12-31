using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;

namespace DodoPayments.Client.Models.CheckoutSessions;

[JsonConverter(
    typeof(JsonModelConverter<CheckoutSessionCustomization, CheckoutSessionCustomizationFromRaw>)
)]
public sealed record class CheckoutSessionCustomization : JsonModel
{
    /// <summary>
    /// Which checkout the buyer sees. `express` always uses the single-page checkout,
    /// whatever the value of `feature_flags.single_page`.
    ///
    /// <para>Default is `standard`</para>
    /// </summary>
    public ApiEnum<string, CheckoutVariant>? CheckoutVariant
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, CheckoutVariant>>(
                "checkout_variant"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("checkout_variant", value);
        }
    }

    /// <summary>
    /// Force the checkout interface to render in a specific language (e.g. `en`, `es`)
    /// </summary>
    public string? ForceLanguage
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("force_language");
        }
        init { this._rawData.Set("force_language", value); }
    }

    /// <summary>
    /// How the Google Pay button looks in a single-page checkout. `logo_only` hides
    /// the saved cards that Google can show on the button. It does not change the payment.
    ///
    /// <para>Default is `standard`</para>
    /// </summary>
    public ApiEnum<string, GooglePayButtonStyle>? GooglePayButtonStyle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, GooglePayButtonStyle>>(
                "google_pay_button_style"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("google_pay_button_style", value);
        }
    }

    /// <summary>
    /// How a single-page checkout shows the payment methods. Set it only with `feature_flags.single_page:
    /// true`. Otherwise, Dodo Payments can ignore it or refuse the request.
    ///
    /// <para>If you do not set it, Dodo Payments selects the layout.</para>
    /// </summary>
    public ApiEnum<string, PaymentMethodLayout>? PaymentMethodLayout
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, PaymentMethodLayout>>(
                "payment_method_layout"
            );
        }
        init { this._rawData.Set("payment_method_layout", value); }
    }

    /// <summary>
    /// Show a discount code field in an inline single-page checkout. Inline checkouts
    /// have no order summary, so the field is off unless you enable it here. It has
    /// no effect when `feature_flags.allow_discount_code` is false, or outside an
    /// inline single-page checkout.
    ///
    /// <para>Default is false</para>
    /// </summary>
    public bool? ShowInlineDiscountInput
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("show_inline_discount_input");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("show_inline_discount_input", value);
        }
    }

    /// <summary>
    /// Show the payment methods that are not express (wallet) methods in an express
    /// checkout. It has no effect when `checkout_variant` is `standard`.
    ///
    /// <para>Default is true</para>
    /// </summary>
    public bool? ShowNonExpressPaymentMethods
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("show_non_express_payment_methods");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("show_non_express_payment_methods", value);
        }
    }

    /// <summary>
    /// Show on demand tag
    ///
    /// <para>This field has no effect, because the checkout does not show the on-demand tag.</para>
    ///
    /// <para>Default is true</para>
    /// </summary>
    public bool? ShowOnDemandTag
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("show_on_demand_tag");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("show_on_demand_tag", value);
        }
    }

    /// <summary>
    /// Show order details by default
    ///
    /// <para>Default is true</para>
    /// </summary>
    public bool? ShowOrderDetails
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("show_order_details");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("show_order_details", value);
        }
    }

    /// <summary>
    /// Theme of the page (determines which mode - light/dark/system - to use)
    ///
    /// <para>If not provided, uses the business-configured theme from business_themes table.</para>
    /// </summary>
    public ApiEnum<string, Theme>? Theme
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, Theme>>("theme");
        }
        init { this._rawData.Set("theme", value); }
    }

    /// <summary>
    /// Optional custom theme configuration with colors for light and dark modes
    /// </summary>
    public ThemeConfig? ThemeConfig
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ThemeConfig>("theme_config");
        }
        init { this._rawData.Set("theme_config", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.CheckoutVariant?.Validate();
        _ = this.ForceLanguage;
        this.GooglePayButtonStyle?.Validate();
        this.PaymentMethodLayout?.Validate();
        _ = this.ShowInlineDiscountInput;
        _ = this.ShowNonExpressPaymentMethods;
        _ = this.ShowOnDemandTag;
        _ = this.ShowOrderDetails;
        this.Theme?.Validate();
        this.ThemeConfig?.Validate();
    }

    public CheckoutSessionCustomization() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CheckoutSessionCustomization(CheckoutSessionCustomization checkoutSessionCustomization)
        : base(checkoutSessionCustomization) { }
#pragma warning restore CS8618

    public CheckoutSessionCustomization(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CheckoutSessionCustomization(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CheckoutSessionCustomizationFromRaw.FromRawUnchecked"/>
    public static CheckoutSessionCustomization FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CheckoutSessionCustomizationFromRaw : IFromRawJson<CheckoutSessionCustomization>
{
    /// <inheritdoc/>
    public CheckoutSessionCustomization FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CheckoutSessionCustomization.FromRawUnchecked(rawData);
}

/// <summary>
/// Which checkout the buyer sees. `express` always uses the single-page checkout,
/// whatever the value of `feature_flags.single_page`.
///
/// <para>Default is `standard`</para>
/// </summary>
[JsonConverter(typeof(CheckoutVariantConverter))]
public enum CheckoutVariant
{
    Standard,
    Express,
}

sealed class CheckoutVariantConverter : JsonConverter<CheckoutVariant>
{
    public override CheckoutVariant Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "standard" => CheckoutVariant.Standard,
            "express" => CheckoutVariant.Express,
            _ => (CheckoutVariant)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CheckoutVariant value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CheckoutVariant.Standard => "standard",
                CheckoutVariant.Express => "express",
                _ => throw new DodoPaymentsInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// How the Google Pay button looks in a single-page checkout. `logo_only` hides
/// the saved cards that Google can show on the button. It does not change the payment.
///
/// <para>Default is `standard`</para>
/// </summary>
[JsonConverter(typeof(GooglePayButtonStyleConverter))]
public enum GooglePayButtonStyle
{
    Standard,
    LogoOnly,
}

sealed class GooglePayButtonStyleConverter : JsonConverter<GooglePayButtonStyle>
{
    public override GooglePayButtonStyle Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "standard" => GooglePayButtonStyle.Standard,
            "logo_only" => GooglePayButtonStyle.LogoOnly,
            _ => (GooglePayButtonStyle)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        GooglePayButtonStyle value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                GooglePayButtonStyle.Standard => "standard",
                GooglePayButtonStyle.LogoOnly => "logo_only",
                _ => throw new DodoPaymentsInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// How a single-page checkout shows the payment methods. Set it only with `feature_flags.single_page:
/// true`. Otherwise, Dodo Payments can ignore it or refuse the request.
///
/// <para>If you do not set it, Dodo Payments selects the layout.</para>
/// </summary>
[JsonConverter(typeof(PaymentMethodLayoutConverter))]
public enum PaymentMethodLayout
{
    Accordion,
    Tabs,
}

sealed class PaymentMethodLayoutConverter : JsonConverter<PaymentMethodLayout>
{
    public override PaymentMethodLayout Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "accordion" => PaymentMethodLayout.Accordion,
            "tabs" => PaymentMethodLayout.Tabs,
            _ => (PaymentMethodLayout)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        PaymentMethodLayout value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                PaymentMethodLayout.Accordion => "accordion",
                PaymentMethodLayout.Tabs => "tabs",
                _ => throw new DodoPaymentsInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// Theme of the page (determines which mode - light/dark/system - to use)
///
/// <para>If not provided, uses the business-configured theme from business_themes table.</para>
/// </summary>
[JsonConverter(typeof(ThemeConverter))]
public enum Theme
{
    Dark,
    Light,
    System,
}

sealed class ThemeConverter : JsonConverter<Theme>
{
    public override Theme Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "dark" => Theme.Dark,
            "light" => Theme.Light,
            "system" => Theme.System,
            _ => (Theme)(-1),
        };
    }

    public override void Write(Utf8JsonWriter writer, Theme value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                Theme.Dark => "dark",
                Theme.Light => "light",
                Theme.System => "system",
                _ => throw new DodoPaymentsInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
