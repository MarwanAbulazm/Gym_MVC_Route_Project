namespace Gym_MVC_Route_Project.Services
{
    public class ServiceResult
    {
        public bool Succeeded { get; private init; }
        public string? PropertyName { get; private init; }
        public string? ErrorMessage { get; private init; }

        public static ServiceResult Success() => new() { Succeeded = true };

        public static ServiceResult Fail(string errorMessage, string? propertyName = null) =>
            new() { Succeeded = false, ErrorMessage = errorMessage, PropertyName = propertyName };
    }
}