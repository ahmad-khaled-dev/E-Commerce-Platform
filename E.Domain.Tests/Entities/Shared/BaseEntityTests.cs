using E.Domain.Entites;
using FluentAssertions;

namespace E.Domain.Tests.Entities.Shared;

public class BaseEntityTests
{
    [Fact]
    public void ConstructedDomainEntity_ShouldInitializeCreatedAtAndLeaveUpdatedAtNull()
    {
        var before = DateTime.UtcNow;

        var brand = new Brand("Samsung");

        brand.CreatedAt.Should().BeOnOrAfter(before);
        brand.CreatedAt.Should().BeOnOrBefore(DateTime.UtcNow);
        brand.UpdatedAt.Should().BeNull();
     
    }

}
