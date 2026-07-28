using static Validator;

internal class Statistic
{
    public string Title { get; private set; }
    public int TotalAnswers { get; private set; }
    public int CorrectAnswers { get; private set; }
    public DateTime Date { get; private set; }
    public double AverageRes { get; private set; }

    public Statistic(string title)
    {
        Title = IsValidLog(title) ? title : throw new ArgumentException("Wrong title!");

        TotalAnswers = 0;
        CorrectAnswers = 0;
        Date = DateTime.Now.AddSeconds(3);
        AverageRes = 0;
    }

    public void UpdateStatistic(int total, int correct)
    {
        if (total < 0 || correct < 0 || correct > total) throw new ArgumentException("Wrong input answers!");

        TotalAnswers += total;
        CorrectAnswers += correct;

        AverageRes = TotalAnswers == 0 ? 0 : (double)CorrectAnswers / TotalAnswers * 100;
    }

    public override string ToString() =>
        $"Title: {Title}, " +
        $"Total answers: {TotalAnswers}, " +
        $"Correct answers: {CorrectAnswers}, " +
        $"AVG: {AverageRes:F2}%, " +
        $"Time: ({Date} - {DateTime.Now})";
}