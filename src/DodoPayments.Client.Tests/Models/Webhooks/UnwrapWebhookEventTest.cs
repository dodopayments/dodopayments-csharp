using System;
using System.Collections.Generic;
using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.Addons;
using DodoPayments.Client.Models.CreditEntitlements;
using DodoPayments.Client.Models.Discounts;
using DodoPayments.Client.Models.Entitlements;
using DodoPayments.Client.Models.Misc;
using DodoPayments.Client.Models.Products;
using DodoPayments.Client.Models.Products.LocalizedPrices;
using DodoPayments.Client.Models.Webhooks;
using Balances = DodoPayments.Client.Models.CreditEntitlements.Balances;
using Disputes = DodoPayments.Client.Models.Disputes;
using Grants = DodoPayments.Client.Models.Entitlements.Grants;
using Invoices = DodoPayments.Client.Models.Invoices;
using LicenseKeys = DodoPayments.Client.Models.LicenseKeys;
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
            Data = new()
            {
                AbandonedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                AbandonmentReason = AbandonmentReason.PaymentFailed,
                BrandID = "brand_id",
                CustomerID = "customer_id",
                PaymentID = "payment_id",
                Status = Status.Abandoned,
                RecoveredPaymentID = "recovered_payment_id",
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
            BusinessID = "business_id",
            Data = new()
            {
                AbandonedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                AbandonmentReason =
                    AbandonedCheckoutRecoveredWebhookEventDataAbandonmentReason.PaymentFailed,
                BrandID = "brand_id",
                CustomerID = "customer_id",
                PaymentID = "payment_id",
                Status = AbandonedCheckoutRecoveredWebhookEventDataStatus.Abandoned,
                RecoveredPaymentID = "recovered_payment_id",
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void CheckoutSessionBlockedValidationWorks()
    {
        UnwrapWebhookEvent value = new CheckoutSessionBlockedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
            {
                CheckoutSessionID = "checkout_session_id",
                Message = "message",
                Domain = "domain",
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void CheckoutSessionCreatedValidationWorks()
    {
        UnwrapWebhookEvent value = new CheckoutSessionCreatedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
            {
                BillingAddress = new()
                {
                    City = "city",
                    Country = CountryCode.Af,
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                CheckoutSessionID = "checkout_session_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DiscountCodes = ["string"],
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Origin = Origin.Merchant,
                ProductCart =
                [
                    new()
                    {
                        ProductID = "product_id",
                        Quantity = 0,
                        Amount = 0,
                    },
                ],
                SessionType = SessionType.OneTime,
                Status = CheckoutSessionCreatedWebhookEventDataStatus.Open,
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                BillingCurrency = Currency.Aed,
                CustomerEmail = "customer_email",
                CustomerID = "customer_id",
                CustomerName = "customer_name",
                Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
                PaymentID = "payment_id",
                PaymentStatus = Payments::IntentStatus.Succeeded,
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void CheckoutSessionExpiredValidationWorks()
    {
        UnwrapWebhookEvent value = new CheckoutSessionExpiredWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
            {
                BillingAddress = new()
                {
                    City = "city",
                    Country = CountryCode.Af,
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                CheckoutSessionID = "checkout_session_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DiscountCodes = ["string"],
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Origin = CheckoutSessionExpiredWebhookEventDataOrigin.Merchant,
                ProductCart =
                [
                    new()
                    {
                        ProductID = "product_id",
                        Quantity = 0,
                        Amount = 0,
                    },
                ],
                SessionType = CheckoutSessionExpiredWebhookEventDataSessionType.OneTime,
                Status = CheckoutSessionExpiredWebhookEventDataStatus.Open,
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                BillingCurrency = Currency.Aed,
                CustomerEmail = "customer_email",
                CustomerID = "customer_id",
                CustomerName = "customer_name",
                Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
                PaymentID = "payment_id",
                PaymentStatus = Payments::IntentStatus.Succeeded,
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void CheckoutSessionUpdatedValidationWorks()
    {
        UnwrapWebhookEvent value = new CheckoutSessionUpdatedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
            {
                BillingAddress = new()
                {
                    City = "city",
                    Country = CountryCode.Af,
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                CheckoutSessionID = "checkout_session_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DiscountCodes = ["string"],
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Origin = CheckoutSessionUpdatedWebhookEventDataOrigin.Merchant,
                ProductCart =
                [
                    new()
                    {
                        ProductID = "product_id",
                        Quantity = 0,
                        Amount = 0,
                    },
                ],
                SessionType = CheckoutSessionUpdatedWebhookEventDataSessionType.OneTime,
                Status = CheckoutSessionUpdatedWebhookEventDataStatus.Open,
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                BillingCurrency = Currency.Aed,
                CustomerEmail = "customer_email",
                CustomerID = "customer_id",
                CustomerName = "customer_name",
                Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
                PaymentID = "payment_id",
                PaymentStatus = Payments::IntentStatus.Succeeded,
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void CreditAddedValidationWorks()
    {
        UnwrapWebhookEvent value = new CreditAddedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
                TransactionType = Balances::TransactionType.CreditAdded,
                Description = "description",
                GrantID = "grant_id",
                ReferenceID = "reference_id",
                ReferenceType = "reference_type",
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void CreditAutoTopUpFailedValidationWorks()
    {
        UnwrapWebhookEvent value = new CreditAutoTopUpFailedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
            {
                BrandID = "brand_id",
                CreditEntitlementID = "credit_entitlement_id",
                CreditEntitlementName = "credit_entitlement_name",
                CustomerID = "customer_id",
                SubscriptionID = "subscription_id",
                Amount = 0,
                Credits = "credits",
                Currency = Currency.Aed,
                FailureReason = "failure_reason",
                InvoiceID = "invoice_id",
                PaymentID = "payment_id",
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void CreditAutoTopUpSucceededValidationWorks()
    {
        UnwrapWebhookEvent value = new CreditAutoTopUpSucceededWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
            {
                BrandID = "brand_id",
                CreditEntitlementID = "credit_entitlement_id",
                CreditEntitlementName = "credit_entitlement_name",
                CustomerID = "customer_id",
                SubscriptionID = "subscription_id",
                Amount = 0,
                Credits = "credits",
                Currency = Currency.Aed,
                FailureReason = "failure_reason",
                InvoiceID = "invoice_id",
                PaymentID = "payment_id",
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void CreditBalanceLowValidationWorks()
    {
        UnwrapWebhookEvent value = new CreditBalanceLowWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
            {
                AvailableBalance = "available_balance",
                BrandID = "brand_id",
                CreditEntitlementID = "credit_entitlement_id",
                CreditEntitlementName = "credit_entitlement_name",
                CustomerID = "customer_id",
                SubscriptionCreditsAmount = "subscription_credits_amount",
                SubscriptionID = "subscription_id",
                ThresholdAmount = "threshold_amount",
                ThresholdPercent = 0,
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void CreditDeductedValidationWorks()
    {
        UnwrapWebhookEvent value = new CreditDeductedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
                TransactionType = Balances::TransactionType.CreditAdded,
                Description = "description",
                GrantID = "grant_id",
                ReferenceID = "reference_id",
                ReferenceType = "reference_type",
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void CreditExpiredValidationWorks()
    {
        UnwrapWebhookEvent value = new CreditExpiredWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
                TransactionType = Balances::TransactionType.CreditAdded,
                Description = "description",
                GrantID = "grant_id",
                ReferenceID = "reference_id",
                ReferenceType = "reference_type",
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void CreditManualAdjustmentValidationWorks()
    {
        UnwrapWebhookEvent value = new CreditManualAdjustmentWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
                TransactionType = Balances::TransactionType.CreditAdded,
                Description = "description",
                GrantID = "grant_id",
                ReferenceID = "reference_id",
                ReferenceType = "reference_type",
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void CreditOverageChargedValidationWorks()
    {
        UnwrapWebhookEvent value = new CreditOverageChargedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
                TransactionType = Balances::TransactionType.CreditAdded,
                Description = "description",
                GrantID = "grant_id",
                ReferenceID = "reference_id",
                ReferenceType = "reference_type",
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void CreditOverageResetValidationWorks()
    {
        UnwrapWebhookEvent value = new CreditOverageResetWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
                TransactionType = Balances::TransactionType.CreditAdded,
                Description = "description",
                GrantID = "grant_id",
                ReferenceID = "reference_id",
                ReferenceType = "reference_type",
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void CreditRolledOverValidationWorks()
    {
        UnwrapWebhookEvent value = new CreditRolledOverWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
                TransactionType = Balances::TransactionType.CreditAdded,
                Description = "description",
                GrantID = "grant_id",
                ReferenceID = "reference_id",
                ReferenceType = "reference_type",
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void CreditRolloverForfeitedValidationWorks()
    {
        UnwrapWebhookEvent value = new CreditRolloverForfeitedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
                TransactionType = Balances::TransactionType.CreditAdded,
                Description = "description",
                GrantID = "grant_id",
                ReferenceID = "reference_id",
                ReferenceType = "reference_type",
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void CustomerCreatedValidationWorks()
    {
        UnwrapWebhookEvent value = new CustomerCreatedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void CustomerUpdatedValidationWorks()
    {
        UnwrapWebhookEvent value = new CustomerUpdatedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void DiscountCreatedValidationWorks()
    {
        UnwrapWebhookEvent value = new DiscountCreatedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
                DeletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void DiscountDeletedValidationWorks()
    {
        UnwrapWebhookEvent value = new DiscountDeletedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
                DeletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void DiscountUpdatedValidationWorks()
    {
        UnwrapWebhookEvent value = new DiscountUpdatedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
                DeletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void DisputeAcceptedValidationWorks()
    {
        UnwrapWebhookEvent value = new DisputeAcceptedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void DisputeCancelledValidationWorks()
    {
        UnwrapWebhookEvent value = new DisputeCancelledWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void DisputeChallengedValidationWorks()
    {
        UnwrapWebhookEvent value = new DisputeChallengedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void DisputeExpiredValidationWorks()
    {
        UnwrapWebhookEvent value = new DisputeExpiredWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void DisputeLostValidationWorks()
    {
        UnwrapWebhookEvent value = new DisputeLostWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void DisputeOpenedValidationWorks()
    {
        UnwrapWebhookEvent value = new DisputeOpenedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void DisputeWonValidationWorks()
    {
        UnwrapWebhookEvent value = new DisputeWonWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void DunningRecoveredValidationWorks()
    {
        UnwrapWebhookEvent value = new DunningRecoveredWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
            {
                BrandID = "brand_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerID = "customer_id",
                Status = DunningRecoveredWebhookEventDataStatus.Recovering,
                SubscriptionID = "subscription_id",
                TriggerState = TriggerState.OnHold,
                PaymentID = "payment_id",
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void DunningStartedValidationWorks()
    {
        UnwrapWebhookEvent value = new DunningStartedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
            {
                BrandID = "brand_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerID = "customer_id",
                Status = DunningStartedWebhookEventDataStatus.Recovering,
                SubscriptionID = "subscription_id",
                TriggerState = DunningStartedWebhookEventDataTriggerState.OnHold,
                PaymentID = "payment_id",
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void EntitlementGrantCreatedValidationWorks()
    {
        UnwrapWebhookEvent value = new EntitlementGrantCreatedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
            {
                ID = "id",
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerID = "customer_id",
                EntitlementID = "entitlement_id",
                IntegrationType = EntitlementIntegrationType.Discord,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                Status = Grants::EntitlementGrantStatus.Pending,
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
                    Status = LicenseKeys::LicenseKeyStatus.Active,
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
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void EntitlementGrantDeliveredValidationWorks()
    {
        UnwrapWebhookEvent value = new EntitlementGrantDeliveredWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
            {
                ID = "id",
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerID = "customer_id",
                EntitlementID = "entitlement_id",
                IntegrationType = EntitlementIntegrationType.Discord,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                Status = Grants::EntitlementGrantStatus.Pending,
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
                    Status = LicenseKeys::LicenseKeyStatus.Active,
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
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void EntitlementGrantFailedValidationWorks()
    {
        UnwrapWebhookEvent value = new EntitlementGrantFailedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
            {
                ID = "id",
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerID = "customer_id",
                EntitlementID = "entitlement_id",
                IntegrationType = EntitlementIntegrationType.Discord,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                Status = Grants::EntitlementGrantStatus.Pending,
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
                    Status = LicenseKeys::LicenseKeyStatus.Active,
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
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void EntitlementGrantRevokedValidationWorks()
    {
        UnwrapWebhookEvent value = new EntitlementGrantRevokedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
            {
                ID = "id",
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerID = "customer_id",
                EntitlementID = "entitlement_id",
                IntegrationType = EntitlementIntegrationType.Discord,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                Status = Grants::EntitlementGrantStatus.Pending,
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
                    Status = LicenseKeys::LicenseKeyStatus.Active,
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
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void InvoiceFinalizedValidationWorks()
    {
        UnwrapWebhookEvent value = new InvoiceFinalizedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
            {
                AllowedActions = [Invoices::AllowedAction.Edit],
                AmountDue = 0,
                AmountPaid = 0,
                AmountRefunded = 0,
                BillingMode = Invoices::BillingMode.Normal,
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
                EditableFields = [Invoices::EditableField.Customer],
                Frequency = new Invoices::OneTime(),
                InvoiceID = "invoice_id",
                Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
                RefundIds = ["string"],
                RetryCount = 0,
                ReviewRequired = true,
                RowVersion = 0,
                Status = Invoices::InvoiceStatus.Open,
                SubscriptionIds = ["string"],
                Tags = [Invoices::InvoiceTag.Refunded],
                Tax = 0,
                TotalAmount = 0,
                CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
                DueAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DunningState = Invoices::DunningState.NotStarted,
                FinalizedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                HostedUrl = "hosted_url",
                Lines =
                [
                    new()
                    {
                        Amount = 0,
                        Kind = Invoices::Kind.Subscription,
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
                ReminderSettings = new Invoices::Snapshot()
                {
                    OffsetsMinutes = [0],
                    Paused = true,
                    RemindersEnabled = true,
                },
                ReviewDeadline = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void InvoiceMarkedUncollectableValidationWorks()
    {
        UnwrapWebhookEvent value = new InvoiceMarkedUncollectableWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
            {
                AllowedActions = [Invoices::AllowedAction.Edit],
                AmountDue = 0,
                AmountPaid = 0,
                AmountRefunded = 0,
                BillingMode = Invoices::BillingMode.Normal,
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
                EditableFields = [Invoices::EditableField.Customer],
                Frequency = new Invoices::OneTime(),
                InvoiceID = "invoice_id",
                Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
                RefundIds = ["string"],
                RetryCount = 0,
                ReviewRequired = true,
                RowVersion = 0,
                Status = Invoices::InvoiceStatus.Open,
                SubscriptionIds = ["string"],
                Tags = [Invoices::InvoiceTag.Refunded],
                Tax = 0,
                TotalAmount = 0,
                CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
                DueAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DunningState = Invoices::DunningState.NotStarted,
                FinalizedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                HostedUrl = "hosted_url",
                Lines =
                [
                    new()
                    {
                        Amount = 0,
                        Kind = Invoices::Kind.Subscription,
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
                ReminderSettings = new Invoices::Snapshot()
                {
                    OffsetsMinutes = [0],
                    Paused = true,
                    RemindersEnabled = true,
                },
                ReviewDeadline = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void InvoicePaidValidationWorks()
    {
        UnwrapWebhookEvent value = new InvoicePaidWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
            {
                AllowedActions = [Invoices::AllowedAction.Edit],
                AmountDue = 0,
                AmountPaid = 0,
                AmountRefunded = 0,
                BillingMode = Invoices::BillingMode.Normal,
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
                EditableFields = [Invoices::EditableField.Customer],
                Frequency = new Invoices::OneTime(),
                InvoiceID = "invoice_id",
                Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
                RefundIds = ["string"],
                RetryCount = 0,
                ReviewRequired = true,
                RowVersion = 0,
                Status = Invoices::InvoiceStatus.Open,
                SubscriptionIds = ["string"],
                Tags = [Invoices::InvoiceTag.Refunded],
                Tax = 0,
                TotalAmount = 0,
                CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
                DueAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DunningState = Invoices::DunningState.NotStarted,
                FinalizedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                HostedUrl = "hosted_url",
                Lines =
                [
                    new()
                    {
                        Amount = 0,
                        Kind = Invoices::Kind.Subscription,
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
                ReminderSettings = new Invoices::Snapshot()
                {
                    OffsetsMinutes = [0],
                    Paused = true,
                    RemindersEnabled = true,
                },
                ReviewDeadline = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void InvoicePastDueValidationWorks()
    {
        UnwrapWebhookEvent value = new InvoicePastDueWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
            {
                AllowedActions = [Invoices::AllowedAction.Edit],
                AmountDue = 0,
                AmountPaid = 0,
                AmountRefunded = 0,
                BillingMode = Invoices::BillingMode.Normal,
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
                EditableFields = [Invoices::EditableField.Customer],
                Frequency = new Invoices::OneTime(),
                InvoiceID = "invoice_id",
                Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
                RefundIds = ["string"],
                RetryCount = 0,
                ReviewRequired = true,
                RowVersion = 0,
                Status = Invoices::InvoiceStatus.Open,
                SubscriptionIds = ["string"],
                Tags = [Invoices::InvoiceTag.Refunded],
                Tax = 0,
                TotalAmount = 0,
                CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
                DueAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DunningState = Invoices::DunningState.NotStarted,
                FinalizedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                HostedUrl = "hosted_url",
                Lines =
                [
                    new()
                    {
                        Amount = 0,
                        Kind = Invoices::Kind.Subscription,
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
                ReminderSettings = new Invoices::Snapshot()
                {
                    OffsetsMinutes = [0],
                    Paused = true,
                    RemindersEnabled = true,
                },
                ReviewDeadline = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void InvoicePaymentFailedValidationWorks()
    {
        UnwrapWebhookEvent value = new InvoicePaymentFailedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
            {
                AllowedActions = [Invoices::AllowedAction.Edit],
                AmountDue = 0,
                AmountPaid = 0,
                AmountRefunded = 0,
                BillingMode = Invoices::BillingMode.Normal,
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
                EditableFields = [Invoices::EditableField.Customer],
                Frequency = new Invoices::OneTime(),
                InvoiceID = "invoice_id",
                Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
                RefundIds = ["string"],
                RetryCount = 0,
                ReviewRequired = true,
                RowVersion = 0,
                Status = Invoices::InvoiceStatus.Open,
                SubscriptionIds = ["string"],
                Tags = [Invoices::InvoiceTag.Refunded],
                Tax = 0,
                TotalAmount = 0,
                CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
                DueAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DunningState = Invoices::DunningState.NotStarted,
                FinalizedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                HostedUrl = "hosted_url",
                Lines =
                [
                    new()
                    {
                        Amount = 0,
                        Kind = Invoices::Kind.Subscription,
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
                ReminderSettings = new Invoices::Snapshot()
                {
                    OffsetsMinutes = [0],
                    Paused = true,
                    RemindersEnabled = true,
                },
                ReviewDeadline = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void InvoiceReopenedValidationWorks()
    {
        UnwrapWebhookEvent value = new InvoiceReopenedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
            {
                AllowedActions = [Invoices::AllowedAction.Edit],
                AmountDue = 0,
                AmountPaid = 0,
                AmountRefunded = 0,
                BillingMode = Invoices::BillingMode.Normal,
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
                EditableFields = [Invoices::EditableField.Customer],
                Frequency = new Invoices::OneTime(),
                InvoiceID = "invoice_id",
                Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
                RefundIds = ["string"],
                RetryCount = 0,
                ReviewRequired = true,
                RowVersion = 0,
                Status = Invoices::InvoiceStatus.Open,
                SubscriptionIds = ["string"],
                Tags = [Invoices::InvoiceTag.Refunded],
                Tax = 0,
                TotalAmount = 0,
                CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
                DueAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DunningState = Invoices::DunningState.NotStarted,
                FinalizedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                HostedUrl = "hosted_url",
                Lines =
                [
                    new()
                    {
                        Amount = 0,
                        Kind = Invoices::Kind.Subscription,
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
                ReminderSettings = new Invoices::Snapshot()
                {
                    OffsetsMinutes = [0],
                    Paused = true,
                    RemindersEnabled = true,
                },
                ReviewDeadline = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void InvoiceSentValidationWorks()
    {
        UnwrapWebhookEvent value = new InvoiceSentWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
            {
                AllowedActions = [Invoices::AllowedAction.Edit],
                AmountDue = 0,
                AmountPaid = 0,
                AmountRefunded = 0,
                BillingMode = Invoices::BillingMode.Normal,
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
                EditableFields = [Invoices::EditableField.Customer],
                Frequency = new Invoices::OneTime(),
                InvoiceID = "invoice_id",
                Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
                RefundIds = ["string"],
                RetryCount = 0,
                ReviewRequired = true,
                RowVersion = 0,
                Status = Invoices::InvoiceStatus.Open,
                SubscriptionIds = ["string"],
                Tags = [Invoices::InvoiceTag.Refunded],
                Tax = 0,
                TotalAmount = 0,
                CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
                DueAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DunningState = Invoices::DunningState.NotStarted,
                FinalizedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                HostedUrl = "hosted_url",
                Lines =
                [
                    new()
                    {
                        Amount = 0,
                        Kind = Invoices::Kind.Subscription,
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
                ReminderSettings = new Invoices::Snapshot()
                {
                    OffsetsMinutes = [0],
                    Paused = true,
                    RemindersEnabled = true,
                },
                ReviewDeadline = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void InvoiceVoidedValidationWorks()
    {
        UnwrapWebhookEvent value = new InvoiceVoidedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
            {
                AllowedActions = [Invoices::AllowedAction.Edit],
                AmountDue = 0,
                AmountPaid = 0,
                AmountRefunded = 0,
                BillingMode = Invoices::BillingMode.Normal,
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
                EditableFields = [Invoices::EditableField.Customer],
                Frequency = new Invoices::OneTime(),
                InvoiceID = "invoice_id",
                Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
                RefundIds = ["string"],
                RetryCount = 0,
                ReviewRequired = true,
                RowVersion = 0,
                Status = Invoices::InvoiceStatus.Open,
                SubscriptionIds = ["string"],
                Tags = [Invoices::InvoiceTag.Refunded],
                Tax = 0,
                TotalAmount = 0,
                CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
                DueAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DunningState = Invoices::DunningState.NotStarted,
                FinalizedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                HostedUrl = "hosted_url",
                Lines =
                [
                    new()
                    {
                        Amount = 0,
                        Kind = Invoices::Kind.Subscription,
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
                ReminderSettings = new Invoices::Snapshot()
                {
                    OffsetsMinutes = [0],
                    Paused = true,
                    RemindersEnabled = true,
                },
                ReviewDeadline = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void LicenseKeyCreatedValidationWorks()
    {
        UnwrapWebhookEvent value = new LicenseKeyCreatedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
            {
                ID = "lic_123",
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2024-01-01T00:00:00Z"),
                CustomerID = "cus_123",
                InstancesCount = 0,
                Key = "key",
                ProductID = "product_id",
                Source = LicenseKeys::LicenseKeySource.Auto,
                Status = LicenseKeys::LicenseKeyStatus.Active,
                ActivationsLimit = 5,
                ExpiresAt = DateTimeOffset.Parse("2024-12-31T23:59:59Z"),
                ExternalLicenseID = "external_license_id",
                PaymentID = "payment_id",
                SubscriptionID = "subscription_id",
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void PaymentCancelledValidationWorks()
    {
        UnwrapWebhookEvent value = new PaymentCancelledWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void PaymentFailedValidationWorks()
    {
        UnwrapWebhookEvent value = new PaymentFailedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void PaymentProcessingValidationWorks()
    {
        UnwrapWebhookEvent value = new PaymentProcessingWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void PaymentSucceededValidationWorks()
    {
        UnwrapWebhookEvent value = new PaymentSucceededWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void PayoutCreatedValidationWorks()
    {
        UnwrapWebhookEvent value = new PayoutCreatedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
            {
                Amount = 0,
                BusinessID = "business_id",
                Chargebacks = 0,
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Currency = Currency.Aed,
                Fee = 0,
                PaymentMethod = "payment_method",
                PayoutID = "payout_id",
                Refunds = 0,
                Status = PayoutCreatedWebhookEventDataStatus.NotInitiated,
                Tax = 0,
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Name = "name",
                PayoutDocumentUrl = "payout_document_url",
                Remarks = "remarks",
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void PayoutFailedValidationWorks()
    {
        UnwrapWebhookEvent value = new PayoutFailedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
            {
                Amount = 0,
                BusinessID = "business_id",
                Chargebacks = 0,
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Currency = Currency.Aed,
                Fee = 0,
                PaymentMethod = "payment_method",
                PayoutID = "payout_id",
                Refunds = 0,
                Status = PayoutFailedWebhookEventDataStatus.NotInitiated,
                Tax = 0,
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Name = "name",
                PayoutDocumentUrl = "payout_document_url",
                Remarks = "remarks",
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void PayoutInProgressValidationWorks()
    {
        UnwrapWebhookEvent value = new PayoutInProgressWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
            {
                Amount = 0,
                BusinessID = "business_id",
                Chargebacks = 0,
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Currency = Currency.Aed,
                Fee = 0,
                PaymentMethod = "payment_method",
                PayoutID = "payout_id",
                Refunds = 0,
                Status = PayoutInProgressWebhookEventDataStatus.NotInitiated,
                Tax = 0,
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Name = "name",
                PayoutDocumentUrl = "payout_document_url",
                Remarks = "remarks",
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void PayoutOnHoldValidationWorks()
    {
        UnwrapWebhookEvent value = new PayoutOnHoldWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
            {
                Amount = 0,
                BusinessID = "business_id",
                Chargebacks = 0,
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Currency = Currency.Aed,
                Fee = 0,
                PaymentMethod = "payment_method",
                PayoutID = "payout_id",
                Refunds = 0,
                Status = PayoutOnHoldWebhookEventDataStatus.NotInitiated,
                Tax = 0,
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Name = "name",
                PayoutDocumentUrl = "payout_document_url",
                Remarks = "remarks",
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void PayoutSuccessValidationWorks()
    {
        UnwrapWebhookEvent value = new PayoutSuccessWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
            {
                Amount = 0,
                BusinessID = "business_id",
                Chargebacks = 0,
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Currency = Currency.Aed,
                Fee = 0,
                PaymentMethod = "payment_method",
                PayoutID = "payout_id",
                Refunds = 0,
                Status = PayoutSuccessWebhookEventDataStatus.NotInitiated,
                Tax = 0,
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Name = "name",
                PayoutDocumentUrl = "payout_document_url",
                Remarks = "remarks",
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void ProductCreatedValidationWorks()
    {
        UnwrapWebhookEvent value = new ProductCreatedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
                IsArchived = true,
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void ProductUpdatedValidationWorks()
    {
        UnwrapWebhookEvent value = new ProductUpdatedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
                IsArchived = true,
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void RefundFailedValidationWorks()
    {
        UnwrapWebhookEvent value = new RefundFailedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void RefundSucceededValidationWorks()
    {
        UnwrapWebhookEvent value = new RefundSucceededWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void SubscriptionActiveValidationWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionActiveWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
                CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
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
                PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentID = "payment_id",
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void SubscriptionCancelledValidationWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionCancelledWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
                CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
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
                PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentID = "payment_id",
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void SubscriptionExpiredValidationWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionExpiredWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
                CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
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
                PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentID = "payment_id",
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void SubscriptionFailedValidationWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionFailedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
                CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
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
                PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentID = "payment_id",
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void SubscriptionOnHoldValidationWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionOnHoldWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
                CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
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
                PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentID = "payment_id",
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void SubscriptionPastDueValidationWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionPastDueWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
                CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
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
                PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentID = "payment_id",
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void SubscriptionPausedValidationWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionPausedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
                CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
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
                PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentID = "payment_id",
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void SubscriptionPaymentMethodInactiveValidationWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionPaymentMethodInactiveWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
                CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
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
                PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentID = "payment_id",
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void SubscriptionPlanChangedValidationWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionPlanChangedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
                CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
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
                PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentID = "payment_id",
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void SubscriptionReactivatedValidationWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionReactivatedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
                CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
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
                PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentID = "payment_id",
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void SubscriptionRenewedValidationWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionRenewedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
                CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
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
                PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentID = "payment_id",
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void SubscriptionUnpausedValidationWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionUnpausedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
                CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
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
                PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentID = "payment_id",
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void SubscriptionUpcomingResumeValidationWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionUpcomingResumeWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
                CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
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
                PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentID = "payment_id",
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void SubscriptionUpdatePaymentMethodValidationWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionUpdatePaymentMethodWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
                CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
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
                PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentID = "payment_id",
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void SubscriptionUpdatedValidationWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionUpdatedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
                CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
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
                PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentID = "payment_id",
            },
            Timestamp = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };
        value.Validate();
    }

    [Fact]
    public void AbandonedCheckoutDetectedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new AbandonedCheckoutDetectedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
            {
                AbandonedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                AbandonmentReason = AbandonmentReason.PaymentFailed,
                BrandID = "brand_id",
                CustomerID = "customer_id",
                PaymentID = "payment_id",
                Status = Status.Abandoned,
                RecoveredPaymentID = "recovered_payment_id",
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
            BusinessID = "business_id",
            Data = new()
            {
                AbandonedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                AbandonmentReason =
                    AbandonedCheckoutRecoveredWebhookEventDataAbandonmentReason.PaymentFailed,
                BrandID = "brand_id",
                CustomerID = "customer_id",
                PaymentID = "payment_id",
                Status = AbandonedCheckoutRecoveredWebhookEventDataStatus.Abandoned,
                RecoveredPaymentID = "recovered_payment_id",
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
    public void CheckoutSessionBlockedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new CheckoutSessionBlockedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
            {
                CheckoutSessionID = "checkout_session_id",
                Message = "message",
                Domain = "domain",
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
    public void CheckoutSessionCreatedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new CheckoutSessionCreatedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
            {
                BillingAddress = new()
                {
                    City = "city",
                    Country = CountryCode.Af,
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                CheckoutSessionID = "checkout_session_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DiscountCodes = ["string"],
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Origin = Origin.Merchant,
                ProductCart =
                [
                    new()
                    {
                        ProductID = "product_id",
                        Quantity = 0,
                        Amount = 0,
                    },
                ],
                SessionType = SessionType.OneTime,
                Status = CheckoutSessionCreatedWebhookEventDataStatus.Open,
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                BillingCurrency = Currency.Aed,
                CustomerEmail = "customer_email",
                CustomerID = "customer_id",
                CustomerName = "customer_name",
                Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
                PaymentID = "payment_id",
                PaymentStatus = Payments::IntentStatus.Succeeded,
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
    public void CheckoutSessionExpiredSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new CheckoutSessionExpiredWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
            {
                BillingAddress = new()
                {
                    City = "city",
                    Country = CountryCode.Af,
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                CheckoutSessionID = "checkout_session_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DiscountCodes = ["string"],
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Origin = CheckoutSessionExpiredWebhookEventDataOrigin.Merchant,
                ProductCart =
                [
                    new()
                    {
                        ProductID = "product_id",
                        Quantity = 0,
                        Amount = 0,
                    },
                ],
                SessionType = CheckoutSessionExpiredWebhookEventDataSessionType.OneTime,
                Status = CheckoutSessionExpiredWebhookEventDataStatus.Open,
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                BillingCurrency = Currency.Aed,
                CustomerEmail = "customer_email",
                CustomerID = "customer_id",
                CustomerName = "customer_name",
                Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
                PaymentID = "payment_id",
                PaymentStatus = Payments::IntentStatus.Succeeded,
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
    public void CheckoutSessionUpdatedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new CheckoutSessionUpdatedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
            {
                BillingAddress = new()
                {
                    City = "city",
                    Country = CountryCode.Af,
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                CheckoutSessionID = "checkout_session_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DiscountCodes = ["string"],
                ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Origin = CheckoutSessionUpdatedWebhookEventDataOrigin.Merchant,
                ProductCart =
                [
                    new()
                    {
                        ProductID = "product_id",
                        Quantity = 0,
                        Amount = 0,
                    },
                ],
                SessionType = CheckoutSessionUpdatedWebhookEventDataSessionType.OneTime,
                Status = CheckoutSessionUpdatedWebhookEventDataStatus.Open,
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                BillingCurrency = Currency.Aed,
                CustomerEmail = "customer_email",
                CustomerID = "customer_id",
                CustomerName = "customer_name",
                Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
                PaymentID = "payment_id",
                PaymentStatus = Payments::IntentStatus.Succeeded,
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
    public void CreditAddedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new CreditAddedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
                TransactionType = Balances::TransactionType.CreditAdded,
                Description = "description",
                GrantID = "grant_id",
                ReferenceID = "reference_id",
                ReferenceType = "reference_type",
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
    public void CreditAutoTopUpFailedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new CreditAutoTopUpFailedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
            {
                BrandID = "brand_id",
                CreditEntitlementID = "credit_entitlement_id",
                CreditEntitlementName = "credit_entitlement_name",
                CustomerID = "customer_id",
                SubscriptionID = "subscription_id",
                Amount = 0,
                Credits = "credits",
                Currency = Currency.Aed,
                FailureReason = "failure_reason",
                InvoiceID = "invoice_id",
                PaymentID = "payment_id",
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
    public void CreditAutoTopUpSucceededSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new CreditAutoTopUpSucceededWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
            {
                BrandID = "brand_id",
                CreditEntitlementID = "credit_entitlement_id",
                CreditEntitlementName = "credit_entitlement_name",
                CustomerID = "customer_id",
                SubscriptionID = "subscription_id",
                Amount = 0,
                Credits = "credits",
                Currency = Currency.Aed,
                FailureReason = "failure_reason",
                InvoiceID = "invoice_id",
                PaymentID = "payment_id",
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
    public void CreditBalanceLowSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new CreditBalanceLowWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
            {
                AvailableBalance = "available_balance",
                BrandID = "brand_id",
                CreditEntitlementID = "credit_entitlement_id",
                CreditEntitlementName = "credit_entitlement_name",
                CustomerID = "customer_id",
                SubscriptionCreditsAmount = "subscription_credits_amount",
                SubscriptionID = "subscription_id",
                ThresholdAmount = "threshold_amount",
                ThresholdPercent = 0,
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
    public void CreditDeductedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new CreditDeductedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
                TransactionType = Balances::TransactionType.CreditAdded,
                Description = "description",
                GrantID = "grant_id",
                ReferenceID = "reference_id",
                ReferenceType = "reference_type",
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
    public void CreditExpiredSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new CreditExpiredWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
                TransactionType = Balances::TransactionType.CreditAdded,
                Description = "description",
                GrantID = "grant_id",
                ReferenceID = "reference_id",
                ReferenceType = "reference_type",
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
    public void CreditManualAdjustmentSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new CreditManualAdjustmentWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
                TransactionType = Balances::TransactionType.CreditAdded,
                Description = "description",
                GrantID = "grant_id",
                ReferenceID = "reference_id",
                ReferenceType = "reference_type",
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
    public void CreditOverageChargedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new CreditOverageChargedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
                TransactionType = Balances::TransactionType.CreditAdded,
                Description = "description",
                GrantID = "grant_id",
                ReferenceID = "reference_id",
                ReferenceType = "reference_type",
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
    public void CreditOverageResetSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new CreditOverageResetWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
                TransactionType = Balances::TransactionType.CreditAdded,
                Description = "description",
                GrantID = "grant_id",
                ReferenceID = "reference_id",
                ReferenceType = "reference_type",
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
    public void CreditRolledOverSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new CreditRolledOverWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
                TransactionType = Balances::TransactionType.CreditAdded,
                Description = "description",
                GrantID = "grant_id",
                ReferenceID = "reference_id",
                ReferenceType = "reference_type",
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
    public void CreditRolloverForfeitedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new CreditRolloverForfeitedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
                TransactionType = Balances::TransactionType.CreditAdded,
                Description = "description",
                GrantID = "grant_id",
                ReferenceID = "reference_id",
                ReferenceType = "reference_type",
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
    public void CustomerCreatedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new CustomerCreatedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
    public void CustomerUpdatedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new CustomerUpdatedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
    public void DiscountCreatedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new DiscountCreatedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
                DeletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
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
    public void DiscountDeletedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new DiscountDeletedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
                DeletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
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
    public void DiscountUpdatedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new DiscountUpdatedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
                DeletedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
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
    public void DisputeAcceptedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new DisputeAcceptedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
    public void DisputeCancelledSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new DisputeCancelledWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
    public void DisputeChallengedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new DisputeChallengedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
    public void DisputeExpiredSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new DisputeExpiredWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
    public void DisputeLostSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new DisputeLostWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
    public void DisputeOpenedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new DisputeOpenedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
    public void DisputeWonSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new DisputeWonWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
    public void DunningRecoveredSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new DunningRecoveredWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
            {
                BrandID = "brand_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerID = "customer_id",
                Status = DunningRecoveredWebhookEventDataStatus.Recovering,
                SubscriptionID = "subscription_id",
                TriggerState = TriggerState.OnHold,
                PaymentID = "payment_id",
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
    public void DunningStartedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new DunningStartedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
            {
                BrandID = "brand_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerID = "customer_id",
                Status = DunningStartedWebhookEventDataStatus.Recovering,
                SubscriptionID = "subscription_id",
                TriggerState = DunningStartedWebhookEventDataTriggerState.OnHold,
                PaymentID = "payment_id",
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
    public void EntitlementGrantCreatedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new EntitlementGrantCreatedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
            {
                ID = "id",
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerID = "customer_id",
                EntitlementID = "entitlement_id",
                IntegrationType = EntitlementIntegrationType.Discord,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                Status = Grants::EntitlementGrantStatus.Pending,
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
                    Status = LicenseKeys::LicenseKeyStatus.Active,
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
    public void EntitlementGrantDeliveredSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new EntitlementGrantDeliveredWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
            {
                ID = "id",
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerID = "customer_id",
                EntitlementID = "entitlement_id",
                IntegrationType = EntitlementIntegrationType.Discord,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                Status = Grants::EntitlementGrantStatus.Pending,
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
                    Status = LicenseKeys::LicenseKeyStatus.Active,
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
    public void EntitlementGrantFailedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new EntitlementGrantFailedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
            {
                ID = "id",
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerID = "customer_id",
                EntitlementID = "entitlement_id",
                IntegrationType = EntitlementIntegrationType.Discord,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                Status = Grants::EntitlementGrantStatus.Pending,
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
                    Status = LicenseKeys::LicenseKeyStatus.Active,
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
    public void EntitlementGrantRevokedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new EntitlementGrantRevokedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
            {
                ID = "id",
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                CustomerID = "customer_id",
                EntitlementID = "entitlement_id",
                IntegrationType = EntitlementIntegrationType.Discord,
                Metadata = new Dictionary<string, MetadataItem>() { { "foo", "string" } },
                Status = Grants::EntitlementGrantStatus.Pending,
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
                    Status = LicenseKeys::LicenseKeyStatus.Active,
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
    public void InvoiceFinalizedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new InvoiceFinalizedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
            {
                AllowedActions = [Invoices::AllowedAction.Edit],
                AmountDue = 0,
                AmountPaid = 0,
                AmountRefunded = 0,
                BillingMode = Invoices::BillingMode.Normal,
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
                EditableFields = [Invoices::EditableField.Customer],
                Frequency = new Invoices::OneTime(),
                InvoiceID = "invoice_id",
                Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
                RefundIds = ["string"],
                RetryCount = 0,
                ReviewRequired = true,
                RowVersion = 0,
                Status = Invoices::InvoiceStatus.Open,
                SubscriptionIds = ["string"],
                Tags = [Invoices::InvoiceTag.Refunded],
                Tax = 0,
                TotalAmount = 0,
                CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
                DueAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DunningState = Invoices::DunningState.NotStarted,
                FinalizedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                HostedUrl = "hosted_url",
                Lines =
                [
                    new()
                    {
                        Amount = 0,
                        Kind = Invoices::Kind.Subscription,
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
                ReminderSettings = new Invoices::Snapshot()
                {
                    OffsetsMinutes = [0],
                    Paused = true,
                    RemindersEnabled = true,
                },
                ReviewDeadline = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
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
    public void InvoiceMarkedUncollectableSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new InvoiceMarkedUncollectableWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
            {
                AllowedActions = [Invoices::AllowedAction.Edit],
                AmountDue = 0,
                AmountPaid = 0,
                AmountRefunded = 0,
                BillingMode = Invoices::BillingMode.Normal,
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
                EditableFields = [Invoices::EditableField.Customer],
                Frequency = new Invoices::OneTime(),
                InvoiceID = "invoice_id",
                Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
                RefundIds = ["string"],
                RetryCount = 0,
                ReviewRequired = true,
                RowVersion = 0,
                Status = Invoices::InvoiceStatus.Open,
                SubscriptionIds = ["string"],
                Tags = [Invoices::InvoiceTag.Refunded],
                Tax = 0,
                TotalAmount = 0,
                CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
                DueAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DunningState = Invoices::DunningState.NotStarted,
                FinalizedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                HostedUrl = "hosted_url",
                Lines =
                [
                    new()
                    {
                        Amount = 0,
                        Kind = Invoices::Kind.Subscription,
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
                ReminderSettings = new Invoices::Snapshot()
                {
                    OffsetsMinutes = [0],
                    Paused = true,
                    RemindersEnabled = true,
                },
                ReviewDeadline = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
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
    public void InvoicePaidSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new InvoicePaidWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
            {
                AllowedActions = [Invoices::AllowedAction.Edit],
                AmountDue = 0,
                AmountPaid = 0,
                AmountRefunded = 0,
                BillingMode = Invoices::BillingMode.Normal,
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
                EditableFields = [Invoices::EditableField.Customer],
                Frequency = new Invoices::OneTime(),
                InvoiceID = "invoice_id",
                Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
                RefundIds = ["string"],
                RetryCount = 0,
                ReviewRequired = true,
                RowVersion = 0,
                Status = Invoices::InvoiceStatus.Open,
                SubscriptionIds = ["string"],
                Tags = [Invoices::InvoiceTag.Refunded],
                Tax = 0,
                TotalAmount = 0,
                CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
                DueAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DunningState = Invoices::DunningState.NotStarted,
                FinalizedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                HostedUrl = "hosted_url",
                Lines =
                [
                    new()
                    {
                        Amount = 0,
                        Kind = Invoices::Kind.Subscription,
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
                ReminderSettings = new Invoices::Snapshot()
                {
                    OffsetsMinutes = [0],
                    Paused = true,
                    RemindersEnabled = true,
                },
                ReviewDeadline = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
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
    public void InvoicePastDueSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new InvoicePastDueWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
            {
                AllowedActions = [Invoices::AllowedAction.Edit],
                AmountDue = 0,
                AmountPaid = 0,
                AmountRefunded = 0,
                BillingMode = Invoices::BillingMode.Normal,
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
                EditableFields = [Invoices::EditableField.Customer],
                Frequency = new Invoices::OneTime(),
                InvoiceID = "invoice_id",
                Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
                RefundIds = ["string"],
                RetryCount = 0,
                ReviewRequired = true,
                RowVersion = 0,
                Status = Invoices::InvoiceStatus.Open,
                SubscriptionIds = ["string"],
                Tags = [Invoices::InvoiceTag.Refunded],
                Tax = 0,
                TotalAmount = 0,
                CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
                DueAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DunningState = Invoices::DunningState.NotStarted,
                FinalizedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                HostedUrl = "hosted_url",
                Lines =
                [
                    new()
                    {
                        Amount = 0,
                        Kind = Invoices::Kind.Subscription,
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
                ReminderSettings = new Invoices::Snapshot()
                {
                    OffsetsMinutes = [0],
                    Paused = true,
                    RemindersEnabled = true,
                },
                ReviewDeadline = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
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
    public void InvoicePaymentFailedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new InvoicePaymentFailedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
            {
                AllowedActions = [Invoices::AllowedAction.Edit],
                AmountDue = 0,
                AmountPaid = 0,
                AmountRefunded = 0,
                BillingMode = Invoices::BillingMode.Normal,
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
                EditableFields = [Invoices::EditableField.Customer],
                Frequency = new Invoices::OneTime(),
                InvoiceID = "invoice_id",
                Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
                RefundIds = ["string"],
                RetryCount = 0,
                ReviewRequired = true,
                RowVersion = 0,
                Status = Invoices::InvoiceStatus.Open,
                SubscriptionIds = ["string"],
                Tags = [Invoices::InvoiceTag.Refunded],
                Tax = 0,
                TotalAmount = 0,
                CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
                DueAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DunningState = Invoices::DunningState.NotStarted,
                FinalizedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                HostedUrl = "hosted_url",
                Lines =
                [
                    new()
                    {
                        Amount = 0,
                        Kind = Invoices::Kind.Subscription,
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
                ReminderSettings = new Invoices::Snapshot()
                {
                    OffsetsMinutes = [0],
                    Paused = true,
                    RemindersEnabled = true,
                },
                ReviewDeadline = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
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
    public void InvoiceReopenedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new InvoiceReopenedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
            {
                AllowedActions = [Invoices::AllowedAction.Edit],
                AmountDue = 0,
                AmountPaid = 0,
                AmountRefunded = 0,
                BillingMode = Invoices::BillingMode.Normal,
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
                EditableFields = [Invoices::EditableField.Customer],
                Frequency = new Invoices::OneTime(),
                InvoiceID = "invoice_id",
                Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
                RefundIds = ["string"],
                RetryCount = 0,
                ReviewRequired = true,
                RowVersion = 0,
                Status = Invoices::InvoiceStatus.Open,
                SubscriptionIds = ["string"],
                Tags = [Invoices::InvoiceTag.Refunded],
                Tax = 0,
                TotalAmount = 0,
                CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
                DueAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DunningState = Invoices::DunningState.NotStarted,
                FinalizedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                HostedUrl = "hosted_url",
                Lines =
                [
                    new()
                    {
                        Amount = 0,
                        Kind = Invoices::Kind.Subscription,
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
                ReminderSettings = new Invoices::Snapshot()
                {
                    OffsetsMinutes = [0],
                    Paused = true,
                    RemindersEnabled = true,
                },
                ReviewDeadline = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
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
    public void InvoiceSentSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new InvoiceSentWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
            {
                AllowedActions = [Invoices::AllowedAction.Edit],
                AmountDue = 0,
                AmountPaid = 0,
                AmountRefunded = 0,
                BillingMode = Invoices::BillingMode.Normal,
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
                EditableFields = [Invoices::EditableField.Customer],
                Frequency = new Invoices::OneTime(),
                InvoiceID = "invoice_id",
                Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
                RefundIds = ["string"],
                RetryCount = 0,
                ReviewRequired = true,
                RowVersion = 0,
                Status = Invoices::InvoiceStatus.Open,
                SubscriptionIds = ["string"],
                Tags = [Invoices::InvoiceTag.Refunded],
                Tax = 0,
                TotalAmount = 0,
                CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
                DueAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DunningState = Invoices::DunningState.NotStarted,
                FinalizedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                HostedUrl = "hosted_url",
                Lines =
                [
                    new()
                    {
                        Amount = 0,
                        Kind = Invoices::Kind.Subscription,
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
                ReminderSettings = new Invoices::Snapshot()
                {
                    OffsetsMinutes = [0],
                    Paused = true,
                    RemindersEnabled = true,
                },
                ReviewDeadline = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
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
    public void InvoiceVoidedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new InvoiceVoidedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
            {
                AllowedActions = [Invoices::AllowedAction.Edit],
                AmountDue = 0,
                AmountPaid = 0,
                AmountRefunded = 0,
                BillingMode = Invoices::BillingMode.Normal,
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
                EditableFields = [Invoices::EditableField.Customer],
                Frequency = new Invoices::OneTime(),
                InvoiceID = "invoice_id",
                Metadata = JsonSerializer.Deserialize<JsonElement>("{}"),
                RefundIds = ["string"],
                RetryCount = 0,
                ReviewRequired = true,
                RowVersion = 0,
                Status = Invoices::InvoiceStatus.Open,
                SubscriptionIds = ["string"],
                Tags = [Invoices::InvoiceTag.Refunded],
                Tax = 0,
                TotalAmount = 0,
                CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
                DueAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DunningState = Invoices::DunningState.NotStarted,
                FinalizedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                HostedUrl = "hosted_url",
                Lines =
                [
                    new()
                    {
                        Amount = 0,
                        Kind = Invoices::Kind.Subscription,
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
                ReminderSettings = new Invoices::Snapshot()
                {
                    OffsetsMinutes = [0],
                    Paused = true,
                    RemindersEnabled = true,
                },
                ReviewDeadline = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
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
    public void LicenseKeyCreatedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new LicenseKeyCreatedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
            {
                ID = "lic_123",
                BrandID = "brand_id",
                BusinessID = "business_id",
                CreatedAt = DateTimeOffset.Parse("2024-01-01T00:00:00Z"),
                CustomerID = "cus_123",
                InstancesCount = 0,
                Key = "key",
                ProductID = "product_id",
                Source = LicenseKeys::LicenseKeySource.Auto,
                Status = LicenseKeys::LicenseKeyStatus.Active,
                ActivationsLimit = 5,
                ExpiresAt = DateTimeOffset.Parse("2024-12-31T23:59:59Z"),
                ExternalLicenseID = "external_license_id",
                PaymentID = "payment_id",
                SubscriptionID = "subscription_id",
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
    public void PaymentCancelledSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new PaymentCancelledWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
    public void PaymentFailedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new PaymentFailedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
    public void PaymentProcessingSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new PaymentProcessingWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
    public void PaymentSucceededSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new PaymentSucceededWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
    public void PayoutCreatedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new PayoutCreatedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
            {
                Amount = 0,
                BusinessID = "business_id",
                Chargebacks = 0,
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Currency = Currency.Aed,
                Fee = 0,
                PaymentMethod = "payment_method",
                PayoutID = "payout_id",
                Refunds = 0,
                Status = PayoutCreatedWebhookEventDataStatus.NotInitiated,
                Tax = 0,
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Name = "name",
                PayoutDocumentUrl = "payout_document_url",
                Remarks = "remarks",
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
    public void PayoutFailedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new PayoutFailedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
            {
                Amount = 0,
                BusinessID = "business_id",
                Chargebacks = 0,
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Currency = Currency.Aed,
                Fee = 0,
                PaymentMethod = "payment_method",
                PayoutID = "payout_id",
                Refunds = 0,
                Status = PayoutFailedWebhookEventDataStatus.NotInitiated,
                Tax = 0,
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Name = "name",
                PayoutDocumentUrl = "payout_document_url",
                Remarks = "remarks",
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
    public void PayoutInProgressSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new PayoutInProgressWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
            {
                Amount = 0,
                BusinessID = "business_id",
                Chargebacks = 0,
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Currency = Currency.Aed,
                Fee = 0,
                PaymentMethod = "payment_method",
                PayoutID = "payout_id",
                Refunds = 0,
                Status = PayoutInProgressWebhookEventDataStatus.NotInitiated,
                Tax = 0,
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Name = "name",
                PayoutDocumentUrl = "payout_document_url",
                Remarks = "remarks",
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
    public void PayoutOnHoldSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new PayoutOnHoldWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
            {
                Amount = 0,
                BusinessID = "business_id",
                Chargebacks = 0,
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Currency = Currency.Aed,
                Fee = 0,
                PaymentMethod = "payment_method",
                PayoutID = "payout_id",
                Refunds = 0,
                Status = PayoutOnHoldWebhookEventDataStatus.NotInitiated,
                Tax = 0,
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Name = "name",
                PayoutDocumentUrl = "payout_document_url",
                Remarks = "remarks",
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
    public void PayoutSuccessSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new PayoutSuccessWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
            {
                Amount = 0,
                BusinessID = "business_id",
                Chargebacks = 0,
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Currency = Currency.Aed,
                Fee = 0,
                PaymentMethod = "payment_method",
                PayoutID = "payout_id",
                Refunds = 0,
                Status = PayoutSuccessWebhookEventDataStatus.NotInitiated,
                Tax = 0,
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Name = "name",
                PayoutDocumentUrl = "payout_document_url",
                Remarks = "remarks",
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
    public void ProductCreatedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new ProductCreatedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
                IsArchived = true,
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
    public void ProductUpdatedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new ProductUpdatedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
                IsArchived = true,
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
    public void RefundFailedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new RefundFailedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
    public void RefundSucceededSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new RefundSucceededWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
    public void SubscriptionActiveSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionActiveWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
                CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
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
                PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentID = "payment_id",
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
    public void SubscriptionCancelledSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionCancelledWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
                CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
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
                PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentID = "payment_id",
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
    public void SubscriptionExpiredSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionExpiredWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
                CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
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
                PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentID = "payment_id",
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
    public void SubscriptionFailedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionFailedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
                CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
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
                PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentID = "payment_id",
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
    public void SubscriptionOnHoldSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionOnHoldWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
                CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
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
                PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentID = "payment_id",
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
    public void SubscriptionPastDueSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionPastDueWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
                CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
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
                PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentID = "payment_id",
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
    public void SubscriptionPausedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionPausedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
                CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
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
                PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentID = "payment_id",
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
    public void SubscriptionPaymentMethodInactiveSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionPaymentMethodInactiveWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
                CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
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
                PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentID = "payment_id",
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
    public void SubscriptionPlanChangedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionPlanChangedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
                CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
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
                PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentID = "payment_id",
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
    public void SubscriptionReactivatedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionReactivatedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
                CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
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
                PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentID = "payment_id",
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
    public void SubscriptionRenewedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionRenewedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
                CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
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
                PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentID = "payment_id",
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
    public void SubscriptionUnpausedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionUnpausedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
                CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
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
                PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentID = "payment_id",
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
    public void SubscriptionUpcomingResumeSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionUpcomingResumeWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
                CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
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
                PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentID = "payment_id",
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
    public void SubscriptionUpdatePaymentMethodSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionUpdatePaymentMethodWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
                CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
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
                PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentID = "payment_id",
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
    public void SubscriptionUpdatedSerializationRoundtripWorks()
    {
        UnwrapWebhookEvent value = new SubscriptionUpdatedWebhookEvent()
        {
            BusinessID = "business_id",
            Data = new()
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
                CollectionMethod = Invoices::InvoiceCollectionMethod.AutoCharge,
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
                PastDueEndsAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                PaymentID = "payment_id",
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
}
