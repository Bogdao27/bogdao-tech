using FluentValidation;

namespace BogdaoTech.Application.Modules.Delete
{
    public class DeleteModuleCommandValidator : AbstractValidator<DeleteModuleCommand>
    {
        public DeleteModuleCommandValidator()
        {
            RuleFor(d => d.ModuleId).NotEmpty();
        }
    }
}
