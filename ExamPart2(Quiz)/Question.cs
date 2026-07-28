internal class Question
{
    public string Text { get; set; }
    public List<Answer> Answers { get; set; } = new();

    public Question() {}
    public Question(string text)
    {
        Text = (string.IsNullOrWhiteSpace(text) || text.Length > 100) ? throw new ArgumentException("Wrong question text!") : text;
    }

    public void SetQuestionText(string text)
    {
        Text = (string.IsNullOrWhiteSpace(text) || text.Length > 100) ? throw new ArgumentException("Wrong question text!") : text;
    }

    public void AddAnswer(string answer, bool status)
    {
        if (Answers.Count == 4) throw new ArgumentException("Max 4-th answers in one question!");
        if (Answers.Any(a => a.Text == answer)) throw new ArgumentException("This answer alredy exist!");

        Answers.Add(new Answer(answer, status));
    }
    public void RemoveAnswer(string answer)
    {
        if (Answers.Count == 0) throw new ArgumentException("List of answers is empty!");
        if (Answers.Count <= 2) throw new ArgumentException("Question must have min 2 answers!");

        Answer? temp = Answers.FirstOrDefault(a => a.Text == answer);
        if (temp == null) throw new ArgumentException("Entered answer not found!");
        else Answers.Remove(temp);        
    }    

    public void SetAnswer(string oldAnswer, string newAnswer, bool status)
    {
        if (Answers.Count == 0) throw new ArgumentException("List of answers is empty!");
        if (oldAnswer == newAnswer) throw new ArgumentException("New and old answers is equoal!");

        Answer? temp = Answers.FirstOrDefault(a => a.Text == oldAnswer);
        if (temp == null) throw new ArgumentException("Entered answer not found!");
        else
        {
            Answers.Remove(temp);
            Answers.Add(new Answer(newAnswer, status));
        }
    }

    public void SetAnswerCorrectStatus(string answerText, bool status)
    {
        if (Answers.Count == 0) throw new ArgumentException("List of answers is empty!");

        Answer? answer = Answers.FirstOrDefault(a => a.Text == answerText);

        if (answer == null) throw new ArgumentException("Answer not found!");

        answer.SetCorrectAnswer(status);
    }

    public override string ToString() => $"Question: {Text}\nAnswers:\n{string.Join("\n", Answers)}";    
}