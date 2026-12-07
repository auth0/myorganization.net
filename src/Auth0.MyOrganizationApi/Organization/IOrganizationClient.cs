using Auth0.MyOrganizationApi.Organization;

namespace Auth0.MyOrganizationApi;

public partial interface IOrganizationClient
{
    public IConfigurationClient Configuration { get; }
    public IUserStoresClient UserStores { get; }
    public Auth0.MyOrganizationApi.Organization.IDomainsClient Domains { get; }
    public Auth0.MyOrganizationApi.Organization.IIdentityProvidersClient IdentityProviders { get; }
    public IMembersClient Members { get; }
    public IMembershipsClient Memberships { get; }
    public IInvitationsClient Invitations { get; }
    public Auth0.MyOrganizationApi.Organization.IRolesClient Roles { get; }

    /// <summary>
    /// Permanently delete this Organization.
    /// </summary>
    WithRawResponseTask DeleteAsync(
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
