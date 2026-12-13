using E.Domain.Entites;
using E.Domain.Entites.Customers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E.Infrastructure.Config
{
    public class CartConfiguration : IEntityTypeConfiguration<Cart>
    {
        public void Configure(EntityTypeBuilder<Cart> builder)
        {
            builder.HasKey(c => c.Id);

            builder.Property(c => c.CustomerId)
                .IsRequired();


            builder.HasIndex(c => c.CustomerId)
                .IsUnique();

            builder.HasOne<Customer>()
                   .WithOne()
                   .HasForeignKey<Cart>(c => c.CustomerId)
                   .OnDelete(DeleteBehavior.Cascade);


            builder.Navigation(c => c.Items)
                    .HasField("_items")  
                .UsePropertyAccessMode(PropertyAccessMode.Field)
                 ;
        }
         
    }

}
