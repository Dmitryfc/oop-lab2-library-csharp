namespace LibraryApp;

public class EBook : Book
{
    protected double _sizeMb;
    protected string _format = "";
    private double originalSizeMb;

    public double SizeMb
    {
        get 
        { 
            return _sizeMb; 
        }
        set
        {
            if (!double.IsFinite(value) || value <= 0)
            {
                throw new ArgumentException(
                    "Размер файла должен быть положительным числом.");
            }

            _sizeMb = value;
        }
    }

    public string Format
    {
        get 
        { 
            return _format; 
        }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException(
                    "Формат не должен быть пустым.");
            }

            _format = value;
        }
    }

    public EBook(
        string title, string author, double sizeMb, string format)
        : base(0, title, author)
    {
        SizeMb = sizeMb;
        Format = format;
        originalSizeMb = sizeMb;
    }

    public EBook(string title, string author)
        : this(title, author, 1.0, "PDF")
    {
    }

    public EBook()
        : this("Без названия", "Неизвестен", 1.0, "PDF")
    {
    }

    public EBook(EBook other)
        : base(other)
    {
        SizeMb = other.SizeMb;
        Format = other.Format;
        originalSizeMb = other.originalSizeMb;
    }

    public bool IsCompact()
    {
        return SizeMb < 10;
    }

    public bool IsPdf()
    {
        return Format == "PDF";
    }

    public void Compress(double reductionMb)
    {
        if (!double.IsFinite(reductionMb)
            || reductionMb <= 0
            || reductionMb >= SizeMb)
        {
            throw new ArgumentException(
                "Уменьшение должно быть больше нуля и меньше размера файла.");
        }

        SizeMb = SizeMb - reductionMb;
    }

    public void ChangeFormat()
    {
        if (IsPdf())
        {
            Format = "EPUB";
        }
        else
        {
            Format = "PDF";
        }
    }

    public override string Type()
    {
        return "Электронная книга";
    }

    public override string Description()
    {
        return ShortInfo()
            + ", размер: " + SizeMb + " МБ"
            + ", формат: " + Format;
    }

    public override void ChangeProperty()
    {
        ChangeFormat();
    }

    public override void Restore()
    {
        SizeMb = originalSizeMb;
    }
    public override string Feature()
    {
        if (IsCompact())
        {
            return "Компактная электронная книга";
        }

        return "Большая электронная книга";
    }
}
