using Xunit;

namespace EduSphere.Tests;

public class UnitTest1
{
    [Fact]
    public void TestingEnvironment_ShouldWork()
    {
        // Arrange
        int firstNumber = 5;
        int secondNumber = 10;
        int expected = 15;

        // Act
        int actual = firstNumber + secondNumber;

        // Assert
        Assert.Equal(expected, actual);
    }
}