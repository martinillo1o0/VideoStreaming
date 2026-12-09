using Backend.DTOs;
using FluentValidation;

namespace Backend.Validators;

public class UsuarioUpdateValidator : AbstractValidator<UsuarioUpdateDto>
{
    public UsuarioUpdateValidator()
    {
        RuleFor(x => x.Nombres).NotEmpty().WithMessage("Nombres es obligatorio").MaximumLength(80).WithMessage("Nombres admite hasta 80 caracteres");
        RuleFor(x => x.Apellidos).NotEmpty().WithMessage("Apellidos es obligatorio").MaximumLength(80).WithMessage("Apellidos admite hasta 80 caracteres");
        RuleFor(x => x.FechaNacimiento).Must(fecha => fecha >= DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-120)) && fecha <= DateOnly.FromDateTime(DateTime.UtcNow)).WithMessage("La fecha de nacimiento no es válida");
        RuleFor(x => x.Correo).NotEmpty().WithMessage("Correo es obligatorio").MaximumLength(150).WithMessage("Correo admite hasta 150 caracteres");
        RuleFor(x => x.Ubicacion).NotEmpty().WithMessage("Ubicacion es obligatorio").MaximumLength(120).WithMessage("Ubicacion admite hasta 120 caracteres");
        RuleFor(x => x.Correo).EmailAddress().WithMessage("El correo no es válido");
        RuleFor(x => x.Contrasena).NotEmpty().WithMessage("La contraseña es obligatoria").Length(8, 100).WithMessage("La contraseña debe tener entre 8 y 100 caracteres");
    }
}
