using E.Domain.Common;
using E.Domain.Entites.Customer.Customers;





namespace E.Domain.Entites.Customers
{

     
    public class Customer : BaseEntity
    {
        public int UserId { get; private set; }

        public string FirstName { get; private set; } = null!;
        public string LastName { get; private set; } = null!;

        public bool IsActive { get; private set; } = true;

        private readonly List<CustomerAddress> _addresses = new();

        public IReadOnlyCollection<CustomerAddress> Addresses =>
            _addresses.AsReadOnly();

        public CustomerAddress? DefaultAddress =>
            _addresses.FirstOrDefault(address => address.IsDefault);

        private Customer()
        {
        }

        public Customer(int userId, string firstName, string lastName)
        {
            if (userId <= 0)
                throw new ArgumentException(
                    "Invalid user ID.",
                    nameof(userId));

            ValidateName(firstName, nameof(firstName));
            ValidateName(lastName, nameof(lastName));

            UserId = userId;
            FirstName = firstName.Trim();
            LastName = lastName.Trim();
        }

        public void UpdateProfile(string firstName, string lastName)
        {
            EnsureActive();

            ValidateName(firstName, nameof(firstName));
            ValidateName(lastName, nameof(lastName));

            FirstName = firstName.Trim();
            LastName = lastName.Trim();

            UpdatedAt = DateTime.UtcNow;
        }

        public void Deactivate()
        {
            if (!IsActive)
                throw new InvalidOperationException(
                    "Customer is already inactive.");

            IsActive = false;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Activate()
        {
            if (IsActive)
                throw new InvalidOperationException(
                    "Customer is already active.");

            IsActive = true;
            UpdatedAt = DateTime.UtcNow;
        }

        public CustomerAddress AddAddress(Address address)
        {
            EnsureActive();

            ArgumentNullException.ThrowIfNull(address);

            if (_addresses.Any(a => a.Address == address))
                throw new InvalidOperationException(
                    "This address already exists.");

            var customerAddress = new CustomerAddress(address);

            if (_addresses.Count == 0)
                customerAddress.SetAsDefault();

            _addresses.Add(customerAddress);

            UpdatedAt = DateTime.UtcNow;

            return customerAddress;
        }

        public void UpdateAddress(
            CustomerAddress customerAddress,
            Address newAddress)
        {
            EnsureActive();

            ArgumentNullException.ThrowIfNull(customerAddress);
            ArgumentNullException.ThrowIfNull(newAddress);

            EnsureAddressBelongsToCustomer(customerAddress);

            if (customerAddress.Address != newAddress &&
                _addresses.Any(a => a.Address == newAddress))
            {
                throw new InvalidOperationException(
                    "This address already exists.");
            }

            customerAddress.Update(newAddress);

            UpdatedAt = DateTime.UtcNow;
        }


        public void RemoveAddress(CustomerAddress customerAddress)
        {
            EnsureActive();
            ArgumentNullException.ThrowIfNull(customerAddress);

            EnsureAddressBelongsToCustomer(customerAddress);

            bool wasDefault = customerAddress.IsDefault;

            _addresses.Remove(customerAddress);

            // Remove the default status from the removed address.
            customerAddress.RemoveDefault();

            // Assign another address as default if necessary.
            if (wasDefault && _addresses.Count > 0)
                _addresses[0].SetAsDefault();

            UpdatedAt = DateTime.UtcNow;
        }

        
        public void SetDefaultAddress(CustomerAddress customerAddress)
        {
            EnsureActive();

            ArgumentNullException.ThrowIfNull(customerAddress);

            EnsureAddressBelongsToCustomer(customerAddress);

            if (customerAddress.IsDefault)
                return;

            DefaultAddress?.RemoveDefault();

            customerAddress.SetAsDefault();

            UpdatedAt = DateTime.UtcNow;
        }

        private void EnsureAddressBelongsToCustomer(
            CustomerAddress customerAddress)
        {
            if (!_addresses.Contains(customerAddress))
            {
                throw new InvalidOperationException(
                    "Address does not belong to this customer.");
            }
        }

        private void EnsureActive()
        {
            if (!IsActive)
            {
                throw new InvalidOperationException(
                    "Inactive customers cannot perform this operation.");
            }
        }

        private static void ValidateName(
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
    }
}
