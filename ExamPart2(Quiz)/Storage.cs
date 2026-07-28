using System.Text.Json;

internal static class Storage
{
    private static readonly JsonSerializerOptions _options = new()
    {
        WriteIndented = true
    };

    private const string UsersFile = "users.json";
    private const string QuizzesFile = "quizzes.json";
    private const string AdminFile = "admin.json";

    public static void SaveUsers(List<User> users)
    {
        string json = JsonSerializer.Serialize(users, _options);
        File.WriteAllText(UsersFile, json);
    }

    public static List<User> LoadUsers()
    {
        if (!File.Exists(UsersFile)) return new();

        string json = File.ReadAllText(UsersFile);

        return JsonSerializer.Deserialize<List<User>>(json) ?? new();
    }

    public static void SaveQuizzes(List<Quiz> quizzes)
    {
        string json = JsonSerializer.Serialize(quizzes, _options);
        File.WriteAllText(QuizzesFile, json);
    }

    public static List<Quiz> LoadQuizzes()
    {
        if (!File.Exists(QuizzesFile)) return new();

        string json = File.ReadAllText(QuizzesFile);

        return JsonSerializer.Deserialize<List<Quiz>>(json) ?? new();
    }

    public static void SaveAdmin(Admin admin)
    {
        string json = JsonSerializer.Serialize(admin, _options);
        File.WriteAllText(AdminFile, json);
    }

    public static Admin LoadAdmin()
    {
        if (!File.Exists(AdminFile)) return new Admin();

        string json = File.ReadAllText(AdminFile);

        return JsonSerializer.Deserialize<Admin>(json) ?? new();
    }
}