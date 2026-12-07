using Auth0.MyOrganizationApi;

namespace Auth0.MyOrganizationApi.Organization.IdentityProviders;

public partial interface ITestsClient
{
    /// <summary>
    /// Start a test of an Identity Provider specified by ID for this Organization. The test is created with status `in_progress`. Open the returned `test_url` to sign in with the Identity Provider; once sign-in completes, the status changes to `success` or `error`. If sign-in is not completed, the test remains `in_progress` until it expires. Retrieve the result by polling `GET /identity-providers/{idp_id}/tests/{test_id}`. Tests expire at `expires_at` and are then no longer available. Each call starts a new test; to retry a test (for example, if the URL expired or the tab was blocked), call this endpoint again. Only one test is kept per Identity Provider in the Organization: starting a test replaces the previous one, whose `id` and `test_url` stop working.
    /// </summary>
    WithRawResponseTask<CreateIdpTestResponseContent> CreateAsync(
        string idpId,
        Dictionary<string, object?> request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Retrieve an Identity Provider test specified by ID, as returned by `POST /identity-providers/{idp_id}/tests`. Clients should poll at an interval of approximately 5000 ms until a terminal status (`success` or `error`) is returned. Tests expire at `expires_at`; once a test expires, or is replaced because a newer test was started for the same Identity Provider, this endpoint returns `404`.
    /// </summary>
    WithRawResponseTask<GetIdpTestResponseContent> GetAsync(
        string idpId,
        string testId,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
