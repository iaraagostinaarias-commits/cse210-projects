public class Comment
{
    private string _userName;
    private string _text;

    public Comment(string name, string text)
    {
        _userName = name;
        _text = text;
    }

    public string GetAuthorName()
    {
        return _userName;
    }

    public string GetComment()
    {
        return _text;
    }
}
