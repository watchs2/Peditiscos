using RCLAPI.DTO;

namespace RCLAPI.Services;

public interface IAuthenticationApiService
{
    public Task<ApiResponse<bool>> RegistarUtilizador(string nome, string apelido, string email, string password, long? nif);
    public Task<ApiResponse<Token>> Login(string email, string password);

}