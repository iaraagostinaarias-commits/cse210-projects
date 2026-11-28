public class Video
{
    private string _title;
    private string _author;
    private int _videoLenght;
    private List<Comment> _comments = new List<Comment>();

    public Video(string title, string author, int lenght)
    {
        _title = title;
        _author = author;
        _videoLenght = lenght;
    }

    public void AddComment(Comment comment)
    {
        _comments.Add(comment);
    }

    public int CountComments()
    {
        int commentsCount = 0;
        foreach (Comment comment in _comments)
        {
            commentsCount += 1;
        }
        return commentsCount;
    }

    public string GetTitle()
    {
        return _title;
    }

    public string GetAuthorName()
    {
        return _author;
    }

    public int GetVideoLength()
    {
        return _videoLenght;
    }

    public List<Comment> GetComments()
    {
        return _comments;
    }
}
