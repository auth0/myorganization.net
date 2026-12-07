using global::System.Text;
using global::System.Text.Json;

namespace Auth0.MyOrganizationApi;

public partial class ClientOptions
{
    /// <summary>
    /// Seeds the <c>Auth0-Client</c> telemetry header so that it rides on every request made
    /// with these options.
    /// </summary>
    /// <remarks>
    /// Every request path in this SDK resolves its headers from <see cref="Headers"/> on a
    /// <see cref="ClientOptions"/> instance, so setting it here covers the low-level
    /// <see cref="MyOrganizationApiClient"/>, the <see cref="MyOrganizationClient"/> wrapper,
    /// retries, and pagination alike.
    /// <para>
    /// The header carries no secrets or PII - only the SDK name, version, and .NET runtime
    /// target. Callers who need to override it can pass their own value via
    /// <see cref="AdditionalHeaders"/> or <see cref="RequestOptions.AdditionalHeaders"/>,
    /// both of which are applied after <see cref="Headers"/>.
    /// </para>
    /// <para>
    /// Called from the parameterless constructor in the generated <c>ClientOptions.cs</c>.
    /// The generator emits its own parameterless constructor, so declaring a second one
    /// here fails the build with CS0111.
    /// </para>
    /// </remarks>
    private void SeedTelemetryHeader()
    {
        Headers["Auth0-Client"] = CreateAgentString();
    }

    private static string CreateAgentString()
    {
#if NET462
        var target = "NET462";
#elif NETSTANDARD2_0
        var target = "NETSTANDARD2.0";
#elif NET6_0
        var target = "NET6.0";
#elif NET7_0
        var target = "NET7.0";
#elif NET8_0
        var target = "NET8.0";
#elif NET9_0
        var target = "NET9.0";
#elif NET10_0
        var target = "NET10.0";
#else
        var target = "UNKNOWN";
#endif

        var agentJson = JsonSerializer.Serialize(
            new
            {
                name = "MyOrganization.NET",
                version = Version.Current,
                env = new { target },
            }
        );
        return Base64UrlEncode(Encoding.UTF8.GetBytes(agentJson));
    }

    private static string Base64UrlEncode(byte[] input)
    {
        var output = Convert.ToBase64String(input);
        output = output.Replace('+', '-'); // 62nd char of encoding
        output = output.Replace('/', '_'); // 63rd char of encoding
        output = output.TrimEnd('='); // Remove padding
        return output;
    }
}
