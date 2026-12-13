using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E.Domain.Entites.Customer.Customers
{



     
    public sealed record Address
    {
        public string RecipientName { get; }
        public string PhoneNumber { get; }

        public string Country { get; }
        public string City { get; }
        public string Street { get; }
        public string? Building { get; }

        public string? Apartment { get; }
        public string? PostalCode { get; }

        public Address(
            string recipientName,
            string phoneNumber,
            string country,
            string city,
            string street,
            string? building = null,
            string? apartment = null,
            string? postalCode = null)
        {
            ValidateRequired(recipientName, nameof(recipientName));
            ValidateRequired(phoneNumber, nameof(phoneNumber));
            ValidateRequired(country, nameof(country));
            ValidateRequired(city, nameof(city));
            ValidateRequired(street,nameof(street));

            RecipientName = recipientName.Trim();
            PhoneNumber = phoneNumber.Trim();

            Country = country.Trim();
            City = city.Trim();
            Street = street.Trim();

            Building = NormalizeOptional(building);
            Apartment = NormalizeOptional(apartment);
            PostalCode = NormalizeOptional(postalCode);
        }

        private static void ValidateRequired(
            string value,
            string parameterName)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException(
                    $"{parameterName} cannot be empty.",
                    parameterName);
            }

        }

        private static string? NormalizeOptional(string? value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? null
                : value.Trim();
        }
    }

}
