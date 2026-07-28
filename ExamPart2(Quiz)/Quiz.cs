internal class Quiz
{
    public string Title { get; set; }
    public List<Question> Questions { get; set; } = new();

    public Quiz() { }

    public Quiz(string title)
    {
        Title = string.IsNullOrWhiteSpace(title) || title.Length > 100
            ? throw new ArgumentException("Wrong quiz title!")
            : title;
    }

    public void SetTitle(string newTitle)
    {
        if (string.IsNullOrWhiteSpace(newTitle) || newTitle.Length > 100) throw new ArgumentException("Wrong quiz title!");
        Title = newTitle;
    }

    public void AddQuestion(string text)
    {
        if (Questions.Any(q => q.Text == text)) throw new ArgumentException("This question already exists!");
        Questions.Add(new Question(text));
    }

    public void RemoveQuestion(string text)
    {
        if (Questions.Count == 0) throw new ArgumentException("Question list is empty!");

        Question? question = Questions.FirstOrDefault(q => q.Text == text);

        if (question == null) throw new ArgumentException("Question not found!");

        Questions.Remove(question);
    }

    public void EditQuestion(string oldText, string newText)
    {
        if (Questions.Count == 0) throw new ArgumentException("Question list is empty!");

        if (oldText == newText) throw new ArgumentException("New and old questions are equal!");

        Question? question = Questions.FirstOrDefault(q => q.Text == oldText);

        if (question == null) throw new ArgumentException("Question not found!");

        if (Questions.Any(q => q.Text == newText)) throw new ArgumentException("This question already exists!");

        question.SetQuestionText(newText);
    }

    public override string ToString() => $"Quiz: {Title}\nQuestions: {Questions.Count}";
}