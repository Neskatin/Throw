using Microsoft.CodeAnalysis;

namespace SecureHive.Throw;

public sealed partial class ThrowHelpersGenerator
{
    private static class Diagnostics
    {
        public static readonly DiagnosticDescriptor MustBePartial = new(
            "SHTH001",
            "Exception class must be partial",
            "Exception class '{0}' must be partial so throw helper methods can be generated",
            "SecureHive.Throw",
            DiagnosticSeverity.Error,
            true);

        public static readonly DiagnosticDescriptor MustInheritException = new(
            "SHTH002",
            "Type must inherit Exception",
            "Type '{0}' must inherit from System.Exception",
            "SecureHive.Throw",
            DiagnosticSeverity.Error,
            true);

        public static readonly DiagnosticDescriptor MissingConstructor = new(
            "SHTH003",
            "Exception class must have a supported constructor",
            "Exception class '{0}' must expose a public parameterless constructor, public string constructor, or public string and Exception constructor",
            "SecureHive.Throw",
            DiagnosticSeverity.Error,
            true);

        public static readonly DiagnosticDescriptor GenericExceptionsNotSupported = new(
            "SHTH004",
            "Generic exception classes are not supported",
            "Exception class '{0}' must not be generic",
            "SecureHive.Throw",
            DiagnosticSeverity.Error,
            true);

        public static readonly DiagnosticDescriptor ContainingTypeMustBePartial = new(
            "SHTH005",
            "Containing type must be partial",
            "Containing type '{0}' must be partial so throw helper methods can be generated for nested exception class '{1}'",
            "SecureHive.Throw",
            DiagnosticSeverity.Error,
            true);
    }
}
