namespace Geaux.GuardClauses.Tests;

public class ComparisonGuardTests
{
    private readonly IGuardClause _guard = Guard.Against;

    [Fact] public void LessThan_ShouldThrow_WhenTooSmall() => Assert.Throws<ArgumentOutOfRangeException>(() => _guard.LessThan(2, 5));
    [Fact] public void LessThan_ShouldReturn_WhenValid() => Assert.Equal(5, _guard.LessThan(5, 5));

    [Fact] public void GreaterThan_ShouldThrow_WhenTooLarge() => Assert.Throws<ArgumentOutOfRangeException>(() => _guard.GreaterThan(10, 5));
    [Fact] public void GreaterThan_ShouldReturn_WhenValid() => Assert.Equal(5, _guard.GreaterThan(5, 5));

    [Fact] public void OutOfRange_ShouldThrow_WhenOutsideRange() => Assert.Throws<ArgumentOutOfRangeException>(() => _guard.OutOfRange(10, 1, 5));
    [Fact] public void OutOfRange_ShouldReturn_WhenInsideRange() => Assert.Equal(3, _guard.OutOfRange(3, 1, 5));
}
