using BogdaoTech.Application.Database;
using BogdaoTech.Application.Extensions;
using BogdaoTech.Domain.Shared;
using CSharpFunctionalExtensions;
using FluentValidation;
using Microsoft.Extensions.Logging;

namespace BogdaoTech.Application.Modules.Delete
{
    public class DeleteModuleHandler
    {
        private readonly IModulesRepository _modulesRepository;
        private readonly ILogger<DeleteModuleHandler> _logger;
        private readonly IApplicationDbContext _unitOfWork;
        private readonly IValidator<DeleteModuleCommand> _validator;

        public DeleteModuleHandler(
            IModulesRepository modulesRepository,
            ILogger<DeleteModuleHandler> logger,
            IApplicationDbContext unitOfWork,
            IValidator<DeleteModuleCommand> validator)
        {
            _modulesRepository = modulesRepository;
            _logger = logger;
            _unitOfWork = unitOfWork;
            _validator = validator;
        }

        public async Task<Result<Guid, ErrorList>> HandlerAsync(
            DeleteModuleCommand command,
            CancellationToken cancellationToken = default)
        {
            var validationResult = await _validator.ValidateAsync(command, cancellationToken);
            if (validationResult.IsValid == false)
            {
                return validationResult.ToErrorList();
            }

            var moduleResult = await _modulesRepository
                .GetById(command.ModuleId, cancellationToken);
            if (moduleResult.IsFailure)
            {
                return moduleResult.Error.ToErrorList();
            }

            moduleResult.Value.Delete();

            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Updated deleted with id {moduleId}", command.ModuleId);

            return moduleResult.Value.Id.Value;
        }
    }
}
