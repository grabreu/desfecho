using Shouldly;

namespace Desfecho.UnitTests;

public class ResultTests
{
    [Fact]
    public void SuccessCreatesASuccessfulResult()
    {
        // Act
        var result = Result.Success();

        // Assert
        result.IsSuccess.ShouldBeTrue();
        result.IsError.ShouldBeFalse();
    }

    [Fact]
    public void FromErrorCreatesAnErrorResult()
    {
        // Act
        Result result = Result.NotFound("Todo item was not found.");

        // Assert
        result.IsSuccess.ShouldBeFalse();
        result.IsError.ShouldBeTrue();
        result.Error.ShouldBe(Result.NotFound("Todo item was not found."));
        result.Errors.ShouldHaveSingleItem();
    }

    [Fact]
    public void FromErrorListCreatesAnErrorResultWithAllTheErrors()
    {
        // Arrange
        var errorList = Result.Invalid(new Dictionary<string, string[]> { ["Name"] = ["Required.", "Too long."] });

        // Act
        Result result = errorList;

        // Assert
        result.Errors.ShouldBe(errorList.Items);
        result.Error.ShouldBe(errorList.Items[0]);
    }

    [Fact]
    public void ErrorsThrowsInvalidOperationForASuccessfulResult()
    {
        // Arrange
        var result = Result.Success();

        // Act & Assert
        Should.Throw<InvalidOperationException>(() => _ = result.Errors)
            .Message.ShouldBe("Result is successful; there are no errors.");
    }

    [Fact]
    public void ErrorThrowsInvalidOperationForASuccessfulResult()
    {
        // Arrange
        var result = Result.Success();

        // Act & Assert
        Should.Throw<InvalidOperationException>(() => _ = result.Error);
    }

    [Fact]
    public void TryGetErrorsReturnsTheErrorsOfAnErrorResult()
    {
        // Arrange
        Result result = Result.Conflict("Already exists.");

        // Act
        var found = result.TryGetErrors(out var errors);

        // Assert
        found.ShouldBeTrue();
        errors.ShouldHaveSingleItem().ShouldBe(Result.Conflict("Already exists."));
    }

    [Fact]
    public void TryGetErrorsReturnsFalseForASuccessfulResult()
    {
        // Act
        var found = Result.Success().TryGetErrors(out var errors);

        // Assert
        found.ShouldBeFalse();
        errors.ShouldBeNull();
    }

    [Fact]
    public void MatchRunsOnSuccessForASuccessfulResult()
    {
        // Act
        var matchResult = Result.Success().Match(() => "success", _ => "error");

        // Assert
        matchResult.ShouldBe("success");
    }

    [Fact]
    public void MatchRunsOnErrorForAnErrorResult()
    {
        // Arrange
        Result result = Result.Forbidden("Access denied.");

        // Act
        var matchResult = result.Match(() => "success", errors => $"error:{errors[0].Description}");

        // Assert
        matchResult.ShouldBe("error:Access denied.");
    }
}
