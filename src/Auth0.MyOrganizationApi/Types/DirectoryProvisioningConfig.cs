using Auth0.MyOrganizationApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.MyOrganizationApi;

[Serializable]
public record DirectoryProvisioningConfig : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Identifier of the connection backing this Identity Provider.
    /// </summary>
    [JsonPropertyName("connection_id")]
    public required string ConnectionId { get; set; }

    /// <summary>
    /// Name of the connection backing this Identity Provider.
    /// </summary>
    [JsonPropertyName("connection_name")]
    public required string ConnectionName { get; set; }

    [JsonPropertyName("strategy")]
    public required IdpStrategyEnum Strategy { get; set; }

    /// <summary>
    /// Whether periodic automatic synchronization is enabled.
    /// </summary>
    [JsonPropertyName("synchronize_automatically")]
    public required bool SynchronizeAutomatically { get; set; }

    [JsonPropertyName("status")]
    public required DirectoryProvisioningStatusEnum Status { get; set; }

    /// <summary>
    /// When the configuration was created.
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTime CreatedAt { get; set; }

    /// <summary>
    /// When the configuration was last updated.
    /// </summary>
    [JsonPropertyName("updated_at")]
    public required DateTime UpdatedAt { get; set; }

    /// <summary>
    /// When the last synchronization ran.
    /// </summary>
    [Optional]
    [JsonPropertyName("last_synchronization_at")]
    public DateTime? LastSynchronizationAt { get; set; }

    /// <summary>
    /// The status of the most recent synchronization, passed through from the provisioning service. Currently reported as `completed` (last sync finished successfully) or `failed` (see `last_synchronization_error`). Omitted when the directory has never been synchronized.
    /// </summary>
    [Optional]
    [JsonPropertyName("last_synchronization_status")]
    public string? LastSynchronizationStatus { get; set; }

    /// <summary>
    /// Error from the last synchronization, if any.
    /// </summary>
    [Optional]
    [JsonPropertyName("last_synchronization_error")]
    public string? LastSynchronizationError { get; set; }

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
