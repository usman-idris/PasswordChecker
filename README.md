# Password Strength Checker

A small ASP.NET Core MVC application that evaluates a password against configurable rules and returns a score, estimated entropy, dictionary-pattern checks, and suggestions. It is a learning/demo project; its scores and crack-time estimates are heuristics, not a security assessment or guarantee.

## Features

- Checks length, character classes, spaces, repeated characters, and selected sequential patterns.
- Estimates entropy from the character classes present.
- Checks an included password subset and common weak patterns.
- Shows a score, strength label, rule results, suggestions, and an illustrative crack-time estimate.
- Provides a responsive interface built with Bootstrap.

The crack-time estimate uses a fixed guess-rate assumption in the service. Real cracking difficulty varies substantially with hashing algorithm, hardware, salt, rate limits, and attacker strategy; do not use this estimate to judge whether an account is safe.

## Technology

- C# and ASP.NET Core MVC
- .NET 10
- Razor views and Bootstrap
- A local text file for dictionary checks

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
wwwroot/data/                Included dictionary subset
wwwroot/                      Static assets
Program.cs                    MVC registration and application routing
PasswordChecker.csproj        .NET target and content configuration
```

The analysis logic is in `Services/PasswordStrengthService.cs`. The service loads dictionary data through `DictionaryLoader`; the included file is `wwwroot/data/rockyou-subset.txt`.

## Dictionary data

The included wordlist is a subset and does not cover every common or compromised password. It can produce false negatives and should not be treated as a complete breach-password database. The service also checks a small set of weak patterns.

## Screenshots

![Password Strength Checker interface](https://github.com/user-attachments/assets/a9826074-9f82-48d5-aa91-7d9f17505f16)

The previous README referenced `docs/screenshot.png`, but that path is not present in the repository.

## License

No `LICENSE` file was found in the repository during this review. Do not assume that the project is licensed for reuse; contact the repository owner for permission.

## Contributing

Issues and pull requests are welcome. Describe the change and include relevant verification details with a pull request.
