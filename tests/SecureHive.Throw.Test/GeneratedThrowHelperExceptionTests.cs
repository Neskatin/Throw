namespace SecureHive.Throw.Test;

public sealed partial class GeneratedThrowHelperExceptionTests
{
    [Fact]
    public void ThrowIf_ConditionIsTrue_ThrowsException()
    {
        // Arrange
        const string Message = "The order cannot be submitted.";

        // Act
        var passingException = Record.Exception(() => GeneratedThrowHelperException.ThrowIf(false));
        var failingException = Assert.Throws<GeneratedThrowHelperException>(() => GeneratedThrowHelperException.ThrowIf(true, Message));

        // Assert
        Assert.Null(passingException);
        Assert.Equal(Message, failingException.Message);
    }

    [Fact]
    public void ThrowIfNull_ValueIsNull_ThrowsException()
    {
        // Arrange
        var value = new object();
        var nullValue = (object?)null;

        // Act
        var passingException = Record.Exception(() => GeneratedThrowHelperException.ThrowIfNull(value));
        var failingException = Record.Exception(() => GeneratedThrowHelperException.ThrowIfNull(nullValue));

        // Assert
        Assert.Null(passingException);
        Assert.IsType<GeneratedThrowHelperException>(failingException);
    }

    [Fact]
    public void ThrowIfNullOrEmpty_ValueIsNullOrEmpty_ThrowsException()
    {
        // Arrange
        var nullString = (string?)null;
        const string EmptyString = "";

        // Act
        var passingException = Record.Exception(() => GeneratedThrowHelperException.ThrowIfNullOrEmpty("value"));
        var nullException = Record.Exception(() => GeneratedThrowHelperException.ThrowIfNullOrEmpty(nullString));
        var emptyException = Record.Exception(() => GeneratedThrowHelperException.ThrowIfNullOrEmpty(EmptyString));

        // Assert
        Assert.Null(passingException);
        Assert.IsType<GeneratedThrowHelperException>(nullException);
        Assert.IsType<GeneratedThrowHelperException>(emptyException);
    }

    [Fact]
    public void ThrowIfNullOrWhiteSpace_ValueIsNullEmptyOrWhiteSpace_ThrowsException()
    {
        // Arrange
        var nullString = (string?)null;
        const string EmptyString = "";
        const string WhiteSpaceString = "   ";

        // Act
        var passingException = Record.Exception(() => GeneratedThrowHelperException.ThrowIfNullOrWhiteSpace("value"));
        var nullException = Record.Exception(() => GeneratedThrowHelperException.ThrowIfNullOrWhiteSpace(nullString));
        var emptyException = Record.Exception(() => GeneratedThrowHelperException.ThrowIfNullOrWhiteSpace(EmptyString));
        var whiteSpaceException = Record.Exception(() => GeneratedThrowHelperException.ThrowIfNullOrWhiteSpace(WhiteSpaceString));

        // Assert
        Assert.Null(passingException);
        Assert.IsType<GeneratedThrowHelperException>(nullException);
        Assert.IsType<GeneratedThrowHelperException>(emptyException);
        Assert.IsType<GeneratedThrowHelperException>(whiteSpaceException);
    }

    [Fact]
    public void ThrowIfEqual_ValuesAreEqual_ThrowsException()
    {
        // Arrange
        const int Value = 5;

        // Act
        var passingException = Record.Exception(() => GeneratedThrowHelperException.ThrowIfEqual(Value, 6));
        var failingException = Record.Exception(() => GeneratedThrowHelperException.ThrowIfEqual(Value, Value));

        // Assert
        Assert.Null(passingException);
        Assert.IsType<GeneratedThrowHelperException>(failingException);
    }

    [Fact]
    public void ThrowIfNotEqual_ValuesAreNotEqual_ThrowsException()
    {
        // Arrange
        const int Value = 5;

        // Act
        var passingException = Record.Exception(() => GeneratedThrowHelperException.ThrowIfNotEqual(Value, Value));
        var failingException = Record.Exception(() => GeneratedThrowHelperException.ThrowIfNotEqual(Value, 6));

        // Assert
        Assert.Null(passingException);
        Assert.IsType<GeneratedThrowHelperException>(failingException);
    }

    [Fact]
    public void ThrowIfLessThan_ValueIsLessThanMinimum_ThrowsException()
    {
        // Arrange
        const int Minimum = 5;

        // Act
        var equalException = Record.Exception(() => GeneratedThrowHelperException.ThrowIfLessThan(Minimum, Minimum));
        var failingException = Record.Exception(() => GeneratedThrowHelperException.ThrowIfLessThan(4, Minimum));

        // Assert
        Assert.Null(equalException);
        Assert.IsType<GeneratedThrowHelperException>(failingException);
    }

    [Fact]
    public void ThrowIfLessThanOrEqual_ValueIsLessThanOrEqualToMinimum_ThrowsException()
    {
        // Arrange
        const int Minimum = 5;

        // Act
        var passingException = Record.Exception(() => GeneratedThrowHelperException.ThrowIfLessThanOrEqual(6, Minimum));
        var equalException = Record.Exception(() => GeneratedThrowHelperException.ThrowIfLessThanOrEqual(Minimum, Minimum));
        var lessThanException = Record.Exception(() => GeneratedThrowHelperException.ThrowIfLessThanOrEqual(4, Minimum));

        // Assert
        Assert.Null(passingException);
        Assert.IsType<GeneratedThrowHelperException>(equalException);
        Assert.IsType<GeneratedThrowHelperException>(lessThanException);
    }

    [Fact]
    public void ThrowIfGreaterThan_ValueIsGreaterThanMaximum_ThrowsException()
    {
        // Arrange
        const int Maximum = 5;

        // Act
        var equalException = Record.Exception(() => GeneratedThrowHelperException.ThrowIfGreaterThan(Maximum, Maximum));
        var failingException = Record.Exception(() => GeneratedThrowHelperException.ThrowIfGreaterThan(6, Maximum));

        // Assert
        Assert.Null(equalException);
        Assert.IsType<GeneratedThrowHelperException>(failingException);
    }

    [Fact]
    public void ThrowIfGreaterThanOrEqual_ValueIsGreaterThanOrEqualToMaximum_ThrowsException()
    {
        // Arrange
        const int Maximum = 5;

        // Act
        var passingException = Record.Exception(() => GeneratedThrowHelperException.ThrowIfGreaterThanOrEqual(4, Maximum));
        var equalException = Record.Exception(() => GeneratedThrowHelperException.ThrowIfGreaterThanOrEqual(Maximum, Maximum));
        var greaterThanException = Record.Exception(() => GeneratedThrowHelperException.ThrowIfGreaterThanOrEqual(6, Maximum));

        // Assert
        Assert.Null(passingException);
        Assert.IsType<GeneratedThrowHelperException>(equalException);
        Assert.IsType<GeneratedThrowHelperException>(greaterThanException);
    }

    [Fact]
    public void ThrowIfOutOfRange_ValueIsOutsideRangeOrUndefinedEnumValue_ThrowsException()
    {
        // Arrange
        var invalidState = (SampleState)42;

        // Act
        var minimumException = Record.Exception(() => GeneratedThrowHelperException.ThrowIfOutOfRange(5, 5, 10));
        var maximumException = Record.Exception(() => GeneratedThrowHelperException.ThrowIfOutOfRange(10, 5, 10));
        var validEnumException = Record.Exception(() => GeneratedThrowHelperException.ThrowIfOutOfRange(SampleState.Active));
        var belowRangeException = Record.Exception(() => GeneratedThrowHelperException.ThrowIfOutOfRange(4, 5, 10));
        var aboveRangeException = Record.Exception(() => GeneratedThrowHelperException.ThrowIfOutOfRange(11, 5, 10));
        var invalidEnumException = Record.Exception(() => GeneratedThrowHelperException.ThrowIfOutOfRange(invalidState));

        // Assert
        Assert.Null(minimumException);
        Assert.Null(maximumException);
        Assert.Null(validEnumException);
        Assert.IsType<GeneratedThrowHelperException>(belowRangeException);
        Assert.IsType<GeneratedThrowHelperException>(aboveRangeException);
        Assert.IsType<GeneratedThrowHelperException>(invalidEnumException);
    }

    [GenerateThrowHelpers]
    private sealed partial class GeneratedThrowHelperException(string? message, Exception? innerException) : Exception(message, innerException);

    private enum SampleState
    {
        Active = 1,
    }
}
