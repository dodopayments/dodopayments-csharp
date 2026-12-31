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

public class UnsafeUnwrapWebhookEventTest : TestBase
{
    [Fact]
    public void AbandonedCheckoutDetectedValidationWorks()
    {
        UnsafeUnwrapWebhookEvent value = new AbandonedCheckoutDetectedWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new AbandonedCheckoutRecoveredWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new CheckoutSessionBlockedWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new CheckoutSessionCreatedWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new CheckoutSessionExpiredWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new CheckoutSessionUpdatedWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new CreditAddedWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new CreditAutoTopUpFailedWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new CreditAutoTopUpSucceededWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new CreditBalanceLowWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new CreditDeductedWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new CreditExpiredWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new CreditManualAdjustmentWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new CreditOverageChargedWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new CreditOverageResetWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new CreditRolledOverWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new CreditRolloverForfeitedWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new CustomerCreatedWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new CustomerUpdatedWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new DiscountCreatedWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new DiscountDeletedWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new DiscountUpdatedWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new DisputeAcceptedWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new DisputeCancelledWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new DisputeChallengedWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new DisputeExpiredWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new DisputeLostWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new DisputeOpenedWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new DisputeWonWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new DunningRecoveredWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new DunningStartedWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new EntitlementGrantCreatedWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new EntitlementGrantDeliveredWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new EntitlementGrantFailedWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new EntitlementGrantRevokedWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new InvoiceFinalizedWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new InvoiceMarkedUncollectableWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new InvoicePaidWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new InvoicePastDueWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new InvoicePaymentFailedWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new InvoiceReopenedWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new InvoiceSentWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new InvoiceVoidedWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new LicenseKeyCreatedWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new PaymentCancelledWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new PaymentFailedWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new PaymentProcessingWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new PaymentSucceededWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new PayoutCreatedWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new PayoutFailedWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new PayoutInProgressWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new PayoutOnHoldWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new PayoutSuccessWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new ProductCreatedWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new ProductUpdatedWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new RefundFailedWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new RefundSucceededWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new SubscriptionActiveWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new SubscriptionCancelledWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new SubscriptionExpiredWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new SubscriptionFailedWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new SubscriptionOnHoldWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new SubscriptionPastDueWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new SubscriptionPausedWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new SubscriptionPaymentMethodInactiveWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new SubscriptionPlanChangedWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new SubscriptionReactivatedWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new SubscriptionRenewedWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new SubscriptionUnpausedWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new SubscriptionUpcomingResumeWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new SubscriptionUpdatePaymentMethodWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new SubscriptionUpdatedWebhookEvent()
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
        UnsafeUnwrapWebhookEvent value = new AbandonedCheckoutDetectedWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void AbandonedCheckoutRecoveredSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new AbandonedCheckoutRecoveredWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CheckoutSessionBlockedSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new CheckoutSessionBlockedWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CheckoutSessionCreatedSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new CheckoutSessionCreatedWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CheckoutSessionExpiredSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new CheckoutSessionExpiredWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CheckoutSessionUpdatedSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new CheckoutSessionUpdatedWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CreditAddedSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new CreditAddedWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CreditAutoTopUpFailedSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new CreditAutoTopUpFailedWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CreditAutoTopUpSucceededSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new CreditAutoTopUpSucceededWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CreditBalanceLowSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new CreditBalanceLowWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CreditDeductedSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new CreditDeductedWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CreditExpiredSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new CreditExpiredWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CreditManualAdjustmentSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new CreditManualAdjustmentWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CreditOverageChargedSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new CreditOverageChargedWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CreditOverageResetSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new CreditOverageResetWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CreditRolledOverSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new CreditRolledOverWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CreditRolloverForfeitedSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new CreditRolloverForfeitedWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CustomerCreatedSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new CustomerCreatedWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void CustomerUpdatedSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new CustomerUpdatedWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DiscountCreatedSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new DiscountCreatedWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DiscountDeletedSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new DiscountDeletedWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DiscountUpdatedSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new DiscountUpdatedWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DisputeAcceptedSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new DisputeAcceptedWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DisputeCancelledSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new DisputeCancelledWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DisputeChallengedSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new DisputeChallengedWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DisputeExpiredSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new DisputeExpiredWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DisputeLostSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new DisputeLostWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DisputeOpenedSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new DisputeOpenedWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DisputeWonSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new DisputeWonWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DunningRecoveredSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new DunningRecoveredWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DunningStartedSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new DunningStartedWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void EntitlementGrantCreatedSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new EntitlementGrantCreatedWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void EntitlementGrantDeliveredSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new EntitlementGrantDeliveredWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void EntitlementGrantFailedSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new EntitlementGrantFailedWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void EntitlementGrantRevokedSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new EntitlementGrantRevokedWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvoiceFinalizedSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new InvoiceFinalizedWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvoiceMarkedUncollectableSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new InvoiceMarkedUncollectableWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvoicePaidSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new InvoicePaidWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvoicePastDueSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new InvoicePastDueWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvoicePaymentFailedSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new InvoicePaymentFailedWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvoiceReopenedSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new InvoiceReopenedWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvoiceSentSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new InvoiceSentWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvoiceVoidedSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new InvoiceVoidedWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void LicenseKeyCreatedSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new LicenseKeyCreatedWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void PaymentCancelledSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new PaymentCancelledWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void PaymentFailedSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new PaymentFailedWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void PaymentProcessingSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new PaymentProcessingWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void PaymentSucceededSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new PaymentSucceededWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void PayoutCreatedSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new PayoutCreatedWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void PayoutFailedSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new PayoutFailedWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void PayoutInProgressSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new PayoutInProgressWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void PayoutOnHoldSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new PayoutOnHoldWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void PayoutSuccessSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new PayoutSuccessWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ProductCreatedSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new ProductCreatedWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ProductUpdatedSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new ProductUpdatedWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void RefundFailedSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new RefundFailedWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void RefundSucceededSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new RefundSucceededWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SubscriptionActiveSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new SubscriptionActiveWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SubscriptionCancelledSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new SubscriptionCancelledWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SubscriptionExpiredSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new SubscriptionExpiredWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SubscriptionFailedSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new SubscriptionFailedWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SubscriptionOnHoldSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new SubscriptionOnHoldWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SubscriptionPastDueSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new SubscriptionPastDueWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SubscriptionPausedSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new SubscriptionPausedWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SubscriptionPaymentMethodInactiveSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new SubscriptionPaymentMethodInactiveWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SubscriptionPlanChangedSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new SubscriptionPlanChangedWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SubscriptionReactivatedSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new SubscriptionReactivatedWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SubscriptionRenewedSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new SubscriptionRenewedWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SubscriptionUnpausedSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new SubscriptionUnpausedWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SubscriptionUpcomingResumeSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new SubscriptionUpcomingResumeWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SubscriptionUpdatePaymentMethodSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new SubscriptionUpdatePaymentMethodWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void SubscriptionUpdatedSerializationRoundtripWorks()
    {
        UnsafeUnwrapWebhookEvent value = new SubscriptionUpdatedWebhookEvent()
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
        var deserialized = JsonSerializer.Deserialize<UnsafeUnwrapWebhookEvent>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
