# AGENTS.md

.NET 10 clean-architecture solution (`Despensa360.slnx` — new XML solution format; requires .NET 10 SDK). `README.md` is empty; this file is the onboarding doc.

## Layout

- `src/Domain` — entities, strongly-typed IDs (`InventoryId`, `ProductId`, `LocationId`, `UnitId`, `CategoryId`, `ShoppingListId`, `ShoppingListItemId`, `InventoryMovementId`), value objects (`Quantity.Create(...)`), repository interfaces (`IInventoryRepository`, `IProductRepository`, `ILocationRepository`, `IUnitRepository`), `IUnitOfWork`, `AppResult`/`AppError` pattern, `AggregateRoot`. Value objects live under `*/ValueObjects/` subfolders. Must reference no other project.
- `src/Application` — one folder per feature (e.g. `Inventory/`); command/query records + handlers live in the same file (e.g. `CreateInventoryItem.cs`). `Abstractions/Messaging/` defines `ICommand<TResult>`, `ICommandHandler<TCommand, TResult>`, `IQuery<TResult>`, `IQueryHandler<TQuery, TResult>`. Handlers are auto-registered by Scrutor via the `*Handler` name suffix (`ApplicationDependencyInjection.cs`) — no manual DI registration needed.
- `src/Infrastructure` — EF Core (Npgsql) `ApplicationDbContext` (also the `IUnitOfWork`) in `Persistence/`, entity configurations in `Persistence/Configurations/`, repositories in `Persistence/Repositories/`, strongly-typed-ID value converters in `Persistence/ValueConverters/`. Uses `ApplyConfigurationsFromAssembly`. Migrations assembly is Infrastructure; none exist yet (tests use `EnsureCreated`).
- `src/Api` — `Program.cs` calls `AddApplication()` and `AddInfrastructure(builder.Configuration)`. Endpoints live in `Features/Inventory/` (e.g. `CreateInventoryEndpoint.cs` with static `Handle` methods). `Endpoints/`, `Extensions/`, `Middleware/` folders exist (empty or sparse). Uses `Scalar.AspNetCore` for API docs.

## Hard constraints (break build or hooks)

- `TreatWarningsAsErrors` + `AnalysisMode=AllEnabledByDefault` + `EnforceCodeStyleInBuild`: every analyzer/IDE style rule fails the build (discard with `_ =`, `ConfigureAwait(false)`, etc.). Run `dotnet format` to fix; pre-commit hook runs `dotnet format --verify-no-changes`.
- Layer rules enforced by `tests/Architecture.Tests` (NetArchTest): Domain depends on nothing; Application not on Infrastructure/Api; Infrastructure not on Api; **Api must not reference Domain types directly** — go through Application.
- Central Package Management: package versions go only in `Directory.Packages.props`; csproj `<PackageReference />` must have no `Version` attribute.
- `DomainAssemblyReference`/`ApplicationAssemblyReference`/`InfrastructureAssemblyReference`/`ApiAssemblyReference` sealed classes mark assembly boundaries for NetArchTest.

## Commands

- Build: `dotnet build`
- All tests: `dotnet test`
- Single test/class: `dotnet test --filter "FullyQualifiedName~AddStockHandlerTest"`
- Format check (pre-commit): `dotnet format --verify-no-changes`
- Tests use xunit + Shouldly + NSubstitute; assertion style `x.ShouldBe(y)`, unused results discarded with `_ =`.

## Testing quirks

- `tests/Infrastructure.Tests` requires Docker: spins up Testcontainers `postgres:16-alpine` per test class and calls `EnsureCreatedAsync()` (no migrations).
- `tests/Application.Tests` uses NSubstitute mocks for repository interfaces.
- `tests/Domain.Tests` tests domain entities and value objects without infrastructure.
- `tests/Architecture.Tests` validates layer dependencies using `AssemblyReference` marker classes.
- CI is inferred via `ContinuousIntegrationBuild` when env `CI=true`; there is no `.github/` workflow yet.

## Workflow

- Commits: Conventional Commits enforced by commitlint via Husky.Net (pnpm hook). Allowed scopes: `api`, `application`, `domain`, `infrastructure`, `inventory`, `products`, `shopping`, `catalogs`. Branch working in: `dev`; releases tagged from `master`/`v\d+` (Nerdbank.GitVersioning `version.json` — never hand-edit version numbers).
- Husky hooks: `pre-commit` runs `dotnet format --verify-no-changes`, `commit-msg` runs `pnpm exec commitlint --edit "$1"`, `pre-push` runs `dotnet build --no-restore`.
- Local tools: `dotnet tool restore` provides `husky` and `nbgv`; JS dev deps install with `pnpm install` (pnpm is the declared package manager).
- Connection string key is `DefaultConnection` (`AddInfrastructure`), not present in `appsettings.json` yet.

## Key patterns

- **Strongly-typed IDs**: record structs like `InventoryId(Guid Value)` with `static InventoryId Create() => new(Guid.NewGuid())`.
- **Value objects**: `Quantity.Create(decimal amount, UnitId unitId)` — validated factory method.
- **Repository pattern**: `IInventoryRepository` interface in Domain, `InventoryRepository` implementation in Infrastructure.
- **Entity Framework**: `IEntityTypeConfiguration<T>` in `Persistence/Configurations/`, `ValueConverter<T, TStorage>` in `Persistence/ValueConverters/`.
- **Messaging**: `ICommand<TResult>` / `ICommandHandler<TCommand, TResult>` for CQRS; each command record has a matching handler class in the same file.
- **Endpoint pattern**: static `Handle` method in `Features/Inventory/` files, registered via `MapInventoryEndpoints()` extension method.