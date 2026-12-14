using E.Domain.Entites;
using FluentAssertions;

namespace E.Domain.Tests.Entities.Products;

public class ProductImageTests
{
    [Fact]
    public void Constructor_WithValidData_ShouldTrimUrl()
    {
        var image = new ProductImage(" image.jpg ", true);

        image.ImageUrl.Should().Be("image.jpg");
        image.IsMain.Should().BeTrue();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Constructor_WithInvalidUrl_ShouldThrow(string? url)
    {
        var act = () => new ProductImage(url!);

        act.Should().Throw<ArgumentException>().Which.ParamName.Should().Be("imageUrl");
    }

    [Fact]
    public void ChangeImage_WithValidUrl_ShouldTrimAndUpdateUrl()
    {
        var image = new ProductImage("old.jpg");

        image.ChangeImage(" new.jpg ");

        image.ImageUrl.Should().Be("new.jpg");
        image.UpdatedAt.Should().NotBeNull();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void ChangeImage_WithInvalidUrl_ShouldThrow(string? url)
    {
        var image = new ProductImage("old.jpg");

        var act = () => image.ChangeImage(url!);

        act.Should().Throw<ArgumentException>().Which.ParamName.Should().Be("imageUrl");
    }

    [Fact]
    public void SetAsMain_ShouldUpdateMainState()
    {
        var image = new ProductImage("image.jpg");

        image.SetAsMain();

        image.IsMain.Should().BeTrue();
        image.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public void RemoveAsMain_ShouldUpdateMainState()
    {
        var image = new ProductImage("image.jpg", true);

        image.RemoveAsMain();

        image.IsMain.Should().BeFalse();
        image.UpdatedAt.Should().NotBeNull();
    }
}
