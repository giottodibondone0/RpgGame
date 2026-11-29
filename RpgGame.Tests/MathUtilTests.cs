using RpgGame.Utils;
using Xunit;

public class MathUtilTests
{
    [Theory]                     
    [InlineData(46.5, 47)]
    [InlineData(87.5, 88)]
    [InlineData(34.7, 35)]
    [InlineData(5.0, 5)]
    public void RoundHalfUp_ReturnsExpected(double input, int expected)
    {
        Assert.Equal(expected, MathUtil.RoundHalfUp(input));
    }
}