using BogdaoTech.Application.Database;
using BogdaoTech.Application.Extensions;
using BogdaoTech.Domain.Shared;
using CSharpFunctionalExtensions;
using FluentValidation;
using Microsoft.Extensions.Logging;

namespace BogdaoTech.Application.Modules.UpdateMainInfo
{
    public class UpdateMainInfoHandler
    {
        private readonly IModulesRepository _modulesRepository;
        private readonly ILogger<UpdateMainInfoHandler> _logger;
        private readonly IApplicationDbContext _unitOfWork;
        private readonly IValidator<UpdateMainInfoCommand> _validator;
        
        public UpdateMainInfoHandler(
            IModulesRepository modulesRepository,
            ILogger<UpdateMainInfoHandler> logger,
            IApplicationDbContext unitOfWork,
            IValidator<UpdateMainInfoCommand> validator)
        {
            _modulesRepository = modulesRepository;
            _logger = logger;
            _unitOfWork = unitOfWork;
            _validator = validator;
        }
        
        public async Task<Result<Guid, ErrorList>> HandlerAsync(
            UpdateMainInfoCommand command,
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

            var title = Title.Create(command.Title).Value;
            var description = Description.Create(command.Description).Value;

            moduleResult.Value.UpdateMainInfo(title, description);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation(
                "Updated module {title}, {description} with id {moduleId}", 
                title, 
                description,
                command.ModuleId);

            return moduleResult.Value.Id.Value;
        }
    }
}
