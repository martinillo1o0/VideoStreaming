using Backend.DTOs;
using Backend.Models;
using Backend.Repository;
using FluentValidation;

namespace Backend.Validators;

public class VideoInsertValidator : AbstractValidator<VideoInsertDto>
{
    public VideoInsertValidator(IRepository<CreadorContenido> repository)
    {
        RuleFor(x => x.Titulo).NotEmpty().WithMessage("Titulo es obligatorio").MaximumLength(150).WithMessage("Titulo admite hasta 150 caracteres");
        RuleFor(x => x.Descripcion).NotEmpty().WithMessage("Descripcion es obligatorio").MaximumLength(1000).WithMessage("Descripcion admite hasta 1000 caracteres");
        RuleFor(x => x.Imagen).MaximumLength(500).WithMessage("La imagen admite hasta 500 caracteres");
        RuleFor(x => x.MayorEdad).NotNull().WithMessage("Debe especificar si el video es para mayores de edad");
        RuleFor(x => x.CreadorContenidoId).Cascade(CascadeMode.Stop).GreaterThan(0).WithMessage("El identificador debe ser mayor a cero").MustAsync(async (id, cancellation) => await repository.GetById(id) != null).WithMessage("La referencia CreadorContenido no existe");
    }
}
