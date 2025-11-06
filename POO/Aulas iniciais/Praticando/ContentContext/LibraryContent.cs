namespace Praticando.ContentContext;

public abstract class LibraryContent
{
    public LibraryContent()
    {
        
    }
    public Guid Id { get; set; }
    public string Title { get; set; }
    public string Author { get; set; }
}