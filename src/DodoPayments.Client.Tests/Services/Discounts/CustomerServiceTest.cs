using System.Threading.Tasks;

namespace DodoPayments.Client.Tests.Services.Discounts;

public class CustomerServiceTest : TestBase
{
    [Fact]
    public async Task List_Works()
    {
        var page = await this.client.Discounts.Customers.List(
            "discount_id",
            new(),
            TestContext.Current.CancellationToken
        );
        page.Validate();
    }

    [Fact]
    public async Task Attach_Works()
    {
        var response = await this.client.Discounts.Customers.Attach(
            "discount_id",
            new() { CustomerIds = ["string"] },
            TestContext.Current.CancellationToken
        );
        response.Validate();
    }

    [Fact]
    public async Task Detach_Works()
    {
        await this.client.Discounts.Customers.Detach(
            "customer_id",
            new() { DiscountID = "discount_id" },
            TestContext.Current.CancellationToken
        );
    }

    [Fact]
    public async Task Detach_DisposesTheResponse()
    {
        await TransportTest.DisposesTheResponse(this.client, client =>
            client.Discounts.Customers.Detach(
                "customer_id",
                new() { DiscountID = "discount_id" },
                TestContext.Current.CancellationToken
            )
        );
    }
}
