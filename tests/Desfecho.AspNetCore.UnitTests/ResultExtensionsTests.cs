using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Shouldly;

namespace Desfecho.AspNetCore.UnitTests;

public class ResultExtensionsTests
{
    [Fact]
    public void ToOkReturnsOkWithTheValueForASuccessfulResult()
    {
        // Arrange
        Result<string> result = "value";

        // Act
        var apiResult = result.ToOk();

        // Assert
        var ok = apiResult.ShouldBeOfType<Ok<string>>();
        ok.StatusCode.ShouldBe(StatusCodes.Status200OK);
        ok.Value.ShouldBe("value");
    }

    [Fact]
    public void ToOkReturnsProblemForAnErrorResult()
    {
        // Arrange
        Result<string> result = Result.NotFound("Todo item was not found.");

        // Act
        var apiResult = result.ToOk();

        // Assert
        var problemDetails = apiResult.ShouldBeOfType<ProblemHttpResult>();
        problemDetails.StatusCode.ShouldBe(StatusCodes.Status404NotFound);
    }

    [Fact]
    public async Task ToOkReturnsOkWithTheValueForATaskOfASuccessfulResult()
    {
        // Arrange
        var result = Task.FromResult<Result<string>>("value");

        // Act
        var apiResult = await result.ToOk();

        // Assert
        apiResult.ShouldBeOfType<Ok<string>>().Value.ShouldBe("value");
    }

    [Fact]
    public void ToCreatedReturnsCreatedWithTheLocationAndValueForASuccessfulResult()
    {
        // Arrange
        Result<string> result = "value";

        // Act
        var apiResult = result.ToCreated(value => $"/items/{value}");

        // Assert
        var created = apiResult.ShouldBeOfType<Created<string>>();
        created.StatusCode.ShouldBe(StatusCodes.Status201Created);
        created.Location.ShouldBe("/items/value");
        created.Value.ShouldBe("value");
    }

    [Fact]
    public void ToCreatedReturnsProblemForAnErrorResult()
    {
        // Arrange
        Result<string> result = Result.Conflict("Todo item already exists.");

        // Act
        var apiResult = result.ToCreated(value => $"/items/{value}");

        // Assert
        var problemDetails = apiResult.ShouldBeOfType<ProblemHttpResult>();
        problemDetails.StatusCode.ShouldBe(StatusCodes.Status409Conflict);
    }

    [Fact]
    public async Task ToCreatedReturnsCreatedForATaskOfASuccessfulResult()
    {
        // Arrange
        var result = Task.FromResult<Result<string>>("value");

        // Act
        var apiResult = await result.ToCreated(value => $"/items/{value}");

        // Assert
        apiResult.ShouldBeOfType<Created<string>>().Location.ShouldBe("/items/value");
    }

    [Fact]
    public void ToNoContentReturnsNoContentForASuccessfulResult()
    {
        // Act
        var apiResult = Result.Success().ToNoContent();

        // Assert
        var noContent = apiResult.ShouldBeOfType<NoContent>();
        noContent.StatusCode.ShouldBe(StatusCodes.Status204NoContent);
    }

    [Fact]
    public void ToNoContentReturnsNoContentForASuccessfulResultOfAValue()
    {
        // Arrange
        Result<string> result = "value";

        // Act
        var apiResult = result.ToNoContent();

        // Assert
        apiResult.ShouldBeOfType<NoContent>();
    }

    [Fact]
    public void ToNoContentReturnsProblemForAnErrorResult()
    {
        // Arrange
        Result result = Result.Invalid("Name", "Name is required.");

        // Act
        var apiResult = result.ToNoContent();

        // Assert
        var problemDetails = apiResult.ShouldBeOfType<ProblemHttpResult>();
        problemDetails.StatusCode.ShouldBe(StatusCodes.Status400BadRequest);
    }

    [Fact]
    public async Task ToNoContentReturnsNoContentForATaskOfAResult()
    {
        // Arrange
        var result = Task.FromResult(Result.Success());

        // Act
        var apiResult = await result.ToNoContent();

        // Assert
        apiResult.ShouldBeOfType<NoContent>();
    }

    [Fact]
    public async Task ToNoContentReturnsNoContentForATaskOfAResultOfAValue()
    {
        // Arrange
        var result = Task.FromResult<Result<string>>("value");

        // Act
        var apiResult = await result.ToNoContent();

        // Assert
        apiResult.ShouldBeOfType<NoContent>();
    }

    [Fact]
    public async Task ToOkReturnsOkWithTheValueForAValueTaskOfASuccessfulResult()
    {
        // Arrange
        var result = ValueTask.FromResult<Result<string>>("value");

        // Act
        var apiResult = await result.ToOk();

        // Assert
        apiResult.ShouldBeOfType<Ok<string>>().Value.ShouldBe("value");
    }

    [Fact]
    public async Task ToOkReturnsProblemForAValueTaskOfAnErrorResult()
    {
        // Arrange
        var result = ValueTask.FromResult<Result<string>>(Result.NotFound("Todo item was not found."));

        // Act
        var apiResult = await result.ToOk();

        // Assert
        apiResult.ShouldBeOfType<ProblemHttpResult>().StatusCode.ShouldBe(StatusCodes.Status404NotFound);
    }

    [Fact]
    public async Task ToCreatedReturnsCreatedForAValueTaskOfASuccessfulResult()
    {
        // Arrange
        var result = ValueTask.FromResult<Result<string>>("value");

        // Act
        var apiResult = await result.ToCreated(value => $"/items/{value}");

        // Assert
        apiResult.ShouldBeOfType<Created<string>>().Location.ShouldBe("/items/value");
    }

    [Fact]
    public async Task ToNoContentReturnsNoContentForAValueTaskOfAResult()
    {
        // Arrange
        var result = ValueTask.FromResult(Result.Success());

        // Act
        var apiResult = await result.ToNoContent();

        // Assert
        apiResult.ShouldBeOfType<NoContent>();
    }

    [Fact]
    public async Task ToNoContentReturnsNoContentForAValueTaskOfAResultOfAValue()
    {
        // Arrange
        var result = ValueTask.FromResult<Result<string>>("value");

        // Act
        var apiResult = await result.ToNoContent();

        // Assert
        apiResult.ShouldBeOfType<NoContent>();
    }

    [Fact]
    public async Task MapThenToOkReturnsOkWithTheMappedValueForAValueTask()
    {
        // Arrange
        var result = ValueTask.FromResult<Result<string>>("value");

        // Act
        var apiResult = await result.Map(value => value.Length).ToOk();

        // Assert
        apiResult.ShouldBeOfType<Ok<int>>().Value.ShouldBe(5);
    }

    [Fact]
    public void ToAcceptedReturnsAcceptedForASuccessfulResult()
    {
        // Act
        var apiResult = Result.Success().ToAccepted();

        // Assert
        var accepted = apiResult.ShouldBeOfType<Accepted>();
        accepted.StatusCode.ShouldBe(StatusCodes.Status202Accepted);
    }

    [Fact]
    public void ToAcceptedReturnsAcceptedForASuccessfulResultOfAValue()
    {
        // Arrange
        Result<string> result = "value";

        // Act
        var apiResult = result.ToAccepted();

        // Assert
        apiResult.ShouldBeOfType<Accepted>();
    }

    [Fact]
    public void ToAcceptedReturnsProblemForAnErrorResult()
    {
        // Arrange
        Result result = Result.Invalid("Name", "Name is required.");

        // Act
        var apiResult = result.ToAccepted();

        // Assert
        var problemDetails = apiResult.ShouldBeOfType<ProblemHttpResult>();
        problemDetails.StatusCode.ShouldBe(StatusCodes.Status400BadRequest);
    }

    [Fact]
    public async Task ToAcceptedReturnsAcceptedForATaskOfAResult()
    {
        // Arrange
        var result = Task.FromResult(Result.Success());

        // Act
        var apiResult = await result.ToAccepted();

        // Assert
        apiResult.ShouldBeOfType<Accepted>();
    }

    [Fact]
    public async Task ToAcceptedReturnsAcceptedForAValueTaskOfAResult()
    {
        // Arrange
        var result = ValueTask.FromResult(Result.Success());

        // Act
        var apiResult = await result.ToAccepted();

        // Assert
        apiResult.ShouldBeOfType<Accepted>();
    }
}
