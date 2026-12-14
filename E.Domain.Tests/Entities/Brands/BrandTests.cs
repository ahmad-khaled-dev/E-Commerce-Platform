using E.Domain.Entites;
using FluentAssertions;

namespace E.Domain.Tests.Entities.Brands;

public class BrandTests
{
    [Fact]
    public void Constructor_WithValidName_ShouldTrimName()
    {
        var brand = new Brand(" Samsung ");

        brand.Name.Should().Be("Samsung");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Constructor_WithInvalidName_ShouldThrow(string? name)
    {
        var act = () => new Brand(name!);

        act.Should().Throw<ArgumentException>().WithMessage("Brand name is required.*");
    }

    [Fact]
    public void Rename_WithValidName_ShouldTrimAndUpdate()
    {
        var brand = new Brand("Samsung");

        brand.Rename(" Apple ");

        brand.Name.Should().Be("Apple");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Rename_WithInvalidName_ShouldThrow(string? name)
    {
        var brand = new Brand("Samsung");

        var act = () => brand.Rename(name!);

        act.Should().Throw<ArgumentException>().WithMessage("Brand name is required.*");
    }
}
