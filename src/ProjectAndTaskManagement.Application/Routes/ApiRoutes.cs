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
}
