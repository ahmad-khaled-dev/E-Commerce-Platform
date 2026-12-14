using E.Domain.Entites;
using FluentAssertions;

namespace E.Domain.Tests.Entities.Orders;

public class OrderItemTests
{
    [Fact]
    public void OrderItem_CreatedThroughOrder_ShouldExposeValuesAndCalculatedTotal()
    {
        var order = new Order(10);

        order.AddItem(5, "Laptop", 125.50m, 3);

        var item = order.OrderItems.Single();
        item.ProductId.Should().Be(5);
        item.ProductName.Should().Be("Laptop");
        item.UnitPrice.Should().Be(125.50m);
        item.Quantity.Should().Be(3);
        item.TotalPrice.Should().Be(376.50m);
    }
}
