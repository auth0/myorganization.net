using Auth0.MyOrganizationApi;
using Auth0.MyOrganizationApi.Organization.Configuration;

namespace Auth0.MyOrganizationApi.Organization;

public partial interface IConfigurationClient
{
    public Auth0.MyOrganizationApi.Organization.Configuration.IIdentityProvidersClient IdentityProviders { get; }
    public IIdentityProviderInstructionsClient IdentityProviderInstructions { get; }
    public IIdentityProviderProvisioningInstructionsClient IdentityProviderProvisioningInstructions { get; }

    /// <summary>
    /// Retrieve the My Organization API configuration. Returns the `allowed_strategies`, `connection_deletion_behavior`, `organization_deletion_behavior`, and (when enabled) `third_party_client_access` settings. Identifier attributes such as `user_attribute_profile_id` and `connection_profile_id` are not included. Cache this information, as it does not change frequently.
    /// </summary>
    WithRawResponseTask<GetConfigurationResponseContent> GetAsync(
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
