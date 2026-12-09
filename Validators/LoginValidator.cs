using Backend.DTOs;
using FluentValidation;

namespace Backend.Validators;

public class LoginValidator : AbstractValidator<LoginDto>
{
    public LoginValidator()
    {
        RuleFor(x => x.Correo).NotEmpty().WithMessage("El correo es obligatorio").EmailAddress().WithMessage("Correo inválido");
        RuleFor(x => x.Contrasena).NotEmpty().WithMessage("La contraseña es obligatoria");
        RuleFor(x => x.MenorId).GreaterThan(0).WithMessage("El identificador del menor debe ser positivo").When(x => x.MenorId.HasValue);
    }
}
