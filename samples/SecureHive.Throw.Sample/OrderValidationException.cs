namespace SecureHive.Throw.Sample;

[GenerateThrowHelpers]
public partial class OrderValidationException(string? message) : Exception(message);
