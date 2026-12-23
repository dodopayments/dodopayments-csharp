using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;
using DodoPayments.Client.Models.WebhookEvents;

namespace DodoPayments.Client.Tests.Models.WebhookEvents;

public class WebhookEventTypeTest : TestBase
{
    [Theory]
    [InlineData(WebhookEventType.PaymentSucceeded)]
    [InlineData(WebhookEventType.PaymentFailed)]
    [InlineData(WebhookEventType.PaymentProcessing)]
    [InlineData(WebhookEventType.PaymentCancelled)]
    [InlineData(WebhookEventType.RefundSucceeded)]
    [InlineData(WebhookEventType.RefundFailed)]
    [InlineData(WebhookEventType.DisputeOpened)]
    [InlineData(WebhookEventType.DisputeExpired)]
    [InlineData(WebhookEventType.DisputeAccepted)]
    [InlineData(WebhookEventType.DisputeCancelled)]
    [InlineData(WebhookEventType.DisputeChallenged)]
    [InlineData(WebhookEventType.DisputeWon)]
    [InlineData(WebhookEventType.DisputeLost)]
    [InlineData(WebhookEventType.SubscriptionActive)]
    [InlineData(WebhookEventType.SubscriptionRenewed)]
    [InlineData(WebhookEventType.SubscriptionOnHold)]
    [InlineData(WebhookEventType.SubscriptionPastDue)]
    [InlineData(WebhookEventType.SubscriptionPaused)]
    [InlineData(WebhookEventType.SubscriptionUnpaused)]
    [InlineData(WebhookEventType.SubscriptionCancelled)]
    [InlineData(WebhookEventType.SubscriptionFailed)]
    [InlineData(WebhookEventType.SubscriptionExpired)]
    [InlineData(WebhookEventType.SubscriptionPlanChanged)]
    [InlineData(WebhookEventType.SubscriptionUpdated)]
    [InlineData(WebhookEventType.SubscriptionUpdatePaymentMethod)]
    [InlineData(WebhookEventType.SubscriptionPaymentMethodInactive)]
    [InlineData(WebhookEventType.SubscriptionUpcomingResume)]
    [InlineData(WebhookEventType.InvoiceFinalized)]
    [InlineData(WebhookEventType.InvoiceSent)]
    [InlineData(WebhookEventType.InvoicePaid)]
    [InlineData(WebhookEventType.InvoicePaymentFailed)]
    [InlineData(WebhookEventType.InvoicePastDue)]
    [InlineData(WebhookEventType.InvoiceReopened)]
    [InlineData(WebhookEventType.InvoiceVoided)]
    [InlineData(WebhookEventType.InvoiceMarkedUncollectable)]
    [InlineData(WebhookEventType.LicenseKeyCreated)]
    [InlineData(WebhookEventType.PayoutCreated)]
    [InlineData(WebhookEventType.PayoutOnHold)]
    [InlineData(WebhookEventType.PayoutInProgress)]
    [InlineData(WebhookEventType.PayoutFailed)]
    [InlineData(WebhookEventType.PayoutSuccess)]
    [InlineData(WebhookEventType.CreditAdded)]
    [InlineData(WebhookEventType.CreditDeducted)]
    [InlineData(WebhookEventType.CreditExpired)]
    [InlineData(WebhookEventType.CreditRolledOver)]
    [InlineData(WebhookEventType.CreditRolloverForfeited)]
    [InlineData(WebhookEventType.CreditOverageCharged)]
    [InlineData(WebhookEventType.CreditOverageReset)]
    [InlineData(WebhookEventType.CreditManualAdjustment)]
    [InlineData(WebhookEventType.CreditBalanceLow)]
    [InlineData(WebhookEventType.CreditAutoTopUpSucceeded)]
    [InlineData(WebhookEventType.CreditAutoTopUpFailed)]
    [InlineData(WebhookEventType.AbandonedCheckoutDetected)]
    [InlineData(WebhookEventType.AbandonedCheckoutRecovered)]
    [InlineData(WebhookEventType.CheckoutSessionBlocked)]
    [InlineData(WebhookEventType.CheckoutSessionCreated)]
    [InlineData(WebhookEventType.CheckoutSessionUpdated)]
    [InlineData(WebhookEventType.CheckoutSessionExpired)]
    [InlineData(WebhookEventType.CustomerCreated)]
    [InlineData(WebhookEventType.CustomerUpdated)]
    [InlineData(WebhookEventType.ProductCreated)]
    [InlineData(WebhookEventType.ProductUpdated)]
    [InlineData(WebhookEventType.DiscountCreated)]
    [InlineData(WebhookEventType.DiscountUpdated)]
    [InlineData(WebhookEventType.DiscountDeleted)]
    [InlineData(WebhookEventType.SubscriptionReactivated)]
    [InlineData(WebhookEventType.DunningStarted)]
    [InlineData(WebhookEventType.DunningRecovered)]
    [InlineData(WebhookEventType.EntitlementGrantCreated)]
    [InlineData(WebhookEventType.EntitlementGrantDelivered)]
    [InlineData(WebhookEventType.EntitlementGrantFailed)]
    [InlineData(WebhookEventType.EntitlementGrantRevoked)]
    public void Validation_Works(WebhookEventType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, WebhookEventType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, WebhookEventType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<DodoPaymentsInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(WebhookEventType.PaymentSucceeded)]
    [InlineData(WebhookEventType.PaymentFailed)]
    [InlineData(WebhookEventType.PaymentProcessing)]
    [InlineData(WebhookEventType.PaymentCancelled)]
    [InlineData(WebhookEventType.RefundSucceeded)]
    [InlineData(WebhookEventType.RefundFailed)]
    [InlineData(WebhookEventType.DisputeOpened)]
    [InlineData(WebhookEventType.DisputeExpired)]
    [InlineData(WebhookEventType.DisputeAccepted)]
    [InlineData(WebhookEventType.DisputeCancelled)]
    [InlineData(WebhookEventType.DisputeChallenged)]
    [InlineData(WebhookEventType.DisputeWon)]
    [InlineData(WebhookEventType.DisputeLost)]
    [InlineData(WebhookEventType.SubscriptionActive)]
    [InlineData(WebhookEventType.SubscriptionRenewed)]
    [InlineData(WebhookEventType.SubscriptionOnHold)]
    [InlineData(WebhookEventType.SubscriptionPastDue)]
    [InlineData(WebhookEventType.SubscriptionPaused)]
    [InlineData(WebhookEventType.SubscriptionUnpaused)]
    [InlineData(WebhookEventType.SubscriptionCancelled)]
    [InlineData(WebhookEventType.SubscriptionFailed)]
    [InlineData(WebhookEventType.SubscriptionExpired)]
    [InlineData(WebhookEventType.SubscriptionPlanChanged)]
    [InlineData(WebhookEventType.SubscriptionUpdated)]
    [InlineData(WebhookEventType.SubscriptionUpdatePaymentMethod)]
    [InlineData(WebhookEventType.SubscriptionPaymentMethodInactive)]
    [InlineData(WebhookEventType.SubscriptionUpcomingResume)]
    [InlineData(WebhookEventType.InvoiceFinalized)]
    [InlineData(WebhookEventType.InvoiceSent)]
    [InlineData(WebhookEventType.InvoicePaid)]
    [InlineData(WebhookEventType.InvoicePaymentFailed)]
    [InlineData(WebhookEventType.InvoicePastDue)]
    [InlineData(WebhookEventType.InvoiceReopened)]
    [InlineData(WebhookEventType.InvoiceVoided)]
    [InlineData(WebhookEventType.InvoiceMarkedUncollectable)]
    [InlineData(WebhookEventType.LicenseKeyCreated)]
    [InlineData(WebhookEventType.PayoutCreated)]
    [InlineData(WebhookEventType.PayoutOnHold)]
    [InlineData(WebhookEventType.PayoutInProgress)]
    [InlineData(WebhookEventType.PayoutFailed)]
    [InlineData(WebhookEventType.PayoutSuccess)]
    [InlineData(WebhookEventType.CreditAdded)]
    [InlineData(WebhookEventType.CreditDeducted)]
    [InlineData(WebhookEventType.CreditExpired)]
    [InlineData(WebhookEventType.CreditRolledOver)]
    [InlineData(WebhookEventType.CreditRolloverForfeited)]
    [InlineData(WebhookEventType.CreditOverageCharged)]
    [InlineData(WebhookEventType.CreditOverageReset)]
    [InlineData(WebhookEventType.CreditManualAdjustment)]
    [InlineData(WebhookEventType.CreditBalanceLow)]
    [InlineData(WebhookEventType.CreditAutoTopUpSucceeded)]
    [InlineData(WebhookEventType.CreditAutoTopUpFailed)]
    [InlineData(WebhookEventType.AbandonedCheckoutDetected)]
    [InlineData(WebhookEventType.AbandonedCheckoutRecovered)]
    [InlineData(WebhookEventType.CheckoutSessionBlocked)]
    [InlineData(WebhookEventType.CheckoutSessionCreated)]
    [InlineData(WebhookEventType.CheckoutSessionUpdated)]
    [InlineData(WebhookEventType.CheckoutSessionExpired)]
    [InlineData(WebhookEventType.CustomerCreated)]
    [InlineData(WebhookEventType.CustomerUpdated)]
    [InlineData(WebhookEventType.ProductCreated)]
    [InlineData(WebhookEventType.ProductUpdated)]
    [InlineData(WebhookEventType.DiscountCreated)]
    [InlineData(WebhookEventType.DiscountUpdated)]
    [InlineData(WebhookEventType.DiscountDeleted)]
    [InlineData(WebhookEventType.SubscriptionReactivated)]
    [InlineData(WebhookEventType.DunningStarted)]
    [InlineData(WebhookEventType.DunningRecovered)]
    [InlineData(WebhookEventType.EntitlementGrantCreated)]
    [InlineData(WebhookEventType.EntitlementGrantDelivered)]
    [InlineData(WebhookEventType.EntitlementGrantFailed)]
    [InlineData(WebhookEventType.EntitlementGrantRevoked)]
    public void SerializationRoundtrip_Works(WebhookEventType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, WebhookEventType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, WebhookEventType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, WebhookEventType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, WebhookEventType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
