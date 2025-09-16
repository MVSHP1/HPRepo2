using OrderSummary.Domain.Entities;
using Xunit;

namespace OrderSummary.UnitTests;

public class OrderSummaryDomainTests
{
    [Fact]
    public void CanCreateOrderSummary()
    {
        var summary = new OrderSummary
        {
            OrderId = Guid.NewGuid(),
            LineCount = 2,
            Total = 49.50m,
            Currency = "USD"
        };

        Assert.Equal(2, summary.LineCount);
        Assert.Equal(49.50m, summary.Total);
        Assert.Equal("USD", summary.Currency);
    }
}