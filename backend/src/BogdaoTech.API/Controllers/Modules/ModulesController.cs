using BogdaoTech.API.Contracts;
using BogdaoTech.API.Extensions;
using BogdaoTech.API.Processors;
using BogdaoTech.Application.Modules.AddIssue;
using BogdaoTech.Application.Modules.CreateModules;
using BogdaoTech.Application.Modules.Delete;
using BogdaoTech.Application.Modules.UpdateMainInfo;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace BogdaoTech.API.Controllers
{
    //для взаимодействия с модулями
    public class ModulesController : ApplicationController
    {
        //создание модуля
        [HttpPost]
        public async Task<ActionResult> Create(
            [FromServices] CreateModuleHandler handler,
            [FromBody] CreateModuleCommand request,
            CancellationToken cancellationToken = default)
        {
            var result = await handler.HandlerAsync(request, cancellationToken);
            if (result.IsFailure)
            {
                return result.Error.ToResponse();
            }

            return CreatedAtAction("", result.Value);
        }

        //частичное обновление ресурса. В данном случае я пишу то, что
        //я хоче конкретно обновить
        [HttpPut("{id:guid}/main-info")]
        public async Task<ActionResult> UpdateMainInfo(
            [FromRoute] Guid id,
            [FromBody] UpdateMainInfoRequest request,
            [FromServices] UpdateMainInfoHandler handler,
            CancellationToken cancellationToken = default)
        {
            var command = new UpdateMainInfoCommand(id, request.Title, request.Description);

            var result = await handler.HandlerAsync(command, cancellationToken);
            if (result.IsFailure)
            {
                return result.Error.ToResponse();
            }

            return Ok(result.Value);
        }

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult> Delete(
            [FromRoute] Guid id,
            [FromServices] DeleteModuleHandler handler,
            [FromServices] IValidator<DeleteModuleCommand> validator,
            CancellationToken cancellationToken = default)
        {
            var request = new DeleteModuleCommand(id);

            var validationResult = await validator.ValidateAsync(request, cancellationToken);
            if (validationResult.IsValid == false)
            {
                return validationResult.ToValidationErrorResponse();
            }

            var result = await handler.HandlerAsync(request, cancellationToken);
            if (result.IsFailure)
            {
                return result.Error.ToResponse();
            }

            return Ok(result.Value);
        }

        [HttpPost("{id:guid}/issue")]
        public async Task<ActionResult> AddIssue(
            [FromRoute] Guid id,
            [FromForm] AddIssueRequest request,
            [FromServices] AddIssueHandler handler,
            CancellationToken cancellationToken
        )
        {
            await using var fileProcessor = new FormFileProcessor();
            var fileDtos = fileProcessor.Process(request.Files);

            var command = new AddIssueCommand(
                id, 
                request.Title, 
                request.Description, 
                fileDtos);

            var result = await handler.HandlerAsync(command, cancellationToken);
            if (result.IsFailure)
            {
                return result.Error.ToResponse();
            }

            return Ok(result.Value);
        }
    }
}
