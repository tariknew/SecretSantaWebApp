using Model.Dtos.Requests.User;
using Model.Dtos.Responses.User;

namespace Services.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponse> Login(LoginRequest request);
    }
}
