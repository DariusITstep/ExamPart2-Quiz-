using static System.Console;

internal static class Game
{

    public static void StartQuiz(User user, Quiz quiz)
    {
        if (quiz.Questions.Count == 0) throw new ArgumentException($"Quiz '{quiz.Title}' has no questions!");
        int totalAnswers = 0;
        int correctAnswers = 0;

        List<Question> questions = quiz.Questions.OrderBy(_ => Random.Shared.Next()).Take(20).ToList();

        for (int i = 0; i < questions.Count; i++)
        {
            Clear();

            Question question = questions[i];

            List<Answer> answers = question.Answers.OrderBy(_ => Random.Shared.Next()).ToList();

            WriteLine($"Title: {quiz.Title}");

            WriteLine($"\nQuestion {i + 1}: {question.Text}\n");

            for (int j = 0; j < answers.Count; j++)
            {
                WriteLine($"{j + 1}. {answers[j].Text}");
            }

            WriteLine("\nEnter answer numbers separated by spaces.");
            WriteLine("Enter 0 to quit.");
            Write("Your answer: ");

            string? input = ReadLine();

            if (input?.Trim() == "0")
            {
                WriteLine("\nQuiz cancelled.");
                return;
            }

            if (CheckAnswer(answers, input))
            {
                WriteLine("Correct!");
                correctAnswers++;
            }
            else
            {
                WriteLine("Wrong!");
            }

            totalAnswers++;

            Write("Press anykey to continue..."); ReadKey();
        }

        double result = (double)correctAnswers / totalAnswers * 100;

        WriteLine("\nQuiz completed!");
        WriteLine($"Correct answers: {correctAnswers}/{totalAnswers}");
        WriteLine($"Result: {result}%");

        user.AddStatistic(quiz.Title, totalAnswers, correctAnswers);

        user.AddHistory($"{quiz.Title}," +
            $" Answers: {totalAnswers}, " +
            $"Correct: {correctAnswers}, " +
            $"Result: {result}%, Date: {DateTime.Now:dd.MM.yyyy}"
        );       
    }

    private static bool CheckAnswer(List<Answer> answers, string? input)
    {
        if (string.IsNullOrWhiteSpace(input)) return false;

        HashSet<int> selected = new();

        string[] values = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        foreach (string value in values)
        {
            if (!int.TryParse(value, out int index)) return false;
            if (index < 1 || index > answers.Count) return false;
            selected.Add(index);
        }

        HashSet<int> correct = answers.Select((answer, index) => new {answer, index = index + 1})
            .Where(x => x.answer.IsCorrect)
            .Select(x => x.index)
            .ToHashSet();

        return selected.SetEquals(correct);
    }
}