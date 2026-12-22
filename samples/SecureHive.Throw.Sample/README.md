# SecureHive.Throw Sample

Build or run this project to see the generated throw helper methods in action:

```bash
dotnet run --project samples/SecureHive.Throw.Sample/SecureHive.Throw.Sample.csproj
```

The sample emits generated files to:

```text
samples/SecureHive.Throw.Sample/obj/Generated/SecureHive.Throw.Generator/SecureHive.Throw.ThrowHelpersGenerator/
```

`OrderValidationException` is annotated with `[GenerateThrowHelpers]`, and the generator adds methods such as `ThrowIfNull`, `ThrowIfNullOrEmpty`, `ThrowIfNullOrWhiteSpace`, and comparison helpers to the partial exception class.
