namespace Talabat.core.Shared.Results
{
    public static class IdentityErrors
    {
        public static readonly Error InvalidCredentials = new("Identity.InvalidCredentials", "Invalid email or password.");
        public static readonly Error EmailAlreadyExists = new("Identity.EmailAlreadyExists", "Email already exists.");
        public static readonly Error UserNotFound = new("Identity.UserNotFound", "User was not found.");
        public static readonly Error InvalidToken = new("Identity.InvalidToken", "Token is invalid.");
        public static readonly Error RefreshTokenInvalid = new("Identity.RefreshTokenInvalid", "Refresh token is invalid or expired.");
        public static readonly Error RefreshTokenNotFound = new("Identity.RefreshTokenNotFound", "Refresh token was not found.");
        public static readonly Error EmailNotConfirmed = new("Identity.EmailNotConfirmed", "Email is not confirmed.");
        public static readonly Error RoleAssignmentFailed = new("Identity.RoleAssignmentFailed", "Failed to assign role.");
        public static readonly Error OperationFailed = new("Identity.OperationFailed", "Identity operation failed.");
    }
}
