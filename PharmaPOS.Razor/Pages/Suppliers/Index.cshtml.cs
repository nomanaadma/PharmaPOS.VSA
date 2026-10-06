using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmaPOS.Application.Authorization;
using PharmaPOS.Application.Features.Suppliers.Common;
using PharmaPOS.Application.Features.Suppliers.DeleteSupplier;
using PharmaPOS.Application.Features.Suppliers.ListSuppliers;



namespace PharmaPOS.Razor.Pages.Suppliers;

[Authorize(Policy = Permissions.Suppliers.List)]
public class IndexModel(ISender sender) : BasePageModel
{
    public IEnumerable<SupplierResponse> Suppliers { get; set; } = new List<SupplierResponse>();

    public async Task<IActionResult> OnGetAsync(CancellationToken ct)
    {
        Suppliers = await sender.Send(new ListSuppliersQuery(), ct);
        
        return Page();
    }
    
    public async Task<IActionResult> OnPostDeleteAsync(int id, CancellationToken ct)
    {
        var hasPermission = User.HasClaim("Permission", Permissions.Suppliers.Delete);
        if (!hasPermission)
            return Forbid();

        var result = await sender.Send(new DeleteSupplierCommand(id), ct);
        if (result.IsError)
            return HandleErrors(result.Errors, redirectOnError: true);

        NotifySuccess("Supplier deleted successfully.");
        return RedirectToPage();
    }
}




