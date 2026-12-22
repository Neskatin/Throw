using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace SecureHive.Throw;

public sealed partial class ThrowHelpersGenerator
{
    private static ValidationResult Validate(ExceptionCandidate candidate)
    {
        var typeSymbol = candidate.TypeSymbol;

        if (!IsPartial(candidate.Declaration))
        {
            return ValidationResult.Failure(Diagnostics.MustBePartial, candidate.Declaration.Identifier.GetLocation(), typeSymbol.Name);
        }

        if (typeSymbol.TypeParameters.Length > 0)
        {
            return ValidationResult.Failure(Diagnostics.GenericExceptionsNotSupported, candidate.Declaration.Identifier.GetLocation(), typeSymbol.Name);
        }

        if (!InheritsFromException(typeSymbol))
        {
            return ValidationResult.Failure(Diagnostics.MustInheritException, candidate.Declaration.Identifier.GetLocation(), typeSymbol.Name);
        }

        var containingTypes = GetContainingTypes(typeSymbol);
        foreach (var containingType in containingTypes)
        {
            if (!IsPartial(containingType))
            {
                return ValidationResult.Failure(
                    Diagnostics.ContainingTypeMustBePartial,
                    candidate.Declaration.Identifier.GetLocation(),
                    containingType.Identifier.Text,
                    typeSymbol.Name);
            }
        }

        return ValidationResult.Success(containingTypes);
    }

    private static bool IsPartial(TypeDeclarationSyntax declaration) => declaration.Modifiers.Any(static modifier => modifier.IsKind(SyntaxKind.PartialKeyword));

    private static bool InheritsFromException(INamedTypeSymbol typeSymbol)
    {
        for (var current = typeSymbol.BaseType; current is not null; current = current.BaseType)
        {
            if (IsSystemException(current))
            {
                return true;
            }
        }

        return false;
    }

    private static ImmutableArray<TypeDeclarationSyntax> GetContainingTypes(INamedTypeSymbol typeSymbol)
    {
        var builder = ImmutableArray.CreateBuilder<TypeDeclarationSyntax>();

        for (var current = typeSymbol.ContainingType; current is not null; current = current.ContainingType)
        {
            var declaration = current.DeclaringSyntaxReferences
                .Select(static syntaxReference => syntaxReference.GetSyntax())
                .OfType<TypeDeclarationSyntax>()
                .FirstOrDefault();

            if (declaration is not null)
            {
                builder.Add(declaration);
            }
        }

        builder.Reverse();
        return builder.ToImmutable();
    }

    private readonly struct ValidationResult
    {
        private ValidationResult(ImmutableArray<TypeDeclarationSyntax> containingTypes, Diagnostic? diagnostic)
        {
            ContainingTypes = containingTypes;
            Diagnostic = diagnostic;
        }

        public ImmutableArray<TypeDeclarationSyntax> ContainingTypes { get; }

        public Diagnostic? Diagnostic { get; }

        public static ValidationResult Success(ImmutableArray<TypeDeclarationSyntax> containingTypes) => new(containingTypes, null);

        public static ValidationResult Failure(DiagnosticDescriptor descriptor, Location location, params object[] args) => new ValidationResult(default, Diagnostic.Create(descriptor, location, args));
    }
}
