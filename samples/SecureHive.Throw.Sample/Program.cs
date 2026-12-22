using SecureHive.Throw.Sample;

var customerId = "customer-123";
var status = OrderStatus.Received;

OrderValidationException.ThrowIfNull(customerId);
OrderValidationException.ThrowIfNullOrWhiteSpace(customerId);
OrderValidationException.ThrowIfLessThan(customerId.Length, 3);
OrderValidationException.ThrowIfOutOfRange(customerId.Length, 3, 64);
OrderValidationException.ThrowIfOutOfRange(status);

try
{
    OrderValidationException.ThrowIfNullOrEmpty("");
}
catch (OrderValidationException exception)
{
    Console.WriteLine(exception.Message);
}

internal enum OrderStatus
{
    Received = 1,
    Shipped = 2,
}
