namespace Geaux.GuardClauses.Tests;

public enum TestEnum { A = 1, B = 2 }

public class EqualityGuardTests
{
    private readonly IGuardClause _guard = Guard.Against;

    [Fact] public void Equal_ShouldThrow_WhenEqual() => Assert.Throws<ArgumentException>(() => _guard.Equal(5, 5));
    [Fact] public void Equal_ShouldReturn_WhenNotEqual() => Assert.Equal(5, _guard.Equal(5, 6));

    [Fact] public void NotEqual_ShouldThrow_WhenNotEqual() => Assert.Throws<ArgumentException>(() => _guard.NotEqual(5, 6));
    [Fact] public void NotEqual_ShouldReturn_WhenEqual() => Assert.Equal(5, _guard.NotEqual(5, 5));

    [Fact] public void EnumOutOfRange_ShouldThrow_WhenInvalidEnum() => Assert.Throws<ArgumentOutOfRangeException>(() => _guard.EnumOutOfRange<TestEnum>((TestEnum)99));
    [Fact] public void EnumOutOfRange_ShouldReturn_WhenValidEnum() => Assert.Equal(TestEnum.A, _guard.EnumOutOfRange(TestEnum.A));
}
