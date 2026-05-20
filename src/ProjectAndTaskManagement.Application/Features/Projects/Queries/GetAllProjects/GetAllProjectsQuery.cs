using MediatR;
using ProjectAndTaskManagement.Application.Common.Models;
using ProjectAndTaskManagement.Application.Dtos.Projects;

namespace ProjectAndTaskManagement.Application.Features.Projects.Queries.GetAllProjects;

public record GetAllProjectsQuery(int PageNumber = 1, int PageSize = 10) : IRequest<Result<PaginatedList<ProjectResult>>>;
