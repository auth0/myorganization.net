using Auth0.MyOrganizationApi;

namespace Auth0.MyOrganizationApi.Organization.Configuration;

public partial interface IIdentityProvidersClient
{
    /// <summary>
    /// Retrieve the [Connection Profile](https://auth0.com/docs/authenticate/enterprise-connections/connection-profile) for this application. When a User Attribute Profile is configured, each strategy also includes `user_attributes`: the fields an administrator must configure in their identity provider for that strategy, available before an identity provider exists. You should cache this information as it does not change frequently.
    /// </summary>
    WithRawResponseTask<IdentityProvidersConfig> GetAsync(
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
