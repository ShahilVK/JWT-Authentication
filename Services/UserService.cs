public class UserService : IUserService
{
    private readonly List<User> users = new();

    public User Register(User user)
    {
        users.Add(user);
        return user;
    }

    public User Login(string username, string password)
    {
        return users.FirstOrDefault(u => u.Username == username && u.Password == password);
    }
}
