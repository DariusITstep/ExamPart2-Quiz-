namespace ExamPart2_Quiz_;

internal class Program
{
    static void Main(string[] args)
    {
        UserManager userManager = new();
        QuizManager quizManager = new();
        Admin admin = new();

        userManager.Users.AddRange(Storage.LoadUsers());
        quizManager.Quizzes.AddRange(Storage.LoadQuizzes());
        admin = Storage.LoadAdmin();

        UI ui = new UI(userManager, quizManager, admin);
        ui.StartApplication();
    }
}
