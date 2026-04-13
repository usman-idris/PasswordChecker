namespace PasswordChecker.Services;

/// <summary>
/// Utility class for loading and caching a password dictionary wordlist.
/// </summary>
public static class DictionaryLoader
{
    // Cached set of words loaded from file or fallback.
    private static HashSet<string>? _cachedWords;

    // Lock object for thread-safe initialization.
    private static readonly object _lock = new();

    /// <summary>
    /// Loads the wordlist once and caches it for the lifetime of the app.
    /// Falls back to the hardcoded set if the file is not found.
    /// </summary>
    /// <param name="env">The web host environment for resolving file paths.</param>
    /// <returns>A HashSet of dictionary words for password checking.</returns>
    public static HashSet<string> Load(IWebHostEnvironment env)
    {
        // Return cached words if already loaded.
        if (_cachedWords is not null) return _cachedWords;

        lock (_lock)
        {
            // Double-check locking to ensure only one load occurs.
            if (_cachedWords is not null) return _cachedWords;

            // Build the path to the wordlist file in wwwroot/data.
            var filePath = Path.Combine(env.WebRootPath, "data", "rockyou-subset.txt");

            if (File.Exists(filePath))
            {
                // Read all lines from the file.
                var lines = File.ReadAllLines(filePath);

                // Filter and trim lines, then create a case-insensitive set.
                _cachedWords = new HashSet<string>(
                    lines
                        .Select(l => l.Trim())
                        .Where(l => l.Length >= 4 && l.Length <= 64 && !l.StartsWith('#')),
                    StringComparer.OrdinalIgnoreCase
                );
            }
            else
            {
                // Fallback — use the hardcoded set from DictionaryWords.cs
                _cachedWords = DictionaryWords.CommonPasswords;
            }

            return _cachedWords;
        }
    }
}