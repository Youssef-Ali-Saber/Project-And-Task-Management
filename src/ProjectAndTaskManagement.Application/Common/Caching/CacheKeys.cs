namespace ProjectAndTaskManagement.Application.Common.Caching;

public static class CacheKeys
{
    public const string ProjectsPagePattern = "projects:page:*";

    public static string Project(Guid projectId) => $"projects:{projectId}";

    public static string ProjectsPage(int pageNumber, int pageSize) =>
        $"projects:page:{pageNumber}:size:{pageSize}";

    public static string ProjectTasksPagePattern(Guid projectId) => $"projects:{projectId}:tasks:page:*";

    public static string ProjectTasksPage(Guid projectId, int pageNumber, int pageSize) =>
        $"projects:{projectId}:tasks:page:{pageNumber}:size:{pageSize}";
}
