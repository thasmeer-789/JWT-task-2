using JWT_task_2.Models;

namespace JWT_task_2.Services
{
    public interface IUserService
    {
        List<User> GetAllUsers();

        User Register(RegisterModel model);

        User? Login(LoginModel model);
    }
}