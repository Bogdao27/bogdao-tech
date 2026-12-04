using BogdaoTech.Application.Database;
using BogdaoTech.Domain.Modules;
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
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<UpdateMainInfoCommand> _validator;
        
        public UpdateMainInfoHandler(
            IModulesRepository modulesRepository,
            ILogger<UpdateMainInfoHandler> logger,
            IUnitOfWork unitOfWork,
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
                var validationErrors = validationResult.Errors;
                
                var errors = from validationError in validationErrors
                    let errorMessage = validationError.ErrorMessage
                    let error = Error.Deserialize(errorMessage)
                    select Error.Validation(
                        error.Code,
                        error.Message,
                        validationError.PropertyName);

                return new ErrorList(errors);
            }

            var moduleResult = await _modulesRepository
                .GetById(command.ModuleId, cancellationToken);
            if (moduleResult.IsFailure)
            {
                return moduleResult.Error;
            }

            var title = Title.Create(command.Title).Value;
            var description = Description.Create(command.Description).Value;

            moduleResult.Value.UpdateMainInfo(title, description);

            await _unitOfWork.SaveChanges(cancellationToken);

            _logger.LogInformation(
                "Updated module {title}, {description} with id {moduleId}", 
                title, 
                description,
                command.ModuleId);

            return moduleResult.Value.Id.Value;
        }
    }
}
