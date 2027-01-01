using Biergarten.Storage;

namespace Biergarten.Api.Specs.Mocks;

/// <summary>
///     Keeps uploads in memory, so that specs can test photos without object storage.
/// </summary>
public class MockFileStorageProvider : IFileStorageProvider
{
    private readonly object _gate = new();
    private readonly List<string> _keys = [];
    private readonly Dictionary<string, byte[]> _objects = new();

    public IReadOnlyCollection<string> UploadedKeys
    {
        get
        {
            lock (_gate)
                return _keys.ToList();
        }
    }

    /// <summary>Gets the key of the last upload.</summary>
    /// <exception cref="InvalidOperationException">Thrown when there is no upload.</exception>
    public string LastUploadedKey
    {
        get
        {
            lock (_gate)
                return _keys.Count > 0
                    ? _keys[^1]
                    : throw new InvalidOperationException("no file has been uploaded");
        }
    }

    public Task UploadAsync(
        string key,
        Stream content,
        string contentType,
        CancellationToken cancellationToken = default
    )
    {
        using MemoryStream buffer = new();
        content.CopyTo(buffer);

        lock (_gate)
        {
            if (!_objects.ContainsKey(key))
                _keys.Add(key);

            _objects[key] = buffer.ToArray();
        }

        return Task.CompletedTask;
    }

    public Task DeleteAsync(string key, CancellationToken cancellationToken = default)
    {
        lock (_gate)
        {
            _objects.Remove(key);
            _keys.Remove(key);
        }

        return Task.CompletedTask;
    }

    /// <summary>Returns an absolute URL with the key in its path.</summary>
    /// <remarks>The URL has the same shape as a signed download URL.</remarks>
    public string GetPresignedUrl(string key, TimeSpan expiresIn)
    {
        return $"https://storage.test/{key}?X-Amz-Expires={(int)expiresIn.TotalSeconds}";
    }
}
