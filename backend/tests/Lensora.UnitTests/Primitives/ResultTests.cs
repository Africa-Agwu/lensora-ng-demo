using FluentAssertions;
using Lensora.SharedKernel.Primitives;
using Xunit;

namespace Lensora.UnitTests.Primitives;

public class ResultTests
{
    [Fact]
    public void Success_ShouldCreateSuccessfulResult()
    {
        var result = Result.Success();

        result.IsSuccess.Should().BeTrue();
        result.IsFailure.Should().BeFalse();
        result.Error.Should().Be(Error.None);
    }

    [Fact]
    public void Failure_ShouldCreateFailureResult()
    {
        var error = Error.Validation("Booking.InvalidDate", "Shoot date must be in the future.");
        var result = Result.Failure(error);

        result.IsSuccess.Should().BeFalse();
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(error);
    }

    [Fact]
    public void GenericSuccess_ShouldContainValue()
    {
        var result = Result.Success(42);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(42);
    }

    [Fact]
    public void GenericFailure_AccessingValue_ShouldThrowInvalidOperationException()
    {
        var error = Error.NotFound("Studio.NotFound", "The studio does not exist.");
        var result = Result.Failure<string>(error);

        result.IsFailure.Should().BeTrue();
        var act = () => result.Value;

        act.Should().Throw<InvalidOperationException>();
    }
}
