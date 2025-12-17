namespace Geaux.GuardClauses.Tests;

public class CollectionGuardTests
{
    private readonly IGuardClause _guard = Guard.Against;

    [Fact] public void NullOrEmptyEnumerable_ShouldThrow_WhenNull() => Assert.Throws<ArgumentNullException>(() => _guard.NullOrEmpty((IEnumerable<int>?)null));
    [Fact] public void NullOrEmptyEnumerable_ShouldThrow_WhenEmpty() => Assert.Throws<ArgumentException>(() => _guard.NullOrEmpty(new List<int>()));
    [Fact] public void NullOrEmptyEnumerable_ShouldReturn_WhenValid() => Assert.Equal(new[] { 1 }, _guard.NullOrEmpty(new[] { 1 }));

    [Fact] public void ExistingKey_ShouldThrow_WhenKeyMissing() => Assert.Throws<KeyNotFoundException>(() => _guard.ExistingKey(new Dictionary<string, int>(), "missing"));
    [Fact] public void ExistingKey_ShouldReturn_WhenKeyExists() => Assert.Equal(42, _guard.ExistingKey(new Dictionary<string, int> { { "id", 42 } }, "id"));
}
