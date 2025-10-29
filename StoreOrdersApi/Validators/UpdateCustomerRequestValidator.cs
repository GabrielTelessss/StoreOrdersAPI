using FluentValidation;
using StoreOrdersApi.Contracts;

namespace StoreOrdersApi.Validators;

public class UpdateCustomerRequestValidator : AbstractValidator<UpdateCustomerRequest>
{
    public UpdateCustomerRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Nome é obrigatório")
            .MinimumLength(2).WithMessage("Nome deve ter ao menos 2 caracteres")
            .MaximumLength(100).WithMessage("Nome deve ter no máximo 100 caracteres");

        RuleFor(x => x.Cpf)
            .NotEmpty().WithMessage("CPF é obrigatório")
            .Matches(@"^(?:\d{3}\.\d{3}\.\d{3}-\d{2}|\d{11})$").WithMessage("CPF deve ser 11 dígitos ou formato XXX.XXX.XXX-XX");

        RuleFor(x => x.Number)
            .MaximumLength(20).WithMessage("Número deve ter no máximo 20 caracteres");

        RuleFor(x => x.Address)
            .NotEmpty().WithMessage("Endereço é obrigatório")
            .MaximumLength(200).WithMessage("Endereço deve ter no máximo 200 caracteres");
    }
}