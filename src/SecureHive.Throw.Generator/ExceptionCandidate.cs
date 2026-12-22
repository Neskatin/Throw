using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace SecureHive.Throw;

public sealed partial class ThrowHelpersGenerator
{
    private readonly struct ExceptionCandidate
    {
        public ExceptionCandidate(INamedTypeSymbol typeSymbol, ClassDeclarationSyntax declaration)
        {
            TypeSymbol = typeSymbol;
            Declaration = declaration;
        }

        public INamedTypeSymbol TypeSymbol { get; }

        public ClassDeclarationSyntax Declaration { get; }
    }
}
