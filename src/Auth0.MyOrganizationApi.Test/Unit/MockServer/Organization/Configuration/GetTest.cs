using Auth0.MyOrganizationApi.Test.Unit.MockServer;
using Auth0.MyOrganizationApi.Test.Utils;
using NUnit.Framework;

namespace Auth0.MyOrganizationApi.Test.Unit.MockServer.Organization.Configuration;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class GetTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string mockResponse = """
            {
              "allowed_strategies": [
                "adfs",
                "pingfederate"
              ],
              "connection_deletion_behavior": "allow",
              "organization_deletion_behavior": "allow_if_empty",
              "third_party_client_access": {
                "default_value": "allow",
                "allowed_values": [
                  "allow"
                ]
              },
              "use_for_organization_discovery": {
                "default_value": true,
                "allowed_values": [
                  true
                ]
              }
            }
            """;

        Server
            .Given(WireMock.RequestBuilders.Request.Create().WithPath("/config").UsingGet())
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Organization.Configuration.GetAsync();
        JsonAssert.AreEqual(response, mockResponse);
    }
}
