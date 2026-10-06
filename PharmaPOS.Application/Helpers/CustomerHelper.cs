using PharmaPOS.Application.Features.Billings.Common;
using PharmaPOS.Application.Features.Customers.Common;
using PharmaPOS.Domain.Common.Enums;
using PharmaPOS.Domain.CustomerAggregate;

namespace PharmaPOS.Application.Helpers;

public static class CustomerHelper
{
    public static CustomerRequest CreateCustomerRequest(BillingRequest billingRequest)
    {
        var nameParts = (billingRequest.Name).Split(' ', StringSplitOptions.RemoveEmptyEntries);

        // Default to empty strings if the array is empty
        var lastName = nameParts.Length > 0 ? nameParts[^1] : string.Empty;

        var firstName = nameParts.Length > 1 
            ? string.Join(" ", nameParts[..^1]) 
            : lastName;
        
        return new CustomerRequest(
            Id: billingRequest.CustomerId,
            FirstName: firstName,
            LastName: lastName,
            Email: billingRequest.Email,
            Mobile: billingRequest.Mobile,
            Gender: Gender.NotSpecified,
            Status: Status.Active
        );
    }
}



