using System.Security.Cryptography;
using System.Text;

namespace EventReceiver;

// Proves that an event really comes from somebody who knows our secret.
public static class Signature
{
    public static bool IsValid(HttpRequest request, string body, string? secret)
    {
        if (string.IsNullOrEmpty(secret))
        {
            return true; // No secret was set: accept everything. Only for practice.
        }

        var key = Encoding.UTF8.GetBytes(secret);

        // GitHub signs the text of the event with the secret.
        var hash = HMACSHA256.HashData(key, Encoding.UTF8.GetBytes(body));
        var expected = "sha256=" + Convert.ToHexStringLower(hash);

        // Azure DevOps sends the secret itself, in a header that we choose.
        return Same(request.Headers["X-Hub-Signature-256"], expected)
            || Same(request.Headers["X-Larkfield-Secret"], secret);
    }

    private static bool Same(string? received, string expected) =>
        CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(received ?? ""),
            Encoding.UTF8.GetBytes(expected));
}
