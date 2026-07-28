using static System.Console;

internal static class AdminUI
{
    public static void Start(Admin admin, QuizManager quizManager, UserManager userManager)
    {
        Clear();

        WriteLine("========== ADMIN LOGIN ==========\n");

        Write("Login: ");
        string? login = ReadLine();

        Write("Password: ");
        string? password = ReadLine();

        if (!admin.CheckLogAdmin(login)) throw new ArgumentException("Wrong admin login!");

        if (!admin.CheckPassAdmin(password)) throw new ArgumentException("Wrong admin password!");

        WriteLine("\nAdmin login successful!");

        Pause();

        AdminMenu(quizManager, userManager, admin);
    }

    private static void AdminMenu(QuizManager quizManager, UserManager userManager, Admin admin)
    {
        while (true)
        {
            Clear();

            WriteLine("========================================");
            WriteLine("              ADMIN MENU");
            WriteLine("========================================");
            WriteLine();
            WriteLine("1 - Quiz Management");
            WriteLine("2 - Question Management");
            WriteLine("3 - Answer Management");
            WriteLine("4 - Remove user");
            WriteLine("5 - Settins");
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
                    case '1': QuizManagement(quizManager); break;
                    case '2': QuestionManagement(quizManager); break;
                    case '3': AnswerManagement(quizManager); break;
                    case '4': RemoveUser(userManager); break;
                    case '5': SettingAdmin(admin); break;
                    case '0': return;
                    default: throw new ArgumentException("Invalid choice!");
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
                Pause();
            }
        }
    }

    // SETTING ADMIN

    private static void SettingAdmin(Admin admin)
    {
        while (true)
        {
            Clear();

            WriteLine("========================================");
            WriteLine("              ADMIN MENU");
            WriteLine("========================================");
            WriteLine();
            WriteLine("1 - Set login");
            WriteLine("2 - Set Password");            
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
                    case '1': SetLog(admin); break;
                    case '2': SetPass(admin); break;                    
                    case '0': return;
                    default: throw new ArgumentException("Invalid choice!");
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
                Pause();
            }

            Pause();
        }
    }

    private static void SetLog(Admin admin)
    {
        Write("Enter old login: ");
        string? old = ReadLine();
        if (!admin.CheckLogAdmin(old)) throw new ArgumentException("Wrong enter old login!");

        Write("Enter new login");
        string? newLog = ReadLine();        
        admin.SetLogAdmin(newLog);

        Storage.SaveAdmin(admin);

        WriteLine("Set login complete!");
    }

    private static void SetPass(Admin admin)
    {
        Write("Enter old password: ");
        string? old = ReadLine();
        if (!admin.CheckPassAdmin(old)) throw new ArgumentException("Wrong enter old password!");

        Write("Enter new password: ");
        string? newPass = ReadLine();
        admin.SetPassAdmin(newPass);

        Storage.SaveAdmin(admin);

        WriteLine("Set password complete!");
    }

    // REMOVE USER

    private static void RemoveUser(UserManager userManager)
    {
        if (userManager.Users.Count == 0) throw new ArgumentException("Users list is empty!");

        Clear();

        WriteLine("Users list:");
        foreach (User user in userManager.Users)
        {
            WriteLine(user);
        }

        Write("\nSelect username to remove: ");
        string? target = ReadLine();

        User? temp = userManager.Users.FirstOrDefault(u => u.Login == target);

        if (temp == null) throw new ArgumentException("Target user not found!");
        userManager.RemoveUser(temp.Login);

        Storage.SaveUsers(userManager.Users);

        WriteLine("User removed!");
    }

    // QUIZ MANAGER

    private static void QuizManagement(QuizManager quizManager)
    {
        while (true)
        {
            Clear();

            WriteLine("========================================");
            WriteLine("           QUIZ MANAGEMENT");
            WriteLine("========================================");
            WriteLine();
            WriteLine("1 - Show Quizzes");
            WriteLine("2 - Add Quiz");
            WriteLine("3 - Remove Quiz");
            WriteLine("4 - Edit Quiz Title");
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
                    case '1': ShowQuizzes(quizManager); break;
                    case '2': AddQuiz(quizManager); break;
                    case '3': RemoveQuiz(quizManager); break;
                    case '4': EditQuiz(quizManager); break;
                    case '0': return;
                    default: throw new ArgumentException("Invalid choice!");
                }
            }
            catch (Exception ex) {ShowError(ex.Message); }
            Pause();
        }
    }

    private static void ShowQuizzes(QuizManager quizManager)
    {
        Clear();
        quizManager.ShowQuizList();
    }

    private static void AddQuiz(QuizManager quizManager)
    {
        Clear();

        WriteLine("========== ADD QUIZ ==========\n");

        Write("Enter quiz title: ");
        string? title = ReadLine();

        Quiz quiz = new Quiz(title);

        quizManager.AddQuiz(quiz);

        Storage.SaveQuizzes(quizManager.Quizzes);

        WriteLine("\nQuiz added successfully!");
    }

    private static void RemoveQuiz(QuizManager quizManager)
    {
        Clear();

        WriteLine("========== REMOVE QUIZ ==========\n");

        quizManager.ShowQuizList();

        Write("\nEnter quiz number: ");

        if (!int.TryParse(ReadLine(), out int quizIndex)) throw new ArgumentException("Wrong quiz choice!");

        if (quizIndex < 1 || quizIndex > quizManager.Quizzes.Count) throw new ArgumentException("Wrong quiz choice!");

        Quiz quiz = quizManager.Quizzes[quizIndex - 1];

        WriteLine($"\nSelected quiz: {quiz.Title}");

        Write("Are you sure you want to remove this quiz? (y/n): ");

        string? confirm = ReadLine()?.Trim().ToLower();

        if (confirm != "y")
        {
            WriteLine("\nOperation cancelled.");
            return;
        }

        quizManager.RemoveQuiz(quiz.Title);

        Storage.SaveQuizzes(quizManager.Quizzes);

        WriteLine("\nQuiz removed successfully!");
    }

    private static void EditQuiz(QuizManager quizManager)
    {
        Clear();

        WriteLine("========== EDIT QUIZ ==========\n");

        quizManager.ShowQuizList();

        Write("\nEnter quiz number: ");

        if (!int.TryParse(ReadLine(), out int quizIndex)) throw new ArgumentException("Wrong quiz choice!");

        if (quizIndex < 1 || quizIndex > quizManager.Quizzes.Count) throw new ArgumentException("Wrong quiz choice!");

        Quiz quiz = quizManager.Quizzes[quizIndex - 1];

        WriteLine($"\nCurrent title: {quiz.Title}");

        Write("Enter new title: ");
        string? newTitle = ReadLine();

        quizManager.EditQuizTitle(quiz.Title, newTitle);

        Storage.SaveQuizzes(quizManager.Quizzes);

        WriteLine("\nQuiz title changed successfully!");
    }

    // QUSTION MANAGER

    private static void QuestionManagement(QuizManager quizManager)
    {
        while (true)
        {
            Clear();

            WriteLine("========================================");
            WriteLine("        QUESTION MANAGEMENT");
            WriteLine("========================================");
            WriteLine();
            WriteLine("1 - Add Question");
            WriteLine("2 - Remove Question");
            WriteLine("3 - Edit Question");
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
                    case '1': AddQuestion(quizManager); break;
                    case '2': RemoveQuestion(quizManager); break;
                    case '3': EditQuestion(quizManager); break;
                    case '0': return;
                    default: throw new ArgumentException("Invalid choice!");
                }
            }
            catch (Exception ex) { ShowError(ex.Message); }
            Pause();
        }
    }

    private static void AddQuestion(QuizManager quizManager)
    {
        Clear();

        quizManager.ShowQuizList();

        Write("\nEnter quiz number: ");

        if (!int.TryParse(ReadLine(), out int quizIndex)) throw new ArgumentException("Wrong quiz choice!");

        if (quizIndex < 1 || quizIndex > quizManager.Quizzes.Count) throw new ArgumentException("Wrong quiz choice!");

        Quiz quiz = quizManager.Quizzes[quizIndex - 1];

        WriteLine($"\nSelected quiz: {quiz.Title}");

        Write("\nEnter question text: ");
        string? text = ReadLine();

        Question question = new Question(text);

        quiz.AddQuestion(question.Text);

        Storage.SaveQuizzes(quizManager.Quizzes);

        WriteLine("\nQuestion added successfully!");
    }

    private static void RemoveQuestion(QuizManager quizManager)
    {
        Clear();

        quizManager.ShowQuizList();

        Write("\nEnter quiz number: ");

        if (!int.TryParse(ReadLine(), out int quizIndex)) throw new ArgumentException("Wrong quiz choice!");

        if (quizIndex < 1 || quizIndex > quizManager.Quizzes.Count) throw new ArgumentException("Wrong quiz choice!");

        Quiz quiz = quizManager.Quizzes[quizIndex - 1];

        if (quiz.Questions.Count == 0) throw new ArgumentException("Question list is empty!");

        WriteLine($"\nQuiz: {quiz.Title}\n");

        for (int i = 0; i < quiz.Questions.Count; i++)
        {
            WriteLine($"{i + 1}. {quiz.Questions[i].Text}");
        }

        Write("\nEnter question number: ");

        if (!int.TryParse(ReadLine(), out int questionIndex)) throw new ArgumentException("Wrong question choice!");

        if (questionIndex < 1 || questionIndex > quiz.Questions.Count) throw new ArgumentException("Wrong question choice!");

        Question question = quiz.Questions[questionIndex - 1];

        quiz.RemoveQuestion(question.Text);

        Storage.SaveQuizzes(quizManager.Quizzes);

        WriteLine("\nQuestion removed successfully!");
    }

    private static void EditQuestion(QuizManager quizManager)
    {
        Clear();

        quizManager.ShowQuizList();

        Write("\nEnter quiz number: ");

        if (!int.TryParse(ReadLine(), out int quizIndex)) throw new ArgumentException("Wrong quiz choice!");

        if (quizIndex < 1 || quizIndex > quizManager.Quizzes.Count) throw new ArgumentException("Wrong quiz choice!");

        Quiz quiz = quizManager.Quizzes[quizIndex - 1];

        if (quiz.Questions.Count == 0) throw new ArgumentException("Question list is empty!");

        WriteLine($"\nQuiz: {quiz.Title}\n");

        for (int i = 0; i < quiz.Questions.Count; i++)
        {
            WriteLine($"{i + 1}. {quiz.Questions[i].Text}");
        }

        Write("\nEnter question number: ");

        if (!int.TryParse(ReadLine(), out int questionIndex)) throw new ArgumentException("Wrong question choice!");

        if (questionIndex < 1 || questionIndex > quiz.Questions.Count) throw new ArgumentException("Wrong question choice!");

        Question question = quiz.Questions[questionIndex - 1];

        WriteLine($"\nCurrent question: {question.Text}");

        Write("Enter new question text: ");
        string? newText = ReadLine();

        question.SetQuestionText(newText);

        Storage.SaveQuizzes(quizManager.Quizzes);

        WriteLine("\nQuestion edited successfully!");
    }

    // ANSWER MANAGER
    private static void AnswerManagement(QuizManager quizManager)
    {
        while (true)
        {
            Clear();

            WriteLine("========================================");
            WriteLine("         ANSWER MANAGEMENT");
            WriteLine("========================================");
            WriteLine();
            WriteLine("1 - Add Answer");
            WriteLine("2 - Remove Answer");
            WriteLine("3 - Edit Answer");
            WriteLine("4 - Change Correct Status");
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
                    case '1': AddAnswer(quizManager); break;
                    case '2': RemoveAnswer(quizManager); break;
                    case '3': EditAnswer(quizManager); break;
                    case '4': ChangeCorrectStatus(quizManager); break;
                    case '0': return;
                    default: throw new ArgumentException("Invalid choice!");
                }
            }
            catch (Exception ex) {ShowError(ex.Message);}
            Pause();
        }
    }

    private static void AddAnswer(QuizManager quizManager)
    {
        Clear();

        quizManager.ShowQuizList();

        Write("\nEnter quiz number: ");

        if (!int.TryParse(ReadLine(), out int quizIndex)) throw new ArgumentException("Wrong quiz choice!");

        if (quizIndex < 1 || quizIndex > quizManager.Quizzes.Count) throw new ArgumentException("Wrong quiz choice!");

        Quiz quiz = quizManager.Quizzes[quizIndex - 1];

        if (quiz.Questions.Count == 0) throw new ArgumentException("This quiz has no questions!");

        WriteLine($"\nQuiz: {quiz.Title}\n");

        for (int i = 0; i < quiz.Questions.Count; i++)
        {
            WriteLine($"{i + 1}. {quiz.Questions[i].Text}");
        }

        Write("\nEnter question number: ");

        if (!int.TryParse(ReadLine(), out int questionIndex)) throw new ArgumentException("Wrong question choice!");

        if (questionIndex < 1 || questionIndex > quiz.Questions.Count) throw new ArgumentException("Wrong question choice!");

        Question question = quiz.Questions[questionIndex - 1];

        Write("\nEnter answer text: ");
        string? answer = ReadLine();

        Write("Is this answer correct? (y/n): ");
        string? status = ReadLine()?.Trim().ToLower();

        bool isCorrect = status switch
        {
            "y" => true,
            "n" => false,
            _ => throw new ArgumentException("Enter y or n!")
        };

        question.AddAnswer(answer, isCorrect);

        Storage.SaveQuizzes(quizManager.Quizzes);

        WriteLine("\nAnswer added successfully!");
    }

    private static void RemoveAnswer(QuizManager quizManager)
    {
        Clear();

        quizManager.ShowQuizList();

        Write("\nEnter quiz number: ");

        if (!int.TryParse(ReadLine(), out int quizIndex)) throw new ArgumentException("Wrong quiz choice!");

        if (quizIndex < 1 || quizIndex > quizManager.Quizzes.Count) throw new ArgumentException("Wrong quiz choice!");

        Quiz quiz = quizManager.Quizzes[quizIndex - 1];

        if (quiz.Questions.Count == 0) throw new ArgumentException("This quiz has no questions!");

        WriteLine($"\nQuiz: {quiz.Title}\n");

        for (int i = 0; i < quiz.Questions.Count; i++)
        {
            WriteLine($"{i + 1}. {quiz.Questions[i].Text}");
        }

        Write("\nEnter question number: ");

        if (!int.TryParse(ReadLine(), out int questionIndex)) throw new ArgumentException("Wrong question choice!");

        if (questionIndex < 1 || questionIndex > quiz.Questions.Count) throw new ArgumentException("Wrong question choice!");

        Question question = quiz.Questions[questionIndex - 1];

        if (question.Answers.Count == 0) throw new ArgumentException("Answer list is empty!");

        WriteLine("\nAnswers:");

        for (int i = 0; i < question.Answers.Count; i++)
        {
            WriteLine($"{i + 1}. {question.Answers[i].Text}");
        }

        Write("\nEnter answer number: ");

        if (!int.TryParse(ReadLine(), out int answerIndex)) throw new ArgumentException("Wrong answer choice!");

        if (answerIndex < 1 || answerIndex > question.Answers.Count) throw new ArgumentException("Wrong answer choice!");

        string answerText = question.Answers[answerIndex - 1].Text;

        question.RemoveAnswer(answerText);

        Storage.SaveQuizzes(quizManager.Quizzes);

        WriteLine("\nAnswer removed successfully!");
    }

    private static void EditAnswer(QuizManager quizManager)
    {
        Clear();

        quizManager.ShowQuizList();

        Write("\nEnter quiz number: ");

        if (!int.TryParse(ReadLine(), out int quizIndex)) throw new ArgumentException("Wrong quiz choice!");

        if (quizIndex < 1 || quizIndex > quizManager.Quizzes.Count) throw new ArgumentException("Wrong quiz choice!");

        Quiz quiz = quizManager.Quizzes[quizIndex - 1];

        if (quiz.Questions.Count == 0) throw new ArgumentException("This quiz has no questions!");

        WriteLine($"\nQuiz: {quiz.Title}\n");

        for (int i = 0; i < quiz.Questions.Count; i++)
        {
            WriteLine($"{i + 1}. {quiz.Questions[i].Text}");
        }

        Write("\nEnter question number: ");

        if (!int.TryParse(ReadLine(), out int questionIndex)) throw new ArgumentException("Wrong question choice!");

        if (questionIndex < 1 || questionIndex > quiz.Questions.Count) throw new ArgumentException("Wrong question choice!");

        Question question = quiz.Questions[questionIndex - 1];

        if (question.Answers.Count == 0) throw new ArgumentException("Answer list is empty!");

        WriteLine("\nAnswers:");

        for (int i = 0; i < question.Answers.Count; i++)
        {
            WriteLine($"{i + 1}. {question.Answers[i].Text}");
        }

        Write("\nEnter answer number: ");

        if (!int.TryParse(ReadLine(), out int answerIndex)) throw new ArgumentException("Wrong answer choice!");

        if (answerIndex < 1 || answerIndex > question.Answers.Count) throw new ArgumentException("Wrong answer choice!");

        string oldAnswer = question.Answers[answerIndex - 1].Text;

        Write("Enter new answer text: ");
        string? newAnswer = ReadLine();

        question.SetAnswer(oldAnswer, newAnswer, question.Answers[answerIndex - 1].IsCorrect);

        Storage.SaveQuizzes(quizManager.Quizzes);

        WriteLine("\nAnswer edited successfully!");
    }

    private static void ChangeCorrectStatus(QuizManager quizManager)
    {
        Clear();

        quizManager.ShowQuizList();

        Write("\nEnter quiz number: ");

        if (!int.TryParse(ReadLine(), out int quizIndex)) throw new ArgumentException("Wrong quiz choice!");

        if (quizIndex < 1 || quizIndex > quizManager.Quizzes.Count) throw new ArgumentException("Wrong quiz choice!");

        Quiz quiz = quizManager.Quizzes[quizIndex - 1];

        if (quiz.Questions.Count == 0) throw new ArgumentException("This quiz has no questions!");

        WriteLine($"\nQuiz: {quiz.Title}\n");

        for (int i = 0; i < quiz.Questions.Count; i++)
        {
            WriteLine($"{i + 1}. {quiz.Questions[i].Text}");
        }

        Write("\nEnter question number: ");

        if (!int.TryParse(ReadLine(), out int questionIndex)) throw new ArgumentException("Wrong question choice!");

        if (questionIndex < 1 || questionIndex > quiz.Questions.Count) throw new ArgumentException("Wrong question choice!");

        Question question = quiz.Questions[questionIndex - 1];

        if (question.Answers.Count == 0) throw new ArgumentException("Answer list is empty!");

        WriteLine("\nAnswers:");

        for (int i = 0; i < question.Answers.Count; i++)
        {
            WriteLine($"{i + 1}. {question.Answers[i].Text} " + $"[{(question.Answers[i].IsCorrect ? "Correct" : "Wrong")}]");
        }

        Write("\nEnter answer number: ");

        if (!int.TryParse(ReadLine(), out int answerIndex)) throw new ArgumentException("Wrong answer choice!");

        if (answerIndex < 1 || answerIndex > question.Answers.Count) throw new ArgumentException("Wrong answer choice!");

        Answer answer = question.Answers[answerIndex - 1];

        answer.SetCorrectAnswer(!answer.IsCorrect);

        Storage.SaveQuizzes(quizManager.Quizzes);

        WriteLine($"\nAnswer status changed to: " + $"{(answer.IsCorrect ? "Correct" : "Wrong")}"
        );
    }

    // SUPPORT
    private static void ShowError(string message) => WriteLine($"\nError: {message}");    

    private static void Pause()
    {
        Write("\nPress any key to continue...");
        ReadKey();
    }
}