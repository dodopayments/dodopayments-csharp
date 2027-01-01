using System.Threading.Tasks;
using DodoPayments.Client.Models.Discounts;

namespace DodoPayments.Client.Tests.Services;

public class DiscountServiceTest : TestBase
{
    [Fact]
    public async Task Create_Works()
    {
        var discount = await this.client.Discounts.Create(
            new() { Amount = 0, Type = DiscountType.Flat },
            TestContext.Current.CancellationToken
        );
        discount.Validate();
    }

    [Fact]
    public async Task Retrieve_Works()
    {
        var discount = await this.client.Discounts.Retrieve(
            "dsc_qxxEmg5PuM1uNTE0LgkP9",
            new(),
            TestContext.Current.CancellationToken
        );
        discount.Validate();
    }

    [Fact]
    public async Task Update_Works()
    {
        var discount = await this.client.Discounts.Update(
            "dsc_qxxEmg5PuM1uNTE0LgkP9",
            new(),
            TestContext.Current.CancellationToken
        );
        discount.Validate();
    }

    [Fact]
    public async Task List_Works()
    {
        var page = await this.client.Discounts.List(new(), TestContext.Current.CancellationToken);
        page.Validate();
    }

    [Fact]
    public async Task Delete_Works()
    {
        await this.client.Discounts.Delete(
            "dsc_qxxEmg5PuM1uNTE0LgkP9",
            new(),
            TestContext.Current.CancellationToken
        );
    }

    [Fact]
    public async Task RetrieveByCode_Works()
    {
        var discount = await this.client.Discounts.RetrieveByCode(
            "code",
            new(),
            TestContext.Current.CancellationToken
        );
        discount.Validate();
    }

    [Fact]
    public async Task RetrieveReservations_Works()
    {
        var response = await this.client.Discounts.RetrieveReservations(
            "dsc_qxxEmg5PuM1uNTE0LgkP9",
            new(),
            TestContext.Current.CancellationToken
        );
        response.Validate();
    }

    [Fact]
    public async Task Delete_DisposesTheResponse()
    {
        await TransportTest.DisposesTheResponse(this.client, client =>
            client.Discounts.Delete(
                "dsc_qxxEmg5PuM1uNTE0LgkP9",
                new(),
                TestContext.Current.CancellationToken
            )
        );
    }
}
