internal class Admin
{
    public string Login { get; set; } = "admin";
    public string Password { get; set; } = "admin";

    public bool CheckLogAdmin(string log)
    {
        if (string.IsNullOrWhiteSpace(log)) throw new ArgumentException("Invalid login!");

        return log == Login;
    }

    public bool CheckPassAdmin(string pass)
    {
        if (string.IsNullOrWhiteSpace(pass)) throw new ArgumentException("Invalid password!");

        return pass == Password;
    }

    public void SetLogAdmin(string newLog)
    {
        if (string.IsNullOrWhiteSpace(newLog)) throw new ArgumentException("Invalid login!");

        Login = newLog;
    }

    public void SetPassAdmin(string newPass)
    {
        if (string.IsNullOrWhiteSpace(newPass)) throw new ArgumentException("Invalid password!");

        Password = newPass;
    }
}