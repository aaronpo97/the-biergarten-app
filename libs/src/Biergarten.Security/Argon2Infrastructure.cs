using System;
using System.Security.Cryptography;
using System.Text;
using Konscious.Security.Cryptography;

namespace Biergarten.Security;

/// <summary>Hashes and verifies passwords with the Argon2id algorithm.</summary>
/// <remarks>
///     The stored form is a PHC string: <c>$argon2id$v=19$m=65536,t=4,p=2$salt$hash</c>.
/// </remarks>
public class Argon2Infrastructure : IPasswordInfrastructure
{
    private const int SaltSize = 16;
    private const int HashSize = 32;
    private const int ArgonIterations = 4;
    private const int ArgonMemoryKb = 65536;

    /// <summary>
    ///     A fixed value, so that hash requests cannot use all the threads of the pool.
    /// </summary>
    private const int DegreeOfParallelism = 2;

    /// <inheritdoc />
    public string Hash(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);

        using Argon2id argon2 = new(Encoding.UTF8.GetBytes(password))
        {
            Salt = salt,
            DegreeOfParallelism = DegreeOfParallelism,
            MemorySize = ArgonMemoryKb,
            Iterations = ArgonIterations,
        };

        byte[] hash = argon2.GetBytes(HashSize);

        // The PHC string format uses Base64 without the "=" padding.
        string b64Salt = Convert.ToBase64String(salt).TrimEnd('=');
        string b64Hash = Convert.ToBase64String(hash).TrimEnd('=');

        // The value v=19 is the current Argon2 version.
        return $"$argon2id$v=19$m={ArgonMemoryKb},t={ArgonIterations},p={DegreeOfParallelism}${b64Salt}${b64Hash}";
    }

    /// <inheritdoc />
    /// <remarks>
    ///     The comparison takes a constant time, so that a caller cannot learn the hash from the
    ///     response time. The method uses the parameters in the stored string, so old hashes stay
    ///     valid after a parameter change.
    /// </remarks>
    /// <returns>
    ///     <see langword="true" /> if the password is correct. The value is
    ///     <see langword="false" /> if the password is incorrect, if <paramref name="stored" /> is
    ///     malformed, or if an error occurs.
    /// </returns>
    public bool Verify(string password, string stored)
    {
        try
        {
            string[] parts = stored.Split('$', StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length != 5 || parts[0] != "argon2id")
                return false;

            int memory = 0,
                iterations = 0,
                parallelism = 0;
            string[] parameters = parts[2].Split(',');

            foreach (string param in parameters)
            {
                if (param.StartsWith("m="))
                    memory = int.Parse(param.Substring(2));
                else if (param.StartsWith("t="))
                    iterations = int.Parse(param.Substring(2));
                else if (param.StartsWith("p="))
                    parallelism = int.Parse(param.Substring(2));
            }

            byte[] salt = DecodeBase64NoPadding(parts[3]);
            byte[] expectedHash = DecodeBase64NoPadding(parts[4]);

            using Argon2id argon2 = new(Encoding.UTF8.GetBytes(password))
            {
                Salt = salt,
                DegreeOfParallelism = parallelism,
                MemorySize = memory,
                Iterations = iterations,
            };

            byte[] actualHash = argon2.GetBytes(expectedHash.Length);

            return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
        }
        catch
        {
            return false;
        }
    }

    /// <summary>Decodes Base64 text that has no padding, as in the PHC format.</summary>
    /// <remarks><c>Convert.FromBase64String</c> requires the padding.</remarks>
    private static byte[] DecodeBase64NoPadding(string base64)
    {
        string padded = base64.PadRight(base64.Length + (4 - base64.Length % 4) % 4, '=');
        return Convert.FromBase64String(padded);
    }
}
