using Auth0.MyOrganizationApi;

namespace Auth0.MyOrganizationApi.Organization.Configuration;

public partial interface IIdentityProviderProvisioningInstructionsClient
{
    /// <summary>
    /// Retrieve the step-by-step instructions a client should render to guide an administrator through setting up user provisioning for an identity provider of the given strategy. The response describes an ordered list of pages, each containing an ordered list of content items. Content items are either Markdown prose or a reference to an interactive component the client is responsible for rendering; components such as the SCIM endpoint URL and the bearer token are named rather than inlined, because the instructions themselves carry no organization-specific data. Instructions do not depend on any existing identity provider, so you should cache this information; it does not change frequently.
    /// </summary>
    WithRawResponseTask<GetIdentityProviderProvisioningInstructionsResponseContent> GetAsync(
        IdpStrategyEnum strategy,
        GetIdentityProviderProvisioningInstructionsRequestParameters request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
