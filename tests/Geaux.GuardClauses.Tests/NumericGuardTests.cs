namespace Geaux.GuardClauses.Tests;

public class NumericGuardTests
{
    private readonly IGuardClause _guard = Guard.Against;

    [Fact] public void Zero_ShouldThrow_WhenZero() => Assert.Throws<ArgumentOutOfRangeException>(() => _guard.Zero(0));
    [Fact] public void Zero_ShouldReturn_WhenNonZero() => Assert.Equal(5, _guard.Zero(5));

    [Fact] public void Negative_ShouldThrow_WhenNegative() => Assert.Throws<ArgumentOutOfRangeException>(() => _guard.Negative(-1));
    [Fact] public void Negative_ShouldReturn_WhenPositive() => Assert.Equal(10, _guard.Negative(10));
}
