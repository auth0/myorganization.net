namespace Auth0.MyOrganizationApi;

public partial interface IMyOrganizationApiClient
{
    public IOrganizationClient Organization { get; }
    public IOrganizationDetailsClient OrganizationDetails { get; }
}
