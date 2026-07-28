using static System.Console;

internal class UI
{
    private readonly UserManager _userManager;
    private readonly QuizManager _quizManager;
    private readonly Admin _admin;

    public UI( UserManager userManager, QuizManager quizManager, Admin admin)
    {
        _userManager = userManager;
        _quizManager = quizManager;
        _admin = admin;
    }

    private User? _currentUser;

    // APPLICATION UI
    public void StartApplication()
    {
        while (true)
        {
            Clear();

            WriteLine("================================");
            WriteLine("        QUIZ APPLICATION");
            WriteLine("================================");
            WriteLine("1 - Login");
            WriteLine("2 - Registration");
            WriteLine("3 - Admin Login");
            WriteLine("0 - Exit");
            WriteLine("================================");
            Write(">>> ");

            if (!char.TryParse(ReadLine(), out char choice))
            {
                ShowError("Invalid input!");
                Pause();
                continue;
            }

            try
            {
                switch (choice)
                {
                    case '1': Login(); if (_currentUser != null) { StartUserMenu(); } break;
                    case '2': Registration(); break;
                    case '3': AdminUI.Start(_admin, _quizManager, _userManager); break;
                    case '0': WriteLine("Goodbye!"); return;
                    default: throw new ArgumentException("Invalid choice!");
                }
            }
            catch (Exception ex) { ShowError(ex.Message); }
            Pause();
        }
    }
    private void Login()
    {
        Clear();

        WriteLine("========== LOGIN ==========\n");

        Write("Login: ");
        string? login = ReadLine();

        Write("Password: ");
        string? password = ReadLine();

        User user = _userManager.Login(login, password);

        WriteLine($"\nWelcome, {user.Login}!");

        _currentUser = user;
    }
    private void Registration()
    {
        Clear();

        WriteLine("======= REGISTRATION =======\n");

        Write("Login: ");
        string? login = ReadLine();

        Write("Password: ");
        string? password = ReadLine();

        Write("Birthday (dd.MM.yyyy): ");

        if (!DateTime.TryParse(ReadLine(), out DateTime birthday)) throw new ArgumentException("Wrong birthday format!");

        User user = new User(login, password, birthday);

        _userManager.AddUser(user);

        Storage.SaveUsers(_userManager.Users);

        WriteLine("\nRegistration successful!");
    }

    // SUPPORT

    private static void ShowError(string message) => WriteLine($"\nError: {message}");
    private static void Pause()
    {
        Write("\nPress any key to continue...");
        ReadKey();
    }

    // USER MENU

    private void StartUserMenu()
    {
        _quizManager.Quizzes.Add(new Quiz("MixedQuiz"));

        while (_currentUser != null)
        {
            Clear();

            WriteLine("========================================");
            WriteLine("              USER MENU");
            WriteLine("========================================");
            WriteLine();
            WriteLine($"Welcome, {_currentUser.Login}!");
            WriteLine();
            WriteLine("1 - Start New Quiz");
            WriteLine("2 - Start Mixed Quiz");
            WriteLine("3 - History");
            WriteLine("4 - Top 20");
            WriteLine("5 - Top 20 (Mixed)");
            WriteLine("6 - Settings");
            WriteLine("0 - Logout");
            WriteLine();
            WriteLine("========================================");
            Write("Select operation: >>> ");

            if (!char.TryParse(ReadLine(), out char choice))
            {
                ShowError("Invalid input!");
                Pause();
                continue;
            }

            try
            {
                switch (choice)
                {
                    case '1': LetsQuiz(); break;
                    case '2': LetsMixedQuiz(); break;
                    case '3': ShowHistory(); break;
                    case '4': ShowTop20(); break;
                    case '5': ShowMixedTop20(); break;
                    case '6': Settings(); break;
                    case '0': _currentUser = null; Clear(); return;
                    default: throw new ArgumentException("Invalid choice!");
                }
            }
            catch (Exception ex) { ShowError(ex.Message); }
            Pause();
        }
    }

    private void LetsQuiz()
    {
        Clear();

        _quizManager.ShowQuizList();

        Write("\nEnter quiz: ");

        if (!int.TryParse(ReadLine(), out int target)) throw new ArgumentException("Wrong choice!");

        if (target < 1 || target > _quizManager.Quizzes.Count) throw new ArgumentException("Wrong choice!");

        Quiz quiz = _quizManager.Quizzes[target - 1];

        Game.StartQuiz(_currentUser!, quiz);

        Storage.SaveUsers(_userManager.Users);
    }

    private void LetsMixedQuiz()
    {
        Game.StartQuiz(_currentUser!, _quizManager.GetMixedQuiz());

        Storage.SaveUsers(_userManager.Users);
    }

    private void ShowHistory()
    {
        if (_currentUser.History.Count == 0) throw new Exception("History list is empty!");
        Clear();
        WriteLine($"History:\n");
        foreach (var h in _currentUser.History) { WriteLine(h); }
    }

    private void ShowTop20()
    {
        Clear();
        _quizManager.ShowQuizList();
        Write("\nEnter quiz: ");

        if (!int.TryParse(ReadLine(), out int target)) throw new ArgumentException("Wrong choice!");
        if (target < 1 || target > _quizManager.Quizzes.Count) throw new ArgumentException("Wrong choice!");

        Quiz quiz = _quizManager.Quizzes[target - 1];

        var topList = _userManager.Users
            .Select(user => new { User = user, Statistic = user.Statistics.FirstOrDefault(s => s.Title == quiz.Title) })
            .Where(x => x.Statistic != null)
            .OrderByDescending(x => x.Statistic!.AverageRes)
            .Take(20)
            .ToList();

        if (topList.Count == 0) throw new Exception("No results for this quiz!");

        WriteLine($"\n========== TOP 20: {quiz.Title} ==========\n");

        int place = 1;

        foreach (var item in topList)
        {
            WriteLine($"{place}. {item.User.Login} - {item.Statistic!.AverageRes:F2}%");
            place++;
        }
    }

    private void ShowMixedTop20()
    {
        Clear();

        var topList = _userManager.Users.Select(user => new
        {
            User = user,
            Statistic = user.Statistics
            .FirstOrDefault(s => s.Title == "MixedQuiz")
        })
            .Where(x => x.Statistic != null)
            .OrderByDescending(x => x.Statistic!.AverageRes)
            .Take(20)
            .ToList();

        if (topList.Count == 0) throw new Exception("No results for Mixed Quiz!");

        WriteLine("========================================");
        WriteLine("           MIXED QUIZ TOP 20");
        WriteLine("========================================\n");

        int place = 1;

        foreach (var item in topList)
        {
            WriteLine($"{place}. {item.User.Login} - " + $"{item.Statistic!.AverageRes:F2}%");
            place++;
        }
    }

    private void Settings()
    {
        while (true)
        {
            Clear();

            WriteLine("========================================");
            WriteLine("              SETTINGS");
            WriteLine("========================================");
            WriteLine();
            WriteLine("1 - Change Password");
            WriteLine("2 - Change Birthday");
            WriteLine("0 - Back");
            WriteLine();
            WriteLine("========================================");
            Write("Select operation: >>> ");

            if (!char.TryParse(ReadLine(), out char choice))
            {
                ShowError("Invalid input!");
                Pause();
                continue;
            }

            try
            {
                switch (choice)
                {
                    case '1':
                        Write("Enter old pass: ");
                        string? oldPass = ReadLine();

                        Write("Enter new pass: ");
                        string? newPass = ReadLine();
                        _currentUser!.ChangePass(oldPass, newPass);

                        Storage.SaveUsers(_userManager.Users);
                        break;

                    case '2':
                        Write("Enter new birthday(dd.mm.yyyy): ");
                        if (!DateTime.TryParse(ReadLine(), out DateTime birthday)) throw new ArgumentException("Wrong birthday format!");
                        _currentUser!.ChangeBirthday(birthday);

                        Storage.SaveUsers(_userManager.Users);
                        break;

                    case '0': return;
                    default: throw new ArgumentException("Invalid choice!");
                }
            }
            catch (Exception ex) { ShowError(ex.Message); }
            Pause();
        }
    }
}