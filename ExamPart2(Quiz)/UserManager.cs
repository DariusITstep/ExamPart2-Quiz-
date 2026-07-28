internal class UserManager
{
    public List<User> Users { get; private set; } = new();

    public void AddUser(User user)
    {
        if (Users.Any(u => u.Login == user.Login)) throw new ArgumentException("This user login is exist!");
        Users.Add(user);
    }

    public void RemoveUser(string login)
    {
        if (string.IsNullOrWhiteSpace(login)) throw new ArgumentException("Wrong login!");
        User? temp = Users.FirstOrDefault(u => u.Login == login);
        if (temp == null) throw new ArgumentException("Target user not found!");
        Users.Remove(temp);
    }

    public User FindUser(string login)
    {
        if (string.IsNullOrWhiteSpace(login)) throw new ArgumentException("Wrong login!");
        User? temp = Users.FirstOrDefault(u => u.Login == login);
        if (temp == null) throw new ArgumentException("User not found!");
        return temp;
    }

    public User Login(string log, string pass)
    {
        if (string.IsNullOrWhiteSpace(log)) throw new ArgumentException("Wrong login!");
        if (string.IsNullOrWhiteSpace(pass)) throw new ArgumentException("Wrong password!");

        User user = FindUser(log);
        if (!user.IsCorrectPass(pass)) throw new ArgumentException("Wrong password!");
        return user;
    }
}