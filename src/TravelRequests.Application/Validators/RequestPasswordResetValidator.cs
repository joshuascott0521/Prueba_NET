using FluentValidation;
using TravelRequests.Application.DTOs.Auth;

namespace TravelRequests.Application.Validators;

public class RequestPasswordResetValidator : AbstractValidator<RequestPasswordResetDto>
{
    public RequestPasswordResetValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("El correo electrónico es requerido")
            .EmailAddress().WithMessage("El correo electrónico no es válido");
    }
}
