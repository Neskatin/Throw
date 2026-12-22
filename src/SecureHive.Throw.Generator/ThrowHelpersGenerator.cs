using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace SecureHive.Throw;

[Generator(LanguageNames.CSharp)]
public sealed partial class ThrowHelpersGenerator : IIncrementalGenerator
{
    private const string GenerateThrowHelpersAttributeFullName = "SecureHive.Throw.GenerateThrowHelpersAttribute";

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var sourceExceptionTypes = context.SyntaxProvider.ForAttributeWithMetadataName(
                GenerateThrowHelpersAttributeFullName,
                static (node, _) => node is ClassDeclarationSyntax,
                static (context, _) => GetCandidate(context))
            .Where(static candidate => candidate is not null)
            .Select(static (candidate, _) => candidate!.Value);

        context.RegisterSourceOutput(sourceExceptionTypes, static (context, candidate) => Execute(context, candidate));
    }

    private static ExceptionCandidate? GetCandidate(GeneratorAttributeSyntaxContext context)
    {
        var typeSymbol = (INamedTypeSymbol)context.TargetSymbol;
        if (!typeSymbol.Locations.Any(static location => location.IsInSource))
        {
            return null;
        }

        return new ExceptionCandidate(typeSymbol, (ClassDeclarationSyntax)context.TargetNode);
    }

    private static void Execute(SourceProductionContext context, ExceptionCandidate candidate)
    {
        var validationResult = Validate(candidate);

        if (validationResult.Diagnostic is not null)
        {
            context.ReportDiagnostic(validationResult.Diagnostic);
            return;
        }

        var constructor = SelectConstructor(candidate.TypeSymbol);
        if (constructor is null)
        {
            Report(context, Diagnostics.MissingConstructor, candidate.Declaration.Identifier.GetLocation(), candidate.TypeSymbol.Name);
            return;
        }

        var source = GenerateSource(candidate.TypeSymbol, validationResult.ContainingTypes, constructor.Value);
        context.AddSource($"{GetHintName(candidate.TypeSymbol)}.ThrowHelpers.g.cs", SourceText.From(source, Encoding.UTF8));
    }

    private static void Report(SourceProductionContext context, DiagnosticDescriptor descriptor, Location location, params object[] args) => context.ReportDiagnostic(Diagnostic.Create(descriptor, location, args));

    private static bool IsSystemException(ITypeSymbol typeSymbol) => typeSymbol.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat) == "global::System.Exception";
}
