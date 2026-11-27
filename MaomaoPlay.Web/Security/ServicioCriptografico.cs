using System.Security.Cryptography;
using System.Text;

namespace MaomaoPlay.Web.Security;

public class ServicioCriptografico
{
    private const int WorkFactorBcrypt = 12;
    private const int Pbkdf2Iterations = 100000;
    private const int Pbkdf2HashByteSize = 64;

    /// <summary>
    /// Genera un salt criptográfico y el hash BCrypt (factor de costo 12).
    /// Prohibido almacenar contraseñas en texto plano.
    /// </summary>
    public (string Hash, string Salt) GenerarHashBcrypt(string passwordPlano)
    {
        if (string.IsNullOrWhiteSpace(passwordPlano))
            throw new ArgumentException("La contraseña no puede estar vacía.", nameof(passwordPlano));

        var salt = BCrypt.Net.BCrypt.GenerateSalt(WorkFactorBcrypt);
        var hash = BCrypt.Net.BCrypt.HashPassword(passwordPlano, salt);
        return (hash, salt);
    }

    /// <summary>
    /// Verifica una contraseña contra un hash BCrypt ($2a$/$2b$/$2y$) o PBKDF2-SHA512 (semilla SQL).
    /// </summary>
    public bool VerificarPassword(string passwordPlano, string hashAlmacenado, string? saltAlmacenado = null)
    {
        if (string.IsNullOrEmpty(passwordPlano) || string.IsNullOrEmpty(hashAlmacenado))
            return false;

        try
        {
            // 1. Verificación primaria con BCrypt.Net-Next
            if (hashAlmacenado.StartsWith("$2", StringComparison.Ordinal))
            {
                return BCrypt.Net.BCrypt.Verify(passwordPlano, hashAlmacenado);
            }

            // 2. Compatibilidad con cuentas semilla de los scripts SQL (PBKDF2-SHA512 + Salt CSPRNG Hex)
            if (!string.IsNullOrWhiteSpace(saltAlmacenado) && hashAlmacenado.Length == 128)
            {
                var saltBytes = Convert.FromHexString(saltAlmacenado.Trim());
                var expectedHashBytes = Convert.FromHexString(hashAlmacenado.Trim());
                var derivedBytes = Rfc2898DeriveBytes.Pbkdf2(
                    Encoding.UTF8.GetBytes(passwordPlano),
                    saltBytes,
                    Pbkdf2Iterations,
                    HashAlgorithmName.SHA512,
                    Pbkdf2HashByteSize);

                return CryptographicOperations.FixedTimeEquals(derivedBytes, expectedHashBytes);
            }
        }
        catch
        {
            return false;
        }

        return false;
    }
}
