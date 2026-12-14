using E.Domain.Entities;
using FluentAssertions;

namespace E.Domain.Tests.Entities.Categories;

public class CategoryTests
{
    [Fact]
    public void Constructor_WithValidData_ShouldTrimValues()
    {
        var category = new Category(" Phones ", " Mobile devices ", " phones.jpg ", 5);

        category.Name.Should().Be("Phones");
        category.Description.Should().Be("Mobile devices");
        category.ImageUrl.Should().Be("phones.jpg");
        category.ParentId.Should().Be(5);
    }

    [Fact]
    public void Constructor_WithNullOptionalValues_ShouldPreserveNulls()
    {
        var category = new Category("Phones", null, null);

        category.Description.Should().BeNull();
        category.ImageUrl.Should().BeNull();
        category.ParentId.Should().BeNull();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Constructor_WithInvalidName_ShouldThrow(string? name)
    {
        var act = () => new Category(name!);

        act.Should().Throw<ArgumentException>().WithMessage("Category name is required.*");
    }

    [Fact]
    public void Rename_WithValidName_ShouldTrimAndUpdate()
    {
        var category = new Category("Phones");

        category.Rename(" Accessories ");

        category.Name.Should().Be("Accessories");
        category.UpdatedAt.Should().NotBeNull();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Rename_WithInvalidName_ShouldThrow(string? name)
    {
        var category = new Category("Phones");

        var act = () => category.Rename(name!);

        act.Should().Throw<ArgumentException>().WithMessage("Category name is required.*");
    }

    [Fact]
    public void ChangeDescription_WithWhitespace_ShouldSetEmptyString()
    {
        var category = new Category("Phones");

        category.ChangeDescription("   ");

        category.Description.Should().BeEmpty();
    }

    [Fact]
    public void ChangeDescription_WithNull_ShouldSetNull()
    {
        var category = new Category("Phones", "Description");

        category.ChangeDescription(null);

        category.Description.Should().BeNull();
    }

    [Fact]
    public void ChangeImage_WithValidUrl_ShouldTrimAndUpdate()
    {
        var category = new Category("Phones");

        category.ChangeImage(" image.jpg ");

        category.ImageUrl.Should().Be("image.jpg");
        category.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public void MoveToParent_WithValidParent_ShouldUpdateParent()
    {
        var category = new Category("Phones");

        category.MoveToParent(10);

        category.ParentId.Should().Be(10);
        category.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public void MoveToParent_WithNull_ShouldMakeRootCategory()
    {
        var category = new Category("Phones", parentId: 10);

        category.MoveToParent(null);

        category.ParentId.Should().BeNull();
    }

    [Fact]
    public void MoveToParent_WhenParentIsSelf_ShouldThrow()
    {
        var category = new Category("Phones");

        var act = () => category.MoveToParent(category.Id);

        act.Should().Throw<InvalidOperationException>().WithMessage("A category cannot be its own parent.*");
    }
}
