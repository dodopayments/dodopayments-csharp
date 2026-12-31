using System;
using System.Collections.Generic;
using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.Addons;
using DodoPayments.Client.Models.CreditEntitlements;
using DodoPayments.Client.Models.CreditEntitlements.Balances;
using DodoPayments.Client.Models.Discounts;
using DodoPayments.Client.Models.Entitlements;
using DodoPayments.Client.Models.Entitlements.Grants;
using DodoPayments.Client.Models.Invoices;
using DodoPayments.Client.Models.LicenseKeys;
using DodoPayments.Client.Models.Misc;
using DodoPayments.Client.Models.Products;
using DodoPayments.Client.Models.Products.LocalizedPrices;
using DodoPayments.Client.Models.Webhooks;
using Disputes = DodoPayments.Client.Models.Disputes;
using Payments = DodoPayments.Client.Models.Payments;
using Refunds = DodoPayments.Client.Models.Refunds;
using Subscriptions = DodoPayments.Client.Models.Subscriptions;

namespace DodoPayments.Client.Tests.Models.Webhooks;

public class UnwrapWebhookEventTest : TestBase
{
    [Fact]
    public void AbandonedCheckoutDetectedValidationWorks()
    {
        UnwrapWebhookEvent value = new AbandonedCheckoutDetectedWebhookEvent()
        {
            BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                STAINLESS_FIXME_AbandonedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_AbandonmentReason =
                    STAINLESS_FIXME_AbandonmentReason.STAINLESS_FIXME_PaymentFailed,
                STAINLESS_FIXME_BrandID = "brand_id",
                STAINLESS_FIXME_CustomerID = "customer_id",
                STAINLESS_FIXME_PaymentID = "payment_id",
                STAINLESS_FIXME_Status = STAINLESS_FIXME_Status.STAINLESS_FIXME_Abandoned,
                STAINLESS_FIXME_RecoveredPaymentID = "recovered_payment_id",
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void AbandonedCheckoutRecoveredValidationWorks()
    {
        UnwrapWebhookEvent value = new AbandonedCheckoutRecoveredWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                STAINLESS_FIXME_AbandonedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_AbandonmentReason =
                    STAINLESS_FIXME_AbandonmentReason.STAINLESS_FIXME_PaymentFailed,
                STAINLESS_FIXME_BrandID = "brand_id",
                STAINLESS_FIXME_CustomerID = "customer_id",
                STAINLESS_FIXME_PaymentID = "payment_id",
                STAINLESS_FIXME_Status = STAINLESS_FIXME_Status.STAINLESS_FIXME_Abandoned,
                STAINLESS_FIXME_RecoveredPaymentID = "recovered_payment_id",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void CheckoutSessionBlockedValidationWorks()
    {
        UnwrapWebhookEvent value = new CheckoutSessionBlockedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                STAINLESS_FIXME_CheckoutSessionID = "checkout_session_id",
                STAINLESS_FIXME_Message = "message",
                STAINLESS_FIXME_Domain = "domain",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void CheckoutSessionCreatedValidationWorks()
    {
        UnwrapWebhookEvent value = new CheckoutSessionCreatedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                STAINLESS_FIXME_BillingAddress = new()
                {
                    STAINLESS_FIXME_City = "city",
                    STAINLESS_FIXME_Country = CountryCode.Af,
                    STAINLESS_FIXME_State = "state",
                    STAINLESS_FIXME_Street = "street",
                    STAINLESS_FIXME_Zipcode = "zipcode",
                },
                STAINLESS_FIXME_CheckoutSessionID = "checkout_session_id",
                STAINLESS_FIXME_CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_DiscountCodes = ["string"],
                STAINLESS_FIXME_ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_Origin = STAINLESS_FIXME_Origin.STAINLESS_FIXME_Merchant,
                STAINLESS_FIXME_ProductCart =
                [
                    new()
                    {
                        STAINLESS_FIXME_ProductID = "product_id",
                        STAINLESS_FIXME_Quantity = 0,
                        STAINLESS_FIXME_Amount = 0,
                    },
                ],
                STAINLESS_FIXME_SessionType = STAINLESS_FIXME_SessionType.STAINLESS_FIXME_OneTime,
                STAINLESS_FIXME_Status = STAINLESS_FIXME_Status.STAINLESS_FIXME_Open,
                STAINLESS_FIXME_UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_BillingCurrency = Currency.Aed,
                STAINLESS_FIXME_CustomerEmail = "customer_email",
                STAINLESS_FIXME_CustomerID = "customer_id",
                STAINLESS_FIXME_CustomerName = "customer_name",
                STAINLESS_FIXME_Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
                STAINLESS_FIXME_PaymentID = "payment_id",
                STAINLESS_FIXME_PaymentStatus = Payments::IntentStatus.Succeeded,
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void CheckoutSessionExpiredValidationWorks()
    {
        UnwrapWebhookEvent value = new CheckoutSessionExpiredWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                STAINLESS_FIXME_BillingAddress = new()
                {
                    STAINLESS_FIXME_City = "city",
                    STAINLESS_FIXME_Country = CountryCode.Af,
                    STAINLESS_FIXME_State = "state",
                    STAINLESS_FIXME_Street = "street",
                    STAINLESS_FIXME_Zipcode = "zipcode",
                },
                STAINLESS_FIXME_CheckoutSessionID = "checkout_session_id",
                STAINLESS_FIXME_CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_DiscountCodes = ["string"],
                STAINLESS_FIXME_ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_Origin = STAINLESS_FIXME_Origin.STAINLESS_FIXME_Merchant,
                STAINLESS_FIXME_ProductCart =
                [
                    new()
                    {
                        STAINLESS_FIXME_ProductID = "product_id",
                        STAINLESS_FIXME_Quantity = 0,
                        STAINLESS_FIXME_Amount = 0,
                    },
                ],
                STAINLESS_FIXME_SessionType = STAINLESS_FIXME_SessionType.STAINLESS_FIXME_OneTime,
                STAINLESS_FIXME_Status = STAINLESS_FIXME_Status.STAINLESS_FIXME_Open,
                STAINLESS_FIXME_UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_BillingCurrency = Currency.Aed,
                STAINLESS_FIXME_CustomerEmail = "customer_email",
                STAINLESS_FIXME_CustomerID = "customer_id",
                STAINLESS_FIXME_CustomerName = "customer_name",
                STAINLESS_FIXME_Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
                STAINLESS_FIXME_PaymentID = "payment_id",
                STAINLESS_FIXME_PaymentStatus = Payments::IntentStatus.Succeeded,
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void CheckoutSessionUpdatedValidationWorks()
    {
        UnwrapWebhookEvent value = new CheckoutSessionUpdatedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                STAINLESS_FIXME_BillingAddress = new()
                {
                    STAINLESS_FIXME_City = "city",
                    STAINLESS_FIXME_Country = CountryCode.Af,
                    STAINLESS_FIXME_State = "state",
                    STAINLESS_FIXME_Street = "street",
                    STAINLESS_FIXME_Zipcode = "zipcode",
                },
                STAINLESS_FIXME_CheckoutSessionID = "checkout_session_id",
                STAINLESS_FIXME_CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_DiscountCodes = ["string"],
                STAINLESS_FIXME_ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_Origin = STAINLESS_FIXME_Origin.STAINLESS_FIXME_Merchant,
                STAINLESS_FIXME_ProductCart =
                [
                    new()
                    {
                        STAINLESS_FIXME_ProductID = "product_id",
                        STAINLESS_FIXME_Quantity = 0,
                        STAINLESS_FIXME_Amount = 0,
                    },
                ],
                STAINLESS_FIXME_SessionType = STAINLESS_FIXME_SessionType.STAINLESS_FIXME_OneTime,
                STAINLESS_FIXME_Status = STAINLESS_FIXME_Status.STAINLESS_FIXME_Open,
                STAINLESS_FIXME_UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_BillingCurrency = Currency.Aed,
                STAINLESS_FIXME_CustomerEmail = "customer_email",
                STAINLESS_FIXME_CustomerID = "customer_id",
                STAINLESS_FIXME_CustomerName = "customer_name",
                STAINLESS_FIXME_Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
                STAINLESS_FIXME_PaymentID = "payment_id",
                STAINLESS_FIXME_PaymentStatus = Payments::IntentStatus.Succeeded,
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void CreditAddedValidationWorks()
    {
        UnwrapWebhookEvent value = new CreditAddedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                ID = "id",
                Amount = "amount",
                BalanceAfter = "balance_after",
                BalanceBefore = "balance_before",
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditEntitlementID = "credit_entitlement_id",
                CustomerID = "customer_id",
                IsCredit = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                OverageAfter = "overage_after",
                OverageBefore = "overage_before",
                TransactionType = TransactionType.CreditAdded,
                Description = "description",
                GrantID = "grant_id",
                ReferenceID = "reference_id",
                ReferenceType = "reference_type",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void CreditAutoTopUpFailedValidationWorks()
    {
        UnwrapWebhookEvent value = new CreditAutoTopUpFailedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                STAINLESS_FIXME_BrandID = "brand_id",
                STAINLESS_FIXME_CreditEntitlementID = "credit_entitlement_id",
                STAINLESS_FIXME_CreditEntitlementName = "credit_entitlement_name",
                STAINLESS_FIXME_CustomerID = "customer_id",
                STAINLESS_FIXME_SubscriptionID = "subscription_id",
                STAINLESS_FIXME_Amount = 0,
                STAINLESS_FIXME_Credits = "credits",
                STAINLESS_FIXME_Currency = Currency.Aed,
                STAINLESS_FIXME_FailureReason = "failure_reason",
                STAINLESS_FIXME_InvoiceID = "invoice_id",
                STAINLESS_FIXME_PaymentID = "payment_id",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void CreditAutoTopUpSucceededValidationWorks()
    {
        UnwrapWebhookEvent value = new CreditAutoTopUpSucceededWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                STAINLESS_FIXME_BrandID = "brand_id",
                STAINLESS_FIXME_CreditEntitlementID = "credit_entitlement_id",
                STAINLESS_FIXME_CreditEntitlementName = "credit_entitlement_name",
                STAINLESS_FIXME_CustomerID = "customer_id",
                STAINLESS_FIXME_SubscriptionID = "subscription_id",
                STAINLESS_FIXME_Amount = 0,
                STAINLESS_FIXME_Credits = "credits",
                STAINLESS_FIXME_Currency = Currency.Aed,
                STAINLESS_FIXME_FailureReason = "failure_reason",
                STAINLESS_FIXME_InvoiceID = "invoice_id",
                STAINLESS_FIXME_PaymentID = "payment_id",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void CreditBalanceLowValidationWorks()
    {
        UnwrapWebhookEvent value = new CreditBalanceLowWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                STAINLESS_FIXME_AvailableBalance = "available_balance",
                STAINLESS_FIXME_BrandID = "brand_id",
                STAINLESS_FIXME_CreditEntitlementID = "credit_entitlement_id",
                STAINLESS_FIXME_CreditEntitlementName = "credit_entitlement_name",
                STAINLESS_FIXME_CustomerID = "customer_id",
                STAINLESS_FIXME_SubscriptionCreditsAmount = "subscription_credits_amount",
                STAINLESS_FIXME_SubscriptionID = "subscription_id",
                STAINLESS_FIXME_ThresholdAmount = "threshold_amount",
                STAINLESS_FIXME_ThresholdPercent = 0,
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void CreditDeductedValidationWorks()
    {
        UnwrapWebhookEvent value = new CreditDeductedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                ID = "id",
                Amount = "amount",
                BalanceAfter = "balance_after",
                BalanceBefore = "balance_before",
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditEntitlementID = "credit_entitlement_id",
                CustomerID = "customer_id",
                IsCredit = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                OverageAfter = "overage_after",
                OverageBefore = "overage_before",
                TransactionType = TransactionType.CreditAdded,
                Description = "description",
                GrantID = "grant_id",
                ReferenceID = "reference_id",
                ReferenceType = "reference_type",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void CreditExpiredValidationWorks()
    {
        UnwrapWebhookEvent value = new CreditExpiredWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                ID = "id",
                Amount = "amount",
                BalanceAfter = "balance_after",
                BalanceBefore = "balance_before",
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditEntitlementID = "credit_entitlement_id",
                CustomerID = "customer_id",
                IsCredit = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                OverageAfter = "overage_after",
                OverageBefore = "overage_before",
                TransactionType = TransactionType.CreditAdded,
                Description = "description",
                GrantID = "grant_id",
                ReferenceID = "reference_id",
                ReferenceType = "reference_type",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void CreditManualAdjustmentValidationWorks()
    {
        UnwrapWebhookEvent value = new CreditManualAdjustmentWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                ID = "id",
                Amount = "amount",
                BalanceAfter = "balance_after",
                BalanceBefore = "balance_before",
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditEntitlementID = "credit_entitlement_id",
                CustomerID = "customer_id",
                IsCredit = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                OverageAfter = "overage_after",
                OverageBefore = "overage_before",
                TransactionType = TransactionType.CreditAdded,
                Description = "description",
                GrantID = "grant_id",
                ReferenceID = "reference_id",
                ReferenceType = "reference_type",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void CreditOverageChargedValidationWorks()
    {
        UnwrapWebhookEvent value = new CreditOverageChargedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                ID = "id",
                Amount = "amount",
                BalanceAfter = "balance_after",
                BalanceBefore = "balance_before",
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditEntitlementID = "credit_entitlement_id",
                CustomerID = "customer_id",
                IsCredit = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                OverageAfter = "overage_after",
                OverageBefore = "overage_before",
                TransactionType = TransactionType.CreditAdded,
                Description = "description",
                GrantID = "grant_id",
                ReferenceID = "reference_id",
                ReferenceType = "reference_type",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void CreditOverageResetValidationWorks()
    {
        UnwrapWebhookEvent value = new CreditOverageResetWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                ID = "id",
                Amount = "amount",
                BalanceAfter = "balance_after",
                BalanceBefore = "balance_before",
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditEntitlementID = "credit_entitlement_id",
                CustomerID = "customer_id",
                IsCredit = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                OverageAfter = "overage_after",
                OverageBefore = "overage_before",
                TransactionType = TransactionType.CreditAdded,
                Description = "description",
                GrantID = "grant_id",
                ReferenceID = "reference_id",
                ReferenceType = "reference_type",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void CreditRolledOverValidationWorks()
    {
        UnwrapWebhookEvent value = new CreditRolledOverWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                ID = "id",
                Amount = "amount",
                BalanceAfter = "balance_after",
                BalanceBefore = "balance_before",
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditEntitlementID = "credit_entitlement_id",
                CustomerID = "customer_id",
                IsCredit = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                OverageAfter = "overage_after",
                OverageBefore = "overage_before",
                TransactionType = TransactionType.CreditAdded,
                Description = "description",
                GrantID = "grant_id",
                ReferenceID = "reference_id",
                ReferenceType = "reference_type",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void CreditRolloverForfeitedValidationWorks()
    {
        UnwrapWebhookEvent value = new CreditRolloverForfeitedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                ID = "id",
                Amount = "amount",
                BalanceAfter = "balance_after",
                BalanceBefore = "balance_before",
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditEntitlementID = "credit_entitlement_id",
                CustomerID = "customer_id",
                IsCredit = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                OverageAfter = "overage_after",
                OverageBefore = "overage_before",
                TransactionType = TransactionType.CreditAdded,
                Description = "description",
                GrantID = "grant_id",
                ReferenceID = "reference_id",
                ReferenceType = "reference_type",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void CustomerCreatedValidationWorks()
    {
        UnwrapWebhookEvent value = new CustomerCreatedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                BlockedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                BlocklistEntryID = "blocklist_entry_id",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
                PreferredLocale = Locale.Ar,
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void CustomerUpdatedValidationWorks()
    {
        UnwrapWebhookEvent value = new CustomerUpdatedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                BlockedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                BlocklistEntryID = "blocklist_entry_id",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
                PreferredLocale = Locale.Ar,
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void DiscountCreatedValidationWorks()
    {
        UnwrapWebhookEvent value = new DiscountCreatedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                Amount = 0,
                BusinessID = "business_id",
                Code = "code",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerEligibility = DiscountCustomerEligibility.Any,
                DiscountID = "discount_id",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PreserveOnPlanChange = true,
                RestrictedTo = ["string"],
                TimesUsed = 0,
                Type = DiscountType.Flat,
                CurrencyOptions =
                [
                    new()
                    {
                        Currency = Currency.Aed,
                        IsDefault = true,
                        MinimumSubtotal = 0,
                        MaxAmountPossible = 0,
                    },
                ],
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Name = "name",
                PerCustomerUsageLimit = 0,
                StartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SubscriptionCycles = 0,
                TimesReserved = 0,
                UsageLimit = 0,
                STAINLESS_FIXME_DeletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void DiscountDeletedValidationWorks()
    {
        UnwrapWebhookEvent value = new DiscountDeletedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                Amount = 0,
                BusinessID = "business_id",
                Code = "code",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerEligibility = DiscountCustomerEligibility.Any,
                DiscountID = "discount_id",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PreserveOnPlanChange = true,
                RestrictedTo = ["string"],
                TimesUsed = 0,
                Type = DiscountType.Flat,
                CurrencyOptions =
                [
                    new()
                    {
                        Currency = Currency.Aed,
                        IsDefault = true,
                        MinimumSubtotal = 0,
                        MaxAmountPossible = 0,
                    },
                ],
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Name = "name",
                PerCustomerUsageLimit = 0,
                StartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SubscriptionCycles = 0,
                TimesReserved = 0,
                UsageLimit = 0,
                STAINLESS_FIXME_DeletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void DiscountUpdatedValidationWorks()
    {
        UnwrapWebhookEvent value = new DiscountUpdatedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                Amount = 0,
                BusinessID = "business_id",
                Code = "code",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerEligibility = DiscountCustomerEligibility.Any,
                DiscountID = "discount_id",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PreserveOnPlanChange = true,
                RestrictedTo = ["string"],
                TimesUsed = 0,
                Type = DiscountType.Flat,
                CurrencyOptions =
                [
                    new()
                    {
                        Currency = Currency.Aed,
                        IsDefault = true,
                        MinimumSubtotal = 0,
                        MaxAmountPossible = 0,
                    },
                ],
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Name = "name",
                PerCustomerUsageLimit = 0,
                StartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SubscriptionCycles = 0,
                TimesReserved = 0,
                UsageLimit = 0,
                STAINLESS_FIXME_DeletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void DisputeAcceptedValidationWorks()
    {
        UnwrapWebhookEvent value = new DisputeAcceptedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                Amount = "amount",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Currency = "currency",
                DisputeID = "dispute_id",
                DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
                DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
                PaymentID = "payment_id",
                RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Fee = new() { Amount = 0, Currency = Currency.Aed },
                IsResolvedByRdr = true,
                Remarks = "remarks",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void DisputeCancelledValidationWorks()
    {
        UnwrapWebhookEvent value = new DisputeCancelledWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                Amount = "amount",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Currency = "currency",
                DisputeID = "dispute_id",
                DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
                DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
                PaymentID = "payment_id",
                RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Fee = new() { Amount = 0, Currency = Currency.Aed },
                IsResolvedByRdr = true,
                Remarks = "remarks",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void DisputeChallengedValidationWorks()
    {
        UnwrapWebhookEvent value = new DisputeChallengedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                Amount = "amount",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Currency = "currency",
                DisputeID = "dispute_id",
                DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
                DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
                PaymentID = "payment_id",
                RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Fee = new() { Amount = 0, Currency = Currency.Aed },
                IsResolvedByRdr = true,
                Remarks = "remarks",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void DisputeExpiredValidationWorks()
    {
        UnwrapWebhookEvent value = new DisputeExpiredWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                Amount = "amount",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Currency = "currency",
                DisputeID = "dispute_id",
                DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
                DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
                PaymentID = "payment_id",
                RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Fee = new() { Amount = 0, Currency = Currency.Aed },
                IsResolvedByRdr = true,
                Remarks = "remarks",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void DisputeLostValidationWorks()
    {
        UnwrapWebhookEvent value = new DisputeLostWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                Amount = "amount",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Currency = "currency",
                DisputeID = "dispute_id",
                DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
                DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
                PaymentID = "payment_id",
                RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Fee = new() { Amount = 0, Currency = Currency.Aed },
                IsResolvedByRdr = true,
                Remarks = "remarks",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void DisputeOpenedValidationWorks()
    {
        UnwrapWebhookEvent value = new DisputeOpenedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                Amount = "amount",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Currency = "currency",
                DisputeID = "dispute_id",
                DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
                DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
                PaymentID = "payment_id",
                RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Fee = new() { Amount = 0, Currency = Currency.Aed },
                IsResolvedByRdr = true,
                Remarks = "remarks",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void DisputeWonValidationWorks()
    {
        UnwrapWebhookEvent value = new DisputeWonWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                Amount = "amount",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Currency = "currency",
                DisputeID = "dispute_id",
                DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
                DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
                PaymentID = "payment_id",
                RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Fee = new() { Amount = 0, Currency = Currency.Aed },
                IsResolvedByRdr = true,
                Remarks = "remarks",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void DunningRecoveredValidationWorks()
    {
        UnwrapWebhookEvent value = new DunningRecoveredWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                STAINLESS_FIXME_BrandID = "brand_id",
                STAINLESS_FIXME_CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_CustomerID = "customer_id",
                STAINLESS_FIXME_Status = STAINLESS_FIXME_Status.STAINLESS_FIXME_Recovering,
                STAINLESS_FIXME_SubscriptionID = "subscription_id",
                STAINLESS_FIXME_TriggerState = STAINLESS_FIXME_TriggerState.STAINLESS_FIXME_OnHold,
                STAINLESS_FIXME_PaymentID = "payment_id",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void DunningStartedValidationWorks()
    {
        UnwrapWebhookEvent value = new DunningStartedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                STAINLESS_FIXME_BrandID = "brand_id",
                STAINLESS_FIXME_CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_CustomerID = "customer_id",
                STAINLESS_FIXME_Status = STAINLESS_FIXME_Status.STAINLESS_FIXME_Recovering,
                STAINLESS_FIXME_SubscriptionID = "subscription_id",
                STAINLESS_FIXME_TriggerState = STAINLESS_FIXME_TriggerState.STAINLESS_FIXME_OnHold,
                STAINLESS_FIXME_PaymentID = "payment_id",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void EntitlementGrantCreatedValidationWorks()
    {
        UnwrapWebhookEvent value = new EntitlementGrantCreatedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                ID = "id",
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerID = "customer_id",
                EntitlementID = "entitlement_id",
                IntegrationType = EntitlementIntegrationType.Discord,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                Status = EntitlementGrantStatus.Pending,
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DeliveredAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DigitalProductDelivery = new()
                {
                    Files =
                    [
                        new()
                        {
                            DownloadUrl = "download_url",
                            ExpiresIn = 0,
                            FileID = "file_id",
                            Filename = "filename",
                            ContentType = "content_type",
                            FileSize = 0,
                        },
                    ],
                    ExternalUrl = "external_url",
                    Instructions = "instructions",
                },
                ErrorCode = "error_code",
                ErrorMessage = "error_message",
                Feature = new() { FeatureID = "feature_id", FeatureType = FeatureType.Boolean },
                LicenseKey = new()
                {
                    ID = "id",
                    ActivationsUsed = 0,
                    Key = "key",
                    Status = LicenseKeyStatus.Active,
                    ActivationsLimit = 0,
                    ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    ExternalLicenseID = "external_license_id",
                },
                OAuthExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                OAuthUrl = "oauth_url",
                PaymentID = "payment_id",
                RevocationReason = "revocation_reason",
                RevokedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SubscriptionID = "subscription_id",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void EntitlementGrantDeliveredValidationWorks()
    {
        UnwrapWebhookEvent value = new EntitlementGrantDeliveredWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                ID = "id",
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerID = "customer_id",
                EntitlementID = "entitlement_id",
                IntegrationType = EntitlementIntegrationType.Discord,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                Status = EntitlementGrantStatus.Pending,
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DeliveredAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DigitalProductDelivery = new()
                {
                    Files =
                    [
                        new()
                        {
                            DownloadUrl = "download_url",
                            ExpiresIn = 0,
                            FileID = "file_id",
                            Filename = "filename",
                            ContentType = "content_type",
                            FileSize = 0,
                        },
                    ],
                    ExternalUrl = "external_url",
                    Instructions = "instructions",
                },
                ErrorCode = "error_code",
                ErrorMessage = "error_message",
                Feature = new() { FeatureID = "feature_id", FeatureType = FeatureType.Boolean },
                LicenseKey = new()
                {
                    ID = "id",
                    ActivationsUsed = 0,
                    Key = "key",
                    Status = LicenseKeyStatus.Active,
                    ActivationsLimit = 0,
                    ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    ExternalLicenseID = "external_license_id",
                },
                OAuthExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                OAuthUrl = "oauth_url",
                PaymentID = "payment_id",
                RevocationReason = "revocation_reason",
                RevokedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SubscriptionID = "subscription_id",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void EntitlementGrantFailedValidationWorks()
    {
        UnwrapWebhookEvent value = new EntitlementGrantFailedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                ID = "id",
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerID = "customer_id",
                EntitlementID = "entitlement_id",
                IntegrationType = EntitlementIntegrationType.Discord,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                Status = EntitlementGrantStatus.Pending,
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DeliveredAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DigitalProductDelivery = new()
                {
                    Files =
                    [
                        new()
                        {
                            DownloadUrl = "download_url",
                            ExpiresIn = 0,
                            FileID = "file_id",
                            Filename = "filename",
                            ContentType = "content_type",
                            FileSize = 0,
                        },
                    ],
                    ExternalUrl = "external_url",
                    Instructions = "instructions",
                },
                ErrorCode = "error_code",
                ErrorMessage = "error_message",
                Feature = new() { FeatureID = "feature_id", FeatureType = FeatureType.Boolean },
                LicenseKey = new()
                {
                    ID = "id",
                    ActivationsUsed = 0,
                    Key = "key",
                    Status = LicenseKeyStatus.Active,
                    ActivationsLimit = 0,
                    ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    ExternalLicenseID = "external_license_id",
                },
                OAuthExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                OAuthUrl = "oauth_url",
                PaymentID = "payment_id",
                RevocationReason = "revocation_reason",
                RevokedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SubscriptionID = "subscription_id",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void EntitlementGrantRevokedValidationWorks()
    {
        UnwrapWebhookEvent value = new EntitlementGrantRevokedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                ID = "id",
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerID = "customer_id",
                EntitlementID = "entitlement_id",
                IntegrationType = EntitlementIntegrationType.Discord,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                Status = EntitlementGrantStatus.Pending,
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DeliveredAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DigitalProductDelivery = new()
                {
                    Files =
                    [
                        new()
                        {
                            DownloadUrl = "download_url",
                            ExpiresIn = 0,
                            FileID = "file_id",
                            Filename = "filename",
                            ContentType = "content_type",
                            FileSize = 0,
                        },
                    ],
                    ExternalUrl = "external_url",
                    Instructions = "instructions",
                },
                ErrorCode = "error_code",
                ErrorMessage = "error_message",
                Feature = new() { FeatureID = "feature_id", FeatureType = FeatureType.Boolean },
                LicenseKey = new()
                {
                    ID = "id",
                    ActivationsUsed = 0,
                    Key = "key",
                    Status = LicenseKeyStatus.Active,
                    ActivationsLimit = 0,
                    ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    ExternalLicenseID = "external_license_id",
                },
                OAuthExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                OAuthUrl = "oauth_url",
                PaymentID = "payment_id",
                RevocationReason = "revocation_reason",
                RevokedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SubscriptionID = "subscription_id",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void InvoiceFinalizedValidationWorks()
    {
        UnwrapWebhookEvent value = new InvoiceFinalizedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                AllowedActions = [AllowedAction.Edit],
                AmountDue = 0,
                AmountPaid = 0,
                AmountRefunded = 0,
                BillingMode = BillingMode.Normal,
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Credits = 0,
                Currency = Currency.Aed,
                Customer = new()
                {
                    BillingAddress = new()
                    {
                        City = "city",
                        Country = CountryCode.Af,
                        State = "state",
                        Street = "street",
                        Zipcode = "zipcode",
                    },
                    CcEmails = ["string"],
                    CustomerID = "customer_id",
                    Email = "email",
                    TaxID = "tax_id",
                },
                DiscountIds = ["string"],
                EditableFields = [EditableField.Customer],
                Frequency = new OneTime(),
                InvoiceID = "invoice_id",
                Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
                RefundIds = ["string"],
                RetryCount = 0,
                ReviewRequired = true,
                RowVersion = 0,
                Status = InvoiceStatus.Open,
                SubscriptionIds = ["string"],
                Tags = [InvoiceTag.Refunded],
                Tax = 0,
                TotalAmount = 0,
                CollectionMethod = InvoiceCollectionMethod.AutoCharge,
                DueAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DunningState = DunningState.NotStarted,
                FinalizedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                HostedUrl = "hosted_url",
                Lines =
                [
                    new()
                    {
                        Amount = 0,
                        Kind = Kind.Subscription,
                        Quantity = 0,
                        Tax = 0,
                        TaxInclusive = true,
                        UnitAmount = 0,
                        AddonID = "addon_id",
                        Description = "description",
                        Name = "name",
                        PeriodEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        PeriodStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        PricingCaption = "pricing_caption",
                        PricingModel = AddonPricingModel.Flat,
                        ProductID = "product_id",
                        SubscriptionID = "subscription_id",
                        TaxRate = 0,
                    },
                ],
                Memo = "memo",
                NextReminderAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                NextRetryAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentMethodID = "payment_method_id",
                PaymentTermsDays = 0,
                Payments =
                [
                    new()
                    {
                        Amount = 0,
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        PaymentID = "payment_id",
                        RetryAttempt = 0,
                        Status = Payments::IntentStatus.Succeeded,
                    },
                ],
                PdfUrl = "pdf_url",
                ReminderSettings = new Snapshot()
                {
                    OffsetsMinutes = [0],
                    Paused = true,
                    RemindersEnabled = true,
                },
                ReviewDeadline = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void InvoiceMarkedUncollectableValidationWorks()
    {
        UnwrapWebhookEvent value = new InvoiceMarkedUncollectableWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                AllowedActions = [AllowedAction.Edit],
                AmountDue = 0,
                AmountPaid = 0,
                AmountRefunded = 0,
                BillingMode = BillingMode.Normal,
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Credits = 0,
                Currency = Currency.Aed,
                Customer = new()
                {
                    BillingAddress = new()
                    {
                        City = "city",
                        Country = CountryCode.Af,
                        State = "state",
                        Street = "street",
                        Zipcode = "zipcode",
                    },
                    CcEmails = ["string"],
                    CustomerID = "customer_id",
                    Email = "email",
                    TaxID = "tax_id",
                },
                DiscountIds = ["string"],
                EditableFields = [EditableField.Customer],
                Frequency = new OneTime(),
                InvoiceID = "invoice_id",
                Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
                RefundIds = ["string"],
                RetryCount = 0,
                ReviewRequired = true,
                RowVersion = 0,
                Status = InvoiceStatus.Open,
                SubscriptionIds = ["string"],
                Tags = [InvoiceTag.Refunded],
                Tax = 0,
                TotalAmount = 0,
                CollectionMethod = InvoiceCollectionMethod.AutoCharge,
                DueAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DunningState = DunningState.NotStarted,
                FinalizedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                HostedUrl = "hosted_url",
                Lines =
                [
                    new()
                    {
                        Amount = 0,
                        Kind = Kind.Subscription,
                        Quantity = 0,
                        Tax = 0,
                        TaxInclusive = true,
                        UnitAmount = 0,
                        AddonID = "addon_id",
                        Description = "description",
                        Name = "name",
                        PeriodEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        PeriodStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        PricingCaption = "pricing_caption",
                        PricingModel = AddonPricingModel.Flat,
                        ProductID = "product_id",
                        SubscriptionID = "subscription_id",
                        TaxRate = 0,
                    },
                ],
                Memo = "memo",
                NextReminderAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                NextRetryAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentMethodID = "payment_method_id",
                PaymentTermsDays = 0,
                Payments =
                [
                    new()
                    {
                        Amount = 0,
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        PaymentID = "payment_id",
                        RetryAttempt = 0,
                        Status = Payments::IntentStatus.Succeeded,
                    },
                ],
                PdfUrl = "pdf_url",
                ReminderSettings = new Snapshot()
                {
                    OffsetsMinutes = [0],
                    Paused = true,
                    RemindersEnabled = true,
                },
                ReviewDeadline = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void InvoicePaidValidationWorks()
    {
        UnwrapWebhookEvent value = new InvoicePaidWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                AllowedActions = [AllowedAction.Edit],
                AmountDue = 0,
                AmountPaid = 0,
                AmountRefunded = 0,
                BillingMode = BillingMode.Normal,
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Credits = 0,
                Currency = Currency.Aed,
                Customer = new()
                {
                    BillingAddress = new()
                    {
                        City = "city",
                        Country = CountryCode.Af,
                        State = "state",
                        Street = "street",
                        Zipcode = "zipcode",
                    },
                    CcEmails = ["string"],
                    CustomerID = "customer_id",
                    Email = "email",
                    TaxID = "tax_id",
                },
                DiscountIds = ["string"],
                EditableFields = [EditableField.Customer],
                Frequency = new OneTime(),
                InvoiceID = "invoice_id",
                Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
                RefundIds = ["string"],
                RetryCount = 0,
                ReviewRequired = true,
                RowVersion = 0,
                Status = InvoiceStatus.Open,
                SubscriptionIds = ["string"],
                Tags = [InvoiceTag.Refunded],
                Tax = 0,
                TotalAmount = 0,
                CollectionMethod = InvoiceCollectionMethod.AutoCharge,
                DueAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DunningState = DunningState.NotStarted,
                FinalizedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                HostedUrl = "hosted_url",
                Lines =
                [
                    new()
                    {
                        Amount = 0,
                        Kind = Kind.Subscription,
                        Quantity = 0,
                        Tax = 0,
                        TaxInclusive = true,
                        UnitAmount = 0,
                        AddonID = "addon_id",
                        Description = "description",
                        Name = "name",
                        PeriodEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        PeriodStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        PricingCaption = "pricing_caption",
                        PricingModel = AddonPricingModel.Flat,
                        ProductID = "product_id",
                        SubscriptionID = "subscription_id",
                        TaxRate = 0,
                    },
                ],
                Memo = "memo",
                NextReminderAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                NextRetryAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentMethodID = "payment_method_id",
                PaymentTermsDays = 0,
                Payments =
                [
                    new()
                    {
                        Amount = 0,
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        PaymentID = "payment_id",
                        RetryAttempt = 0,
                        Status = Payments::IntentStatus.Succeeded,
                    },
                ],
                PdfUrl = "pdf_url",
                ReminderSettings = new Snapshot()
                {
                    OffsetsMinutes = [0],
                    Paused = true,
                    RemindersEnabled = true,
                },
                ReviewDeadline = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void InvoicePastDueValidationWorks()
    {
        UnwrapWebhookEvent value = new InvoicePastDueWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                AllowedActions = [AllowedAction.Edit],
                AmountDue = 0,
                AmountPaid = 0,
                AmountRefunded = 0,
                BillingMode = BillingMode.Normal,
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Credits = 0,
                Currency = Currency.Aed,
                Customer = new()
                {
                    BillingAddress = new()
                    {
                        City = "city",
                        Country = CountryCode.Af,
                        State = "state",
                        Street = "street",
                        Zipcode = "zipcode",
                    },
                    CcEmails = ["string"],
                    CustomerID = "customer_id",
                    Email = "email",
                    TaxID = "tax_id",
                },
                DiscountIds = ["string"],
                EditableFields = [EditableField.Customer],
                Frequency = new OneTime(),
                InvoiceID = "invoice_id",
                Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
                RefundIds = ["string"],
                RetryCount = 0,
                ReviewRequired = true,
                RowVersion = 0,
                Status = InvoiceStatus.Open,
                SubscriptionIds = ["string"],
                Tags = [InvoiceTag.Refunded],
                Tax = 0,
                TotalAmount = 0,
                CollectionMethod = InvoiceCollectionMethod.AutoCharge,
                DueAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DunningState = DunningState.NotStarted,
                FinalizedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                HostedUrl = "hosted_url",
                Lines =
                [
                    new()
                    {
                        Amount = 0,
                        Kind = Kind.Subscription,
                        Quantity = 0,
                        Tax = 0,
                        TaxInclusive = true,
                        UnitAmount = 0,
                        AddonID = "addon_id",
                        Description = "description",
                        Name = "name",
                        PeriodEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        PeriodStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        PricingCaption = "pricing_caption",
                        PricingModel = AddonPricingModel.Flat,
                        ProductID = "product_id",
                        SubscriptionID = "subscription_id",
                        TaxRate = 0,
                    },
                ],
                Memo = "memo",
                NextReminderAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                NextRetryAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentMethodID = "payment_method_id",
                PaymentTermsDays = 0,
                Payments =
                [
                    new()
                    {
                        Amount = 0,
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        PaymentID = "payment_id",
                        RetryAttempt = 0,
                        Status = Payments::IntentStatus.Succeeded,
                    },
                ],
                PdfUrl = "pdf_url",
                ReminderSettings = new Snapshot()
                {
                    OffsetsMinutes = [0],
                    Paused = true,
                    RemindersEnabled = true,
                },
                ReviewDeadline = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void InvoicePaymentFailedValidationWorks()
    {
        UnwrapWebhookEvent value = new InvoicePaymentFailedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                AllowedActions = [AllowedAction.Edit],
                AmountDue = 0,
                AmountPaid = 0,
                AmountRefunded = 0,
                BillingMode = BillingMode.Normal,
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Credits = 0,
                Currency = Currency.Aed,
                Customer = new()
                {
                    BillingAddress = new()
                    {
                        City = "city",
                        Country = CountryCode.Af,
                        State = "state",
                        Street = "street",
                        Zipcode = "zipcode",
                    },
                    CcEmails = ["string"],
                    CustomerID = "customer_id",
                    Email = "email",
                    TaxID = "tax_id",
                },
                DiscountIds = ["string"],
                EditableFields = [EditableField.Customer],
                Frequency = new OneTime(),
                InvoiceID = "invoice_id",
                Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
                RefundIds = ["string"],
                RetryCount = 0,
                ReviewRequired = true,
                RowVersion = 0,
                Status = InvoiceStatus.Open,
                SubscriptionIds = ["string"],
                Tags = [InvoiceTag.Refunded],
                Tax = 0,
                TotalAmount = 0,
                CollectionMethod = InvoiceCollectionMethod.AutoCharge,
                DueAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DunningState = DunningState.NotStarted,
                FinalizedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                HostedUrl = "hosted_url",
                Lines =
                [
                    new()
                    {
                        Amount = 0,
                        Kind = Kind.Subscription,
                        Quantity = 0,
                        Tax = 0,
                        TaxInclusive = true,
                        UnitAmount = 0,
                        AddonID = "addon_id",
                        Description = "description",
                        Name = "name",
                        PeriodEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        PeriodStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        PricingCaption = "pricing_caption",
                        PricingModel = AddonPricingModel.Flat,
                        ProductID = "product_id",
                        SubscriptionID = "subscription_id",
                        TaxRate = 0,
                    },
                ],
                Memo = "memo",
                NextReminderAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                NextRetryAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentMethodID = "payment_method_id",
                PaymentTermsDays = 0,
                Payments =
                [
                    new()
                    {
                        Amount = 0,
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        PaymentID = "payment_id",
                        RetryAttempt = 0,
                        Status = Payments::IntentStatus.Succeeded,
                    },
                ],
                PdfUrl = "pdf_url",
                ReminderSettings = new Snapshot()
                {
                    OffsetsMinutes = [0],
                    Paused = true,
                    RemindersEnabled = true,
                },
                ReviewDeadline = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void InvoiceReopenedValidationWorks()
    {
        UnwrapWebhookEvent value = new InvoiceReopenedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                AllowedActions = [AllowedAction.Edit],
                AmountDue = 0,
                AmountPaid = 0,
                AmountRefunded = 0,
                BillingMode = BillingMode.Normal,
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Credits = 0,
                Currency = Currency.Aed,
                Customer = new()
                {
                    BillingAddress = new()
                    {
                        City = "city",
                        Country = CountryCode.Af,
                        State = "state",
                        Street = "street",
                        Zipcode = "zipcode",
                    },
                    CcEmails = ["string"],
                    CustomerID = "customer_id",
                    Email = "email",
                    TaxID = "tax_id",
                },
                DiscountIds = ["string"],
                EditableFields = [EditableField.Customer],
                Frequency = new OneTime(),
                InvoiceID = "invoice_id",
                Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
                RefundIds = ["string"],
                RetryCount = 0,
                ReviewRequired = true,
                RowVersion = 0,
                Status = InvoiceStatus.Open,
                SubscriptionIds = ["string"],
                Tags = [InvoiceTag.Refunded],
                Tax = 0,
                TotalAmount = 0,
                CollectionMethod = InvoiceCollectionMethod.AutoCharge,
                DueAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DunningState = DunningState.NotStarted,
                FinalizedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                HostedUrl = "hosted_url",
                Lines =
                [
                    new()
                    {
                        Amount = 0,
                        Kind = Kind.Subscription,
                        Quantity = 0,
                        Tax = 0,
                        TaxInclusive = true,
                        UnitAmount = 0,
                        AddonID = "addon_id",
                        Description = "description",
                        Name = "name",
                        PeriodEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        PeriodStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        PricingCaption = "pricing_caption",
                        PricingModel = AddonPricingModel.Flat,
                        ProductID = "product_id",
                        SubscriptionID = "subscription_id",
                        TaxRate = 0,
                    },
                ],
                Memo = "memo",
                NextReminderAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                NextRetryAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentMethodID = "payment_method_id",
                PaymentTermsDays = 0,
                Payments =
                [
                    new()
                    {
                        Amount = 0,
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        PaymentID = "payment_id",
                        RetryAttempt = 0,
                        Status = Payments::IntentStatus.Succeeded,
                    },
                ],
                PdfUrl = "pdf_url",
                ReminderSettings = new Snapshot()
                {
                    OffsetsMinutes = [0],
                    Paused = true,
                    RemindersEnabled = true,
                },
                ReviewDeadline = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void InvoiceSentValidationWorks()
    {
        UnwrapWebhookEvent value = new InvoiceSentWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                AllowedActions = [AllowedAction.Edit],
                AmountDue = 0,
                AmountPaid = 0,
                AmountRefunded = 0,
                BillingMode = BillingMode.Normal,
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Credits = 0,
                Currency = Currency.Aed,
                Customer = new()
                {
                    BillingAddress = new()
                    {
                        City = "city",
                        Country = CountryCode.Af,
                        State = "state",
                        Street = "street",
                        Zipcode = "zipcode",
                    },
                    CcEmails = ["string"],
                    CustomerID = "customer_id",
                    Email = "email",
                    TaxID = "tax_id",
                },
                DiscountIds = ["string"],
                EditableFields = [EditableField.Customer],
                Frequency = new OneTime(),
                InvoiceID = "invoice_id",
                Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
                RefundIds = ["string"],
                RetryCount = 0,
                ReviewRequired = true,
                RowVersion = 0,
                Status = InvoiceStatus.Open,
                SubscriptionIds = ["string"],
                Tags = [InvoiceTag.Refunded],
                Tax = 0,
                TotalAmount = 0,
                CollectionMethod = InvoiceCollectionMethod.AutoCharge,
                DueAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DunningState = DunningState.NotStarted,
                FinalizedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                HostedUrl = "hosted_url",
                Lines =
                [
                    new()
                    {
                        Amount = 0,
                        Kind = Kind.Subscription,
                        Quantity = 0,
                        Tax = 0,
                        TaxInclusive = true,
                        UnitAmount = 0,
                        AddonID = "addon_id",
                        Description = "description",
                        Name = "name",
                        PeriodEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        PeriodStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        PricingCaption = "pricing_caption",
                        PricingModel = AddonPricingModel.Flat,
                        ProductID = "product_id",
                        SubscriptionID = "subscription_id",
                        TaxRate = 0,
                    },
                ],
                Memo = "memo",
                NextReminderAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                NextRetryAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentMethodID = "payment_method_id",
                PaymentTermsDays = 0,
                Payments =
                [
                    new()
                    {
                        Amount = 0,
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        PaymentID = "payment_id",
                        RetryAttempt = 0,
                        Status = Payments::IntentStatus.Succeeded,
                    },
                ],
                PdfUrl = "pdf_url",
                ReminderSettings = new Snapshot()
                {
                    OffsetsMinutes = [0],
                    Paused = true,
                    RemindersEnabled = true,
                },
                ReviewDeadline = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void InvoiceVoidedValidationWorks()
    {
        UnwrapWebhookEvent value = new InvoiceVoidedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                AllowedActions = [AllowedAction.Edit],
                AmountDue = 0,
                AmountPaid = 0,
                AmountRefunded = 0,
                BillingMode = BillingMode.Normal,
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Credits = 0,
                Currency = Currency.Aed,
                Customer = new()
                {
                    BillingAddress = new()
                    {
                        City = "city",
                        Country = CountryCode.Af,
                        State = "state",
                        Street = "street",
                        Zipcode = "zipcode",
                    },
                    CcEmails = ["string"],
                    CustomerID = "customer_id",
                    Email = "email",
                    TaxID = "tax_id",
                },
                DiscountIds = ["string"],
                EditableFields = [EditableField.Customer],
                Frequency = new OneTime(),
                InvoiceID = "invoice_id",
                Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
                RefundIds = ["string"],
                RetryCount = 0,
                ReviewRequired = true,
                RowVersion = 0,
                Status = InvoiceStatus.Open,
                SubscriptionIds = ["string"],
                Tags = [InvoiceTag.Refunded],
                Tax = 0,
                TotalAmount = 0,
                CollectionMethod = InvoiceCollectionMethod.AutoCharge,
                DueAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DunningState = DunningState.NotStarted,
                FinalizedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                HostedUrl = "hosted_url",
                Lines =
                [
                    new()
                    {
                        Amount = 0,
                        Kind = Kind.Subscription,
                        Quantity = 0,
                        Tax = 0,
                        TaxInclusive = true,
                        UnitAmount = 0,
                        AddonID = "addon_id",
                        Description = "description",
                        Name = "name",
                        PeriodEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        PeriodStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        PricingCaption = "pricing_caption",
                        PricingModel = AddonPricingModel.Flat,
                        ProductID = "product_id",
                        SubscriptionID = "subscription_id",
                        TaxRate = 0,
                    },
                ],
                Memo = "memo",
                NextReminderAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                NextRetryAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentMethodID = "payment_method_id",
                PaymentTermsDays = 0,
                Payments =
                [
                    new()
                    {
                        Amount = 0,
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        PaymentID = "payment_id",
                        RetryAttempt = 0,
                        Status = Payments::IntentStatus.Succeeded,
                    },
                ],
                PdfUrl = "pdf_url",
                ReminderSettings = new Snapshot()
                {
                    OffsetsMinutes = [0],
                    Paused = true,
                    RemindersEnabled = true,
                },
                ReviewDeadline = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void LicenseKeyCreatedValidationWorks()
    {
        UnwrapWebhookEvent value = new LicenseKeyCreatedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                ID = "lic_123",
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2024-01-01T00:00:00Z"),
                CustomerID = "cus_123",
                InstancesCount = 0,
                Key = "key",
                ProductID = "product_id",
                Source = LicenseKeySource.Auto,
                Status = LicenseKeyStatus.Active,
                ActivationsLimit = 5,
                ExpiresAt = DateTimeOffset.Parse("2024-12-31T23:59:59Z"),
                ExternalLicenseID = "external_license_id",
                PaymentID = "payment_id",
                SubscriptionID = "subscription_id",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void PaymentCancelledValidationWorks()
    {
        UnwrapWebhookEvent value = new PaymentCancelledWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                AcceptedPolicies =
                [
                    new()
                    {
                        BrandID = "brand_id",
                        TermsOfService = "terms_of_service",
                        PrivacyPolicy = "privacy_policy",
                        RefundPolicy = "refund_policy",
                    },
                ],
                Billing = new()
                {
                    Country = CountryCode.Af,
                    City = "city",
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Currency = Currency.Aed,
                Customer = new()
                {
                    CustomerID = "customer_id",
                    Email = "email",
                    Name = "name",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    PhoneNumber = "phone_number",
                },
                DigitalProductsDelivered = true,
                Disputes =
                [
                    new()
                    {
                        Amount = "amount",
                        BusinessID = "business_id",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Currency = "currency",
                        DisputeID = "dispute_id",
                        DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
                        DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
                        PaymentID = "payment_id",
                        RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Fee = new() { Amount = 0, Currency = Currency.Aed },
                        IsResolvedByRdr = true,
                        Remarks = "remarks",
                    },
                ],
                IncludesUsage = true,
                IsMultiSubscription = true,
                IsUpdatePaymentMethod = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PaymentID = "payment_id",
                PaymentProvider = Payments::PaymentProvider.Stripe,
                Refunds =
                [
                    new()
                    {
                        BusinessID = "business_id",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        IsPartial = true,
                        IsRefundedByEthoca = true,
                        PaymentID = "payment_id",
                        RefundID = "refund_id",
                        Status = Refunds::RefundStatus.Succeeded,
                        Amount = 0,
                        Currency = Currency.Aed,
                        NetworkReference = "network_reference",
                        NetworkReferenceType =
                            Refunds::RefundNetworkReferenceType.AcquirerReferenceNumber,
                        NetworkReferenceUpdatedAt = DateTimeOffset.Parse(
                            "2019-12-27T18:11:19.117Z"
                        ),
                        Reason = "reason",
                    },
                ],
                RetryAttempt = 0,
                ServicePeriods =
                [
                    new()
                    {
                        EndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        ProrationFactor = "1",
                        StartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        SubscriptionID = "subscription_id",
                    },
                ],
                SettlementAmount = 0,
                SettlementCurrency = Currency.Aed,
                SubscriptionIds = ["string"],
                TermsAccepted = true,
                TotalAmount = 0,
                CardExpMonth = "card_exp_month",
                CardExpYear = "card_exp_year",
                CardHolderName = "card_holder_name",
                CardIssuingCountry = CountryCode.Af,
                CardLastFour = "card_last_four",
                CardNetwork = "card_network",
                CardType = "card_type",
                ChargeType = Payments::ChargeType.New,
                CheckoutSessionID = "checkout_session_id",
                CustomFieldResponses = [new() { Key = "key", Value = "value" }],
                DiscountID = "discount_id",
                Discounts =
                [
                    new()
                    {
                        Amount = 0,
                        BusinessID = "business_id",
                        Code = "code",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        DiscountID = "discount_id",
                        Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                        Position = 0,
                        PreserveOnPlanChange = true,
                        RestrictedTo = ["string"],
                        TimesUsed = 0,
                        Type = DiscountType.Flat,
                        CyclesRemaining = 0,
                        ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Name = "name",
                        SubscriptionCycles = 0,
                        UsageLimit = 0,
                    },
                ],
                ErrorCode = "error_code",
                ErrorMessage = "error_message",
                InvoiceID = "invoice_id",
                InvoiceUrl = "invoice_url",
                PaymentLink = "payment_link",
                PaymentMethod = "payment_method",
                PaymentMethodID = "payment_method_id",
                PaymentMethodType = "payment_method_type",
                ProductCart =
                [
                    new()
                    {
                        ProductID = "product_id",
                        Quantity = 0,
                        Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                    },
                ],
                RefundStatus = Payments::PaymentRefundStatus.Partial,
                SettlementFee = 0,
                SettlementTax = 0,
                Status = Payments::IntentStatus.Succeeded,
                SubscriptionID = "subscription_id",
                Tax = 0,
                TermsAcceptedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ThreeDSFlow = Payments::ThreeDSFlow.Challenge,
                ThreeDSStatus = Payments::ThreeDSStatus.Authenticated,
                ThreeDSVersion = "three_ds_version",
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void PaymentFailedValidationWorks()
    {
        UnwrapWebhookEvent value = new PaymentFailedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                AcceptedPolicies =
                [
                    new()
                    {
                        BrandID = "brand_id",
                        TermsOfService = "terms_of_service",
                        PrivacyPolicy = "privacy_policy",
                        RefundPolicy = "refund_policy",
                    },
                ],
                Billing = new()
                {
                    Country = CountryCode.Af,
                    City = "city",
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Currency = Currency.Aed,
                Customer = new()
                {
                    CustomerID = "customer_id",
                    Email = "email",
                    Name = "name",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    PhoneNumber = "phone_number",
                },
                DigitalProductsDelivered = true,
                Disputes =
                [
                    new()
                    {
                        Amount = "amount",
                        BusinessID = "business_id",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Currency = "currency",
                        DisputeID = "dispute_id",
                        DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
                        DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
                        PaymentID = "payment_id",
                        RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Fee = new() { Amount = 0, Currency = Currency.Aed },
                        IsResolvedByRdr = true,
                        Remarks = "remarks",
                    },
                ],
                IncludesUsage = true,
                IsMultiSubscription = true,
                IsUpdatePaymentMethod = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PaymentID = "payment_id",
                PaymentProvider = Payments::PaymentProvider.Stripe,
                Refunds =
                [
                    new()
                    {
                        BusinessID = "business_id",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        IsPartial = true,
                        IsRefundedByEthoca = true,
                        PaymentID = "payment_id",
                        RefundID = "refund_id",
                        Status = Refunds::RefundStatus.Succeeded,
                        Amount = 0,
                        Currency = Currency.Aed,
                        NetworkReference = "network_reference",
                        NetworkReferenceType =
                            Refunds::RefundNetworkReferenceType.AcquirerReferenceNumber,
                        NetworkReferenceUpdatedAt = DateTimeOffset.Parse(
                            "2019-12-27T18:11:19.117Z"
                        ),
                        Reason = "reason",
                    },
                ],
                RetryAttempt = 0,
                ServicePeriods =
                [
                    new()
                    {
                        EndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        ProrationFactor = "1",
                        StartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        SubscriptionID = "subscription_id",
                    },
                ],
                SettlementAmount = 0,
                SettlementCurrency = Currency.Aed,
                SubscriptionIds = ["string"],
                TermsAccepted = true,
                TotalAmount = 0,
                CardExpMonth = "card_exp_month",
                CardExpYear = "card_exp_year",
                CardHolderName = "card_holder_name",
                CardIssuingCountry = CountryCode.Af,
                CardLastFour = "card_last_four",
                CardNetwork = "card_network",
                CardType = "card_type",
                ChargeType = Payments::ChargeType.New,
                CheckoutSessionID = "checkout_session_id",
                CustomFieldResponses = [new() { Key = "key", Value = "value" }],
                DiscountID = "discount_id",
                Discounts =
                [
                    new()
                    {
                        Amount = 0,
                        BusinessID = "business_id",
                        Code = "code",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        DiscountID = "discount_id",
                        Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                        Position = 0,
                        PreserveOnPlanChange = true,
                        RestrictedTo = ["string"],
                        TimesUsed = 0,
                        Type = DiscountType.Flat,
                        CyclesRemaining = 0,
                        ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Name = "name",
                        SubscriptionCycles = 0,
                        UsageLimit = 0,
                    },
                ],
                ErrorCode = "error_code",
                ErrorMessage = "error_message",
                InvoiceID = "invoice_id",
                InvoiceUrl = "invoice_url",
                PaymentLink = "payment_link",
                PaymentMethod = "payment_method",
                PaymentMethodID = "payment_method_id",
                PaymentMethodType = "payment_method_type",
                ProductCart =
                [
                    new()
                    {
                        ProductID = "product_id",
                        Quantity = 0,
                        Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                    },
                ],
                RefundStatus = Payments::PaymentRefundStatus.Partial,
                SettlementFee = 0,
                SettlementTax = 0,
                Status = Payments::IntentStatus.Succeeded,
                SubscriptionID = "subscription_id",
                Tax = 0,
                TermsAcceptedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ThreeDSFlow = Payments::ThreeDSFlow.Challenge,
                ThreeDSStatus = Payments::ThreeDSStatus.Authenticated,
                ThreeDSVersion = "three_ds_version",
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void PaymentProcessingValidationWorks()
    {
        UnwrapWebhookEvent value = new PaymentProcessingWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                AcceptedPolicies =
                [
                    new()
                    {
                        BrandID = "brand_id",
                        TermsOfService = "terms_of_service",
                        PrivacyPolicy = "privacy_policy",
                        RefundPolicy = "refund_policy",
                    },
                ],
                Billing = new()
                {
                    Country = CountryCode.Af,
                    City = "city",
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Currency = Currency.Aed,
                Customer = new()
                {
                    CustomerID = "customer_id",
                    Email = "email",
                    Name = "name",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    PhoneNumber = "phone_number",
                },
                DigitalProductsDelivered = true,
                Disputes =
                [
                    new()
                    {
                        Amount = "amount",
                        BusinessID = "business_id",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Currency = "currency",
                        DisputeID = "dispute_id",
                        DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
                        DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
                        PaymentID = "payment_id",
                        RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Fee = new() { Amount = 0, Currency = Currency.Aed },
                        IsResolvedByRdr = true,
                        Remarks = "remarks",
                    },
                ],
                IncludesUsage = true,
                IsMultiSubscription = true,
                IsUpdatePaymentMethod = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PaymentID = "payment_id",
                PaymentProvider = Payments::PaymentProvider.Stripe,
                Refunds =
                [
                    new()
                    {
                        BusinessID = "business_id",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        IsPartial = true,
                        IsRefundedByEthoca = true,
                        PaymentID = "payment_id",
                        RefundID = "refund_id",
                        Status = Refunds::RefundStatus.Succeeded,
                        Amount = 0,
                        Currency = Currency.Aed,
                        NetworkReference = "network_reference",
                        NetworkReferenceType =
                            Refunds::RefundNetworkReferenceType.AcquirerReferenceNumber,
                        NetworkReferenceUpdatedAt = DateTimeOffset.Parse(
                            "2019-12-27T18:11:19.117Z"
                        ),
                        Reason = "reason",
                    },
                ],
                RetryAttempt = 0,
                ServicePeriods =
                [
                    new()
                    {
                        EndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        ProrationFactor = "1",
                        StartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        SubscriptionID = "subscription_id",
                    },
                ],
                SettlementAmount = 0,
                SettlementCurrency = Currency.Aed,
                SubscriptionIds = ["string"],
                TermsAccepted = true,
                TotalAmount = 0,
                CardExpMonth = "card_exp_month",
                CardExpYear = "card_exp_year",
                CardHolderName = "card_holder_name",
                CardIssuingCountry = CountryCode.Af,
                CardLastFour = "card_last_four",
                CardNetwork = "card_network",
                CardType = "card_type",
                ChargeType = Payments::ChargeType.New,
                CheckoutSessionID = "checkout_session_id",
                CustomFieldResponses = [new() { Key = "key", Value = "value" }],
                DiscountID = "discount_id",
                Discounts =
                [
                    new()
                    {
                        Amount = 0,
                        BusinessID = "business_id",
                        Code = "code",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        DiscountID = "discount_id",
                        Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                        Position = 0,
                        PreserveOnPlanChange = true,
                        RestrictedTo = ["string"],
                        TimesUsed = 0,
                        Type = DiscountType.Flat,
                        CyclesRemaining = 0,
                        ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Name = "name",
                        SubscriptionCycles = 0,
                        UsageLimit = 0,
                    },
                ],
                ErrorCode = "error_code",
                ErrorMessage = "error_message",
                InvoiceID = "invoice_id",
                InvoiceUrl = "invoice_url",
                PaymentLink = "payment_link",
                PaymentMethod = "payment_method",
                PaymentMethodID = "payment_method_id",
                PaymentMethodType = "payment_method_type",
                ProductCart =
                [
                    new()
                    {
                        ProductID = "product_id",
                        Quantity = 0,
                        Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                    },
                ],
                RefundStatus = Payments::PaymentRefundStatus.Partial,
                SettlementFee = 0,
                SettlementTax = 0,
                Status = Payments::IntentStatus.Succeeded,
                SubscriptionID = "subscription_id",
                Tax = 0,
                TermsAcceptedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ThreeDSFlow = Payments::ThreeDSFlow.Challenge,
                ThreeDSStatus = Payments::ThreeDSStatus.Authenticated,
                ThreeDSVersion = "three_ds_version",
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void PaymentSucceededValidationWorks()
    {
        UnwrapWebhookEvent value = new PaymentSucceededWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                AcceptedPolicies =
                [
                    new()
                    {
                        BrandID = "brand_id",
                        TermsOfService = "terms_of_service",
                        PrivacyPolicy = "privacy_policy",
                        RefundPolicy = "refund_policy",
                    },
                ],
                Billing = new()
                {
                    Country = CountryCode.Af,
                    City = "city",
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Currency = Currency.Aed,
                Customer = new()
                {
                    CustomerID = "customer_id",
                    Email = "email",
                    Name = "name",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    PhoneNumber = "phone_number",
                },
                DigitalProductsDelivered = true,
                Disputes =
                [
                    new()
                    {
                        Amount = "amount",
                        BusinessID = "business_id",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Currency = "currency",
                        DisputeID = "dispute_id",
                        DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
                        DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
                        PaymentID = "payment_id",
                        RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Fee = new() { Amount = 0, Currency = Currency.Aed },
                        IsResolvedByRdr = true,
                        Remarks = "remarks",
                    },
                ],
                IncludesUsage = true,
                IsMultiSubscription = true,
                IsUpdatePaymentMethod = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PaymentID = "payment_id",
                PaymentProvider = Payments::PaymentProvider.Stripe,
                Refunds =
                [
                    new()
                    {
                        BusinessID = "business_id",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        IsPartial = true,
                        IsRefundedByEthoca = true,
                        PaymentID = "payment_id",
                        RefundID = "refund_id",
                        Status = Refunds::RefundStatus.Succeeded,
                        Amount = 0,
                        Currency = Currency.Aed,
                        NetworkReference = "network_reference",
                        NetworkReferenceType =
                            Refunds::RefundNetworkReferenceType.AcquirerReferenceNumber,
                        NetworkReferenceUpdatedAt = DateTimeOffset.Parse(
                            "2019-12-27T18:11:19.117Z"
                        ),
                        Reason = "reason",
                    },
                ],
                RetryAttempt = 0,
                ServicePeriods =
                [
                    new()
                    {
                        EndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        ProrationFactor = "1",
                        StartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        SubscriptionID = "subscription_id",
                    },
                ],
                SettlementAmount = 0,
                SettlementCurrency = Currency.Aed,
                SubscriptionIds = ["string"],
                TermsAccepted = true,
                TotalAmount = 0,
                CardExpMonth = "card_exp_month",
                CardExpYear = "card_exp_year",
                CardHolderName = "card_holder_name",
                CardIssuingCountry = CountryCode.Af,
                CardLastFour = "card_last_four",
                CardNetwork = "card_network",
                CardType = "card_type",
                ChargeType = Payments::ChargeType.New,
                CheckoutSessionID = "checkout_session_id",
                CustomFieldResponses = [new() { Key = "key", Value = "value" }],
                DiscountID = "discount_id",
                Discounts =
                [
                    new()
                    {
                        Amount = 0,
                        BusinessID = "business_id",
                        Code = "code",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        DiscountID = "discount_id",
                        Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                        Position = 0,
                        PreserveOnPlanChange = true,
                        RestrictedTo = ["string"],
                        TimesUsed = 0,
                        Type = DiscountType.Flat,
                        CyclesRemaining = 0,
                        ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Name = "name",
                        SubscriptionCycles = 0,
                        UsageLimit = 0,
                    },
                ],
                ErrorCode = "error_code",
                ErrorMessage = "error_message",
                InvoiceID = "invoice_id",
                InvoiceUrl = "invoice_url",
                PaymentLink = "payment_link",
                PaymentMethod = "payment_method",
                PaymentMethodID = "payment_method_id",
                PaymentMethodType = "payment_method_type",
                ProductCart =
                [
                    new()
                    {
                        ProductID = "product_id",
                        Quantity = 0,
                        Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                    },
                ],
                RefundStatus = Payments::PaymentRefundStatus.Partial,
                SettlementFee = 0,
                SettlementTax = 0,
                Status = Payments::IntentStatus.Succeeded,
                SubscriptionID = "subscription_id",
                Tax = 0,
                TermsAcceptedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ThreeDSFlow = Payments::ThreeDSFlow.Challenge,
                ThreeDSStatus = Payments::ThreeDSStatus.Authenticated,
                ThreeDSVersion = "three_ds_version",
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void PayoutCreatedValidationWorks()
    {
        UnwrapWebhookEvent value = new PayoutCreatedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                STAINLESS_FIXME_Amount = 0,
                STAINLESS_FIXME_BusinessID = "business_id",
                STAINLESS_FIXME_Chargebacks = 0,
                STAINLESS_FIXME_CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_Currency = Currency.Aed,
                STAINLESS_FIXME_Fee = 0,
                STAINLESS_FIXME_PaymentMethod = "payment_method",
                STAINLESS_FIXME_PayoutID = "payout_id",
                STAINLESS_FIXME_Refunds = 0,
                STAINLESS_FIXME_Status = STAINLESS_FIXME_Status.STAINLESS_FIXME_NotInitiated,
                STAINLESS_FIXME_Tax = 0,
                STAINLESS_FIXME_UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_Name = "name",
                STAINLESS_FIXME_PayoutDocumentUrl = "payout_document_url",
                STAINLESS_FIXME_Remarks = "remarks",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void PayoutFailedValidationWorks()
    {
        UnwrapWebhookEvent value = new PayoutFailedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                STAINLESS_FIXME_Amount = 0,
                STAINLESS_FIXME_BusinessID = "business_id",
                STAINLESS_FIXME_Chargebacks = 0,
                STAINLESS_FIXME_CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_Currency = Currency.Aed,
                STAINLESS_FIXME_Fee = 0,
                STAINLESS_FIXME_PaymentMethod = "payment_method",
                STAINLESS_FIXME_PayoutID = "payout_id",
                STAINLESS_FIXME_Refunds = 0,
                STAINLESS_FIXME_Status = STAINLESS_FIXME_Status.STAINLESS_FIXME_NotInitiated,
                STAINLESS_FIXME_Tax = 0,
                STAINLESS_FIXME_UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_Name = "name",
                STAINLESS_FIXME_PayoutDocumentUrl = "payout_document_url",
                STAINLESS_FIXME_Remarks = "remarks",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void PayoutInProgressValidationWorks()
    {
        UnwrapWebhookEvent value = new PayoutInProgressWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                STAINLESS_FIXME_Amount = 0,
                STAINLESS_FIXME_BusinessID = "business_id",
                STAINLESS_FIXME_Chargebacks = 0,
                STAINLESS_FIXME_CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_Currency = Currency.Aed,
                STAINLESS_FIXME_Fee = 0,
                STAINLESS_FIXME_PaymentMethod = "payment_method",
                STAINLESS_FIXME_PayoutID = "payout_id",
                STAINLESS_FIXME_Refunds = 0,
                STAINLESS_FIXME_Status = STAINLESS_FIXME_Status.STAINLESS_FIXME_NotInitiated,
                STAINLESS_FIXME_Tax = 0,
                STAINLESS_FIXME_UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_Name = "name",
                STAINLESS_FIXME_PayoutDocumentUrl = "payout_document_url",
                STAINLESS_FIXME_Remarks = "remarks",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void PayoutOnHoldValidationWorks()
    {
        UnwrapWebhookEvent value = new PayoutOnHoldWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                STAINLESS_FIXME_Amount = 0,
                STAINLESS_FIXME_BusinessID = "business_id",
                STAINLESS_FIXME_Chargebacks = 0,
                STAINLESS_FIXME_CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_Currency = Currency.Aed,
                STAINLESS_FIXME_Fee = 0,
                STAINLESS_FIXME_PaymentMethod = "payment_method",
                STAINLESS_FIXME_PayoutID = "payout_id",
                STAINLESS_FIXME_Refunds = 0,
                STAINLESS_FIXME_Status = STAINLESS_FIXME_Status.STAINLESS_FIXME_NotInitiated,
                STAINLESS_FIXME_Tax = 0,
                STAINLESS_FIXME_UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_Name = "name",
                STAINLESS_FIXME_PayoutDocumentUrl = "payout_document_url",
                STAINLESS_FIXME_Remarks = "remarks",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void PayoutSuccessValidationWorks()
    {
        UnwrapWebhookEvent value = new PayoutSuccessWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                STAINLESS_FIXME_Amount = 0,
                STAINLESS_FIXME_BusinessID = "business_id",
                STAINLESS_FIXME_Chargebacks = 0,
                STAINLESS_FIXME_CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_Currency = Currency.Aed,
                STAINLESS_FIXME_Fee = 0,
                STAINLESS_FIXME_PaymentMethod = "payment_method",
                STAINLESS_FIXME_PayoutID = "payout_id",
                STAINLESS_FIXME_Refunds = 0,
                STAINLESS_FIXME_Status = STAINLESS_FIXME_Status.STAINLESS_FIXME_NotInitiated,
                STAINLESS_FIXME_Tax = 0,
                STAINLESS_FIXME_UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_Name = "name",
                STAINLESS_FIXME_PayoutDocumentUrl = "payout_document_url",
                STAINLESS_FIXME_Remarks = "remarks",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void ProductCreatedValidationWorks()
    {
        UnwrapWebhookEvent value = new ProductCreatedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditEntitlements =
                [
                    new()
                    {
                        ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        AutoTopUp = new()
                        {
                            Enabled = true,
                            Credits = "credits",
                            MaxRefillsPerPeriod = 0,
                            Threshold = "threshold",
                        },
                        CreditEntitlementID = "credit_entitlement_id",
                        CreditEntitlementName = "credit_entitlement_name",
                        CreditEntitlementUnit = "credit_entitlement_unit",
                        CreditsAmount = "credits_amount",
                        ExpiresAtRenewal = true,
                        OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                        OverageEnabled = true,
                        ProrationBehavior = CbbProrationBehavior.Prorate,
                        RolloverEnabled = true,
                        TrialCreditsExpireAfterTrial = true,
                        Currency = Currency.Aed,
                        ExpiresAfterDays = 0,
                        LowBalanceThresholdPercent = 0,
                        MaxRolloverCount = 0,
                        OverageLimit = "overage_limit",
                        PricePerUnit = "price_per_unit",
                        RolloverPercentage = 0,
                        RolloverTimeframeCount = 0,
                        RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                        TrialCredits = "trial_credits",
                    },
                ],
                Entitlements =
                [
                    new()
                    {
                        ID = "id",
                        IntegrationConfig = new IntegrationConfigResponseFeatureFlagConfig()
                        {
                            FeatureID = "feature_id",
                            FeatureType = FeatureType.Boolean,
                        },
                        IntegrationType = EntitlementIntegrationType.Discord,
                        Name = "name",
                        Description = "description",
                    },
                ],
                IsRecurring = true,
                LicenseKeyEnabled = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                Price = new OneTimePrice()
                {
                    Currency = Currency.Aed,
                    PriceValue = 0,
                    Discount = 0,
                    DiscountBps = 0,
                    PayWhatYouWant = true,
                    PurchasingPowerParity = true,
                    SuggestedPrice = 0,
                    TaxInclusive = true,
                },
                ProductID = "product_id",
                TaxCategory = TaxCategory.DigitalProducts,
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Addons = ["string"],
                Description = "description",
                DigitalProductDelivery = new()
                {
                    Files =
                    [
                        new()
                        {
                            DownloadUrl = "download_url",
                            ExpiresIn = 0,
                            FileID = "file_id",
                            Filename = "filename",
                            ContentType = "content_type",
                            FileSize = 0,
                        },
                    ],
                    ExternalUrl = "external_url",
                    Instructions = "instructions",
                },
                Image = "image",
                LicenseKeyActivationMessage = "license_key_activation_message",
                LicenseKeyActivationsLimit = 0,
                LicenseKeyDuration = new()
                {
                    Count = 0,
                    Interval = Subscriptions::TimeInterval.Day,
                },
                Name = "name",
                PricingMode = PricingMode.ByCurrency,
                ProductCollectionID = "product_collection_id",
                ReceiptNote = "receipt_note",
                STAINLESS_FIXME_IsArchived = true,
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void ProductUpdatedValidationWorks()
    {
        UnwrapWebhookEvent value = new ProductUpdatedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditEntitlements =
                [
                    new()
                    {
                        ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        AutoTopUp = new()
                        {
                            Enabled = true,
                            Credits = "credits",
                            MaxRefillsPerPeriod = 0,
                            Threshold = "threshold",
                        },
                        CreditEntitlementID = "credit_entitlement_id",
                        CreditEntitlementName = "credit_entitlement_name",
                        CreditEntitlementUnit = "credit_entitlement_unit",
                        CreditsAmount = "credits_amount",
                        ExpiresAtRenewal = true,
                        OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                        OverageEnabled = true,
                        ProrationBehavior = CbbProrationBehavior.Prorate,
                        RolloverEnabled = true,
                        TrialCreditsExpireAfterTrial = true,
                        Currency = Currency.Aed,
                        ExpiresAfterDays = 0,
                        LowBalanceThresholdPercent = 0,
                        MaxRolloverCount = 0,
                        OverageLimit = "overage_limit",
                        PricePerUnit = "price_per_unit",
                        RolloverPercentage = 0,
                        RolloverTimeframeCount = 0,
                        RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                        TrialCredits = "trial_credits",
                    },
                ],
                Entitlements =
                [
                    new()
                    {
                        ID = "id",
                        IntegrationConfig = new IntegrationConfigResponseFeatureFlagConfig()
                        {
                            FeatureID = "feature_id",
                            FeatureType = FeatureType.Boolean,
                        },
                        IntegrationType = EntitlementIntegrationType.Discord,
                        Name = "name",
                        Description = "description",
                    },
                ],
                IsRecurring = true,
                LicenseKeyEnabled = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                Price = new OneTimePrice()
                {
                    Currency = Currency.Aed,
                    PriceValue = 0,
                    Discount = 0,
                    DiscountBps = 0,
                    PayWhatYouWant = true,
                    PurchasingPowerParity = true,
                    SuggestedPrice = 0,
                    TaxInclusive = true,
                },
                ProductID = "product_id",
                TaxCategory = TaxCategory.DigitalProducts,
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Addons = ["string"],
                Description = "description",
                DigitalProductDelivery = new()
                {
                    Files =
                    [
                        new()
                        {
                            DownloadUrl = "download_url",
                            ExpiresIn = 0,
                            FileID = "file_id",
                            Filename = "filename",
                            ContentType = "content_type",
                            FileSize = 0,
                        },
                    ],
                    ExternalUrl = "external_url",
                    Instructions = "instructions",
                },
                Image = "image",
                LicenseKeyActivationMessage = "license_key_activation_message",
                LicenseKeyActivationsLimit = 0,
                LicenseKeyDuration = new()
                {
                    Count = 0,
                    Interval = Subscriptions::TimeInterval.Day,
                },
                Name = "name",
                PricingMode = PricingMode.ByCurrency,
                ProductCollectionID = "product_collection_id",
                ReceiptNote = "receipt_note",
                STAINLESS_FIXME_IsArchived = true,
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void RefundFailedValidationWorks()
    {
        UnwrapWebhookEvent value = new RefundFailedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Customer = new()
                {
                    CustomerID = "customer_id",
                    Email = "email",
                    Name = "name",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    PhoneNumber = "phone_number",
                },
                IsPartial = true,
                IsRefundedByEthoca = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PaymentID = "payment_id",
                RefundID = "refund_id",
                Status = Refunds::RefundStatus.Succeeded,
                Amount = 0,
                Currency = Currency.Aed,
                Fee = new() { Amount = 0, Currency = Currency.Aed },
                NetworkReference = "network_reference",
                NetworkReferenceType = Refunds::RefundNetworkReferenceType.AcquirerReferenceNumber,
                NetworkReferenceUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Reason = "reason",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void RefundSucceededValidationWorks()
    {
        UnwrapWebhookEvent value = new RefundSucceededWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Customer = new()
                {
                    CustomerID = "customer_id",
                    Email = "email",
                    Name = "name",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    PhoneNumber = "phone_number",
                },
                IsPartial = true,
                IsRefundedByEthoca = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PaymentID = "payment_id",
                RefundID = "refund_id",
                Status = Refunds::RefundStatus.Succeeded,
                Amount = 0,
                Currency = Currency.Aed,
                Fee = new() { Amount = 0, Currency = Currency.Aed },
                NetworkReference = "network_reference",
                NetworkReferenceType = Refunds::RefundNetworkReferenceType.AcquirerReferenceNumber,
                NetworkReferenceUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Reason = "reason",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void SubscriptionActiveValidationWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionActiveWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                Billing = new()
                {
                    Country = CountryCode.Af,
                    City = "city",
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                BillingMode = Subscriptions::BillingMode.Normal,
                BrandID = "brand_id",
                CancelAtNextBillingDate = true,
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditEntitlementCart =
                [
                    new()
                    {
                        AutoTopUp = new()
                        {
                            Enabled = true,
                            Credits = "credits",
                            MaxRefillsPerPeriod = 0,
                            Threshold = "threshold",
                        },
                        CreditEntitlementID = "credit_entitlement_id",
                        CreditEntitlementName = "credit_entitlement_name",
                        CreditsAmount = "credits_amount",
                        ExpiresAtRenewal = true,
                        OverageBalance = "overage_balance",
                        OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                        OverageEnabled = true,
                        ProductID = "product_id",
                        RemainingBalance = "remaining_balance",
                        RolloverEnabled = true,
                        Unit = "unit",
                        AutoTopUpPaused = true,
                        AutoTopUpRefillsThisPeriod = 0,
                        ExpiresAfterDays = 0,
                        LowBalanceThresholdPercent = 0,
                        MaxRolloverCount = 0,
                        OverageLimit = "overage_limit",
                        RolloverPercentage = 0,
                        RolloverTimeframeCount = 0,
                        RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                    },
                ],
                Currency = Currency.Aed,
                Customer = new()
                {
                    CustomerID = "customer_id",
                    Email = "email",
                    Name = "name",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    PhoneNumber = "phone_number",
                },
                HasPaymentMethod = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                MeterCreditEntitlementCart =
                [
                    new()
                    {
                        CreditEntitlementID = "credit_entitlement_id",
                        MeterID = "meter_id",
                        MeterName = "meter_name",
                        MeterUnitsPerCredit = "meter_units_per_credit",
                        ProductID = "product_id",
                    },
                ],
                Meters =
                [
                    new()
                    {
                        Currency = Currency.Aed,
                        FreeThreshold = 0,
                        MeasurementUnit = "measurement_unit",
                        MeterID = "meter_id",
                        Name = "name",
                        Description = "description",
                        PricePerUnit = "10.50",
                    },
                ],
                NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                OnDemand = true,
                PauseAtNextBillingDate = true,
                PaymentFrequencyCount = 0,
                PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                PreviousBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ProductID = "product_id",
                Quantity = 0,
                RecurringPreTaxAmount = 0,
                Status = Subscriptions::SubscriptionStatus.Pending,
                SubscriptionID = "subscription_id",
                SubscriptionPeriodCount = 0,
                SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
                TaxInclusive = true,
                TrialPeriodDays = 0,
                TrialType = Subscriptions::TrialType.None,
                CancellationComment = "cancellation_comment",
                CancellationFeedback = Subscriptions::CancellationFeedback.TooExpensive,
                CancelledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CancelledBy = new()
                {
                    ActorType = Subscriptions::ActorType.Customer,
                    Email = "email",
                    Name = "name",
                },
                CollectionMethod = InvoiceCollectionMethod.AutoCharge,
                CustomFieldResponses = [new() { Key = "key", Value = "value" }],
                CustomerBusinessName = "customer_business_name",
                DiscountCyclesRemaining = 0,
                DiscountID = "discount_id",
                Discounts =
                [
                    new()
                    {
                        Amount = 0,
                        BusinessID = "business_id",
                        Code = "code",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        DiscountID = "discount_id",
                        Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                        Position = 0,
                        PreserveOnPlanChange = true,
                        RestrictedTo = ["string"],
                        TimesUsed = 0,
                        Type = DiscountType.Flat,
                        CyclesRemaining = 0,
                        ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Name = "name",
                        SubscriptionCycles = 0,
                        UsageLimit = 0,
                    },
                ],
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PausedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentMethodID = "payment_method_id",
                PaymentTermsDays = 0,
                ResumesAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ScheduledChange = new()
                {
                    ID = "id",
                    Addons =
                    [
                        new()
                        {
                            AddonID = "addon_id",
                            Name = "name",
                            Quantity = 0,
                        },
                    ],
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PaymentFrequencyCount = 1,
                    PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                    ProductID = "product_id",
                    Quantity = 0,
                    RecurringPreTaxAmount = 70797,
                    TaxInclusive = false,
                    ProductDescription = "product_description",
                    ProductName = "product_name",
                },
                TaxID = "tax_id",
                TrialAmount = 0,
                TrialEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                TrialStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                UsageThresholdAmount = 0,
                UsageThresholdFailureAction = Subscriptions::UsageThresholdFailureAction.Hold,
                STAINLESS_FIXME_PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_PaymentID = "payment_id",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void SubscriptionCancelledValidationWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionCancelledWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                Billing = new()
                {
                    Country = CountryCode.Af,
                    City = "city",
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                BillingMode = Subscriptions::BillingMode.Normal,
                BrandID = "brand_id",
                CancelAtNextBillingDate = true,
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditEntitlementCart =
                [
                    new()
                    {
                        AutoTopUp = new()
                        {
                            Enabled = true,
                            Credits = "credits",
                            MaxRefillsPerPeriod = 0,
                            Threshold = "threshold",
                        },
                        CreditEntitlementID = "credit_entitlement_id",
                        CreditEntitlementName = "credit_entitlement_name",
                        CreditsAmount = "credits_amount",
                        ExpiresAtRenewal = true,
                        OverageBalance = "overage_balance",
                        OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                        OverageEnabled = true,
                        ProductID = "product_id",
                        RemainingBalance = "remaining_balance",
                        RolloverEnabled = true,
                        Unit = "unit",
                        AutoTopUpPaused = true,
                        AutoTopUpRefillsThisPeriod = 0,
                        ExpiresAfterDays = 0,
                        LowBalanceThresholdPercent = 0,
                        MaxRolloverCount = 0,
                        OverageLimit = "overage_limit",
                        RolloverPercentage = 0,
                        RolloverTimeframeCount = 0,
                        RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                    },
                ],
                Currency = Currency.Aed,
                Customer = new()
                {
                    CustomerID = "customer_id",
                    Email = "email",
                    Name = "name",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    PhoneNumber = "phone_number",
                },
                HasPaymentMethod = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                MeterCreditEntitlementCart =
                [
                    new()
                    {
                        CreditEntitlementID = "credit_entitlement_id",
                        MeterID = "meter_id",
                        MeterName = "meter_name",
                        MeterUnitsPerCredit = "meter_units_per_credit",
                        ProductID = "product_id",
                    },
                ],
                Meters =
                [
                    new()
                    {
                        Currency = Currency.Aed,
                        FreeThreshold = 0,
                        MeasurementUnit = "measurement_unit",
                        MeterID = "meter_id",
                        Name = "name",
                        Description = "description",
                        PricePerUnit = "10.50",
                    },
                ],
                NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                OnDemand = true,
                PauseAtNextBillingDate = true,
                PaymentFrequencyCount = 0,
                PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                PreviousBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ProductID = "product_id",
                Quantity = 0,
                RecurringPreTaxAmount = 0,
                Status = Subscriptions::SubscriptionStatus.Pending,
                SubscriptionID = "subscription_id",
                SubscriptionPeriodCount = 0,
                SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
                TaxInclusive = true,
                TrialPeriodDays = 0,
                TrialType = Subscriptions::TrialType.None,
                CancellationComment = "cancellation_comment",
                CancellationFeedback = Subscriptions::CancellationFeedback.TooExpensive,
                CancelledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CancelledBy = new()
                {
                    ActorType = Subscriptions::ActorType.Customer,
                    Email = "email",
                    Name = "name",
                },
                CollectionMethod = InvoiceCollectionMethod.AutoCharge,
                CustomFieldResponses = [new() { Key = "key", Value = "value" }],
                CustomerBusinessName = "customer_business_name",
                DiscountCyclesRemaining = 0,
                DiscountID = "discount_id",
                Discounts =
                [
                    new()
                    {
                        Amount = 0,
                        BusinessID = "business_id",
                        Code = "code",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        DiscountID = "discount_id",
                        Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                        Position = 0,
                        PreserveOnPlanChange = true,
                        RestrictedTo = ["string"],
                        TimesUsed = 0,
                        Type = DiscountType.Flat,
                        CyclesRemaining = 0,
                        ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Name = "name",
                        SubscriptionCycles = 0,
                        UsageLimit = 0,
                    },
                ],
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PausedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentMethodID = "payment_method_id",
                PaymentTermsDays = 0,
                ResumesAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ScheduledChange = new()
                {
                    ID = "id",
                    Addons =
                    [
                        new()
                        {
                            AddonID = "addon_id",
                            Name = "name",
                            Quantity = 0,
                        },
                    ],
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PaymentFrequencyCount = 1,
                    PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                    ProductID = "product_id",
                    Quantity = 0,
                    RecurringPreTaxAmount = 70797,
                    TaxInclusive = false,
                    ProductDescription = "product_description",
                    ProductName = "product_name",
                },
                TaxID = "tax_id",
                TrialAmount = 0,
                TrialEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                TrialStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                UsageThresholdAmount = 0,
                UsageThresholdFailureAction = Subscriptions::UsageThresholdFailureAction.Hold,
                STAINLESS_FIXME_PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_PaymentID = "payment_id",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void SubscriptionExpiredValidationWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionExpiredWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                Billing = new()
                {
                    Country = CountryCode.Af,
                    City = "city",
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                BillingMode = Subscriptions::BillingMode.Normal,
                BrandID = "brand_id",
                CancelAtNextBillingDate = true,
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditEntitlementCart =
                [
                    new()
                    {
                        AutoTopUp = new()
                        {
                            Enabled = true,
                            Credits = "credits",
                            MaxRefillsPerPeriod = 0,
                            Threshold = "threshold",
                        },
                        CreditEntitlementID = "credit_entitlement_id",
                        CreditEntitlementName = "credit_entitlement_name",
                        CreditsAmount = "credits_amount",
                        ExpiresAtRenewal = true,
                        OverageBalance = "overage_balance",
                        OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                        OverageEnabled = true,
                        ProductID = "product_id",
                        RemainingBalance = "remaining_balance",
                        RolloverEnabled = true,
                        Unit = "unit",
                        AutoTopUpPaused = true,
                        AutoTopUpRefillsThisPeriod = 0,
                        ExpiresAfterDays = 0,
                        LowBalanceThresholdPercent = 0,
                        MaxRolloverCount = 0,
                        OverageLimit = "overage_limit",
                        RolloverPercentage = 0,
                        RolloverTimeframeCount = 0,
                        RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                    },
                ],
                Currency = Currency.Aed,
                Customer = new()
                {
                    CustomerID = "customer_id",
                    Email = "email",
                    Name = "name",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    PhoneNumber = "phone_number",
                },
                HasPaymentMethod = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                MeterCreditEntitlementCart =
                [
                    new()
                    {
                        CreditEntitlementID = "credit_entitlement_id",
                        MeterID = "meter_id",
                        MeterName = "meter_name",
                        MeterUnitsPerCredit = "meter_units_per_credit",
                        ProductID = "product_id",
                    },
                ],
                Meters =
                [
                    new()
                    {
                        Currency = Currency.Aed,
                        FreeThreshold = 0,
                        MeasurementUnit = "measurement_unit",
                        MeterID = "meter_id",
                        Name = "name",
                        Description = "description",
                        PricePerUnit = "10.50",
                    },
                ],
                NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                OnDemand = true,
                PauseAtNextBillingDate = true,
                PaymentFrequencyCount = 0,
                PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                PreviousBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ProductID = "product_id",
                Quantity = 0,
                RecurringPreTaxAmount = 0,
                Status = Subscriptions::SubscriptionStatus.Pending,
                SubscriptionID = "subscription_id",
                SubscriptionPeriodCount = 0,
                SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
                TaxInclusive = true,
                TrialPeriodDays = 0,
                TrialType = Subscriptions::TrialType.None,
                CancellationComment = "cancellation_comment",
                CancellationFeedback = Subscriptions::CancellationFeedback.TooExpensive,
                CancelledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CancelledBy = new()
                {
                    ActorType = Subscriptions::ActorType.Customer,
                    Email = "email",
                    Name = "name",
                },
                CollectionMethod = InvoiceCollectionMethod.AutoCharge,
                CustomFieldResponses = [new() { Key = "key", Value = "value" }],
                CustomerBusinessName = "customer_business_name",
                DiscountCyclesRemaining = 0,
                DiscountID = "discount_id",
                Discounts =
                [
                    new()
                    {
                        Amount = 0,
                        BusinessID = "business_id",
                        Code = "code",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        DiscountID = "discount_id",
                        Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                        Position = 0,
                        PreserveOnPlanChange = true,
                        RestrictedTo = ["string"],
                        TimesUsed = 0,
                        Type = DiscountType.Flat,
                        CyclesRemaining = 0,
                        ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Name = "name",
                        SubscriptionCycles = 0,
                        UsageLimit = 0,
                    },
                ],
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PausedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentMethodID = "payment_method_id",
                PaymentTermsDays = 0,
                ResumesAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ScheduledChange = new()
                {
                    ID = "id",
                    Addons =
                    [
                        new()
                        {
                            AddonID = "addon_id",
                            Name = "name",
                            Quantity = 0,
                        },
                    ],
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PaymentFrequencyCount = 1,
                    PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                    ProductID = "product_id",
                    Quantity = 0,
                    RecurringPreTaxAmount = 70797,
                    TaxInclusive = false,
                    ProductDescription = "product_description",
                    ProductName = "product_name",
                },
                TaxID = "tax_id",
                TrialAmount = 0,
                TrialEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                TrialStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                UsageThresholdAmount = 0,
                UsageThresholdFailureAction = Subscriptions::UsageThresholdFailureAction.Hold,
                STAINLESS_FIXME_PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_PaymentID = "payment_id",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void SubscriptionFailedValidationWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionFailedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                Billing = new()
                {
                    Country = CountryCode.Af,
                    City = "city",
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                BillingMode = Subscriptions::BillingMode.Normal,
                BrandID = "brand_id",
                CancelAtNextBillingDate = true,
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditEntitlementCart =
                [
                    new()
                    {
                        AutoTopUp = new()
                        {
                            Enabled = true,
                            Credits = "credits",
                            MaxRefillsPerPeriod = 0,
                            Threshold = "threshold",
                        },
                        CreditEntitlementID = "credit_entitlement_id",
                        CreditEntitlementName = "credit_entitlement_name",
                        CreditsAmount = "credits_amount",
                        ExpiresAtRenewal = true,
                        OverageBalance = "overage_balance",
                        OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                        OverageEnabled = true,
                        ProductID = "product_id",
                        RemainingBalance = "remaining_balance",
                        RolloverEnabled = true,
                        Unit = "unit",
                        AutoTopUpPaused = true,
                        AutoTopUpRefillsThisPeriod = 0,
                        ExpiresAfterDays = 0,
                        LowBalanceThresholdPercent = 0,
                        MaxRolloverCount = 0,
                        OverageLimit = "overage_limit",
                        RolloverPercentage = 0,
                        RolloverTimeframeCount = 0,
                        RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                    },
                ],
                Currency = Currency.Aed,
                Customer = new()
                {
                    CustomerID = "customer_id",
                    Email = "email",
                    Name = "name",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    PhoneNumber = "phone_number",
                },
                HasPaymentMethod = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                MeterCreditEntitlementCart =
                [
                    new()
                    {
                        CreditEntitlementID = "credit_entitlement_id",
                        MeterID = "meter_id",
                        MeterName = "meter_name",
                        MeterUnitsPerCredit = "meter_units_per_credit",
                        ProductID = "product_id",
                    },
                ],
                Meters =
                [
                    new()
                    {
                        Currency = Currency.Aed,
                        FreeThreshold = 0,
                        MeasurementUnit = "measurement_unit",
                        MeterID = "meter_id",
                        Name = "name",
                        Description = "description",
                        PricePerUnit = "10.50",
                    },
                ],
                NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                OnDemand = true,
                PauseAtNextBillingDate = true,
                PaymentFrequencyCount = 0,
                PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                PreviousBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ProductID = "product_id",
                Quantity = 0,
                RecurringPreTaxAmount = 0,
                Status = Subscriptions::SubscriptionStatus.Pending,
                SubscriptionID = "subscription_id",
                SubscriptionPeriodCount = 0,
                SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
                TaxInclusive = true,
                TrialPeriodDays = 0,
                TrialType = Subscriptions::TrialType.None,
                CancellationComment = "cancellation_comment",
                CancellationFeedback = Subscriptions::CancellationFeedback.TooExpensive,
                CancelledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CancelledBy = new()
                {
                    ActorType = Subscriptions::ActorType.Customer,
                    Email = "email",
                    Name = "name",
                },
                CollectionMethod = InvoiceCollectionMethod.AutoCharge,
                CustomFieldResponses = [new() { Key = "key", Value = "value" }],
                CustomerBusinessName = "customer_business_name",
                DiscountCyclesRemaining = 0,
                DiscountID = "discount_id",
                Discounts =
                [
                    new()
                    {
                        Amount = 0,
                        BusinessID = "business_id",
                        Code = "code",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        DiscountID = "discount_id",
                        Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                        Position = 0,
                        PreserveOnPlanChange = true,
                        RestrictedTo = ["string"],
                        TimesUsed = 0,
                        Type = DiscountType.Flat,
                        CyclesRemaining = 0,
                        ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Name = "name",
                        SubscriptionCycles = 0,
                        UsageLimit = 0,
                    },
                ],
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PausedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentMethodID = "payment_method_id",
                PaymentTermsDays = 0,
                ResumesAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ScheduledChange = new()
                {
                    ID = "id",
                    Addons =
                    [
                        new()
                        {
                            AddonID = "addon_id",
                            Name = "name",
                            Quantity = 0,
                        },
                    ],
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PaymentFrequencyCount = 1,
                    PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                    ProductID = "product_id",
                    Quantity = 0,
                    RecurringPreTaxAmount = 70797,
                    TaxInclusive = false,
                    ProductDescription = "product_description",
                    ProductName = "product_name",
                },
                TaxID = "tax_id",
                TrialAmount = 0,
                TrialEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                TrialStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                UsageThresholdAmount = 0,
                UsageThresholdFailureAction = Subscriptions::UsageThresholdFailureAction.Hold,
                STAINLESS_FIXME_PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_PaymentID = "payment_id",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void SubscriptionOnHoldValidationWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionOnHoldWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                Billing = new()
                {
                    Country = CountryCode.Af,
                    City = "city",
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                BillingMode = Subscriptions::BillingMode.Normal,
                BrandID = "brand_id",
                CancelAtNextBillingDate = true,
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditEntitlementCart =
                [
                    new()
                    {
                        AutoTopUp = new()
                        {
                            Enabled = true,
                            Credits = "credits",
                            MaxRefillsPerPeriod = 0,
                            Threshold = "threshold",
                        },
                        CreditEntitlementID = "credit_entitlement_id",
                        CreditEntitlementName = "credit_entitlement_name",
                        CreditsAmount = "credits_amount",
                        ExpiresAtRenewal = true,
                        OverageBalance = "overage_balance",
                        OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                        OverageEnabled = true,
                        ProductID = "product_id",
                        RemainingBalance = "remaining_balance",
                        RolloverEnabled = true,
                        Unit = "unit",
                        AutoTopUpPaused = true,
                        AutoTopUpRefillsThisPeriod = 0,
                        ExpiresAfterDays = 0,
                        LowBalanceThresholdPercent = 0,
                        MaxRolloverCount = 0,
                        OverageLimit = "overage_limit",
                        RolloverPercentage = 0,
                        RolloverTimeframeCount = 0,
                        RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                    },
                ],
                Currency = Currency.Aed,
                Customer = new()
                {
                    CustomerID = "customer_id",
                    Email = "email",
                    Name = "name",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    PhoneNumber = "phone_number",
                },
                HasPaymentMethod = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                MeterCreditEntitlementCart =
                [
                    new()
                    {
                        CreditEntitlementID = "credit_entitlement_id",
                        MeterID = "meter_id",
                        MeterName = "meter_name",
                        MeterUnitsPerCredit = "meter_units_per_credit",
                        ProductID = "product_id",
                    },
                ],
                Meters =
                [
                    new()
                    {
                        Currency = Currency.Aed,
                        FreeThreshold = 0,
                        MeasurementUnit = "measurement_unit",
                        MeterID = "meter_id",
                        Name = "name",
                        Description = "description",
                        PricePerUnit = "10.50",
                    },
                ],
                NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                OnDemand = true,
                PauseAtNextBillingDate = true,
                PaymentFrequencyCount = 0,
                PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                PreviousBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ProductID = "product_id",
                Quantity = 0,
                RecurringPreTaxAmount = 0,
                Status = Subscriptions::SubscriptionStatus.Pending,
                SubscriptionID = "subscription_id",
                SubscriptionPeriodCount = 0,
                SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
                TaxInclusive = true,
                TrialPeriodDays = 0,
                TrialType = Subscriptions::TrialType.None,
                CancellationComment = "cancellation_comment",
                CancellationFeedback = Subscriptions::CancellationFeedback.TooExpensive,
                CancelledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CancelledBy = new()
                {
                    ActorType = Subscriptions::ActorType.Customer,
                    Email = "email",
                    Name = "name",
                },
                CollectionMethod = InvoiceCollectionMethod.AutoCharge,
                CustomFieldResponses = [new() { Key = "key", Value = "value" }],
                CustomerBusinessName = "customer_business_name",
                DiscountCyclesRemaining = 0,
                DiscountID = "discount_id",
                Discounts =
                [
                    new()
                    {
                        Amount = 0,
                        BusinessID = "business_id",
                        Code = "code",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        DiscountID = "discount_id",
                        Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                        Position = 0,
                        PreserveOnPlanChange = true,
                        RestrictedTo = ["string"],
                        TimesUsed = 0,
                        Type = DiscountType.Flat,
                        CyclesRemaining = 0,
                        ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Name = "name",
                        SubscriptionCycles = 0,
                        UsageLimit = 0,
                    },
                ],
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PausedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentMethodID = "payment_method_id",
                PaymentTermsDays = 0,
                ResumesAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ScheduledChange = new()
                {
                    ID = "id",
                    Addons =
                    [
                        new()
                        {
                            AddonID = "addon_id",
                            Name = "name",
                            Quantity = 0,
                        },
                    ],
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PaymentFrequencyCount = 1,
                    PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                    ProductID = "product_id",
                    Quantity = 0,
                    RecurringPreTaxAmount = 70797,
                    TaxInclusive = false,
                    ProductDescription = "product_description",
                    ProductName = "product_name",
                },
                TaxID = "tax_id",
                TrialAmount = 0,
                TrialEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                TrialStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                UsageThresholdAmount = 0,
                UsageThresholdFailureAction = Subscriptions::UsageThresholdFailureAction.Hold,
                STAINLESS_FIXME_PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_PaymentID = "payment_id",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void SubscriptionPastDueValidationWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionPastDueWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                Billing = new()
                {
                    Country = CountryCode.Af,
                    City = "city",
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                BillingMode = Subscriptions::BillingMode.Normal,
                BrandID = "brand_id",
                CancelAtNextBillingDate = true,
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditEntitlementCart =
                [
                    new()
                    {
                        AutoTopUp = new()
                        {
                            Enabled = true,
                            Credits = "credits",
                            MaxRefillsPerPeriod = 0,
                            Threshold = "threshold",
                        },
                        CreditEntitlementID = "credit_entitlement_id",
                        CreditEntitlementName = "credit_entitlement_name",
                        CreditsAmount = "credits_amount",
                        ExpiresAtRenewal = true,
                        OverageBalance = "overage_balance",
                        OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                        OverageEnabled = true,
                        ProductID = "product_id",
                        RemainingBalance = "remaining_balance",
                        RolloverEnabled = true,
                        Unit = "unit",
                        AutoTopUpPaused = true,
                        AutoTopUpRefillsThisPeriod = 0,
                        ExpiresAfterDays = 0,
                        LowBalanceThresholdPercent = 0,
                        MaxRolloverCount = 0,
                        OverageLimit = "overage_limit",
                        RolloverPercentage = 0,
                        RolloverTimeframeCount = 0,
                        RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                    },
                ],
                Currency = Currency.Aed,
                Customer = new()
                {
                    CustomerID = "customer_id",
                    Email = "email",
                    Name = "name",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    PhoneNumber = "phone_number",
                },
                HasPaymentMethod = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                MeterCreditEntitlementCart =
                [
                    new()
                    {
                        CreditEntitlementID = "credit_entitlement_id",
                        MeterID = "meter_id",
                        MeterName = "meter_name",
                        MeterUnitsPerCredit = "meter_units_per_credit",
                        ProductID = "product_id",
                    },
                ],
                Meters =
                [
                    new()
                    {
                        Currency = Currency.Aed,
                        FreeThreshold = 0,
                        MeasurementUnit = "measurement_unit",
                        MeterID = "meter_id",
                        Name = "name",
                        Description = "description",
                        PricePerUnit = "10.50",
                    },
                ],
                NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                OnDemand = true,
                PauseAtNextBillingDate = true,
                PaymentFrequencyCount = 0,
                PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                PreviousBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ProductID = "product_id",
                Quantity = 0,
                RecurringPreTaxAmount = 0,
                Status = Subscriptions::SubscriptionStatus.Pending,
                SubscriptionID = "subscription_id",
                SubscriptionPeriodCount = 0,
                SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
                TaxInclusive = true,
                TrialPeriodDays = 0,
                TrialType = Subscriptions::TrialType.None,
                CancellationComment = "cancellation_comment",
                CancellationFeedback = Subscriptions::CancellationFeedback.TooExpensive,
                CancelledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CancelledBy = new()
                {
                    ActorType = Subscriptions::ActorType.Customer,
                    Email = "email",
                    Name = "name",
                },
                CollectionMethod = InvoiceCollectionMethod.AutoCharge,
                CustomFieldResponses = [new() { Key = "key", Value = "value" }],
                CustomerBusinessName = "customer_business_name",
                DiscountCyclesRemaining = 0,
                DiscountID = "discount_id",
                Discounts =
                [
                    new()
                    {
                        Amount = 0,
                        BusinessID = "business_id",
                        Code = "code",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        DiscountID = "discount_id",
                        Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                        Position = 0,
                        PreserveOnPlanChange = true,
                        RestrictedTo = ["string"],
                        TimesUsed = 0,
                        Type = DiscountType.Flat,
                        CyclesRemaining = 0,
                        ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Name = "name",
                        SubscriptionCycles = 0,
                        UsageLimit = 0,
                    },
                ],
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PausedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentMethodID = "payment_method_id",
                PaymentTermsDays = 0,
                ResumesAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ScheduledChange = new()
                {
                    ID = "id",
                    Addons =
                    [
                        new()
                        {
                            AddonID = "addon_id",
                            Name = "name",
                            Quantity = 0,
                        },
                    ],
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PaymentFrequencyCount = 1,
                    PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                    ProductID = "product_id",
                    Quantity = 0,
                    RecurringPreTaxAmount = 70797,
                    TaxInclusive = false,
                    ProductDescription = "product_description",
                    ProductName = "product_name",
                },
                TaxID = "tax_id",
                TrialAmount = 0,
                TrialEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                TrialStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                UsageThresholdAmount = 0,
                UsageThresholdFailureAction = Subscriptions::UsageThresholdFailureAction.Hold,
                STAINLESS_FIXME_PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_PaymentID = "payment_id",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void SubscriptionPausedValidationWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionPausedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                Billing = new()
                {
                    Country = CountryCode.Af,
                    City = "city",
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                BillingMode = Subscriptions::BillingMode.Normal,
                BrandID = "brand_id",
                CancelAtNextBillingDate = true,
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditEntitlementCart =
                [
                    new()
                    {
                        AutoTopUp = new()
                        {
                            Enabled = true,
                            Credits = "credits",
                            MaxRefillsPerPeriod = 0,
                            Threshold = "threshold",
                        },
                        CreditEntitlementID = "credit_entitlement_id",
                        CreditEntitlementName = "credit_entitlement_name",
                        CreditsAmount = "credits_amount",
                        ExpiresAtRenewal = true,
                        OverageBalance = "overage_balance",
                        OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                        OverageEnabled = true,
                        ProductID = "product_id",
                        RemainingBalance = "remaining_balance",
                        RolloverEnabled = true,
                        Unit = "unit",
                        AutoTopUpPaused = true,
                        AutoTopUpRefillsThisPeriod = 0,
                        ExpiresAfterDays = 0,
                        LowBalanceThresholdPercent = 0,
                        MaxRolloverCount = 0,
                        OverageLimit = "overage_limit",
                        RolloverPercentage = 0,
                        RolloverTimeframeCount = 0,
                        RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                    },
                ],
                Currency = Currency.Aed,
                Customer = new()
                {
                    CustomerID = "customer_id",
                    Email = "email",
                    Name = "name",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    PhoneNumber = "phone_number",
                },
                HasPaymentMethod = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                MeterCreditEntitlementCart =
                [
                    new()
                    {
                        CreditEntitlementID = "credit_entitlement_id",
                        MeterID = "meter_id",
                        MeterName = "meter_name",
                        MeterUnitsPerCredit = "meter_units_per_credit",
                        ProductID = "product_id",
                    },
                ],
                Meters =
                [
                    new()
                    {
                        Currency = Currency.Aed,
                        FreeThreshold = 0,
                        MeasurementUnit = "measurement_unit",
                        MeterID = "meter_id",
                        Name = "name",
                        Description = "description",
                        PricePerUnit = "10.50",
                    },
                ],
                NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                OnDemand = true,
                PauseAtNextBillingDate = true,
                PaymentFrequencyCount = 0,
                PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                PreviousBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ProductID = "product_id",
                Quantity = 0,
                RecurringPreTaxAmount = 0,
                Status = Subscriptions::SubscriptionStatus.Pending,
                SubscriptionID = "subscription_id",
                SubscriptionPeriodCount = 0,
                SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
                TaxInclusive = true,
                TrialPeriodDays = 0,
                TrialType = Subscriptions::TrialType.None,
                CancellationComment = "cancellation_comment",
                CancellationFeedback = Subscriptions::CancellationFeedback.TooExpensive,
                CancelledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CancelledBy = new()
                {
                    ActorType = Subscriptions::ActorType.Customer,
                    Email = "email",
                    Name = "name",
                },
                CollectionMethod = InvoiceCollectionMethod.AutoCharge,
                CustomFieldResponses = [new() { Key = "key", Value = "value" }],
                CustomerBusinessName = "customer_business_name",
                DiscountCyclesRemaining = 0,
                DiscountID = "discount_id",
                Discounts =
                [
                    new()
                    {
                        Amount = 0,
                        BusinessID = "business_id",
                        Code = "code",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        DiscountID = "discount_id",
                        Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                        Position = 0,
                        PreserveOnPlanChange = true,
                        RestrictedTo = ["string"],
                        TimesUsed = 0,
                        Type = DiscountType.Flat,
                        CyclesRemaining = 0,
                        ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Name = "name",
                        SubscriptionCycles = 0,
                        UsageLimit = 0,
                    },
                ],
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PausedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentMethodID = "payment_method_id",
                PaymentTermsDays = 0,
                ResumesAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ScheduledChange = new()
                {
                    ID = "id",
                    Addons =
                    [
                        new()
                        {
                            AddonID = "addon_id",
                            Name = "name",
                            Quantity = 0,
                        },
                    ],
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PaymentFrequencyCount = 1,
                    PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                    ProductID = "product_id",
                    Quantity = 0,
                    RecurringPreTaxAmount = 70797,
                    TaxInclusive = false,
                    ProductDescription = "product_description",
                    ProductName = "product_name",
                },
                TaxID = "tax_id",
                TrialAmount = 0,
                TrialEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                TrialStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                UsageThresholdAmount = 0,
                UsageThresholdFailureAction = Subscriptions::UsageThresholdFailureAction.Hold,
                STAINLESS_FIXME_PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_PaymentID = "payment_id",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void SubscriptionPaymentMethodInactiveValidationWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionPaymentMethodInactiveWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                Billing = new()
                {
                    Country = CountryCode.Af,
                    City = "city",
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                BillingMode = Subscriptions::BillingMode.Normal,
                BrandID = "brand_id",
                CancelAtNextBillingDate = true,
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditEntitlementCart =
                [
                    new()
                    {
                        AutoTopUp = new()
                        {
                            Enabled = true,
                            Credits = "credits",
                            MaxRefillsPerPeriod = 0,
                            Threshold = "threshold",
                        },
                        CreditEntitlementID = "credit_entitlement_id",
                        CreditEntitlementName = "credit_entitlement_name",
                        CreditsAmount = "credits_amount",
                        ExpiresAtRenewal = true,
                        OverageBalance = "overage_balance",
                        OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                        OverageEnabled = true,
                        ProductID = "product_id",
                        RemainingBalance = "remaining_balance",
                        RolloverEnabled = true,
                        Unit = "unit",
                        AutoTopUpPaused = true,
                        AutoTopUpRefillsThisPeriod = 0,
                        ExpiresAfterDays = 0,
                        LowBalanceThresholdPercent = 0,
                        MaxRolloverCount = 0,
                        OverageLimit = "overage_limit",
                        RolloverPercentage = 0,
                        RolloverTimeframeCount = 0,
                        RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                    },
                ],
                Currency = Currency.Aed,
                Customer = new()
                {
                    CustomerID = "customer_id",
                    Email = "email",
                    Name = "name",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    PhoneNumber = "phone_number",
                },
                HasPaymentMethod = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                MeterCreditEntitlementCart =
                [
                    new()
                    {
                        CreditEntitlementID = "credit_entitlement_id",
                        MeterID = "meter_id",
                        MeterName = "meter_name",
                        MeterUnitsPerCredit = "meter_units_per_credit",
                        ProductID = "product_id",
                    },
                ],
                Meters =
                [
                    new()
                    {
                        Currency = Currency.Aed,
                        FreeThreshold = 0,
                        MeasurementUnit = "measurement_unit",
                        MeterID = "meter_id",
                        Name = "name",
                        Description = "description",
                        PricePerUnit = "10.50",
                    },
                ],
                NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                OnDemand = true,
                PauseAtNextBillingDate = true,
                PaymentFrequencyCount = 0,
                PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                PreviousBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ProductID = "product_id",
                Quantity = 0,
                RecurringPreTaxAmount = 0,
                Status = Subscriptions::SubscriptionStatus.Pending,
                SubscriptionID = "subscription_id",
                SubscriptionPeriodCount = 0,
                SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
                TaxInclusive = true,
                TrialPeriodDays = 0,
                TrialType = Subscriptions::TrialType.None,
                CancellationComment = "cancellation_comment",
                CancellationFeedback = Subscriptions::CancellationFeedback.TooExpensive,
                CancelledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CancelledBy = new()
                {
                    ActorType = Subscriptions::ActorType.Customer,
                    Email = "email",
                    Name = "name",
                },
                CollectionMethod = InvoiceCollectionMethod.AutoCharge,
                CustomFieldResponses = [new() { Key = "key", Value = "value" }],
                CustomerBusinessName = "customer_business_name",
                DiscountCyclesRemaining = 0,
                DiscountID = "discount_id",
                Discounts =
                [
                    new()
                    {
                        Amount = 0,
                        BusinessID = "business_id",
                        Code = "code",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        DiscountID = "discount_id",
                        Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                        Position = 0,
                        PreserveOnPlanChange = true,
                        RestrictedTo = ["string"],
                        TimesUsed = 0,
                        Type = DiscountType.Flat,
                        CyclesRemaining = 0,
                        ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Name = "name",
                        SubscriptionCycles = 0,
                        UsageLimit = 0,
                    },
                ],
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PausedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentMethodID = "payment_method_id",
                PaymentTermsDays = 0,
                ResumesAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ScheduledChange = new()
                {
                    ID = "id",
                    Addons =
                    [
                        new()
                        {
                            AddonID = "addon_id",
                            Name = "name",
                            Quantity = 0,
                        },
                    ],
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PaymentFrequencyCount = 1,
                    PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                    ProductID = "product_id",
                    Quantity = 0,
                    RecurringPreTaxAmount = 70797,
                    TaxInclusive = false,
                    ProductDescription = "product_description",
                    ProductName = "product_name",
                },
                TaxID = "tax_id",
                TrialAmount = 0,
                TrialEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                TrialStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                UsageThresholdAmount = 0,
                UsageThresholdFailureAction = Subscriptions::UsageThresholdFailureAction.Hold,
                STAINLESS_FIXME_PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_PaymentID = "payment_id",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void SubscriptionPlanChangedValidationWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionPlanChangedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                Billing = new()
                {
                    Country = CountryCode.Af,
                    City = "city",
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                BillingMode = Subscriptions::BillingMode.Normal,
                BrandID = "brand_id",
                CancelAtNextBillingDate = true,
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditEntitlementCart =
                [
                    new()
                    {
                        AutoTopUp = new()
                        {
                            Enabled = true,
                            Credits = "credits",
                            MaxRefillsPerPeriod = 0,
                            Threshold = "threshold",
                        },
                        CreditEntitlementID = "credit_entitlement_id",
                        CreditEntitlementName = "credit_entitlement_name",
                        CreditsAmount = "credits_amount",
                        ExpiresAtRenewal = true,
                        OverageBalance = "overage_balance",
                        OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                        OverageEnabled = true,
                        ProductID = "product_id",
                        RemainingBalance = "remaining_balance",
                        RolloverEnabled = true,
                        Unit = "unit",
                        AutoTopUpPaused = true,
                        AutoTopUpRefillsThisPeriod = 0,
                        ExpiresAfterDays = 0,
                        LowBalanceThresholdPercent = 0,
                        MaxRolloverCount = 0,
                        OverageLimit = "overage_limit",
                        RolloverPercentage = 0,
                        RolloverTimeframeCount = 0,
                        RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                    },
                ],
                Currency = Currency.Aed,
                Customer = new()
                {
                    CustomerID = "customer_id",
                    Email = "email",
                    Name = "name",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    PhoneNumber = "phone_number",
                },
                HasPaymentMethod = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                MeterCreditEntitlementCart =
                [
                    new()
                    {
                        CreditEntitlementID = "credit_entitlement_id",
                        MeterID = "meter_id",
                        MeterName = "meter_name",
                        MeterUnitsPerCredit = "meter_units_per_credit",
                        ProductID = "product_id",
                    },
                ],
                Meters =
                [
                    new()
                    {
                        Currency = Currency.Aed,
                        FreeThreshold = 0,
                        MeasurementUnit = "measurement_unit",
                        MeterID = "meter_id",
                        Name = "name",
                        Description = "description",
                        PricePerUnit = "10.50",
                    },
                ],
                NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                OnDemand = true,
                PauseAtNextBillingDate = true,
                PaymentFrequencyCount = 0,
                PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                PreviousBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ProductID = "product_id",
                Quantity = 0,
                RecurringPreTaxAmount = 0,
                Status = Subscriptions::SubscriptionStatus.Pending,
                SubscriptionID = "subscription_id",
                SubscriptionPeriodCount = 0,
                SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
                TaxInclusive = true,
                TrialPeriodDays = 0,
                TrialType = Subscriptions::TrialType.None,
                CancellationComment = "cancellation_comment",
                CancellationFeedback = Subscriptions::CancellationFeedback.TooExpensive,
                CancelledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CancelledBy = new()
                {
                    ActorType = Subscriptions::ActorType.Customer,
                    Email = "email",
                    Name = "name",
                },
                CollectionMethod = InvoiceCollectionMethod.AutoCharge,
                CustomFieldResponses = [new() { Key = "key", Value = "value" }],
                CustomerBusinessName = "customer_business_name",
                DiscountCyclesRemaining = 0,
                DiscountID = "discount_id",
                Discounts =
                [
                    new()
                    {
                        Amount = 0,
                        BusinessID = "business_id",
                        Code = "code",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        DiscountID = "discount_id",
                        Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                        Position = 0,
                        PreserveOnPlanChange = true,
                        RestrictedTo = ["string"],
                        TimesUsed = 0,
                        Type = DiscountType.Flat,
                        CyclesRemaining = 0,
                        ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Name = "name",
                        SubscriptionCycles = 0,
                        UsageLimit = 0,
                    },
                ],
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PausedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentMethodID = "payment_method_id",
                PaymentTermsDays = 0,
                ResumesAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ScheduledChange = new()
                {
                    ID = "id",
                    Addons =
                    [
                        new()
                        {
                            AddonID = "addon_id",
                            Name = "name",
                            Quantity = 0,
                        },
                    ],
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PaymentFrequencyCount = 1,
                    PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                    ProductID = "product_id",
                    Quantity = 0,
                    RecurringPreTaxAmount = 70797,
                    TaxInclusive = false,
                    ProductDescription = "product_description",
                    ProductName = "product_name",
                },
                TaxID = "tax_id",
                TrialAmount = 0,
                TrialEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                TrialStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                UsageThresholdAmount = 0,
                UsageThresholdFailureAction = Subscriptions::UsageThresholdFailureAction.Hold,
                STAINLESS_FIXME_PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_PaymentID = "payment_id",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void SubscriptionReactivatedValidationWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionReactivatedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                Billing = new()
                {
                    Country = CountryCode.Af,
                    City = "city",
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                BillingMode = Subscriptions::BillingMode.Normal,
                BrandID = "brand_id",
                CancelAtNextBillingDate = true,
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditEntitlementCart =
                [
                    new()
                    {
                        AutoTopUp = new()
                        {
                            Enabled = true,
                            Credits = "credits",
                            MaxRefillsPerPeriod = 0,
                            Threshold = "threshold",
                        },
                        CreditEntitlementID = "credit_entitlement_id",
                        CreditEntitlementName = "credit_entitlement_name",
                        CreditsAmount = "credits_amount",
                        ExpiresAtRenewal = true,
                        OverageBalance = "overage_balance",
                        OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                        OverageEnabled = true,
                        ProductID = "product_id",
                        RemainingBalance = "remaining_balance",
                        RolloverEnabled = true,
                        Unit = "unit",
                        AutoTopUpPaused = true,
                        AutoTopUpRefillsThisPeriod = 0,
                        ExpiresAfterDays = 0,
                        LowBalanceThresholdPercent = 0,
                        MaxRolloverCount = 0,
                        OverageLimit = "overage_limit",
                        RolloverPercentage = 0,
                        RolloverTimeframeCount = 0,
                        RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                    },
                ],
                Currency = Currency.Aed,
                Customer = new()
                {
                    CustomerID = "customer_id",
                    Email = "email",
                    Name = "name",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    PhoneNumber = "phone_number",
                },
                HasPaymentMethod = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                MeterCreditEntitlementCart =
                [
                    new()
                    {
                        CreditEntitlementID = "credit_entitlement_id",
                        MeterID = "meter_id",
                        MeterName = "meter_name",
                        MeterUnitsPerCredit = "meter_units_per_credit",
                        ProductID = "product_id",
                    },
                ],
                Meters =
                [
                    new()
                    {
                        Currency = Currency.Aed,
                        FreeThreshold = 0,
                        MeasurementUnit = "measurement_unit",
                        MeterID = "meter_id",
                        Name = "name",
                        Description = "description",
                        PricePerUnit = "10.50",
                    },
                ],
                NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                OnDemand = true,
                PauseAtNextBillingDate = true,
                PaymentFrequencyCount = 0,
                PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                PreviousBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ProductID = "product_id",
                Quantity = 0,
                RecurringPreTaxAmount = 0,
                Status = Subscriptions::SubscriptionStatus.Pending,
                SubscriptionID = "subscription_id",
                SubscriptionPeriodCount = 0,
                SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
                TaxInclusive = true,
                TrialPeriodDays = 0,
                TrialType = Subscriptions::TrialType.None,
                CancellationComment = "cancellation_comment",
                CancellationFeedback = Subscriptions::CancellationFeedback.TooExpensive,
                CancelledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CancelledBy = new()
                {
                    ActorType = Subscriptions::ActorType.Customer,
                    Email = "email",
                    Name = "name",
                },
                CollectionMethod = InvoiceCollectionMethod.AutoCharge,
                CustomFieldResponses = [new() { Key = "key", Value = "value" }],
                CustomerBusinessName = "customer_business_name",
                DiscountCyclesRemaining = 0,
                DiscountID = "discount_id",
                Discounts =
                [
                    new()
                    {
                        Amount = 0,
                        BusinessID = "business_id",
                        Code = "code",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        DiscountID = "discount_id",
                        Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                        Position = 0,
                        PreserveOnPlanChange = true,
                        RestrictedTo = ["string"],
                        TimesUsed = 0,
                        Type = DiscountType.Flat,
                        CyclesRemaining = 0,
                        ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Name = "name",
                        SubscriptionCycles = 0,
                        UsageLimit = 0,
                    },
                ],
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PausedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentMethodID = "payment_method_id",
                PaymentTermsDays = 0,
                ResumesAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ScheduledChange = new()
                {
                    ID = "id",
                    Addons =
                    [
                        new()
                        {
                            AddonID = "addon_id",
                            Name = "name",
                            Quantity = 0,
                        },
                    ],
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PaymentFrequencyCount = 1,
                    PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                    ProductID = "product_id",
                    Quantity = 0,
                    RecurringPreTaxAmount = 70797,
                    TaxInclusive = false,
                    ProductDescription = "product_description",
                    ProductName = "product_name",
                },
                TaxID = "tax_id",
                TrialAmount = 0,
                TrialEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                TrialStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                UsageThresholdAmount = 0,
                UsageThresholdFailureAction = Subscriptions::UsageThresholdFailureAction.Hold,
                STAINLESS_FIXME_PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_PaymentID = "payment_id",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void SubscriptionRenewedValidationWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionRenewedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                Billing = new()
                {
                    Country = CountryCode.Af,
                    City = "city",
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                BillingMode = Subscriptions::BillingMode.Normal,
                BrandID = "brand_id",
                CancelAtNextBillingDate = true,
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditEntitlementCart =
                [
                    new()
                    {
                        AutoTopUp = new()
                        {
                            Enabled = true,
                            Credits = "credits",
                            MaxRefillsPerPeriod = 0,
                            Threshold = "threshold",
                        },
                        CreditEntitlementID = "credit_entitlement_id",
                        CreditEntitlementName = "credit_entitlement_name",
                        CreditsAmount = "credits_amount",
                        ExpiresAtRenewal = true,
                        OverageBalance = "overage_balance",
                        OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                        OverageEnabled = true,
                        ProductID = "product_id",
                        RemainingBalance = "remaining_balance",
                        RolloverEnabled = true,
                        Unit = "unit",
                        AutoTopUpPaused = true,
                        AutoTopUpRefillsThisPeriod = 0,
                        ExpiresAfterDays = 0,
                        LowBalanceThresholdPercent = 0,
                        MaxRolloverCount = 0,
                        OverageLimit = "overage_limit",
                        RolloverPercentage = 0,
                        RolloverTimeframeCount = 0,
                        RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                    },
                ],
                Currency = Currency.Aed,
                Customer = new()
                {
                    CustomerID = "customer_id",
                    Email = "email",
                    Name = "name",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    PhoneNumber = "phone_number",
                },
                HasPaymentMethod = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                MeterCreditEntitlementCart =
                [
                    new()
                    {
                        CreditEntitlementID = "credit_entitlement_id",
                        MeterID = "meter_id",
                        MeterName = "meter_name",
                        MeterUnitsPerCredit = "meter_units_per_credit",
                        ProductID = "product_id",
                    },
                ],
                Meters =
                [
                    new()
                    {
                        Currency = Currency.Aed,
                        FreeThreshold = 0,
                        MeasurementUnit = "measurement_unit",
                        MeterID = "meter_id",
                        Name = "name",
                        Description = "description",
                        PricePerUnit = "10.50",
                    },
                ],
                NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                OnDemand = true,
                PauseAtNextBillingDate = true,
                PaymentFrequencyCount = 0,
                PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                PreviousBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ProductID = "product_id",
                Quantity = 0,
                RecurringPreTaxAmount = 0,
                Status = Subscriptions::SubscriptionStatus.Pending,
                SubscriptionID = "subscription_id",
                SubscriptionPeriodCount = 0,
                SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
                TaxInclusive = true,
                TrialPeriodDays = 0,
                TrialType = Subscriptions::TrialType.None,
                CancellationComment = "cancellation_comment",
                CancellationFeedback = Subscriptions::CancellationFeedback.TooExpensive,
                CancelledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CancelledBy = new()
                {
                    ActorType = Subscriptions::ActorType.Customer,
                    Email = "email",
                    Name = "name",
                },
                CollectionMethod = InvoiceCollectionMethod.AutoCharge,
                CustomFieldResponses = [new() { Key = "key", Value = "value" }],
                CustomerBusinessName = "customer_business_name",
                DiscountCyclesRemaining = 0,
                DiscountID = "discount_id",
                Discounts =
                [
                    new()
                    {
                        Amount = 0,
                        BusinessID = "business_id",
                        Code = "code",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        DiscountID = "discount_id",
                        Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                        Position = 0,
                        PreserveOnPlanChange = true,
                        RestrictedTo = ["string"],
                        TimesUsed = 0,
                        Type = DiscountType.Flat,
                        CyclesRemaining = 0,
                        ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Name = "name",
                        SubscriptionCycles = 0,
                        UsageLimit = 0,
                    },
                ],
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PausedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentMethodID = "payment_method_id",
                PaymentTermsDays = 0,
                ResumesAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ScheduledChange = new()
                {
                    ID = "id",
                    Addons =
                    [
                        new()
                        {
                            AddonID = "addon_id",
                            Name = "name",
                            Quantity = 0,
                        },
                    ],
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PaymentFrequencyCount = 1,
                    PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                    ProductID = "product_id",
                    Quantity = 0,
                    RecurringPreTaxAmount = 70797,
                    TaxInclusive = false,
                    ProductDescription = "product_description",
                    ProductName = "product_name",
                },
                TaxID = "tax_id",
                TrialAmount = 0,
                TrialEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                TrialStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                UsageThresholdAmount = 0,
                UsageThresholdFailureAction = Subscriptions::UsageThresholdFailureAction.Hold,
                STAINLESS_FIXME_PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_PaymentID = "payment_id",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void SubscriptionUnpausedValidationWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionUnpausedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                Billing = new()
                {
                    Country = CountryCode.Af,
                    City = "city",
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                BillingMode = Subscriptions::BillingMode.Normal,
                BrandID = "brand_id",
                CancelAtNextBillingDate = true,
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditEntitlementCart =
                [
                    new()
                    {
                        AutoTopUp = new()
                        {
                            Enabled = true,
                            Credits = "credits",
                            MaxRefillsPerPeriod = 0,
                            Threshold = "threshold",
                        },
                        CreditEntitlementID = "credit_entitlement_id",
                        CreditEntitlementName = "credit_entitlement_name",
                        CreditsAmount = "credits_amount",
                        ExpiresAtRenewal = true,
                        OverageBalance = "overage_balance",
                        OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                        OverageEnabled = true,
                        ProductID = "product_id",
                        RemainingBalance = "remaining_balance",
                        RolloverEnabled = true,
                        Unit = "unit",
                        AutoTopUpPaused = true,
                        AutoTopUpRefillsThisPeriod = 0,
                        ExpiresAfterDays = 0,
                        LowBalanceThresholdPercent = 0,
                        MaxRolloverCount = 0,
                        OverageLimit = "overage_limit",
                        RolloverPercentage = 0,
                        RolloverTimeframeCount = 0,
                        RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                    },
                ],
                Currency = Currency.Aed,
                Customer = new()
                {
                    CustomerID = "customer_id",
                    Email = "email",
                    Name = "name",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    PhoneNumber = "phone_number",
                },
                HasPaymentMethod = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                MeterCreditEntitlementCart =
                [
                    new()
                    {
                        CreditEntitlementID = "credit_entitlement_id",
                        MeterID = "meter_id",
                        MeterName = "meter_name",
                        MeterUnitsPerCredit = "meter_units_per_credit",
                        ProductID = "product_id",
                    },
                ],
                Meters =
                [
                    new()
                    {
                        Currency = Currency.Aed,
                        FreeThreshold = 0,
                        MeasurementUnit = "measurement_unit",
                        MeterID = "meter_id",
                        Name = "name",
                        Description = "description",
                        PricePerUnit = "10.50",
                    },
                ],
                NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                OnDemand = true,
                PauseAtNextBillingDate = true,
                PaymentFrequencyCount = 0,
                PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                PreviousBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ProductID = "product_id",
                Quantity = 0,
                RecurringPreTaxAmount = 0,
                Status = Subscriptions::SubscriptionStatus.Pending,
                SubscriptionID = "subscription_id",
                SubscriptionPeriodCount = 0,
                SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
                TaxInclusive = true,
                TrialPeriodDays = 0,
                TrialType = Subscriptions::TrialType.None,
                CancellationComment = "cancellation_comment",
                CancellationFeedback = Subscriptions::CancellationFeedback.TooExpensive,
                CancelledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CancelledBy = new()
                {
                    ActorType = Subscriptions::ActorType.Customer,
                    Email = "email",
                    Name = "name",
                },
                CollectionMethod = InvoiceCollectionMethod.AutoCharge,
                CustomFieldResponses = [new() { Key = "key", Value = "value" }],
                CustomerBusinessName = "customer_business_name",
                DiscountCyclesRemaining = 0,
                DiscountID = "discount_id",
                Discounts =
                [
                    new()
                    {
                        Amount = 0,
                        BusinessID = "business_id",
                        Code = "code",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        DiscountID = "discount_id",
                        Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                        Position = 0,
                        PreserveOnPlanChange = true,
                        RestrictedTo = ["string"],
                        TimesUsed = 0,
                        Type = DiscountType.Flat,
                        CyclesRemaining = 0,
                        ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Name = "name",
                        SubscriptionCycles = 0,
                        UsageLimit = 0,
                    },
                ],
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PausedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentMethodID = "payment_method_id",
                PaymentTermsDays = 0,
                ResumesAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ScheduledChange = new()
                {
                    ID = "id",
                    Addons =
                    [
                        new()
                        {
                            AddonID = "addon_id",
                            Name = "name",
                            Quantity = 0,
                        },
                    ],
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PaymentFrequencyCount = 1,
                    PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                    ProductID = "product_id",
                    Quantity = 0,
                    RecurringPreTaxAmount = 70797,
                    TaxInclusive = false,
                    ProductDescription = "product_description",
                    ProductName = "product_name",
                },
                TaxID = "tax_id",
                TrialAmount = 0,
                TrialEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                TrialStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                UsageThresholdAmount = 0,
                UsageThresholdFailureAction = Subscriptions::UsageThresholdFailureAction.Hold,
                STAINLESS_FIXME_PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_PaymentID = "payment_id",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void SubscriptionUpcomingResumeValidationWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionUpcomingResumeWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                Billing = new()
                {
                    Country = CountryCode.Af,
                    City = "city",
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                BillingMode = Subscriptions::BillingMode.Normal,
                BrandID = "brand_id",
                CancelAtNextBillingDate = true,
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditEntitlementCart =
                [
                    new()
                    {
                        AutoTopUp = new()
                        {
                            Enabled = true,
                            Credits = "credits",
                            MaxRefillsPerPeriod = 0,
                            Threshold = "threshold",
                        },
                        CreditEntitlementID = "credit_entitlement_id",
                        CreditEntitlementName = "credit_entitlement_name",
                        CreditsAmount = "credits_amount",
                        ExpiresAtRenewal = true,
                        OverageBalance = "overage_balance",
                        OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                        OverageEnabled = true,
                        ProductID = "product_id",
                        RemainingBalance = "remaining_balance",
                        RolloverEnabled = true,
                        Unit = "unit",
                        AutoTopUpPaused = true,
                        AutoTopUpRefillsThisPeriod = 0,
                        ExpiresAfterDays = 0,
                        LowBalanceThresholdPercent = 0,
                        MaxRolloverCount = 0,
                        OverageLimit = "overage_limit",
                        RolloverPercentage = 0,
                        RolloverTimeframeCount = 0,
                        RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                    },
                ],
                Currency = Currency.Aed,
                Customer = new()
                {
                    CustomerID = "customer_id",
                    Email = "email",
                    Name = "name",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    PhoneNumber = "phone_number",
                },
                HasPaymentMethod = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                MeterCreditEntitlementCart =
                [
                    new()
                    {
                        CreditEntitlementID = "credit_entitlement_id",
                        MeterID = "meter_id",
                        MeterName = "meter_name",
                        MeterUnitsPerCredit = "meter_units_per_credit",
                        ProductID = "product_id",
                    },
                ],
                Meters =
                [
                    new()
                    {
                        Currency = Currency.Aed,
                        FreeThreshold = 0,
                        MeasurementUnit = "measurement_unit",
                        MeterID = "meter_id",
                        Name = "name",
                        Description = "description",
                        PricePerUnit = "10.50",
                    },
                ],
                NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                OnDemand = true,
                PauseAtNextBillingDate = true,
                PaymentFrequencyCount = 0,
                PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                PreviousBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ProductID = "product_id",
                Quantity = 0,
                RecurringPreTaxAmount = 0,
                Status = Subscriptions::SubscriptionStatus.Pending,
                SubscriptionID = "subscription_id",
                SubscriptionPeriodCount = 0,
                SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
                TaxInclusive = true,
                TrialPeriodDays = 0,
                TrialType = Subscriptions::TrialType.None,
                CancellationComment = "cancellation_comment",
                CancellationFeedback = Subscriptions::CancellationFeedback.TooExpensive,
                CancelledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CancelledBy = new()
                {
                    ActorType = Subscriptions::ActorType.Customer,
                    Email = "email",
                    Name = "name",
                },
                CollectionMethod = InvoiceCollectionMethod.AutoCharge,
                CustomFieldResponses = [new() { Key = "key", Value = "value" }],
                CustomerBusinessName = "customer_business_name",
                DiscountCyclesRemaining = 0,
                DiscountID = "discount_id",
                Discounts =
                [
                    new()
                    {
                        Amount = 0,
                        BusinessID = "business_id",
                        Code = "code",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        DiscountID = "discount_id",
                        Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                        Position = 0,
                        PreserveOnPlanChange = true,
                        RestrictedTo = ["string"],
                        TimesUsed = 0,
                        Type = DiscountType.Flat,
                        CyclesRemaining = 0,
                        ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Name = "name",
                        SubscriptionCycles = 0,
                        UsageLimit = 0,
                    },
                ],
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PausedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentMethodID = "payment_method_id",
                PaymentTermsDays = 0,
                ResumesAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ScheduledChange = new()
                {
                    ID = "id",
                    Addons =
                    [
                        new()
                        {
                            AddonID = "addon_id",
                            Name = "name",
                            Quantity = 0,
                        },
                    ],
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PaymentFrequencyCount = 1,
                    PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                    ProductID = "product_id",
                    Quantity = 0,
                    RecurringPreTaxAmount = 70797,
                    TaxInclusive = false,
                    ProductDescription = "product_description",
                    ProductName = "product_name",
                },
                TaxID = "tax_id",
                TrialAmount = 0,
                TrialEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                TrialStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                UsageThresholdAmount = 0,
                UsageThresholdFailureAction = Subscriptions::UsageThresholdFailureAction.Hold,
                STAINLESS_FIXME_PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_PaymentID = "payment_id",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void SubscriptionUpdatePaymentMethodValidationWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionUpdatePaymentMethodWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                Billing = new()
                {
                    Country = CountryCode.Af,
                    City = "city",
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                BillingMode = Subscriptions::BillingMode.Normal,
                BrandID = "brand_id",
                CancelAtNextBillingDate = true,
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditEntitlementCart =
                [
                    new()
                    {
                        AutoTopUp = new()
                        {
                            Enabled = true,
                            Credits = "credits",
                            MaxRefillsPerPeriod = 0,
                            Threshold = "threshold",
                        },
                        CreditEntitlementID = "credit_entitlement_id",
                        CreditEntitlementName = "credit_entitlement_name",
                        CreditsAmount = "credits_amount",
                        ExpiresAtRenewal = true,
                        OverageBalance = "overage_balance",
                        OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                        OverageEnabled = true,
                        ProductID = "product_id",
                        RemainingBalance = "remaining_balance",
                        RolloverEnabled = true,
                        Unit = "unit",
                        AutoTopUpPaused = true,
                        AutoTopUpRefillsThisPeriod = 0,
                        ExpiresAfterDays = 0,
                        LowBalanceThresholdPercent = 0,
                        MaxRolloverCount = 0,
                        OverageLimit = "overage_limit",
                        RolloverPercentage = 0,
                        RolloverTimeframeCount = 0,
                        RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                    },
                ],
                Currency = Currency.Aed,
                Customer = new()
                {
                    CustomerID = "customer_id",
                    Email = "email",
                    Name = "name",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    PhoneNumber = "phone_number",
                },
                HasPaymentMethod = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                MeterCreditEntitlementCart =
                [
                    new()
                    {
                        CreditEntitlementID = "credit_entitlement_id",
                        MeterID = "meter_id",
                        MeterName = "meter_name",
                        MeterUnitsPerCredit = "meter_units_per_credit",
                        ProductID = "product_id",
                    },
                ],
                Meters =
                [
                    new()
                    {
                        Currency = Currency.Aed,
                        FreeThreshold = 0,
                        MeasurementUnit = "measurement_unit",
                        MeterID = "meter_id",
                        Name = "name",
                        Description = "description",
                        PricePerUnit = "10.50",
                    },
                ],
                NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                OnDemand = true,
                PauseAtNextBillingDate = true,
                PaymentFrequencyCount = 0,
                PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                PreviousBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ProductID = "product_id",
                Quantity = 0,
                RecurringPreTaxAmount = 0,
                Status = Subscriptions::SubscriptionStatus.Pending,
                SubscriptionID = "subscription_id",
                SubscriptionPeriodCount = 0,
                SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
                TaxInclusive = true,
                TrialPeriodDays = 0,
                TrialType = Subscriptions::TrialType.None,
                CancellationComment = "cancellation_comment",
                CancellationFeedback = Subscriptions::CancellationFeedback.TooExpensive,
                CancelledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CancelledBy = new()
                {
                    ActorType = Subscriptions::ActorType.Customer,
                    Email = "email",
                    Name = "name",
                },
                CollectionMethod = InvoiceCollectionMethod.AutoCharge,
                CustomFieldResponses = [new() { Key = "key", Value = "value" }],
                CustomerBusinessName = "customer_business_name",
                DiscountCyclesRemaining = 0,
                DiscountID = "discount_id",
                Discounts =
                [
                    new()
                    {
                        Amount = 0,
                        BusinessID = "business_id",
                        Code = "code",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        DiscountID = "discount_id",
                        Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                        Position = 0,
                        PreserveOnPlanChange = true,
                        RestrictedTo = ["string"],
                        TimesUsed = 0,
                        Type = DiscountType.Flat,
                        CyclesRemaining = 0,
                        ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Name = "name",
                        SubscriptionCycles = 0,
                        UsageLimit = 0,
                    },
                ],
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PausedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentMethodID = "payment_method_id",
                PaymentTermsDays = 0,
                ResumesAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ScheduledChange = new()
                {
                    ID = "id",
                    Addons =
                    [
                        new()
                        {
                            AddonID = "addon_id",
                            Name = "name",
                            Quantity = 0,
                        },
                    ],
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PaymentFrequencyCount = 1,
                    PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                    ProductID = "product_id",
                    Quantity = 0,
                    RecurringPreTaxAmount = 70797,
                    TaxInclusive = false,
                    ProductDescription = "product_description",
                    ProductName = "product_name",
                },
                TaxID = "tax_id",
                TrialAmount = 0,
                TrialEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                TrialStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                UsageThresholdAmount = 0,
                UsageThresholdFailureAction = Subscriptions::UsageThresholdFailureAction.Hold,
                STAINLESS_FIXME_PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_PaymentID = "payment_id",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void SubscriptionUpdatedValidationWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionUpdatedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                Billing = new()
                {
                    Country = CountryCode.Af,
                    City = "city",
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                BillingMode = Subscriptions::BillingMode.Normal,
                BrandID = "brand_id",
                CancelAtNextBillingDate = true,
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditEntitlementCart =
                [
                    new()
                    {
                        AutoTopUp = new()
                        {
                            Enabled = true,
                            Credits = "credits",
                            MaxRefillsPerPeriod = 0,
                            Threshold = "threshold",
                        },
                        CreditEntitlementID = "credit_entitlement_id",
                        CreditEntitlementName = "credit_entitlement_name",
                        CreditsAmount = "credits_amount",
                        ExpiresAtRenewal = true,
                        OverageBalance = "overage_balance",
                        OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                        OverageEnabled = true,
                        ProductID = "product_id",
                        RemainingBalance = "remaining_balance",
                        RolloverEnabled = true,
                        Unit = "unit",
                        AutoTopUpPaused = true,
                        AutoTopUpRefillsThisPeriod = 0,
                        ExpiresAfterDays = 0,
                        LowBalanceThresholdPercent = 0,
                        MaxRolloverCount = 0,
                        OverageLimit = "overage_limit",
                        RolloverPercentage = 0,
                        RolloverTimeframeCount = 0,
                        RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                    },
                ],
                Currency = Currency.Aed,
                Customer = new()
                {
                    CustomerID = "customer_id",
                    Email = "email",
                    Name = "name",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    PhoneNumber = "phone_number",
                },
                HasPaymentMethod = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                MeterCreditEntitlementCart =
                [
                    new()
                    {
                        CreditEntitlementID = "credit_entitlement_id",
                        MeterID = "meter_id",
                        MeterName = "meter_name",
                        MeterUnitsPerCredit = "meter_units_per_credit",
                        ProductID = "product_id",
                    },
                ],
                Meters =
                [
                    new()
                    {
                        Currency = Currency.Aed,
                        FreeThreshold = 0,
                        MeasurementUnit = "measurement_unit",
                        MeterID = "meter_id",
                        Name = "name",
                        Description = "description",
                        PricePerUnit = "10.50",
                    },
                ],
                NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                OnDemand = true,
                PauseAtNextBillingDate = true,
                PaymentFrequencyCount = 0,
                PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                PreviousBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ProductID = "product_id",
                Quantity = 0,
                RecurringPreTaxAmount = 0,
                Status = Subscriptions::SubscriptionStatus.Pending,
                SubscriptionID = "subscription_id",
                SubscriptionPeriodCount = 0,
                SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
                TaxInclusive = true,
                TrialPeriodDays = 0,
                TrialType = Subscriptions::TrialType.None,
                CancellationComment = "cancellation_comment",
                CancellationFeedback = Subscriptions::CancellationFeedback.TooExpensive,
                CancelledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CancelledBy = new()
                {
                    ActorType = Subscriptions::ActorType.Customer,
                    Email = "email",
                    Name = "name",
                },
                CollectionMethod = InvoiceCollectionMethod.AutoCharge,
                CustomFieldResponses = [new() { Key = "key", Value = "value" }],
                CustomerBusinessName = "customer_business_name",
                DiscountCyclesRemaining = 0,
                DiscountID = "discount_id",
                Discounts =
                [
                    new()
                    {
                        Amount = 0,
                        BusinessID = "business_id",
                        Code = "code",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        DiscountID = "discount_id",
                        Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                        Position = 0,
                        PreserveOnPlanChange = true,
                        RestrictedTo = ["string"],
                        TimesUsed = 0,
                        Type = DiscountType.Flat,
                        CyclesRemaining = 0,
                        ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Name = "name",
                        SubscriptionCycles = 0,
                        UsageLimit = 0,
                    },
                ],
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PausedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentMethodID = "payment_method_id",
                PaymentTermsDays = 0,
                ResumesAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ScheduledChange = new()
                {
                    ID = "id",
                    Addons =
                    [
                        new()
                        {
                            AddonID = "addon_id",
                            Name = "name",
                            Quantity = 0,
                        },
                    ],
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PaymentFrequencyCount = 1,
                    PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                    ProductID = "product_id",
                    Quantity = 0,
                    RecurringPreTaxAmount = 70797,
                    TaxInclusive = false,
                    ProductDescription = "product_description",
                    ProductName = "product_name",
                },
                TaxID = "tax_id",
                TrialAmount = 0,
                TrialEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                TrialStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                UsageThresholdAmount = 0,
                UsageThresholdFailureAction = Subscriptions::UsageThresholdFailureAction.Hold,
                STAINLESS_FIXME_PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_PaymentID = "payment_id",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void AbandonedCheckoutDetectedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new AbandonedCheckoutDetectedWebhookEvent()
        {
            BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                STAINLESS_FIXME_AbandonedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_AbandonmentReason =
                    STAINLESS_FIXME_AbandonmentReason.STAINLESS_FIXME_PaymentFailed,
                STAINLESS_FIXME_BrandID = "brand_id",
                STAINLESS_FIXME_CustomerID = "customer_id",
                STAINLESS_FIXME_PaymentID = "payment_id",
                STAINLESS_FIXME_Status = STAINLESS_FIXME_Status.STAINLESS_FIXME_Abandoned,
                STAINLESS_FIXME_RecoveredPaymentID = "recovered_payment_id",
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AbandonedCheckoutRecoveredSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new AbandonedCheckoutRecoveredWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                STAINLESS_FIXME_AbandonedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_AbandonmentReason =
                    STAINLESS_FIXME_AbandonmentReason.STAINLESS_FIXME_PaymentFailed,
                STAINLESS_FIXME_BrandID = "brand_id",
                STAINLESS_FIXME_CustomerID = "customer_id",
                STAINLESS_FIXME_PaymentID = "payment_id",
                STAINLESS_FIXME_Status = STAINLESS_FIXME_Status.STAINLESS_FIXME_Abandoned,
                STAINLESS_FIXME_RecoveredPaymentID = "recovered_payment_id",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CheckoutSessionBlockedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new CheckoutSessionBlockedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                STAINLESS_FIXME_CheckoutSessionID = "checkout_session_id",
                STAINLESS_FIXME_Message = "message",
                STAINLESS_FIXME_Domain = "domain",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CheckoutSessionCreatedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new CheckoutSessionCreatedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                STAINLESS_FIXME_BillingAddress = new()
                {
                    STAINLESS_FIXME_City = "city",
                    STAINLESS_FIXME_Country = CountryCode.Af,
                    STAINLESS_FIXME_State = "state",
                    STAINLESS_FIXME_Street = "street",
                    STAINLESS_FIXME_Zipcode = "zipcode",
                },
                STAINLESS_FIXME_CheckoutSessionID = "checkout_session_id",
                STAINLESS_FIXME_CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_DiscountCodes = ["string"],
                STAINLESS_FIXME_ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_Origin = STAINLESS_FIXME_Origin.STAINLESS_FIXME_Merchant,
                STAINLESS_FIXME_ProductCart =
                [
                    new()
                    {
                        STAINLESS_FIXME_ProductID = "product_id",
                        STAINLESS_FIXME_Quantity = 0,
                        STAINLESS_FIXME_Amount = 0,
                    },
                ],
                STAINLESS_FIXME_SessionType = STAINLESS_FIXME_SessionType.STAINLESS_FIXME_OneTime,
                STAINLESS_FIXME_Status = STAINLESS_FIXME_Status.STAINLESS_FIXME_Open,
                STAINLESS_FIXME_UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_BillingCurrency = Currency.Aed,
                STAINLESS_FIXME_CustomerEmail = "customer_email",
                STAINLESS_FIXME_CustomerID = "customer_id",
                STAINLESS_FIXME_CustomerName = "customer_name",
                STAINLESS_FIXME_Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
                STAINLESS_FIXME_PaymentID = "payment_id",
                STAINLESS_FIXME_PaymentStatus = Payments::IntentStatus.Succeeded,
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CheckoutSessionExpiredSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new CheckoutSessionExpiredWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                STAINLESS_FIXME_BillingAddress = new()
                {
                    STAINLESS_FIXME_City = "city",
                    STAINLESS_FIXME_Country = CountryCode.Af,
                    STAINLESS_FIXME_State = "state",
                    STAINLESS_FIXME_Street = "street",
                    STAINLESS_FIXME_Zipcode = "zipcode",
                },
                STAINLESS_FIXME_CheckoutSessionID = "checkout_session_id",
                STAINLESS_FIXME_CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_DiscountCodes = ["string"],
                STAINLESS_FIXME_ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_Origin = STAINLESS_FIXME_Origin.STAINLESS_FIXME_Merchant,
                STAINLESS_FIXME_ProductCart =
                [
                    new()
                    {
                        STAINLESS_FIXME_ProductID = "product_id",
                        STAINLESS_FIXME_Quantity = 0,
                        STAINLESS_FIXME_Amount = 0,
                    },
                ],
                STAINLESS_FIXME_SessionType = STAINLESS_FIXME_SessionType.STAINLESS_FIXME_OneTime,
                STAINLESS_FIXME_Status = STAINLESS_FIXME_Status.STAINLESS_FIXME_Open,
                STAINLESS_FIXME_UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_BillingCurrency = Currency.Aed,
                STAINLESS_FIXME_CustomerEmail = "customer_email",
                STAINLESS_FIXME_CustomerID = "customer_id",
                STAINLESS_FIXME_CustomerName = "customer_name",
                STAINLESS_FIXME_Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
                STAINLESS_FIXME_PaymentID = "payment_id",
                STAINLESS_FIXME_PaymentStatus = Payments::IntentStatus.Succeeded,
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CheckoutSessionUpdatedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new CheckoutSessionUpdatedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                STAINLESS_FIXME_BillingAddress = new()
                {
                    STAINLESS_FIXME_City = "city",
                    STAINLESS_FIXME_Country = CountryCode.Af,
                    STAINLESS_FIXME_State = "state",
                    STAINLESS_FIXME_Street = "street",
                    STAINLESS_FIXME_Zipcode = "zipcode",
                },
                STAINLESS_FIXME_CheckoutSessionID = "checkout_session_id",
                STAINLESS_FIXME_CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_DiscountCodes = ["string"],
                STAINLESS_FIXME_ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_Origin = STAINLESS_FIXME_Origin.STAINLESS_FIXME_Merchant,
                STAINLESS_FIXME_ProductCart =
                [
                    new()
                    {
                        STAINLESS_FIXME_ProductID = "product_id",
                        STAINLESS_FIXME_Quantity = 0,
                        STAINLESS_FIXME_Amount = 0,
                    },
                ],
                STAINLESS_FIXME_SessionType = STAINLESS_FIXME_SessionType.STAINLESS_FIXME_OneTime,
                STAINLESS_FIXME_Status = STAINLESS_FIXME_Status.STAINLESS_FIXME_Open,
                STAINLESS_FIXME_UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_BillingCurrency = Currency.Aed,
                STAINLESS_FIXME_CustomerEmail = "customer_email",
                STAINLESS_FIXME_CustomerID = "customer_id",
                STAINLESS_FIXME_CustomerName = "customer_name",
                STAINLESS_FIXME_Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
                STAINLESS_FIXME_PaymentID = "payment_id",
                STAINLESS_FIXME_PaymentStatus = Payments::IntentStatus.Succeeded,
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CreditAddedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new CreditAddedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                ID = "id",
                Amount = "amount",
                BalanceAfter = "balance_after",
                BalanceBefore = "balance_before",
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditEntitlementID = "credit_entitlement_id",
                CustomerID = "customer_id",
                IsCredit = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                OverageAfter = "overage_after",
                OverageBefore = "overage_before",
                TransactionType = TransactionType.CreditAdded,
                Description = "description",
                GrantID = "grant_id",
                ReferenceID = "reference_id",
                ReferenceType = "reference_type",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CreditAutoTopUpFailedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new CreditAutoTopUpFailedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                STAINLESS_FIXME_BrandID = "brand_id",
                STAINLESS_FIXME_CreditEntitlementID = "credit_entitlement_id",
                STAINLESS_FIXME_CreditEntitlementName = "credit_entitlement_name",
                STAINLESS_FIXME_CustomerID = "customer_id",
                STAINLESS_FIXME_SubscriptionID = "subscription_id",
                STAINLESS_FIXME_Amount = 0,
                STAINLESS_FIXME_Credits = "credits",
                STAINLESS_FIXME_Currency = Currency.Aed,
                STAINLESS_FIXME_FailureReason = "failure_reason",
                STAINLESS_FIXME_InvoiceID = "invoice_id",
                STAINLESS_FIXME_PaymentID = "payment_id",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CreditAutoTopUpSucceededSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new CreditAutoTopUpSucceededWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                STAINLESS_FIXME_BrandID = "brand_id",
                STAINLESS_FIXME_CreditEntitlementID = "credit_entitlement_id",
                STAINLESS_FIXME_CreditEntitlementName = "credit_entitlement_name",
                STAINLESS_FIXME_CustomerID = "customer_id",
                STAINLESS_FIXME_SubscriptionID = "subscription_id",
                STAINLESS_FIXME_Amount = 0,
                STAINLESS_FIXME_Credits = "credits",
                STAINLESS_FIXME_Currency = Currency.Aed,
                STAINLESS_FIXME_FailureReason = "failure_reason",
                STAINLESS_FIXME_InvoiceID = "invoice_id",
                STAINLESS_FIXME_PaymentID = "payment_id",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CreditBalanceLowSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new CreditBalanceLowWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                STAINLESS_FIXME_AvailableBalance = "available_balance",
                STAINLESS_FIXME_BrandID = "brand_id",
                STAINLESS_FIXME_CreditEntitlementID = "credit_entitlement_id",
                STAINLESS_FIXME_CreditEntitlementName = "credit_entitlement_name",
                STAINLESS_FIXME_CustomerID = "customer_id",
                STAINLESS_FIXME_SubscriptionCreditsAmount = "subscription_credits_amount",
                STAINLESS_FIXME_SubscriptionID = "subscription_id",
                STAINLESS_FIXME_ThresholdAmount = "threshold_amount",
                STAINLESS_FIXME_ThresholdPercent = 0,
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CreditDeductedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new CreditDeductedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                ID = "id",
                Amount = "amount",
                BalanceAfter = "balance_after",
                BalanceBefore = "balance_before",
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditEntitlementID = "credit_entitlement_id",
                CustomerID = "customer_id",
                IsCredit = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                OverageAfter = "overage_after",
                OverageBefore = "overage_before",
                TransactionType = TransactionType.CreditAdded,
                Description = "description",
                GrantID = "grant_id",
                ReferenceID = "reference_id",
                ReferenceType = "reference_type",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CreditExpiredSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new CreditExpiredWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                ID = "id",
                Amount = "amount",
                BalanceAfter = "balance_after",
                BalanceBefore = "balance_before",
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditEntitlementID = "credit_entitlement_id",
                CustomerID = "customer_id",
                IsCredit = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                OverageAfter = "overage_after",
                OverageBefore = "overage_before",
                TransactionType = TransactionType.CreditAdded,
                Description = "description",
                GrantID = "grant_id",
                ReferenceID = "reference_id",
                ReferenceType = "reference_type",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CreditManualAdjustmentSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new CreditManualAdjustmentWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                ID = "id",
                Amount = "amount",
                BalanceAfter = "balance_after",
                BalanceBefore = "balance_before",
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditEntitlementID = "credit_entitlement_id",
                CustomerID = "customer_id",
                IsCredit = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                OverageAfter = "overage_after",
                OverageBefore = "overage_before",
                TransactionType = TransactionType.CreditAdded,
                Description = "description",
                GrantID = "grant_id",
                ReferenceID = "reference_id",
                ReferenceType = "reference_type",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CreditOverageChargedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new CreditOverageChargedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                ID = "id",
                Amount = "amount",
                BalanceAfter = "balance_after",
                BalanceBefore = "balance_before",
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditEntitlementID = "credit_entitlement_id",
                CustomerID = "customer_id",
                IsCredit = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                OverageAfter = "overage_after",
                OverageBefore = "overage_before",
                TransactionType = TransactionType.CreditAdded,
                Description = "description",
                GrantID = "grant_id",
                ReferenceID = "reference_id",
                ReferenceType = "reference_type",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CreditOverageResetSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new CreditOverageResetWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                ID = "id",
                Amount = "amount",
                BalanceAfter = "balance_after",
                BalanceBefore = "balance_before",
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditEntitlementID = "credit_entitlement_id",
                CustomerID = "customer_id",
                IsCredit = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                OverageAfter = "overage_after",
                OverageBefore = "overage_before",
                TransactionType = TransactionType.CreditAdded,
                Description = "description",
                GrantID = "grant_id",
                ReferenceID = "reference_id",
                ReferenceType = "reference_type",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CreditRolledOverSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new CreditRolledOverWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                ID = "id",
                Amount = "amount",
                BalanceAfter = "balance_after",
                BalanceBefore = "balance_before",
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditEntitlementID = "credit_entitlement_id",
                CustomerID = "customer_id",
                IsCredit = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                OverageAfter = "overage_after",
                OverageBefore = "overage_before",
                TransactionType = TransactionType.CreditAdded,
                Description = "description",
                GrantID = "grant_id",
                ReferenceID = "reference_id",
                ReferenceType = "reference_type",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CreditRolloverForfeitedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new CreditRolloverForfeitedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                ID = "id",
                Amount = "amount",
                BalanceAfter = "balance_after",
                BalanceBefore = "balance_before",
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditEntitlementID = "credit_entitlement_id",
                CustomerID = "customer_id",
                IsCredit = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                OverageAfter = "overage_after",
                OverageBefore = "overage_before",
                TransactionType = TransactionType.CreditAdded,
                Description = "description",
                GrantID = "grant_id",
                ReferenceID = "reference_id",
                ReferenceType = "reference_type",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CustomerCreatedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new CustomerCreatedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                BlockedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                BlocklistEntryID = "blocklist_entry_id",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
                PreferredLocale = Locale.Ar,
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CustomerUpdatedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new CustomerUpdatedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerID = "customer_id",
                Email = "email",
                Name = "name",
                BlockedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                BlocklistEntryID = "blocklist_entry_id",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PhoneNumber = "phone_number",
                PreferredLocale = Locale.Ar,
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DiscountCreatedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new DiscountCreatedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                Amount = 0,
                BusinessID = "business_id",
                Code = "code",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerEligibility = DiscountCustomerEligibility.Any,
                DiscountID = "discount_id",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PreserveOnPlanChange = true,
                RestrictedTo = ["string"],
                TimesUsed = 0,
                Type = DiscountType.Flat,
                CurrencyOptions =
                [
                    new()
                    {
                        Currency = Currency.Aed,
                        IsDefault = true,
                        MinimumSubtotal = 0,
                        MaxAmountPossible = 0,
                    },
                ],
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Name = "name",
                PerCustomerUsageLimit = 0,
                StartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SubscriptionCycles = 0,
                TimesReserved = 0,
                UsageLimit = 0,
                STAINLESS_FIXME_DeletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DiscountDeletedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new DiscountDeletedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                Amount = 0,
                BusinessID = "business_id",
                Code = "code",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerEligibility = DiscountCustomerEligibility.Any,
                DiscountID = "discount_id",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PreserveOnPlanChange = true,
                RestrictedTo = ["string"],
                TimesUsed = 0,
                Type = DiscountType.Flat,
                CurrencyOptions =
                [
                    new()
                    {
                        Currency = Currency.Aed,
                        IsDefault = true,
                        MinimumSubtotal = 0,
                        MaxAmountPossible = 0,
                    },
                ],
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Name = "name",
                PerCustomerUsageLimit = 0,
                StartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SubscriptionCycles = 0,
                TimesReserved = 0,
                UsageLimit = 0,
                STAINLESS_FIXME_DeletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DiscountUpdatedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new DiscountUpdatedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                Amount = 0,
                BusinessID = "business_id",
                Code = "code",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerEligibility = DiscountCustomerEligibility.Any,
                DiscountID = "discount_id",
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PreserveOnPlanChange = true,
                RestrictedTo = ["string"],
                TimesUsed = 0,
                Type = DiscountType.Flat,
                CurrencyOptions =
                [
                    new()
                    {
                        Currency = Currency.Aed,
                        IsDefault = true,
                        MinimumSubtotal = 0,
                        MaxAmountPossible = 0,
                    },
                ],
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Name = "name",
                PerCustomerUsageLimit = 0,
                StartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SubscriptionCycles = 0,
                TimesReserved = 0,
                UsageLimit = 0,
                STAINLESS_FIXME_DeletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DisputeAcceptedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new DisputeAcceptedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                Amount = "amount",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Currency = "currency",
                DisputeID = "dispute_id",
                DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
                DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
                PaymentID = "payment_id",
                RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Fee = new() { Amount = 0, Currency = Currency.Aed },
                IsResolvedByRdr = true,
                Remarks = "remarks",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DisputeCancelledSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new DisputeCancelledWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                Amount = "amount",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Currency = "currency",
                DisputeID = "dispute_id",
                DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
                DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
                PaymentID = "payment_id",
                RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Fee = new() { Amount = 0, Currency = Currency.Aed },
                IsResolvedByRdr = true,
                Remarks = "remarks",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DisputeChallengedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new DisputeChallengedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                Amount = "amount",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Currency = "currency",
                DisputeID = "dispute_id",
                DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
                DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
                PaymentID = "payment_id",
                RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Fee = new() { Amount = 0, Currency = Currency.Aed },
                IsResolvedByRdr = true,
                Remarks = "remarks",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DisputeExpiredSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new DisputeExpiredWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                Amount = "amount",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Currency = "currency",
                DisputeID = "dispute_id",
                DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
                DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
                PaymentID = "payment_id",
                RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Fee = new() { Amount = 0, Currency = Currency.Aed },
                IsResolvedByRdr = true,
                Remarks = "remarks",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DisputeLostSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new DisputeLostWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                Amount = "amount",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Currency = "currency",
                DisputeID = "dispute_id",
                DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
                DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
                PaymentID = "payment_id",
                RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Fee = new() { Amount = 0, Currency = Currency.Aed },
                IsResolvedByRdr = true,
                Remarks = "remarks",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DisputeOpenedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new DisputeOpenedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                Amount = "amount",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Currency = "currency",
                DisputeID = "dispute_id",
                DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
                DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
                PaymentID = "payment_id",
                RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Fee = new() { Amount = 0, Currency = Currency.Aed },
                IsResolvedByRdr = true,
                Remarks = "remarks",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DisputeWonSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new DisputeWonWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                Amount = "amount",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Currency = "currency",
                DisputeID = "dispute_id",
                DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
                DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
                PaymentID = "payment_id",
                RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Fee = new() { Amount = 0, Currency = Currency.Aed },
                IsResolvedByRdr = true,
                Remarks = "remarks",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DunningRecoveredSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new DunningRecoveredWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                STAINLESS_FIXME_BrandID = "brand_id",
                STAINLESS_FIXME_CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_CustomerID = "customer_id",
                STAINLESS_FIXME_Status = STAINLESS_FIXME_Status.STAINLESS_FIXME_Recovering,
                STAINLESS_FIXME_SubscriptionID = "subscription_id",
                STAINLESS_FIXME_TriggerState = STAINLESS_FIXME_TriggerState.STAINLESS_FIXME_OnHold,
                STAINLESS_FIXME_PaymentID = "payment_id",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DunningStartedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new DunningStartedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                STAINLESS_FIXME_BrandID = "brand_id",
                STAINLESS_FIXME_CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_CustomerID = "customer_id",
                STAINLESS_FIXME_Status = STAINLESS_FIXME_Status.STAINLESS_FIXME_Recovering,
                STAINLESS_FIXME_SubscriptionID = "subscription_id",
                STAINLESS_FIXME_TriggerState = STAINLESS_FIXME_TriggerState.STAINLESS_FIXME_OnHold,
                STAINLESS_FIXME_PaymentID = "payment_id",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void EntitlementGrantCreatedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new EntitlementGrantCreatedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                ID = "id",
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerID = "customer_id",
                EntitlementID = "entitlement_id",
                IntegrationType = EntitlementIntegrationType.Discord,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                Status = EntitlementGrantStatus.Pending,
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DeliveredAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DigitalProductDelivery = new()
                {
                    Files =
                    [
                        new()
                        {
                            DownloadUrl = "download_url",
                            ExpiresIn = 0,
                            FileID = "file_id",
                            Filename = "filename",
                            ContentType = "content_type",
                            FileSize = 0,
                        },
                    ],
                    ExternalUrl = "external_url",
                    Instructions = "instructions",
                },
                ErrorCode = "error_code",
                ErrorMessage = "error_message",
                Feature = new() { FeatureID = "feature_id", FeatureType = FeatureType.Boolean },
                LicenseKey = new()
                {
                    ID = "id",
                    ActivationsUsed = 0,
                    Key = "key",
                    Status = LicenseKeyStatus.Active,
                    ActivationsLimit = 0,
                    ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    ExternalLicenseID = "external_license_id",
                },
                OAuthExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                OAuthUrl = "oauth_url",
                PaymentID = "payment_id",
                RevocationReason = "revocation_reason",
                RevokedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SubscriptionID = "subscription_id",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void EntitlementGrantDeliveredSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new EntitlementGrantDeliveredWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                ID = "id",
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerID = "customer_id",
                EntitlementID = "entitlement_id",
                IntegrationType = EntitlementIntegrationType.Discord,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                Status = EntitlementGrantStatus.Pending,
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DeliveredAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DigitalProductDelivery = new()
                {
                    Files =
                    [
                        new()
                        {
                            DownloadUrl = "download_url",
                            ExpiresIn = 0,
                            FileID = "file_id",
                            Filename = "filename",
                            ContentType = "content_type",
                            FileSize = 0,
                        },
                    ],
                    ExternalUrl = "external_url",
                    Instructions = "instructions",
                },
                ErrorCode = "error_code",
                ErrorMessage = "error_message",
                Feature = new() { FeatureID = "feature_id", FeatureType = FeatureType.Boolean },
                LicenseKey = new()
                {
                    ID = "id",
                    ActivationsUsed = 0,
                    Key = "key",
                    Status = LicenseKeyStatus.Active,
                    ActivationsLimit = 0,
                    ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    ExternalLicenseID = "external_license_id",
                },
                OAuthExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                OAuthUrl = "oauth_url",
                PaymentID = "payment_id",
                RevocationReason = "revocation_reason",
                RevokedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SubscriptionID = "subscription_id",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void EntitlementGrantFailedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new EntitlementGrantFailedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                ID = "id",
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerID = "customer_id",
                EntitlementID = "entitlement_id",
                IntegrationType = EntitlementIntegrationType.Discord,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                Status = EntitlementGrantStatus.Pending,
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DeliveredAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DigitalProductDelivery = new()
                {
                    Files =
                    [
                        new()
                        {
                            DownloadUrl = "download_url",
                            ExpiresIn = 0,
                            FileID = "file_id",
                            Filename = "filename",
                            ContentType = "content_type",
                            FileSize = 0,
                        },
                    ],
                    ExternalUrl = "external_url",
                    Instructions = "instructions",
                },
                ErrorCode = "error_code",
                ErrorMessage = "error_message",
                Feature = new() { FeatureID = "feature_id", FeatureType = FeatureType.Boolean },
                LicenseKey = new()
                {
                    ID = "id",
                    ActivationsUsed = 0,
                    Key = "key",
                    Status = LicenseKeyStatus.Active,
                    ActivationsLimit = 0,
                    ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    ExternalLicenseID = "external_license_id",
                },
                OAuthExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                OAuthUrl = "oauth_url",
                PaymentID = "payment_id",
                RevocationReason = "revocation_reason",
                RevokedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SubscriptionID = "subscription_id",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void EntitlementGrantRevokedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new EntitlementGrantRevokedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                ID = "id",
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerID = "customer_id",
                EntitlementID = "entitlement_id",
                IntegrationType = EntitlementIntegrationType.Discord,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                Status = EntitlementGrantStatus.Pending,
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DeliveredAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DigitalProductDelivery = new()
                {
                    Files =
                    [
                        new()
                        {
                            DownloadUrl = "download_url",
                            ExpiresIn = 0,
                            FileID = "file_id",
                            Filename = "filename",
                            ContentType = "content_type",
                            FileSize = 0,
                        },
                    ],
                    ExternalUrl = "external_url",
                    Instructions = "instructions",
                },
                ErrorCode = "error_code",
                ErrorMessage = "error_message",
                Feature = new() { FeatureID = "feature_id", FeatureType = FeatureType.Boolean },
                LicenseKey = new()
                {
                    ID = "id",
                    ActivationsUsed = 0,
                    Key = "key",
                    Status = LicenseKeyStatus.Active,
                    ActivationsLimit = 0,
                    ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    ExternalLicenseID = "external_license_id",
                },
                OAuthExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                OAuthUrl = "oauth_url",
                PaymentID = "payment_id",
                RevocationReason = "revocation_reason",
                RevokedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SubscriptionID = "subscription_id",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvoiceFinalizedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new InvoiceFinalizedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                AllowedActions = [AllowedAction.Edit],
                AmountDue = 0,
                AmountPaid = 0,
                AmountRefunded = 0,
                BillingMode = BillingMode.Normal,
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Credits = 0,
                Currency = Currency.Aed,
                Customer = new()
                {
                    BillingAddress = new()
                    {
                        City = "city",
                        Country = CountryCode.Af,
                        State = "state",
                        Street = "street",
                        Zipcode = "zipcode",
                    },
                    CcEmails = ["string"],
                    CustomerID = "customer_id",
                    Email = "email",
                    TaxID = "tax_id",
                },
                DiscountIds = ["string"],
                EditableFields = [EditableField.Customer],
                Frequency = new OneTime(),
                InvoiceID = "invoice_id",
                Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
                RefundIds = ["string"],
                RetryCount = 0,
                ReviewRequired = true,
                RowVersion = 0,
                Status = InvoiceStatus.Open,
                SubscriptionIds = ["string"],
                Tags = [InvoiceTag.Refunded],
                Tax = 0,
                TotalAmount = 0,
                CollectionMethod = InvoiceCollectionMethod.AutoCharge,
                DueAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DunningState = DunningState.NotStarted,
                FinalizedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                HostedUrl = "hosted_url",
                Lines =
                [
                    new()
                    {
                        Amount = 0,
                        Kind = Kind.Subscription,
                        Quantity = 0,
                        Tax = 0,
                        TaxInclusive = true,
                        UnitAmount = 0,
                        AddonID = "addon_id",
                        Description = "description",
                        Name = "name",
                        PeriodEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        PeriodStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        PricingCaption = "pricing_caption",
                        PricingModel = AddonPricingModel.Flat,
                        ProductID = "product_id",
                        SubscriptionID = "subscription_id",
                        TaxRate = 0,
                    },
                ],
                Memo = "memo",
                NextReminderAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                NextRetryAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentMethodID = "payment_method_id",
                PaymentTermsDays = 0,
                Payments =
                [
                    new()
                    {
                        Amount = 0,
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        PaymentID = "payment_id",
                        RetryAttempt = 0,
                        Status = Payments::IntentStatus.Succeeded,
                    },
                ],
                PdfUrl = "pdf_url",
                ReminderSettings = new Snapshot()
                {
                    OffsetsMinutes = [0],
                    Paused = true,
                    RemindersEnabled = true,
                },
                ReviewDeadline = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvoiceMarkedUncollectableSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new InvoiceMarkedUncollectableWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                AllowedActions = [AllowedAction.Edit],
                AmountDue = 0,
                AmountPaid = 0,
                AmountRefunded = 0,
                BillingMode = BillingMode.Normal,
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Credits = 0,
                Currency = Currency.Aed,
                Customer = new()
                {
                    BillingAddress = new()
                    {
                        City = "city",
                        Country = CountryCode.Af,
                        State = "state",
                        Street = "street",
                        Zipcode = "zipcode",
                    },
                    CcEmails = ["string"],
                    CustomerID = "customer_id",
                    Email = "email",
                    TaxID = "tax_id",
                },
                DiscountIds = ["string"],
                EditableFields = [EditableField.Customer],
                Frequency = new OneTime(),
                InvoiceID = "invoice_id",
                Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
                RefundIds = ["string"],
                RetryCount = 0,
                ReviewRequired = true,
                RowVersion = 0,
                Status = InvoiceStatus.Open,
                SubscriptionIds = ["string"],
                Tags = [InvoiceTag.Refunded],
                Tax = 0,
                TotalAmount = 0,
                CollectionMethod = InvoiceCollectionMethod.AutoCharge,
                DueAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DunningState = DunningState.NotStarted,
                FinalizedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                HostedUrl = "hosted_url",
                Lines =
                [
                    new()
                    {
                        Amount = 0,
                        Kind = Kind.Subscription,
                        Quantity = 0,
                        Tax = 0,
                        TaxInclusive = true,
                        UnitAmount = 0,
                        AddonID = "addon_id",
                        Description = "description",
                        Name = "name",
                        PeriodEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        PeriodStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        PricingCaption = "pricing_caption",
                        PricingModel = AddonPricingModel.Flat,
                        ProductID = "product_id",
                        SubscriptionID = "subscription_id",
                        TaxRate = 0,
                    },
                ],
                Memo = "memo",
                NextReminderAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                NextRetryAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentMethodID = "payment_method_id",
                PaymentTermsDays = 0,
                Payments =
                [
                    new()
                    {
                        Amount = 0,
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        PaymentID = "payment_id",
                        RetryAttempt = 0,
                        Status = Payments::IntentStatus.Succeeded,
                    },
                ],
                PdfUrl = "pdf_url",
                ReminderSettings = new Snapshot()
                {
                    OffsetsMinutes = [0],
                    Paused = true,
                    RemindersEnabled = true,
                },
                ReviewDeadline = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvoicePaidSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new InvoicePaidWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                AllowedActions = [AllowedAction.Edit],
                AmountDue = 0,
                AmountPaid = 0,
                AmountRefunded = 0,
                BillingMode = BillingMode.Normal,
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Credits = 0,
                Currency = Currency.Aed,
                Customer = new()
                {
                    BillingAddress = new()
                    {
                        City = "city",
                        Country = CountryCode.Af,
                        State = "state",
                        Street = "street",
                        Zipcode = "zipcode",
                    },
                    CcEmails = ["string"],
                    CustomerID = "customer_id",
                    Email = "email",
                    TaxID = "tax_id",
                },
                DiscountIds = ["string"],
                EditableFields = [EditableField.Customer],
                Frequency = new OneTime(),
                InvoiceID = "invoice_id",
                Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
                RefundIds = ["string"],
                RetryCount = 0,
                ReviewRequired = true,
                RowVersion = 0,
                Status = InvoiceStatus.Open,
                SubscriptionIds = ["string"],
                Tags = [InvoiceTag.Refunded],
                Tax = 0,
                TotalAmount = 0,
                CollectionMethod = InvoiceCollectionMethod.AutoCharge,
                DueAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DunningState = DunningState.NotStarted,
                FinalizedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                HostedUrl = "hosted_url",
                Lines =
                [
                    new()
                    {
                        Amount = 0,
                        Kind = Kind.Subscription,
                        Quantity = 0,
                        Tax = 0,
                        TaxInclusive = true,
                        UnitAmount = 0,
                        AddonID = "addon_id",
                        Description = "description",
                        Name = "name",
                        PeriodEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        PeriodStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        PricingCaption = "pricing_caption",
                        PricingModel = AddonPricingModel.Flat,
                        ProductID = "product_id",
                        SubscriptionID = "subscription_id",
                        TaxRate = 0,
                    },
                ],
                Memo = "memo",
                NextReminderAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                NextRetryAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentMethodID = "payment_method_id",
                PaymentTermsDays = 0,
                Payments =
                [
                    new()
                    {
                        Amount = 0,
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        PaymentID = "payment_id",
                        RetryAttempt = 0,
                        Status = Payments::IntentStatus.Succeeded,
                    },
                ],
                PdfUrl = "pdf_url",
                ReminderSettings = new Snapshot()
                {
                    OffsetsMinutes = [0],
                    Paused = true,
                    RemindersEnabled = true,
                },
                ReviewDeadline = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvoicePastDueSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new InvoicePastDueWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                AllowedActions = [AllowedAction.Edit],
                AmountDue = 0,
                AmountPaid = 0,
                AmountRefunded = 0,
                BillingMode = BillingMode.Normal,
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Credits = 0,
                Currency = Currency.Aed,
                Customer = new()
                {
                    BillingAddress = new()
                    {
                        City = "city",
                        Country = CountryCode.Af,
                        State = "state",
                        Street = "street",
                        Zipcode = "zipcode",
                    },
                    CcEmails = ["string"],
                    CustomerID = "customer_id",
                    Email = "email",
                    TaxID = "tax_id",
                },
                DiscountIds = ["string"],
                EditableFields = [EditableField.Customer],
                Frequency = new OneTime(),
                InvoiceID = "invoice_id",
                Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
                RefundIds = ["string"],
                RetryCount = 0,
                ReviewRequired = true,
                RowVersion = 0,
                Status = InvoiceStatus.Open,
                SubscriptionIds = ["string"],
                Tags = [InvoiceTag.Refunded],
                Tax = 0,
                TotalAmount = 0,
                CollectionMethod = InvoiceCollectionMethod.AutoCharge,
                DueAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DunningState = DunningState.NotStarted,
                FinalizedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                HostedUrl = "hosted_url",
                Lines =
                [
                    new()
                    {
                        Amount = 0,
                        Kind = Kind.Subscription,
                        Quantity = 0,
                        Tax = 0,
                        TaxInclusive = true,
                        UnitAmount = 0,
                        AddonID = "addon_id",
                        Description = "description",
                        Name = "name",
                        PeriodEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        PeriodStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        PricingCaption = "pricing_caption",
                        PricingModel = AddonPricingModel.Flat,
                        ProductID = "product_id",
                        SubscriptionID = "subscription_id",
                        TaxRate = 0,
                    },
                ],
                Memo = "memo",
                NextReminderAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                NextRetryAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentMethodID = "payment_method_id",
                PaymentTermsDays = 0,
                Payments =
                [
                    new()
                    {
                        Amount = 0,
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        PaymentID = "payment_id",
                        RetryAttempt = 0,
                        Status = Payments::IntentStatus.Succeeded,
                    },
                ],
                PdfUrl = "pdf_url",
                ReminderSettings = new Snapshot()
                {
                    OffsetsMinutes = [0],
                    Paused = true,
                    RemindersEnabled = true,
                },
                ReviewDeadline = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvoicePaymentFailedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new InvoicePaymentFailedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                AllowedActions = [AllowedAction.Edit],
                AmountDue = 0,
                AmountPaid = 0,
                AmountRefunded = 0,
                BillingMode = BillingMode.Normal,
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Credits = 0,
                Currency = Currency.Aed,
                Customer = new()
                {
                    BillingAddress = new()
                    {
                        City = "city",
                        Country = CountryCode.Af,
                        State = "state",
                        Street = "street",
                        Zipcode = "zipcode",
                    },
                    CcEmails = ["string"],
                    CustomerID = "customer_id",
                    Email = "email",
                    TaxID = "tax_id",
                },
                DiscountIds = ["string"],
                EditableFields = [EditableField.Customer],
                Frequency = new OneTime(),
                InvoiceID = "invoice_id",
                Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
                RefundIds = ["string"],
                RetryCount = 0,
                ReviewRequired = true,
                RowVersion = 0,
                Status = InvoiceStatus.Open,
                SubscriptionIds = ["string"],
                Tags = [InvoiceTag.Refunded],
                Tax = 0,
                TotalAmount = 0,
                CollectionMethod = InvoiceCollectionMethod.AutoCharge,
                DueAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DunningState = DunningState.NotStarted,
                FinalizedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                HostedUrl = "hosted_url",
                Lines =
                [
                    new()
                    {
                        Amount = 0,
                        Kind = Kind.Subscription,
                        Quantity = 0,
                        Tax = 0,
                        TaxInclusive = true,
                        UnitAmount = 0,
                        AddonID = "addon_id",
                        Description = "description",
                        Name = "name",
                        PeriodEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        PeriodStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        PricingCaption = "pricing_caption",
                        PricingModel = AddonPricingModel.Flat,
                        ProductID = "product_id",
                        SubscriptionID = "subscription_id",
                        TaxRate = 0,
                    },
                ],
                Memo = "memo",
                NextReminderAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                NextRetryAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentMethodID = "payment_method_id",
                PaymentTermsDays = 0,
                Payments =
                [
                    new()
                    {
                        Amount = 0,
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        PaymentID = "payment_id",
                        RetryAttempt = 0,
                        Status = Payments::IntentStatus.Succeeded,
                    },
                ],
                PdfUrl = "pdf_url",
                ReminderSettings = new Snapshot()
                {
                    OffsetsMinutes = [0],
                    Paused = true,
                    RemindersEnabled = true,
                },
                ReviewDeadline = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvoiceReopenedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new InvoiceReopenedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                AllowedActions = [AllowedAction.Edit],
                AmountDue = 0,
                AmountPaid = 0,
                AmountRefunded = 0,
                BillingMode = BillingMode.Normal,
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Credits = 0,
                Currency = Currency.Aed,
                Customer = new()
                {
                    BillingAddress = new()
                    {
                        City = "city",
                        Country = CountryCode.Af,
                        State = "state",
                        Street = "street",
                        Zipcode = "zipcode",
                    },
                    CcEmails = ["string"],
                    CustomerID = "customer_id",
                    Email = "email",
                    TaxID = "tax_id",
                },
                DiscountIds = ["string"],
                EditableFields = [EditableField.Customer],
                Frequency = new OneTime(),
                InvoiceID = "invoice_id",
                Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
                RefundIds = ["string"],
                RetryCount = 0,
                ReviewRequired = true,
                RowVersion = 0,
                Status = InvoiceStatus.Open,
                SubscriptionIds = ["string"],
                Tags = [InvoiceTag.Refunded],
                Tax = 0,
                TotalAmount = 0,
                CollectionMethod = InvoiceCollectionMethod.AutoCharge,
                DueAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DunningState = DunningState.NotStarted,
                FinalizedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                HostedUrl = "hosted_url",
                Lines =
                [
                    new()
                    {
                        Amount = 0,
                        Kind = Kind.Subscription,
                        Quantity = 0,
                        Tax = 0,
                        TaxInclusive = true,
                        UnitAmount = 0,
                        AddonID = "addon_id",
                        Description = "description",
                        Name = "name",
                        PeriodEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        PeriodStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        PricingCaption = "pricing_caption",
                        PricingModel = AddonPricingModel.Flat,
                        ProductID = "product_id",
                        SubscriptionID = "subscription_id",
                        TaxRate = 0,
                    },
                ],
                Memo = "memo",
                NextReminderAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                NextRetryAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentMethodID = "payment_method_id",
                PaymentTermsDays = 0,
                Payments =
                [
                    new()
                    {
                        Amount = 0,
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        PaymentID = "payment_id",
                        RetryAttempt = 0,
                        Status = Payments::IntentStatus.Succeeded,
                    },
                ],
                PdfUrl = "pdf_url",
                ReminderSettings = new Snapshot()
                {
                    OffsetsMinutes = [0],
                    Paused = true,
                    RemindersEnabled = true,
                },
                ReviewDeadline = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvoiceSentSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new InvoiceSentWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                AllowedActions = [AllowedAction.Edit],
                AmountDue = 0,
                AmountPaid = 0,
                AmountRefunded = 0,
                BillingMode = BillingMode.Normal,
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Credits = 0,
                Currency = Currency.Aed,
                Customer = new()
                {
                    BillingAddress = new()
                    {
                        City = "city",
                        Country = CountryCode.Af,
                        State = "state",
                        Street = "street",
                        Zipcode = "zipcode",
                    },
                    CcEmails = ["string"],
                    CustomerID = "customer_id",
                    Email = "email",
                    TaxID = "tax_id",
                },
                DiscountIds = ["string"],
                EditableFields = [EditableField.Customer],
                Frequency = new OneTime(),
                InvoiceID = "invoice_id",
                Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
                RefundIds = ["string"],
                RetryCount = 0,
                ReviewRequired = true,
                RowVersion = 0,
                Status = InvoiceStatus.Open,
                SubscriptionIds = ["string"],
                Tags = [InvoiceTag.Refunded],
                Tax = 0,
                TotalAmount = 0,
                CollectionMethod = InvoiceCollectionMethod.AutoCharge,
                DueAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DunningState = DunningState.NotStarted,
                FinalizedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                HostedUrl = "hosted_url",
                Lines =
                [
                    new()
                    {
                        Amount = 0,
                        Kind = Kind.Subscription,
                        Quantity = 0,
                        Tax = 0,
                        TaxInclusive = true,
                        UnitAmount = 0,
                        AddonID = "addon_id",
                        Description = "description",
                        Name = "name",
                        PeriodEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        PeriodStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        PricingCaption = "pricing_caption",
                        PricingModel = AddonPricingModel.Flat,
                        ProductID = "product_id",
                        SubscriptionID = "subscription_id",
                        TaxRate = 0,
                    },
                ],
                Memo = "memo",
                NextReminderAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                NextRetryAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentMethodID = "payment_method_id",
                PaymentTermsDays = 0,
                Payments =
                [
                    new()
                    {
                        Amount = 0,
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        PaymentID = "payment_id",
                        RetryAttempt = 0,
                        Status = Payments::IntentStatus.Succeeded,
                    },
                ],
                PdfUrl = "pdf_url",
                ReminderSettings = new Snapshot()
                {
                    OffsetsMinutes = [0],
                    Paused = true,
                    RemindersEnabled = true,
                },
                ReviewDeadline = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvoiceVoidedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new InvoiceVoidedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                AllowedActions = [AllowedAction.Edit],
                AmountDue = 0,
                AmountPaid = 0,
                AmountRefunded = 0,
                BillingMode = BillingMode.Normal,
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Credits = 0,
                Currency = Currency.Aed,
                Customer = new()
                {
                    BillingAddress = new()
                    {
                        City = "city",
                        Country = CountryCode.Af,
                        State = "state",
                        Street = "street",
                        Zipcode = "zipcode",
                    },
                    CcEmails = ["string"],
                    CustomerID = "customer_id",
                    Email = "email",
                    TaxID = "tax_id",
                },
                DiscountIds = ["string"],
                EditableFields = [EditableField.Customer],
                Frequency = new OneTime(),
                InvoiceID = "invoice_id",
                Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
                RefundIds = ["string"],
                RetryCount = 0,
                ReviewRequired = true,
                RowVersion = 0,
                Status = InvoiceStatus.Open,
                SubscriptionIds = ["string"],
                Tags = [InvoiceTag.Refunded],
                Tax = 0,
                TotalAmount = 0,
                CollectionMethod = InvoiceCollectionMethod.AutoCharge,
                DueAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DunningState = DunningState.NotStarted,
                FinalizedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                HostedUrl = "hosted_url",
                Lines =
                [
                    new()
                    {
                        Amount = 0,
                        Kind = Kind.Subscription,
                        Quantity = 0,
                        Tax = 0,
                        TaxInclusive = true,
                        UnitAmount = 0,
                        AddonID = "addon_id",
                        Description = "description",
                        Name = "name",
                        PeriodEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        PeriodStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        PricingCaption = "pricing_caption",
                        PricingModel = AddonPricingModel.Flat,
                        ProductID = "product_id",
                        SubscriptionID = "subscription_id",
                        TaxRate = 0,
                    },
                ],
                Memo = "memo",
                NextReminderAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                NextRetryAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentMethodID = "payment_method_id",
                PaymentTermsDays = 0,
                Payments =
                [
                    new()
                    {
                        Amount = 0,
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        PaymentID = "payment_id",
                        RetryAttempt = 0,
                        Status = Payments::IntentStatus.Succeeded,
                    },
                ],
                PdfUrl = "pdf_url",
                ReminderSettings = new Snapshot()
                {
                    OffsetsMinutes = [0],
                    Paused = true,
                    RemindersEnabled = true,
                },
                ReviewDeadline = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void LicenseKeyCreatedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new LicenseKeyCreatedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                ID = "lic_123",
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2024-01-01T00:00:00Z"),
                CustomerID = "cus_123",
                InstancesCount = 0,
                Key = "key",
                ProductID = "product_id",
                Source = LicenseKeySource.Auto,
                Status = LicenseKeyStatus.Active,
                ActivationsLimit = 5,
                ExpiresAt = DateTimeOffset.Parse("2024-12-31T23:59:59Z"),
                ExternalLicenseID = "external_license_id",
                PaymentID = "payment_id",
                SubscriptionID = "subscription_id",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void PaymentCancelledSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new PaymentCancelledWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                AcceptedPolicies =
                [
                    new()
                    {
                        BrandID = "brand_id",
                        TermsOfService = "terms_of_service",
                        PrivacyPolicy = "privacy_policy",
                        RefundPolicy = "refund_policy",
                    },
                ],
                Billing = new()
                {
                    Country = CountryCode.Af,
                    City = "city",
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Currency = Currency.Aed,
                Customer = new()
                {
                    CustomerID = "customer_id",
                    Email = "email",
                    Name = "name",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    PhoneNumber = "phone_number",
                },
                DigitalProductsDelivered = true,
                Disputes =
                [
                    new()
                    {
                        Amount = "amount",
                        BusinessID = "business_id",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Currency = "currency",
                        DisputeID = "dispute_id",
                        DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
                        DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
                        PaymentID = "payment_id",
                        RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Fee = new() { Amount = 0, Currency = Currency.Aed },
                        IsResolvedByRdr = true,
                        Remarks = "remarks",
                    },
                ],
                IncludesUsage = true,
                IsMultiSubscription = true,
                IsUpdatePaymentMethod = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PaymentID = "payment_id",
                PaymentProvider = Payments::PaymentProvider.Stripe,
                Refunds =
                [
                    new()
                    {
                        BusinessID = "business_id",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        IsPartial = true,
                        IsRefundedByEthoca = true,
                        PaymentID = "payment_id",
                        RefundID = "refund_id",
                        Status = Refunds::RefundStatus.Succeeded,
                        Amount = 0,
                        Currency = Currency.Aed,
                        NetworkReference = "network_reference",
                        NetworkReferenceType =
                            Refunds::RefundNetworkReferenceType.AcquirerReferenceNumber,
                        NetworkReferenceUpdatedAt = DateTimeOffset.Parse(
                            "2019-12-27T18:11:19.117Z"
                        ),
                        Reason = "reason",
                    },
                ],
                RetryAttempt = 0,
                ServicePeriods =
                [
                    new()
                    {
                        EndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        ProrationFactor = "1",
                        StartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        SubscriptionID = "subscription_id",
                    },
                ],
                SettlementAmount = 0,
                SettlementCurrency = Currency.Aed,
                SubscriptionIds = ["string"],
                TermsAccepted = true,
                TotalAmount = 0,
                CardExpMonth = "card_exp_month",
                CardExpYear = "card_exp_year",
                CardHolderName = "card_holder_name",
                CardIssuingCountry = CountryCode.Af,
                CardLastFour = "card_last_four",
                CardNetwork = "card_network",
                CardType = "card_type",
                ChargeType = Payments::ChargeType.New,
                CheckoutSessionID = "checkout_session_id",
                CustomFieldResponses = [new() { Key = "key", Value = "value" }],
                DiscountID = "discount_id",
                Discounts =
                [
                    new()
                    {
                        Amount = 0,
                        BusinessID = "business_id",
                        Code = "code",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        DiscountID = "discount_id",
                        Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                        Position = 0,
                        PreserveOnPlanChange = true,
                        RestrictedTo = ["string"],
                        TimesUsed = 0,
                        Type = DiscountType.Flat,
                        CyclesRemaining = 0,
                        ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Name = "name",
                        SubscriptionCycles = 0,
                        UsageLimit = 0,
                    },
                ],
                ErrorCode = "error_code",
                ErrorMessage = "error_message",
                InvoiceID = "invoice_id",
                InvoiceUrl = "invoice_url",
                PaymentLink = "payment_link",
                PaymentMethod = "payment_method",
                PaymentMethodID = "payment_method_id",
                PaymentMethodType = "payment_method_type",
                ProductCart =
                [
                    new()
                    {
                        ProductID = "product_id",
                        Quantity = 0,
                        Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                    },
                ],
                RefundStatus = Payments::PaymentRefundStatus.Partial,
                SettlementFee = 0,
                SettlementTax = 0,
                Status = Payments::IntentStatus.Succeeded,
                SubscriptionID = "subscription_id",
                Tax = 0,
                TermsAcceptedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ThreeDSFlow = Payments::ThreeDSFlow.Challenge,
                ThreeDSStatus = Payments::ThreeDSStatus.Authenticated,
                ThreeDSVersion = "three_ds_version",
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void PaymentFailedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new PaymentFailedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                AcceptedPolicies =
                [
                    new()
                    {
                        BrandID = "brand_id",
                        TermsOfService = "terms_of_service",
                        PrivacyPolicy = "privacy_policy",
                        RefundPolicy = "refund_policy",
                    },
                ],
                Billing = new()
                {
                    Country = CountryCode.Af,
                    City = "city",
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Currency = Currency.Aed,
                Customer = new()
                {
                    CustomerID = "customer_id",
                    Email = "email",
                    Name = "name",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    PhoneNumber = "phone_number",
                },
                DigitalProductsDelivered = true,
                Disputes =
                [
                    new()
                    {
                        Amount = "amount",
                        BusinessID = "business_id",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Currency = "currency",
                        DisputeID = "dispute_id",
                        DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
                        DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
                        PaymentID = "payment_id",
                        RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Fee = new() { Amount = 0, Currency = Currency.Aed },
                        IsResolvedByRdr = true,
                        Remarks = "remarks",
                    },
                ],
                IncludesUsage = true,
                IsMultiSubscription = true,
                IsUpdatePaymentMethod = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PaymentID = "payment_id",
                PaymentProvider = Payments::PaymentProvider.Stripe,
                Refunds =
                [
                    new()
                    {
                        BusinessID = "business_id",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        IsPartial = true,
                        IsRefundedByEthoca = true,
                        PaymentID = "payment_id",
                        RefundID = "refund_id",
                        Status = Refunds::RefundStatus.Succeeded,
                        Amount = 0,
                        Currency = Currency.Aed,
                        NetworkReference = "network_reference",
                        NetworkReferenceType =
                            Refunds::RefundNetworkReferenceType.AcquirerReferenceNumber,
                        NetworkReferenceUpdatedAt = DateTimeOffset.Parse(
                            "2019-12-27T18:11:19.117Z"
                        ),
                        Reason = "reason",
                    },
                ],
                RetryAttempt = 0,
                ServicePeriods =
                [
                    new()
                    {
                        EndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        ProrationFactor = "1",
                        StartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        SubscriptionID = "subscription_id",
                    },
                ],
                SettlementAmount = 0,
                SettlementCurrency = Currency.Aed,
                SubscriptionIds = ["string"],
                TermsAccepted = true,
                TotalAmount = 0,
                CardExpMonth = "card_exp_month",
                CardExpYear = "card_exp_year",
                CardHolderName = "card_holder_name",
                CardIssuingCountry = CountryCode.Af,
                CardLastFour = "card_last_four",
                CardNetwork = "card_network",
                CardType = "card_type",
                ChargeType = Payments::ChargeType.New,
                CheckoutSessionID = "checkout_session_id",
                CustomFieldResponses = [new() { Key = "key", Value = "value" }],
                DiscountID = "discount_id",
                Discounts =
                [
                    new()
                    {
                        Amount = 0,
                        BusinessID = "business_id",
                        Code = "code",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        DiscountID = "discount_id",
                        Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                        Position = 0,
                        PreserveOnPlanChange = true,
                        RestrictedTo = ["string"],
                        TimesUsed = 0,
                        Type = DiscountType.Flat,
                        CyclesRemaining = 0,
                        ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Name = "name",
                        SubscriptionCycles = 0,
                        UsageLimit = 0,
                    },
                ],
                ErrorCode = "error_code",
                ErrorMessage = "error_message",
                InvoiceID = "invoice_id",
                InvoiceUrl = "invoice_url",
                PaymentLink = "payment_link",
                PaymentMethod = "payment_method",
                PaymentMethodID = "payment_method_id",
                PaymentMethodType = "payment_method_type",
                ProductCart =
                [
                    new()
                    {
                        ProductID = "product_id",
                        Quantity = 0,
                        Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                    },
                ],
                RefundStatus = Payments::PaymentRefundStatus.Partial,
                SettlementFee = 0,
                SettlementTax = 0,
                Status = Payments::IntentStatus.Succeeded,
                SubscriptionID = "subscription_id",
                Tax = 0,
                TermsAcceptedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ThreeDSFlow = Payments::ThreeDSFlow.Challenge,
                ThreeDSStatus = Payments::ThreeDSStatus.Authenticated,
                ThreeDSVersion = "three_ds_version",
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void PaymentProcessingSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new PaymentProcessingWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                AcceptedPolicies =
                [
                    new()
                    {
                        BrandID = "brand_id",
                        TermsOfService = "terms_of_service",
                        PrivacyPolicy = "privacy_policy",
                        RefundPolicy = "refund_policy",
                    },
                ],
                Billing = new()
                {
                    Country = CountryCode.Af,
                    City = "city",
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Currency = Currency.Aed,
                Customer = new()
                {
                    CustomerID = "customer_id",
                    Email = "email",
                    Name = "name",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    PhoneNumber = "phone_number",
                },
                DigitalProductsDelivered = true,
                Disputes =
                [
                    new()
                    {
                        Amount = "amount",
                        BusinessID = "business_id",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Currency = "currency",
                        DisputeID = "dispute_id",
                        DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
                        DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
                        PaymentID = "payment_id",
                        RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Fee = new() { Amount = 0, Currency = Currency.Aed },
                        IsResolvedByRdr = true,
                        Remarks = "remarks",
                    },
                ],
                IncludesUsage = true,
                IsMultiSubscription = true,
                IsUpdatePaymentMethod = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PaymentID = "payment_id",
                PaymentProvider = Payments::PaymentProvider.Stripe,
                Refunds =
                [
                    new()
                    {
                        BusinessID = "business_id",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        IsPartial = true,
                        IsRefundedByEthoca = true,
                        PaymentID = "payment_id",
                        RefundID = "refund_id",
                        Status = Refunds::RefundStatus.Succeeded,
                        Amount = 0,
                        Currency = Currency.Aed,
                        NetworkReference = "network_reference",
                        NetworkReferenceType =
                            Refunds::RefundNetworkReferenceType.AcquirerReferenceNumber,
                        NetworkReferenceUpdatedAt = DateTimeOffset.Parse(
                            "2019-12-27T18:11:19.117Z"
                        ),
                        Reason = "reason",
                    },
                ],
                RetryAttempt = 0,
                ServicePeriods =
                [
                    new()
                    {
                        EndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        ProrationFactor = "1",
                        StartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        SubscriptionID = "subscription_id",
                    },
                ],
                SettlementAmount = 0,
                SettlementCurrency = Currency.Aed,
                SubscriptionIds = ["string"],
                TermsAccepted = true,
                TotalAmount = 0,
                CardExpMonth = "card_exp_month",
                CardExpYear = "card_exp_year",
                CardHolderName = "card_holder_name",
                CardIssuingCountry = CountryCode.Af,
                CardLastFour = "card_last_four",
                CardNetwork = "card_network",
                CardType = "card_type",
                ChargeType = Payments::ChargeType.New,
                CheckoutSessionID = "checkout_session_id",
                CustomFieldResponses = [new() { Key = "key", Value = "value" }],
                DiscountID = "discount_id",
                Discounts =
                [
                    new()
                    {
                        Amount = 0,
                        BusinessID = "business_id",
                        Code = "code",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        DiscountID = "discount_id",
                        Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                        Position = 0,
                        PreserveOnPlanChange = true,
                        RestrictedTo = ["string"],
                        TimesUsed = 0,
                        Type = DiscountType.Flat,
                        CyclesRemaining = 0,
                        ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Name = "name",
                        SubscriptionCycles = 0,
                        UsageLimit = 0,
                    },
                ],
                ErrorCode = "error_code",
                ErrorMessage = "error_message",
                InvoiceID = "invoice_id",
                InvoiceUrl = "invoice_url",
                PaymentLink = "payment_link",
                PaymentMethod = "payment_method",
                PaymentMethodID = "payment_method_id",
                PaymentMethodType = "payment_method_type",
                ProductCart =
                [
                    new()
                    {
                        ProductID = "product_id",
                        Quantity = 0,
                        Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                    },
                ],
                RefundStatus = Payments::PaymentRefundStatus.Partial,
                SettlementFee = 0,
                SettlementTax = 0,
                Status = Payments::IntentStatus.Succeeded,
                SubscriptionID = "subscription_id",
                Tax = 0,
                TermsAcceptedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ThreeDSFlow = Payments::ThreeDSFlow.Challenge,
                ThreeDSStatus = Payments::ThreeDSStatus.Authenticated,
                ThreeDSVersion = "three_ds_version",
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void PaymentSucceededSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new PaymentSucceededWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                AcceptedPolicies =
                [
                    new()
                    {
                        BrandID = "brand_id",
                        TermsOfService = "terms_of_service",
                        PrivacyPolicy = "privacy_policy",
                        RefundPolicy = "refund_policy",
                    },
                ],
                Billing = new()
                {
                    Country = CountryCode.Af,
                    City = "city",
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Currency = Currency.Aed,
                Customer = new()
                {
                    CustomerID = "customer_id",
                    Email = "email",
                    Name = "name",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    PhoneNumber = "phone_number",
                },
                DigitalProductsDelivered = true,
                Disputes =
                [
                    new()
                    {
                        Amount = "amount",
                        BusinessID = "business_id",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Currency = "currency",
                        DisputeID = "dispute_id",
                        DisputeStage = Disputes::DisputeDisputeStage.PreDispute,
                        DisputeStatus = Disputes::DisputeDisputeStatus.DisputeOpened,
                        PaymentID = "payment_id",
                        RespondBy = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Fee = new() { Amount = 0, Currency = Currency.Aed },
                        IsResolvedByRdr = true,
                        Remarks = "remarks",
                    },
                ],
                IncludesUsage = true,
                IsMultiSubscription = true,
                IsUpdatePaymentMethod = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PaymentID = "payment_id",
                PaymentProvider = Payments::PaymentProvider.Stripe,
                Refunds =
                [
                    new()
                    {
                        BusinessID = "business_id",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        IsPartial = true,
                        IsRefundedByEthoca = true,
                        PaymentID = "payment_id",
                        RefundID = "refund_id",
                        Status = Refunds::RefundStatus.Succeeded,
                        Amount = 0,
                        Currency = Currency.Aed,
                        NetworkReference = "network_reference",
                        NetworkReferenceType =
                            Refunds::RefundNetworkReferenceType.AcquirerReferenceNumber,
                        NetworkReferenceUpdatedAt = DateTimeOffset.Parse(
                            "2019-12-27T18:11:19.117Z"
                        ),
                        Reason = "reason",
                    },
                ],
                RetryAttempt = 0,
                ServicePeriods =
                [
                    new()
                    {
                        EndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        ProrationFactor = "1",
                        StartsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        SubscriptionID = "subscription_id",
                    },
                ],
                SettlementAmount = 0,
                SettlementCurrency = Currency.Aed,
                SubscriptionIds = ["string"],
                TermsAccepted = true,
                TotalAmount = 0,
                CardExpMonth = "card_exp_month",
                CardExpYear = "card_exp_year",
                CardHolderName = "card_holder_name",
                CardIssuingCountry = CountryCode.Af,
                CardLastFour = "card_last_four",
                CardNetwork = "card_network",
                CardType = "card_type",
                ChargeType = Payments::ChargeType.New,
                CheckoutSessionID = "checkout_session_id",
                CustomFieldResponses = [new() { Key = "key", Value = "value" }],
                DiscountID = "discount_id",
                Discounts =
                [
                    new()
                    {
                        Amount = 0,
                        BusinessID = "business_id",
                        Code = "code",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        DiscountID = "discount_id",
                        Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                        Position = 0,
                        PreserveOnPlanChange = true,
                        RestrictedTo = ["string"],
                        TimesUsed = 0,
                        Type = DiscountType.Flat,
                        CyclesRemaining = 0,
                        ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Name = "name",
                        SubscriptionCycles = 0,
                        UsageLimit = 0,
                    },
                ],
                ErrorCode = "error_code",
                ErrorMessage = "error_message",
                InvoiceID = "invoice_id",
                InvoiceUrl = "invoice_url",
                PaymentLink = "payment_link",
                PaymentMethod = "payment_method",
                PaymentMethodID = "payment_method_id",
                PaymentMethodType = "payment_method_type",
                ProductCart =
                [
                    new()
                    {
                        ProductID = "product_id",
                        Quantity = 0,
                        Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                    },
                ],
                RefundStatus = Payments::PaymentRefundStatus.Partial,
                SettlementFee = 0,
                SettlementTax = 0,
                Status = Payments::IntentStatus.Succeeded,
                SubscriptionID = "subscription_id",
                Tax = 0,
                TermsAcceptedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ThreeDSFlow = Payments::ThreeDSFlow.Challenge,
                ThreeDSStatus = Payments::ThreeDSStatus.Authenticated,
                ThreeDSVersion = "three_ds_version",
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void PayoutCreatedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new PayoutCreatedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                STAINLESS_FIXME_Amount = 0,
                STAINLESS_FIXME_BusinessID = "business_id",
                STAINLESS_FIXME_Chargebacks = 0,
                STAINLESS_FIXME_CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_Currency = Currency.Aed,
                STAINLESS_FIXME_Fee = 0,
                STAINLESS_FIXME_PaymentMethod = "payment_method",
                STAINLESS_FIXME_PayoutID = "payout_id",
                STAINLESS_FIXME_Refunds = 0,
                STAINLESS_FIXME_Status = STAINLESS_FIXME_Status.STAINLESS_FIXME_NotInitiated,
                STAINLESS_FIXME_Tax = 0,
                STAINLESS_FIXME_UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_Name = "name",
                STAINLESS_FIXME_PayoutDocumentUrl = "payout_document_url",
                STAINLESS_FIXME_Remarks = "remarks",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void PayoutFailedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new PayoutFailedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                STAINLESS_FIXME_Amount = 0,
                STAINLESS_FIXME_BusinessID = "business_id",
                STAINLESS_FIXME_Chargebacks = 0,
                STAINLESS_FIXME_CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_Currency = Currency.Aed,
                STAINLESS_FIXME_Fee = 0,
                STAINLESS_FIXME_PaymentMethod = "payment_method",
                STAINLESS_FIXME_PayoutID = "payout_id",
                STAINLESS_FIXME_Refunds = 0,
                STAINLESS_FIXME_Status = STAINLESS_FIXME_Status.STAINLESS_FIXME_NotInitiated,
                STAINLESS_FIXME_Tax = 0,
                STAINLESS_FIXME_UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_Name = "name",
                STAINLESS_FIXME_PayoutDocumentUrl = "payout_document_url",
                STAINLESS_FIXME_Remarks = "remarks",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void PayoutInProgressSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new PayoutInProgressWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                STAINLESS_FIXME_Amount = 0,
                STAINLESS_FIXME_BusinessID = "business_id",
                STAINLESS_FIXME_Chargebacks = 0,
                STAINLESS_FIXME_CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_Currency = Currency.Aed,
                STAINLESS_FIXME_Fee = 0,
                STAINLESS_FIXME_PaymentMethod = "payment_method",
                STAINLESS_FIXME_PayoutID = "payout_id",
                STAINLESS_FIXME_Refunds = 0,
                STAINLESS_FIXME_Status = STAINLESS_FIXME_Status.STAINLESS_FIXME_NotInitiated,
                STAINLESS_FIXME_Tax = 0,
                STAINLESS_FIXME_UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_Name = "name",
                STAINLESS_FIXME_PayoutDocumentUrl = "payout_document_url",
                STAINLESS_FIXME_Remarks = "remarks",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void PayoutOnHoldSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new PayoutOnHoldWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                STAINLESS_FIXME_Amount = 0,
                STAINLESS_FIXME_BusinessID = "business_id",
                STAINLESS_FIXME_Chargebacks = 0,
                STAINLESS_FIXME_CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_Currency = Currency.Aed,
                STAINLESS_FIXME_Fee = 0,
                STAINLESS_FIXME_PaymentMethod = "payment_method",
                STAINLESS_FIXME_PayoutID = "payout_id",
                STAINLESS_FIXME_Refunds = 0,
                STAINLESS_FIXME_Status = STAINLESS_FIXME_Status.STAINLESS_FIXME_NotInitiated,
                STAINLESS_FIXME_Tax = 0,
                STAINLESS_FIXME_UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_Name = "name",
                STAINLESS_FIXME_PayoutDocumentUrl = "payout_document_url",
                STAINLESS_FIXME_Remarks = "remarks",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void PayoutSuccessSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new PayoutSuccessWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                STAINLESS_FIXME_Amount = 0,
                STAINLESS_FIXME_BusinessID = "business_id",
                STAINLESS_FIXME_Chargebacks = 0,
                STAINLESS_FIXME_CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_Currency = Currency.Aed,
                STAINLESS_FIXME_Fee = 0,
                STAINLESS_FIXME_PaymentMethod = "payment_method",
                STAINLESS_FIXME_PayoutID = "payout_id",
                STAINLESS_FIXME_Refunds = 0,
                STAINLESS_FIXME_Status = STAINLESS_FIXME_Status.STAINLESS_FIXME_NotInitiated,
                STAINLESS_FIXME_Tax = 0,
                STAINLESS_FIXME_UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_Name = "name",
                STAINLESS_FIXME_PayoutDocumentUrl = "payout_document_url",
                STAINLESS_FIXME_Remarks = "remarks",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ProductCreatedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new ProductCreatedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditEntitlements =
                [
                    new()
                    {
                        ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        AutoTopUp = new()
                        {
                            Enabled = true,
                            Credits = "credits",
                            MaxRefillsPerPeriod = 0,
                            Threshold = "threshold",
                        },
                        CreditEntitlementID = "credit_entitlement_id",
                        CreditEntitlementName = "credit_entitlement_name",
                        CreditEntitlementUnit = "credit_entitlement_unit",
                        CreditsAmount = "credits_amount",
                        ExpiresAtRenewal = true,
                        OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                        OverageEnabled = true,
                        ProrationBehavior = CbbProrationBehavior.Prorate,
                        RolloverEnabled = true,
                        TrialCreditsExpireAfterTrial = true,
                        Currency = Currency.Aed,
                        ExpiresAfterDays = 0,
                        LowBalanceThresholdPercent = 0,
                        MaxRolloverCount = 0,
                        OverageLimit = "overage_limit",
                        PricePerUnit = "price_per_unit",
                        RolloverPercentage = 0,
                        RolloverTimeframeCount = 0,
                        RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                        TrialCredits = "trial_credits",
                    },
                ],
                Entitlements =
                [
                    new()
                    {
                        ID = "id",
                        IntegrationConfig = new IntegrationConfigResponseFeatureFlagConfig()
                        {
                            FeatureID = "feature_id",
                            FeatureType = FeatureType.Boolean,
                        },
                        IntegrationType = EntitlementIntegrationType.Discord,
                        Name = "name",
                        Description = "description",
                    },
                ],
                IsRecurring = true,
                LicenseKeyEnabled = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                Price = new OneTimePrice()
                {
                    Currency = Currency.Aed,
                    PriceValue = 0,
                    Discount = 0,
                    DiscountBps = 0,
                    PayWhatYouWant = true,
                    PurchasingPowerParity = true,
                    SuggestedPrice = 0,
                    TaxInclusive = true,
                },
                ProductID = "product_id",
                TaxCategory = TaxCategory.DigitalProducts,
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Addons = ["string"],
                Description = "description",
                DigitalProductDelivery = new()
                {
                    Files =
                    [
                        new()
                        {
                            DownloadUrl = "download_url",
                            ExpiresIn = 0,
                            FileID = "file_id",
                            Filename = "filename",
                            ContentType = "content_type",
                            FileSize = 0,
                        },
                    ],
                    ExternalUrl = "external_url",
                    Instructions = "instructions",
                },
                Image = "image",
                LicenseKeyActivationMessage = "license_key_activation_message",
                LicenseKeyActivationsLimit = 0,
                LicenseKeyDuration = new()
                {
                    Count = 0,
                    Interval = Subscriptions::TimeInterval.Day,
                },
                Name = "name",
                PricingMode = PricingMode.ByCurrency,
                ProductCollectionID = "product_collection_id",
                ReceiptNote = "receipt_note",
                STAINLESS_FIXME_IsArchived = true,
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ProductUpdatedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new ProductUpdatedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditEntitlements =
                [
                    new()
                    {
                        ID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                        AutoTopUp = new()
                        {
                            Enabled = true,
                            Credits = "credits",
                            MaxRefillsPerPeriod = 0,
                            Threshold = "threshold",
                        },
                        CreditEntitlementID = "credit_entitlement_id",
                        CreditEntitlementName = "credit_entitlement_name",
                        CreditEntitlementUnit = "credit_entitlement_unit",
                        CreditsAmount = "credits_amount",
                        ExpiresAtRenewal = true,
                        OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                        OverageEnabled = true,
                        ProrationBehavior = CbbProrationBehavior.Prorate,
                        RolloverEnabled = true,
                        TrialCreditsExpireAfterTrial = true,
                        Currency = Currency.Aed,
                        ExpiresAfterDays = 0,
                        LowBalanceThresholdPercent = 0,
                        MaxRolloverCount = 0,
                        OverageLimit = "overage_limit",
                        PricePerUnit = "price_per_unit",
                        RolloverPercentage = 0,
                        RolloverTimeframeCount = 0,
                        RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                        TrialCredits = "trial_credits",
                    },
                ],
                Entitlements =
                [
                    new()
                    {
                        ID = "id",
                        IntegrationConfig = new IntegrationConfigResponseFeatureFlagConfig()
                        {
                            FeatureID = "feature_id",
                            FeatureType = FeatureType.Boolean,
                        },
                        IntegrationType = EntitlementIntegrationType.Discord,
                        Name = "name",
                        Description = "description",
                    },
                ],
                IsRecurring = true,
                LicenseKeyEnabled = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                Price = new OneTimePrice()
                {
                    Currency = Currency.Aed,
                    PriceValue = 0,
                    Discount = 0,
                    DiscountBps = 0,
                    PayWhatYouWant = true,
                    PurchasingPowerParity = true,
                    SuggestedPrice = 0,
                    TaxInclusive = true,
                },
                ProductID = "product_id",
                TaxCategory = TaxCategory.DigitalProducts,
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Addons = ["string"],
                Description = "description",
                DigitalProductDelivery = new()
                {
                    Files =
                    [
                        new()
                        {
                            DownloadUrl = "download_url",
                            ExpiresIn = 0,
                            FileID = "file_id",
                            Filename = "filename",
                            ContentType = "content_type",
                            FileSize = 0,
                        },
                    ],
                    ExternalUrl = "external_url",
                    Instructions = "instructions",
                },
                Image = "image",
                LicenseKeyActivationMessage = "license_key_activation_message",
                LicenseKeyActivationsLimit = 0,
                LicenseKeyDuration = new()
                {
                    Count = 0,
                    Interval = Subscriptions::TimeInterval.Day,
                },
                Name = "name",
                PricingMode = PricingMode.ByCurrency,
                ProductCollectionID = "product_collection_id",
                ReceiptNote = "receipt_note",
                STAINLESS_FIXME_IsArchived = true,
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void RefundFailedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new RefundFailedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Customer = new()
                {
                    CustomerID = "customer_id",
                    Email = "email",
                    Name = "name",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    PhoneNumber = "phone_number",
                },
                IsPartial = true,
                IsRefundedByEthoca = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PaymentID = "payment_id",
                RefundID = "refund_id",
                Status = Refunds::RefundStatus.Succeeded,
                Amount = 0,
                Currency = Currency.Aed,
                Fee = new() { Amount = 0, Currency = Currency.Aed },
                NetworkReference = "network_reference",
                NetworkReferenceType = Refunds::RefundNetworkReferenceType.AcquirerReferenceNumber,
                NetworkReferenceUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Reason = "reason",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void RefundSucceededSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new RefundSucceededWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Customer = new()
                {
                    CustomerID = "customer_id",
                    Email = "email",
                    Name = "name",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    PhoneNumber = "phone_number",
                },
                IsPartial = true,
                IsRefundedByEthoca = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                PaymentID = "payment_id",
                RefundID = "refund_id",
                Status = Refunds::RefundStatus.Succeeded,
                Amount = 0,
                Currency = Currency.Aed,
                Fee = new() { Amount = 0, Currency = Currency.Aed },
                NetworkReference = "network_reference",
                NetworkReferenceType = Refunds::RefundNetworkReferenceType.AcquirerReferenceNumber,
                NetworkReferenceUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Reason = "reason",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SubscriptionActiveSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionActiveWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                Billing = new()
                {
                    Country = CountryCode.Af,
                    City = "city",
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                BillingMode = Subscriptions::BillingMode.Normal,
                BrandID = "brand_id",
                CancelAtNextBillingDate = true,
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditEntitlementCart =
                [
                    new()
                    {
                        AutoTopUp = new()
                        {
                            Enabled = true,
                            Credits = "credits",
                            MaxRefillsPerPeriod = 0,
                            Threshold = "threshold",
                        },
                        CreditEntitlementID = "credit_entitlement_id",
                        CreditEntitlementName = "credit_entitlement_name",
                        CreditsAmount = "credits_amount",
                        ExpiresAtRenewal = true,
                        OverageBalance = "overage_balance",
                        OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                        OverageEnabled = true,
                        ProductID = "product_id",
                        RemainingBalance = "remaining_balance",
                        RolloverEnabled = true,
                        Unit = "unit",
                        AutoTopUpPaused = true,
                        AutoTopUpRefillsThisPeriod = 0,
                        ExpiresAfterDays = 0,
                        LowBalanceThresholdPercent = 0,
                        MaxRolloverCount = 0,
                        OverageLimit = "overage_limit",
                        RolloverPercentage = 0,
                        RolloverTimeframeCount = 0,
                        RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                    },
                ],
                Currency = Currency.Aed,
                Customer = new()
                {
                    CustomerID = "customer_id",
                    Email = "email",
                    Name = "name",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    PhoneNumber = "phone_number",
                },
                HasPaymentMethod = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                MeterCreditEntitlementCart =
                [
                    new()
                    {
                        CreditEntitlementID = "credit_entitlement_id",
                        MeterID = "meter_id",
                        MeterName = "meter_name",
                        MeterUnitsPerCredit = "meter_units_per_credit",
                        ProductID = "product_id",
                    },
                ],
                Meters =
                [
                    new()
                    {
                        Currency = Currency.Aed,
                        FreeThreshold = 0,
                        MeasurementUnit = "measurement_unit",
                        MeterID = "meter_id",
                        Name = "name",
                        Description = "description",
                        PricePerUnit = "10.50",
                    },
                ],
                NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                OnDemand = true,
                PauseAtNextBillingDate = true,
                PaymentFrequencyCount = 0,
                PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                PreviousBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ProductID = "product_id",
                Quantity = 0,
                RecurringPreTaxAmount = 0,
                Status = Subscriptions::SubscriptionStatus.Pending,
                SubscriptionID = "subscription_id",
                SubscriptionPeriodCount = 0,
                SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
                TaxInclusive = true,
                TrialPeriodDays = 0,
                TrialType = Subscriptions::TrialType.None,
                CancellationComment = "cancellation_comment",
                CancellationFeedback = Subscriptions::CancellationFeedback.TooExpensive,
                CancelledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CancelledBy = new()
                {
                    ActorType = Subscriptions::ActorType.Customer,
                    Email = "email",
                    Name = "name",
                },
                CollectionMethod = InvoiceCollectionMethod.AutoCharge,
                CustomFieldResponses = [new() { Key = "key", Value = "value" }],
                CustomerBusinessName = "customer_business_name",
                DiscountCyclesRemaining = 0,
                DiscountID = "discount_id",
                Discounts =
                [
                    new()
                    {
                        Amount = 0,
                        BusinessID = "business_id",
                        Code = "code",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        DiscountID = "discount_id",
                        Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                        Position = 0,
                        PreserveOnPlanChange = true,
                        RestrictedTo = ["string"],
                        TimesUsed = 0,
                        Type = DiscountType.Flat,
                        CyclesRemaining = 0,
                        ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Name = "name",
                        SubscriptionCycles = 0,
                        UsageLimit = 0,
                    },
                ],
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PausedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentMethodID = "payment_method_id",
                PaymentTermsDays = 0,
                ResumesAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ScheduledChange = new()
                {
                    ID = "id",
                    Addons =
                    [
                        new()
                        {
                            AddonID = "addon_id",
                            Name = "name",
                            Quantity = 0,
                        },
                    ],
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PaymentFrequencyCount = 1,
                    PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                    ProductID = "product_id",
                    Quantity = 0,
                    RecurringPreTaxAmount = 70797,
                    TaxInclusive = false,
                    ProductDescription = "product_description",
                    ProductName = "product_name",
                },
                TaxID = "tax_id",
                TrialAmount = 0,
                TrialEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                TrialStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                UsageThresholdAmount = 0,
                UsageThresholdFailureAction = Subscriptions::UsageThresholdFailureAction.Hold,
                STAINLESS_FIXME_PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_PaymentID = "payment_id",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SubscriptionCancelledSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionCancelledWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                Billing = new()
                {
                    Country = CountryCode.Af,
                    City = "city",
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                BillingMode = Subscriptions::BillingMode.Normal,
                BrandID = "brand_id",
                CancelAtNextBillingDate = true,
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditEntitlementCart =
                [
                    new()
                    {
                        AutoTopUp = new()
                        {
                            Enabled = true,
                            Credits = "credits",
                            MaxRefillsPerPeriod = 0,
                            Threshold = "threshold",
                        },
                        CreditEntitlementID = "credit_entitlement_id",
                        CreditEntitlementName = "credit_entitlement_name",
                        CreditsAmount = "credits_amount",
                        ExpiresAtRenewal = true,
                        OverageBalance = "overage_balance",
                        OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                        OverageEnabled = true,
                        ProductID = "product_id",
                        RemainingBalance = "remaining_balance",
                        RolloverEnabled = true,
                        Unit = "unit",
                        AutoTopUpPaused = true,
                        AutoTopUpRefillsThisPeriod = 0,
                        ExpiresAfterDays = 0,
                        LowBalanceThresholdPercent = 0,
                        MaxRolloverCount = 0,
                        OverageLimit = "overage_limit",
                        RolloverPercentage = 0,
                        RolloverTimeframeCount = 0,
                        RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                    },
                ],
                Currency = Currency.Aed,
                Customer = new()
                {
                    CustomerID = "customer_id",
                    Email = "email",
                    Name = "name",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    PhoneNumber = "phone_number",
                },
                HasPaymentMethod = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                MeterCreditEntitlementCart =
                [
                    new()
                    {
                        CreditEntitlementID = "credit_entitlement_id",
                        MeterID = "meter_id",
                        MeterName = "meter_name",
                        MeterUnitsPerCredit = "meter_units_per_credit",
                        ProductID = "product_id",
                    },
                ],
                Meters =
                [
                    new()
                    {
                        Currency = Currency.Aed,
                        FreeThreshold = 0,
                        MeasurementUnit = "measurement_unit",
                        MeterID = "meter_id",
                        Name = "name",
                        Description = "description",
                        PricePerUnit = "10.50",
                    },
                ],
                NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                OnDemand = true,
                PauseAtNextBillingDate = true,
                PaymentFrequencyCount = 0,
                PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                PreviousBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ProductID = "product_id",
                Quantity = 0,
                RecurringPreTaxAmount = 0,
                Status = Subscriptions::SubscriptionStatus.Pending,
                SubscriptionID = "subscription_id",
                SubscriptionPeriodCount = 0,
                SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
                TaxInclusive = true,
                TrialPeriodDays = 0,
                TrialType = Subscriptions::TrialType.None,
                CancellationComment = "cancellation_comment",
                CancellationFeedback = Subscriptions::CancellationFeedback.TooExpensive,
                CancelledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CancelledBy = new()
                {
                    ActorType = Subscriptions::ActorType.Customer,
                    Email = "email",
                    Name = "name",
                },
                CollectionMethod = InvoiceCollectionMethod.AutoCharge,
                CustomFieldResponses = [new() { Key = "key", Value = "value" }],
                CustomerBusinessName = "customer_business_name",
                DiscountCyclesRemaining = 0,
                DiscountID = "discount_id",
                Discounts =
                [
                    new()
                    {
                        Amount = 0,
                        BusinessID = "business_id",
                        Code = "code",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        DiscountID = "discount_id",
                        Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                        Position = 0,
                        PreserveOnPlanChange = true,
                        RestrictedTo = ["string"],
                        TimesUsed = 0,
                        Type = DiscountType.Flat,
                        CyclesRemaining = 0,
                        ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Name = "name",
                        SubscriptionCycles = 0,
                        UsageLimit = 0,
                    },
                ],
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PausedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentMethodID = "payment_method_id",
                PaymentTermsDays = 0,
                ResumesAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ScheduledChange = new()
                {
                    ID = "id",
                    Addons =
                    [
                        new()
                        {
                            AddonID = "addon_id",
                            Name = "name",
                            Quantity = 0,
                        },
                    ],
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PaymentFrequencyCount = 1,
                    PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                    ProductID = "product_id",
                    Quantity = 0,
                    RecurringPreTaxAmount = 70797,
                    TaxInclusive = false,
                    ProductDescription = "product_description",
                    ProductName = "product_name",
                },
                TaxID = "tax_id",
                TrialAmount = 0,
                TrialEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                TrialStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                UsageThresholdAmount = 0,
                UsageThresholdFailureAction = Subscriptions::UsageThresholdFailureAction.Hold,
                STAINLESS_FIXME_PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_PaymentID = "payment_id",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SubscriptionExpiredSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionExpiredWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                Billing = new()
                {
                    Country = CountryCode.Af,
                    City = "city",
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                BillingMode = Subscriptions::BillingMode.Normal,
                BrandID = "brand_id",
                CancelAtNextBillingDate = true,
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditEntitlementCart =
                [
                    new()
                    {
                        AutoTopUp = new()
                        {
                            Enabled = true,
                            Credits = "credits",
                            MaxRefillsPerPeriod = 0,
                            Threshold = "threshold",
                        },
                        CreditEntitlementID = "credit_entitlement_id",
                        CreditEntitlementName = "credit_entitlement_name",
                        CreditsAmount = "credits_amount",
                        ExpiresAtRenewal = true,
                        OverageBalance = "overage_balance",
                        OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                        OverageEnabled = true,
                        ProductID = "product_id",
                        RemainingBalance = "remaining_balance",
                        RolloverEnabled = true,
                        Unit = "unit",
                        AutoTopUpPaused = true,
                        AutoTopUpRefillsThisPeriod = 0,
                        ExpiresAfterDays = 0,
                        LowBalanceThresholdPercent = 0,
                        MaxRolloverCount = 0,
                        OverageLimit = "overage_limit",
                        RolloverPercentage = 0,
                        RolloverTimeframeCount = 0,
                        RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                    },
                ],
                Currency = Currency.Aed,
                Customer = new()
                {
                    CustomerID = "customer_id",
                    Email = "email",
                    Name = "name",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    PhoneNumber = "phone_number",
                },
                HasPaymentMethod = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                MeterCreditEntitlementCart =
                [
                    new()
                    {
                        CreditEntitlementID = "credit_entitlement_id",
                        MeterID = "meter_id",
                        MeterName = "meter_name",
                        MeterUnitsPerCredit = "meter_units_per_credit",
                        ProductID = "product_id",
                    },
                ],
                Meters =
                [
                    new()
                    {
                        Currency = Currency.Aed,
                        FreeThreshold = 0,
                        MeasurementUnit = "measurement_unit",
                        MeterID = "meter_id",
                        Name = "name",
                        Description = "description",
                        PricePerUnit = "10.50",
                    },
                ],
                NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                OnDemand = true,
                PauseAtNextBillingDate = true,
                PaymentFrequencyCount = 0,
                PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                PreviousBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ProductID = "product_id",
                Quantity = 0,
                RecurringPreTaxAmount = 0,
                Status = Subscriptions::SubscriptionStatus.Pending,
                SubscriptionID = "subscription_id",
                SubscriptionPeriodCount = 0,
                SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
                TaxInclusive = true,
                TrialPeriodDays = 0,
                TrialType = Subscriptions::TrialType.None,
                CancellationComment = "cancellation_comment",
                CancellationFeedback = Subscriptions::CancellationFeedback.TooExpensive,
                CancelledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CancelledBy = new()
                {
                    ActorType = Subscriptions::ActorType.Customer,
                    Email = "email",
                    Name = "name",
                },
                CollectionMethod = InvoiceCollectionMethod.AutoCharge,
                CustomFieldResponses = [new() { Key = "key", Value = "value" }],
                CustomerBusinessName = "customer_business_name",
                DiscountCyclesRemaining = 0,
                DiscountID = "discount_id",
                Discounts =
                [
                    new()
                    {
                        Amount = 0,
                        BusinessID = "business_id",
                        Code = "code",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        DiscountID = "discount_id",
                        Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                        Position = 0,
                        PreserveOnPlanChange = true,
                        RestrictedTo = ["string"],
                        TimesUsed = 0,
                        Type = DiscountType.Flat,
                        CyclesRemaining = 0,
                        ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Name = "name",
                        SubscriptionCycles = 0,
                        UsageLimit = 0,
                    },
                ],
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PausedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentMethodID = "payment_method_id",
                PaymentTermsDays = 0,
                ResumesAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ScheduledChange = new()
                {
                    ID = "id",
                    Addons =
                    [
                        new()
                        {
                            AddonID = "addon_id",
                            Name = "name",
                            Quantity = 0,
                        },
                    ],
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PaymentFrequencyCount = 1,
                    PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                    ProductID = "product_id",
                    Quantity = 0,
                    RecurringPreTaxAmount = 70797,
                    TaxInclusive = false,
                    ProductDescription = "product_description",
                    ProductName = "product_name",
                },
                TaxID = "tax_id",
                TrialAmount = 0,
                TrialEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                TrialStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                UsageThresholdAmount = 0,
                UsageThresholdFailureAction = Subscriptions::UsageThresholdFailureAction.Hold,
                STAINLESS_FIXME_PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_PaymentID = "payment_id",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SubscriptionFailedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionFailedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                Billing = new()
                {
                    Country = CountryCode.Af,
                    City = "city",
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                BillingMode = Subscriptions::BillingMode.Normal,
                BrandID = "brand_id",
                CancelAtNextBillingDate = true,
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditEntitlementCart =
                [
                    new()
                    {
                        AutoTopUp = new()
                        {
                            Enabled = true,
                            Credits = "credits",
                            MaxRefillsPerPeriod = 0,
                            Threshold = "threshold",
                        },
                        CreditEntitlementID = "credit_entitlement_id",
                        CreditEntitlementName = "credit_entitlement_name",
                        CreditsAmount = "credits_amount",
                        ExpiresAtRenewal = true,
                        OverageBalance = "overage_balance",
                        OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                        OverageEnabled = true,
                        ProductID = "product_id",
                        RemainingBalance = "remaining_balance",
                        RolloverEnabled = true,
                        Unit = "unit",
                        AutoTopUpPaused = true,
                        AutoTopUpRefillsThisPeriod = 0,
                        ExpiresAfterDays = 0,
                        LowBalanceThresholdPercent = 0,
                        MaxRolloverCount = 0,
                        OverageLimit = "overage_limit",
                        RolloverPercentage = 0,
                        RolloverTimeframeCount = 0,
                        RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                    },
                ],
                Currency = Currency.Aed,
                Customer = new()
                {
                    CustomerID = "customer_id",
                    Email = "email",
                    Name = "name",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    PhoneNumber = "phone_number",
                },
                HasPaymentMethod = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                MeterCreditEntitlementCart =
                [
                    new()
                    {
                        CreditEntitlementID = "credit_entitlement_id",
                        MeterID = "meter_id",
                        MeterName = "meter_name",
                        MeterUnitsPerCredit = "meter_units_per_credit",
                        ProductID = "product_id",
                    },
                ],
                Meters =
                [
                    new()
                    {
                        Currency = Currency.Aed,
                        FreeThreshold = 0,
                        MeasurementUnit = "measurement_unit",
                        MeterID = "meter_id",
                        Name = "name",
                        Description = "description",
                        PricePerUnit = "10.50",
                    },
                ],
                NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                OnDemand = true,
                PauseAtNextBillingDate = true,
                PaymentFrequencyCount = 0,
                PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                PreviousBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ProductID = "product_id",
                Quantity = 0,
                RecurringPreTaxAmount = 0,
                Status = Subscriptions::SubscriptionStatus.Pending,
                SubscriptionID = "subscription_id",
                SubscriptionPeriodCount = 0,
                SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
                TaxInclusive = true,
                TrialPeriodDays = 0,
                TrialType = Subscriptions::TrialType.None,
                CancellationComment = "cancellation_comment",
                CancellationFeedback = Subscriptions::CancellationFeedback.TooExpensive,
                CancelledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CancelledBy = new()
                {
                    ActorType = Subscriptions::ActorType.Customer,
                    Email = "email",
                    Name = "name",
                },
                CollectionMethod = InvoiceCollectionMethod.AutoCharge,
                CustomFieldResponses = [new() { Key = "key", Value = "value" }],
                CustomerBusinessName = "customer_business_name",
                DiscountCyclesRemaining = 0,
                DiscountID = "discount_id",
                Discounts =
                [
                    new()
                    {
                        Amount = 0,
                        BusinessID = "business_id",
                        Code = "code",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        DiscountID = "discount_id",
                        Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                        Position = 0,
                        PreserveOnPlanChange = true,
                        RestrictedTo = ["string"],
                        TimesUsed = 0,
                        Type = DiscountType.Flat,
                        CyclesRemaining = 0,
                        ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Name = "name",
                        SubscriptionCycles = 0,
                        UsageLimit = 0,
                    },
                ],
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PausedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentMethodID = "payment_method_id",
                PaymentTermsDays = 0,
                ResumesAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ScheduledChange = new()
                {
                    ID = "id",
                    Addons =
                    [
                        new()
                        {
                            AddonID = "addon_id",
                            Name = "name",
                            Quantity = 0,
                        },
                    ],
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PaymentFrequencyCount = 1,
                    PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                    ProductID = "product_id",
                    Quantity = 0,
                    RecurringPreTaxAmount = 70797,
                    TaxInclusive = false,
                    ProductDescription = "product_description",
                    ProductName = "product_name",
                },
                TaxID = "tax_id",
                TrialAmount = 0,
                TrialEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                TrialStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                UsageThresholdAmount = 0,
                UsageThresholdFailureAction = Subscriptions::UsageThresholdFailureAction.Hold,
                STAINLESS_FIXME_PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_PaymentID = "payment_id",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SubscriptionOnHoldSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionOnHoldWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                Billing = new()
                {
                    Country = CountryCode.Af,
                    City = "city",
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                BillingMode = Subscriptions::BillingMode.Normal,
                BrandID = "brand_id",
                CancelAtNextBillingDate = true,
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditEntitlementCart =
                [
                    new()
                    {
                        AutoTopUp = new()
                        {
                            Enabled = true,
                            Credits = "credits",
                            MaxRefillsPerPeriod = 0,
                            Threshold = "threshold",
                        },
                        CreditEntitlementID = "credit_entitlement_id",
                        CreditEntitlementName = "credit_entitlement_name",
                        CreditsAmount = "credits_amount",
                        ExpiresAtRenewal = true,
                        OverageBalance = "overage_balance",
                        OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                        OverageEnabled = true,
                        ProductID = "product_id",
                        RemainingBalance = "remaining_balance",
                        RolloverEnabled = true,
                        Unit = "unit",
                        AutoTopUpPaused = true,
                        AutoTopUpRefillsThisPeriod = 0,
                        ExpiresAfterDays = 0,
                        LowBalanceThresholdPercent = 0,
                        MaxRolloverCount = 0,
                        OverageLimit = "overage_limit",
                        RolloverPercentage = 0,
                        RolloverTimeframeCount = 0,
                        RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                    },
                ],
                Currency = Currency.Aed,
                Customer = new()
                {
                    CustomerID = "customer_id",
                    Email = "email",
                    Name = "name",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    PhoneNumber = "phone_number",
                },
                HasPaymentMethod = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                MeterCreditEntitlementCart =
                [
                    new()
                    {
                        CreditEntitlementID = "credit_entitlement_id",
                        MeterID = "meter_id",
                        MeterName = "meter_name",
                        MeterUnitsPerCredit = "meter_units_per_credit",
                        ProductID = "product_id",
                    },
                ],
                Meters =
                [
                    new()
                    {
                        Currency = Currency.Aed,
                        FreeThreshold = 0,
                        MeasurementUnit = "measurement_unit",
                        MeterID = "meter_id",
                        Name = "name",
                        Description = "description",
                        PricePerUnit = "10.50",
                    },
                ],
                NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                OnDemand = true,
                PauseAtNextBillingDate = true,
                PaymentFrequencyCount = 0,
                PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                PreviousBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ProductID = "product_id",
                Quantity = 0,
                RecurringPreTaxAmount = 0,
                Status = Subscriptions::SubscriptionStatus.Pending,
                SubscriptionID = "subscription_id",
                SubscriptionPeriodCount = 0,
                SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
                TaxInclusive = true,
                TrialPeriodDays = 0,
                TrialType = Subscriptions::TrialType.None,
                CancellationComment = "cancellation_comment",
                CancellationFeedback = Subscriptions::CancellationFeedback.TooExpensive,
                CancelledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CancelledBy = new()
                {
                    ActorType = Subscriptions::ActorType.Customer,
                    Email = "email",
                    Name = "name",
                },
                CollectionMethod = InvoiceCollectionMethod.AutoCharge,
                CustomFieldResponses = [new() { Key = "key", Value = "value" }],
                CustomerBusinessName = "customer_business_name",
                DiscountCyclesRemaining = 0,
                DiscountID = "discount_id",
                Discounts =
                [
                    new()
                    {
                        Amount = 0,
                        BusinessID = "business_id",
                        Code = "code",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        DiscountID = "discount_id",
                        Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                        Position = 0,
                        PreserveOnPlanChange = true,
                        RestrictedTo = ["string"],
                        TimesUsed = 0,
                        Type = DiscountType.Flat,
                        CyclesRemaining = 0,
                        ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Name = "name",
                        SubscriptionCycles = 0,
                        UsageLimit = 0,
                    },
                ],
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PausedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentMethodID = "payment_method_id",
                PaymentTermsDays = 0,
                ResumesAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ScheduledChange = new()
                {
                    ID = "id",
                    Addons =
                    [
                        new()
                        {
                            AddonID = "addon_id",
                            Name = "name",
                            Quantity = 0,
                        },
                    ],
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PaymentFrequencyCount = 1,
                    PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                    ProductID = "product_id",
                    Quantity = 0,
                    RecurringPreTaxAmount = 70797,
                    TaxInclusive = false,
                    ProductDescription = "product_description",
                    ProductName = "product_name",
                },
                TaxID = "tax_id",
                TrialAmount = 0,
                TrialEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                TrialStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                UsageThresholdAmount = 0,
                UsageThresholdFailureAction = Subscriptions::UsageThresholdFailureAction.Hold,
                STAINLESS_FIXME_PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_PaymentID = "payment_id",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SubscriptionPastDueSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionPastDueWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                Billing = new()
                {
                    Country = CountryCode.Af,
                    City = "city",
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                BillingMode = Subscriptions::BillingMode.Normal,
                BrandID = "brand_id",
                CancelAtNextBillingDate = true,
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditEntitlementCart =
                [
                    new()
                    {
                        AutoTopUp = new()
                        {
                            Enabled = true,
                            Credits = "credits",
                            MaxRefillsPerPeriod = 0,
                            Threshold = "threshold",
                        },
                        CreditEntitlementID = "credit_entitlement_id",
                        CreditEntitlementName = "credit_entitlement_name",
                        CreditsAmount = "credits_amount",
                        ExpiresAtRenewal = true,
                        OverageBalance = "overage_balance",
                        OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                        OverageEnabled = true,
                        ProductID = "product_id",
                        RemainingBalance = "remaining_balance",
                        RolloverEnabled = true,
                        Unit = "unit",
                        AutoTopUpPaused = true,
                        AutoTopUpRefillsThisPeriod = 0,
                        ExpiresAfterDays = 0,
                        LowBalanceThresholdPercent = 0,
                        MaxRolloverCount = 0,
                        OverageLimit = "overage_limit",
                        RolloverPercentage = 0,
                        RolloverTimeframeCount = 0,
                        RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                    },
                ],
                Currency = Currency.Aed,
                Customer = new()
                {
                    CustomerID = "customer_id",
                    Email = "email",
                    Name = "name",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    PhoneNumber = "phone_number",
                },
                HasPaymentMethod = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                MeterCreditEntitlementCart =
                [
                    new()
                    {
                        CreditEntitlementID = "credit_entitlement_id",
                        MeterID = "meter_id",
                        MeterName = "meter_name",
                        MeterUnitsPerCredit = "meter_units_per_credit",
                        ProductID = "product_id",
                    },
                ],
                Meters =
                [
                    new()
                    {
                        Currency = Currency.Aed,
                        FreeThreshold = 0,
                        MeasurementUnit = "measurement_unit",
                        MeterID = "meter_id",
                        Name = "name",
                        Description = "description",
                        PricePerUnit = "10.50",
                    },
                ],
                NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                OnDemand = true,
                PauseAtNextBillingDate = true,
                PaymentFrequencyCount = 0,
                PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                PreviousBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ProductID = "product_id",
                Quantity = 0,
                RecurringPreTaxAmount = 0,
                Status = Subscriptions::SubscriptionStatus.Pending,
                SubscriptionID = "subscription_id",
                SubscriptionPeriodCount = 0,
                SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
                TaxInclusive = true,
                TrialPeriodDays = 0,
                TrialType = Subscriptions::TrialType.None,
                CancellationComment = "cancellation_comment",
                CancellationFeedback = Subscriptions::CancellationFeedback.TooExpensive,
                CancelledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CancelledBy = new()
                {
                    ActorType = Subscriptions::ActorType.Customer,
                    Email = "email",
                    Name = "name",
                },
                CollectionMethod = InvoiceCollectionMethod.AutoCharge,
                CustomFieldResponses = [new() { Key = "key", Value = "value" }],
                CustomerBusinessName = "customer_business_name",
                DiscountCyclesRemaining = 0,
                DiscountID = "discount_id",
                Discounts =
                [
                    new()
                    {
                        Amount = 0,
                        BusinessID = "business_id",
                        Code = "code",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        DiscountID = "discount_id",
                        Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                        Position = 0,
                        PreserveOnPlanChange = true,
                        RestrictedTo = ["string"],
                        TimesUsed = 0,
                        Type = DiscountType.Flat,
                        CyclesRemaining = 0,
                        ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Name = "name",
                        SubscriptionCycles = 0,
                        UsageLimit = 0,
                    },
                ],
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PausedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentMethodID = "payment_method_id",
                PaymentTermsDays = 0,
                ResumesAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ScheduledChange = new()
                {
                    ID = "id",
                    Addons =
                    [
                        new()
                        {
                            AddonID = "addon_id",
                            Name = "name",
                            Quantity = 0,
                        },
                    ],
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PaymentFrequencyCount = 1,
                    PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                    ProductID = "product_id",
                    Quantity = 0,
                    RecurringPreTaxAmount = 70797,
                    TaxInclusive = false,
                    ProductDescription = "product_description",
                    ProductName = "product_name",
                },
                TaxID = "tax_id",
                TrialAmount = 0,
                TrialEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                TrialStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                UsageThresholdAmount = 0,
                UsageThresholdFailureAction = Subscriptions::UsageThresholdFailureAction.Hold,
                STAINLESS_FIXME_PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_PaymentID = "payment_id",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SubscriptionPausedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionPausedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                Billing = new()
                {
                    Country = CountryCode.Af,
                    City = "city",
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                BillingMode = Subscriptions::BillingMode.Normal,
                BrandID = "brand_id",
                CancelAtNextBillingDate = true,
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditEntitlementCart =
                [
                    new()
                    {
                        AutoTopUp = new()
                        {
                            Enabled = true,
                            Credits = "credits",
                            MaxRefillsPerPeriod = 0,
                            Threshold = "threshold",
                        },
                        CreditEntitlementID = "credit_entitlement_id",
                        CreditEntitlementName = "credit_entitlement_name",
                        CreditsAmount = "credits_amount",
                        ExpiresAtRenewal = true,
                        OverageBalance = "overage_balance",
                        OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                        OverageEnabled = true,
                        ProductID = "product_id",
                        RemainingBalance = "remaining_balance",
                        RolloverEnabled = true,
                        Unit = "unit",
                        AutoTopUpPaused = true,
                        AutoTopUpRefillsThisPeriod = 0,
                        ExpiresAfterDays = 0,
                        LowBalanceThresholdPercent = 0,
                        MaxRolloverCount = 0,
                        OverageLimit = "overage_limit",
                        RolloverPercentage = 0,
                        RolloverTimeframeCount = 0,
                        RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                    },
                ],
                Currency = Currency.Aed,
                Customer = new()
                {
                    CustomerID = "customer_id",
                    Email = "email",
                    Name = "name",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    PhoneNumber = "phone_number",
                },
                HasPaymentMethod = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                MeterCreditEntitlementCart =
                [
                    new()
                    {
                        CreditEntitlementID = "credit_entitlement_id",
                        MeterID = "meter_id",
                        MeterName = "meter_name",
                        MeterUnitsPerCredit = "meter_units_per_credit",
                        ProductID = "product_id",
                    },
                ],
                Meters =
                [
                    new()
                    {
                        Currency = Currency.Aed,
                        FreeThreshold = 0,
                        MeasurementUnit = "measurement_unit",
                        MeterID = "meter_id",
                        Name = "name",
                        Description = "description",
                        PricePerUnit = "10.50",
                    },
                ],
                NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                OnDemand = true,
                PauseAtNextBillingDate = true,
                PaymentFrequencyCount = 0,
                PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                PreviousBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ProductID = "product_id",
                Quantity = 0,
                RecurringPreTaxAmount = 0,
                Status = Subscriptions::SubscriptionStatus.Pending,
                SubscriptionID = "subscription_id",
                SubscriptionPeriodCount = 0,
                SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
                TaxInclusive = true,
                TrialPeriodDays = 0,
                TrialType = Subscriptions::TrialType.None,
                CancellationComment = "cancellation_comment",
                CancellationFeedback = Subscriptions::CancellationFeedback.TooExpensive,
                CancelledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CancelledBy = new()
                {
                    ActorType = Subscriptions::ActorType.Customer,
                    Email = "email",
                    Name = "name",
                },
                CollectionMethod = InvoiceCollectionMethod.AutoCharge,
                CustomFieldResponses = [new() { Key = "key", Value = "value" }],
                CustomerBusinessName = "customer_business_name",
                DiscountCyclesRemaining = 0,
                DiscountID = "discount_id",
                Discounts =
                [
                    new()
                    {
                        Amount = 0,
                        BusinessID = "business_id",
                        Code = "code",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        DiscountID = "discount_id",
                        Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                        Position = 0,
                        PreserveOnPlanChange = true,
                        RestrictedTo = ["string"],
                        TimesUsed = 0,
                        Type = DiscountType.Flat,
                        CyclesRemaining = 0,
                        ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Name = "name",
                        SubscriptionCycles = 0,
                        UsageLimit = 0,
                    },
                ],
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PausedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentMethodID = "payment_method_id",
                PaymentTermsDays = 0,
                ResumesAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ScheduledChange = new()
                {
                    ID = "id",
                    Addons =
                    [
                        new()
                        {
                            AddonID = "addon_id",
                            Name = "name",
                            Quantity = 0,
                        },
                    ],
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PaymentFrequencyCount = 1,
                    PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                    ProductID = "product_id",
                    Quantity = 0,
                    RecurringPreTaxAmount = 70797,
                    TaxInclusive = false,
                    ProductDescription = "product_description",
                    ProductName = "product_name",
                },
                TaxID = "tax_id",
                TrialAmount = 0,
                TrialEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                TrialStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                UsageThresholdAmount = 0,
                UsageThresholdFailureAction = Subscriptions::UsageThresholdFailureAction.Hold,
                STAINLESS_FIXME_PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_PaymentID = "payment_id",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SubscriptionPaymentMethodInactiveSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionPaymentMethodInactiveWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                Billing = new()
                {
                    Country = CountryCode.Af,
                    City = "city",
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                BillingMode = Subscriptions::BillingMode.Normal,
                BrandID = "brand_id",
                CancelAtNextBillingDate = true,
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditEntitlementCart =
                [
                    new()
                    {
                        AutoTopUp = new()
                        {
                            Enabled = true,
                            Credits = "credits",
                            MaxRefillsPerPeriod = 0,
                            Threshold = "threshold",
                        },
                        CreditEntitlementID = "credit_entitlement_id",
                        CreditEntitlementName = "credit_entitlement_name",
                        CreditsAmount = "credits_amount",
                        ExpiresAtRenewal = true,
                        OverageBalance = "overage_balance",
                        OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                        OverageEnabled = true,
                        ProductID = "product_id",
                        RemainingBalance = "remaining_balance",
                        RolloverEnabled = true,
                        Unit = "unit",
                        AutoTopUpPaused = true,
                        AutoTopUpRefillsThisPeriod = 0,
                        ExpiresAfterDays = 0,
                        LowBalanceThresholdPercent = 0,
                        MaxRolloverCount = 0,
                        OverageLimit = "overage_limit",
                        RolloverPercentage = 0,
                        RolloverTimeframeCount = 0,
                        RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                    },
                ],
                Currency = Currency.Aed,
                Customer = new()
                {
                    CustomerID = "customer_id",
                    Email = "email",
                    Name = "name",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    PhoneNumber = "phone_number",
                },
                HasPaymentMethod = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                MeterCreditEntitlementCart =
                [
                    new()
                    {
                        CreditEntitlementID = "credit_entitlement_id",
                        MeterID = "meter_id",
                        MeterName = "meter_name",
                        MeterUnitsPerCredit = "meter_units_per_credit",
                        ProductID = "product_id",
                    },
                ],
                Meters =
                [
                    new()
                    {
                        Currency = Currency.Aed,
                        FreeThreshold = 0,
                        MeasurementUnit = "measurement_unit",
                        MeterID = "meter_id",
                        Name = "name",
                        Description = "description",
                        PricePerUnit = "10.50",
                    },
                ],
                NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                OnDemand = true,
                PauseAtNextBillingDate = true,
                PaymentFrequencyCount = 0,
                PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                PreviousBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ProductID = "product_id",
                Quantity = 0,
                RecurringPreTaxAmount = 0,
                Status = Subscriptions::SubscriptionStatus.Pending,
                SubscriptionID = "subscription_id",
                SubscriptionPeriodCount = 0,
                SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
                TaxInclusive = true,
                TrialPeriodDays = 0,
                TrialType = Subscriptions::TrialType.None,
                CancellationComment = "cancellation_comment",
                CancellationFeedback = Subscriptions::CancellationFeedback.TooExpensive,
                CancelledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CancelledBy = new()
                {
                    ActorType = Subscriptions::ActorType.Customer,
                    Email = "email",
                    Name = "name",
                },
                CollectionMethod = InvoiceCollectionMethod.AutoCharge,
                CustomFieldResponses = [new() { Key = "key", Value = "value" }],
                CustomerBusinessName = "customer_business_name",
                DiscountCyclesRemaining = 0,
                DiscountID = "discount_id",
                Discounts =
                [
                    new()
                    {
                        Amount = 0,
                        BusinessID = "business_id",
                        Code = "code",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        DiscountID = "discount_id",
                        Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                        Position = 0,
                        PreserveOnPlanChange = true,
                        RestrictedTo = ["string"],
                        TimesUsed = 0,
                        Type = DiscountType.Flat,
                        CyclesRemaining = 0,
                        ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Name = "name",
                        SubscriptionCycles = 0,
                        UsageLimit = 0,
                    },
                ],
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PausedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentMethodID = "payment_method_id",
                PaymentTermsDays = 0,
                ResumesAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ScheduledChange = new()
                {
                    ID = "id",
                    Addons =
                    [
                        new()
                        {
                            AddonID = "addon_id",
                            Name = "name",
                            Quantity = 0,
                        },
                    ],
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PaymentFrequencyCount = 1,
                    PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                    ProductID = "product_id",
                    Quantity = 0,
                    RecurringPreTaxAmount = 70797,
                    TaxInclusive = false,
                    ProductDescription = "product_description",
                    ProductName = "product_name",
                },
                TaxID = "tax_id",
                TrialAmount = 0,
                TrialEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                TrialStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                UsageThresholdAmount = 0,
                UsageThresholdFailureAction = Subscriptions::UsageThresholdFailureAction.Hold,
                STAINLESS_FIXME_PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_PaymentID = "payment_id",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SubscriptionPlanChangedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionPlanChangedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                Billing = new()
                {
                    Country = CountryCode.Af,
                    City = "city",
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                BillingMode = Subscriptions::BillingMode.Normal,
                BrandID = "brand_id",
                CancelAtNextBillingDate = true,
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditEntitlementCart =
                [
                    new()
                    {
                        AutoTopUp = new()
                        {
                            Enabled = true,
                            Credits = "credits",
                            MaxRefillsPerPeriod = 0,
                            Threshold = "threshold",
                        },
                        CreditEntitlementID = "credit_entitlement_id",
                        CreditEntitlementName = "credit_entitlement_name",
                        CreditsAmount = "credits_amount",
                        ExpiresAtRenewal = true,
                        OverageBalance = "overage_balance",
                        OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                        OverageEnabled = true,
                        ProductID = "product_id",
                        RemainingBalance = "remaining_balance",
                        RolloverEnabled = true,
                        Unit = "unit",
                        AutoTopUpPaused = true,
                        AutoTopUpRefillsThisPeriod = 0,
                        ExpiresAfterDays = 0,
                        LowBalanceThresholdPercent = 0,
                        MaxRolloverCount = 0,
                        OverageLimit = "overage_limit",
                        RolloverPercentage = 0,
                        RolloverTimeframeCount = 0,
                        RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                    },
                ],
                Currency = Currency.Aed,
                Customer = new()
                {
                    CustomerID = "customer_id",
                    Email = "email",
                    Name = "name",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    PhoneNumber = "phone_number",
                },
                HasPaymentMethod = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                MeterCreditEntitlementCart =
                [
                    new()
                    {
                        CreditEntitlementID = "credit_entitlement_id",
                        MeterID = "meter_id",
                        MeterName = "meter_name",
                        MeterUnitsPerCredit = "meter_units_per_credit",
                        ProductID = "product_id",
                    },
                ],
                Meters =
                [
                    new()
                    {
                        Currency = Currency.Aed,
                        FreeThreshold = 0,
                        MeasurementUnit = "measurement_unit",
                        MeterID = "meter_id",
                        Name = "name",
                        Description = "description",
                        PricePerUnit = "10.50",
                    },
                ],
                NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                OnDemand = true,
                PauseAtNextBillingDate = true,
                PaymentFrequencyCount = 0,
                PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                PreviousBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ProductID = "product_id",
                Quantity = 0,
                RecurringPreTaxAmount = 0,
                Status = Subscriptions::SubscriptionStatus.Pending,
                SubscriptionID = "subscription_id",
                SubscriptionPeriodCount = 0,
                SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
                TaxInclusive = true,
                TrialPeriodDays = 0,
                TrialType = Subscriptions::TrialType.None,
                CancellationComment = "cancellation_comment",
                CancellationFeedback = Subscriptions::CancellationFeedback.TooExpensive,
                CancelledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CancelledBy = new()
                {
                    ActorType = Subscriptions::ActorType.Customer,
                    Email = "email",
                    Name = "name",
                },
                CollectionMethod = InvoiceCollectionMethod.AutoCharge,
                CustomFieldResponses = [new() { Key = "key", Value = "value" }],
                CustomerBusinessName = "customer_business_name",
                DiscountCyclesRemaining = 0,
                DiscountID = "discount_id",
                Discounts =
                [
                    new()
                    {
                        Amount = 0,
                        BusinessID = "business_id",
                        Code = "code",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        DiscountID = "discount_id",
                        Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                        Position = 0,
                        PreserveOnPlanChange = true,
                        RestrictedTo = ["string"],
                        TimesUsed = 0,
                        Type = DiscountType.Flat,
                        CyclesRemaining = 0,
                        ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Name = "name",
                        SubscriptionCycles = 0,
                        UsageLimit = 0,
                    },
                ],
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PausedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentMethodID = "payment_method_id",
                PaymentTermsDays = 0,
                ResumesAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ScheduledChange = new()
                {
                    ID = "id",
                    Addons =
                    [
                        new()
                        {
                            AddonID = "addon_id",
                            Name = "name",
                            Quantity = 0,
                        },
                    ],
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PaymentFrequencyCount = 1,
                    PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                    ProductID = "product_id",
                    Quantity = 0,
                    RecurringPreTaxAmount = 70797,
                    TaxInclusive = false,
                    ProductDescription = "product_description",
                    ProductName = "product_name",
                },
                TaxID = "tax_id",
                TrialAmount = 0,
                TrialEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                TrialStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                UsageThresholdAmount = 0,
                UsageThresholdFailureAction = Subscriptions::UsageThresholdFailureAction.Hold,
                STAINLESS_FIXME_PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_PaymentID = "payment_id",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SubscriptionReactivatedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionReactivatedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                Billing = new()
                {
                    Country = CountryCode.Af,
                    City = "city",
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                BillingMode = Subscriptions::BillingMode.Normal,
                BrandID = "brand_id",
                CancelAtNextBillingDate = true,
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditEntitlementCart =
                [
                    new()
                    {
                        AutoTopUp = new()
                        {
                            Enabled = true,
                            Credits = "credits",
                            MaxRefillsPerPeriod = 0,
                            Threshold = "threshold",
                        },
                        CreditEntitlementID = "credit_entitlement_id",
                        CreditEntitlementName = "credit_entitlement_name",
                        CreditsAmount = "credits_amount",
                        ExpiresAtRenewal = true,
                        OverageBalance = "overage_balance",
                        OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                        OverageEnabled = true,
                        ProductID = "product_id",
                        RemainingBalance = "remaining_balance",
                        RolloverEnabled = true,
                        Unit = "unit",
                        AutoTopUpPaused = true,
                        AutoTopUpRefillsThisPeriod = 0,
                        ExpiresAfterDays = 0,
                        LowBalanceThresholdPercent = 0,
                        MaxRolloverCount = 0,
                        OverageLimit = "overage_limit",
                        RolloverPercentage = 0,
                        RolloverTimeframeCount = 0,
                        RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                    },
                ],
                Currency = Currency.Aed,
                Customer = new()
                {
                    CustomerID = "customer_id",
                    Email = "email",
                    Name = "name",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    PhoneNumber = "phone_number",
                },
                HasPaymentMethod = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                MeterCreditEntitlementCart =
                [
                    new()
                    {
                        CreditEntitlementID = "credit_entitlement_id",
                        MeterID = "meter_id",
                        MeterName = "meter_name",
                        MeterUnitsPerCredit = "meter_units_per_credit",
                        ProductID = "product_id",
                    },
                ],
                Meters =
                [
                    new()
                    {
                        Currency = Currency.Aed,
                        FreeThreshold = 0,
                        MeasurementUnit = "measurement_unit",
                        MeterID = "meter_id",
                        Name = "name",
                        Description = "description",
                        PricePerUnit = "10.50",
                    },
                ],
                NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                OnDemand = true,
                PauseAtNextBillingDate = true,
                PaymentFrequencyCount = 0,
                PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                PreviousBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ProductID = "product_id",
                Quantity = 0,
                RecurringPreTaxAmount = 0,
                Status = Subscriptions::SubscriptionStatus.Pending,
                SubscriptionID = "subscription_id",
                SubscriptionPeriodCount = 0,
                SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
                TaxInclusive = true,
                TrialPeriodDays = 0,
                TrialType = Subscriptions::TrialType.None,
                CancellationComment = "cancellation_comment",
                CancellationFeedback = Subscriptions::CancellationFeedback.TooExpensive,
                CancelledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CancelledBy = new()
                {
                    ActorType = Subscriptions::ActorType.Customer,
                    Email = "email",
                    Name = "name",
                },
                CollectionMethod = InvoiceCollectionMethod.AutoCharge,
                CustomFieldResponses = [new() { Key = "key", Value = "value" }],
                CustomerBusinessName = "customer_business_name",
                DiscountCyclesRemaining = 0,
                DiscountID = "discount_id",
                Discounts =
                [
                    new()
                    {
                        Amount = 0,
                        BusinessID = "business_id",
                        Code = "code",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        DiscountID = "discount_id",
                        Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                        Position = 0,
                        PreserveOnPlanChange = true,
                        RestrictedTo = ["string"],
                        TimesUsed = 0,
                        Type = DiscountType.Flat,
                        CyclesRemaining = 0,
                        ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Name = "name",
                        SubscriptionCycles = 0,
                        UsageLimit = 0,
                    },
                ],
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PausedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentMethodID = "payment_method_id",
                PaymentTermsDays = 0,
                ResumesAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ScheduledChange = new()
                {
                    ID = "id",
                    Addons =
                    [
                        new()
                        {
                            AddonID = "addon_id",
                            Name = "name",
                            Quantity = 0,
                        },
                    ],
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PaymentFrequencyCount = 1,
                    PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                    ProductID = "product_id",
                    Quantity = 0,
                    RecurringPreTaxAmount = 70797,
                    TaxInclusive = false,
                    ProductDescription = "product_description",
                    ProductName = "product_name",
                },
                TaxID = "tax_id",
                TrialAmount = 0,
                TrialEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                TrialStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                UsageThresholdAmount = 0,
                UsageThresholdFailureAction = Subscriptions::UsageThresholdFailureAction.Hold,
                STAINLESS_FIXME_PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_PaymentID = "payment_id",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SubscriptionRenewedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionRenewedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                Billing = new()
                {
                    Country = CountryCode.Af,
                    City = "city",
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                BillingMode = Subscriptions::BillingMode.Normal,
                BrandID = "brand_id",
                CancelAtNextBillingDate = true,
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditEntitlementCart =
                [
                    new()
                    {
                        AutoTopUp = new()
                        {
                            Enabled = true,
                            Credits = "credits",
                            MaxRefillsPerPeriod = 0,
                            Threshold = "threshold",
                        },
                        CreditEntitlementID = "credit_entitlement_id",
                        CreditEntitlementName = "credit_entitlement_name",
                        CreditsAmount = "credits_amount",
                        ExpiresAtRenewal = true,
                        OverageBalance = "overage_balance",
                        OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                        OverageEnabled = true,
                        ProductID = "product_id",
                        RemainingBalance = "remaining_balance",
                        RolloverEnabled = true,
                        Unit = "unit",
                        AutoTopUpPaused = true,
                        AutoTopUpRefillsThisPeriod = 0,
                        ExpiresAfterDays = 0,
                        LowBalanceThresholdPercent = 0,
                        MaxRolloverCount = 0,
                        OverageLimit = "overage_limit",
                        RolloverPercentage = 0,
                        RolloverTimeframeCount = 0,
                        RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                    },
                ],
                Currency = Currency.Aed,
                Customer = new()
                {
                    CustomerID = "customer_id",
                    Email = "email",
                    Name = "name",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    PhoneNumber = "phone_number",
                },
                HasPaymentMethod = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                MeterCreditEntitlementCart =
                [
                    new()
                    {
                        CreditEntitlementID = "credit_entitlement_id",
                        MeterID = "meter_id",
                        MeterName = "meter_name",
                        MeterUnitsPerCredit = "meter_units_per_credit",
                        ProductID = "product_id",
                    },
                ],
                Meters =
                [
                    new()
                    {
                        Currency = Currency.Aed,
                        FreeThreshold = 0,
                        MeasurementUnit = "measurement_unit",
                        MeterID = "meter_id",
                        Name = "name",
                        Description = "description",
                        PricePerUnit = "10.50",
                    },
                ],
                NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                OnDemand = true,
                PauseAtNextBillingDate = true,
                PaymentFrequencyCount = 0,
                PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                PreviousBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ProductID = "product_id",
                Quantity = 0,
                RecurringPreTaxAmount = 0,
                Status = Subscriptions::SubscriptionStatus.Pending,
                SubscriptionID = "subscription_id",
                SubscriptionPeriodCount = 0,
                SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
                TaxInclusive = true,
                TrialPeriodDays = 0,
                TrialType = Subscriptions::TrialType.None,
                CancellationComment = "cancellation_comment",
                CancellationFeedback = Subscriptions::CancellationFeedback.TooExpensive,
                CancelledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CancelledBy = new()
                {
                    ActorType = Subscriptions::ActorType.Customer,
                    Email = "email",
                    Name = "name",
                },
                CollectionMethod = InvoiceCollectionMethod.AutoCharge,
                CustomFieldResponses = [new() { Key = "key", Value = "value" }],
                CustomerBusinessName = "customer_business_name",
                DiscountCyclesRemaining = 0,
                DiscountID = "discount_id",
                Discounts =
                [
                    new()
                    {
                        Amount = 0,
                        BusinessID = "business_id",
                        Code = "code",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        DiscountID = "discount_id",
                        Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                        Position = 0,
                        PreserveOnPlanChange = true,
                        RestrictedTo = ["string"],
                        TimesUsed = 0,
                        Type = DiscountType.Flat,
                        CyclesRemaining = 0,
                        ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Name = "name",
                        SubscriptionCycles = 0,
                        UsageLimit = 0,
                    },
                ],
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PausedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentMethodID = "payment_method_id",
                PaymentTermsDays = 0,
                ResumesAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ScheduledChange = new()
                {
                    ID = "id",
                    Addons =
                    [
                        new()
                        {
                            AddonID = "addon_id",
                            Name = "name",
                            Quantity = 0,
                        },
                    ],
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PaymentFrequencyCount = 1,
                    PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                    ProductID = "product_id",
                    Quantity = 0,
                    RecurringPreTaxAmount = 70797,
                    TaxInclusive = false,
                    ProductDescription = "product_description",
                    ProductName = "product_name",
                },
                TaxID = "tax_id",
                TrialAmount = 0,
                TrialEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                TrialStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                UsageThresholdAmount = 0,
                UsageThresholdFailureAction = Subscriptions::UsageThresholdFailureAction.Hold,
                STAINLESS_FIXME_PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_PaymentID = "payment_id",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SubscriptionUnpausedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionUnpausedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                Billing = new()
                {
                    Country = CountryCode.Af,
                    City = "city",
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                BillingMode = Subscriptions::BillingMode.Normal,
                BrandID = "brand_id",
                CancelAtNextBillingDate = true,
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditEntitlementCart =
                [
                    new()
                    {
                        AutoTopUp = new()
                        {
                            Enabled = true,
                            Credits = "credits",
                            MaxRefillsPerPeriod = 0,
                            Threshold = "threshold",
                        },
                        CreditEntitlementID = "credit_entitlement_id",
                        CreditEntitlementName = "credit_entitlement_name",
                        CreditsAmount = "credits_amount",
                        ExpiresAtRenewal = true,
                        OverageBalance = "overage_balance",
                        OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                        OverageEnabled = true,
                        ProductID = "product_id",
                        RemainingBalance = "remaining_balance",
                        RolloverEnabled = true,
                        Unit = "unit",
                        AutoTopUpPaused = true,
                        AutoTopUpRefillsThisPeriod = 0,
                        ExpiresAfterDays = 0,
                        LowBalanceThresholdPercent = 0,
                        MaxRolloverCount = 0,
                        OverageLimit = "overage_limit",
                        RolloverPercentage = 0,
                        RolloverTimeframeCount = 0,
                        RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                    },
                ],
                Currency = Currency.Aed,
                Customer = new()
                {
                    CustomerID = "customer_id",
                    Email = "email",
                    Name = "name",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    PhoneNumber = "phone_number",
                },
                HasPaymentMethod = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                MeterCreditEntitlementCart =
                [
                    new()
                    {
                        CreditEntitlementID = "credit_entitlement_id",
                        MeterID = "meter_id",
                        MeterName = "meter_name",
                        MeterUnitsPerCredit = "meter_units_per_credit",
                        ProductID = "product_id",
                    },
                ],
                Meters =
                [
                    new()
                    {
                        Currency = Currency.Aed,
                        FreeThreshold = 0,
                        MeasurementUnit = "measurement_unit",
                        MeterID = "meter_id",
                        Name = "name",
                        Description = "description",
                        PricePerUnit = "10.50",
                    },
                ],
                NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                OnDemand = true,
                PauseAtNextBillingDate = true,
                PaymentFrequencyCount = 0,
                PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                PreviousBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ProductID = "product_id",
                Quantity = 0,
                RecurringPreTaxAmount = 0,
                Status = Subscriptions::SubscriptionStatus.Pending,
                SubscriptionID = "subscription_id",
                SubscriptionPeriodCount = 0,
                SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
                TaxInclusive = true,
                TrialPeriodDays = 0,
                TrialType = Subscriptions::TrialType.None,
                CancellationComment = "cancellation_comment",
                CancellationFeedback = Subscriptions::CancellationFeedback.TooExpensive,
                CancelledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CancelledBy = new()
                {
                    ActorType = Subscriptions::ActorType.Customer,
                    Email = "email",
                    Name = "name",
                },
                CollectionMethod = InvoiceCollectionMethod.AutoCharge,
                CustomFieldResponses = [new() { Key = "key", Value = "value" }],
                CustomerBusinessName = "customer_business_name",
                DiscountCyclesRemaining = 0,
                DiscountID = "discount_id",
                Discounts =
                [
                    new()
                    {
                        Amount = 0,
                        BusinessID = "business_id",
                        Code = "code",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        DiscountID = "discount_id",
                        Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                        Position = 0,
                        PreserveOnPlanChange = true,
                        RestrictedTo = ["string"],
                        TimesUsed = 0,
                        Type = DiscountType.Flat,
                        CyclesRemaining = 0,
                        ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Name = "name",
                        SubscriptionCycles = 0,
                        UsageLimit = 0,
                    },
                ],
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PausedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentMethodID = "payment_method_id",
                PaymentTermsDays = 0,
                ResumesAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ScheduledChange = new()
                {
                    ID = "id",
                    Addons =
                    [
                        new()
                        {
                            AddonID = "addon_id",
                            Name = "name",
                            Quantity = 0,
                        },
                    ],
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PaymentFrequencyCount = 1,
                    PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                    ProductID = "product_id",
                    Quantity = 0,
                    RecurringPreTaxAmount = 70797,
                    TaxInclusive = false,
                    ProductDescription = "product_description",
                    ProductName = "product_name",
                },
                TaxID = "tax_id",
                TrialAmount = 0,
                TrialEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                TrialStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                UsageThresholdAmount = 0,
                UsageThresholdFailureAction = Subscriptions::UsageThresholdFailureAction.Hold,
                STAINLESS_FIXME_PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_PaymentID = "payment_id",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SubscriptionUpcomingResumeSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionUpcomingResumeWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                Billing = new()
                {
                    Country = CountryCode.Af,
                    City = "city",
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                BillingMode = Subscriptions::BillingMode.Normal,
                BrandID = "brand_id",
                CancelAtNextBillingDate = true,
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditEntitlementCart =
                [
                    new()
                    {
                        AutoTopUp = new()
                        {
                            Enabled = true,
                            Credits = "credits",
                            MaxRefillsPerPeriod = 0,
                            Threshold = "threshold",
                        },
                        CreditEntitlementID = "credit_entitlement_id",
                        CreditEntitlementName = "credit_entitlement_name",
                        CreditsAmount = "credits_amount",
                        ExpiresAtRenewal = true,
                        OverageBalance = "overage_balance",
                        OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                        OverageEnabled = true,
                        ProductID = "product_id",
                        RemainingBalance = "remaining_balance",
                        RolloverEnabled = true,
                        Unit = "unit",
                        AutoTopUpPaused = true,
                        AutoTopUpRefillsThisPeriod = 0,
                        ExpiresAfterDays = 0,
                        LowBalanceThresholdPercent = 0,
                        MaxRolloverCount = 0,
                        OverageLimit = "overage_limit",
                        RolloverPercentage = 0,
                        RolloverTimeframeCount = 0,
                        RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                    },
                ],
                Currency = Currency.Aed,
                Customer = new()
                {
                    CustomerID = "customer_id",
                    Email = "email",
                    Name = "name",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    PhoneNumber = "phone_number",
                },
                HasPaymentMethod = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                MeterCreditEntitlementCart =
                [
                    new()
                    {
                        CreditEntitlementID = "credit_entitlement_id",
                        MeterID = "meter_id",
                        MeterName = "meter_name",
                        MeterUnitsPerCredit = "meter_units_per_credit",
                        ProductID = "product_id",
                    },
                ],
                Meters =
                [
                    new()
                    {
                        Currency = Currency.Aed,
                        FreeThreshold = 0,
                        MeasurementUnit = "measurement_unit",
                        MeterID = "meter_id",
                        Name = "name",
                        Description = "description",
                        PricePerUnit = "10.50",
                    },
                ],
                NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                OnDemand = true,
                PauseAtNextBillingDate = true,
                PaymentFrequencyCount = 0,
                PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                PreviousBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ProductID = "product_id",
                Quantity = 0,
                RecurringPreTaxAmount = 0,
                Status = Subscriptions::SubscriptionStatus.Pending,
                SubscriptionID = "subscription_id",
                SubscriptionPeriodCount = 0,
                SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
                TaxInclusive = true,
                TrialPeriodDays = 0,
                TrialType = Subscriptions::TrialType.None,
                CancellationComment = "cancellation_comment",
                CancellationFeedback = Subscriptions::CancellationFeedback.TooExpensive,
                CancelledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CancelledBy = new()
                {
                    ActorType = Subscriptions::ActorType.Customer,
                    Email = "email",
                    Name = "name",
                },
                CollectionMethod = InvoiceCollectionMethod.AutoCharge,
                CustomFieldResponses = [new() { Key = "key", Value = "value" }],
                CustomerBusinessName = "customer_business_name",
                DiscountCyclesRemaining = 0,
                DiscountID = "discount_id",
                Discounts =
                [
                    new()
                    {
                        Amount = 0,
                        BusinessID = "business_id",
                        Code = "code",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        DiscountID = "discount_id",
                        Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                        Position = 0,
                        PreserveOnPlanChange = true,
                        RestrictedTo = ["string"],
                        TimesUsed = 0,
                        Type = DiscountType.Flat,
                        CyclesRemaining = 0,
                        ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Name = "name",
                        SubscriptionCycles = 0,
                        UsageLimit = 0,
                    },
                ],
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PausedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentMethodID = "payment_method_id",
                PaymentTermsDays = 0,
                ResumesAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ScheduledChange = new()
                {
                    ID = "id",
                    Addons =
                    [
                        new()
                        {
                            AddonID = "addon_id",
                            Name = "name",
                            Quantity = 0,
                        },
                    ],
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PaymentFrequencyCount = 1,
                    PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                    ProductID = "product_id",
                    Quantity = 0,
                    RecurringPreTaxAmount = 70797,
                    TaxInclusive = false,
                    ProductDescription = "product_description",
                    ProductName = "product_name",
                },
                TaxID = "tax_id",
                TrialAmount = 0,
                TrialEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                TrialStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                UsageThresholdAmount = 0,
                UsageThresholdFailureAction = Subscriptions::UsageThresholdFailureAction.Hold,
                STAINLESS_FIXME_PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_PaymentID = "payment_id",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SubscriptionUpdatePaymentMethodSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionUpdatePaymentMethodWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                Billing = new()
                {
                    Country = CountryCode.Af,
                    City = "city",
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                BillingMode = Subscriptions::BillingMode.Normal,
                BrandID = "brand_id",
                CancelAtNextBillingDate = true,
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditEntitlementCart =
                [
                    new()
                    {
                        AutoTopUp = new()
                        {
                            Enabled = true,
                            Credits = "credits",
                            MaxRefillsPerPeriod = 0,
                            Threshold = "threshold",
                        },
                        CreditEntitlementID = "credit_entitlement_id",
                        CreditEntitlementName = "credit_entitlement_name",
                        CreditsAmount = "credits_amount",
                        ExpiresAtRenewal = true,
                        OverageBalance = "overage_balance",
                        OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                        OverageEnabled = true,
                        ProductID = "product_id",
                        RemainingBalance = "remaining_balance",
                        RolloverEnabled = true,
                        Unit = "unit",
                        AutoTopUpPaused = true,
                        AutoTopUpRefillsThisPeriod = 0,
                        ExpiresAfterDays = 0,
                        LowBalanceThresholdPercent = 0,
                        MaxRolloverCount = 0,
                        OverageLimit = "overage_limit",
                        RolloverPercentage = 0,
                        RolloverTimeframeCount = 0,
                        RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                    },
                ],
                Currency = Currency.Aed,
                Customer = new()
                {
                    CustomerID = "customer_id",
                    Email = "email",
                    Name = "name",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    PhoneNumber = "phone_number",
                },
                HasPaymentMethod = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                MeterCreditEntitlementCart =
                [
                    new()
                    {
                        CreditEntitlementID = "credit_entitlement_id",
                        MeterID = "meter_id",
                        MeterName = "meter_name",
                        MeterUnitsPerCredit = "meter_units_per_credit",
                        ProductID = "product_id",
                    },
                ],
                Meters =
                [
                    new()
                    {
                        Currency = Currency.Aed,
                        FreeThreshold = 0,
                        MeasurementUnit = "measurement_unit",
                        MeterID = "meter_id",
                        Name = "name",
                        Description = "description",
                        PricePerUnit = "10.50",
                    },
                ],
                NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                OnDemand = true,
                PauseAtNextBillingDate = true,
                PaymentFrequencyCount = 0,
                PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                PreviousBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ProductID = "product_id",
                Quantity = 0,
                RecurringPreTaxAmount = 0,
                Status = Subscriptions::SubscriptionStatus.Pending,
                SubscriptionID = "subscription_id",
                SubscriptionPeriodCount = 0,
                SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
                TaxInclusive = true,
                TrialPeriodDays = 0,
                TrialType = Subscriptions::TrialType.None,
                CancellationComment = "cancellation_comment",
                CancellationFeedback = Subscriptions::CancellationFeedback.TooExpensive,
                CancelledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CancelledBy = new()
                {
                    ActorType = Subscriptions::ActorType.Customer,
                    Email = "email",
                    Name = "name",
                },
                CollectionMethod = InvoiceCollectionMethod.AutoCharge,
                CustomFieldResponses = [new() { Key = "key", Value = "value" }],
                CustomerBusinessName = "customer_business_name",
                DiscountCyclesRemaining = 0,
                DiscountID = "discount_id",
                Discounts =
                [
                    new()
                    {
                        Amount = 0,
                        BusinessID = "business_id",
                        Code = "code",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        DiscountID = "discount_id",
                        Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                        Position = 0,
                        PreserveOnPlanChange = true,
                        RestrictedTo = ["string"],
                        TimesUsed = 0,
                        Type = DiscountType.Flat,
                        CyclesRemaining = 0,
                        ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Name = "name",
                        SubscriptionCycles = 0,
                        UsageLimit = 0,
                    },
                ],
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PausedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentMethodID = "payment_method_id",
                PaymentTermsDays = 0,
                ResumesAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ScheduledChange = new()
                {
                    ID = "id",
                    Addons =
                    [
                        new()
                        {
                            AddonID = "addon_id",
                            Name = "name",
                            Quantity = 0,
                        },
                    ],
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PaymentFrequencyCount = 1,
                    PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                    ProductID = "product_id",
                    Quantity = 0,
                    RecurringPreTaxAmount = 70797,
                    TaxInclusive = false,
                    ProductDescription = "product_description",
                    ProductName = "product_name",
                },
                TaxID = "tax_id",
                TrialAmount = 0,
                TrialEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                TrialStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                UsageThresholdAmount = 0,
                UsageThresholdFailureAction = Subscriptions::UsageThresholdFailureAction.Hold,
                STAINLESS_FIXME_PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_PaymentID = "payment_id",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SubscriptionUpdatedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionUpdatedWebhookEvent()
        {
            STAINLESS_FIXME_BusinessID = "business_id",
            STAINLESS_FIXME_Data = new()
            {
                Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                Billing = new()
                {
                    Country = CountryCode.Af,
                    City = "city",
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                BillingMode = Subscriptions::BillingMode.Normal,
                BrandID = "brand_id",
                CancelAtNextBillingDate = true,
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CreditEntitlementCart =
                [
                    new()
                    {
                        AutoTopUp = new()
                        {
                            Enabled = true,
                            Credits = "credits",
                            MaxRefillsPerPeriod = 0,
                            Threshold = "threshold",
                        },
                        CreditEntitlementID = "credit_entitlement_id",
                        CreditEntitlementName = "credit_entitlement_name",
                        CreditsAmount = "credits_amount",
                        ExpiresAtRenewal = true,
                        OverageBalance = "overage_balance",
                        OverageBehavior = CbbOverageBehavior.ForgiveAtReset,
                        OverageEnabled = true,
                        ProductID = "product_id",
                        RemainingBalance = "remaining_balance",
                        RolloverEnabled = true,
                        Unit = "unit",
                        AutoTopUpPaused = true,
                        AutoTopUpRefillsThisPeriod = 0,
                        ExpiresAfterDays = 0,
                        LowBalanceThresholdPercent = 0,
                        MaxRolloverCount = 0,
                        OverageLimit = "overage_limit",
                        RolloverPercentage = 0,
                        RolloverTimeframeCount = 0,
                        RolloverTimeframeInterval = Subscriptions::TimeInterval.Day,
                    },
                ],
                Currency = Currency.Aed,
                Customer = new()
                {
                    CustomerID = "customer_id",
                    Email = "email",
                    Name = "name",
                    Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                    PhoneNumber = "phone_number",
                },
                HasPaymentMethod = true,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                MeterCreditEntitlementCart =
                [
                    new()
                    {
                        CreditEntitlementID = "credit_entitlement_id",
                        MeterID = "meter_id",
                        MeterName = "meter_name",
                        MeterUnitsPerCredit = "meter_units_per_credit",
                        ProductID = "product_id",
                    },
                ],
                Meters =
                [
                    new()
                    {
                        Currency = Currency.Aed,
                        FreeThreshold = 0,
                        MeasurementUnit = "measurement_unit",
                        MeterID = "meter_id",
                        Name = "name",
                        Description = "description",
                        PricePerUnit = "10.50",
                    },
                ],
                NextBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                OnDemand = true,
                PauseAtNextBillingDate = true,
                PaymentFrequencyCount = 0,
                PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                PreviousBillingDate = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ProductID = "product_id",
                Quantity = 0,
                RecurringPreTaxAmount = 0,
                Status = Subscriptions::SubscriptionStatus.Pending,
                SubscriptionID = "subscription_id",
                SubscriptionPeriodCount = 0,
                SubscriptionPeriodInterval = Subscriptions::TimeInterval.Day,
                TaxInclusive = true,
                TrialPeriodDays = 0,
                TrialType = Subscriptions::TrialType.None,
                CancellationComment = "cancellation_comment",
                CancellationFeedback = Subscriptions::CancellationFeedback.TooExpensive,
                CancelledAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CancelledBy = new()
                {
                    ActorType = Subscriptions::ActorType.Customer,
                    Email = "email",
                    Name = "name",
                },
                CollectionMethod = InvoiceCollectionMethod.AutoCharge,
                CustomFieldResponses = [new() { Key = "key", Value = "value" }],
                CustomerBusinessName = "customer_business_name",
                DiscountCyclesRemaining = 0,
                DiscountID = "discount_id",
                Discounts =
                [
                    new()
                    {
                        Amount = 0,
                        BusinessID = "business_id",
                        Code = "code",
                        CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        DiscountID = "discount_id",
                        Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                        Position = 0,
                        PreserveOnPlanChange = true,
                        RestrictedTo = ["string"],
                        TimesUsed = 0,
                        Type = DiscountType.Flat,
                        CyclesRemaining = 0,
                        ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Name = "name",
                        SubscriptionCycles = 0,
                        UsageLimit = 0,
                    },
                ],
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PausedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentMethodID = "payment_method_id",
                PaymentTermsDays = 0,
                ResumesAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                ScheduledChange = new()
                {
                    ID = "id",
                    Addons =
                    [
                        new()
                        {
                            AddonID = "addon_id",
                            Name = "name",
                            Quantity = 0,
                        },
                    ],
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    EffectiveAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    PaymentFrequencyCount = 1,
                    PaymentFrequencyInterval = Subscriptions::TimeInterval.Day,
                    ProductID = "product_id",
                    Quantity = 0,
                    RecurringPreTaxAmount = 70797,
                    TaxInclusive = false,
                    ProductDescription = "product_description",
                    ProductName = "product_name",
                },
                TaxID = "tax_id",
                TrialAmount = 0,
                TrialEnd = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                TrialStart = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                UsageThresholdAmount = 0,
                UsageThresholdFailureAction = Subscriptions::UsageThresholdFailureAction.Hold,
                STAINLESS_FIXME_PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                STAINLESS_FIXME_PaymentID = "payment_id",
            },
            STAINLESS_FIXME_Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
