using MediatR;
using PharmaPOS.Application.Authorization;

namespace PharmaPOS.Application.Features.Medicines.SearchMedicines;

[AuthorizeCommand(Permissions = Permissions.Medicine.List)]
public record SearchMedicinesQuery(string Term) : IRequest<object>;
