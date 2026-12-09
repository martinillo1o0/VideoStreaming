using Backend.DTOs;
using Backend.Models;
using Backend.Repository;
using FluentValidation;

namespace Backend.Validators;

public class TarjetaPagoUpdateValidator : AbstractValidator<TarjetaPagoUpdateDto>
{
    public TarjetaPagoUpdateValidator(IRepository<Usuario> repository)
    {
        RuleFor(x => x.NombreTitular).NotEmpty().WithMessage("NombreTitular es obligatorio").MaximumLength(120).WithMessage("NombreTitular admite hasta 120 caracteres");
        RuleFor(x => x.NumeroTarjeta).NotEmpty().WithMessage("NumeroTarjeta es obligatorio").MaximumLength(4).WithMessage("NumeroTarjeta admite hasta 4 caracteres");
        RuleFor(x => x.TipoTarjeta).NotEmpty().WithMessage("TipoTarjeta es obligatorio").MaximumLength(20).WithMessage("TipoTarjeta admite hasta 20 caracteres");
        RuleFor(x => x.UsuarioId).Cascade(CascadeMode.Stop).GreaterThan(0).WithMessage("El identificador debe ser mayor a cero").MustAsync(async (id, cancellation) => await repository.GetById(id) != null).WithMessage("La referencia Usuario no existe");
        RuleFor(x => x.NumeroTarjeta).Matches("^[0-9]{4}$").WithMessage("Ingrese únicamente cuatro dígitos ficticios");
        RuleFor(x => x.TipoTarjeta).Must(tipo => tipo is "Debito" or "Credito").WithMessage("El tipo debe ser Debito o Credito");
    }
}
