using Auth0.MyOrganizationApi;

namespace Auth0.MyOrganizationApi.Organization.IdentityProviders;

public partial interface IDirectoryProvisioningClient
{
    /// <summary>
    /// Retrieve the Directory Provisioning Configuration for an Identity Provider specified by ID for this Organization.
    /// </summary>
    WithRawResponseTask<DirectoryProvisioningConfig> GetAsync(
        string idpId,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Start the Google Workspace directory provisioning consent flow for an Identity Provider specified by ID for this Organization. Returns a `provisioning_ticket_url` — an Auth0-hosted ticket URL that the Organization administrator opens in a new tab, which redirects to the Google admin-consent screen to grant access. The directory synchronization configuration is not created at this point — it is created only once consent completes, which is detected by polling `POST /identity-providers/{idp_id}/directory-provisioning/verify`. Calling this endpoint again while a flow is in progress returns the existing ticket URL rather than starting a new one.
    /// </summary>
    WithRawResponseTask<CreateDirectoryProvisioningResponseContent> CreateAsync(
        string idpId,
        Dictionary<string, object?> request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Delete the Directory Provisioning Configuration for an Identity Provider specified by ID for this Organization. Succeeds with 204 even if no Directory Provisioning Configuration exists.
    /// </summary>
    WithRawResponseTask DeleteAsync(
        string idpId,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Update the Directory Provisioning Configuration for an Identity Provider specified by ID for this Organization.
    /// </summary>
    WithRawResponseTask<DirectoryProvisioningConfig> UpdateAsync(
        string idpId,
        UpdateDirectoryProvisioningRequestContent request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Poll the status of the Google Workspace directory provisioning consent flow for an Identity Provider specified by ID for this Organization, at a minimum interval of 5000 ms. Returns `waiting` until the administrator completes consent, then `complete` once the directory synchronization configuration exists (with automatic synchronization initially disabled).
    /// </summary>
    WithRawResponseTask<VerifyDirectoryProvisioningResponseContent> VerifyAsync(
        string idpId,
        Dictionary<string, object?> request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
