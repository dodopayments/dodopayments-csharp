using System.Threading.Tasks;

namespace DodoPayments.Client.Tests.Services.ProductCollections;

public class GroupServiceTest : TestBase
{
    [Fact]
    public async Task Create_Works()
    {
        var productCollectionGroupResponse = await this.client.ProductCollections.Groups.Create(
            "pdc_8BWv0hojwUH7iCDabr0NI",
            new() { Products = [new() { ProductID = "product_id", Status = true }] },
            TestContext.Current.CancellationToken
        );
        productCollectionGroupResponse.Validate();
    }

    [Fact]
    public async Task Update_Works()
    {
        await this.client.ProductCollections.Groups.Update(
            "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            new() { ID = "pdc_8BWv0hojwUH7iCDabr0NI" },
            TestContext.Current.CancellationToken
        );
    }

    [Fact]
    public async Task Delete_Works()
    {
        await this.client.ProductCollections.Groups.Delete(
            "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            new() { ID = "pdc_8BWv0hojwUH7iCDabr0NI" },
            TestContext.Current.CancellationToken
        );
    }

    [Fact]
    public async Task Update_DisposesTheResponse()
    {
        await TransportTest.DisposesTheResponse(this.client, client =>
            client.ProductCollections.Groups.Update(
                "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                new() { ID = "pdc_8BWv0hojwUH7iCDabr0NI" },
                TestContext.Current.CancellationToken
            )
        );
    }
}
