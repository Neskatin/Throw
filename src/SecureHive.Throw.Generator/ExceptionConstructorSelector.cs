using Microsoft.CodeAnalysis;

namespace SecureHive.Throw;

public sealed partial class ThrowHelpersGenerator
{
    private static ConstructorKind? SelectConstructor(INamedTypeSymbol typeSymbol)
    {
        var publicConstructors = typeSymbol.InstanceConstructors
            .Where(static constructor => constructor.DeclaredAccessibility == Accessibility.Public)
            .ToArray();

        if (publicConstructors.Any(IsStringExceptionConstructor))
        {
            return ConstructorKind.StringException;
        }

        if (publicConstructors.Any(IsStringConstructor))
        {
            return ConstructorKind.String;
        }

        if (publicConstructors.Any(static constructor => constructor.Parameters.Length == 0))
        {
            return ConstructorKind.Parameterless;
        }

        return null;
    }

    private static bool IsStringConstructor(IMethodSymbol constructor)
    {
        return constructor.Parameters.Length == 1
            && constructor.Parameters[0].Type.SpecialType == SpecialType.System_String;
    }

    private static bool IsStringExceptionConstructor(IMethodSymbol constructor)
    {
        return constructor.Parameters.Length == 2
            && constructor.Parameters[0].Type.SpecialType == SpecialType.System_String
            && IsSystemException(constructor.Parameters[1].Type);
    }
}
