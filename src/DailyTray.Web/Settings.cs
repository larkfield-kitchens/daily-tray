using System.Security.Cryptography;
using System.Text;

namespace DailyTray.Web;

// Values that can differ from place to place: test, staging, production.
public class SiteSettings
{
    public string Name { get; set; } = "my computer";
    public string Notice { get; set; } = "";
}

// The key that opens the order system of our supplier. It is a secret.
public class SupplierSettings
{
    public string ApiKey { get; set; } = "";

    // Shows which key is in use without showing the key: the start of its hash.
    public string Fingerprint => ApiKey == ""
        ? "no key"
        : Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(ApiKey)))[..6];
}
