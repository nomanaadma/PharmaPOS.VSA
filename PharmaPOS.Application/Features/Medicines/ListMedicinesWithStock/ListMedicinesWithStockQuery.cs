using MediatR;
using PharmaPOS.Application.Authorization;
using PharmaPOS.Contracts.Responses;

namespace PharmaPOS.Application.Features.Medicines.ListMedicinesWithStock;

[AuthorizeCommand(Permissions = Permissions.Medicine.List)]
public record ListMedicinesWithStockQuery() : IRequest<List<MedicineResponse>>;
