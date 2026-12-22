# SecureHive.Throw

[![PR Validation](https://github.com/Neskatin/Throw/actions/workflows/pr.yml/badge.svg)](https://github.com/Neskatin/Throw/actions/workflows/pr.yml)
[![Nightly](https://github.com/Neskatin/Throw/actions/workflows/nightly.yml/badge.svg)](https://github.com/Neskatin/Throw/actions/workflows/nightly.yml)
[![Deployment](https://github.com/Neskatin/Throw/actions/workflows/deployment.yml/badge.svg)](https://github.com/Neskatin/Throw/actions/workflows/deployment.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)

SecureHive.Throw is a small .NET source generator that adds guard-style
`ThrowIf...` helper methods to your own exception types.

Instead of creating a separate guard utility that always throws the same
framework exception, you annotate a custom exception class and the generator
emits strongly typed static helper methods directly onto that partial class.

## Packages

This repository contains two packages:

| Package                      | Purpose                                                                         |
|------------------------------|---------------------------------------------------------------------------------|
| `SecureHive.Throw`           | Provides the `[GenerateThrowHelpers]` attribute used by your exception classes. |
| `SecureHive.Throw.Generator` | Roslyn source generator that emits the helper methods during compilation.       |

The generator targets `netstandard2.0` and is packaged as an analyzer.

## Quick Start

Reference `SecureHive.Throw` from the project that declares your exception
type, then reference `SecureHive.Throw.Generator` as an analyzer in the same
project.

```xml
<ItemGroup>
    <PackageReference Include="SecureHive.Throw"/>
    <PackageReference Include="SecureHive.Throw.Generator" PrivateAssets="all"/>
</ItemGroup>
```

Annotate a non-generic `partial` exception class:

```csharp
using SecureHive.Throw;

[GenerateThrowHelpers]
public partial class OrderValidationException(string? message)
    : Exception(message);
```

Use the generated helpers anywhere that can reference the exception type:

```csharp
OrderValidationException.ThrowIfNull(order);
OrderValidationException.ThrowIfNullOrWhiteSpace(customerId);
OrderValidationException.ThrowIfLessThan(quantity, 1);
OrderValidationException.ThrowIfOutOfRange(priority, 1, 5);
```

When a guard fails, the generated method throws `OrderValidationException`.

## Generated Helpers

The generator currently emits:

- `ThrowIf(bool condition, string? message = null)`
- `ThrowIfNull(object? value, string? paramName = null)`
- `ThrowIfNullOrEmpty(string? value, string? paramName = null)`
- `ThrowIfNullOrWhiteSpace(string? value, string? paramName = null)`
- `ThrowIfEqual<T>(T value, T disallowedValue, string? paramName = null)`
- `ThrowIfNotEqual<T>(T value, T expectedValue, string? paramName = null)`
- `ThrowIfLessThan<T>(T value, T minimum, string? paramName = null)`
- `ThrowIfLessThanOrEqual<T>(T value, T minimum, string? paramName = null)`
- `ThrowIfGreaterThan<T>(T value, T maximum, string? paramName = null)`
- `ThrowIfGreaterThanOrEqual<T>(T value, T maximum, string? paramName = null)`
- `ThrowIfOutOfRange<T>(T value, T minimum, T maximum, string? paramName = null)`
- `ThrowIfOutOfRange<TEnum>(TEnum value, string? paramName = null)`

Comparison and numeric range helpers require values that implement
`IComparable<T>`. The enum overload validates that the supplied enum value is
defined.

## Exception Requirements

Annotated exception types must:

- Be `partial`
- Inherit from `System.Exception`
- Be non-generic
- Expose one of these public constructors:
    - `ExceptionType()`
    - `ExceptionType(string? message)`
    - `ExceptionType(string? message, Exception? innerException)`

If the exception is nested inside another type, every containing type must also
be `partial` so generated source can extend the nested class correctly.

Source generators run per compilation. If an exception type lives in another
project or assembly, that project must reference the generator analyzer so the
helper methods are emitted into the assembly that owns the exception type.

## Sample

The sample project demonstrates an annotated `OrderValidationException` and
calls several generated helpers:

```bash
dotnet run --project samples/SecureHive.Throw.Sample/SecureHive.Throw.Sample.csproj
```

Generated files are emitted under the sample project's `obj/Generated`
directory when compiler-generated files are enabled.

## Building

Requires the .NET SDK version pinned in `global.json`.

```bash
make build
make test
make check   # all checks to run before a pull request
```

## Contributing

See [CONTRIBUTING.md](CONTRIBUTING.md).

## License

This project is licensed under the [MIT License](LICENSE).
