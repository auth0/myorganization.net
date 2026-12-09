using Auth0.MyOrganizationApi;

namespace Auth0.MyOrganizationApi.Organization.Configuration;

public partial interface IIdentityProviderInstructionsClient
{
    /// <summary>
    /// Retrieve the step-by-step instructions a client should render to guide an administrator through creating an identity provider of the given strategy. The response describes an ordered list of pages, each containing an ordered list of content items. Content items are either Markdown prose or a reference to an interactive component the client is responsible for rendering. Instructions do not depend on any existing identity provider, so you should cache this information; it does not change frequently.
    /// </summary>
    WithRawResponseTask<GetIdentityProviderInstructionsResponseContent> GetAsync(
        IdpStrategyEnum strategy,
        GetIdentityProviderInstructionsRequestParameters request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
