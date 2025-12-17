namespace Geaux.GuardClauses.Tests
{
    public class FormatGuardTests
    {
        private readonly IGuardClause _guard = Guard.Against;

        [Fact] public void InvalidGuidFormat_ShouldThrow_WhenInvalid() => Assert.Throws<FormatException>(() => _guard.InvalidGuidFormat("not-a-guid"));
        [Fact] public void InvalidGuidFormat_ShouldReturn_WhenValid() => Assert.NotEqual(Guid.Empty, _guard.InvalidGuidFormat(Guid.NewGuid().ToString()));

        [Fact] public void InvalidIntFormat_ShouldThrow_WhenInvalid() => Assert.Throws<FormatException>(() => _guard.InvalidIntFormat("abc"));
        [Fact] public void InvalidIntFormat_ShouldReturn_WhenValid() => Assert.Equal(123, _guard.InvalidIntFormat("123"));
    }

}
