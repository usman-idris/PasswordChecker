namespace PasswordChecker.Models
{
    /// <summary>
    /// Represents a request to check the strength of a password.
    /// </summary>
    public class PasswordCheckRequest
    {
        /// <summary>
        /// The password to be analyzed.
        /// </summary>
        public string Password { get; set; } = string.Empty;
    }
}
