using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.Misc;

namespace DodoPayments.Client.Models.Addons;

[JsonConverter(typeof(JsonModelConverter<AddonResponse, AddonResponseFromRaw>))]
public sealed record class AddonResponse : JsonModel
{
    /// <summary>
    /// id of the Addon
    /// </summary>
    public required string ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("id");
        }
        init { this._rawData.Set("id", value); }
    }

    /// <summary>
    /// Unique identifier for the business to which the addon belongs.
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
    /// Created time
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
    /// Currency of the Addon
    /// </summary>
    public required ApiEnum<string, Currency> Currency
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, Currency>>("currency");
        }
        init { this._rawData.Set("currency", value); }
    }

    /// <summary>
    /// The minimum quantity of the addon for each unit of the product. A value of
    /// 1 or more makes the addon required.
    /// </summary>
    public required int MinQuantity
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("min_quantity");
        }
        init { this._rawData.Set("min_quantity", value); }
    }

    /// <summary>
    /// Name of the Addon
    /// </summary>
    public required string Name
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("name");
        }
        init { this._rawData.Set("name", value); }
    }

    /// <summary>
    /// The unit price of a flat addon. For the volume and graduated pricing models,
    /// the first tier price.
    /// </summary>
    public required int Price
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("price");
        }
        init { this._rawData.Set("price", value); }
    }

    /// <summary>
    /// The pricing model of the addon.
    /// </summary>
    public required ApiEnum<string, AddonPricingModel> PricingModel
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, AddonPricingModel>>(
                "pricing_model"
            );
        }
        init { this._rawData.Set("pricing_model", value); }
    }

    /// <summary>
    /// Tax category applied to this Addon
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
    /// When the addon bills in a trial of its subscription.
    /// </summary>
    public required ApiEnum<string, AddonTrialBilling> TrialBilling
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, AddonTrialBilling>>(
                "trial_billing"
            );
        }
        init { this._rawData.Set("trial_billing", value); }
    }

    /// <summary>
    /// Updated time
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
    /// Optional description of the Addon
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
    /// Image of the Addon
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
    /// The maximum quantity of the addon for each unit of the product. Null means
    /// no limit.
    /// </summary>
    public int? MaxQuantity
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("max_quantity");
        }
        init { this._rawData.Set("max_quantity", value); }
    }

    /// <summary>
    /// The tiers of a volume or a graduated addon. Absent for a flat addon.
    /// </summary>
    public IReadOnlyList<AddonPriceTier>? PriceTiers
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<AddonPriceTier>>("price_tiers");
        }
        init
        {
            this._rawData.Set<ImmutableArray<AddonPriceTier>?>(
                "price_tiers",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.BusinessID;
        _ = this.CreatedAt;
        this.Currency.Validate();
        _ = this.MinQuantity;
        _ = this.Name;
        _ = this.Price;
        this.PricingModel.Validate();
        this.TaxCategory.Validate();
        this.TrialBilling.Validate();
        _ = this.UpdatedAt;
        _ = this.Description;
        _ = this.Image;
        _ = this.MaxQuantity;
        foreach (var item in this.PriceTiers ?? [])
        {
            item.Validate();
        }
    }

    public AddonResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public AddonResponse(AddonResponse addonResponse)
        : base(addonResponse) { }
#pragma warning restore CS8618

    public AddonResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    AddonResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="AddonResponseFromRaw.FromRawUnchecked"/>
    public static AddonResponse FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class AddonResponseFromRaw : IFromRawJson<AddonResponse>
{
    /// <inheritdoc/>
    public AddonResponse FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        AddonResponse.FromRawUnchecked(rawData);
}
