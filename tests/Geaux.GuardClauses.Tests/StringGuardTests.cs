namespace Geaux.GuardClauses.Tests;

public class StringGuardTests
{
    private readonly IGuardClause _guard = Guard.Against;

    [Fact] public void Empty_ShouldThrow_WhenEmpty() => Assert.Throws<ArgumentException>(() => _guard.Empty(""));
    [Fact] public void Empty_ShouldReturn_WhenNotEmpty() => Assert.Equal("abc", _guard.Empty("abc"));

    [Fact] public void EmptyOrWhiteSpace_ShouldThrow_WhenWhitespace() => Assert.Throws<ArgumentException>(() => _guard.EmptyOrWhiteSpace("   "));
    [Fact] public void EmptyOrWhiteSpace_ShouldReturn_WhenValid() => Assert.Equal("abc", _guard.EmptyOrWhiteSpace("abc"));

    [Fact] public void TooShort_ShouldThrow_WhenShort() => Assert.Throws<ArgumentException>(() => _guard.TooShort("ab", 3));
    [Fact] public void TooLong_ShouldThrow_WhenLong() => Assert.Throws<ArgumentException>(() => _guard.TooLong("abcdef", 3));
}
