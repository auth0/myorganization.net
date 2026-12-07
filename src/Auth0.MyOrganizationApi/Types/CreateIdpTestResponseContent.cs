using Auth0.MyOrganizationApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.MyOrganizationApi;

/// <summary>
/// The newly created Identity Provider test. Its status is always `in_progress` at creation.
/// </summary>
[Serializable]
public record CreateIdpTestResponseContent : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("status")]
    public required CreateIdpTestResponseContentStatus Status { get; set; }

    /// <summary>
    /// Short-lived Auth0-hosted URL to open in a new tab; it redirects the administrator to the Identity Provider to sign in and complete the test. Returned only when the test is created. Open it immediately; to get a new URL, start a new test.
    /// </summary>
    [JsonPropertyName("test_url")]
    public required string TestUrl { get; set; }

    [JsonAccess(JsonAccessType.ReadOnly)]
    [JsonPropertyName("id")]
    public string Id { get; set; }

    /// <summary>
    /// The ISO 8601 formatted timestamp representing the creation time of the test.
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTime CreatedAt { get; set; }

    /// <summary>
    /// The ISO 8601 formatted timestamp representing the expiration time of the test. After this time the test is no longer available.
    /// </summary>
    [JsonPropertyName("expires_at")]
    public required DateTime ExpiresAt { get; set; }

    [JsonIgnore]
    public ReadOnlyAdditionalProperties AdditionalProperties { get; private set; } = new();

    void IJsonOnDeserialized.OnDeserialized() =>
        AdditionalProperties.CopyFromExtensionData(_extensionData);

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
