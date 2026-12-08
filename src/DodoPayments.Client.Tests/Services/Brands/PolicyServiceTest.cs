using System.Threading.Tasks;

namespace DodoPayments.Client.Tests.Services.Brands;

public class PolicyServiceTest : TestBase
{
    [Fact]
    public async Task Retrieve_Works()
    {
        var brandPolicies = await this.client.Brands.Policies.Retrieve(
            "brnd_8dFiAW42v28JzhlVSocjq",
            new(),
            TestContext.Current.CancellationToken
        );
        brandPolicies.Validate();
    }

    [Fact]
    public async Task Update_Works()
    {
        var brandPolicies = await this.client.Brands.Policies.Update(
            "brnd_8dFiAW42v28JzhlVSocjq",
            new() { TermsOfService = "terms_of_service" },
            TestContext.Current.CancellationToken
        );
        brandPolicies.Validate();
    }
}
