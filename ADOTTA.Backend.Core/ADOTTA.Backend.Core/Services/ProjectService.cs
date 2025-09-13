using ADOTTA.Backend.Core.Interfaces;
using ADOTTA.Backend.Core.Models;
using ADOTTA.Backend.Shared.DTOs.Common;
using ADOTTA.Backend.Shared.DTOs.Projects;
using ADOTTA.Backend.Shared.Exceptions;
using AutoMapper;

namespace ADOTTA.Backend.Core.Services;

public class ProjectService : IProjectService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ProjectService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<PagedResult<ProjectDto>> GetProjectsAsync(PagedQuery query)
    {
        var projects = await _unitOfWork.Projects.FindAsync(p => 
            string.IsNullOrEmpty(query.SearchTerm) || 
            p.Name.Contains(query.SearchTerm) || 
            p.CommessaNumber.Contains(query.SearchTerm));

        var totalCount = projects.Count();
        var pagedProjects = projects
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToList();

        var projectDtos = _mapper.Map<List<ProjectDto>>(pagedProjects);
        return new PagedResult<ProjectDto>(projectDtos, totalCount, query.PageNumber, query.PageSize);
    }

    public async Task<ProjectDto?> GetProjectByIdAsync(int id)
    {
        var project = await _unitOfWork.Projects.GetByIdAsync(id);
        return project != null ? _mapper.Map<ProjectDto>(project) : null;
    }

    public async Task<ProjectDto> CreateProjectAsync(CreateProjectDto dto)
    {
        if (await ExistsProjectByCommessaNumberAsync(dto.CommessaNumber))
        {
            throw new ConflictException($"Project with commessa number '{dto.CommessaNumber}' already exists");
        }

        var project = _mapper.Map<Project>(dto);
        project.CreatedAt = DateTime.UtcNow;

        var createdProject = await _unitOfWork.Projects.AddAsync(project);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<ProjectDto>(createdProject);
    }

    public async Task<ProjectDto> UpdateProjectAsync(UpdateProjectDto dto)
    {
        var project = await _unitOfWork.Projects.GetByIdAsync(dto.Id);
        if (project == null)
        {
            throw new NotFoundException("Project", dto.Id);
        }

        if (project.CommessaNumber != dto.CommessaNumber && await ExistsProjectByCommessaNumberAsync(dto.CommessaNumber))
        {
            throw new ConflictException($"Project with commessa number '{dto.CommessaNumber}' already exists");
        }

        _mapper.Map(dto, project);
        project.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.Projects.UpdateAsync(project);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<ProjectDto>(project);
    }

    public async Task<bool> DeleteProjectAsync(int id)
    {
        var project = await _unitOfWork.Projects.GetByIdAsync(id);
        if (project == null)
        {
            return false;
        }

        await _unitOfWork.Projects.DeleteAsync(project);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateProjectProgressAsync(ProjectProgressDto dto)
    {
        var project = await _unitOfWork.Projects.GetByIdAsync(dto.Id);
        if (project == null)
        {
            return false;
        }

        project.ProgressPercentage = dto.ProgressPercentage;
        project.Notes = dto.Notes;
        project.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.Projects.UpdateAsync(project);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateProjectStatusAsync(ProjectStatusDto dto)
    {
        var project = await _unitOfWork.Projects.GetByIdAsync(dto.Id);
        if (project == null)
        {
            return false;
        }

        project.GlobalStatus = dto.GlobalStatus;
        project.Notes = dto.Notes;
        project.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.Projects.UpdateAsync(project);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<ProjectDto>> GetProjectsByCustomerAsync(int customerId)
    {
        var projects = await _unitOfWork.Projects.FindAsync(p => p.CustomerId == customerId);
        return _mapper.Map<IEnumerable<ProjectDto>>(projects);
    }

    public async Task<IEnumerable<ProjectDto>> GetProjectsByUserAsync(int userId)
    {
        // This would need to be implemented based on how users are associated with projects
        // For now, returning empty collection
        return new List<ProjectDto>();
    }

    public async Task<IEnumerable<ProjectDto>> GetProjectsByStatusAsync(string status)
    {
        var projects = await _unitOfWork.Projects.FindAsync(p => p.GlobalStatus == status);
        return _mapper.Map<IEnumerable<ProjectDto>>(projects);
    }

    public async Task<ProjectDto?> GetProjectByCommessaNumberAsync(string commessaNumber)
    {
        var project = await _unitOfWork.Projects.FirstOrDefaultAsync(p => p.CommessaNumber == commessaNumber);
        return project != null ? _mapper.Map<ProjectDto>(project) : null;
    }

    public async Task<bool> ExistsProjectByCommessaNumberAsync(string commessaNumber)
    {
        return await _unitOfWork.Projects.ExistsAsync(p => p.CommessaNumber == commessaNumber);
    }
}
