internal class QuizManager
{
    public List<Quiz> Quizzes { get; set; } = new();

    public void EditQuizTitle(string oldTitle, string newTitle)
    {
        if (string.IsNullOrWhiteSpace(newTitle) || newTitle.Length > 100) throw new ArgumentException("Wrong quiz title!");

        Quiz quiz = FindQuiz(oldTitle);

        if (Quizzes.Any(q => q != quiz && q.Title == newTitle)) throw new ArgumentException("This quiz already exists!");

        quiz.SetTitle(newTitle);
    }

    public void AddQuiz(Quiz quiz)
    {
        if (Quizzes.Any(q => q.Title == quiz.Title)) throw new ArgumentException("This quiz already exists!");
        Quizzes.Add(quiz);
    }

    public void RemoveQuiz(string title)
    {
        Quiz? quiz = Quizzes.FirstOrDefault(q => q.Title == title);

        if (quiz == null) throw new ArgumentException("Quiz not found!");
        Quizzes.Remove(quiz);
    }

    public Quiz FindQuiz(string title)
    {
        Quiz? quiz = Quizzes.FirstOrDefault(q => q.Title == title);

        if (quiz == null) throw new ArgumentException("Quiz not found!");
        return quiz;
    }

    public Quiz GetMixedQuiz()
    {
        if (Quizzes.Count == 0) throw new ArgumentException("Quiz list is empty!");

        Quiz mixedQuiz = new Quiz("MixedQuiz");

        foreach (Quiz quiz in Quizzes)
        {
            mixedQuiz.Questions.AddRange(quiz.Questions);
        }       

        return mixedQuiz;
    }

    public void ShowQuizList()
    {
        if (Quizzes.Count == 0) throw new ArgumentException("List is empty!");

        Console.Write("Variants:\n");
        for (int i = 0; i < Quizzes.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {Quizzes[i].Title}");
        }
    }    
}