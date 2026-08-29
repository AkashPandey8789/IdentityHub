public class UserRepository : IUserRepository
{
    private List<Users> userList;
    private Dictionary<string, Users> dictionary;

    private int id;
    public UserRepository()
    {
        userList = new List<Users>();
        dictionary = new Dictionary<string, Users>();
        id = 0;
    }

    public Users AddUser(UserDto user)
    {
        if (dictionary.Count != 0)
        {

            if (dictionary.ContainsKey(user.Phone)) throw new Exception("user already exists"); //we should throw a standard exception message where we send ErrorCode , Status , Message and then object body which user had sent .

            return AddUtil(user);
        }
        return AddUtil(user);
    }
    
    public List<Users> GetAllUsers()
    {
        return userList;
    }

    
    private Users AddUtil(UserDto user)
    {
        Users obj = new Users
            {
                Id = id++,
                Name = user.Name,
                Phone = user.Phone,
                Password = user.Password
            };

            userList.Add(obj);
            dictionary[obj.Phone] = obj;

            return obj;
    }
}