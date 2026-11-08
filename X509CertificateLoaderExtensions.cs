using System.Security.Cryptography.X509Certificates;

namespace lmi.external.ui.Extensions;

public class X509CertificateLoaderExtensions
{
    /// <summary>
    /// Wrapper for X509CertificateLoader.LoadPkcs12FromFile that tries to use the flags
    /// `X509KeyStorageFlags.MachineKeySet | X509KeyStorageFlags.EphemeralKeySet` if possible,
    /// but falls back to `X509KeyStorageFlags.MachineKeySet` if `X509KeyStorageFlags.EphemeralKeySet`
    /// is not supported on the current platform. 
    /// </summary>
    public static X509Certificate2 LoadPkcs12FromFileWithDefaultFlags(
        string path,
        string? password,
        Pkcs12LoaderLimits? loaderLimits = null)
    {
        X509Certificate2 TryLoad(bool withEphemeralKeySetFlag) =>
            X509CertificateLoader.LoadPkcs12FromFile(
                path,
                password,
                X509KeyStorageFlags.MachineKeySet | (withEphemeralKeySetFlag ? X509KeyStorageFlags.EphemeralKeySet : 0),
                loaderLimits
            );

        try
        {
            return TryLoad(true);
        }
        catch (PlatformNotSupportedException)
        {
            return TryLoad(false);
        }
    }
}