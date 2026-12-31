using System.Text.Json;
using DodoPayments.Client.Exceptions;
using DodoPayments.Client.Models.Addons;
using DodoPayments.Client.Models.Blocklist.Customers;
using DodoPayments.Client.Models.CreditEntitlements;
using DodoPayments.Client.Models.Customers.Emails;
using DodoPayments.Client.Models.Customers.Wallets.LedgerEntries;
using DodoPayments.Client.Models.Discounts;
using DodoPayments.Client.Models.Disputes;
using DodoPayments.Client.Models.Disputes.Evidences;
using DodoPayments.Client.Models.Entitlements;
using DodoPayments.Client.Models.Invoices;
using DodoPayments.Client.Models.Me;
using DodoPayments.Client.Models.Meters;
using DodoPayments.Client.Models.Misc;
using DodoPayments.Client.Models.Moderation;
using DodoPayments.Client.Models.ProductCollections;
using DodoPayments.Client.Models.Products;
using DodoPayments.Client.Models.Products.LocalizedPrices;
using DodoPayments.Client.Models.SecurityHistory;
using DodoPayments.Client.Models.UpsellFunnels;
using DodoPayments.Client.Models.UpsellJourneys;
using DodoPayments.Client.Models.WebhookEvents;
using Balances = DodoPayments.Client.Models.Balances;
using CreditEntitlementsBalances = DodoPayments.Client.Models.CreditEntitlements.Balances;
using Customers = DodoPayments.Client.Models.Customers;
using Grants = DodoPayments.Client.Models.Entitlements.Grants;
using LicenseKeys = DodoPayments.Client.Models.LicenseKeys;
using Payments = DodoPayments.Client.Models.Payments;
using Refunds = DodoPayments.Client.Models.Refunds;
using Subscriptions = DodoPayments.Client.Models.Subscriptions;

namespace DodoPayments.Client.Core;

/// <summary>
/// The base class for all API objects with properties.
///
/// <para>API objects such as enums do not inherit from this class.</para>
/// </summary>
public abstract record class ModelBase
{
    protected ModelBase(ModelBase modelBase)
    {
        // Nothing to copy. Just so that subclasses can define copy constructors.
    }

    internal static readonly JsonSerializerOptions SerializerOptions = new()
    {
        Converters =
        {
            new FrozenDictionaryConverterFactory(),
            new ApiEnumConverterFactory(),
            new ApiEnumConverter<string, Currency>(),
            new ApiEnumConverter<string, Payments::ChargeType>(),
            new ApiEnumConverter<string, Payments::IntentStatus>(),
            new ApiEnumConverter<string, Payments::PaymentMethodTypes>(),
            new ApiEnumConverter<string, Payments::PaymentRefundStatus>(),
            new ApiEnumConverter<string, Payments::ThreeDSFlow>(),
            new ApiEnumConverter<string, Payments::ThreeDSStatus>(),
            new ApiEnumConverter<string, Payments::Currency>(),
            new ApiEnumConverter<string, Payments::SortBy>(),
            new ApiEnumConverter<string, Payments::SortOrder>(),
            new ApiEnumConverter<string, Payments::Status>(),
            new ApiEnumConverter<string, Subscriptions::CancellationFeedback>(),
            new ApiEnumConverter<string, Subscriptions::SubscriptionStatus>(),
            new ApiEnumConverter<string, Subscriptions::TimeInterval>(),
            new ApiEnumConverter<string, Subscriptions::UsageThresholdFailureAction>(),
            new ApiEnumConverter<string, Subscriptions::CancelReason>(),
            new ApiEnumConverter<string, Subscriptions::Currency>(),
            new ApiEnumConverter<string, Subscriptions::SortBy>(),
            new ApiEnumConverter<string, Subscriptions::SortOrder>(),
            new ApiEnumConverter<string, Subscriptions::Status>(),
            new ApiEnumConverter<string, Subscriptions::ProrationBillingMode>(),
            new ApiEnumConverter<string, Subscriptions::Credit>(),
            new ApiEnumConverter<string, Subscriptions::EffectiveAt>(),
            new ApiEnumConverter<string, Subscriptions::OnPaymentFailure>(),
            new ApiEnumConverter<
                string,
                Subscriptions::SubscriptionPreviewChangePlanParamsProrationBillingMode
            >(),
            new ApiEnumConverter<
                string,
                Subscriptions::SubscriptionPreviewChangePlanParamsCredit
            >(),
            new ApiEnumConverter<
                string,
                Subscriptions::SubscriptionPreviewChangePlanParamsEffectiveAt
            >(),
            new ApiEnumConverter<
                string,
                Subscriptions::SubscriptionPreviewChangePlanParamsOnPaymentFailure
            >(),
            new ApiEnumConverter<string, InvoiceCollectionMethod>(),
            new ApiEnumConverter<string, DunningState>(),
            new ApiEnumConverter<string, InvoiceStatus>(),
            new ApiEnumConverter<string, CollectionMethod>(),
            new ApiEnumConverter<string, Format>(),
            new ApiEnumConverter<string, InvoicePreviewExistingParamsFormat>(),
            new ApiEnumConverter<string, Action>(),
            new ApiEnumConverter<string, LicenseKeys::LicenseKeyStatus>(),
            new ApiEnumConverter<string, LicenseKeys::Source>(),
            new ApiEnumConverter<string, LicenseKeys::Status>(),
            new ApiEnumConverter<string, Locale>(),
            new ApiEnumConverter<string, Customers::SortBy>(),
            new ApiEnumConverter<string, Customers::SortOrder>(),
            new ApiEnumConverter<string, Customers::IntegrationType>(),
            new ApiEnumConverter<string, Customers::Status>(),
            new ApiEnumConverter<string, CountryCode>(),
            new ApiEnumConverter<string, EntryType>(),
            new ApiEnumConverter<string, EmailFailureCode>(),
            new ApiEnumConverter<string, EmailLogStatus>(),
            new ApiEnumConverter<string, BlockedCustomerSource>(),
            new ApiEnumConverter<string, Refunds::RefundNetworkReferenceType>(),
            new ApiEnumConverter<string, Refunds::RefundStatus>(),
            new ApiEnumConverter<string, Refunds::Currency>(),
            new ApiEnumConverter<string, Refunds::SortBy>(),
            new ApiEnumConverter<string, Refunds::SortOrder>(),
            new ApiEnumConverter<string, Refunds::Status>(),
            new ApiEnumConverter<string, DisputeDisputeStage>(),
            new ApiEnumConverter<string, DisputeDisputeStatus>(),
            new ApiEnumConverter<string, DisputeStage>(),
            new ApiEnumConverter<string, DisputeStatus>(),
            new ApiEnumConverter<string, EvidenceFileType>(),
            new ApiEnumConverter<string, CbbProrationBehavior>(),
            new ApiEnumConverter<string, TaxCategory>(),
            new ApiEnumConverter<string, PricingMode>(),
            new ApiEnumConverter<string, DiscountType>(),
            new ApiEnumConverter<string, CustomerEligibility>(),
            new ApiEnumConverter<string, DiscountUpdateParamsCustomerEligibility>(),
            new ApiEnumConverter<string, UpsellFunnelStatus>(),
            new ApiEnumConverter<string, UpsellOfferKind>(),
            new ApiEnumConverter<string, UpsellTriggerScope>(),
            new ApiEnumConverter<string, UpsellJourneyStatus>(),
            new ApiEnumConverter<string, UpsellPayMode>(),
            new ApiEnumConverter<string, UpsellStepOutcome>(),
            new ApiEnumConverter<string, AddonPricingModel>(),
            new ApiEnumConverter<string, AddonTrialBilling>(),
            new ApiEnumConverter<string, WebhookEventType>(),
            new ApiEnumConverter<string, Conjunction>(),
            new ApiEnumConverter<string, FilterOperator>(),
            new ApiEnumConverter<string, Balances::Currency>(),
            new ApiEnumConverter<string, Balances::EventType>(),
            new ApiEnumConverter<string, CbbOverageBehavior>(),
            new ApiEnumConverter<string, CreditEntitlementsBalances::LedgerEntryType>(),
            new ApiEnumConverter<string, CreditEntitlementsBalances::Status>(),
            new ApiEnumConverter<string, EntitlementIntegrationType>(),
            new ApiEnumConverter<string, FeatureType>(),
            new ApiEnumConverter<string, GitHubPermission>(),
            new ApiEnumConverter<string, IntegrationType>(),
            new ApiEnumConverter<string, Grants::Status>(),
            new ApiEnumConverter<string, EffectiveAtOnDowngrade>(),
            new ApiEnumConverter<string, EffectiveAtOnUpgrade>(),
            new ApiEnumConverter<string, OnPaymentFailure>(),
            new ApiEnumConverter<string, ProrationBillingModeOnDowngrade>(),
            new ApiEnumConverter<string, ProrationBillingModeOnUpgrade>(),
            new ApiEnumConverter<string, ProductCollectionUpdateParamsEffectiveAtOnDowngrade>(),
            new ApiEnumConverter<string, ProductCollectionUpdateParamsEffectiveAtOnUpgrade>(),
            new ApiEnumConverter<string, ProductCollectionUpdateParamsOnPaymentFailure>(),
            new ApiEnumConverter<
                string,
                ProductCollectionUpdateParamsProrationBillingModeOnDowngrade
            >(),
            new ApiEnumConverter<
                string,
                ProductCollectionUpdateParamsProrationBillingModeOnUpgrade
            >(),
            new ApiEnumConverter<string, ModerationCategory>(),
            new ApiEnumConverter<string, ModerationDecision>(),
            new ApiEnumConverter<string, ModerationProvenance>(),
            new ApiEnumConverter<string, Mode>(),
            new ApiEnumConverter<string, CredentialKind>(),
        },
    };

    internal static readonly JsonSerializerOptions ToStringSerializerOptions = new(
        SerializerOptions
    )
    {
        WriteIndented = true,
    };

    /// <summary>
    /// Validates that all required fields are set and that each field's value is of the expected type.
    ///
    /// <para>This is useful for instances constructed from raw JSON data (e.g. deserialized from an API response).</para>
    ///
    /// <exception cref="DodoPaymentsInvalidDataException">
    /// Thrown when the instance does not pass validation.
    /// </exception>
    /// </summary>
    public abstract void Validate();
}
