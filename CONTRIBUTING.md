# Contributing to BookHub

We welcome contributions! To maintain code quality, please follow these guidelines.

## Development Workflow
1. Create a feature branch from `main`.
2. Ensure your code follows the established architectural patterns (Clean Architecture).
3. Keep the UI consistent with the Fluent Design system.
4. Add unit tests in `BookHub.Tests` for any new logic.
5. Verify your changes with `dotnet build` and ensure no new warnings are introduced.

## Coding Standards
- Use file-scoped namespaces.
- Favor `primary constructors` for dependency injection.
- Keep methods small and focused.
- Ensure all public APIs have appropriate XML documentation.

## Reporting Issues
Please use the GitHub issue tracker for bugs and feature requests.
