using System.Text.RegularExpressions;
using PasswordChecker.Models;
using Microsoft.AspNetCore.Hosting;

namespace PasswordChecker.Services;

/// <summary>
/// Service for analyzing password strength using regex rules, entropy, dictionary checks, and scoring.
/// </summary>
public class PasswordStrengthService : IPasswordStrengthService
{
    // Dictionary of password rules: key, regex pattern, and human-readable label.
    private static readonly Dictionary<string, (Regex Pattern, string Label)> _rules = new()
    {
        ["MinLength"] = (new Regex(@".{8,}"), "At least 8 characters"),
        ["Uppercase"] = (new Regex(@"[A-Z]"), "Contains uppercase letter"),
        ["Lowercase"] = (new Regex(@"[a-z]"), "Contains lowercase letter"),
        ["Digit"] = (new Regex(@"\d"), "Contains a digit"),
        ["SpecialChar"] = (new Regex(@"[!@#$%^&*()_+\-=\[\]{}|;':"",./<>?\\`~]"), "Contains special character"),
        ["NoSpaces"] = (new Regex(@"^\S+$"), "No spaces"),
        ["StrongLength"] = (new Regex(@".{12,}"), "At least 12 characters (recommended)"),
        ["NoRepeating"] = (new Regex(@"^(?!.*(.)\1{2,})"), "No repeating characters (e.g. aaa)"),
        ["NoSequential"] = (new Regex(@"^(?!.*(012|123|234|345|456|567|678|789|890|abc|bcd|cde|def|efg|fgh))"), "No sequential patterns"),
    };

    // Set of dictionary words loaded from file for dictionary attack checks.
    private readonly HashSet<string> _dictionary;

    /// <summary>
    /// Constructor. Loads dictionary words using the provided web host environment.
    /// </summary>
    /// <param name="env">Web host environment for file access.</param>
    public PasswordStrengthService(IWebHostEnvironment env)
    {
        _dictionary = DictionaryLoader.Load(env);
    }

    /// <summary>
    /// Analyzes the given password and returns a detailed result.
    /// </summary>
    /// <param name="password">Password to analyze.</param>
    /// <returns>PasswordResult with analysis details.</returns>
    public PasswordResult Analyze(string password)
    {
        if (string.IsNullOrEmpty(password))
            return new PasswordResult { StrengthLabel = "Empty", StrengthColor = "secondary" };

        var result = new PasswordResult();

        // 1. Apply regex rules and record which pass/fail.
        foreach (var (key, rule) in _rules)
        {
            if (rule.Pattern.IsMatch(password))
                result.PassedRules.Add(rule.Label);
            else
                result.FailedRules.Add(rule.Label);
        }

        // 2. Calculate entropy based on character set and length.
        int charsetSize = 0;
        if (Regex.IsMatch(password, @"[a-z]")) charsetSize += 26;
        if (Regex.IsMatch(password, @"[A-Z]")) charsetSize += 26;
        if (Regex.IsMatch(password, @"\d")) charsetSize += 10;
        if (Regex.IsMatch(password, @"[!@#$%^&*()_+\-=\[\]{}|;':"",./<>?]")) charsetSize += 32;
        if (charsetSize == 0) charsetSize = 26;

        result.EntropyBits = Math.Round(password.Length * Math.Log2(charsetSize), 1);

        // 3. Check if password is a dictionary word or contains weak patterns.
        result.IsDictionaryWord =
            _dictionary.Contains(password) ||
            DictionaryWords.WeakPatterns.Any(p =>
                password.Contains(p, StringComparison.OrdinalIgnoreCase));

        // 4. Calculate score based on entropy, rules, and dictionary status.
        int score = 0;
        score += (int)Math.Min(result.EntropyBits, 50);
        score += result.PassedRules.Count * 5;
        if (result.IsDictionaryWord) score = (int)(score * 0.4);
        result.Score = Math.Clamp(score, 0, 100);

        // 5. Assign strength label and color based on score.
        (result.StrengthLabel, result.StrengthColor) = result.Score switch
        {
            < 25 => ("Weak", "danger"),
            < 50 => ("Fair", "warning"),
            < 75 => ("Strong", "info"),
            _ => ("Very Strong", "success")
        };

        // 6. Estimate crack time based on brute-force combinations.
        double combinations = Math.Pow(charsetSize, password.Length);
        double seconds = combinations / 10_000_000_000.0;
        result.CrackTimeEstimate = FormatCrackTime(seconds);

        // 7. Build suggestions for improving password strength.
        result.Suggestions = BuildSuggestions(password, result);

        // 8. Store dictionary size for reference.
        result.DictionarySize = _dictionary.Count;

        return result;
    }

    /// <summary>
    /// Formats a time in seconds into a human-readable crack time estimate.
    /// </summary>
    /// <param name="seconds">Estimated seconds to crack.</param>
    /// <returns>Formatted string.</returns>
    private static string FormatCrackTime(double seconds) => seconds switch
    {
        < 1 => "Less than a second",
        < 60 => $"{(int)seconds} seconds",
        < 3600 => $"{(int)(seconds / 60)} minutes",
        < 86400 => $"{(int)(seconds / 3600)} hours",
        < 2_592_000 => $"{(int)(seconds / 86400)} days",
        < 31_536_000 => $"{(int)(seconds / 2_592_000)} months",
        < 3_153_600_000 => $"{(int)(seconds / 31_536_000)} years",
        _ => "Centuries"
    };

    /// <summary>
    /// Builds a list of suggestions to improve the given password.
    /// </summary>
    /// <param name="password">Password to analyze.</param>
    /// <param name="result">Analysis result for context.</param>
    /// <returns>List of suggestion strings.</returns>
    private static List<string> BuildSuggestions(string password, PasswordResult result)
    {
        var tips = new List<string>();

        if (result.IsDictionaryWord)
            tips.Add("This password appears in known breach databases — avoid it.");
        if (!Regex.IsMatch(password, @".{12,}"))
            tips.Add("Use at least 12 characters for stronger protection.");
        if (!Regex.IsMatch(password, @"[A-Z]"))
            tips.Add("Add uppercase letters (A-Z).");
        if (!Regex.IsMatch(password, @"[a-z]"))
            tips.Add("Add lowercase letters (a-z).");
        if (!Regex.IsMatch(password, @"\d"))
            tips.Add("Include at least one number (0-9).");
        if (!Regex.IsMatch(password, @"[!@#$%^&*()_+\-=]"))
            tips.Add("Add special characters like !, @, #, $, %.");
        if (Regex.IsMatch(password, @"(.)\1{2,}"))
            tips.Add("Avoid repeating characters (e.g., 'aaa' or '111').");
        if (Regex.IsMatch(password, @"(012|123|234|345|456|567|678|789|abc|bcd|cde)"))
            tips.Add("Avoid sequential patterns like '123' or 'abc'.");

        if (tips.Count == 0)
            tips.Add("Great password! Consider using a password manager to remember it.");

        tips.Add($"Example strong password: {GenerateStrongExample()}");
        return tips;
    }

    /// <summary>
    /// Generates an example of a strong password for user guidance.
    /// </summary>
    /// <returns>Example strong password string.</returns>
    private static string GenerateStrongExample()
    {
        string[] adj = { "Purple", "Silent", "Brave", "Cosmic", "Vivid" };
        string[] noun = { "Tiger", "Storm", "Nova", "River", "Forge" };
        string[] sym = { "!", "@", "#", "$", "%" };
        var rnd = new Random();
        return $"{adj[rnd.Next(adj.Length)]}{noun[rnd.Next(noun.Length)]}{rnd.Next(10, 99)}{sym[rnd.Next(sym.Length)]}";
    }
}