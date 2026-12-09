using Backend.DTOs;
using Backend.Models;
using Backend.Repository;
using FluentValidation;

namespace Backend.Validators;

public class CreadorContenidoUpdateValidator : AbstractValidator<CreadorContenidoUpdateDto>
{
    public CreadorContenidoUpdateValidator(IRepository<Usuario> repository)
    {
        RuleFor(x => x.UsuarioId).Cascade(CascadeMode.Stop).GreaterThan(0).WithMessage("El identificador debe ser mayor a cero").MustAsync(async (id, cancellation) => await repository.GetById(id) != null).WithMessage("La referencia Usuario no existe");
        RuleFor(x => x.Imagen).MaximumLength(500).WithMessage("La imagen admite hasta 500 caracteres");
    }
}
