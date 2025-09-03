
namespace Todo.Application.Common.Interfaces
{
    public interface IJwtTokenService
    {
        string CreateToken(int userId, string username);
    }
}
