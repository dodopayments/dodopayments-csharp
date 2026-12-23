using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;
using DodoPayments.Client.Models.Misc;
using DodoPayments.Client.Models.Products;
using DodoPayments.Client.Models.Products.LocalizedPrices;

namespace DodoPayments.Client.Models.Webhooks;

[JsonConverter(
    typeof(JsonModelConverter<ProductCreatedWebhookEvent, ProductCreatedWebhookEventFromRaw>)
)]
public sealed record class ProductCreatedWebhookEvent : JsonModel
{
    /// <summary>
    /// The business identifier
    /// </summary>
    public required string BusinessID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("business_id");
        }
        init { this._rawData.Set("business_id", value); }
    }

    /// <summary>
    /// A product, with `is_archived`. An archived product still loads.
    /// </summary>
    public required ProductCreatedWebhookEventData Data
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ProductCreatedWebhookEventData>("data");
        }
        init { this._rawData.Set("data", value); }
    }

    /// <summary>
    /// The timestamp of when the event occurred
    /// </summary>
    public required DateTimeOffset Timestamp
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("timestamp");
        }
        init { this._rawData.Set("timestamp", value); }
    }

    /// <summary>
    /// The event type
    /// </summary>
    public JsonElement Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.BusinessID;
        this.Data.Validate();
        _ = this.Timestamp;
        if (
            !JsonElement.DeepEquals(this.Type, JsonSerializer.SerializeToElement("product.created"))
        )
        {
            throw new DodoPaymentsInvalidDataException("Invalid value given for constant");
        }
    }

    public ProductCreatedWebhookEvent()
    {
        this.Type = JsonSerializer.SerializeToElement("product.created");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ProductCreatedWebhookEvent(ProductCreatedWebhookEvent productCreatedWebhookEvent)
        : base(productCreatedWebhookEvent) { }
#pragma warning restore CS8618

    public ProductCreatedWebhookEvent(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("product.created");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ProductCreatedWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ProductCreatedWebhookEventFromRaw.FromRawUnchecked"/>
    public static ProductCreatedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ProductCreatedWebhookEventFromRaw : IFromRawJson<ProductCreatedWebhookEvent>
{
    /// <inheritdoc/>
    public ProductCreatedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ProductCreatedWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// A product, with `is_archived`. An archived product still loads.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        ProductCreatedWebhookEventData,
        ProductCreatedWebhookEventDataFromRaw
    >)
)]
public sealed record class ProductCreatedWebhookEventData : JsonModel
{
    public required string BrandID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("brand_id");
        }
        init { this._rawData.Set("brand_id", value); }
    }

    /// <summary>
    /// Unique identifier for the business to which the product belongs.
    /// </summary>
    public required string BusinessID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("business_id");
        }
        init { this._rawData.Set("business_id", value); }
    }

    /// <summary>
    /// Timestamp when the product was created.
    /// </summary>
    public required DateTimeOffset CreatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("created_at");
        }
        init { this._rawData.Set("created_at", value); }
    }

    /// <summary>
    /// Attached credit entitlements with settings
    /// </summary>
    public required IReadOnlyList<CreditEntitlementMappingResponse> CreditEntitlements
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<CreditEntitlementMappingResponse>>(
                "credit_entitlements"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<CreditEntitlementMappingResponse>>(
                "credit_entitlements",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Attached entitlements (integration-based access grants)
    /// </summary>
    public required IReadOnlyList<ProductEntitlementSummary> Entitlements
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<ProductEntitlementSummary>>(
                "entitlements"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<ProductEntitlementSummary>>(
                "entitlements",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Indicates if the product is recurring (e.g., subscriptions).
    /// </summary>
    public required bool IsRecurring
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("is_recurring");
        }
        init { this._rawData.Set("is_recurring", value); }
    }

    /// <summary>
    /// Indicates whether the product requires a license key.
    /// </summary>
    [Obsolete("Use the dedicated entitlements API to configure license-key delivery.")]
    public required bool LicenseKeyEnabled
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("license_key_enabled");
        }
        init { this._rawData.Set("license_key_enabled", value); }
    }

    /// <summary>
    /// Arbitrary key-value metadata. Values can be string, integer, number, or boolean.
    /// </summary>
    public required IReadOnlyDictionary<string, MetadataItem> Metadata
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<FrozenDictionary<string, MetadataItem>>(
                "metadata"
            );
        }
        init
        {
            this._rawData.Set<FrozenDictionary<string, MetadataItem>>(
                "metadata",
                FrozenDictionary.ToFrozenDictionary(value)
            );
        }
    }

    /// <summary>
    /// One-time price details.
    /// </summary>
    public required Price Price
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<Price>("price");
        }
        init { this._rawData.Set("price", value); }
    }

    /// <summary>
    /// Unique identifier for the product.
    /// </summary>
    public required string ProductID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("product_id");
        }
        init { this._rawData.Set("product_id", value); }
    }

    /// <summary>
    /// Represents the different categories of taxation applicable to various products
    /// and services.
    /// </summary>
    public required ApiEnum<string, TaxCategory> TaxCategory
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, TaxCategory>>("tax_category");
        }
        init { this._rawData.Set("tax_category", value); }
    }

    /// <summary>
    /// Timestamp when the product was last updated.
    /// </summary>
    public required DateTimeOffset UpdatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("updated_at");
        }
        init { this._rawData.Set("updated_at", value); }
    }

    /// <summary>
    /// Available Addons for subscription products
    /// </summary>
    public IReadOnlyList<string>? Addons
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<string>>("addons");
        }
        init
        {
            this._rawData.Set<ImmutableArray<string>?>(
                "addons",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Description of the product, optional.
    /// </summary>
    public string? Description
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("description");
        }
        init { this._rawData.Set("description", value); }
    }

    /// <summary>
    /// Digital-product-delivery payload, present on grants for `digital_files` entitlements.
    /// Each file carries a short-lived presigned download URL.
    /// </summary>
    public ProductDigitalProductDelivery? DigitalProductDelivery
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ProductDigitalProductDelivery>(
                "digital_product_delivery"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("digital_product_delivery", value);
        }
    }

    /// <summary>
    /// URL of the product image, optional.
    /// </summary>
    public string? Image
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("image");
        }
        init { this._rawData.Set("image", value); }
    }

    /// <summary>
    /// Message sent upon license key activation, if applicable.
    /// </summary>
    [Obsolete("Use the dedicated entitlements API to configure license-key delivery.")]
    public string? LicenseKeyActivationMessage
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("license_key_activation_message");
        }
        init { this._rawData.Set("license_key_activation_message", value); }
    }

    /// <summary>
    /// Limit on the number of activations for the license key, if enabled.
    /// </summary>
    [Obsolete("Use the dedicated entitlements API to configure license-key delivery.")]
    public int? LicenseKeyActivationsLimit
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("license_key_activations_limit");
        }
        init { this._rawData.Set("license_key_activations_limit", value); }
    }

    public LicenseKeyDuration? LicenseKeyDuration
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<LicenseKeyDuration>("license_key_duration");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("license_key_duration", value);
        }
    }

    /// <summary>
    /// Name of the product, optional.
    /// </summary>
    public string? Name
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("name");
        }
        init { this._rawData.Set("name", value); }
    }

    public ApiEnum<string, PricingMode>? PricingMode
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, PricingMode>>("pricing_mode");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("pricing_mode", value);
        }
    }

    /// <summary>
    /// The product collection ID this product belongs to, if any
    /// </summary>
    public string? ProductCollectionID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("product_collection_id");
        }
        init { this._rawData.Set("product_collection_id", value); }
    }

    /// <summary>
    /// The note that the receipt email and the receipt PDF of a purchase show for
    /// this product. `null` shows that the product has no note.
    /// </summary>
    public string? ReceiptNote
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("receipt_note");
        }
        init { this._rawData.Set("receipt_note", value); }
    }

    /// <summary>
    /// `true` when the merchant archived the product.
    /// </summary>
    public required bool IsArchived
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("is_archived");
        }
        init { this._rawData.Set("is_archived", value); }
    }

    public static implicit operator Product(
        ProductCreatedWebhookEventData productCreatedWebhookEventData
    ) =>
        new()
        {
            BrandID = productCreatedWebhookEventData.BrandID,
            BusinessID = productCreatedWebhookEventData.BusinessID,
            CreatedAt = productCreatedWebhookEventData.CreatedAt,
            CreditEntitlements = productCreatedWebhookEventData.CreditEntitlements,
            Entitlements = productCreatedWebhookEventData.Entitlements,
            IsRecurring = productCreatedWebhookEventData.IsRecurring,
            LicenseKeyEnabled = productCreatedWebhookEventData.LicenseKeyEnabled,
            Metadata = productCreatedWebhookEventData.Metadata,
            Price = productCreatedWebhookEventData.Price,
            ProductID = productCreatedWebhookEventData.ProductID,
            TaxCategory = productCreatedWebhookEventData.TaxCategory,
            UpdatedAt = productCreatedWebhookEventData.UpdatedAt,
            Addons = productCreatedWebhookEventData.Addons,
            Description = productCreatedWebhookEventData.Description,
            DigitalProductDelivery = productCreatedWebhookEventData.DigitalProductDelivery,
            Image = productCreatedWebhookEventData.Image,
            LicenseKeyActivationMessage =
                productCreatedWebhookEventData.LicenseKeyActivationMessage,
            LicenseKeyActivationsLimit = productCreatedWebhookEventData.LicenseKeyActivationsLimit,
            LicenseKeyDuration = productCreatedWebhookEventData.LicenseKeyDuration,
            Name = productCreatedWebhookEventData.Name,
            PricingMode = productCreatedWebhookEventData.PricingMode,
            ProductCollectionID = productCreatedWebhookEventData.ProductCollectionID,
            ReceiptNote = productCreatedWebhookEventData.ReceiptNote,
        };

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.BrandID;
        _ = this.BusinessID;
        _ = this.CreatedAt;
        foreach (var item in this.CreditEntitlements)
        {
            item.Validate();
        }
        foreach (var item in this.Entitlements)
        {
            item.Validate();
        }
        _ = this.IsRecurring;
        _ = this.LicenseKeyEnabled;
        foreach (var item in this.Metadata.Values)
        {
            item.Validate();
        }
        this.Price.Validate();
        _ = this.ProductID;
        this.TaxCategory.Validate();
        _ = this.UpdatedAt;
        _ = this.Addons;
        _ = this.Description;
        this.DigitalProductDelivery?.Validate();
        _ = this.Image;
        _ = this.LicenseKeyActivationMessage;
        _ = this.LicenseKeyActivationsLimit;
        this.LicenseKeyDuration?.Validate();
        _ = this.Name;
        this.PricingMode?.Validate();
        _ = this.ProductCollectionID;
        _ = this.ReceiptNote;
        _ = this.IsArchived;
    }

    [Obsolete("Required properties are deprecated: license_key_enabled")]
    public ProductCreatedWebhookEventData() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    [Obsolete("Required properties are deprecated: license_key_enabled")]
    public ProductCreatedWebhookEventData(
        ProductCreatedWebhookEventData productCreatedWebhookEventData
    )
        : base(productCreatedWebhookEventData) { }
#pragma warning restore CS8618

    [Obsolete("Required properties are deprecated: license_key_enabled")]
    public ProductCreatedWebhookEventData(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [Obsolete("Required properties are deprecated: license_key_enabled")]
    [SetsRequiredMembers]
    ProductCreatedWebhookEventData(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ProductCreatedWebhookEventDataFromRaw.FromRawUnchecked"/>
    public static ProductCreatedWebhookEventData FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ProductCreatedWebhookEventDataFromRaw : IFromRawJson<ProductCreatedWebhookEventData>
{
    /// <inheritdoc/>
    public ProductCreatedWebhookEventData FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ProductCreatedWebhookEventData.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        ProductCreatedWebhookEventDataIntersectionMember1,
        ProductCreatedWebhookEventDataIntersectionMember1FromRaw
    >)
)]
public sealed record class ProductCreatedWebhookEventDataIntersectionMember1 : JsonModel
{
    /// <summary>
    /// `true` when the merchant archived the product.
    /// </summary>
    public required bool IsArchived
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("is_archived");
        }
        init { this._rawData.Set("is_archived", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.IsArchived;
    }

    public ProductCreatedWebhookEventDataIntersectionMember1() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ProductCreatedWebhookEventDataIntersectionMember1(
        ProductCreatedWebhookEventDataIntersectionMember1 productCreatedWebhookEventDataIntersectionMember1
    )
        : base(productCreatedWebhookEventDataIntersectionMember1) { }
#pragma warning restore CS8618

    public ProductCreatedWebhookEventDataIntersectionMember1(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ProductCreatedWebhookEventDataIntersectionMember1(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ProductCreatedWebhookEventDataIntersectionMember1FromRaw.FromRawUnchecked"/>
    public static ProductCreatedWebhookEventDataIntersectionMember1 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public ProductCreatedWebhookEventDataIntersectionMember1(bool isArchived)
        : this()
    {
        this.IsArchived = isArchived;
    }
}

class ProductCreatedWebhookEventDataIntersectionMember1FromRaw
    : IFromRawJson<ProductCreatedWebhookEventDataIntersectionMember1>
{
    /// <inheritdoc/>
    public ProductCreatedWebhookEventDataIntersectionMember1 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ProductCreatedWebhookEventDataIntersectionMember1.FromRawUnchecked(rawData);
}
