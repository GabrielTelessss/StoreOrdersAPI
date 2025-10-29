using FluentValidation;
using StoreOrdersApi.Contracts;

namespace StoreOrdersApi.Validators;

public class UpdateSellerRequestValidator : AbstractValidator<UpdateSellerRequest>
{
    public UpdateSellerRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Nome é obrigatório")
            .MinimumLength(2).WithMessage("Nome deve ter ao menos 2 caracteres")
            .MaximumLength(100).WithMessage("Nome deve ter no máximo 100 caracteres");

        RuleFor(x => x.BirthDate)
            .LessThan(DateTime.UtcNow.Date).WithMessage("Data de nascimento deve ser no passado")
            .GreaterThan(new DateTime(1900, 1, 1)).WithMessage("Data de nascimento inválida");

        RuleFor(x => x.Cpf)
            .NotEmpty().WithMessage("CPF é obrigatório")
            .Matches(@"^(?:\d{3}\.\d{3}\.\d{3}-\d{2}|\d{11})$").WithMessage("CPF deve ser 11 dígitos ou formato XXX.XXX.XXX-XX");
    }
}