using FluentValidation;
using UserManagementAPI.Domain.Entities;

namespace UserManagementAPI.API.Validators

{
    public class UsersValidator : AbstractValidator<Users>
    {
        public UsersValidator()
        {
            RuleFor(user => user.Name)
                .NotEmpty().WithMessage("O nome é obrigatório.")
                .MaximumLength(100).WithMessage("O nome não pode passar de 100 caracteres.");

            RuleFor(user => user.MobilePhone)
                .NotEmpty().WithMessage("O telefone é obrigatório.")
                .Matches(@"^\d+$").WithMessage("O telefone deve conter apenas números.")
                .Length(10, 11).WithMessage("O telefone deve ter 10 ou 11 dígitos.");

            RuleFor(user => user.Type)
                .IsInEnum().WithMessage("O tipo de usuário é obrigatório.");
        }
    }
}