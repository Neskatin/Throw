# Change Log - SecureHive.Throw

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](http://keepachangelog.com/)
and this project adheres to [Semantic Versioning](http://semver.org/).

## [Unreleased]

## [2.0.0] - 2026-12-27

### Added

- `SecureHive.Throw` is now marked as compatible with trimming and Native AOT.

### Changed

- **Breaking:** `SecureHive.Throw` now targets .NET 11 instead of .NET Standard 2.0.
- `SecureHive.Throw` now includes the source generator, so a single package reference is enough.

### Removed

- **Breaking:** The separate `SecureHive.Throw.Generator` package is no longer published. Remove its reference when upgrading.

## [1.0.0] - 2026-12-22

### Added

- Initial release of `SecureHive.Throw`, including the `[GenerateThrowHelpers]` attribute for marking custom exception types.
- Initial release of `SecureHive.Throw.Generator`, a Roslyn incremental source generator packaged as an analyzer.
- Generated guard-style helper methods on annotated exception classes:
  - `ThrowIf`
  - `ThrowIfNull`
  - `ThrowIfNullOrEmpty`
  - `ThrowIfNullOrWhiteSpace`
  - `ThrowIfEqual`
  - `ThrowIfNotEqual`
  - `ThrowIfLessThan`
  - `ThrowIfLessThanOrEqual`
  - `ThrowIfGreaterThan`
  - `ThrowIfGreaterThanOrEqual`
  - `ThrowIfOutOfRange` for comparable values
  - `ThrowIfOutOfRange` for enum values
- Support for generated helpers on non-generic `partial` exception classes that expose a public parameterless, message, or message and inner-exception constructor.
- Support for nested exception classes when all containing types are also `partial`.
- Analyzer diagnostics for unsupported annotated types, including non-partial classes, non-exception classes, missing supported constructors, generic exception classes, and non-partial containing types.
- Sample project demonstrating generated throw helpers with a custom `OrderValidationException`.
- Unit test coverage for generated helper behavior.

### Changed

- Moved the repository to GitHub and the packages to GitHub Packages.
