using E.Domain.Entites;
using FluentAssertions;

namespace E.Domain.Tests.Entities.Products;

public class ProductTests
{
    [Fact]
    public void Constructor_WithValidData_ShouldCreateAvailableProduct()
    {
        var product = new Product("Laptop", 1500m, 2, 3, "Gaming laptop");

        product.Name.Should().Be("Laptop");
        product.Price.Should().Be(1500m);
        product.CategoryId.Should().Be(2);
        product.BrandId.Should().Be(3);
        product.Description.Should().Be("Gaming laptop");
        product.IsAvailable.Should().BeTrue();
        product.Images.Should().BeEmpty();
        product.Specifications.Should().BeEmpty();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Constructor_WithInvalidName_ShouldThrow(string? name)
    {
        var act = () => new Product(name!, 100m, 1, 1);

        act.Should().Throw<ArgumentException>().WithMessage("Product name is required.*");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100)]
    public void Constructor_WithNonPositivePrice_ShouldThrow(decimal price)
    {
        var act = () => new Product("Laptop", price, 1, 1);

        act.Should().Throw<ArgumentException>().WithMessage("Price must be greater than zero.*");
    }

    [Fact]
    public void ChangePrice_WithPositivePrice_ShouldUpdatePrice()
    {
        var product = new Product("Laptop", 100m, 1, 1);

        product.ChangePrice(175m);

        product.Price.Should().Be(175m);
        product.UpdatedAt.Should().NotBeNull();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void ChangePrice_WithNonPositivePrice_ShouldThrow(decimal price)
    {
        var product = new Product("Laptop", 100m, 1, 1);

        var act = () => product.ChangePrice(price);

        act.Should().Throw<ArgumentException>().WithMessage("Price must be greater than zero.*");
    }

    [Fact]
    public void DisableAndEnable_ShouldUpdateAvailability()
    {
        var product = new Product("Laptop", 100m, 1, 1);

        product.Disable();
        product.IsAvailable.Should().BeFalse();

        product.Enable();
        product.IsAvailable.Should().BeTrue();
    }

    [Fact]
    public void AddImage_WithValidUrl_ShouldAddImage()
    {
        var product = new Product("Laptop", 100m, 1, 1);

        product.AddImage(" laptop.jpg ");

        product.Images.Should().ContainSingle();
        product.Images.Single().ImageUrl.Should().Be("laptop.jpg");
        product.UpdatedAt.Should().NotBeNull();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void AddImage_WithInvalidUrl_ShouldThrow(string? url)
    {
        var product = new Product("Laptop", 100m, 1, 1);

        var act = () => product.AddImage(url!);

        act.Should().Throw<ArgumentException>().WithMessage("Image URL is required.*");
    }

    [Fact]
    public void AddImage_WhenMainImageAdded_ShouldRemoveMainStatusFromPreviousImages()
    {
        var product = new Product("Laptop", 100m, 1, 1);
        product.AddImage("first.jpg", true);

        product.AddImage("second.jpg", true);

        product.Images.Should().HaveCount(2);
        product.Images.Count(image => image.IsMain).Should().Be(1);
        product.Images.Single(image => image.IsMain).ImageUrl.Should().Be("second.jpg");
    }

    [Fact]
    public void SetMainImage_WithUnknownImage_ShouldThrow()
    {
        var product = new Product("Laptop", 100m, 1, 1);

        var act = () => product.SetMainImage(999);

        act.Should().Throw<ArgumentException>().WithMessage("Image not found.*");
    }

    [Fact]
    public void RemoveImage_WithExistingImage_ShouldRemoveIt()
    {
        var product = new Product("Laptop", 100m, 1, 1);
        product.AddImage("laptop.jpg");

        product.RemoveImage(0);

        product.Images.Should().BeEmpty();
    }

    [Fact]
    public void RemoveImage_WithUnknownImage_ShouldThrow()
    {
        var product = new Product("Laptop", 100m, 1, 1);

        var act = () => product.RemoveImage(999);

        act.Should().Throw<ArgumentException>().WithMessage("Image not found.*");
    }
}
