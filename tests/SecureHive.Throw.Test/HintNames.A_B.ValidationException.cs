namespace SecureHive.Throw.Test.HintNames.A_B;

[GenerateThrowHelpers]
public sealed partial class ValidationException(string message) : Exception(message);
