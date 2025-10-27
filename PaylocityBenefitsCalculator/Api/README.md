# Api

Small REST API for Paylocity Benefits Calculator targeting .NET6.

Prerequisites
- .NET6 SDK (https://dotnet.microsoft.com/)
- Optional: Visual Studio2022 or VS Code

Quick start (CLI)
1. Restore and build
 - `dotnet restore`
 - `dotnet build`
2. Run the API
 - `dotnet run --project Api`
 - The server starts on the configured Kestrel URL (see console output).

Run in Visual Studio
- Open the solution, set `Api` as the startup project and start debugging or run without debugging.

Configuration
- Environment-specific configuration is controlled by `ASPNETCORE_ENVIRONMENT`.
 - Windows: `set ASPNETCORE_ENVIRONMENT=Development`
 - macOS/Linux: `export ASPNETCORE_ENVIRONMENT=Development`

Notes
- Uses the minimal hosting model in `Program.cs`.
- Check `appsettings.json` and `appsettings.{Environment}.json` for configuration.

Services (folder: `Api/Services`)

This project organizes core business logic in `Api/Services` and strategy implementations in `Api/Services/Strategies`.
The services implement a small domain model for employees, dependents, and benefit cost calculation. Below is a concise description of the main service classes and interfaces present in the codebase.

- `PaycheckCalculatorFactory` (`Api/Services/PaycheckCalculatorFactory.cs`)
 - Purpose: Compose and return a configured `PaycheckCalculatorService`.
 - Behavior: Resolves base strategy implementations and supporting services from the DI container, wraps the base strategies with decorator classes (such as `HighEarnerCostDecorator`, `DependentOverFiftyDecorator`) and returns a `PaycheckCalculatorServiceImpl` instance.
 - Where used: The factory is used in `Program.cs` to register a scoped `PaycheckCalculatorService`.

- `PaycheckCalculatorService` (interface) and `PaycheckCalculatorServiceImpl` (`Api/Services/PaycheckCalculatorService.cs`)
 - Purpose: Orchestrate calculation of an employee's paycheck details (gross, deduction, net) and annual benefit cost.
 - Key method: `GetPaycheckDto Calculate(int id)` which:
 - Loads employee data via `IEmployeeService`.
 - Uses `IEmployeeCostStrategy` and `IDependentCostStrategy` to compute annual costs.
 - Computes per-paycheck values using a constant of26 paychecks/year.
 - Notes: This class depends on strategy interfaces only, making it easy to change cost rules via DI composition.

- Strategy interfaces (`Api/Services/Strategies/EmployeeCostStrategy.cs`)
 - `IEmployeeCostStrategy` and `IDependentCostStrategy` define `decimal CalculateAnnualCost(GetEmployeeDto employee)`.
 - Implementations in `Api/Services/Strategies` include:
 - `BaseEmployeeCostStrategy` — base employee cost rules.
 - `DependentCostStrategy` — base dependent cost rules.
 - Decorators such as `HighEarnerCostDecorator` and `DependentOverFiftyDecorator` — wrap base strategies to add conditional fees/discounts.
 - Purpose: Use strategy pattern to separate calculation rules from orchestration logic.

- Employee and dependent services
 - `IEmployeeService` / `EmployeeServiceImpl` (`Api/Services/EmployeeService.cs`)
 - Provides `Get(int id)` and `GetAll()` returning DTOs (`GetEmployeeDto`).
 - Uses `EmployeeSeeder` to provide in-memory sample data for the demo application.
 - Includes an `IEmployeeMapper` (`EmployeeMapperImpl`) responsible for mapping `Employee` model objects to `GetEmployeeDto`.
 - `IDependentService` / `DependentServiceImpl` (`Api/Services/DependentService.cs`)
 - Helps locate dependents and returns `GetDependentDto` objects.

Models and DTOs
- Models live under `Api/Models` (for example `Employee`, `Dependent`, `ApiResponse<T>`).
- DTOs live under `Api/Dtos` (for example `GetPaycheckDto`, `GetEmployeeDto`, `GetDependentDto`).
- `EmployeeSeeder` (internal in `EmployeeService.cs`) populates sample `Employee` instances used by services and tests.

Dependency Injection (DI) wiring (`Program.cs`)
- Current registrations (summary):
 - `IEmployeeCostStrategy` -> `BaseEmployeeCostStrategy` (scoped)
 - `IDependentCostStrategy` -> `DependentCostStrategy` (scoped)
 - `PaycheckCalculatorService` -> created by `PaycheckCalculatorFactory` (scoped)
 - `IEmployeeService` -> `EmployeeServiceImpl` (singleton)
 - `IDependentService` -> `DependentServiceImpl` (singleton)
 - `IEmployeeMapper` -> `EmployeeMapperImpl` (singleton)

Notes on lifetimes and recommendations
- The project currently registers some services as `singleton` (`IEmployeeService`, `IDependentService`, `IEmployeeMapper`) and strategies as `scoped`. Avoid having singletons capture scoped services. In this codebase the singletons do not depend on scoped services so the configuration is acceptable.
- For clarity you may register the calculator explicitly with the service type:
 - `builder.Services.AddScoped<PaycheckCalculatorService>(sp => new PaycheckCalculatorFactory(sp).CreateDefault());`
 - Or register the factory and use it to resolve the service in other places.

How to calculate a paycheck programmatically (example usage)
- Resolve `PaycheckCalculatorService` from DI and call `Calculate` with an employee id to get a `GetPaycheckDto` that contains `GrossPerPaycheck`, `DeductionPerPaycheck`, `NetPerPaycheck`, and `AnnualBenefitCost`.

Extending or changing rules
- To add a new business rule for benefit costs:
1. Implement a new `IEmployeeCostStrategy` or `IDependentCostStrategy` or create a decorator that wraps an existing strategy.
2. Update `PaycheckCalculatorFactory.CreateDefault()` composition to include the new strategy or decorator.
3. Unit-test the new behavior by injecting a test composition or using the factory in tests.

Testing notes
- Tests are in `ApiTests`. Integration tests use the running API or in-memory seeded data.
- If you encounter issues with `testhost.deps.json` while running tests, see `ApiTests/README.md` for common troubleshooting steps.

Troubleshooting
- If build/runtime issues occur: delete `bin/` and `obj/`, then run `dotnet restore` and `dotnet build`.
- Use `dotnet test -v diag` to gather detailed test-run diagnostics.

Contributing
- Create feature branches, run tests locally, and open a PR against the target branch.