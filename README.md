# Password Strength Checker

An ASP.NET Core MVC teaching demo that scores invented password examples using length, character classes, and predictable patterns. The score and crack-time estimate are illustrative heuristics.

**Use invented examples only.** The browser sends the input to the app server as you type. Run the demo locally and keep real credentials out of it.

## Features

- Checks length, character classes, spaces, repeated characters, and selected sequential patterns.
- Estimates entropy from the character classes present.
- Checks a small synthetic wordlist and common weak patterns.
- Shows a score, strength label, rule results, suggestions, and an illustrative crack-time estimate.
- Provides a responsive interface built with Bootstrap.

The crack-time estimate uses a fixed guess-rate assumption in the service. Real cracking difficulty varies substantially with hashing algorithm, hardware, salt, rate limits, and attacker strategy; do not use this estimate to judge whether an account is safe.

## Technology

- C# and ASP.NET Core MVC
- .NET 10
- Razor views and Bootstrap

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Visual Studio or another editor with .NET support (optional)

## Run locally

From a terminal:

```bash
git clone https://github.com/usman-idris/PasswordChecker.git
cd PasswordChecker/PasswordChecker
dotnet restore
dotnet run
```

Use the local URL printed by `dotnet run` to open the application. The port and scheme can vary by the active launch profile and environment.

Alternatively, open `PasswordChecker.slnx` from the cloned repository in Visual Studio, restore dependencies, and run the `PasswordChecker` project.

## Project layout

Paths below are relative to the `PasswordChecker/` application directory.

```text
Controllers/                 MVC controllers, including password analysis
Models/                      Request and result models
Services/                    Password-strength rules and dictionary loading
Views/                       Razor views
wwwroot/                      Static assets
Program.cs                    MVC registration and application routing
PasswordChecker.csproj        .NET target configuration
```

The analysis logic is in `Services/PasswordStrengthService.cs`. The synthetic examples and weak patterns are in `Services/DictionaryWords.cs`.

## Dictionary data

Try `LanternFox` to see a case-insensitive wordlist match. Try `demo1234` to see a predictable-pattern match. The demo uses an original synthetic wordlist and does not check breach data. A result of **No match** means that neither of the demo checks flagged the input.

## License

The original project code and synthetic examples are available under the [MIT License](LICENSE). Bundled frontend libraries retain their own licenses under [`PasswordChecker/wwwroot/lib/`](PasswordChecker/wwwroot/lib/).

## Contributing

Issues and pull requests are welcome. Describe the change and include relevant verification details with a pull request.
