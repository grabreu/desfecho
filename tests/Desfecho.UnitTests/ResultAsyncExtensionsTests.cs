using Shouldly;

namespace Desfecho.UnitTests;

public class ResultAsyncExtensionsTests
{
    [Fact]
    public async Task MapTransformsTheValueOfATaskOfASuccessfulResult()
    {
        // Arrange
        var result = Task.FromResult<Result<string>>("value");

        // Act
        var mapped = await result.Map(value => value.Length);

        // Assert
        mapped.Value.ShouldBe(5);
    }

    [Fact]
    public async Task MapDoesNotCallTheMapperForATaskOfAnErrorResult()
    {
        // Arrange
        var result = Task.FromResult<Result<string>>(Result.NotFound("Todo item was not found."));
        var called = false;

        // Act
        var mapped = await result.Map(value =>
        {
            called = true;
            return value.Length;
        });

        // Assert
        called.ShouldBeFalse();
        mapped.Error.ShouldBe(Result.NotFound("Todo item was not found."));
    }

    [Fact]
    public async Task MapTransformsTheValueOfAValueTaskOfASuccessfulResult()
    {
        // Arrange
        var result = ValueTask.FromResult<Result<string>>("value");

        // Act
        var mapped = await result.Map(value => value.Length);

        // Assert
        mapped.Value.ShouldBe(5);
    }

    [Fact]
    public async Task MapDoesNotCallTheMapperForAValueTaskOfAnErrorResult()
    {
        // Arrange
        var result = ValueTask.FromResult<Result<string>>(Result.NotFound("Todo item was not found."));
        var called = false;

        // Act
        var mapped = await result.Map(value =>
        {
            called = true;
            return value.Length;
        });

        // Assert
        called.ShouldBeFalse();
        mapped.Error.ShouldBe(Result.NotFound("Todo item was not found."));
    }
}
