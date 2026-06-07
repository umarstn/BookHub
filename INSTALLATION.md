# Installation Guide

## Prerequisites
- **.NET 10 SDK:** Ensure you have the .NET 10.0.300 or later installed.
- **VS Code:** Recommended with the C# Dev Kit and Avalonia Extension.

## Setup
1. Clone the repository.
2. Open the root folder in VS Code.
3. Run the following command in the terminal to restore dependencies and build:
   ```bash
   dotnet build
   ```

## Running the Application
To launch BookHub:
```bash
dotnet run --project BookHub.App
```

## Data Location
- **Database & Library:** `%LOCALAPPDATA%\BookHub`
- **Logs:** `%LOCALAPPDATA%\BookHub\Logs`
