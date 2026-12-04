class Video
{
    private string _title;
    private string _author;
    private int _seconds;
    private List<Comment> _comments;

    public Video(string title, string author, int seconds)
    {
        _title = title;
        _author = author;
        _seconds = seconds;
        _comments = new List<Comment>();
    }

    public void StoreComments(Comment comment)
    {
        _comments.Add(comment);
    }

    public string GetVideoInfo()
    {
        return $"{_title} by {_author} - {_seconds} seconds - {CountComments()} comments";
    }

    public List<Comment> GetComments()
    {
        return _comments; 
    }

    public int CountComments()
    {
        int count = 0;

        foreach (Comment comment in _comments)
        {
            count += 1;
        }

        return count;
    }
}