using System;

namespace BogdaoTech.Application.Modules.AddIssue;

public record AddIssueCommand(
    Guid ModuleId, 
    string Title,
    string Description,
    IEnumerable<CreateFileCommand> Files
    );

public record CreateFileCommand(Stream Content, string FIleName);