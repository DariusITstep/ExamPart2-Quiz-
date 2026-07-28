internal class Answer
{
    public string Text { get; set; } = string.Empty;
    public bool IsCorrect { get; set; }

    public Answer() { }

    public Answer(string text, bool isCorrect)
    {
        Text = string.IsNullOrWhiteSpace(text) || text.Length > 100
            ? throw new ArgumentException("Wrong answer text!")
            : text;

        IsCorrect = isCorrect;
    }

    public void SetCorrectAnswer(bool status) => IsCorrect = status;

    public override string ToString() => $"Correct status: {IsCorrect}, Answer: {Text}";
}