public interface IUserRepository
{
    Users AddUser(UserDto user);

    List<Users> GetAllUsers();
}