using Backend.DTOs;
using Backend.Models;
using Backend.Repository;
using FluentValidation;

namespace Backend.Validators;

public class UsuarioMenorEdadUpdateValidator : AbstractValidator<UsuarioMenorEdadUpdateDto>
{
    public UsuarioMenorEdadUpdateValidator(IRepository<Usuario> repository)
    {
        RuleFor(x => x.Nombre).NotEmpty().WithMessage("Nombre es obligatorio").MaximumLength(80).WithMessage("Nombre admite hasta 80 caracteres");
        RuleFor(x => x.Apellidos).NotEmpty().WithMessage("Apellidos es obligatorio").MaximumLength(80).WithMessage("Apellidos admite hasta 80 caracteres");
        RuleFor(x => x.FechaCumpleanos).Must(fecha => fecha >= DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-120)) && fecha <= DateOnly.FromDateTime(DateTime.UtcNow)).WithMessage("La fecha de nacimiento no es válida");
        RuleFor(x => x.FechaCumpleanos).Must(fecha => fecha > DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-18))).WithMessage("El perfil debe ser menor de 18 años");
        RuleFor(x => x.UsuarioId).Cascade(CascadeMode.Stop).GreaterThan(0).WithMessage("El identificador debe ser mayor a cero").MustAsync(async (id, cancellation) => await repository.GetById(id) != null).WithMessage("La referencia Usuario no existe");
    }
}
