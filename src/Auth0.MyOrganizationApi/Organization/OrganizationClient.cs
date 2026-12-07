using Auth0.MyOrganizationApi.Core;
using Auth0.MyOrganizationApi.Organization;
using global::System.Text.Json;

namespace Auth0.MyOrganizationApi;

public partial class OrganizationClient : IOrganizationClient
{
    private readonly RawClient _client;

    internal OrganizationClient(RawClient client)
    {
        _client = client;
        Configuration = new ConfigurationClient(_client);
        UserStores = new UserStoresClient(_client);
        Domains = new Auth0.MyOrganizationApi.Organization.DomainsClient(_client);
        IdentityProviders = new Auth0.MyOrganizationApi.Organization.IdentityProvidersClient(
            _client
        );
        Members = new MembersClient(_client);
        Memberships = new MembershipsClient(_client);
        Invitations = new InvitationsClient(_client);
        Roles = new Auth0.MyOrganizationApi.Organization.RolesClient(_client);
    }

    public IConfigurationClient Configuration { get; }

    public IUserStoresClient UserStores { get; }

    public Auth0.MyOrganizationApi.Organization.IDomainsClient Domains { get; }

    public Auth0.MyOrganizationApi.Organization.IIdentityProvidersClient IdentityProviders { get; }

    public IMembersClient Members { get; }

    public IMembershipsClient Memberships { get; }

    public IInvitationsClient Invitations { get; }

    public Auth0.MyOrganizationApi.Organization.IRolesClient Roles { get; }

    private async Task<RawResponse> DeleteAsyncCore(
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        var _queryString = new Auth0.MyOrganizationApi.Core.QueryStringBuilder.Builder(capacity: 0)
            .MergeAdditional(options?.AdditionalQueryParameters)
            .Build();
        var _headers = await new Auth0.MyOrganizationApi.Core.HeadersBuilder.Builder()
            .Add(_client.Options.Headers)
            .Add(_client.Options.AdditionalHeaders)
            .Add(options?.AdditionalHeaders)
            .BuildAsync()
            .ConfigureAwait(false);
        var response = await _client
            .SendRequestAsync(
                new JsonRequest
                {
                    Method = HttpMethod.Delete,
                    Path = "",
                    QueryString = _queryString,
                    Headers = _headers,
                    Options = options,
                },
                cancellationToken
            )
            .ConfigureAwait(false);
        if (response.StatusCode is >= 200 and < 400)
        {
            return new Auth0.MyOrganizationApi.RawResponse()
            {
                StatusCode = response.Raw.StatusCode,
                Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
            };
        }
        {
            var responseBody = await response
                .Raw.Content.ReadAsStringAsync(cancellationToken)
                .ConfigureAwait(false);
            try
            {
                switch (response.StatusCode)
                {
                    case 401:
                        throw new UnauthorizedError(
                            JsonUtils.Deserialize<ErrorResponseContent>(responseBody),
                            rawResponse: new Auth0.MyOrganizationApi.RawResponse()
                            {
                                StatusCode = response.Raw.StatusCode,
                                Url =
                                    response.Raw.RequestMessage?.RequestUri
                                    ?? new Uri("about:blank"),
                                Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                            }
                        );
                    case 403:
                        throw new ForbiddenError(
                            JsonUtils.Deserialize<ErrorResponseContent>(responseBody),
                            rawResponse: new Auth0.MyOrganizationApi.RawResponse()
                            {
                                StatusCode = response.Raw.StatusCode,
                                Url =
                                    response.Raw.RequestMessage?.RequestUri
                                    ?? new Uri("about:blank"),
                                Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                            }
                        );
                    case 429:
                        throw new TooManyRequestsError(
                            JsonUtils.Deserialize<ErrorResponseContent>(responseBody),
                            rawResponse: new Auth0.MyOrganizationApi.RawResponse()
                            {
                                StatusCode = response.Raw.StatusCode,
                                Url =
                                    response.Raw.RequestMessage?.RequestUri
                                    ?? new Uri("about:blank"),
                                Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                            }
                        );
                }
            }
            catch (JsonException)
            {
                // unable to map error response, throwing generic error
            }
            throw new MyOrganizationApiException(
                $"Error with status code {response.StatusCode}",
                response.StatusCode,
                responseBody,
                rawResponse: new Auth0.MyOrganizationApi.RawResponse()
                {
                    StatusCode = response.Raw.StatusCode,
                    Url = response.Raw.RequestMessage?.RequestUri ?? new Uri("about:blank"),
                    Headers = ResponseHeaders.FromHttpResponseMessage(response.Raw),
                }
            );
        }
    }

    /// <summary>
    /// Permanently delete this Organization.
    /// </summary>
    /// <example><code>
    /// await client.Organization.DeleteAsync();
    /// </code></example>
    public WithRawResponseTask DeleteAsync(
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    )
    {
        return new WithRawResponseTask(DeleteAsyncCore(options, cancellationToken));
    }
}
