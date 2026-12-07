using Auth0.MyOrganizationApi.Test.Unit.MockServer;
using Auth0.MyOrganizationApi.Test.Utils;
using NUnit.Framework;

namespace Auth0.MyOrganizationApi.Test.Unit.MockServer.Organization.IdentityProviders.Provisioning.ScimTokens;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class GetTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string mockResponse = """
            {
              "token_id": "tok_tuz8H9hWQ8LaCkdh",
              "scopes": [
                "scopes"
              ],
              "created_at": "2025-04-11T20:11:45.000Z",
              "valid_until": "2025-04-11T20:26:45.000Z"
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath(
                        "/identity-providers/idp_id/provisioning/scim-tokens/idp_scim_token_id"
                    )
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Organization.IdentityProviders.Provisioning.ScimTokens.GetAsync(
            "idp_id",
            "idp_scim_token_id"
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
