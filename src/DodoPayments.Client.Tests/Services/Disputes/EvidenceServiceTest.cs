using System.Threading.Tasks;

namespace DodoPayments.Client.Tests.Services.Disputes;

public class EvidenceServiceTest : TestBase
{
    [Fact]
    public async Task Retrieve_Works()
    {
        var disputeEvidence = await this.client.Disputes.Evidences.Retrieve(
            "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            new() { DisputeID = "dispute_id" },
            TestContext.Current.CancellationToken
        );
        disputeEvidence.Validate();
    }

    [Fact]
    public async Task List_Works()
    {
        var page = await this.client.Disputes.Evidences.List(
            "dispute_id",
            new(),
            TestContext.Current.CancellationToken
        );
        page.Validate();
    }
}
