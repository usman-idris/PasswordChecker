# Password Strength Checker

A modern ASP.NET Core Razor Pages application for real-time password strength analysis.  
It uses Regex rules, Shannon entropy, and dictionary detection to help users create strong, secure passwords.

<img width="1845" height="1593" alt="PasswordChecker" src="https://github.com/user-attachments/assets/a9826074-9f82-48d5-aa91-7d9f17505f16" />


---

## Features

- **Real-time password analysis** as you type
- **Strength meter** with color-coded feedback (Weak, Fair, Strong, Very Strong)
- **Entropy calculation** (bits of entropy)
- **Score out of 100** for easy comparison
- **Crack time estimate** (how long it would take to brute-force)
- **Dictionary word detection** (checks against common passwords and wordlists)
- **Detailed rule checks** (length, uppercase, lowercase, digits, special characters, no repeats, no sequences, etc.)
- **Actionable suggestions** to improve password strength
- **Example strong password** generator
- **Responsive, clean UI** (Bootstrap 5)

---

## Demo

![Password Strength Checker UI](docs/screenshot.png)

---

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Visual Studio 2022/2026 or VS Code

### Running Locally

1. **Clone the repository:**
    ```bash
    git clone https://github.com/usman-idris/PasswordChecker.git
    cd PasswordChecker
    ```

2. **Restore dependencies:**
    ```bash
    dotnet restore
    ```

3. **Run the application:**
    ```bash
    dotnet run
    ```

4. **Open your browser and navigate to:**
    ```
    https://localhost:5001
    ```

---

## Project Structure

- `Controllers/` - MVC controllers for password analysis
- `Models/` - Data models for requests and results
- `Services/` - Password analysis logic, dictionary loader, and rules
- `Views/Password/Index.cshtml` - Main UI page (Razor)
- `wwwroot/data/rockyou-subset.txt` - (Optional) Wordlist for dictionary checks

---

## How It Works

- **Enter a password** in the input field.
- The app **analyzes the password in real time** and displays:
    - Strength bar and label
    - Entropy, score, crack time, dictionary status, and wordlist size
    - Which rules are passed/failed
    - Suggestions for improvement
    - Example of a strong password

---

## Screenshot

> ![Screenshot of Password Strength Checker UI](docs/screenshot.png)

---

## Customization

- **Wordlist:**  
  To use a custom dictionary, place a text file at `wwwroot/data/rockyou-subset.txt` (one password per line).
- **Rules:**  
  Edit `PasswordStrengthService.cs` to adjust or add password rules.

---

## License

MIT License

---

## Credits

- UI inspired by modern password checkers
- Uses [Bootstrap 5](https://getbootstrap.com/)
- Dictionary wordlist (optional): [rockyou.txt](https://github.com/brannondorsey/naive-hashcat/releases)

---

## Contributing

Pull requests and issues are welcome!

---

**© 2026 - PasswordChecker**
