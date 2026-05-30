namespace TalabatAPI.DTOs
{
    public class UserDto
    {
        public string DisplayName { get; set; }
        public string Email { get; set; }
        public string accessToken { get; set; }
        public string RefreshToken { get; set; }
    }

    public class UserForConfirmationDto
    {
        public string Email { get; set; }
    }
}