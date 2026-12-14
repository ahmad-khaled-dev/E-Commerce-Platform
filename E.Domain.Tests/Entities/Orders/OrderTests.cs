using E.Domain.Entites;
using FluentAssertions;

namespace E.Domain.Tests.Entities.Orders;

public class OrderTests
{
    [Fact]
    public void Constructor_WithValidCustomerId_ShouldCreatePendingOrder()
    {
        var order = new Order(10);

        order.CustomerId.Should().Be(10);
        order.Status.Should().Be(OrderStatus.Pending);
        order.TotalAmount.Should().Be(0m);
        order.OrderItems.Should().BeEmpty();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_WithInvalidCustomerId_ShouldThrow(int customerId)
    {
        var act = () => new Order(customerId);

        act.Should().Throw<ArgumentException>().Which.ParamName.Should().Be("customerId");
    }

    [Fact]
    public void AddItem_ToPendingOrder_ShouldAddItemAndRecalculateTotal()
    {
        var order = new Order(10);

        order.AddItem(5, "Laptop", 100m, 2);

        order.OrderItems.Should().ContainSingle();
        order.TotalAmount.Should().Be(200m);
        order.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public void AddItem_WithDuplicateProduct_ShouldThrow()
    {
        var order = new Order(10);
        order.AddItem(5, "Laptop", 100m, 1);

        var act = () => order.AddItem(5, "Laptop", 100m, 1);

        act.Should().Throw<InvalidOperationException>().WithMessage("Product already exists in the order.*");
    }

    [Fact]
    public void AddItem_WhenOrderIsNotPending_ShouldThrow()
    {
        var order = new Order(10);
        order.AddItem(5, "Laptop", 100m, 1);
        order.Confirm();

        var act = () => order.AddItem(6, "Phone", 50m, 1);

        act.Should().Throw<InvalidOperationException>().WithMessage("Items can only be added to a pending order.*");
    }

    [Theory]
    [InlineData(0, "Laptop", 100, 1)]
    [InlineData(-1, "Laptop", 100, 1)]
    [InlineData(5, "", 100, 1)]
    [InlineData(5, "   ", 100, 1)]
    [InlineData(5, "Laptop", 0, 1)]
    [InlineData(5, "Laptop", -1, 1)]
    [InlineData(5, "Laptop", 100, 0)]
    [InlineData(5, "Laptop", 100, -1)]
    public void AddItem_WithInvalidItemData_ShouldThrow(int productId, string name, decimal price, int quantity)
    {
        var order = new Order(10);

        var act = () => order.AddItem(productId, name, price, quantity);

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Confirm_WithItems_ShouldChangeStatusToConfirmed()
    {
        var order = new Order(10);
        order.AddItem(5, "Laptop", 100m, 1);

        order.Confirm();

        order.Status.Should().Be(OrderStatus.Confirmed);
    }

    [Fact]
    public void Confirm_WithoutItems_ShouldThrow()
    {
        var order = new Order(10);

        var act = () => order.Confirm();

        act.Should().Throw<InvalidOperationException>().WithMessage("An order must contain at least one item.*");
    }

    [Fact]
    public void Confirm_WhenAlreadyConfirmed_ShouldThrow()
    {
        var order = new Order(10);
        order.AddItem(5, "Laptop", 100m, 1);
        order.Confirm();

        var act = () => order.Confirm();

        act.Should().Throw<InvalidOperationException>().WithMessage("Only pending orders can be confirmed.*");
    }

    [Fact]
    public void StartProcessing_FromConfirmed_ShouldChangeStatusToProcessing()
    {
        var order = new Order(10);
        order.AddItem(5, "Laptop", 100m, 1);
        order.Confirm();

        order.StartProcessing();

        order.Status.Should().Be(OrderStatus.Processing);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void StartProcessing_FromInvalidStatus_ShouldThrow(bool confirmed)
    {
        var order = new Order(10);
        if (confirmed)
        {
            order.AddItem(5, "Laptop", 100m, 1);
            order.Confirm();
            order.StartProcessing();
        }

        var act = () => order.StartProcessing();

        act.Should().Throw<InvalidOperationException>().WithMessage("Only confirmed orders can be processed.*");
    }

    [Fact]
    public void Ship_FromProcessing_ShouldChangeStatusToShipped()
    {
        var order = new Order(10);
        order.AddItem(5, "Laptop", 100m, 1);
        order.Confirm();
        order.StartProcessing();

        order.Ship();

        order.Status.Should().Be(OrderStatus.Shipped);
    }

    [Fact]
    public void Ship_FromInvalidStatus_ShouldThrow()
    {
        var order = new Order(10);

        var act = () => order.Ship();

        act.Should().Throw<InvalidOperationException>().WithMessage("Only processing orders can be shipped.*");
    }

    [Fact]
    public void Deliver_FromShipped_ShouldChangeStatusToDelivered()
    {
        var order = new Order(10);
        order.AddItem(5, "Laptop", 100m, 1);
        order.Confirm();
        order.StartProcessing();
        order.Ship();

        order.Deliver();

        order.Status.Should().Be(OrderStatus.Delivered);
    }

    [Fact]
    public void Deliver_FromInvalidStatus_ShouldThrow()
    {
        var order = new Order(10);

        var act = () => order.Deliver();

        act.Should().Throw<InvalidOperationException>().WithMessage("Only shipped orders can be delivered.*");
    }

    [Theory]
    [InlineData(OrderStatus.Pending)]
    [InlineData(OrderStatus.Confirmed)]
    [InlineData(OrderStatus.Processing)]
    public void Cancel_FromCancellableStatus_ShouldChangeStatusToCancelled(OrderStatus status)
    {
        var order = new Order(10);
        order.AddItem(5, "Laptop", 100m, 1);

        if (status == OrderStatus.Confirmed)
            order.Confirm();
        if (status == OrderStatus.Processing)
        {
            order.Confirm();
            order.StartProcessing();
        }

        order.Cancel();

        order.Status.Should().Be(OrderStatus.Cancelled);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Cancel_WhenShippedOrDelivered_ShouldThrow(bool ship)
    {
        var order = new Order(10);
        order.AddItem(5, "Laptop", 100m, 1);
        order.Confirm();
        order.StartProcessing();
        if (ship)
            order.Ship();
        else
        {
            order.Ship();
            order.Deliver();
        }

        var act = () => order.Cancel();

        act.Should().Throw<InvalidOperationException>().WithMessage("This order cannot be cancelled.*");
    }

    [Fact]
    public void Cancel_WhenAlreadyCancelled_ShouldThrow()
    {
        var order = new Order(10);
        order.AddItem(5, "Laptop", 100m, 1);
        order.Cancel();

        var act = () => order.Cancel();

        act.Should().Throw<InvalidOperationException>().WithMessage("Order is already cancelled.*");
    }
}
