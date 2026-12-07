using Auth0.MyOrganizationApi;
using Auth0.MyOrganizationApi.Organization.Configuration;
using Auth0.MyOrganizationApi.Test.Unit.MockServer;
using Auth0.MyOrganizationApi.Test.Utils;
using NUnit.Framework;

namespace Auth0.MyOrganizationApi.Test.Unit.MockServer.Organization.Configuration.IdentityProviderProvisioningInstructions;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class GetTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string mockResponse = """
            {
              "base_url": "https://cdn.auth0.com/my-org/instructions",
              "tenant": "acme",
              "tenant_friendly_name": "Acme Inc.",
              "version_info": {
                "version": "1",
                "lifecycle_status": "latest"
              },
              "pages": [
                {
                  "key": "okta-create-application",
                  "title": "Create Application",
                  "entry_condition": "if_group_provisioning_enabled",
                  "exit_condition": "token_generation_suggested",
                  "contents": [
                    {
                      "key": "okta-create-application-1",
                      "type": "markdown_component",
                      "markdown_component": {
                        "text": "To provision users to {{companyName}}, you must create a SWA application.\n\nRegister a second application in the Okta portal by selecting **Applications > Applications**, and **Create App Integration**.\n\n![Create App](/img/okta/create-scim-application/2.svg)\n\nGo to the **General** tab and select **Edit** in the *App Settings* section. For **Provisioning**, select **SCIM**. Then, **Save**."
                      }
                    },
                    {
                      "key": "okta-create-application-2",
                      "type": "markdown_component",
                      "markdown_component": {
                        "text": "Ensure that the same users and groups assigned to the SSO connection are also assigned to this SWA application to prevent login failures caused by missing attribute mappings.",
                        "variant": "notice"
                      }
                    }
                  ]
                },
                {
                  "key": "okta-configure-scim",
                  "title": "Configure SCIM",
                  "entry_condition": "if_group_provisioning_enabled",
                  "exit_condition": "token_generation_suggested",
                  "contents": [
                    {
                      "key": "okta-configure-scim-1",
                      "type": "markdown_component",
                      "markdown_component": {
                        "text": "Configure SCIM to provision users to {{companyName}}.\n\nGo to the **Provisioning** tab and select **Edit** in the **SCIM Connection** section. Enter the **SCIM Endpoint URL** in the **SCIM connector base URL** field."
                      }
                    },
                    {
                      "key": "okta-configure-scim-2",
                      "type": "scim_endpoint_url_component"
                    }
                  ]
                },
                {
                  "key": "okta-mapping",
                  "title": "SCIM Mapping",
                  "entry_condition": "if_group_provisioning_enabled",
                  "exit_condition": "token_generation_suggested",
                  "contents": [
                    {
                      "key": "okta-mapping-1",
                      "type": "markdown_component",
                      "markdown_component": {
                        "text": "SCIM mapping ensures that the correct user attributes are passed from the identity provider to the service provider.\n\nOn the **Provisioning** tab, go to **To App**. In the **Attribute Mappings** section, select **Go to Profile Editor**, then **Add Attribute**."
                      }
                    },
                    {
                      "key": "okta-mapping-2",
                      "type": "okta_schema_urn_component"
                    },
                    {
                      "key": "okta-mapping-3",
                      "type": "attribute_mapping_list_component"
                    }
                  ]
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/config/identity-provider-provisioning-instructions/adfs")
                    .WithParam("locale", "en")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response =
            await Client.Organization.Configuration.IdentityProviderProvisioningInstructions.GetAsync(
                IdpStrategyEnum.Adfs,
                new GetIdentityProviderProvisioningInstructionsRequestParameters
                {
                    Locale = IdpInstructionsLocaleEnum.En,
                }
            );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
