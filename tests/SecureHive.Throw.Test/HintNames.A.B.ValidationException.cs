namespace SecureHive.Throw.Test.HintNames.A.B;

[GenerateThrowHelpers]
public sealed partial class ValidationException(string message) : Exception(message);
