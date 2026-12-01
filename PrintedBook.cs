namespace LibraryApp;

public class PrintedBook : Book
{
    protected int _pages;
    protected bool _hardcover;
    protected bool _damaged;

    public int Pages
    {
        get 
        { 
            return _pages; 
        }
        set
        {
            if (value <= 0)
            {
                throw new ArgumentException(
                    "Количество страниц должно быть положительным.");
            }

            _pages = value;
        }
    }

    public bool Hardcover
    {
        get 
        { 
            return _hardcover;  
        }
        set 
        { 
            _hardcover = value; 
        }
    }

    public bool Damaged
    {
        get 
        { 
            return _damaged; 
        }
        set 
        { 
            _damaged = value; 
        }
    }

    public PrintedBook(
        string title, string author, int pages, bool hardcover)
        : base(0, title, author)
    {
        Pages = pages;
        Hardcover = hardcover;
        Damaged = false;
    }
    public PrintedBook(string title, string author)
        : this(title, author, 100, false)
    {
    }
    public PrintedBook()
        : this("Без названия", "Неизвестен", 100, false)
    {
    }

    public PrintedBook(PrintedBook other)
        : base(other)
    {
        Pages = other.Pages;
        Hardcover = other.Hardcover;
        Damaged = other.Damaged;
    }

    public bool IsLong()
    {
        return Pages > 300;
    }

    public string BindingName()
    {
        if (Hardcover)
        {
            return "Твёрдый";
        }

        return "Мягкий";
    }

    public void DeletePages(int count)
    {
        if (count <= 0 || count >= Pages)
        {
            throw new ArgumentException(
                "Количество страниц должно быть больше нуля и меньше числа страниц в книге.");
        }

        Pages -= count;
    }

    public void Damage()
    {
        Damaged = true;
    }

    public void Repair()
    {
        Damaged = false;
    }

    public override string Type()
    {
        return "Печатная книга";
    }

    public override string Description()
    {
        string condition;

        if (Damaged)
        {
            condition = "повреждена";
        }
        else
        {
            condition = "в хорошем состоянии";
        }

        return ShortInfo()
            + ", страниц: " + Pages
            + ", переплёт: " + BindingName()
            + ", состояние: " + condition;
    }

    public override void ChangeProperty()
    {
        Hardcover = !Hardcover;
    }
    public override void Restore()
    {
        Damaged = false;
    }

    public override string Feature()
    {
        if (IsLong())
        {
            return "Объёмная печатная книга";
        }

        return "Небольшая печатная книга";
    }
}
