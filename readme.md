# IntelliShell (Intelligent Shell)

**Status:** Beta

IntelliShell is a desktop AI assistant built with .NET MAUI Blazor Hybrid. It accepts natural-language prompts to automate desktop tasks. For example, a user can ask "get disk usage" and the app will generate a PowerShell script (using the Gemini Flash 2.5 LLM), execute it locally, and return the results.

This repository contains an early beta implementation. The design and features are actively being refined.

## Key Features

- Natural-language prompts to automate desktop tasks
- Uses Gemini Flash 2.5 LLM to generate PowerShell scripts
- Executes generated scripts locally and returns output to the user
- MAUI Blazor Hybrid UI for a native desktop experience with web UI components
- Plugin-friendly architecture for adding new automation capabilities
- Intended as an open-source project

## How it works (high level)

1. User submits a natural-language prompt via the UI.
2. The app sends the prompt to the LLM service (Gemini Flash) using the chat service implementation.
3. The LLM generates a PowerShell script based on the prompt.
4. The app presents the generated script for review (recommended) and then executes it locally using the PowerShell execution plugin.
5. Execution results and any output are returned to the user in the UI.

Files of interest:
- `Services/GeminiChatServices.cs` — LLM integration logic
- `Services/ChatService.cs` — chat orchestration and prompt handling
- `Plugins/ExecutePowerShellPlugin.cs` — executes PowerShell scripts locally
- `FindUser.cs` — retrieves the current logged-in Windows user for display in the UI's user chat bubble
- `MainPage.xaml(.cs)` and `Components` — UI and Blazor components

## User personalization

IntelliShell includes a simple personalization helper implemented in `FindUser.cs`. On Windows, this utility fetches the current logged-in user name so the UI can label the user's chat bubble with the local account name. This is intended for display convenience only and does not send or expose user credentials to external services.

## LLM API Key (Gemini Flash)

This project is designed to work with the Gemini Flash LLM. To authenticate requests you must provide an API key via an environment variable named `GEMINI_API` on your development machine.

Recommended ways to set `GEMINI_API`:

- Windows (PowerShell, current session):
  - `$env:GEMINI_API = "your_api_key_here"`
- Windows (PowerShell, persistent):
  - `setx GEMINI_API "your_api_key_here"` (may require restarting your shell or IDE)
- macOS / Linux (bash/zsh):
  - `export GEMINI_API="your_api_key_here"`

Do not commit API keys or secrets to source control. Use environment variables or local configuration files excluded from version control.

## Security & Safety

Important: in the current beta the application automatically executes the generated PowerShell scripts; it does not pause and wait for user approval. The README previously recommended reviewing scripts before execution — this is not enforced by the current implementation.

Because of this behavior, follow these guidelines closely:

- Treat the app as executing arbitrary code. Do not assume generated scripts are safe.
- Run the app in an isolated/test environment when possible.
- Do not expose sensitive credentials or data to the LLM.
- Limit permissions of the account running the application.
- Consider disabling or gating automatic execution in your local build until a review/approval flow is implemented.

## Prerequisites

- .NET 9 SDK with MAUI workloads installed
- Visual Studio 2022/2023 (with MAUI support) or a compatible CLI setup
- Windows 10/11 for PowerShell execution (current implementation is Windows-focused)
- LLM API credentials (Gemini or other) — configure in your app settings or environment variables (see `Services/GeminiChatServices.cs` for where keys are used)

## Build & Run

1. Clone the repository.
2. Install prerequisites listed above.
3. Restore packages: `dotnet restore`
4. Open the solution in Visual Studio and run the MAUI project (select Windows target), or build from CLI:
   - `dotnet build`
   - Launch/run via Visual Studio or the platform-specific runner

Note: Because this app generates and executes PowerShell scripts, running on Windows is recommended for the current beta.

## Contributing

Contributions, bug reports, and feature requests are welcome. Please open issues or submit pull requests. When contributing, include clear descriptions and any relevant screenshots or logs.

## Screenshots

![IntellShell](https://github.com/prax78/Desktop_AI_Assistant/blob/master/intellishell.gif)

## License

This project is intended to be open-source. Choose a permissive license (for example, MIT) or other license that fits your goals. The specific license file will be added to the repository.
---

If you want, I can also:
- Add a short demo GIF or screenshot in the repo and reference it from the README
- Add a configuration example in code showing how `GEMINI_API` is read by `Services/GeminiChatServices.cs`

