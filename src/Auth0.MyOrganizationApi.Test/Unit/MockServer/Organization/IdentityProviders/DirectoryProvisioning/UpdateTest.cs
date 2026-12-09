using Auth0.MyOrganizationApi.Organization.IdentityProviders;
using Auth0.MyOrganizationApi.Test.Unit.MockServer;
using Auth0.MyOrganizationApi.Test.Utils;
using NUnit.Framework;

namespace Auth0.MyOrganizationApi.Test.Unit.MockServer.Organization.IdentityProviders.DirectoryProvisioning;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class UpdateTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string requestJson = """
            {
              "synchronize_automatically": true
            }
            """;

        const string mockResponse = """
            {
              "connection_id": "con_a1B2c3D4e5F6g7H8",
              "connection_name": "google-workspace-acme",
              "strategy": "google-apps",
              "synchronize_automatically": true,
              "status": "complete",
              "created_at": "2026-08-01T10:15:30.000Z",
              "updated_at": "2026-09-08T09:10:00.000Z",
              "last_synchronization_at": "2026-09-07T02:00:00.000Z",
              "last_synchronization_status": "completed",
              "last_synchronization_error": "last_synchronization_error"
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/identity-providers/idp_id/directory-provisioning")
                    .WithHeader("Content-Type", "application/json")
                    .UsingPatch()
                    .WithBodyAsJson(requestJson)
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response =
            await Client.Organization.IdentityProviders.DirectoryProvisioning.UpdateAsync(
                "idp_id",
                new UpdateDirectoryProvisioningRequestContent { SynchronizeAutomatically = true }
            );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
