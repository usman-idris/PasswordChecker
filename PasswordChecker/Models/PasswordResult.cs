namespace PasswordChecker.Models;

/// <summary>
/// Represents the result of a password strength analysis.
/// </summary>
public class PasswordResult
{
    /// <summary>
    /// Overall password score (0-100).
    /// </summary>
    public int Score { get; set; }                        // 0-100

    /// <summary>
    /// Human-readable strength label (e.g., Weak, Fair, Strong, Very Strong).
    /// </summary>
    public string StrengthLabel { get; set; } = "";       

    /// <summary>
    /// Calculated entropy in bits.
    /// </summary>
    public double EntropyBits { get; set; }

    /// <summary>
    /// Estimated time to crack the password (formatted string).
    /// </summary>
    public string CrackTimeEstimate { get; set; } = "";

    /// <summary>
    /// Indicates if the password is found in a dictionary or known breach.
    /// </summary>
    public bool IsDictionaryWord { get; set; }

    /// <summary>
    /// List of rule descriptions that the password passed.
    /// </summary>
    public List<string> PassedRules { get; set; } = new();

    /// <summary>
    /// List of rule descriptions that the password failed.
    /// </summary>
    public List<string> FailedRules { get; set; } = new();

    /// <summary>
    /// Suggestions for improving the password.
    /// </summary>
    public List<string> Suggestions { get; set; } = new();

    /// <summary>
    /// Color name for UI badge (e.g., "danger", "warning", "info", "success").
    /// </summary>
    public string StrengthColor { get; set; } = "";       

    /// <summary>
    /// Number of words in the loaded dictionary for reference.
    /// </summary>
    public int DictionarySize { get; set; }
}