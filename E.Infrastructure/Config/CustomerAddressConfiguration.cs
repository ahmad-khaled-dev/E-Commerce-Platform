using E.Domain.Entites.Customers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Metadata.Conventions.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E.Infrastructure.Config
{
    public class CustomerAddressConfiguration : IEntityTypeConfiguration<CustomerAddress>
    {
        public void Configure(EntityTypeBuilder<CustomerAddress> builder)
        {
            builder.ToTable("CustomerAddresses");

            builder.HasKey(a => a.Id);

            builder.Property(a => a.IsDefault)
           .IsRequired();

            builder.Property(a => a.CreatedAt)
                .IsRequired();



            builder.OwnsOne(a => a.Address, address =>
            {
                address.Property(a => a.RecipientName)
                    .IsRequired()
                    .HasMaxLength(150);

                address.Property(a => a.PhoneNumber)
                    .IsRequired()
                    .HasMaxLength(30);

                address.Property(a => a.Country)
                    .IsRequired()
                    .HasMaxLength(100);

                address.Property(a => a.City)
                    .IsRequired()
                    .HasMaxLength(100);

                address.Property(a => a.Street)
                    .IsRequired()
                    .HasMaxLength(200);

                address.Property(a => a.Building)
                    .HasMaxLength(50);

                address.Property(a => a.Apartment)
                    .HasMaxLength(50);

                address.Property(a => a.PostalCode)
                    .HasMaxLength(20);
            });


            builder.Navigation(a => a.Address)
               .IsRequired();
 

        }
    }
}
