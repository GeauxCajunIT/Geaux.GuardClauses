namespace Geaux.GuardClauses.Tests
{
    public class ExpressionGuardTests
    {
        private readonly IGuardClause _guard = Guard.Against;

        [Fact]
        public void NullExpression_ShouldThrow_WhenNullInput()
        {
            string? value = null;
            Assert.Throws<ArgumentNullException>(() => _guard.Null(value, () => value));
        }

        [Fact]
        public void NullExpression_ShouldReturn_WhenNotNull()
        {
            string value = "abc";
            Assert.Equal(value, _guard.Null(value, () => value));
        }
    }

}
