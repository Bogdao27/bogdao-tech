using BogdaoTech.Application.Validators;
using BogdaoTech.Domain.Shared;
using FluentValidation;

namespace BogdaoTech.Application.Modules.UpdateMainInfo
{
    public class UpdateMainInfoCommandValidator : AbstractValidator<UpdateMainInfoCommand>
    {
        public UpdateMainInfoCommandValidator()
        {
            RuleFor(r => r.ModuleId).NotEmpty().WithError(Errors.General.ValueIsRequired());
            RuleFor(r => r.Title).MustBeValueObject(Title.Create);
            RuleFor(r => r.Description).MustBeValueObject(Description.Create);
        }
    }
}
