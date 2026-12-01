namespace LibraryApp;

public abstract class Book
{
    protected string _title = "";
    protected string _author = "";

    protected long _id;

    public long Id
    {
        get { return _id; }
        set { _id = value; }
    }
    public string Title
    {
        get 
        { 
            return _title; 
        }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Название не должно быть пустым.");
            }
            _title = value;
        }
    }

    public string Author
    {
        get 
        { 
            return _author; 
        }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Автор не должен быть пустым.");
            }

            _author = value;
        }
    }

    public Book() : this(0, "Без названия", "Неизвестен")
    {
    }

    public Book(Book other) : this(other.Id, other.Title, other.Author)
    {
    }

    public Book(long id, string title, string author)
    {
        Id = id;
        Title = title;
        Author = author;
    }
    public void Rename(string newTitle) // собств
    {
        Title = newTitle;
    }

    public void ChangeAuthor(string newAuthor) // собств
    {
        Author = newAuthor;
    }
    public string ShortInfo() // собств
    {
        return Title + " / " + Author;
    }

    public bool IsSameAuthor(Book other) // собств
    {
        return Author == other.Author;
    }

    public void AddCoAuthor(string coAuthor)
    {
    if (string.IsNullOrWhiteSpace(coAuthor))
        {
            throw new ArgumentException("Введите имя соавтора.");
        }
        Author = Author + ", " + coAuthor.Trim();
    }


    public abstract string Type();
    public abstract string Description();
    public abstract void ChangeProperty();
    public abstract string Feature();

    public abstract void Restore();
}
