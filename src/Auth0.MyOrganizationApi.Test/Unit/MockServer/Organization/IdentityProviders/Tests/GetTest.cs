using Auth0.MyOrganizationApi.Test.Unit.MockServer;
using Auth0.MyOrganizationApi.Test.Utils;
using NUnit.Framework;

namespace Auth0.MyOrganizationApi.Test.Unit.MockServer.Organization.IdentityProviders.Tests;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class GetTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest_1()
    {
        const string mockResponse = """
            {
              "status": "in_progress",
              "created_at": "2025-04-11T20:11:45.000Z",
              "expires_at": "2025-04-12T01:11:45.000Z"
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/identity-providers/idp_id/tests/test_id")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Organization.IdentityProviders.Tests.GetAsync(
            "idp_id",
            "test_id"
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_2()
    {
        const string mockResponse = """
            {
              "status": "success",
              "created_at": "2025-04-11T20:11:45.000Z",
              "expires_at": "2025-04-12T01:11:45.000Z",
              "user": {
                "user_id": "oidc-test-connection|6ac2fb821517f6f72c5cccb3",
                "name": "Jane Doe",
                "email": "jane.doe@acme.com",
                "email_verified": true,
                "nickname": "jane.doe",
                "provider": "oidc",
                "connection": "oidc-test-connection"
              }
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/identity-providers/idp_id/tests/test_id")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Organization.IdentityProviders.Tests.GetAsync(
            "idp_id",
            "test_id"
        );
        JsonAssert.AreEqual(response, mockResponse);
    }

    [NUnit.Framework.Test]
    public async Task MockServerTest_3()
    {
        const string mockResponse = """
            {
              "status": "error",
              "created_at": "2025-04-11T20:11:45.000Z",
              "expires_at": "2025-04-12T01:11:45.000Z",
              "error": {
                "message": "unexpected iss value, expected https://idp.acme.com"
              }
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/identity-providers/idp_id/tests/test_id")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Organization.IdentityProviders.Tests.GetAsync(
            "idp_id",
            "test_id"
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
