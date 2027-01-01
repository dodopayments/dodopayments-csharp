using System.Threading.Tasks;
using DodoPayments.Client.Models.Invoices;
using DodoPayments.Client.Models.Misc;
using Payments = DodoPayments.Client.Models.Payments;
using Subscriptions = DodoPayments.Client.Models.Subscriptions;

namespace DodoPayments.Client.Tests.Services;

public class SubscriptionServiceTest : TestBase
{
    [Fact]
    public async Task Create_Works()
    {
        var subscription = await this.client.Subscriptions.Create(
            new()
            {
                Billing = new()
                {
                    Country = CountryCode.Af,
                    City = "city",
                    State = "state",
                    Street = "street",
                    Zipcode = "zipcode",
                },
                Customer = new Payments::AttachExistingCustomer("customer_id"),
                ProductID = "product_id",
                Quantity = 0,
            },
            TestContext.Current.CancellationToken
        );
        subscription.Validate();
    }

    [Fact]
    public async Task Retrieve_Works()
    {
        var subscription = await this.client.Subscriptions.Retrieve(
            "sub_Iuaq622bbmmfOGrVTqdXv",
            new(),
            TestContext.Current.CancellationToken
        );
        subscription.Validate();
    }

    [Fact]
    public async Task Update_Works()
    {
        var subscription = await this.client.Subscriptions.Update(
            "sub_Iuaq622bbmmfOGrVTqdXv",
            new(),
            TestContext.Current.CancellationToken
        );
        subscription.Validate();
    }

    [Fact]
    public async Task List_Works()
    {
        var page = await this.client.Subscriptions.List(
            new(),
            TestContext.Current.CancellationToken
        );
        page.Validate();
    }

    [Fact]
    public async Task CancelChangePlan_Works()
    {
        await this.client.Subscriptions.CancelChangePlan(
            "sub_Iuaq622bbmmfOGrVTqdXv",
            new(),
            TestContext.Current.CancellationToken
        );
    }

    [Fact]
    public async Task ChangePlan_Works()
    {
        var response = await this.client.Subscriptions.ChangePlan(
            "sub_Iuaq622bbmmfOGrVTqdXv",
            new()
            {
                ProductID = "product_id",
                ProrationBillingMode = Subscriptions::ProrationBillingMode.ProratedImmediately,
                Quantity = 0,
            },
            TestContext.Current.CancellationToken
        );
        response.Validate();
    }

    [Fact]
    public async Task Charge_Works()
    {
        var response = await this.client.Subscriptions.Charge(
            "sub_Iuaq622bbmmfOGrVTqdXv",
            new() { ProductPrice = 0 },
            TestContext.Current.CancellationToken
        );
        response.Validate();
    }

    [Fact]
    public async Task PreviewChangePlan_Works()
    {
        var response = await this.client.Subscriptions.PreviewChangePlan(
            "sub_Iuaq622bbmmfOGrVTqdXv",
            new()
            {
                ProductID = "product_id",
                ProrationBillingMode =
                    Subscriptions::SubscriptionPreviewChangePlanParamsProrationBillingMode.ProratedImmediately,
                Quantity = 0,
            },
            TestContext.Current.CancellationToken
        );
        response.Validate();
    }

    [Fact]
    public async Task RetrieveCreditUsage_Works()
    {
        var response = await this.client.Subscriptions.RetrieveCreditUsage(
            "sub_Iuaq622bbmmfOGrVTqdXv",
            new(),
            TestContext.Current.CancellationToken
        );
        response.Validate();
    }

    [Fact]
    public async Task RetrieveUpcomingInvoice_Works()
    {
        var invoice = await this.client.Subscriptions.RetrieveUpcomingInvoice(
            "subscription_id",
            new(),
            TestContext.Current.CancellationToken
        );
        invoice.Validate();
    }

    [Fact]
    public async Task RetrieveUsageHistory_Works()
    {
        var page = await this.client.Subscriptions.RetrieveUsageHistory(
            "sub_Iuaq622bbmmfOGrVTqdXv",
            new(),
            TestContext.Current.CancellationToken
        );
        page.Validate();
    }

    [Fact]
    public async Task StartTrial_Works()
    {
        var response = await this.client.Subscriptions.StartTrial(
            new()
            {
                CollectionMethod = InvoiceCollectionMethod.AutoCharge,
                Currency = Currency.Aed,
                CustomerID = "customer_id",
                ProductID = "product_id",
            },
            TestContext.Current.CancellationToken
        );
        response.Validate();
    }

    [Fact]
    public async Task UpdatePaymentMethod_Works()
    {
        var response = await this.client.Subscriptions.UpdatePaymentMethod(
            "sub_Iuaq622bbmmfOGrVTqdXv",
            new()
            {
                PaymentMethod = new Subscriptions::New()
                {
                    AllowedPaymentMethodTypes = [Payments::PaymentMethodTypes.Ach],
                    ReturnUrl = "return_url",
                },
            },
            TestContext.Current.CancellationToken
        );
        response.Validate();
    }

    [Fact]
    public async Task CancelChangePlan_DisposesTheResponse()
    {
        await TransportTest.DisposesTheResponse(this.client, client =>
            client.Subscriptions.CancelChangePlan(
                "sub_Iuaq622bbmmfOGrVTqdXv",
                new(),
                TestContext.Current.CancellationToken
            )
        );
    }
}
