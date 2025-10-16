using FluentValidation;
using TravelRequests.Application.DTOs.TravelRequests;

namespace TravelRequests.Application.Validators;

public class UpdateTravelRequestStatusValidator : AbstractValidator<UpdateTravelRequestStatusDto>
{
    public UpdateTravelRequestStatusValidator()
    {
        RuleFor(x => x.Status)
            .NotEmpty().WithMessage("El estado es requerido")
            .Must(status => status == "Pendiente" || status == "Aprobada" || status == "Rechazada")
            .WithMessage("El estado debe ser: Pendiente, Aprobada o Rechazada");
    }
}
