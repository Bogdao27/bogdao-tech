using BogdaoTech.Application.Modules.CreateModules;

namespace BogdaoTech.API.Controllers.Modules.Requests
{
    public record CreateModuleRequest(string Title, string Description)
    {
        public CreateModuleCommand ToCommand() => new(Title, Description);
    }
}
