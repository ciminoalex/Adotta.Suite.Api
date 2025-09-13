using Xunit;

namespace ADOTTA.Backend.Tests;

public class BasicTests
{
    [Fact]
    public void BasicTest_ShouldPass()
    {
        // Arrange
        var expected = "Hello World";
        
        // Act
        var actual = "Hello World";
        
        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(1, 2, 3)]
    [InlineData(5, 5, 10)]
    [InlineData(0, 0, 0)]
    public void AddNumbers_ShouldReturnCorrectSum(int a, int b, int expected)
    {
        // Act
        var actual = a + b;
        
        // Assert
        Assert.Equal(expected, actual);
    }
}
