using Auth0.MyOrganizationApi.Test.Unit.MockServer;
using Auth0.MyOrganizationApi.Test.Utils;
using NUnit.Framework;

namespace Auth0.MyOrganizationApi.Test.Unit.MockServer.Organization.Configuration.IdentityProviders;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class GetTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string mockResponse = """
            {
              "organization": {
                "can_set_show_as_button": true,
                "can_set_assign_membership_on_login": false
              },
              "strategies": {
                "adfs": {
                  "enabled_features": [
                    "provisioning"
                  ],
                  "provisioning_methods": [
                    "scim"
                  ],
                  "user_attributes": {
                    "email": {
                      "label": "Email",
                      "description": "Email of the user",
                      "is_required": true,
                      "sso_field": [
                        "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress"
                      ]
                    },
                    "given_name": {
                      "label": "Given name",
                      "description": "First name of the user",
                      "is_required": false,
                      "sso_field": [
                        "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/givenname",
                        "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name"
                      ]
                    }
                  }
                },
                "googleapps": {
                  "enabled_features": [
                    "provisioning"
                  ],
                  "provisioning_methods": [
                    "scim"
                  ],
                  "user_attributes": {
                    "key": {
                      "is_required": true
                    }
                  }
                },
                "oidc": {
                  "enabled_features": [
                    "provisioning"
                  ],
                  "provisioning_methods": [
                    "scim"
                  ],
                  "user_attributes": {
                    "email": {
                      "label": "Email",
                      "description": "Email of the user",
                      "is_required": true,
                      "sso_field": [
                        "email"
                      ],
                      "provisioning_field": "emails[primary eq true].value"
                    },
                    "given_name": {
                      "label": "Given name",
                      "description": "First name of the user",
                      "is_required": false,
                      "sso_field": [
                        "given_name"
                      ],
                      "provisioning_field": "name.givenName"
                    },
                    "user_id": {
                      "label": "User ID",
                      "description": "User ID",
                      "is_required": true,
                      "provisioning_field": "externalId"
                    }
                  },
                  "cross_app_access_resource_app": {
                    "status": {
                      "default_value": "enabled"
                    }
                  }
                },
                "okta": {
                  "enabled_features": [
                    "provisioning",
                    "universal_logout"
                  ],
                  "provisioning_methods": [
                    "scim"
                  ],
                  "user_attributes": {
                    "email": {
                      "label": "Email",
                      "description": "Email of the user",
                      "is_required": true,
                      "sso_field": [
                        "email"
                      ],
                      "provisioning_field": "emails.^[primary==true].value"
                    },
                    "user_id": {
                      "label": "User ID",
                      "description": "User ID",
                      "is_required": true,
                      "provisioning_field": "externalId"
                    }
                  },
                  "cross_app_access_resource_app": {
                    "status": {
                      "default_value": "enabled"
                    }
                  }
                },
                "pingfederate": {
                  "enabled_features": [
                    "provisioning"
                  ],
                  "provisioning_methods": [
                    "scim"
                  ],
                  "user_attributes": {
                    "email": {
                      "label": "Email",
                      "description": "Email of the user",
                      "is_required": true,
                      "sso_field": [
                        "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress"
                      ]
                    }
                  }
                },
                "samlp": {
                  "enabled_features": [
                    "provisioning",
                    "universal_logout"
                  ],
                  "provisioning_methods": [
                    "scim"
                  ],
                  "user_attributes": {
                    "email": {
                      "label": "Email",
                      "description": "Email of the user",
                      "is_required": true,
                      "sso_field": [
                        "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress"
                      ],
                      "provisioning_field": "emails[primary eq true].value"
                    },
                    "user_id": {
                      "label": "User ID",
                      "description": "User ID",
                      "is_required": true,
                      "provisioning_field": "externalId"
                    }
                  },
                  "cross_app_access_resource_app": {
                    "status": {
                      "default_value": "enabled"
                    }
                  }
                },
                "waad": {
                  "enabled_features": [
                    "provisioning"
                  ],
                  "provisioning_methods": [
                    "scim"
                  ],
                  "user_attributes": {
                    "email": {
                      "label": "Email",
                      "description": "Email of the user",
                      "is_required": true,
                      "sso_field": [
                        "email"
                      ],
                      "provisioning_field": "emails[primary eq true].value"
                    },
                    "given_name": {
                      "label": "Given name",
                      "description": "First name of the user",
                      "is_required": false,
                      "sso_field": [
                        "givenName"
                      ],
                      "provisioning_field": "name.givenName"
                    },
                    "user_id": {
                      "label": "User ID",
                      "description": "User ID",
                      "is_required": true,
                      "provisioning_field": "externalId"
                    }
                  }
                }
              },
              "domain_aliases_config": {
                "domain_verification": "optional"
              }
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/config/identity-providers")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.Organization.Configuration.IdentityProviders.GetAsync();
        JsonAssert.AreEqual(response, mockResponse);
    }
}
