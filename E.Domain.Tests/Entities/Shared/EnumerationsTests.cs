using E.Domain.Entites;
using FluentAssertions;

namespace E.Domain.Tests.Entities.Shared;

public class EnumerationsTests
{
    [Theory]
    [InlineData(OrderStatus.Pending, 1)]
    [InlineData(OrderStatus.Confirmed, 2)]
    [InlineData(OrderStatus.Processing, 3)]
    [InlineData(OrderStatus.Shipped, 4)]
    [InlineData(OrderStatus.Delivered, 5)]
    [InlineData(OrderStatus.Cancelled, 6)]
    public void OrderStatus_ShouldHaveExpectedValues(OrderStatus status, int value)
    {
        ((int)status).Should().Be(value);
    }

    [Theory]
    [InlineData(SocialPlatform.Facebook, 1)]
    [InlineData(SocialPlatform.Instagram, 2)]
    [InlineData(SocialPlatform.WhatsApp, 3)]
    [InlineData(SocialPlatform.TikTok, 4)]
    [InlineData(SocialPlatform.YouTube, 5)]
    [InlineData(SocialPlatform.Telegram, 6)]
    public void SocialPlatform_ShouldHaveExpectedValues(SocialPlatform platform, int value)
    {
        ((int)platform).Should().Be(value);
    }
}
