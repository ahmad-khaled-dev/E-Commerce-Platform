using E.Domain.Entites.Customer.Customers;
using E.Domain.Entites.Customers;
using CustomerEntity = E.Domain.Entites.Customers;

namespace E.Domain.Tests.Entities.Customers;


 
public class CustomerTests
{
    // ---------------------------------------
    // Constructor Tests
    // ---------------------------------------

    [Fact]
    public void Constructor_WithValidData_ShouldCreateCustomer()
    {
        var customer = CreateCustomer();

        Assert.Equal(15, customer.UserId);
        Assert.Equal("Ahmad", customer.FirstName);
        Assert.Equal("Khaled", customer.LastName);
        Assert.True(customer.IsActive);
        Assert.Empty(customer.Addresses);
        Assert.Null(customer.DefaultAddress);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-10)]
    public void Constructor_WithInvalidUserId_ShouldThrowArgumentException(
        int userId)
    {
        Assert.Throws<ArgumentException>(() =>
            new Customer(userId, "Ahmad", "Khaled"));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Constructor_WithInvalidFirstName_ShouldThrowArgumentException(
        string? firstName)
    {
        Assert.Throws<ArgumentException>(() =>
            new Customer(15, firstName!, "Khaled"));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Constructor_WithInvalidLastName_ShouldThrowArgumentException(
        string? lastName)
    {
        Assert.Throws<ArgumentException>(() =>
            new Customer(15, "Ahmad", lastName!));
    }

    [Fact]
    public void Constructor_WithNamesContainingWhitespace_ShouldTrimNames()
    {
        var customer = new Customer(15, " Ahmad ", " Khaled ");

        Assert.Equal("Ahmad", customer.FirstName);
        Assert.Equal("Khaled", customer.LastName);
    }

    // ---------------------------------------
    // UpdateProfile Tests
    // ---------------------------------------

    [Fact]
    public void UpdateProfile_WithValidData_ShouldUpdateCustomerNames()
    {
        var customer = CreateCustomer();

        customer.UpdateProfile("Mohammad", "Ali");

        Assert.Equal("Mohammad", customer.FirstName);
        Assert.Equal("Ali", customer.LastName);
    }

    [Fact]
    public void UpdateProfile_WithWhitespace_ShouldTrimNames()
    {
        var customer = CreateCustomer();

        customer.UpdateProfile(" Mohammad ", " Ali ");

        Assert.Equal("Mohammad", customer.FirstName);
        Assert.Equal("Ali", customer.LastName);
    }

    [Theory]
    [InlineData("", "Khaled")]
    [InlineData("Ahmad", "")]
    [InlineData(" ", "Khaled")]
    [InlineData("Ahmad", " ")]
    public void UpdateProfile_WithInvalidNames_ShouldThrowArgumentException(
        string firstName,
        string lastName)
    {
        var customer = CreateCustomer();

        Assert.Throws<ArgumentException>(() =>
            customer.UpdateProfile(firstName, lastName));
    }

    // ---------------------------------------
    // Activate / Deactivate Tests
    // ---------------------------------------

    [Fact]
    public void Deactivate_WhenCustomerIsActive_ShouldDeactivateCustomer()
    {
        var customer = CreateCustomer();

        customer.Deactivate();

        Assert.False(customer.IsActive);
    }

    [Fact]
    public void Deactivate_WhenCustomerIsAlreadyInactive_ShouldThrowInvalidOperationException()
    {
        var customer = CreateInactiveCustomer();

        Assert.Throws<InvalidOperationException>(() =>
            customer.Deactivate());
    }

    [Fact]
    public void Activate_WhenCustomerIsInactive_ShouldActivateCustomer()
    {
        var customer = CreateInactiveCustomer();

        customer.Activate();

        Assert.True(customer.IsActive);
    }

    [Fact]
    public void Activate_WhenCustomerIsAlreadyActive_ShouldThrowInvalidOperationException()
    {
        var customer = CreateCustomer();

        Assert.Throws<InvalidOperationException>(() =>
            customer.Activate());
    }

    // ---------------------------------------
    // AddAddress Tests
    // ---------------------------------------

    [Fact]
    public void AddAddress_WithValidAddress_ShouldAddCustomerAddress()
    {
        var customer = CreateCustomer();
        var address = CreateAddress();

        var customerAddress = customer.AddAddress(address);

        Assert.Single(customer.Addresses);
        Assert.Contains(customerAddress, customer.Addresses);
        Assert.Equal(address, customerAddress.Address);
    }

    [Fact]
    public void AddAddress_WithValidAddress_ShouldReturnCreatedCustomerAddress()
    {
        var customer = CreateCustomer();

        var customerAddress = customer.AddAddress(CreateAddress());

        Assert.NotNull(customerAddress);
        Assert.Same(customerAddress, customer.Addresses.First());
    }

    [Fact]
    public void AddAddress_WhenFirstAddressIsAdded_ShouldMakeItDefault()
    {
        var customer = CreateCustomer();

        var customerAddress = customer.AddAddress(CreateAddress());

        Assert.True(customerAddress.IsDefault);
        Assert.Same(customerAddress, customer.DefaultAddress);
    }

    [Fact]
    public void AddAddress_WhenAnotherAddressIsAdded_ShouldKeepFirstAddressAsDefault()
    {
        var customer = CreateCustomer();

        var firstAddress = customer.AddAddress(CreateAddress());

        var secondAddress = customer.AddAddress(
            CreateAddress(street: "Street B"));

        Assert.True(firstAddress.IsDefault);
        Assert.False(secondAddress.IsDefault);
        Assert.Same(firstAddress, customer.DefaultAddress);
        Assert.Equal(2, customer.Addresses.Count);
    }

    [Fact]
    public void AddAddress_WithDuplicateAddress_ShouldThrowInvalidOperationException()
    {
        var customer = CreateCustomer();

        customer.AddAddress(CreateAddress());

        Assert.Throws<InvalidOperationException>(() =>
            customer.AddAddress(CreateAddress()));
    }

    [Fact]
    public void AddAddress_WithNullAddress_ShouldThrowArgumentNullException()
    {
        var customer = CreateCustomer();

        Assert.Throws<ArgumentNullException>(() =>
            customer.AddAddress(null!));
    }

    // ---------------------------------------
    // UpdateAddress Tests
    // ---------------------------------------

    [Fact]
    public void UpdateAddress_WithValidData_ShouldReplaceAddressValue()
    {
        var customer = CreateCustomer();

        var customerAddress = customer.AddAddress(CreateAddress());

        var newAddress = CreateAddress(
            city: "Aleppo",
            street: "Street B");

        customer.UpdateAddress(customerAddress, newAddress);

        Assert.Equal(newAddress, customerAddress.Address);
        Assert.Equal("Aleppo", customerAddress.Address.City);
        Assert.Equal("Street B", customerAddress.Address.Street);
    }

    [Fact]
    public void UpdateAddress_ShouldPreserveCustomerAddressIdentity()
    {
        var customer = CreateCustomer();

        var customerAddress = customer.AddAddress(CreateAddress());

        customer.UpdateAddress(
            customerAddress,
            CreateAddress(street: "Street B"));

        Assert.Same(customerAddress, customer.Addresses.Single());
    }

    [Fact]
    public void UpdateAddress_WhenUpdatingDefaultAddress_ShouldKeepItDefault()
    {
        var customer = CreateCustomer();

        var customerAddress = customer.AddAddress(CreateAddress());

        customer.UpdateAddress(
            customerAddress,
            CreateAddress(street: "Street B"));

        Assert.True(customerAddress.IsDefault);
        Assert.Same(customerAddress, customer.DefaultAddress);
    }

    [Fact]
    public void UpdateAddress_WhenAddressDoesNotBelongToCustomer_ShouldThrowInvalidOperationException()
    {
        var customer = CreateCustomer();
        var anotherCustomer = CreateCustomer();

        var anotherCustomerAddress =
            anotherCustomer.AddAddress(CreateAddress());

        Assert.Throws<InvalidOperationException>(() =>
            customer.UpdateAddress(
                anotherCustomerAddress,
                CreateAddress(street: "Street B")));
    }

    [Fact]
    public void UpdateAddress_WithDuplicateNewAddress_ShouldThrowInvalidOperationException()
    {
        var customer = CreateCustomer();

        var firstAddress = customer.AddAddress(CreateAddress());

        customer.AddAddress(
            CreateAddress(street: "Street B"));

        var duplicateAddress = CreateAddress(street: "Street B");

        Assert.Throws<InvalidOperationException>(() =>
            customer.UpdateAddress(firstAddress, duplicateAddress));
    }

    [Fact]
    public void UpdateAddress_WithSameAddress_ShouldNotThrow()
    {
        var customer = CreateCustomer();

        var address = CreateAddress();
        var customerAddress = customer.AddAddress(address);

        customer.UpdateAddress(customerAddress, address);

        Assert.Equal(address, customerAddress.Address);
    }

    [Fact]
    public void UpdateAddress_WithNullCustomerAddress_ShouldThrowArgumentNullException()
    {
        var customer = CreateCustomer();

        Assert.Throws<ArgumentNullException>(() =>
            customer.UpdateAddress(null!, CreateAddress()));
    }

    [Fact]
    public void UpdateAddress_WithNullNewAddress_ShouldThrowArgumentNullException()
    {
        var customer = CreateCustomer();

        var customerAddress = customer.AddAddress(CreateAddress());

        Assert.Throws<ArgumentNullException>(() =>
            customer.UpdateAddress(customerAddress, null!));
    }

    // ---------------------------------------
    // RemoveAddress Tests
    // ---------------------------------------

    [Fact]
    public void RemoveAddress_WithExistingAddress_ShouldRemoveAddress()
    {
        var customer = CreateCustomer();

        var customerAddress = customer.AddAddress(CreateAddress());

        customer.RemoveAddress(customerAddress);

        Assert.Empty(customer.Addresses);
        Assert.Null(customer.DefaultAddress);
    }

    [Fact]
    public void RemoveAddress_WhenRemovingDefaultAddress_ShouldMakeAnotherAddressDefault()
    {
        var customer = CreateCustomer();

        var firstAddress = customer.AddAddress(CreateAddress());

        var secondAddress = customer.AddAddress(
            CreateAddress(street: "Street B"));

        customer.RemoveAddress(firstAddress);

        Assert.DoesNotContain(firstAddress, customer.Addresses);
        Assert.Single(customer.Addresses);
        Assert.False(firstAddress.IsDefault);
        Assert.True(secondAddress.IsDefault);
        Assert.Same(secondAddress, customer.DefaultAddress);
    }

    [Fact]
    public void RemoveAddress_WhenRemovingNonDefaultAddress_ShouldKeepCurrentDefault()
    {
        var customer = CreateCustomer();

        var firstAddress = customer.AddAddress(CreateAddress());

        var secondAddress = customer.AddAddress(
            CreateAddress(street: "Street B"));

        customer.RemoveAddress(secondAddress);

        Assert.Single(customer.Addresses);
        Assert.True(firstAddress.IsDefault);
        Assert.Same(firstAddress, customer.DefaultAddress);
    }

    [Fact]
    public void RemoveAddress_WhenAddressDoesNotBelongToCustomer_ShouldThrowInvalidOperationException()
    {
        var customer = CreateCustomer();
        var anotherCustomer = CreateCustomer();

        var anotherCustomerAddress =
            anotherCustomer.AddAddress(CreateAddress());

        Assert.Throws<InvalidOperationException>(() =>
            customer.RemoveAddress(anotherCustomerAddress));
    }

    [Fact]
    public void RemoveAddress_WithNullAddress_ShouldThrowArgumentNullException()
    {
        var customer = CreateCustomer();

        Assert.Throws<ArgumentNullException>(() =>
            customer.RemoveAddress(null!));
    }

    // ---------------------------------------
    // SetDefaultAddress Tests
    // ---------------------------------------

    [Fact]
    public void SetDefaultAddress_WithExistingAddress_ShouldChangeDefaultAddress()
    {
        var customer = CreateCustomer();

        var firstAddress = customer.AddAddress(CreateAddress());

        var secondAddress = customer.AddAddress(
            CreateAddress(street: "Street B"));

        customer.SetDefaultAddress(secondAddress);

        Assert.False(firstAddress.IsDefault);
        Assert.True(secondAddress.IsDefault);
        Assert.Same(secondAddress, customer.DefaultAddress);
    }

    [Fact]
    public void SetDefaultAddress_WhenAddressIsAlreadyDefault_ShouldKeepItDefault()
    {
        var customer = CreateCustomer();

        var firstAddress = customer.AddAddress(CreateAddress());

        var secondAddress = customer.AddAddress(
            CreateAddress(street: "Street B"));

        customer.SetDefaultAddress(firstAddress);

        Assert.True(firstAddress.IsDefault);
        Assert.False(secondAddress.IsDefault);
        Assert.Same(firstAddress, customer.DefaultAddress);
    }

    [Fact]
    public void SetDefaultAddress_WhenAddressDoesNotBelongToCustomer_ShouldThrowInvalidOperationException()
    {
        var customer = CreateCustomer();
        var anotherCustomer = CreateCustomer();

        var anotherCustomerAddress =
            anotherCustomer.AddAddress(CreateAddress());

        Assert.Throws<InvalidOperationException>(() =>
            customer.SetDefaultAddress(anotherCustomerAddress));
    }

    [Fact]
    public void SetDefaultAddress_WithNullAddress_ShouldThrowArgumentNullException()
    {
        var customer = CreateCustomer();

        Assert.Throws<ArgumentNullException>(() =>
            customer.SetDefaultAddress(null!));
    }

    // ---------------------------------------
    // Inactive Customer Tests
    // ---------------------------------------

    [Fact]
    public void InactiveCustomer_WhenUpdatingProfile_ShouldThrowInvalidOperationException()
    {
        var customer = CreateInactiveCustomer();

        Assert.Throws<InvalidOperationException>(() =>
            customer.UpdateProfile("Mohammad", "Ali"));
    }

    [Fact]
    public void InactiveCustomer_WhenAddingAddress_ShouldThrowInvalidOperationException()
    {
        var customer = CreateInactiveCustomer();

        Assert.Throws<InvalidOperationException>(() =>
            customer.AddAddress(CreateAddress()));
    }

    [Fact]
    public void InactiveCustomer_WhenUpdatingAddress_ShouldThrowInvalidOperationException()
    {
        var customer = CreateCustomer();

        var customerAddress = customer.AddAddress(CreateAddress());

        customer.Deactivate();

        Assert.Throws<InvalidOperationException>(() =>
            customer.UpdateAddress(
                customerAddress,
                CreateAddress(street: "Street B")));
    }

    [Fact]
    public void InactiveCustomer_WhenRemovingAddress_ShouldThrowInvalidOperationException()
    {
        var customer = CreateCustomer();

        var customerAddress = customer.AddAddress(CreateAddress());

        customer.Deactivate();

        Assert.Throws<InvalidOperationException>(() =>
            customer.RemoveAddress(customerAddress));
    }

    [Fact]
    public void InactiveCustomer_WhenChangingDefaultAddress_ShouldThrowInvalidOperationException()
    {
        var customer = CreateCustomer();

        var customerAddress = customer.AddAddress(CreateAddress());

        customer.Deactivate();

        Assert.Throws<InvalidOperationException>(() =>
            customer.SetDefaultAddress(customerAddress));
    }

    // ---------------------------------------
    // Test Helpers
    // ---------------------------------------

    private static Customer CreateCustomer()
    {
        return new Customer(
            userId: 15,
            firstName: "Ahmad",
            lastName: "Khaled");
    }

    private static Customer CreateInactiveCustomer()
    {
        var customer = CreateCustomer();
        customer.Deactivate();

        return customer;
    }

    private static Address CreateAddress(
        string city = "Damascus",
        string street = "Street A")
    {
        return new Address(
            recipientName: "Ahmad Khaled",
            phoneNumber: "0999999999",
            country: "Syria",
            city: city,
            street: street,
            building: "Building 1");
    }
}
