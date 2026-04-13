using Microsoft.AspNetCore.Mvc;
using PasswordChecker.Models;
using PasswordChecker.Services;

namespace PasswordChecker.Controllers;

/// <summary>
/// Controller for handling password strength checking requests.
/// </summary>
public class PasswordController : Controller
{
    // Service for analyzing password strength.
    private readonly IPasswordStrengthService _service;

    /// <summary>
    /// Constructor with dependency injection of the password strength service.
    /// </summary>
    /// <param name="service">The password strength analysis service.</param>
    public PasswordController(IPasswordStrengthService service)
    {
        _service = service;
    }

    /// <summary>
    /// Displays the password check form.
    /// GET: /Password/Index
    /// </summary>
    /// <returns>The view for password input.</returns>
    public IActionResult Index() => View();

    /// <summary>
    /// Analyzes the password and returns the result as JSON for AJAX calls.
    /// POST: /Password/Check
    /// </summary>
    /// <param name="request">The password check request containing the password.</param>
    /// <returns>JSON result with password analysis or error.</returns>
    [HttpPost]
    public IActionResult Check([FromBody] PasswordCheckRequest request)
    {
        // Validate input: password must not be null or whitespace.
        if (string.IsNullOrWhiteSpace(request?.Password))
            return BadRequest(new { error = "Password cannot be empty." });

        // Analyze the password using the service.
        var result = _service.Analyze(request.Password);
        return Json(result);
    }
}