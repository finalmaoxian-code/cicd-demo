namespace Demo.Tests;
using Xunit;

public class UnitTest1
{
    [Fact]
    public void PositiveAmount_ShouldBeValid()
    {
        Assert.True(PaymentRules.IsValidAmount(100));
    }

    [Fact]
    public void ZeroAmount_ShouldBeInvalid()
    {
        Assert.False(PaymentRules.IsValidAmount(0));
    }

    [Fact]
    public void NegativeAmount_ShouldBeInvalid()
    {
        Assert.False(PaymentRules.IsValidAmount(-100));
    }
}
