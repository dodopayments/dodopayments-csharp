using System.Threading.Tasks;
using DodoPayments.Client.Models.Misc;
using DodoPayments.Client.Models.Payments;

namespace DodoPayments.Client.Tests.Services;

public class PaymentServiceTest : TestBase
{
    [Fact]
    public async Task Create_Works()
    {
        var payment = await this.client.Payments.Create(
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
                Customer = new AttachExistingCustomer("customer_id"),
                ProductCart =
                [
                    new()
                    {
                        ProductID = "product_id",
                        Quantity = 0,
                        Addons = [new() { AddonID = "addon_id", Quantity = 0 }],
                        Amount = 0,
                    },
                ],
            },
            TestContext.Current.CancellationToken
        );
        payment.Validate();
    }

    [Fact]
    public async Task Retrieve_Works()
    {
        var payment = await this.client.Payments.Retrieve(
            "pay_gr4RizvMOXFJ6xca3y2tU",
            new(),
            TestContext.Current.CancellationToken
        );
        payment.Validate();
    }

    [Fact]
    public async Task List_Works()
    {
        var page = await this.client.Payments.List(new(), TestContext.Current.CancellationToken);
        page.Validate();
    }

    [Fact]
    public async Task Cancel_Works()
    {
        var payment = await this.client.Payments.Cancel(
            "payment_id",
            new(),
            TestContext.Current.CancellationToken
        );
        payment.Validate();
    }

    [Fact]
    public async Task RetrieveLineItems_Works()
    {
        var response = await this.client.Payments.RetrieveLineItems(
            "pay_gr4RizvMOXFJ6xca3y2tU",
            new(),
            TestContext.Current.CancellationToken
        );
        response.Validate();
    }

    [Fact]
    public async Task RetrieveRetryState_Works()
    {
        var manualRetryState = await this.client.Payments.RetrieveRetryState(
            "payment_id",
            new(),
            TestContext.Current.CancellationToken
        );
        manualRetryState.Validate();
    }

    [Fact]
    public async Task Retry_Works()
    {
        var manualRetry = await this.client.Payments.Retry(
            "payment_id",
            new(),
            TestContext.Current.CancellationToken
        );
        manualRetry.Validate();
    }
}
