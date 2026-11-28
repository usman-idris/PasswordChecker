namespace PasswordChecker.Services;

/// <summary>
/// Provides invented examples and predictable patterns for the local demo.
/// </summary>
public static class DictionaryWords
{
    /// <summary>
    /// Synthetic examples used to demonstrate case-insensitive exact matching.
    /// </summary>
    public static readonly HashSet<string> DemoExamples = new(StringComparer.OrdinalIgnoreCase)
    {
        "lanternfox", "moonbus", "papercloud", "teacuptrain",
        "velvetplanet", "stickerotter", "mallowrobot", "puddlecomet",
        "buttoncastle", "crayonrocket", "tinydrum", "copperkite"
    };

    /// <summary>
    /// Array of common words and patterns that weaken passwords.
    /// Used to detect weak or predictable password components.
    /// </summary>
    public static readonly string[] WeakPatterns =
    {
        "password", "pass", "pwd", "qwerty", "asdf", "zxcv",
        "1234", "9876", "0000", "1111", "2222", "abcd", "abcdef"
    };
}