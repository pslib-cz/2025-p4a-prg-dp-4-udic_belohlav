# DP4 - Composite Console Menu

Console menu that supports arbitrary nesting. Calling `Zobraz()` on the root item prints the full tree with indentation.

## Run

```bash
dotnet run --project src/Dp4CompositeMenu
```

## Tests

```bash
dotnet test
```

## Library Decision
Menu rendering is simple and project-specific, so no external libraries are used for menu/composite behavior. Unit tests use xUnit.
