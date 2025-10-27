# ApiTests

Unit and integration tests for the `Api` project. Targets .NET6.

Prerequisites
- .NET6 SDK
- The `Api` project built or running for integration tests.

Running tests (CLI)
- Run all tests:
 - `dotnet test ApiTests`
- Run tests without rebuilding:
 - `dotnet test ApiTests --no-build`
- Run specific categories (if used):
 - `dotnet test ApiTests --filter "Category=Unit"`
 - `dotnet test ApiTests --filter "Category=Integration"`

Integration test notes
- Some integration tests may require the `Api` to be running. Start the API in a separate terminal:
 - `dotnet run --project Api`
- Then run integration tests:
 - `dotnet test ApiTests --filter "Category=Integration"`

Troubleshooting common test issues
- Missing `testhost.deps.json` or test-host resolution failures:
 - Ensure `Microsoft.NET.Test.Sdk` is referenced in `ApiTests.csproj`.
 - Clean and rebuild: `dotnet clean && dotnet restore && dotnet build`.
 - Clear NuGet caches: `dotnet nuget locals --clear all`.
 - Remove `bin/` and `obj/` folders and rebuild.
 - Run diagnostics: `dotnet test ApiTests -v diag` for detailed logs.
 - If assemblies aren't copied to output, consider adding:
 ```xml
 <PropertyGroup>
 <CopyLocalLockFileAssemblies>true</CopyLocalLockFileAssemblies>
 </PropertyGroup>
 ```
 - Ensure target platform matches between the test runner and test host; use a `.runsettings` file if needed.

CI tips
- Ensure pipeline runs `dotnet restore` and `dotnet build` before `dotnet test`.
- Pin `Microsoft.NET.Test.Sdk` to a compatible version.

Contributing
- Run tests locally and include test changes in PRs.