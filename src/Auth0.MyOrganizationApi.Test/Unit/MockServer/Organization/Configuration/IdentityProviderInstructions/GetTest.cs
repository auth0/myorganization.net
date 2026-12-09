using Auth0.MyOrganizationApi;
using Auth0.MyOrganizationApi.Organization.Configuration;
using Auth0.MyOrganizationApi.Test.Unit.MockServer;
using Auth0.MyOrganizationApi.Test.Utils;
using NUnit.Framework;

namespace Auth0.MyOrganizationApi.Test.Unit.MockServer.Organization.Configuration.IdentityProviderInstructions;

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
                  "key": "waad-create-application",
                  "title": "Create Application",
                  "entry_condition": "if_mapping_present",
                  "exit_condition": "connection_exists",
                  "contents": [
                    {
                      "key": "waad-create-application-1",
                      "type": "markdown_component",
                      "markdown_component": {
                        "text": "To connect your Entra ID tenant as an identity provider, you must create an OIDC application.\n\nNavigate to **App Registration**. Then, select **New Registration**.\n\n![New Registration Image](/img/identity-provider-creation/waad/create-application/1.svg)\n\nEnter a **name for the application**. Under **Redirect URIs**, select **Web** and add the **Callback URL** in the URI field."
                      }
                    },
                    {
                      "key": "waad-create-application-2",
                      "type": "callback_url_component"
                    },
                    {
                      "key": "waad-create-application-3",
                      "type": "markdown_component",
                      "markdown_component": {
                        "text": "Select **Register**. Copy your **Application (client) ID**. Under **Manage**, select **Certificates & secrets**, then **New client secret**, and copy the client secret **Value**. You will use both in the next step to configure your connection."
                      }
                    }
                  ]
                },
                {
                  "key": "waad-configure-connection",
                  "title": "Configure Connection",
                  "entry_condition": "if_mapping_present",
                  "exit_condition": "connection_exists",
                  "contents": [
                    {
                      "key": "waad-configure-connection-1",
                      "type": "markdown_component",
                      "markdown_component": {
                        "text": "Establish a connection between your identity provider and {{companyName}}"
                      }
                    },
                    {
                      "key": "waad-configure-connection-2",
                      "type": "waad_configure_connection_component"
                    }
                  ]
                },
                {
                  "key": "waad-claims-mapping",
                  "title": "Claims Mapping",
                  "entry_condition": "if_mapping_present",
                  "exit_condition": "connection_exists",
                  "contents": [
                    {
                      "key": "waad-claims-mapping-1",
                      "type": "markdown_component",
                      "markdown_component": {
                        "text": "Claims mapping ensures that the correct user attributes are applied from the identity provider to the service provider.\n\nConfigure your Entra ID application to output the attributes listed below."
                      }
                    },
                    {
                      "key": "waad-claims-mapping-2",
                      "type": "attribute_mapping_list_component"
                    }
                  ]
                },
                {
                  "key": "waad-assign-access",
                  "title": "Assign Access",
                  "entry_condition": "if_mapping_present",
                  "exit_condition": "connection_exists",
                  "contents": [
                    {
                      "key": "waad-assign-access-1",
                      "type": "markdown_component",
                      "markdown_component": {
                        "text": "Grant users or groups access to {{companyName}}."
                      }
                    },
                    {
                      "key": "waad-assign-access-2",
                      "type": "tabs_component",
                      "tabs_component": {
                        "tabs": [
                          {
                            "title": "Specific Users or Groups",
                            "contents": [
                              {
                                "key": "waad-assign-access-specific-1",
                                "type": "markdown_component",
                                "markdown_component": {
                                  "text": "Make sure the **Assignment required?** toggle is set to **Yes** on the application's **Properties** page to enforce the assignments.\n\nNavigate to **Enterprise applications** and select the application you created. Under **Manage**, select **Users and groups**, then **Add user/group**.\n\n![Add Users/Groups Image](/img/identity-provider-creation/waad/assign-access/specific-users-or-groups/1.svg)"
                                }
                              }
                            ]
                          },
                          {
                            "title": "All Users",
                            "contents": [
                              {
                                "key": "waad-assign-access-all-1",
                                "type": "markdown_component",
                                "markdown_component": {
                                  "text": "By default, new applications are configured to allow all users to sign in without individual assignment. To enable this for an **existing application**, navigate to **Enterprise applications**, select your application, and under **Manage** select **Properties**.\n\nFor **Assignment required?**, set the toggle to **No**, then **Save**.\n\n![Assignment Required Image](/img/identity-provider-creation/waad/assign-access/all-users/1.svg)"
                                }
                              }
                            ]
                          }
                        ],
                        "default_tab": 0
                      }
                    }
                  ]
                },
                {
                  "key": "waad-test-connection",
                  "title": "Test SSO",
                  "entry_condition": "if_mapping_present",
                  "exit_condition": "connection_testing_suggested",
                  "contents": [
                    {
                      "key": "waad-test-connection-1",
                      "type": "test_connection_component"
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
                    .WithPath("/config/identity-provider-instructions/adfs")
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
            await Client.Organization.Configuration.IdentityProviderInstructions.GetAsync(
                IdpStrategyEnum.Adfs,
                new GetIdentityProviderInstructionsRequestParameters
                {
                    Locale = IdpInstructionsLocaleEnum.En,
                }
            );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
