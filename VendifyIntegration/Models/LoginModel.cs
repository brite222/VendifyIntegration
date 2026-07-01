namespace VendifyIntegration.Models
{
    public class LoginModel
    {
        public string Email { get; set; }

        public string Password { get; set; }
    }

    public class LoginResponseModel
    {
        public bool Success { get; set; }

        public string Message { get; set; }

        public LoginData Data { get; set; }

        public object Errors { get; set; }
    }

    public class LoginData
    {
        public string AccessToken { get; set; }

        public string RefreshToken { get; set; }

        public DateTime ExpiresAt { get; set; }

        public LoginUser User { get; set; }
    }

    public class LoginUser
    {
        public string Id { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        public string PhoneNumber { get; set; }

        public string Role { get; set; }

        public bool IsVerified { get; set; }

        public bool HasStore { get; set; }

        public string StoreId { get; set; }
    }
}