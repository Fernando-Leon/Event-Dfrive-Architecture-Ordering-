using FluentValidation;

namespace Ordering.Aplication.Features.Orders.Commands.CheckoutOrder
{
    public class CheckoutOrderCommandValidator : AbstractValidator<CheckoutOrderCommand>
    {
        //Esta clase se encarga de validar una orden utilizando un abstractValidator
        public CheckoutOrderCommandValidator()
        {
            //reglas para el campo de username
            RuleFor(p => p.UserName)
                .NotEmpty().WithMessage("{UserName} es requerido.")
                .NotNull()
                .MaximumLength(50)
                .WithMessage("{UserName} no debe excederse de 50 caracteres.");
            //reglas para el correo electronico
            RuleFor(p => p.EmailAddress)
                .NotEmpty().WithMessage("{EmailAddress} es requerido");
            //reglas para el campo de precio
            RuleFor(p => p.TotalPrice)
                .NotEmpty().WithMessage("{TotalPrice} es requerido")
                .GreaterThan(0)
                .WithMessage("{TotalPrice} el valor debería ser mayor a cero");
        }
    }
}
