public interface IAuthService
{
    Task<(bool IsSuccess, string Message)> Register(RegisterModel model, string role);
    Task<(bool IsSuccess, string Token)> Login(LoginModel model);
}
