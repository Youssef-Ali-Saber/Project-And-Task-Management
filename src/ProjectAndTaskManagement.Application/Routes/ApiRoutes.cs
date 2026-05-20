namespace ProjectAndTaskManagement.Application.Routes;

public static class ApiRoutes
{
    private const string BaseUrl = "api/v1/";
    
    public static class Auth
    {
        private const string ModuleUrl = BaseUrl + "auth/";
        public const string Register = ModuleUrl + "register";
        public const string Login = ModuleUrl + "login";
    }
    
    public static class Projects
    {
        private const string ModuleUrl = BaseUrl + "projects";
        public const string Create = ModuleUrl;
        public const string GetAll = ModuleUrl;
        public const string GetById = ModuleUrl + "/{id:guid}";
        public const string Update = ModuleUrl + "/{id:guid}";
        public const string Delete = ModuleUrl + "/{id:guid}";
    }
    
    public static class Tasks
    {
        private const string ModuleUrl = BaseUrl + "tasks";
        public const string Create = ModuleUrl;
        public const string UpdateStatus = ModuleUrl + "/{id:guid}/status";
        public const string Delete = ModuleUrl + "/{id:guid}";
        public const string GetByProject = ModuleUrl + "{projectId:guid}";
    }
}
