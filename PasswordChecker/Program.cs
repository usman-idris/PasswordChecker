using PasswordChecker.Services;

// Create a builder for the web application
var builder = WebApplication.CreateBuilder(args);

// Add support for controllers and views (MVC)
builder.Services.AddControllersWithViews();

// Register the custom password strength service for dependency injection
builder.Services.AddScoped<IPasswordStrengthService, PasswordStrengthService>();

// Build the application
var app = builder.Build();

// Configure error handling and HSTS for non-development environments
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Enable HTTPS redirection
app.UseHttpsRedirection();

// Enable serving static files (e.g., CSS, JS, images)
app.UseStaticFiles();

// Enable routing
app.UseRouting();

// Enable authorization (if needed)
app.UseAuthorization();

// Configure the default route to use PasswordController and Index action
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Password}/{action=Index}/{id?}");

// Start the application
app.Run();