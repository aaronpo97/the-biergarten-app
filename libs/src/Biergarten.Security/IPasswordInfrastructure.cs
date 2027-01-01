namespace Biergarten.Security;

/// <summary>Hashes and verifies user passwords.</summary>
public interface IPasswordInfrastructure
{
    /// <summary>Hashes a password with a new random salt.</summary>
    /// <remarks>Thus, the same password gives a different hash each time.</remarks>
    public string Hash(string password);

    /// <summary>
    ///     Returns <see langword="true" /> if a password agrees with a hash from
    ///     <see cref="Hash" />.
    /// </summary>
    public bool Verify(string password, string stored);
}
