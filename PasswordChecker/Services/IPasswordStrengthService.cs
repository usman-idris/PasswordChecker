using PasswordChecker.Models;

namespace PasswordChecker.Services;

/// <summary>
/// Defines a contract for analyzing password strength.
/// </summary>
public interface IPasswordStrengthService
{
    /// <summary>
    /// Analyzes the specified password and returns a detailed result.
    /// </summary>
    /// <param name="password">The password to analyze.</param>
    /// <returns>A <see cref="PasswordResult"/> containing analysis details.</returns>
    PasswordResult Analyze(string password);
}