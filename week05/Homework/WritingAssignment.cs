public class WritingClass : Assignment
{
    private string _title;

    public WritingClass(string name, string topic, string title) : base(name, topic)
    {
        _title = title;
    }

    public string GetWritingInfo()
    {
        return $"{_title} by {_studentName}";
    }
}
