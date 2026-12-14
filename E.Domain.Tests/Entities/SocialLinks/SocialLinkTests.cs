using E.Domain.Entites;
using FluentAssertions;

namespace E.Domain.Tests.Entities.SocialLinks;

public class SocialLinkTests
{
    [Fact]
    public void Constructor_WithValidData_ShouldCreateActiveLink()
    {
        var link = new SocialLink(SocialPlatform.Facebook, " https://facebook.com/store ", 3);

        link.Platform.Should().Be(SocialPlatform.Facebook);
        link.Url.Should().Be("https://facebook.com/store");
        link.DisplayOrder.Should().Be(3);
        link.IsActive.Should().BeTrue();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Constructor_WithInvalidUrl_ShouldThrow(string? url)
    {
        var act = () => new SocialLink(SocialPlatform.Facebook, url!);

        act.Should().Throw<ArgumentException>().WithMessage("URL is required.*");
    }

    [Fact]
    public void Constructor_WithNegativeDisplayOrder_ShouldThrow()
    {
        var act = () => new SocialLink(SocialPlatform.Facebook, "https://facebook.com", -1);

        act.Should().Throw<ArgumentException>().WithMessage("Display order cannot be negative.*");
    }

    [Fact]
    public void UpdateUrl_WithValidUrl_ShouldTrimAndUpdate()
    {
        var link = new SocialLink(SocialPlatform.Instagram, "https://old.example");

        link.UpdateUrl(" https://instagram.com/store ");

        link.Url.Should().Be("https://instagram.com/store");
        link.UpdatedAt.Should().NotBeNull();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void UpdateUrl_WithInvalidUrl_ShouldThrow(string? url)
    {
        var link = new SocialLink(SocialPlatform.Instagram, "https://old.example");

        var act = () => link.UpdateUrl(url!);

        act.Should().Throw<ArgumentException>().WithMessage("URL is required.*");
    }

    [Fact]
    public void ChangeDisplayOrder_WithValidOrder_ShouldUpdate()
    {
        var link = new SocialLink(SocialPlatform.Telegram, "https://telegram.example", 5);

        link.ChangeDisplayOrder(1);

        link.DisplayOrder.Should().Be(1);
        link.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public void ChangeDisplayOrder_WithNegativeOrder_ShouldThrow()
    {
        var link = new SocialLink(SocialPlatform.Telegram, "https://telegram.example");

        var act = () => link.ChangeDisplayOrder(-1);

        act.Should().Throw<ArgumentException>().WithMessage("Display order cannot be negative.*");
    }

    [Fact]
    public void ActivateAndDeactivate_ShouldUpdateActiveState()
    {
        var link = new SocialLink(SocialPlatform.YouTube, "https://youtube.example");

        link.Deactivate();
        link.IsActive.Should().BeFalse();

        link.Activate();
        link.IsActive.Should().BeTrue();
    }
}
