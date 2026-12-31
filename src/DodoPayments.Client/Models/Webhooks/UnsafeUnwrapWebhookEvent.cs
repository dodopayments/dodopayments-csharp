using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;

namespace DodoPayments.Client.Models.Webhooks;

[JsonConverter(typeof(UnsafeUnwrapWebhookEventConverter))]
public record class UnsafeUnwrapWebhookEvent : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json
    {
        get
        {
            return this._element ??= JsonSerializer.SerializeToElement(
                this.Value,
                ModelBase.SerializerOptions
            );
        }
    }

    public string BusinessID
    {
        get
        {
            return Match(
                abandonedCheckoutDetected: (x) => x.BusinessID,
                abandonedCheckoutRecovered: (x) => x.STAINLESS_FIXME_BusinessID,
                checkoutSessionBlocked: (x) => x.STAINLESS_FIXME_BusinessID,
                checkoutSessionCreated: (x) => x.STAINLESS_FIXME_BusinessID,
                checkoutSessionExpired: (x) => x.STAINLESS_FIXME_BusinessID,
                checkoutSessionUpdated: (x) => x.STAINLESS_FIXME_BusinessID,
                creditAdded: (x) => x.STAINLESS_FIXME_BusinessID,
                creditAutoTopUpFailed: (x) => x.STAINLESS_FIXME_BusinessID,
                creditAutoTopUpSucceeded: (x) => x.STAINLESS_FIXME_BusinessID,
                creditBalanceLow: (x) => x.STAINLESS_FIXME_BusinessID,
                creditDeducted: (x) => x.STAINLESS_FIXME_BusinessID,
                creditExpired: (x) => x.STAINLESS_FIXME_BusinessID,
                creditManualAdjustment: (x) => x.STAINLESS_FIXME_BusinessID,
                creditOverageCharged: (x) => x.STAINLESS_FIXME_BusinessID,
                creditOverageReset: (x) => x.STAINLESS_FIXME_BusinessID,
                creditRolledOver: (x) => x.STAINLESS_FIXME_BusinessID,
                creditRolloverForfeited: (x) => x.STAINLESS_FIXME_BusinessID,
                customerCreated: (x) => x.STAINLESS_FIXME_BusinessID,
                customerUpdated: (x) => x.STAINLESS_FIXME_BusinessID,
                discountCreated: (x) => x.STAINLESS_FIXME_BusinessID,
                discountDeleted: (x) => x.STAINLESS_FIXME_BusinessID,
                discountUpdated: (x) => x.STAINLESS_FIXME_BusinessID,
                disputeAccepted: (x) => x.STAINLESS_FIXME_BusinessID,
                disputeCancelled: (x) => x.STAINLESS_FIXME_BusinessID,
                disputeChallenged: (x) => x.STAINLESS_FIXME_BusinessID,
                disputeExpired: (x) => x.STAINLESS_FIXME_BusinessID,
                disputeLost: (x) => x.STAINLESS_FIXME_BusinessID,
                disputeOpened: (x) => x.STAINLESS_FIXME_BusinessID,
                disputeWon: (x) => x.STAINLESS_FIXME_BusinessID,
                dunningRecovered: (x) => x.STAINLESS_FIXME_BusinessID,
                dunningStarted: (x) => x.STAINLESS_FIXME_BusinessID,
                entitlementGrantCreated: (x) => x.STAINLESS_FIXME_BusinessID,
                entitlementGrantDelivered: (x) => x.STAINLESS_FIXME_BusinessID,
                entitlementGrantFailed: (x) => x.STAINLESS_FIXME_BusinessID,
                entitlementGrantRevoked: (x) => x.STAINLESS_FIXME_BusinessID,
                invoiceFinalized: (x) => x.STAINLESS_FIXME_BusinessID,
                invoiceMarkedUncollectable: (x) => x.STAINLESS_FIXME_BusinessID,
                invoicePaid: (x) => x.STAINLESS_FIXME_BusinessID,
                invoicePastDue: (x) => x.STAINLESS_FIXME_BusinessID,
                invoicePaymentFailed: (x) => x.STAINLESS_FIXME_BusinessID,
                invoiceReopened: (x) => x.STAINLESS_FIXME_BusinessID,
                invoiceSent: (x) => x.STAINLESS_FIXME_BusinessID,
                invoiceVoided: (x) => x.STAINLESS_FIXME_BusinessID,
                licenseKeyCreated: (x) => x.STAINLESS_FIXME_BusinessID,
                paymentCancelled: (x) => x.STAINLESS_FIXME_BusinessID,
                paymentFailed: (x) => x.STAINLESS_FIXME_BusinessID,
                paymentProcessing: (x) => x.STAINLESS_FIXME_BusinessID,
                paymentSucceeded: (x) => x.STAINLESS_FIXME_BusinessID,
                payoutCreated: (x) => x.STAINLESS_FIXME_BusinessID,
                payoutFailed: (x) => x.STAINLESS_FIXME_BusinessID,
                payoutInProgress: (x) => x.STAINLESS_FIXME_BusinessID,
                payoutOnHold: (x) => x.STAINLESS_FIXME_BusinessID,
                payoutSuccess: (x) => x.STAINLESS_FIXME_BusinessID,
                productCreated: (x) => x.STAINLESS_FIXME_BusinessID,
                productUpdated: (x) => x.STAINLESS_FIXME_BusinessID,
                refundFailed: (x) => x.STAINLESS_FIXME_BusinessID,
                refundSucceeded: (x) => x.STAINLESS_FIXME_BusinessID,
                subscriptionActive: (x) => x.STAINLESS_FIXME_BusinessID,
                subscriptionCancelled: (x) => x.STAINLESS_FIXME_BusinessID,
                subscriptionExpired: (x) => x.STAINLESS_FIXME_BusinessID,
                subscriptionFailed: (x) => x.STAINLESS_FIXME_BusinessID,
                subscriptionOnHold: (x) => x.STAINLESS_FIXME_BusinessID,
                subscriptionPastDue: (x) => x.STAINLESS_FIXME_BusinessID,
                subscriptionPaused: (x) => x.STAINLESS_FIXME_BusinessID,
                subscriptionPaymentMethodInactive: (x) => x.STAINLESS_FIXME_BusinessID,
                subscriptionPlanChanged: (x) => x.STAINLESS_FIXME_BusinessID,
                subscriptionReactivated: (x) => x.STAINLESS_FIXME_BusinessID,
                subscriptionRenewed: (x) => x.STAINLESS_FIXME_BusinessID,
                subscriptionUnpaused: (x) => x.STAINLESS_FIXME_BusinessID,
                subscriptionUpcomingResume: (x) => x.STAINLESS_FIXME_BusinessID,
                subscriptionUpdatePaymentMethod: (x) => x.STAINLESS_FIXME_BusinessID,
                subscriptionUpdated: (x) => x.STAINLESS_FIXME_BusinessID
            );
        }
    }

    public DateTimeOffset Timestamp
    {
        get
        {
            return Match(
                abandonedCheckoutDetected: (x) => x.Timestamp,
                abandonedCheckoutRecovered: (x) => x.STAINLESS_FIXME_Timestamp,
                checkoutSessionBlocked: (x) => x.STAINLESS_FIXME_Timestamp,
                checkoutSessionCreated: (x) => x.STAINLESS_FIXME_Timestamp,
                checkoutSessionExpired: (x) => x.STAINLESS_FIXME_Timestamp,
                checkoutSessionUpdated: (x) => x.STAINLESS_FIXME_Timestamp,
                creditAdded: (x) => x.STAINLESS_FIXME_Timestamp,
                creditAutoTopUpFailed: (x) => x.STAINLESS_FIXME_Timestamp,
                creditAutoTopUpSucceeded: (x) => x.STAINLESS_FIXME_Timestamp,
                creditBalanceLow: (x) => x.STAINLESS_FIXME_Timestamp,
                creditDeducted: (x) => x.STAINLESS_FIXME_Timestamp,
                creditExpired: (x) => x.STAINLESS_FIXME_Timestamp,
                creditManualAdjustment: (x) => x.STAINLESS_FIXME_Timestamp,
                creditOverageCharged: (x) => x.STAINLESS_FIXME_Timestamp,
                creditOverageReset: (x) => x.STAINLESS_FIXME_Timestamp,
                creditRolledOver: (x) => x.STAINLESS_FIXME_Timestamp,
                creditRolloverForfeited: (x) => x.STAINLESS_FIXME_Timestamp,
                customerCreated: (x) => x.STAINLESS_FIXME_Timestamp,
                customerUpdated: (x) => x.STAINLESS_FIXME_Timestamp,
                discountCreated: (x) => x.STAINLESS_FIXME_Timestamp,
                discountDeleted: (x) => x.STAINLESS_FIXME_Timestamp,
                discountUpdated: (x) => x.STAINLESS_FIXME_Timestamp,
                disputeAccepted: (x) => x.STAINLESS_FIXME_Timestamp,
                disputeCancelled: (x) => x.STAINLESS_FIXME_Timestamp,
                disputeChallenged: (x) => x.STAINLESS_FIXME_Timestamp,
                disputeExpired: (x) => x.STAINLESS_FIXME_Timestamp,
                disputeLost: (x) => x.STAINLESS_FIXME_Timestamp,
                disputeOpened: (x) => x.STAINLESS_FIXME_Timestamp,
                disputeWon: (x) => x.STAINLESS_FIXME_Timestamp,
                dunningRecovered: (x) => x.STAINLESS_FIXME_Timestamp,
                dunningStarted: (x) => x.STAINLESS_FIXME_Timestamp,
                entitlementGrantCreated: (x) => x.STAINLESS_FIXME_Timestamp,
                entitlementGrantDelivered: (x) => x.STAINLESS_FIXME_Timestamp,
                entitlementGrantFailed: (x) => x.STAINLESS_FIXME_Timestamp,
                entitlementGrantRevoked: (x) => x.STAINLESS_FIXME_Timestamp,
                invoiceFinalized: (x) => x.STAINLESS_FIXME_Timestamp,
                invoiceMarkedUncollectable: (x) => x.STAINLESS_FIXME_Timestamp,
                invoicePaid: (x) => x.STAINLESS_FIXME_Timestamp,
                invoicePastDue: (x) => x.STAINLESS_FIXME_Timestamp,
                invoicePaymentFailed: (x) => x.STAINLESS_FIXME_Timestamp,
                invoiceReopened: (x) => x.STAINLESS_FIXME_Timestamp,
                invoiceSent: (x) => x.STAINLESS_FIXME_Timestamp,
                invoiceVoided: (x) => x.STAINLESS_FIXME_Timestamp,
                licenseKeyCreated: (x) => x.STAINLESS_FIXME_Timestamp,
                paymentCancelled: (x) => x.STAINLESS_FIXME_Timestamp,
                paymentFailed: (x) => x.STAINLESS_FIXME_Timestamp,
                paymentProcessing: (x) => x.STAINLESS_FIXME_Timestamp,
                paymentSucceeded: (x) => x.STAINLESS_FIXME_Timestamp,
                payoutCreated: (x) => x.STAINLESS_FIXME_Timestamp,
                payoutFailed: (x) => x.STAINLESS_FIXME_Timestamp,
                payoutInProgress: (x) => x.STAINLESS_FIXME_Timestamp,
                payoutOnHold: (x) => x.STAINLESS_FIXME_Timestamp,
                payoutSuccess: (x) => x.STAINLESS_FIXME_Timestamp,
                productCreated: (x) => x.STAINLESS_FIXME_Timestamp,
                productUpdated: (x) => x.STAINLESS_FIXME_Timestamp,
                refundFailed: (x) => x.STAINLESS_FIXME_Timestamp,
                refundSucceeded: (x) => x.STAINLESS_FIXME_Timestamp,
                subscriptionActive: (x) => x.STAINLESS_FIXME_Timestamp,
                subscriptionCancelled: (x) => x.STAINLESS_FIXME_Timestamp,
                subscriptionExpired: (x) => x.STAINLESS_FIXME_Timestamp,
                subscriptionFailed: (x) => x.STAINLESS_FIXME_Timestamp,
                subscriptionOnHold: (x) => x.STAINLESS_FIXME_Timestamp,
                subscriptionPastDue: (x) => x.STAINLESS_FIXME_Timestamp,
                subscriptionPaused: (x) => x.STAINLESS_FIXME_Timestamp,
                subscriptionPaymentMethodInactive: (x) => x.STAINLESS_FIXME_Timestamp,
                subscriptionPlanChanged: (x) => x.STAINLESS_FIXME_Timestamp,
                subscriptionReactivated: (x) => x.STAINLESS_FIXME_Timestamp,
                subscriptionRenewed: (x) => x.STAINLESS_FIXME_Timestamp,
                subscriptionUnpaused: (x) => x.STAINLESS_FIXME_Timestamp,
                subscriptionUpcomingResume: (x) => x.STAINLESS_FIXME_Timestamp,
                subscriptionUpdatePaymentMethod: (x) => x.STAINLESS_FIXME_Timestamp,
                subscriptionUpdated: (x) => x.STAINLESS_FIXME_Timestamp
            );
        }
    }

    public JsonElement Type
    {
        get
        {
            return Match(
                abandonedCheckoutDetected: (x) => x.Type,
                abandonedCheckoutRecovered: (x) => x.STAINLESS_FIXME_Type,
                checkoutSessionBlocked: (x) => x.STAINLESS_FIXME_Type,
                checkoutSessionCreated: (x) => x.STAINLESS_FIXME_Type,
                checkoutSessionExpired: (x) => x.STAINLESS_FIXME_Type,
                checkoutSessionUpdated: (x) => x.STAINLESS_FIXME_Type,
                creditAdded: (x) => x.STAINLESS_FIXME_Type,
                creditAutoTopUpFailed: (x) => x.STAINLESS_FIXME_Type,
                creditAutoTopUpSucceeded: (x) => x.STAINLESS_FIXME_Type,
                creditBalanceLow: (x) => x.STAINLESS_FIXME_Type,
                creditDeducted: (x) => x.STAINLESS_FIXME_Type,
                creditExpired: (x) => x.STAINLESS_FIXME_Type,
                creditManualAdjustment: (x) => x.STAINLESS_FIXME_Type,
                creditOverageCharged: (x) => x.STAINLESS_FIXME_Type,
                creditOverageReset: (x) => x.STAINLESS_FIXME_Type,
                creditRolledOver: (x) => x.STAINLESS_FIXME_Type,
                creditRolloverForfeited: (x) => x.STAINLESS_FIXME_Type,
                customerCreated: (x) => x.STAINLESS_FIXME_Type,
                customerUpdated: (x) => x.STAINLESS_FIXME_Type,
                discountCreated: (x) => x.STAINLESS_FIXME_Type,
                discountDeleted: (x) => x.STAINLESS_FIXME_Type,
                discountUpdated: (x) => x.STAINLESS_FIXME_Type,
                disputeAccepted: (x) => x.STAINLESS_FIXME_Type,
                disputeCancelled: (x) => x.STAINLESS_FIXME_Type,
                disputeChallenged: (x) => x.STAINLESS_FIXME_Type,
                disputeExpired: (x) => x.STAINLESS_FIXME_Type,
                disputeLost: (x) => x.STAINLESS_FIXME_Type,
                disputeOpened: (x) => x.STAINLESS_FIXME_Type,
                disputeWon: (x) => x.STAINLESS_FIXME_Type,
                dunningRecovered: (x) => x.STAINLESS_FIXME_Type,
                dunningStarted: (x) => x.STAINLESS_FIXME_Type,
                entitlementGrantCreated: (x) => x.STAINLESS_FIXME_Type,
                entitlementGrantDelivered: (x) => x.STAINLESS_FIXME_Type,
                entitlementGrantFailed: (x) => x.STAINLESS_FIXME_Type,
                entitlementGrantRevoked: (x) => x.STAINLESS_FIXME_Type,
                invoiceFinalized: (x) => x.STAINLESS_FIXME_Type,
                invoiceMarkedUncollectable: (x) => x.STAINLESS_FIXME_Type,
                invoicePaid: (x) => x.STAINLESS_FIXME_Type,
                invoicePastDue: (x) => x.STAINLESS_FIXME_Type,
                invoicePaymentFailed: (x) => x.STAINLESS_FIXME_Type,
                invoiceReopened: (x) => x.STAINLESS_FIXME_Type,
                invoiceSent: (x) => x.STAINLESS_FIXME_Type,
                invoiceVoided: (x) => x.STAINLESS_FIXME_Type,
                licenseKeyCreated: (x) => x.STAINLESS_FIXME_Type,
                paymentCancelled: (x) => x.STAINLESS_FIXME_Type,
                paymentFailed: (x) => x.STAINLESS_FIXME_Type,
                paymentProcessing: (x) => x.STAINLESS_FIXME_Type,
                paymentSucceeded: (x) => x.STAINLESS_FIXME_Type,
                payoutCreated: (x) => x.STAINLESS_FIXME_Type,
                payoutFailed: (x) => x.STAINLESS_FIXME_Type,
                payoutInProgress: (x) => x.STAINLESS_FIXME_Type,
                payoutOnHold: (x) => x.STAINLESS_FIXME_Type,
                payoutSuccess: (x) => x.STAINLESS_FIXME_Type,
                productCreated: (x) => x.STAINLESS_FIXME_Type,
                productUpdated: (x) => x.STAINLESS_FIXME_Type,
                refundFailed: (x) => x.STAINLESS_FIXME_Type,
                refundSucceeded: (x) => x.STAINLESS_FIXME_Type,
                subscriptionActive: (x) => x.STAINLESS_FIXME_Type,
                subscriptionCancelled: (x) => x.STAINLESS_FIXME_Type,
                subscriptionExpired: (x) => x.STAINLESS_FIXME_Type,
                subscriptionFailed: (x) => x.STAINLESS_FIXME_Type,
                subscriptionOnHold: (x) => x.STAINLESS_FIXME_Type,
                subscriptionPastDue: (x) => x.STAINLESS_FIXME_Type,
                subscriptionPaused: (x) => x.STAINLESS_FIXME_Type,
                subscriptionPaymentMethodInactive: (x) => x.STAINLESS_FIXME_Type,
                subscriptionPlanChanged: (x) => x.STAINLESS_FIXME_Type,
                subscriptionReactivated: (x) => x.STAINLESS_FIXME_Type,
                subscriptionRenewed: (x) => x.STAINLESS_FIXME_Type,
                subscriptionUnpaused: (x) => x.STAINLESS_FIXME_Type,
                subscriptionUpcomingResume: (x) => x.STAINLESS_FIXME_Type,
                subscriptionUpdatePaymentMethod: (x) => x.STAINLESS_FIXME_Type,
                subscriptionUpdated: (x) => x.STAINLESS_FIXME_Type
            );
        }
    }

    public UnsafeUnwrapWebhookEvent(
        AbandonedCheckoutDetectedWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(
        AbandonedCheckoutRecoveredWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(
        CheckoutSessionBlockedWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(
        CheckoutSessionCreatedWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(
        CheckoutSessionExpiredWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(
        CheckoutSessionUpdatedWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(CreditAddedWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(
        CreditAutoTopUpFailedWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(
        CreditAutoTopUpSucceededWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(CreditBalanceLowWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(CreditDeductedWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(CreditExpiredWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(
        CreditManualAdjustmentWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(
        CreditOverageChargedWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(
        CreditOverageResetWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(CreditRolledOverWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(
        CreditRolloverForfeitedWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(CustomerCreatedWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(CustomerUpdatedWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(DiscountCreatedWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(DiscountDeletedWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(DiscountUpdatedWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(DisputeAcceptedWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(DisputeCancelledWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(
        DisputeChallengedWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(DisputeExpiredWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(DisputeLostWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(DisputeOpenedWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(DisputeWonWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(DunningRecoveredWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(DunningStartedWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(
        EntitlementGrantCreatedWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(
        EntitlementGrantDeliveredWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(
        EntitlementGrantFailedWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(
        EntitlementGrantRevokedWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(InvoiceFinalizedWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(
        InvoiceMarkedUncollectableWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(InvoicePaidWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(InvoicePastDueWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(
        InvoicePaymentFailedWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(InvoiceReopenedWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(InvoiceSentWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(InvoiceVoidedWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(
        LicenseKeyCreatedWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(PaymentCancelledWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(PaymentFailedWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(
        PaymentProcessingWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(PaymentSucceededWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(PayoutCreatedWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(PayoutFailedWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(PayoutInProgressWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(PayoutOnHoldWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(PayoutSuccessWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(ProductCreatedWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(ProductUpdatedWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(RefundFailedWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(RefundSucceededWebhookEvent value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(
        SubscriptionActiveWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(
        SubscriptionCancelledWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(
        SubscriptionExpiredWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(
        SubscriptionFailedWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(
        SubscriptionOnHoldWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(
        SubscriptionPastDueWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(
        SubscriptionPausedWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(
        SubscriptionPaymentMethodInactiveWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(
        SubscriptionPlanChangedWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(
        SubscriptionReactivatedWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(
        SubscriptionRenewedWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(
        SubscriptionUnpausedWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(
        SubscriptionUpcomingResumeWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(
        SubscriptionUpdatePaymentMethodWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(
        SubscriptionUpdatedWebhookEvent value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public UnsafeUnwrapWebhookEvent(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="AbandonedCheckoutDetectedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickAbandonedCheckoutDetected(out var value)) {
    ///     // `value` is of type `AbandonedCheckoutDetectedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAbandonedCheckoutDetected(
        [NotNullWhen(true)] out AbandonedCheckoutDetectedWebhookEvent? value
    )
    {
        value = this.Value as AbandonedCheckoutDetectedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="AbandonedCheckoutRecoveredWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickAbandonedCheckoutRecovered(out var value)) {
    ///     // `value` is of type `AbandonedCheckoutRecoveredWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickAbandonedCheckoutRecovered(
        [NotNullWhen(true)] out AbandonedCheckoutRecoveredWebhookEvent? value
    )
    {
        value = this.Value as AbandonedCheckoutRecoveredWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CheckoutSessionBlockedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCheckoutSessionBlocked(out var value)) {
    ///     // `value` is of type `CheckoutSessionBlockedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCheckoutSessionBlocked(
        [NotNullWhen(true)] out CheckoutSessionBlockedWebhookEvent? value
    )
    {
        value = this.Value as CheckoutSessionBlockedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CheckoutSessionCreatedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCheckoutSessionCreated(out var value)) {
    ///     // `value` is of type `CheckoutSessionCreatedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCheckoutSessionCreated(
        [NotNullWhen(true)] out CheckoutSessionCreatedWebhookEvent? value
    )
    {
        value = this.Value as CheckoutSessionCreatedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CheckoutSessionExpiredWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCheckoutSessionExpired(out var value)) {
    ///     // `value` is of type `CheckoutSessionExpiredWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCheckoutSessionExpired(
        [NotNullWhen(true)] out CheckoutSessionExpiredWebhookEvent? value
    )
    {
        value = this.Value as CheckoutSessionExpiredWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CheckoutSessionUpdatedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCheckoutSessionUpdated(out var value)) {
    ///     // `value` is of type `CheckoutSessionUpdatedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCheckoutSessionUpdated(
        [NotNullWhen(true)] out CheckoutSessionUpdatedWebhookEvent? value
    )
    {
        value = this.Value as CheckoutSessionUpdatedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CreditAddedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCreditAdded(out var value)) {
    ///     // `value` is of type `CreditAddedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCreditAdded([NotNullWhen(true)] out CreditAddedWebhookEvent? value)
    {
        value = this.Value as CreditAddedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CreditAutoTopUpFailedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCreditAutoTopUpFailed(out var value)) {
    ///     // `value` is of type `CreditAutoTopUpFailedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCreditAutoTopUpFailed(
        [NotNullWhen(true)] out CreditAutoTopUpFailedWebhookEvent? value
    )
    {
        value = this.Value as CreditAutoTopUpFailedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CreditAutoTopUpSucceededWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCreditAutoTopUpSucceeded(out var value)) {
    ///     // `value` is of type `CreditAutoTopUpSucceededWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCreditAutoTopUpSucceeded(
        [NotNullWhen(true)] out CreditAutoTopUpSucceededWebhookEvent? value
    )
    {
        value = this.Value as CreditAutoTopUpSucceededWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CreditBalanceLowWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCreditBalanceLow(out var value)) {
    ///     // `value` is of type `CreditBalanceLowWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCreditBalanceLow([NotNullWhen(true)] out CreditBalanceLowWebhookEvent? value)
    {
        value = this.Value as CreditBalanceLowWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CreditDeductedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCreditDeducted(out var value)) {
    ///     // `value` is of type `CreditDeductedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCreditDeducted([NotNullWhen(true)] out CreditDeductedWebhookEvent? value)
    {
        value = this.Value as CreditDeductedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CreditExpiredWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCreditExpired(out var value)) {
    ///     // `value` is of type `CreditExpiredWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCreditExpired([NotNullWhen(true)] out CreditExpiredWebhookEvent? value)
    {
        value = this.Value as CreditExpiredWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CreditManualAdjustmentWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCreditManualAdjustment(out var value)) {
    ///     // `value` is of type `CreditManualAdjustmentWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCreditManualAdjustment(
        [NotNullWhen(true)] out CreditManualAdjustmentWebhookEvent? value
    )
    {
        value = this.Value as CreditManualAdjustmentWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CreditOverageChargedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCreditOverageCharged(out var value)) {
    ///     // `value` is of type `CreditOverageChargedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCreditOverageCharged(
        [NotNullWhen(true)] out CreditOverageChargedWebhookEvent? value
    )
    {
        value = this.Value as CreditOverageChargedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CreditOverageResetWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCreditOverageReset(out var value)) {
    ///     // `value` is of type `CreditOverageResetWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCreditOverageReset(
        [NotNullWhen(true)] out CreditOverageResetWebhookEvent? value
    )
    {
        value = this.Value as CreditOverageResetWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CreditRolledOverWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCreditRolledOver(out var value)) {
    ///     // `value` is of type `CreditRolledOverWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCreditRolledOver([NotNullWhen(true)] out CreditRolledOverWebhookEvent? value)
    {
        value = this.Value as CreditRolledOverWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CreditRolloverForfeitedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCreditRolloverForfeited(out var value)) {
    ///     // `value` is of type `CreditRolloverForfeitedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCreditRolloverForfeited(
        [NotNullWhen(true)] out CreditRolloverForfeitedWebhookEvent? value
    )
    {
        value = this.Value as CreditRolloverForfeitedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CustomerCreatedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCustomerCreated(out var value)) {
    ///     // `value` is of type `CustomerCreatedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCustomerCreated([NotNullWhen(true)] out CustomerCreatedWebhookEvent? value)
    {
        value = this.Value as CustomerCreatedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CustomerUpdatedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCustomerUpdated(out var value)) {
    ///     // `value` is of type `CustomerUpdatedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCustomerUpdated([NotNullWhen(true)] out CustomerUpdatedWebhookEvent? value)
    {
        value = this.Value as CustomerUpdatedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="DiscountCreatedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickDiscountCreated(out var value)) {
    ///     // `value` is of type `DiscountCreatedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickDiscountCreated([NotNullWhen(true)] out DiscountCreatedWebhookEvent? value)
    {
        value = this.Value as DiscountCreatedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="DiscountDeletedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickDiscountDeleted(out var value)) {
    ///     // `value` is of type `DiscountDeletedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickDiscountDeleted([NotNullWhen(true)] out DiscountDeletedWebhookEvent? value)
    {
        value = this.Value as DiscountDeletedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="DiscountUpdatedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickDiscountUpdated(out var value)) {
    ///     // `value` is of type `DiscountUpdatedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickDiscountUpdated([NotNullWhen(true)] out DiscountUpdatedWebhookEvent? value)
    {
        value = this.Value as DiscountUpdatedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="DisputeAcceptedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickDisputeAccepted(out var value)) {
    ///     // `value` is of type `DisputeAcceptedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickDisputeAccepted([NotNullWhen(true)] out DisputeAcceptedWebhookEvent? value)
    {
        value = this.Value as DisputeAcceptedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="DisputeCancelledWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickDisputeCancelled(out var value)) {
    ///     // `value` is of type `DisputeCancelledWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickDisputeCancelled([NotNullWhen(true)] out DisputeCancelledWebhookEvent? value)
    {
        value = this.Value as DisputeCancelledWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="DisputeChallengedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickDisputeChallenged(out var value)) {
    ///     // `value` is of type `DisputeChallengedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickDisputeChallenged(
        [NotNullWhen(true)] out DisputeChallengedWebhookEvent? value
    )
    {
        value = this.Value as DisputeChallengedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="DisputeExpiredWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickDisputeExpired(out var value)) {
    ///     // `value` is of type `DisputeExpiredWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickDisputeExpired([NotNullWhen(true)] out DisputeExpiredWebhookEvent? value)
    {
        value = this.Value as DisputeExpiredWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="DisputeLostWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickDisputeLost(out var value)) {
    ///     // `value` is of type `DisputeLostWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickDisputeLost([NotNullWhen(true)] out DisputeLostWebhookEvent? value)
    {
        value = this.Value as DisputeLostWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="DisputeOpenedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickDisputeOpened(out var value)) {
    ///     // `value` is of type `DisputeOpenedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickDisputeOpened([NotNullWhen(true)] out DisputeOpenedWebhookEvent? value)
    {
        value = this.Value as DisputeOpenedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="DisputeWonWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickDisputeWon(out var value)) {
    ///     // `value` is of type `DisputeWonWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickDisputeWon([NotNullWhen(true)] out DisputeWonWebhookEvent? value)
    {
        value = this.Value as DisputeWonWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="DunningRecoveredWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickDunningRecovered(out var value)) {
    ///     // `value` is of type `DunningRecoveredWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickDunningRecovered([NotNullWhen(true)] out DunningRecoveredWebhookEvent? value)
    {
        value = this.Value as DunningRecoveredWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="DunningStartedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickDunningStarted(out var value)) {
    ///     // `value` is of type `DunningStartedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickDunningStarted([NotNullWhen(true)] out DunningStartedWebhookEvent? value)
    {
        value = this.Value as DunningStartedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="EntitlementGrantCreatedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickEntitlementGrantCreated(out var value)) {
    ///     // `value` is of type `EntitlementGrantCreatedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickEntitlementGrantCreated(
        [NotNullWhen(true)] out EntitlementGrantCreatedWebhookEvent? value
    )
    {
        value = this.Value as EntitlementGrantCreatedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="EntitlementGrantDeliveredWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickEntitlementGrantDelivered(out var value)) {
    ///     // `value` is of type `EntitlementGrantDeliveredWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickEntitlementGrantDelivered(
        [NotNullWhen(true)] out EntitlementGrantDeliveredWebhookEvent? value
    )
    {
        value = this.Value as EntitlementGrantDeliveredWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="EntitlementGrantFailedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickEntitlementGrantFailed(out var value)) {
    ///     // `value` is of type `EntitlementGrantFailedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickEntitlementGrantFailed(
        [NotNullWhen(true)] out EntitlementGrantFailedWebhookEvent? value
    )
    {
        value = this.Value as EntitlementGrantFailedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="EntitlementGrantRevokedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickEntitlementGrantRevoked(out var value)) {
    ///     // `value` is of type `EntitlementGrantRevokedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickEntitlementGrantRevoked(
        [NotNullWhen(true)] out EntitlementGrantRevokedWebhookEvent? value
    )
    {
        value = this.Value as EntitlementGrantRevokedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="InvoiceFinalizedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickInvoiceFinalized(out var value)) {
    ///     // `value` is of type `InvoiceFinalizedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickInvoiceFinalized([NotNullWhen(true)] out InvoiceFinalizedWebhookEvent? value)
    {
        value = this.Value as InvoiceFinalizedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="InvoiceMarkedUncollectableWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickInvoiceMarkedUncollectable(out var value)) {
    ///     // `value` is of type `InvoiceMarkedUncollectableWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickInvoiceMarkedUncollectable(
        [NotNullWhen(true)] out InvoiceMarkedUncollectableWebhookEvent? value
    )
    {
        value = this.Value as InvoiceMarkedUncollectableWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="InvoicePaidWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickInvoicePaid(out var value)) {
    ///     // `value` is of type `InvoicePaidWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickInvoicePaid([NotNullWhen(true)] out InvoicePaidWebhookEvent? value)
    {
        value = this.Value as InvoicePaidWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="InvoicePastDueWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickInvoicePastDue(out var value)) {
    ///     // `value` is of type `InvoicePastDueWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickInvoicePastDue([NotNullWhen(true)] out InvoicePastDueWebhookEvent? value)
    {
        value = this.Value as InvoicePastDueWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="InvoicePaymentFailedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickInvoicePaymentFailed(out var value)) {
    ///     // `value` is of type `InvoicePaymentFailedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickInvoicePaymentFailed(
        [NotNullWhen(true)] out InvoicePaymentFailedWebhookEvent? value
    )
    {
        value = this.Value as InvoicePaymentFailedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="InvoiceReopenedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickInvoiceReopened(out var value)) {
    ///     // `value` is of type `InvoiceReopenedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickInvoiceReopened([NotNullWhen(true)] out InvoiceReopenedWebhookEvent? value)
    {
        value = this.Value as InvoiceReopenedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="InvoiceSentWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickInvoiceSent(out var value)) {
    ///     // `value` is of type `InvoiceSentWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickInvoiceSent([NotNullWhen(true)] out InvoiceSentWebhookEvent? value)
    {
        value = this.Value as InvoiceSentWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="InvoiceVoidedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickInvoiceVoided(out var value)) {
    ///     // `value` is of type `InvoiceVoidedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickInvoiceVoided([NotNullWhen(true)] out InvoiceVoidedWebhookEvent? value)
    {
        value = this.Value as InvoiceVoidedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="LicenseKeyCreatedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickLicenseKeyCreated(out var value)) {
    ///     // `value` is of type `LicenseKeyCreatedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickLicenseKeyCreated(
        [NotNullWhen(true)] out LicenseKeyCreatedWebhookEvent? value
    )
    {
        value = this.Value as LicenseKeyCreatedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="PaymentCancelledWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickPaymentCancelled(out var value)) {
    ///     // `value` is of type `PaymentCancelledWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickPaymentCancelled([NotNullWhen(true)] out PaymentCancelledWebhookEvent? value)
    {
        value = this.Value as PaymentCancelledWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="PaymentFailedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickPaymentFailed(out var value)) {
    ///     // `value` is of type `PaymentFailedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickPaymentFailed([NotNullWhen(true)] out PaymentFailedWebhookEvent? value)
    {
        value = this.Value as PaymentFailedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="PaymentProcessingWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickPaymentProcessing(out var value)) {
    ///     // `value` is of type `PaymentProcessingWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickPaymentProcessing(
        [NotNullWhen(true)] out PaymentProcessingWebhookEvent? value
    )
    {
        value = this.Value as PaymentProcessingWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="PaymentSucceededWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickPaymentSucceeded(out var value)) {
    ///     // `value` is of type `PaymentSucceededWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickPaymentSucceeded([NotNullWhen(true)] out PaymentSucceededWebhookEvent? value)
    {
        value = this.Value as PaymentSucceededWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="PayoutCreatedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickPayoutCreated(out var value)) {
    ///     // `value` is of type `PayoutCreatedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickPayoutCreated([NotNullWhen(true)] out PayoutCreatedWebhookEvent? value)
    {
        value = this.Value as PayoutCreatedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="PayoutFailedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickPayoutFailed(out var value)) {
    ///     // `value` is of type `PayoutFailedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickPayoutFailed([NotNullWhen(true)] out PayoutFailedWebhookEvent? value)
    {
        value = this.Value as PayoutFailedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="PayoutInProgressWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickPayoutInProgress(out var value)) {
    ///     // `value` is of type `PayoutInProgressWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickPayoutInProgress([NotNullWhen(true)] out PayoutInProgressWebhookEvent? value)
    {
        value = this.Value as PayoutInProgressWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="PayoutOnHoldWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickPayoutOnHold(out var value)) {
    ///     // `value` is of type `PayoutOnHoldWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickPayoutOnHold([NotNullWhen(true)] out PayoutOnHoldWebhookEvent? value)
    {
        value = this.Value as PayoutOnHoldWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="PayoutSuccessWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickPayoutSuccess(out var value)) {
    ///     // `value` is of type `PayoutSuccessWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickPayoutSuccess([NotNullWhen(true)] out PayoutSuccessWebhookEvent? value)
    {
        value = this.Value as PayoutSuccessWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ProductCreatedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickProductCreated(out var value)) {
    ///     // `value` is of type `ProductCreatedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickProductCreated([NotNullWhen(true)] out ProductCreatedWebhookEvent? value)
    {
        value = this.Value as ProductCreatedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ProductUpdatedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickProductUpdated(out var value)) {
    ///     // `value` is of type `ProductUpdatedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickProductUpdated([NotNullWhen(true)] out ProductUpdatedWebhookEvent? value)
    {
        value = this.Value as ProductUpdatedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="RefundFailedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickRefundFailed(out var value)) {
    ///     // `value` is of type `RefundFailedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickRefundFailed([NotNullWhen(true)] out RefundFailedWebhookEvent? value)
    {
        value = this.Value as RefundFailedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="RefundSucceededWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickRefundSucceeded(out var value)) {
    ///     // `value` is of type `RefundSucceededWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickRefundSucceeded([NotNullWhen(true)] out RefundSucceededWebhookEvent? value)
    {
        value = this.Value as RefundSucceededWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="SubscriptionActiveWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSubscriptionActive(out var value)) {
    ///     // `value` is of type `SubscriptionActiveWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSubscriptionActive(
        [NotNullWhen(true)] out SubscriptionActiveWebhookEvent? value
    )
    {
        value = this.Value as SubscriptionActiveWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="SubscriptionCancelledWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSubscriptionCancelled(out var value)) {
    ///     // `value` is of type `SubscriptionCancelledWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSubscriptionCancelled(
        [NotNullWhen(true)] out SubscriptionCancelledWebhookEvent? value
    )
    {
        value = this.Value as SubscriptionCancelledWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="SubscriptionExpiredWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSubscriptionExpired(out var value)) {
    ///     // `value` is of type `SubscriptionExpiredWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSubscriptionExpired(
        [NotNullWhen(true)] out SubscriptionExpiredWebhookEvent? value
    )
    {
        value = this.Value as SubscriptionExpiredWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="SubscriptionFailedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSubscriptionFailed(out var value)) {
    ///     // `value` is of type `SubscriptionFailedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSubscriptionFailed(
        [NotNullWhen(true)] out SubscriptionFailedWebhookEvent? value
    )
    {
        value = this.Value as SubscriptionFailedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="SubscriptionOnHoldWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSubscriptionOnHold(out var value)) {
    ///     // `value` is of type `SubscriptionOnHoldWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSubscriptionOnHold(
        [NotNullWhen(true)] out SubscriptionOnHoldWebhookEvent? value
    )
    {
        value = this.Value as SubscriptionOnHoldWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="SubscriptionPastDueWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSubscriptionPastDue(out var value)) {
    ///     // `value` is of type `SubscriptionPastDueWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSubscriptionPastDue(
        [NotNullWhen(true)] out SubscriptionPastDueWebhookEvent? value
    )
    {
        value = this.Value as SubscriptionPastDueWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="SubscriptionPausedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSubscriptionPaused(out var value)) {
    ///     // `value` is of type `SubscriptionPausedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSubscriptionPaused(
        [NotNullWhen(true)] out SubscriptionPausedWebhookEvent? value
    )
    {
        value = this.Value as SubscriptionPausedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="SubscriptionPaymentMethodInactiveWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSubscriptionPaymentMethodInactive(out var value)) {
    ///     // `value` is of type `SubscriptionPaymentMethodInactiveWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSubscriptionPaymentMethodInactive(
        [NotNullWhen(true)] out SubscriptionPaymentMethodInactiveWebhookEvent? value
    )
    {
        value = this.Value as SubscriptionPaymentMethodInactiveWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="SubscriptionPlanChangedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSubscriptionPlanChanged(out var value)) {
    ///     // `value` is of type `SubscriptionPlanChangedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSubscriptionPlanChanged(
        [NotNullWhen(true)] out SubscriptionPlanChangedWebhookEvent? value
    )
    {
        value = this.Value as SubscriptionPlanChangedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="SubscriptionReactivatedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSubscriptionReactivated(out var value)) {
    ///     // `value` is of type `SubscriptionReactivatedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSubscriptionReactivated(
        [NotNullWhen(true)] out SubscriptionReactivatedWebhookEvent? value
    )
    {
        value = this.Value as SubscriptionReactivatedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="SubscriptionRenewedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSubscriptionRenewed(out var value)) {
    ///     // `value` is of type `SubscriptionRenewedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSubscriptionRenewed(
        [NotNullWhen(true)] out SubscriptionRenewedWebhookEvent? value
    )
    {
        value = this.Value as SubscriptionRenewedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="SubscriptionUnpausedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSubscriptionUnpaused(out var value)) {
    ///     // `value` is of type `SubscriptionUnpausedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSubscriptionUnpaused(
        [NotNullWhen(true)] out SubscriptionUnpausedWebhookEvent? value
    )
    {
        value = this.Value as SubscriptionUnpausedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="SubscriptionUpcomingResumeWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSubscriptionUpcomingResume(out var value)) {
    ///     // `value` is of type `SubscriptionUpcomingResumeWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSubscriptionUpcomingResume(
        [NotNullWhen(true)] out SubscriptionUpcomingResumeWebhookEvent? value
    )
    {
        value = this.Value as SubscriptionUpcomingResumeWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="SubscriptionUpdatePaymentMethodWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSubscriptionUpdatePaymentMethod(out var value)) {
    ///     // `value` is of type `SubscriptionUpdatePaymentMethodWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSubscriptionUpdatePaymentMethod(
        [NotNullWhen(true)] out SubscriptionUpdatePaymentMethodWebhookEvent? value
    )
    {
        value = this.Value as SubscriptionUpdatePaymentMethodWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="SubscriptionUpdatedWebhookEvent"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickSubscriptionUpdated(out var value)) {
    ///     // `value` is of type `SubscriptionUpdatedWebhookEvent`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickSubscriptionUpdated(
        [NotNullWhen(true)] out SubscriptionUpdatedWebhookEvent? value
    )
    {
        value = this.Value as SubscriptionUpdatedWebhookEvent;
        return value != null;
    }

    /// <summary>
    /// Calls the function parameter corresponding to the variant the instance was constructed with.
    ///
    /// <para>Use the <c>TryPick</c> method(s) if you don't need to handle every variant, or <see cref="Match"/>
    /// if you need your function parameters to return something.</para>
    ///
    /// <exception cref="DodoPaymentsInvalidDataException">
    /// Thrown when the instance was constructed with an unknown variant (e.g. deserialized from raw data
    /// that doesn't match any variant's expected shape).
    /// </exception>
    ///
    /// <example>
    /// <code>
    /// instance.Switch(
    ///     (AbandonedCheckoutDetectedWebhookEvent value) =&gt; {...},
    ///     (AbandonedCheckoutRecoveredWebhookEvent value) =&gt; {...},
    ///     (CheckoutSessionBlockedWebhookEvent value) =&gt; {...},
    ///     (CheckoutSessionCreatedWebhookEvent value) =&gt; {...},
    ///     (CheckoutSessionExpiredWebhookEvent value) =&gt; {...},
    ///     (CheckoutSessionUpdatedWebhookEvent value) =&gt; {...},
    ///     (CreditAddedWebhookEvent value) =&gt; {...},
    ///     (CreditAutoTopUpFailedWebhookEvent value) =&gt; {...},
    ///     (CreditAutoTopUpSucceededWebhookEvent value) =&gt; {...},
    ///     (CreditBalanceLowWebhookEvent value) =&gt; {...},
    ///     (CreditDeductedWebhookEvent value) =&gt; {...},
    ///     (CreditExpiredWebhookEvent value) =&gt; {...},
    ///     (CreditManualAdjustmentWebhookEvent value) =&gt; {...},
    ///     (CreditOverageChargedWebhookEvent value) =&gt; {...},
    ///     (CreditOverageResetWebhookEvent value) =&gt; {...},
    ///     (CreditRolledOverWebhookEvent value) =&gt; {...},
    ///     (CreditRolloverForfeitedWebhookEvent value) =&gt; {...},
    ///     (CustomerCreatedWebhookEvent value) =&gt; {...},
    ///     (CustomerUpdatedWebhookEvent value) =&gt; {...},
    ///     (DiscountCreatedWebhookEvent value) =&gt; {...},
    ///     (DiscountDeletedWebhookEvent value) =&gt; {...},
    ///     (DiscountUpdatedWebhookEvent value) =&gt; {...},
    ///     (DisputeAcceptedWebhookEvent value) =&gt; {...},
    ///     (DisputeCancelledWebhookEvent value) =&gt; {...},
    ///     (DisputeChallengedWebhookEvent value) =&gt; {...},
    ///     (DisputeExpiredWebhookEvent value) =&gt; {...},
    ///     (DisputeLostWebhookEvent value) =&gt; {...},
    ///     (DisputeOpenedWebhookEvent value) =&gt; {...},
    ///     (DisputeWonWebhookEvent value) =&gt; {...},
    ///     (DunningRecoveredWebhookEvent value) =&gt; {...},
    ///     (DunningStartedWebhookEvent value) =&gt; {...},
    ///     (EntitlementGrantCreatedWebhookEvent value) =&gt; {...},
    ///     (EntitlementGrantDeliveredWebhookEvent value) =&gt; {...},
    ///     (EntitlementGrantFailedWebhookEvent value) =&gt; {...},
    ///     (EntitlementGrantRevokedWebhookEvent value) =&gt; {...},
    ///     (InvoiceFinalizedWebhookEvent value) =&gt; {...},
    ///     (InvoiceMarkedUncollectableWebhookEvent value) =&gt; {...},
    ///     (InvoicePaidWebhookEvent value) =&gt; {...},
    ///     (InvoicePastDueWebhookEvent value) =&gt; {...},
    ///     (InvoicePaymentFailedWebhookEvent value) =&gt; {...},
    ///     (InvoiceReopenedWebhookEvent value) =&gt; {...},
    ///     (InvoiceSentWebhookEvent value) =&gt; {...},
    ///     (InvoiceVoidedWebhookEvent value) =&gt; {...},
    ///     (LicenseKeyCreatedWebhookEvent value) =&gt; {...},
    ///     (PaymentCancelledWebhookEvent value) =&gt; {...},
    ///     (PaymentFailedWebhookEvent value) =&gt; {...},
    ///     (PaymentProcessingWebhookEvent value) =&gt; {...},
    ///     (PaymentSucceededWebhookEvent value) =&gt; {...},
    ///     (PayoutCreatedWebhookEvent value) =&gt; {...},
    ///     (PayoutFailedWebhookEvent value) =&gt; {...},
    ///     (PayoutInProgressWebhookEvent value) =&gt; {...},
    ///     (PayoutOnHoldWebhookEvent value) =&gt; {...},
    ///     (PayoutSuccessWebhookEvent value) =&gt; {...},
    ///     (ProductCreatedWebhookEvent value) =&gt; {...},
    ///     (ProductUpdatedWebhookEvent value) =&gt; {...},
    ///     (RefundFailedWebhookEvent value) =&gt; {...},
    ///     (RefundSucceededWebhookEvent value) =&gt; {...},
    ///     (SubscriptionActiveWebhookEvent value) =&gt; {...},
    ///     (SubscriptionCancelledWebhookEvent value) =&gt; {...},
    ///     (SubscriptionExpiredWebhookEvent value) =&gt; {...},
    ///     (SubscriptionFailedWebhookEvent value) =&gt; {...},
    ///     (SubscriptionOnHoldWebhookEvent value) =&gt; {...},
    ///     (SubscriptionPastDueWebhookEvent value) =&gt; {...},
    ///     (SubscriptionPausedWebhookEvent value) =&gt; {...},
    ///     (SubscriptionPaymentMethodInactiveWebhookEvent value) =&gt; {...},
    ///     (SubscriptionPlanChangedWebhookEvent value) =&gt; {...},
    ///     (SubscriptionReactivatedWebhookEvent value) =&gt; {...},
    ///     (SubscriptionRenewedWebhookEvent value) =&gt; {...},
    ///     (SubscriptionUnpausedWebhookEvent value) =&gt; {...},
    ///     (SubscriptionUpcomingResumeWebhookEvent value) =&gt; {...},
    ///     (SubscriptionUpdatePaymentMethodWebhookEvent value) =&gt; {...},
    ///     (SubscriptionUpdatedWebhookEvent value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<AbandonedCheckoutDetectedWebhookEvent> abandonedCheckoutDetected,
        Action<AbandonedCheckoutRecoveredWebhookEvent> abandonedCheckoutRecovered,
        Action<CheckoutSessionBlockedWebhookEvent> checkoutSessionBlocked,
        Action<CheckoutSessionCreatedWebhookEvent> checkoutSessionCreated,
        Action<CheckoutSessionExpiredWebhookEvent> checkoutSessionExpired,
        Action<CheckoutSessionUpdatedWebhookEvent> checkoutSessionUpdated,
        Action<CreditAddedWebhookEvent> creditAdded,
        Action<CreditAutoTopUpFailedWebhookEvent> creditAutoTopUpFailed,
        Action<CreditAutoTopUpSucceededWebhookEvent> creditAutoTopUpSucceeded,
        Action<CreditBalanceLowWebhookEvent> creditBalanceLow,
        Action<CreditDeductedWebhookEvent> creditDeducted,
        Action<CreditExpiredWebhookEvent> creditExpired,
        Action<CreditManualAdjustmentWebhookEvent> creditManualAdjustment,
        Action<CreditOverageChargedWebhookEvent> creditOverageCharged,
        Action<CreditOverageResetWebhookEvent> creditOverageReset,
        Action<CreditRolledOverWebhookEvent> creditRolledOver,
        Action<CreditRolloverForfeitedWebhookEvent> creditRolloverForfeited,
        Action<CustomerCreatedWebhookEvent> customerCreated,
        Action<CustomerUpdatedWebhookEvent> customerUpdated,
        Action<DiscountCreatedWebhookEvent> discountCreated,
        Action<DiscountDeletedWebhookEvent> discountDeleted,
        Action<DiscountUpdatedWebhookEvent> discountUpdated,
        Action<DisputeAcceptedWebhookEvent> disputeAccepted,
        Action<DisputeCancelledWebhookEvent> disputeCancelled,
        Action<DisputeChallengedWebhookEvent> disputeChallenged,
        Action<DisputeExpiredWebhookEvent> disputeExpired,
        Action<DisputeLostWebhookEvent> disputeLost,
        Action<DisputeOpenedWebhookEvent> disputeOpened,
        Action<DisputeWonWebhookEvent> disputeWon,
        Action<DunningRecoveredWebhookEvent> dunningRecovered,
        Action<DunningStartedWebhookEvent> dunningStarted,
        Action<EntitlementGrantCreatedWebhookEvent> entitlementGrantCreated,
        Action<EntitlementGrantDeliveredWebhookEvent> entitlementGrantDelivered,
        Action<EntitlementGrantFailedWebhookEvent> entitlementGrantFailed,
        Action<EntitlementGrantRevokedWebhookEvent> entitlementGrantRevoked,
        Action<InvoiceFinalizedWebhookEvent> invoiceFinalized,
        Action<InvoiceMarkedUncollectableWebhookEvent> invoiceMarkedUncollectable,
        Action<InvoicePaidWebhookEvent> invoicePaid,
        Action<InvoicePastDueWebhookEvent> invoicePastDue,
        Action<InvoicePaymentFailedWebhookEvent> invoicePaymentFailed,
        Action<InvoiceReopenedWebhookEvent> invoiceReopened,
        Action<InvoiceSentWebhookEvent> invoiceSent,
        Action<InvoiceVoidedWebhookEvent> invoiceVoided,
        Action<LicenseKeyCreatedWebhookEvent> licenseKeyCreated,
        Action<PaymentCancelledWebhookEvent> paymentCancelled,
        Action<PaymentFailedWebhookEvent> paymentFailed,
        Action<PaymentProcessingWebhookEvent> paymentProcessing,
        Action<PaymentSucceededWebhookEvent> paymentSucceeded,
        Action<PayoutCreatedWebhookEvent> payoutCreated,
        Action<PayoutFailedWebhookEvent> payoutFailed,
        Action<PayoutInProgressWebhookEvent> payoutInProgress,
        Action<PayoutOnHoldWebhookEvent> payoutOnHold,
        Action<PayoutSuccessWebhookEvent> payoutSuccess,
        Action<ProductCreatedWebhookEvent> productCreated,
        Action<ProductUpdatedWebhookEvent> productUpdated,
        Action<RefundFailedWebhookEvent> refundFailed,
        Action<RefundSucceededWebhookEvent> refundSucceeded,
        Action<SubscriptionActiveWebhookEvent> subscriptionActive,
        Action<SubscriptionCancelledWebhookEvent> subscriptionCancelled,
        Action<SubscriptionExpiredWebhookEvent> subscriptionExpired,
        Action<SubscriptionFailedWebhookEvent> subscriptionFailed,
        Action<SubscriptionOnHoldWebhookEvent> subscriptionOnHold,
        Action<SubscriptionPastDueWebhookEvent> subscriptionPastDue,
        Action<SubscriptionPausedWebhookEvent> subscriptionPaused,
        Action<SubscriptionPaymentMethodInactiveWebhookEvent> subscriptionPaymentMethodInactive,
        Action<SubscriptionPlanChangedWebhookEvent> subscriptionPlanChanged,
        Action<SubscriptionReactivatedWebhookEvent> subscriptionReactivated,
        Action<SubscriptionRenewedWebhookEvent> subscriptionRenewed,
        Action<SubscriptionUnpausedWebhookEvent> subscriptionUnpaused,
        Action<SubscriptionUpcomingResumeWebhookEvent> subscriptionUpcomingResume,
        Action<SubscriptionUpdatePaymentMethodWebhookEvent> subscriptionUpdatePaymentMethod,
        Action<SubscriptionUpdatedWebhookEvent> subscriptionUpdated
    )
    {
        switch (this.Value)
        {
            case AbandonedCheckoutDetectedWebhookEvent value:
                abandonedCheckoutDetected(value);
                break;
            case AbandonedCheckoutRecoveredWebhookEvent value:
                abandonedCheckoutRecovered(value);
                break;
            case CheckoutSessionBlockedWebhookEvent value:
                checkoutSessionBlocked(value);
                break;
            case CheckoutSessionCreatedWebhookEvent value:
                checkoutSessionCreated(value);
                break;
            case CheckoutSessionExpiredWebhookEvent value:
                checkoutSessionExpired(value);
                break;
            case CheckoutSessionUpdatedWebhookEvent value:
                checkoutSessionUpdated(value);
                break;
            case CreditAddedWebhookEvent value:
                creditAdded(value);
                break;
            case CreditAutoTopUpFailedWebhookEvent value:
                creditAutoTopUpFailed(value);
                break;
            case CreditAutoTopUpSucceededWebhookEvent value:
                creditAutoTopUpSucceeded(value);
                break;
            case CreditBalanceLowWebhookEvent value:
                creditBalanceLow(value);
                break;
            case CreditDeductedWebhookEvent value:
                creditDeducted(value);
                break;
            case CreditExpiredWebhookEvent value:
                creditExpired(value);
                break;
            case CreditManualAdjustmentWebhookEvent value:
                creditManualAdjustment(value);
                break;
            case CreditOverageChargedWebhookEvent value:
                creditOverageCharged(value);
                break;
            case CreditOverageResetWebhookEvent value:
                creditOverageReset(value);
                break;
            case CreditRolledOverWebhookEvent value:
                creditRolledOver(value);
                break;
            case CreditRolloverForfeitedWebhookEvent value:
                creditRolloverForfeited(value);
                break;
            case CustomerCreatedWebhookEvent value:
                customerCreated(value);
                break;
            case CustomerUpdatedWebhookEvent value:
                customerUpdated(value);
                break;
            case DiscountCreatedWebhookEvent value:
                discountCreated(value);
                break;
            case DiscountDeletedWebhookEvent value:
                discountDeleted(value);
                break;
            case DiscountUpdatedWebhookEvent value:
                discountUpdated(value);
                break;
            case DisputeAcceptedWebhookEvent value:
                disputeAccepted(value);
                break;
            case DisputeCancelledWebhookEvent value:
                disputeCancelled(value);
                break;
            case DisputeChallengedWebhookEvent value:
                disputeChallenged(value);
                break;
            case DisputeExpiredWebhookEvent value:
                disputeExpired(value);
                break;
            case DisputeLostWebhookEvent value:
                disputeLost(value);
                break;
            case DisputeOpenedWebhookEvent value:
                disputeOpened(value);
                break;
            case DisputeWonWebhookEvent value:
                disputeWon(value);
                break;
            case DunningRecoveredWebhookEvent value:
                dunningRecovered(value);
                break;
            case DunningStartedWebhookEvent value:
                dunningStarted(value);
                break;
            case EntitlementGrantCreatedWebhookEvent value:
                entitlementGrantCreated(value);
                break;
            case EntitlementGrantDeliveredWebhookEvent value:
                entitlementGrantDelivered(value);
                break;
            case EntitlementGrantFailedWebhookEvent value:
                entitlementGrantFailed(value);
                break;
            case EntitlementGrantRevokedWebhookEvent value:
                entitlementGrantRevoked(value);
                break;
            case InvoiceFinalizedWebhookEvent value:
                invoiceFinalized(value);
                break;
            case InvoiceMarkedUncollectableWebhookEvent value:
                invoiceMarkedUncollectable(value);
                break;
            case InvoicePaidWebhookEvent value:
                invoicePaid(value);
                break;
            case InvoicePastDueWebhookEvent value:
                invoicePastDue(value);
                break;
            case InvoicePaymentFailedWebhookEvent value:
                invoicePaymentFailed(value);
                break;
            case InvoiceReopenedWebhookEvent value:
                invoiceReopened(value);
                break;
            case InvoiceSentWebhookEvent value:
                invoiceSent(value);
                break;
            case InvoiceVoidedWebhookEvent value:
                invoiceVoided(value);
                break;
            case LicenseKeyCreatedWebhookEvent value:
                licenseKeyCreated(value);
                break;
            case PaymentCancelledWebhookEvent value:
                paymentCancelled(value);
                break;
            case PaymentFailedWebhookEvent value:
                paymentFailed(value);
                break;
            case PaymentProcessingWebhookEvent value:
                paymentProcessing(value);
                break;
            case PaymentSucceededWebhookEvent value:
                paymentSucceeded(value);
                break;
            case PayoutCreatedWebhookEvent value:
                payoutCreated(value);
                break;
            case PayoutFailedWebhookEvent value:
                payoutFailed(value);
                break;
            case PayoutInProgressWebhookEvent value:
                payoutInProgress(value);
                break;
            case PayoutOnHoldWebhookEvent value:
                payoutOnHold(value);
                break;
            case PayoutSuccessWebhookEvent value:
                payoutSuccess(value);
                break;
            case ProductCreatedWebhookEvent value:
                productCreated(value);
                break;
            case ProductUpdatedWebhookEvent value:
                productUpdated(value);
                break;
            case RefundFailedWebhookEvent value:
                refundFailed(value);
                break;
            case RefundSucceededWebhookEvent value:
                refundSucceeded(value);
                break;
            case SubscriptionActiveWebhookEvent value:
                subscriptionActive(value);
                break;
            case SubscriptionCancelledWebhookEvent value:
                subscriptionCancelled(value);
                break;
            case SubscriptionExpiredWebhookEvent value:
                subscriptionExpired(value);
                break;
            case SubscriptionFailedWebhookEvent value:
                subscriptionFailed(value);
                break;
            case SubscriptionOnHoldWebhookEvent value:
                subscriptionOnHold(value);
                break;
            case SubscriptionPastDueWebhookEvent value:
                subscriptionPastDue(value);
                break;
            case SubscriptionPausedWebhookEvent value:
                subscriptionPaused(value);
                break;
            case SubscriptionPaymentMethodInactiveWebhookEvent value:
                subscriptionPaymentMethodInactive(value);
                break;
            case SubscriptionPlanChangedWebhookEvent value:
                subscriptionPlanChanged(value);
                break;
            case SubscriptionReactivatedWebhookEvent value:
                subscriptionReactivated(value);
                break;
            case SubscriptionRenewedWebhookEvent value:
                subscriptionRenewed(value);
                break;
            case SubscriptionUnpausedWebhookEvent value:
                subscriptionUnpaused(value);
                break;
            case SubscriptionUpcomingResumeWebhookEvent value:
                subscriptionUpcomingResume(value);
                break;
            case SubscriptionUpdatePaymentMethodWebhookEvent value:
                subscriptionUpdatePaymentMethod(value);
                break;
            case SubscriptionUpdatedWebhookEvent value:
                subscriptionUpdated(value);
                break;
            default:
                throw new DodoPaymentsInvalidDataException(
                    "Data did not match any variant of UnsafeUnwrapWebhookEvent"
                );
        }
    }

    /// <summary>
    /// Calls the function parameter corresponding to the variant the instance was constructed with and
    /// returns its result.
    ///
    /// <para>Use the <c>TryPick</c> method(s) if you don't need to handle every variant, or <see cref="Switch"/>
    /// if you don't need your function parameters to return a value.</para>
    ///
    /// <exception cref="DodoPaymentsInvalidDataException">
    /// Thrown when the instance was constructed with an unknown variant (e.g. deserialized from raw data
    /// that doesn't match any variant's expected shape).
    /// </exception>
    ///
    /// <example>
    /// <code>
    /// var result = instance.Match(
    ///     (AbandonedCheckoutDetectedWebhookEvent value) =&gt; {...},
    ///     (AbandonedCheckoutRecoveredWebhookEvent value) =&gt; {...},
    ///     (CheckoutSessionBlockedWebhookEvent value) =&gt; {...},
    ///     (CheckoutSessionCreatedWebhookEvent value) =&gt; {...},
    ///     (CheckoutSessionExpiredWebhookEvent value) =&gt; {...},
    ///     (CheckoutSessionUpdatedWebhookEvent value) =&gt; {...},
    ///     (CreditAddedWebhookEvent value) =&gt; {...},
    ///     (CreditAutoTopUpFailedWebhookEvent value) =&gt; {...},
    ///     (CreditAutoTopUpSucceededWebhookEvent value) =&gt; {...},
    ///     (CreditBalanceLowWebhookEvent value) =&gt; {...},
    ///     (CreditDeductedWebhookEvent value) =&gt; {...},
    ///     (CreditExpiredWebhookEvent value) =&gt; {...},
    ///     (CreditManualAdjustmentWebhookEvent value) =&gt; {...},
    ///     (CreditOverageChargedWebhookEvent value) =&gt; {...},
    ///     (CreditOverageResetWebhookEvent value) =&gt; {...},
    ///     (CreditRolledOverWebhookEvent value) =&gt; {...},
    ///     (CreditRolloverForfeitedWebhookEvent value) =&gt; {...},
    ///     (CustomerCreatedWebhookEvent value) =&gt; {...},
    ///     (CustomerUpdatedWebhookEvent value) =&gt; {...},
    ///     (DiscountCreatedWebhookEvent value) =&gt; {...},
    ///     (DiscountDeletedWebhookEvent value) =&gt; {...},
    ///     (DiscountUpdatedWebhookEvent value) =&gt; {...},
    ///     (DisputeAcceptedWebhookEvent value) =&gt; {...},
    ///     (DisputeCancelledWebhookEvent value) =&gt; {...},
    ///     (DisputeChallengedWebhookEvent value) =&gt; {...},
    ///     (DisputeExpiredWebhookEvent value) =&gt; {...},
    ///     (DisputeLostWebhookEvent value) =&gt; {...},
    ///     (DisputeOpenedWebhookEvent value) =&gt; {...},
    ///     (DisputeWonWebhookEvent value) =&gt; {...},
    ///     (DunningRecoveredWebhookEvent value) =&gt; {...},
    ///     (DunningStartedWebhookEvent value) =&gt; {...},
    ///     (EntitlementGrantCreatedWebhookEvent value) =&gt; {...},
    ///     (EntitlementGrantDeliveredWebhookEvent value) =&gt; {...},
    ///     (EntitlementGrantFailedWebhookEvent value) =&gt; {...},
    ///     (EntitlementGrantRevokedWebhookEvent value) =&gt; {...},
    ///     (InvoiceFinalizedWebhookEvent value) =&gt; {...},
    ///     (InvoiceMarkedUncollectableWebhookEvent value) =&gt; {...},
    ///     (InvoicePaidWebhookEvent value) =&gt; {...},
    ///     (InvoicePastDueWebhookEvent value) =&gt; {...},
    ///     (InvoicePaymentFailedWebhookEvent value) =&gt; {...},
    ///     (InvoiceReopenedWebhookEvent value) =&gt; {...},
    ///     (InvoiceSentWebhookEvent value) =&gt; {...},
    ///     (InvoiceVoidedWebhookEvent value) =&gt; {...},
    ///     (LicenseKeyCreatedWebhookEvent value) =&gt; {...},
    ///     (PaymentCancelledWebhookEvent value) =&gt; {...},
    ///     (PaymentFailedWebhookEvent value) =&gt; {...},
    ///     (PaymentProcessingWebhookEvent value) =&gt; {...},
    ///     (PaymentSucceededWebhookEvent value) =&gt; {...},
    ///     (PayoutCreatedWebhookEvent value) =&gt; {...},
    ///     (PayoutFailedWebhookEvent value) =&gt; {...},
    ///     (PayoutInProgressWebhookEvent value) =&gt; {...},
    ///     (PayoutOnHoldWebhookEvent value) =&gt; {...},
    ///     (PayoutSuccessWebhookEvent value) =&gt; {...},
    ///     (ProductCreatedWebhookEvent value) =&gt; {...},
    ///     (ProductUpdatedWebhookEvent value) =&gt; {...},
    ///     (RefundFailedWebhookEvent value) =&gt; {...},
    ///     (RefundSucceededWebhookEvent value) =&gt; {...},
    ///     (SubscriptionActiveWebhookEvent value) =&gt; {...},
    ///     (SubscriptionCancelledWebhookEvent value) =&gt; {...},
    ///     (SubscriptionExpiredWebhookEvent value) =&gt; {...},
    ///     (SubscriptionFailedWebhookEvent value) =&gt; {...},
    ///     (SubscriptionOnHoldWebhookEvent value) =&gt; {...},
    ///     (SubscriptionPastDueWebhookEvent value) =&gt; {...},
    ///     (SubscriptionPausedWebhookEvent value) =&gt; {...},
    ///     (SubscriptionPaymentMethodInactiveWebhookEvent value) =&gt; {...},
    ///     (SubscriptionPlanChangedWebhookEvent value) =&gt; {...},
    ///     (SubscriptionReactivatedWebhookEvent value) =&gt; {...},
    ///     (SubscriptionRenewedWebhookEvent value) =&gt; {...},
    ///     (SubscriptionUnpausedWebhookEvent value) =&gt; {...},
    ///     (SubscriptionUpcomingResumeWebhookEvent value) =&gt; {...},
    ///     (SubscriptionUpdatePaymentMethodWebhookEvent value) =&gt; {...},
    ///     (SubscriptionUpdatedWebhookEvent value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<AbandonedCheckoutDetectedWebhookEvent, T> abandonedCheckoutDetected,
        Func<AbandonedCheckoutRecoveredWebhookEvent, T> abandonedCheckoutRecovered,
        Func<CheckoutSessionBlockedWebhookEvent, T> checkoutSessionBlocked,
        Func<CheckoutSessionCreatedWebhookEvent, T> checkoutSessionCreated,
        Func<CheckoutSessionExpiredWebhookEvent, T> checkoutSessionExpired,
        Func<CheckoutSessionUpdatedWebhookEvent, T> checkoutSessionUpdated,
        Func<CreditAddedWebhookEvent, T> creditAdded,
        Func<CreditAutoTopUpFailedWebhookEvent, T> creditAutoTopUpFailed,
        Func<CreditAutoTopUpSucceededWebhookEvent, T> creditAutoTopUpSucceeded,
        Func<CreditBalanceLowWebhookEvent, T> creditBalanceLow,
        Func<CreditDeductedWebhookEvent, T> creditDeducted,
        Func<CreditExpiredWebhookEvent, T> creditExpired,
        Func<CreditManualAdjustmentWebhookEvent, T> creditManualAdjustment,
        Func<CreditOverageChargedWebhookEvent, T> creditOverageCharged,
        Func<CreditOverageResetWebhookEvent, T> creditOverageReset,
        Func<CreditRolledOverWebhookEvent, T> creditRolledOver,
        Func<CreditRolloverForfeitedWebhookEvent, T> creditRolloverForfeited,
        Func<CustomerCreatedWebhookEvent, T> customerCreated,
        Func<CustomerUpdatedWebhookEvent, T> customerUpdated,
        Func<DiscountCreatedWebhookEvent, T> discountCreated,
        Func<DiscountDeletedWebhookEvent, T> discountDeleted,
        Func<DiscountUpdatedWebhookEvent, T> discountUpdated,
        Func<DisputeAcceptedWebhookEvent, T> disputeAccepted,
        Func<DisputeCancelledWebhookEvent, T> disputeCancelled,
        Func<DisputeChallengedWebhookEvent, T> disputeChallenged,
        Func<DisputeExpiredWebhookEvent, T> disputeExpired,
        Func<DisputeLostWebhookEvent, T> disputeLost,
        Func<DisputeOpenedWebhookEvent, T> disputeOpened,
        Func<DisputeWonWebhookEvent, T> disputeWon,
        Func<DunningRecoveredWebhookEvent, T> dunningRecovered,
        Func<DunningStartedWebhookEvent, T> dunningStarted,
        Func<EntitlementGrantCreatedWebhookEvent, T> entitlementGrantCreated,
        Func<EntitlementGrantDeliveredWebhookEvent, T> entitlementGrantDelivered,
        Func<EntitlementGrantFailedWebhookEvent, T> entitlementGrantFailed,
        Func<EntitlementGrantRevokedWebhookEvent, T> entitlementGrantRevoked,
        Func<InvoiceFinalizedWebhookEvent, T> invoiceFinalized,
        Func<InvoiceMarkedUncollectableWebhookEvent, T> invoiceMarkedUncollectable,
        Func<InvoicePaidWebhookEvent, T> invoicePaid,
        Func<InvoicePastDueWebhookEvent, T> invoicePastDue,
        Func<InvoicePaymentFailedWebhookEvent, T> invoicePaymentFailed,
        Func<InvoiceReopenedWebhookEvent, T> invoiceReopened,
        Func<InvoiceSentWebhookEvent, T> invoiceSent,
        Func<InvoiceVoidedWebhookEvent, T> invoiceVoided,
        Func<LicenseKeyCreatedWebhookEvent, T> licenseKeyCreated,
        Func<PaymentCancelledWebhookEvent, T> paymentCancelled,
        Func<PaymentFailedWebhookEvent, T> paymentFailed,
        Func<PaymentProcessingWebhookEvent, T> paymentProcessing,
        Func<PaymentSucceededWebhookEvent, T> paymentSucceeded,
        Func<PayoutCreatedWebhookEvent, T> payoutCreated,
        Func<PayoutFailedWebhookEvent, T> payoutFailed,
        Func<PayoutInProgressWebhookEvent, T> payoutInProgress,
        Func<PayoutOnHoldWebhookEvent, T> payoutOnHold,
        Func<PayoutSuccessWebhookEvent, T> payoutSuccess,
        Func<ProductCreatedWebhookEvent, T> productCreated,
        Func<ProductUpdatedWebhookEvent, T> productUpdated,
        Func<RefundFailedWebhookEvent, T> refundFailed,
        Func<RefundSucceededWebhookEvent, T> refundSucceeded,
        Func<SubscriptionActiveWebhookEvent, T> subscriptionActive,
        Func<SubscriptionCancelledWebhookEvent, T> subscriptionCancelled,
        Func<SubscriptionExpiredWebhookEvent, T> subscriptionExpired,
        Func<SubscriptionFailedWebhookEvent, T> subscriptionFailed,
        Func<SubscriptionOnHoldWebhookEvent, T> subscriptionOnHold,
        Func<SubscriptionPastDueWebhookEvent, T> subscriptionPastDue,
        Func<SubscriptionPausedWebhookEvent, T> subscriptionPaused,
        Func<SubscriptionPaymentMethodInactiveWebhookEvent, T> subscriptionPaymentMethodInactive,
        Func<SubscriptionPlanChangedWebhookEvent, T> subscriptionPlanChanged,
        Func<SubscriptionReactivatedWebhookEvent, T> subscriptionReactivated,
        Func<SubscriptionRenewedWebhookEvent, T> subscriptionRenewed,
        Func<SubscriptionUnpausedWebhookEvent, T> subscriptionUnpaused,
        Func<SubscriptionUpcomingResumeWebhookEvent, T> subscriptionUpcomingResume,
        Func<SubscriptionUpdatePaymentMethodWebhookEvent, T> subscriptionUpdatePaymentMethod,
        Func<SubscriptionUpdatedWebhookEvent, T> subscriptionUpdated
    )
    {
        return this.Value switch
        {
            AbandonedCheckoutDetectedWebhookEvent value => abandonedCheckoutDetected(value),
            AbandonedCheckoutRecoveredWebhookEvent value => abandonedCheckoutRecovered(value),
            CheckoutSessionBlockedWebhookEvent value => checkoutSessionBlocked(value),
            CheckoutSessionCreatedWebhookEvent value => checkoutSessionCreated(value),
            CheckoutSessionExpiredWebhookEvent value => checkoutSessionExpired(value),
            CheckoutSessionUpdatedWebhookEvent value => checkoutSessionUpdated(value),
            CreditAddedWebhookEvent value => creditAdded(value),
            CreditAutoTopUpFailedWebhookEvent value => creditAutoTopUpFailed(value),
            CreditAutoTopUpSucceededWebhookEvent value => creditAutoTopUpSucceeded(value),
            CreditBalanceLowWebhookEvent value => creditBalanceLow(value),
            CreditDeductedWebhookEvent value => creditDeducted(value),
            CreditExpiredWebhookEvent value => creditExpired(value),
            CreditManualAdjustmentWebhookEvent value => creditManualAdjustment(value),
            CreditOverageChargedWebhookEvent value => creditOverageCharged(value),
            CreditOverageResetWebhookEvent value => creditOverageReset(value),
            CreditRolledOverWebhookEvent value => creditRolledOver(value),
            CreditRolloverForfeitedWebhookEvent value => creditRolloverForfeited(value),
            CustomerCreatedWebhookEvent value => customerCreated(value),
            CustomerUpdatedWebhookEvent value => customerUpdated(value),
            DiscountCreatedWebhookEvent value => discountCreated(value),
            DiscountDeletedWebhookEvent value => discountDeleted(value),
            DiscountUpdatedWebhookEvent value => discountUpdated(value),
            DisputeAcceptedWebhookEvent value => disputeAccepted(value),
            DisputeCancelledWebhookEvent value => disputeCancelled(value),
            DisputeChallengedWebhookEvent value => disputeChallenged(value),
            DisputeExpiredWebhookEvent value => disputeExpired(value),
            DisputeLostWebhookEvent value => disputeLost(value),
            DisputeOpenedWebhookEvent value => disputeOpened(value),
            DisputeWonWebhookEvent value => disputeWon(value),
            DunningRecoveredWebhookEvent value => dunningRecovered(value),
            DunningStartedWebhookEvent value => dunningStarted(value),
            EntitlementGrantCreatedWebhookEvent value => entitlementGrantCreated(value),
            EntitlementGrantDeliveredWebhookEvent value => entitlementGrantDelivered(value),
            EntitlementGrantFailedWebhookEvent value => entitlementGrantFailed(value),
            EntitlementGrantRevokedWebhookEvent value => entitlementGrantRevoked(value),
            InvoiceFinalizedWebhookEvent value => invoiceFinalized(value),
            InvoiceMarkedUncollectableWebhookEvent value => invoiceMarkedUncollectable(value),
            InvoicePaidWebhookEvent value => invoicePaid(value),
            InvoicePastDueWebhookEvent value => invoicePastDue(value),
            InvoicePaymentFailedWebhookEvent value => invoicePaymentFailed(value),
            InvoiceReopenedWebhookEvent value => invoiceReopened(value),
            InvoiceSentWebhookEvent value => invoiceSent(value),
            InvoiceVoidedWebhookEvent value => invoiceVoided(value),
            LicenseKeyCreatedWebhookEvent value => licenseKeyCreated(value),
            PaymentCancelledWebhookEvent value => paymentCancelled(value),
            PaymentFailedWebhookEvent value => paymentFailed(value),
            PaymentProcessingWebhookEvent value => paymentProcessing(value),
            PaymentSucceededWebhookEvent value => paymentSucceeded(value),
            PayoutCreatedWebhookEvent value => payoutCreated(value),
            PayoutFailedWebhookEvent value => payoutFailed(value),
            PayoutInProgressWebhookEvent value => payoutInProgress(value),
            PayoutOnHoldWebhookEvent value => payoutOnHold(value),
            PayoutSuccessWebhookEvent value => payoutSuccess(value),
            ProductCreatedWebhookEvent value => productCreated(value),
            ProductUpdatedWebhookEvent value => productUpdated(value),
            RefundFailedWebhookEvent value => refundFailed(value),
            RefundSucceededWebhookEvent value => refundSucceeded(value),
            SubscriptionActiveWebhookEvent value => subscriptionActive(value),
            SubscriptionCancelledWebhookEvent value => subscriptionCancelled(value),
            SubscriptionExpiredWebhookEvent value => subscriptionExpired(value),
            SubscriptionFailedWebhookEvent value => subscriptionFailed(value),
            SubscriptionOnHoldWebhookEvent value => subscriptionOnHold(value),
            SubscriptionPastDueWebhookEvent value => subscriptionPastDue(value),
            SubscriptionPausedWebhookEvent value => subscriptionPaused(value),
            SubscriptionPaymentMethodInactiveWebhookEvent value =>
                subscriptionPaymentMethodInactive(value),
            SubscriptionPlanChangedWebhookEvent value => subscriptionPlanChanged(value),
            SubscriptionReactivatedWebhookEvent value => subscriptionReactivated(value),
            SubscriptionRenewedWebhookEvent value => subscriptionRenewed(value),
            SubscriptionUnpausedWebhookEvent value => subscriptionUnpaused(value),
            SubscriptionUpcomingResumeWebhookEvent value => subscriptionUpcomingResume(value),
            SubscriptionUpdatePaymentMethodWebhookEvent value => subscriptionUpdatePaymentMethod(
                value
            ),
            SubscriptionUpdatedWebhookEvent value => subscriptionUpdated(value),
            _ => throw new DodoPaymentsInvalidDataException(
                "Data did not match any variant of UnsafeUnwrapWebhookEvent"
            ),
        };
    }

    public static implicit operator UnsafeUnwrapWebhookEvent(
        AbandonedCheckoutDetectedWebhookEvent value
    ) => new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(
        AbandonedCheckoutRecoveredWebhookEvent value
    ) => new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(
        CheckoutSessionBlockedWebhookEvent value
    ) => new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(
        CheckoutSessionCreatedWebhookEvent value
    ) => new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(
        CheckoutSessionExpiredWebhookEvent value
    ) => new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(
        CheckoutSessionUpdatedWebhookEvent value
    ) => new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(CreditAddedWebhookEvent value) =>
        new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(
        CreditAutoTopUpFailedWebhookEvent value
    ) => new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(
        CreditAutoTopUpSucceededWebhookEvent value
    ) => new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(CreditBalanceLowWebhookEvent value) =>
        new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(CreditDeductedWebhookEvent value) =>
        new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(CreditExpiredWebhookEvent value) =>
        new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(
        CreditManualAdjustmentWebhookEvent value
    ) => new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(
        CreditOverageChargedWebhookEvent value
    ) => new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(
        CreditOverageResetWebhookEvent value
    ) => new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(CreditRolledOverWebhookEvent value) =>
        new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(
        CreditRolloverForfeitedWebhookEvent value
    ) => new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(CustomerCreatedWebhookEvent value) =>
        new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(CustomerUpdatedWebhookEvent value) =>
        new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(DiscountCreatedWebhookEvent value) =>
        new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(DiscountDeletedWebhookEvent value) =>
        new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(DiscountUpdatedWebhookEvent value) =>
        new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(DisputeAcceptedWebhookEvent value) =>
        new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(DisputeCancelledWebhookEvent value) =>
        new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(DisputeChallengedWebhookEvent value) =>
        new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(DisputeExpiredWebhookEvent value) =>
        new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(DisputeLostWebhookEvent value) =>
        new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(DisputeOpenedWebhookEvent value) =>
        new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(DisputeWonWebhookEvent value) =>
        new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(DunningRecoveredWebhookEvent value) =>
        new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(DunningStartedWebhookEvent value) =>
        new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(
        EntitlementGrantCreatedWebhookEvent value
    ) => new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(
        EntitlementGrantDeliveredWebhookEvent value
    ) => new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(
        EntitlementGrantFailedWebhookEvent value
    ) => new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(
        EntitlementGrantRevokedWebhookEvent value
    ) => new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(InvoiceFinalizedWebhookEvent value) =>
        new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(
        InvoiceMarkedUncollectableWebhookEvent value
    ) => new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(InvoicePaidWebhookEvent value) =>
        new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(InvoicePastDueWebhookEvent value) =>
        new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(
        InvoicePaymentFailedWebhookEvent value
    ) => new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(InvoiceReopenedWebhookEvent value) =>
        new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(InvoiceSentWebhookEvent value) =>
        new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(InvoiceVoidedWebhookEvent value) =>
        new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(LicenseKeyCreatedWebhookEvent value) =>
        new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(PaymentCancelledWebhookEvent value) =>
        new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(PaymentFailedWebhookEvent value) =>
        new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(PaymentProcessingWebhookEvent value) =>
        new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(PaymentSucceededWebhookEvent value) =>
        new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(PayoutCreatedWebhookEvent value) =>
        new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(PayoutFailedWebhookEvent value) =>
        new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(PayoutInProgressWebhookEvent value) =>
        new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(PayoutOnHoldWebhookEvent value) =>
        new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(PayoutSuccessWebhookEvent value) =>
        new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(ProductCreatedWebhookEvent value) =>
        new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(ProductUpdatedWebhookEvent value) =>
        new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(RefundFailedWebhookEvent value) =>
        new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(RefundSucceededWebhookEvent value) =>
        new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(
        SubscriptionActiveWebhookEvent value
    ) => new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(
        SubscriptionCancelledWebhookEvent value
    ) => new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(
        SubscriptionExpiredWebhookEvent value
    ) => new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(
        SubscriptionFailedWebhookEvent value
    ) => new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(
        SubscriptionOnHoldWebhookEvent value
    ) => new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(
        SubscriptionPastDueWebhookEvent value
    ) => new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(
        SubscriptionPausedWebhookEvent value
    ) => new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(
        SubscriptionPaymentMethodInactiveWebhookEvent value
    ) => new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(
        SubscriptionPlanChangedWebhookEvent value
    ) => new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(
        SubscriptionReactivatedWebhookEvent value
    ) => new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(
        SubscriptionRenewedWebhookEvent value
    ) => new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(
        SubscriptionUnpausedWebhookEvent value
    ) => new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(
        SubscriptionUpcomingResumeWebhookEvent value
    ) => new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(
        SubscriptionUpdatePaymentMethodWebhookEvent value
    ) => new(value);

    public static implicit operator UnsafeUnwrapWebhookEvent(
        SubscriptionUpdatedWebhookEvent value
    ) => new(value);

    /// <summary>
    /// Validates that the instance was constructed with a known variant and that this variant is valid
    /// (based on its own <c>Validate</c> method).
    ///
    /// <para>This is useful for instances constructed from raw JSON data (e.g. deserialized from an API response).</para>
    ///
    /// <exception cref="DodoPaymentsInvalidDataException">
    /// Thrown when the instance does not pass validation.
    /// </exception>
    /// </summary>
    public override void Validate()
    {
        if (this.Value == null)
        {
            throw new DodoPaymentsInvalidDataException(
                "Data did not match any variant of UnsafeUnwrapWebhookEvent"
            );
        }
        this.Switch(
            (abandonedCheckoutDetected) => abandonedCheckoutDetected.Validate(),
            (abandonedCheckoutRecovered) => abandonedCheckoutRecovered.Validate(),
            (checkoutSessionBlocked) => checkoutSessionBlocked.Validate(),
            (checkoutSessionCreated) => checkoutSessionCreated.Validate(),
            (checkoutSessionExpired) => checkoutSessionExpired.Validate(),
            (checkoutSessionUpdated) => checkoutSessionUpdated.Validate(),
            (creditAdded) => creditAdded.Validate(),
            (creditAutoTopUpFailed) => creditAutoTopUpFailed.Validate(),
            (creditAutoTopUpSucceeded) => creditAutoTopUpSucceeded.Validate(),
            (creditBalanceLow) => creditBalanceLow.Validate(),
            (creditDeducted) => creditDeducted.Validate(),
            (creditExpired) => creditExpired.Validate(),
            (creditManualAdjustment) => creditManualAdjustment.Validate(),
            (creditOverageCharged) => creditOverageCharged.Validate(),
            (creditOverageReset) => creditOverageReset.Validate(),
            (creditRolledOver) => creditRolledOver.Validate(),
            (creditRolloverForfeited) => creditRolloverForfeited.Validate(),
            (customerCreated) => customerCreated.Validate(),
            (customerUpdated) => customerUpdated.Validate(),
            (discountCreated) => discountCreated.Validate(),
            (discountDeleted) => discountDeleted.Validate(),
            (discountUpdated) => discountUpdated.Validate(),
            (disputeAccepted) => disputeAccepted.Validate(),
            (disputeCancelled) => disputeCancelled.Validate(),
            (disputeChallenged) => disputeChallenged.Validate(),
            (disputeExpired) => disputeExpired.Validate(),
            (disputeLost) => disputeLost.Validate(),
            (disputeOpened) => disputeOpened.Validate(),
            (disputeWon) => disputeWon.Validate(),
            (dunningRecovered) => dunningRecovered.Validate(),
            (dunningStarted) => dunningStarted.Validate(),
            (entitlementGrantCreated) => entitlementGrantCreated.Validate(),
            (entitlementGrantDelivered) => entitlementGrantDelivered.Validate(),
            (entitlementGrantFailed) => entitlementGrantFailed.Validate(),
            (entitlementGrantRevoked) => entitlementGrantRevoked.Validate(),
            (invoiceFinalized) => invoiceFinalized.Validate(),
            (invoiceMarkedUncollectable) => invoiceMarkedUncollectable.Validate(),
            (invoicePaid) => invoicePaid.Validate(),
            (invoicePastDue) => invoicePastDue.Validate(),
            (invoicePaymentFailed) => invoicePaymentFailed.Validate(),
            (invoiceReopened) => invoiceReopened.Validate(),
            (invoiceSent) => invoiceSent.Validate(),
            (invoiceVoided) => invoiceVoided.Validate(),
            (licenseKeyCreated) => licenseKeyCreated.Validate(),
            (paymentCancelled) => paymentCancelled.Validate(),
            (paymentFailed) => paymentFailed.Validate(),
            (paymentProcessing) => paymentProcessing.Validate(),
            (paymentSucceeded) => paymentSucceeded.Validate(),
            (payoutCreated) => payoutCreated.Validate(),
            (payoutFailed) => payoutFailed.Validate(),
            (payoutInProgress) => payoutInProgress.Validate(),
            (payoutOnHold) => payoutOnHold.Validate(),
            (payoutSuccess) => payoutSuccess.Validate(),
            (productCreated) => productCreated.Validate(),
            (productUpdated) => productUpdated.Validate(),
            (refundFailed) => refundFailed.Validate(),
            (refundSucceeded) => refundSucceeded.Validate(),
            (subscriptionActive) => subscriptionActive.Validate(),
            (subscriptionCancelled) => subscriptionCancelled.Validate(),
            (subscriptionExpired) => subscriptionExpired.Validate(),
            (subscriptionFailed) => subscriptionFailed.Validate(),
            (subscriptionOnHold) => subscriptionOnHold.Validate(),
            (subscriptionPastDue) => subscriptionPastDue.Validate(),
            (subscriptionPaused) => subscriptionPaused.Validate(),
            (subscriptionPaymentMethodInactive) => subscriptionPaymentMethodInactive.Validate(),
            (subscriptionPlanChanged) => subscriptionPlanChanged.Validate(),
            (subscriptionReactivated) => subscriptionReactivated.Validate(),
            (subscriptionRenewed) => subscriptionRenewed.Validate(),
            (subscriptionUnpaused) => subscriptionUnpaused.Validate(),
            (subscriptionUpcomingResume) => subscriptionUpcomingResume.Validate(),
            (subscriptionUpdatePaymentMethod) => subscriptionUpdatePaymentMethod.Validate(),
            (subscriptionUpdated) => subscriptionUpdated.Validate()
        );
    }

    public virtual bool Equals(UnsafeUnwrapWebhookEvent? other) =>
        other != null
        && this.VariantIndex() == other.VariantIndex()
        && JsonElement.DeepEquals(this.Json, other.Json);

    public override int GetHashCode()
    {
        return 0;
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(this.Json),
            ModelBase.ToStringSerializerOptions
        );

    int VariantIndex()
    {
        return this.Value switch
        {
            AbandonedCheckoutDetectedWebhookEvent _ => 0,
            AbandonedCheckoutRecoveredWebhookEvent _ => 1,
            CheckoutSessionBlockedWebhookEvent _ => 2,
            CheckoutSessionCreatedWebhookEvent _ => 3,
            CheckoutSessionExpiredWebhookEvent _ => 4,
            CheckoutSessionUpdatedWebhookEvent _ => 5,
            CreditAddedWebhookEvent _ => 6,
            CreditAutoTopUpFailedWebhookEvent _ => 7,
            CreditAutoTopUpSucceededWebhookEvent _ => 8,
            CreditBalanceLowWebhookEvent _ => 9,
            CreditDeductedWebhookEvent _ => 10,
            CreditExpiredWebhookEvent _ => 11,
            CreditManualAdjustmentWebhookEvent _ => 12,
            CreditOverageChargedWebhookEvent _ => 13,
            CreditOverageResetWebhookEvent _ => 14,
            CreditRolledOverWebhookEvent _ => 15,
            CreditRolloverForfeitedWebhookEvent _ => 16,
            CustomerCreatedWebhookEvent _ => 17,
            CustomerUpdatedWebhookEvent _ => 18,
            DiscountCreatedWebhookEvent _ => 19,
            DiscountDeletedWebhookEvent _ => 20,
            DiscountUpdatedWebhookEvent _ => 21,
            DisputeAcceptedWebhookEvent _ => 22,
            DisputeCancelledWebhookEvent _ => 23,
            DisputeChallengedWebhookEvent _ => 24,
            DisputeExpiredWebhookEvent _ => 25,
            DisputeLostWebhookEvent _ => 26,
            DisputeOpenedWebhookEvent _ => 27,
            DisputeWonWebhookEvent _ => 28,
            DunningRecoveredWebhookEvent _ => 29,
            DunningStartedWebhookEvent _ => 30,
            EntitlementGrantCreatedWebhookEvent _ => 31,
            EntitlementGrantDeliveredWebhookEvent _ => 32,
            EntitlementGrantFailedWebhookEvent _ => 33,
            EntitlementGrantRevokedWebhookEvent _ => 34,
            InvoiceFinalizedWebhookEvent _ => 35,
            InvoiceMarkedUncollectableWebhookEvent _ => 36,
            InvoicePaidWebhookEvent _ => 37,
            InvoicePastDueWebhookEvent _ => 38,
            InvoicePaymentFailedWebhookEvent _ => 39,
            InvoiceReopenedWebhookEvent _ => 40,
            InvoiceSentWebhookEvent _ => 41,
            InvoiceVoidedWebhookEvent _ => 42,
            LicenseKeyCreatedWebhookEvent _ => 43,
            PaymentCancelledWebhookEvent _ => 44,
            PaymentFailedWebhookEvent _ => 45,
            PaymentProcessingWebhookEvent _ => 46,
            PaymentSucceededWebhookEvent _ => 47,
            PayoutCreatedWebhookEvent _ => 48,
            PayoutFailedWebhookEvent _ => 49,
            PayoutInProgressWebhookEvent _ => 50,
            PayoutOnHoldWebhookEvent _ => 51,
            PayoutSuccessWebhookEvent _ => 52,
            ProductCreatedWebhookEvent _ => 53,
            ProductUpdatedWebhookEvent _ => 54,
            RefundFailedWebhookEvent _ => 55,
            RefundSucceededWebhookEvent _ => 56,
            SubscriptionActiveWebhookEvent _ => 57,
            SubscriptionCancelledWebhookEvent _ => 58,
            SubscriptionExpiredWebhookEvent _ => 59,
            SubscriptionFailedWebhookEvent _ => 60,
            SubscriptionOnHoldWebhookEvent _ => 61,
            SubscriptionPastDueWebhookEvent _ => 62,
            SubscriptionPausedWebhookEvent _ => 63,
            SubscriptionPaymentMethodInactiveWebhookEvent _ => 64,
            SubscriptionPlanChangedWebhookEvent _ => 65,
            SubscriptionReactivatedWebhookEvent _ => 66,
            SubscriptionRenewedWebhookEvent _ => 67,
            SubscriptionUnpausedWebhookEvent _ => 68,
            SubscriptionUpcomingResumeWebhookEvent _ => 69,
            SubscriptionUpdatePaymentMethodWebhookEvent _ => 70,
            SubscriptionUpdatedWebhookEvent _ => 71,
            _ => -1,
        };
    }
}

sealed class UnsafeUnwrapWebhookEventConverter : JsonConverter<UnsafeUnwrapWebhookEvent>
{
    public override UnsafeUnwrapWebhookEvent? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        string? type;
        try
        {
            type = element.GetProperty("type").GetString();
        }
        catch
        {
            type = null;
        }

        switch (type)
        {
            case "abandoned_checkout.detected":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<AbandonedCheckoutDetectedWebhookEvent>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "abandoned_checkout.recovered":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<AbandonedCheckoutRecoveredWebhookEvent>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "checkout_session.blocked":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<CheckoutSessionBlockedWebhookEvent>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "checkout_session.created":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<CheckoutSessionCreatedWebhookEvent>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "checkout_session.expired":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<CheckoutSessionExpiredWebhookEvent>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "checkout_session.updated":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<CheckoutSessionUpdatedWebhookEvent>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "credit.added":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<CreditAddedWebhookEvent>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "credit.auto_top_up.failed":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<CreditAutoTopUpFailedWebhookEvent>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "credit.auto_top_up.succeeded":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<CreditAutoTopUpSucceededWebhookEvent>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "credit.balance_low":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<CreditBalanceLowWebhookEvent>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "credit.deducted":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<CreditDeductedWebhookEvent>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "credit.expired":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<CreditExpiredWebhookEvent>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "credit.manual_adjustment":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<CreditManualAdjustmentWebhookEvent>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "credit.overage_charged":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<CreditOverageChargedWebhookEvent>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "credit.overage_reset":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<CreditOverageResetWebhookEvent>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "credit.rolled_over":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<CreditRolledOverWebhookEvent>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "credit.rollover_forfeited":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<CreditRolloverForfeitedWebhookEvent>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "customer.created":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<CustomerCreatedWebhookEvent>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "customer.updated":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<CustomerUpdatedWebhookEvent>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "discount.created":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<DiscountCreatedWebhookEvent>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "discount.deleted":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<DiscountDeletedWebhookEvent>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "discount.updated":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<DiscountUpdatedWebhookEvent>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "dispute.accepted":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<DisputeAcceptedWebhookEvent>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "dispute.cancelled":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<DisputeCancelledWebhookEvent>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "dispute.challenged":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<DisputeChallengedWebhookEvent>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "dispute.expired":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<DisputeExpiredWebhookEvent>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "dispute.lost":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<DisputeLostWebhookEvent>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "dispute.opened":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<DisputeOpenedWebhookEvent>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "dispute.won":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<DisputeWonWebhookEvent>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "dunning.recovered":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<DunningRecoveredWebhookEvent>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "dunning.started":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<DunningStartedWebhookEvent>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "entitlement_grant.created":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<EntitlementGrantCreatedWebhookEvent>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "entitlement_grant.delivered":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<EntitlementGrantDeliveredWebhookEvent>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "entitlement_grant.failed":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<EntitlementGrantFailedWebhookEvent>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "entitlement_grant.revoked":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<EntitlementGrantRevokedWebhookEvent>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "invoice.finalized":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<InvoiceFinalizedWebhookEvent>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "invoice.marked_uncollectable":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<InvoiceMarkedUncollectableWebhookEvent>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "invoice.paid":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<InvoicePaidWebhookEvent>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "invoice.past_due":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<InvoicePastDueWebhookEvent>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "invoice.payment_failed":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<InvoicePaymentFailedWebhookEvent>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "invoice.reopened":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<InvoiceReopenedWebhookEvent>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "invoice.sent":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<InvoiceSentWebhookEvent>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "invoice.voided":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<InvoiceVoidedWebhookEvent>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "license_key.created":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<LicenseKeyCreatedWebhookEvent>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "payment.cancelled":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<PaymentCancelledWebhookEvent>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "payment.failed":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<PaymentFailedWebhookEvent>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "payment.processing":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<PaymentProcessingWebhookEvent>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "payment.succeeded":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<PaymentSucceededWebhookEvent>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "payout.created":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<PayoutCreatedWebhookEvent>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "payout.failed":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<PayoutFailedWebhookEvent>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "payout.in_progress":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<PayoutInProgressWebhookEvent>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "payout.on_hold":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<PayoutOnHoldWebhookEvent>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "payout.success":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<PayoutSuccessWebhookEvent>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "product.created":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<ProductCreatedWebhookEvent>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "product.updated":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<ProductUpdatedWebhookEvent>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "refund.failed":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<RefundFailedWebhookEvent>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "refund.succeeded":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<RefundSucceededWebhookEvent>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "subscription.active":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<SubscriptionActiveWebhookEvent>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "subscription.cancelled":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<SubscriptionCancelledWebhookEvent>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "subscription.expired":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<SubscriptionExpiredWebhookEvent>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "subscription.failed":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<SubscriptionFailedWebhookEvent>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "subscription.on_hold":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<SubscriptionOnHoldWebhookEvent>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "subscription.past_due":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<SubscriptionPastDueWebhookEvent>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "subscription.paused":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<SubscriptionPausedWebhookEvent>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "subscription.payment_method_inactive":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<SubscriptionPaymentMethodInactiveWebhookEvent>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "subscription.plan_changed":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<SubscriptionPlanChangedWebhookEvent>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "subscription.reactivated":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<SubscriptionReactivatedWebhookEvent>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "subscription.renewed":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<SubscriptionRenewedWebhookEvent>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "subscription.unpaused":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<SubscriptionUnpausedWebhookEvent>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "subscription.upcoming_resume":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<SubscriptionUpcomingResumeWebhookEvent>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "subscription.update_payment_method":
            {
                try
                {
                    var deserialized =
                        JsonSerializer.Deserialize<SubscriptionUpdatePaymentMethodWebhookEvent>(
                            element,
                            options
                        );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "subscription.updated":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<SubscriptionUpdatedWebhookEvent>(
                        element,
                        options
                    );
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            default:
            {
                return new UnsafeUnwrapWebhookEvent(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        UnsafeUnwrapWebhookEvent value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value.Json, options);
    }
}
