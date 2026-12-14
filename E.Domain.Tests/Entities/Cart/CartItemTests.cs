using E.Domain.Entites;
using FluentAssertions;

namespace E.Domain.Tests.Entities.Cart;

public class CartItemTests
{
    [Fact]
    public void Constructor_WithValidData_ShouldCreateCartItem()
    {
        var item = new CartItem(7, 3);

        item.ProductId.Should().Be(7);
        item.Quantity.Should().Be(3);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(-1, 1)]
    public void Constructor_WithInvalidProductId_ShouldThrow(int productId, int quantity)
    {
        var act = () => new CartItem(productId, quantity);

        act.Should().Throw<ArgumentException>().Which.ParamName.Should().Be("productId");
    }

    [Theory]
    [InlineData(1, 0)]
    [InlineData(1, -1)]
    public void Constructor_WithInvalidQuantity_ShouldThrow(int productId, int quantity)
    {
        var act = () => new CartItem(productId, quantity);

        act.Should().Throw<ArgumentException>().Which.ParamName.Should().Be("quantity");
    }
}
