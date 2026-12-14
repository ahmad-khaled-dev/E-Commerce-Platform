using E.Domain.Entites;
using FluentAssertions;
using InventoryEntity = E.Domain.Entites.Inventory;

namespace E.Domain.Tests.Entities.Inventory;

public class InventoryTests
{
    [Fact]
    public void Constructor_WithValidQuantity_ShouldCreateInventory()
    {
        var inventory = new InventoryEntity(10);

        inventory.Quantity.Should().Be(10);
    }

    [Fact]
    public void Constructor_WithZero_ShouldCreateEmptyInventory()
    {
        var inventory = new InventoryEntity(0);

        inventory.Quantity.Should().Be(0);
    }

    [Fact]
    public void Constructor_WithNegativeQuantity_ShouldThrow()
    {
        var act = () => new InventoryEntity(-1);

        act.Should().Throw<ArgumentException>().WithMessage("Quantity cannot be negative.*");
    }

    [Fact]
    public void Increase_WithPositiveAmount_ShouldIncreaseQuantity()
    {
        var inventory = new InventoryEntity(10);

        inventory.Increase(5);

        inventory.Quantity.Should().Be(15);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Increase_WithNonPositiveAmount_ShouldThrow(int amount)
    {
        var inventory = new InventoryEntity(10);

        var act = () => inventory.Increase(amount);

        act.Should().Throw<ArgumentException>().WithMessage("Amount must be greater than zero.*");
    }

    [Fact]
    public void Decrease_WithAvailableQuantity_ShouldDecreaseAndReturnTrue()
    {
        var inventory = new InventoryEntity(10);

        var result = inventory.Decrease(4);

        result.Should().BeTrue();
        inventory.Quantity.Should().Be(6);
    }

    [Fact]
    public void Decrease_ToZero_ShouldDecreaseAndReturnTrue()
    {
        var inventory = new InventoryEntity(4);

        var result = inventory.Decrease(4);

        result.Should().BeTrue();
        inventory.Quantity.Should().Be(0);
    }

    [Fact]
    public void Decrease_WhenAmountExceedsQuantity_ShouldReturnFalseWithoutChange()
    {
        var inventory = new InventoryEntity(3);

        var result = inventory.Decrease(4);

        result.Should().BeFalse();
        inventory.Quantity.Should().Be(3);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Decrease_WithNonPositiveAmount_ShouldThrow(int amount)
    {
        var inventory = new InventoryEntity(10);

        var act = () => inventory.Decrease(amount);

        act.Should().Throw<ArgumentException>().WithMessage("Amount must be greater than zero.*");
    }
}
