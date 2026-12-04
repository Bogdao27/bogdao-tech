using BogdaoTech.Domain.Modules;

namespace BogdaoTech.Application.Modules.UpdateMainInfo
{
    public record UpdateMainInfoCommand(Guid ModuleId, string Title, string Description);
}
