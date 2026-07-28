using static Validator;

internal class User
{
    public string Login { get; set; }
    public string Password { get; set; }
    public DateTime Birthday { get; set; }
    public List<Statistic> Statistics { get; set; } = new();
    public List<string> History { get; set; } = new();

    public User(string login, string password, DateTime birthday)
    {
        Login = IsValidLog(login)
            ? login
            : throw new ArgumentException("Wrong login!");

        Password = IsValidPass(password)
            ? password
            : throw new ArgumentException("Wrong password!");

        Birthday = IsValidBirthday(birthday)
            ? birthday
            : throw new ArgumentException("Wrong birthday!");
    }

    public void ChangePass(string oldPass, string newPass)
    {
        if (!IsValidPass(oldPass) || Password != oldPass) throw new ArgumentException("Wrong old pass!");
        if (!IsValidPass(newPass))  throw new ArgumentException("Wrong new pass!");

        Password = newPass;
    }

    public bool IsCorrectPass(string pass) => Password == pass;

    public void ChangeBirthday(DateTime newBirthday)
    {
        if (!IsValidBirthday(newBirthday)) throw new ArgumentException("Wrong new birthday!");

        Birthday = newBirthday;
    }

    public void AddStatistic(string title, int total, int correct)
    {
        if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Wrong title!");

        Statistic? statistic = Statistics.FirstOrDefault(s => s.Title == title);

        if (statistic == null)
        {
            statistic = new Statistic(title);
            Statistics.Add(statistic);
        }

        statistic.UpdateStatistic(total, correct);
    }

    public void AddHistory(string log)
    {
        if (string.IsNullOrWhiteSpace(log)) throw new ArgumentException("Wrong format history!");

        History.Add(log);
    }

    public override string ToString() =>
        $"User: {Login}\n" +
        $"Birthday: {Birthday:dd.MM.yyyy}\n" +
        string.Join("\n", Statistics);
}