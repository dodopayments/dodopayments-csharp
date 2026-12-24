using System.Threading.Tasks;

namespace DodoPayments.Client.Tests.Services.Disputes;

public class EvidenceFileServiceTest : TestBase
{
    [Fact]
    public async Task Create_Works()
    {
        var evidenceFileUpload = await this.client.Disputes.EvidenceFiles.Create(
            "dispute_id",
            new(),
            TestContext.Current.CancellationToken
        );
        evidenceFileUpload.Validate();
    }
}
