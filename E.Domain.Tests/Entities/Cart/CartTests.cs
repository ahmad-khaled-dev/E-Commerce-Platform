using E.Domain.Entites;
using FluentAssertions;

namespace E.Domain.Tests.Entities.Cart;

public class CartTests
{
    [Fact]
    public void Constructor_WithValidCustomerId_ShouldCreateCart()
    {
        var cart = new E.Domain.Entites.Cart(10);

        cart.CustomerId.Should().Be(10);
        cart.Items.Should().BeEmpty();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_WithInvalidCustomerId_ShouldThrow(int customerId)
    {
        var act = () => new E.Domain.Entites.Cart(customerId);

        act.Should().Throw<ArgumentException>().WithMessage("Invalid user ID.*");
    }

    [Fact]
    public void AddItem_WithValidData_ShouldAddItem()
    {
        var cart = new E.Domain.Entites.Cart(10);

        cart.AddItem(5, 2);

        cart.Items.Should().ContainSingle();
        cart.Items.Single().ProductId.Should().Be(5);
        cart.Items.Single().Quantity.Should().Be(2);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(-1, 1)]
    public void AddItem_WithInvalidProductId_ShouldThrow(int productId, int quantity)
    {
        var cart = new E.Domain.Entites.Cart(10);

        var act = () => cart.AddItem(productId, quantity);

        act.Should().Throw<ArgumentException>().WithMessage("Ivalid Product Id *");
    }

    [Theory]
    [InlineData(1, 0)]
    [InlineData(1, -1)]
    public void AddItem_WithInvalidQuantity_ShouldThrow(int productId, int quantity)
    {
        var cart = new E.Domain.Entites.Cart(10);

        var act = () => cart.AddItem(productId, quantity);

        act.Should().Throw<ArgumentException>().WithMessage("Quantity must be greater than zero.*");
    }

    [Fact]
    public void AddItem_WithDuplicateProduct_ShouldIncreaseExistingQuantity()
    {
        var cart = new E.Domain.Entites.Cart(10);
        cart.AddItem(5, 2);

        cart.AddItem(5, 3);

        cart.Items.Should().ContainSingle();
        cart.Items.Single().Quantity.Should().Be(5);
    }

    [Fact]
    public void RemoveItem_WithExistingProduct_ShouldRemoveIt()
    {
        var cart = new E.Domain.Entites.Cart(10);
        cart.AddItem(5, 2);

        cart.RemoveItem(5);

        cart.Items.Should().BeEmpty();
    }

    [Fact]
    public void RemoveItem_WithMissingProduct_ShouldThrow()
    {
        var cart = new E.Domain.Entites.Cart(10);

        var act = () => cart.RemoveItem(5);

        act.Should().Throw<InvalidOperationException>().WithMessage("Product does not exist in the cart.*");
    }

    [Fact]
    public void IncreaseItemQuantity_WithExistingItem_ShouldIncreaseQuantity()
    {
        var cart = new E.Domain.Entites.Cart(10);
        cart.AddItem(5, 2);

        cart.IncreaseItemQuantity(5, 3);

        cart.Items.Single().Quantity.Should().Be(5);
    }

    [Fact]
    public void DecreaseItemQuantity_WithRemainingQuantity_ShouldDecreaseQuantity()
    {
        var cart = new E.Domain.Entites.Cart(10);
        cart.AddItem(5, 5);

        cart.DecreaseItemQuantity(5, 2);

        cart.Items.Single().Quantity.Should().Be(3);
    }

    [Fact]
    public void DecreaseItemQuantity_ToZero_ShouldThrowAndPreserveQuantity()
    {
        var cart = new E.Domain.Entites.Cart(10);
        cart.AddItem(5, 2);

        var act = () => cart.DecreaseItemQuantity(5, 2);

        act.Should().Throw<InvalidOperationException>().WithMessage("Quantity cannot become zero or negative.*");
        cart.Items.Single().Quantity.Should().Be(2);
    }

    [Fact]
    public void IncreaseOrDecrease_WithMissingProduct_ShouldThrow()
    {
        var cart = new E.Domain.Entites.Cart(10);

        var increaseAct = () => cart.IncreaseItemQuantity(5, 1);
        var decreaseAct = () => cart.DecreaseItemQuantity(5, 1);

        increaseAct.Should().Throw<InvalidOperationException>().WithMessage("Product does not exist in the cart.*");
        decreaseAct.Should().Throw<InvalidOperationException>().WithMessage("Product does not exist in the cart.*");
    }
}
