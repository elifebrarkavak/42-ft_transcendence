using TeamFlow.Api.Domain;

namespace TeamFlow.Api.Dtos;

// POST /api/organizations/{orgId}/projects gövdesi: { "name": "...", "description": "..." }.
public class ProjectRequest
{
    public string? Name { get; set; }
    public string? Description { get; set; }
}

// PUT /api/projects/{id} gövdesi: create alanları + son okunan version (concurrency).
public class UpdateProjectRequest : ProjectRequest
{
    public uint? Version { get; set; }
}

public record ProjectResponse(
    Guid Id,
    Guid OrganizationId,
    string Name,
    string? Description,
    Guid? CreatedByUserId,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    uint Version)
{
    public static ProjectResponse From(Project project) =>
        new(project.Id, project.OrganizationId, project.Name, project.Description, project.CreatedByUserId,
            project.CreatedAt, project.UpdatedAt, project.Version);
}
