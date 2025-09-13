using ADOTTA.Backend.Shared.DTOs.Common;
using ADOTTA.Backend.Shared.DTOs.Projects;

namespace ADOTTA.Backend.Core.Interfaces;

public interface IProjectService
{
    Task<PagedResult<ProjectDto>> GetProjectsAsync(PagedQuery query);
    Task<ProjectDto?> GetProjectByIdAsync(int id);
    Task<ProjectDto> CreateProjectAsync(CreateProjectDto dto);
    Task<ProjectDto> UpdateProjectAsync(UpdateProjectDto dto);
    Task<bool> DeleteProjectAsync(int id);
    Task<bool> UpdateProjectProgressAsync(ProjectProgressDto dto);
    Task<bool> UpdateProjectStatusAsync(ProjectStatusDto dto);
    Task<IEnumerable<ProjectDto>> GetProjectsByCustomerAsync(int customerId);
    Task<IEnumerable<ProjectDto>> GetProjectsByUserAsync(int userId);
    Task<IEnumerable<ProjectDto>> GetProjectsByStatusAsync(string status);
    Task<ProjectDto?> GetProjectByCommessaNumberAsync(string commessaNumber);
    Task<bool> ExistsProjectByCommessaNumberAsync(string commessaNumber);
}
