public interface IAuthService
{
    Users AddUser(UserDto user);

    List<Users> GetAllUsers();
}