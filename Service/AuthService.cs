public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    
    public AuthService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }
    public Users AddUser(UserDto user)
    {
        return _userRepository.AddUser(user);
    }

    public List<Users> GetAllUsers()
    {
        return _userRepository.GetAllUsers();
    }

}