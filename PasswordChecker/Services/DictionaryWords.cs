namespace PasswordChecker.Services;

/// <summary>
/// Provides collections of common passwords and weak patterns for password strength checking.
/// </summary>
public static class DictionaryWords
{
    /// <summary>
    /// A set of the top 100 most common passwords.
    /// Expand this list for production use to improve security checks.
    /// </summary>
    public static readonly HashSet<string> CommonPasswords = new(StringComparer.OrdinalIgnoreCase)
    {
        "password","123456","password1","qwerty","abc123","letmein","monkey",
        "1234567890","dragon","master","sunshine","princess","welcome","shadow",
        "superman","michael","football","baseball","soccer","charlie","donald",
        "iloveyou","admin","login","hello","starwars","pass","test","1234",
        "12345678","123456789","password123","qwerty123","trustno1","batman",
        "access","secret","696969","mustang","jessica","pepper","zxcvbn",
        "summer","summer2024","winter","spring","autumn","january","february",
        "march","april","may","june","july","august","september","october",
        "november","december","computer","internet","network","security","system",
        "google","facebook","twitter","linkedin","apple","amazon","netflix",
        "pokemon","nintendo","playstation","chocolate","coffee","pizza","burger",
        "hunter","gandalf","matrix","thunder","lightning","freedom","justice",
        "thomas","george","robert","jordan","taylor","ashley","michelle",
        "passw0rd","p@ssword","pa$$word","p@$$w0rd","s3cur1ty","@dmin123"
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