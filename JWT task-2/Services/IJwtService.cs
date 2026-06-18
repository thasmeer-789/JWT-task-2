using JWT_task_2.Models;

namespace JWT_task_2.Services
{
    public interface IJwtService
    {
        string GenerateToken(User user);
    }
}