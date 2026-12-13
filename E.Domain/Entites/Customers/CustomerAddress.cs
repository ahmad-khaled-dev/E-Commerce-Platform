


using E.Domain.Common;
using E.Domain.Entites.Customer.Customers;

namespace E.Domain.Entites.Customers
{


     
    public sealed class CustomerAddress : BaseEntity
    {
        public Address Address { get; private set; } = null!;

        public bool IsDefault { get; private set; }

        private CustomerAddress()
        {
        }

        internal CustomerAddress(Address address)
        {
            ArgumentNullException.ThrowIfNull(address);

            Address = address;
        }

        internal void Update(Address newAddress)
        {
            ArgumentNullException.ThrowIfNull(newAddress);

            Address = newAddress;
            UpdatedAt = DateTime.UtcNow;
        }

        internal void SetAsDefault()
        {
            if (IsDefault)
                return;

            IsDefault = true;
            UpdatedAt = DateTime.UtcNow;
        }

        internal void RemoveDefault()
        {
            if (!IsDefault)
                return;

            IsDefault = false;
            UpdatedAt = DateTime.UtcNow;
        }
    }

}
