namespace Geaux.GuardClauses.Tests;

public class DateGuardTests
{
    private readonly IGuardClause _guard = Guard.Against;
    private readonly DateTime now = DateTime.UtcNow;

    [Fact] public void FutureDate_ShouldThrow_WhenFuture() => Assert.Throws<ArgumentOutOfRangeException>(() => _guard.FutureDate(now.AddMinutes(1), utcNowOverride: now));
    [Fact] public void FutureDate_ShouldReturn_WhenPastOrNow() => Assert.Equal(now, _guard.FutureDate(now, utcNowOverride: now));

    [Fact] public void PastDate_ShouldThrow_WhenPast() => Assert.Throws<ArgumentOutOfRangeException>(() => _guard.PastDate(now.AddMinutes(-1), utcNowOverride: now));
    [Fact] public void PastDate_ShouldReturn_WhenFutureOrNow() => Assert.Equal(now, _guard.PastDate(now, utcNowOverride: now));
}
