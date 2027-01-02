using System.Threading.Tasks;
using DodoPayments.Client.Models.Misc;

namespace DodoPayments.Client.Tests.Services;

public class AddonServiceTest : TestBase
{
    [Fact]
    public async Task Create_Works()
    {
        var addonResponse = await this.client.Addons.Create(
            new()
            {
                Currency = Currency.Aed,
                Name = "name",
                TaxCategory = TaxCategory.DigitalProducts,
            },
            TestContext.Current.CancellationToken
        );
        addonResponse.Validate();
    }

    [Fact]
    public async Task Retrieve_Works()
    {
        var addonResponse = await this.client.Addons.Retrieve(
            "adn_NX1zdqW4Hbivsqz8vI9dc",
            new(),
            TestContext.Current.CancellationToken
        );
        addonResponse.Validate();
    }

    [Fact]
    public async Task Update_Works()
    {
        var addonResponse = await this.client.Addons.Update(
            "adn_NX1zdqW4Hbivsqz8vI9dc",
            new(),
            TestContext.Current.CancellationToken
        );
        addonResponse.Validate();
    }

    [Fact]
    public async Task List_Works()
    {
        var page = await this.client.Addons.List(new(), TestContext.Current.CancellationToken);
        page.Validate();
    }

    [Fact]
    public async Task Delete_Works()
    {
        await this.client.Addons.Delete(
            "adn_NX1zdqW4Hbivsqz8vI9dc",
            new(),
            TestContext.Current.CancellationToken
        );
    }

    [Fact]
    public async Task Unarchive_Works()
    {
        await this.client.Addons.Unarchive(
            "adn_NX1zdqW4Hbivsqz8vI9dc",
            new(),
            TestContext.Current.CancellationToken
        );
    }

    [Fact]
    public async Task UpdateImages_Works()
    {
        var response = await this.client.Addons.UpdateImages(
            "adn_NX1zdqW4Hbivsqz8vI9dc",
            new(),
            TestContext.Current.CancellationToken
        );
        response.Validate();
    }

    [Fact]
    public async Task Delete_DisposesTheResponse()
    {
        await TransportTest.DisposesTheResponse(this.client, client =>
            client.Addons.Delete(
                "adn_NX1zdqW4Hbivsqz8vI9dc",
                new(),
                TestContext.Current.CancellationToken
            )
        );
    }
}
