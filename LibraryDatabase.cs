using Npgsql;

namespace LibraryApp;

public class LibraryDatabase
{
    private readonly string connectionString;

    public LibraryDatabase(string password)
    {
        var builder = new NpgsqlConnectionStringBuilder();

        builder.Host = "localhost";
        builder.Port = 5433;
        builder.Database = "library_lab2";
        builder.Username = "postgres";
        builder.Password = password;

        connectionString = builder.ConnectionString;
    }

    public void CheckConnection()
    {
        using NpgsqlConnection connection =
            new NpgsqlConnection(connectionString);

        connection.Open();
    }


public void AddBook(Book book)
{
    using NpgsqlConnection connection =
        new NpgsqlConnection(connectionString);

    connection.Open();

    using NpgsqlTransaction transaction = connection.BeginTransaction();

    string bookSql = """
        INSERT INTO books (title, author)
        VALUES (@title, @author)
        RETURNING id
        """;

    using NpgsqlCommand bookCommand =
        new NpgsqlCommand(bookSql, connection, transaction);

    bookCommand.Parameters.AddWithValue("title", book.Title);
    bookCommand.Parameters.AddWithValue("author", book.Author);

    long bookId = (long)bookCommand.ExecuteScalar()!;

    if (book is PrintedBook printedBook)
    {
        string printedSql = """
            INSERT INTO printed_books (book_id, pages, hardcover, damaged)
            VALUES (@id, @pages, @hardcover, @damaged)
            """;

        using NpgsqlCommand command =
            new NpgsqlCommand(printedSql, connection, transaction);

        command.Parameters.AddWithValue("id", bookId);
        command.Parameters.AddWithValue("pages", printedBook.Pages);
        command.Parameters.AddWithValue("hardcover", printedBook.Hardcover);
        command.Parameters.AddWithValue("damaged", printedBook.Damaged);

        command.ExecuteNonQuery();
    }
    else if (book is EBook electronicBook)
    {
        string ebookSql = """
            INSERT INTO ebooks (book_id, size_mb, format)
            VALUES (@id, @size, @format)
            """;

        using NpgsqlCommand command =
            new NpgsqlCommand(ebookSql, connection, transaction);

        command.Parameters.AddWithValue("id", bookId);
        command.Parameters.AddWithValue("size", electronicBook.SizeMb);
        command.Parameters.AddWithValue("format", electronicBook.Format);

        command.ExecuteNonQuery();
    }
    else
    {
        throw new ArgumentException("Неизвестный тип книги.");
    }

    transaction.Commit();
    book.Id = bookId;
}

public List<Book> GetBooks()
{
    List<Book> books = new List<Book>();

    using NpgsqlConnection connection =
        new NpgsqlConnection(connectionString);

    connection.Open();

    string sql = """
        SELECT
            b.id,
            b.title,
            b.author,
            p.pages,
            p.hardcover,
            p.damaged,
            e.size_mb,
            e.format
        FROM books b
        LEFT JOIN printed_books p ON p.book_id = b.id
        LEFT JOIN ebooks e ON e.book_id = b.id
        ORDER BY b.id
        """;

    using NpgsqlCommand command = new NpgsqlCommand(sql, connection);
    using NpgsqlDataReader reader = command.ExecuteReader();

    while (reader.Read())
    {
        long id = reader.GetInt64(0);
        string title = reader.GetString(1);
        string author = reader.GetString(2);

        Book book;

        if (!reader.IsDBNull(3) && reader.IsDBNull(6))
        {
            int pages = reader.GetInt32(3);
            bool hardcover = reader.GetBoolean(4);
            bool damaged = reader.GetBoolean(5);

            PrintedBook printedBook =
                new PrintedBook(title, author, pages, hardcover);

            printedBook.Damaged = damaged;
            book = printedBook;
        }
        else if (reader.IsDBNull(3) && !reader.IsDBNull(6))
        {
            double sizeMb = reader.GetDouble(6);
            string format = reader.GetString(7);

            book = new EBook(title, author, sizeMb, format);
        }
        else
        {
            throw new InvalidOperationException(
                $"Для книги с ID {id} указан неверный тип.");
        }

        book.Id = id;
        books.Add(book);
    }

    return books;
}
public void DeleteBook(long id) 
{
    using NpgsqlConnection connection =
        new NpgsqlConnection(connectionString);

    connection.Open();

    string sql = "DELETE FROM books WHERE id = @id";

    using NpgsqlCommand command =
        new NpgsqlCommand(sql, connection);

    command.Parameters.AddWithValue("id", id);

    int deletedRows = command.ExecuteNonQuery();

    if (deletedRows == 0)
    {
        throw new InvalidOperationException(
            "Книга не найдена в базе данных.");
    }
}
public string AddCoAuthor(long bookId, string coAuthor)
{
    if (string.IsNullOrWhiteSpace(coAuthor))
    {
        throw new ArgumentException("Введите имя соавтора");
    }

    using NpgsqlConnection connection = new NpgsqlConnection(connectionString);
    connection.Open();

    string sql = """
        UPDATE books
        SET author = author || ', ' || @coAuthor
        WHERE id = @id
        RETURNING author
        """;

    using NpgsqlCommand command = new NpgsqlCommand(sql, connection);
    command.Parameters.AddWithValue("id", bookId);
    command.Parameters.AddWithValue("coAuthor", coAuthor.Trim());

    object? result = command.ExecuteScalar();
    if (result == null)
    {
        throw new InvalidOperationException("Ошибкач.");
    }

    return (string)result;
}

public int DeletePages(long bookId, int count)
{
    if (count <= 0)
    {
        throw new ArgumentException("НЕВЕРНО.");
    }

    using NpgsqlConnection connection = new NpgsqlConnection(connectionString);
    connection.Open();
    string sql = """
        UPDATE printed_books
        SET pages = pages - @count
        WHERE book_id = @id AND pages > @count
        RETURNING pages
        """;
    using NpgsqlCommand command = new NpgsqlCommand(sql, connection);
    command.Parameters.AddWithValue("id", bookId);
    command.Parameters.AddWithValue("count", count);

    object? result = command.ExecuteScalar();
    if (result == null)
    {
        throw new InvalidOperationException("ошибка");
    }
    
    return (int)result;
}

public double CompressBook(long bookId, double reductionMb)
{
    if (!double.IsFinite(reductionMb) || reductionMb <= 0)
    {
        throw new ArgumentException("Неверное число");
    }
    using NpgsqlConnection connection = new NpgsqlConnection(connectionString);
    connection.Open();
    string sql = """
        UPDATE ebooks
        SET size_mb = size_mb - @reduction
        WHERE book_id = @id AND size_mb > @reduction
        RETURNING size_mb
        """;
    using NpgsqlCommand command = new NpgsqlCommand(sql, connection);
    command.Parameters.AddWithValue("id", bookId);
    command.Parameters.AddWithValue("reduction", reductionMb);

    object? result = command.ExecuteScalar();
    if (result == null)
    {
        throw new InvalidOperationException(
            "Ошибка");
    }
    return (double)result;
}

public void UpdateBook(Book book) 
{
    using NpgsqlConnection connection =
        new NpgsqlConnection(connectionString);

    connection.Open();

    using NpgsqlTransaction transaction =
        connection.BeginTransaction();

    string bookSql = """
        UPDATE books
        SET title = @title,
            author = @author
        WHERE id = @id
        """;

    using NpgsqlCommand bookCommand =
        new NpgsqlCommand(bookSql, connection, transaction);

    bookCommand.Parameters.AddWithValue("id", book.Id);
    bookCommand.Parameters.AddWithValue("title", book.Title);
    bookCommand.Parameters.AddWithValue("author", book.Author);

    int bookRows = bookCommand.ExecuteNonQuery();

    if (bookRows == 0)
    {
        throw new InvalidOperationException(
            "Книга не найдена в базе данных.");
    }

    using NpgsqlCommand detailsCommand =
        new NpgsqlCommand("", connection, transaction);

    if (book is PrintedBook printedBook)
    {
        detailsCommand.CommandText = """
            UPDATE printed_books
            SET pages = @pages,
                hardcover = @hardcover,
                damaged = @damaged
            WHERE book_id = @id
            """;

        detailsCommand.Parameters.AddWithValue("pages", printedBook.Pages);
        detailsCommand.Parameters.AddWithValue("hardcover", printedBook.Hardcover);
        detailsCommand.Parameters.AddWithValue("damaged", printedBook.Damaged);
    }
    else if (book is EBook electronicBook)
    {
        detailsCommand.CommandText = """
            UPDATE ebooks
            SET size_mb = @size,
                format = @format
            WHERE book_id = @id
            """;

        detailsCommand.Parameters.AddWithValue("size", electronicBook.SizeMb);
        detailsCommand.Parameters.AddWithValue("format", electronicBook.Format);
    }
    else
    {
        throw new ArgumentException("Неизвестный тип книги.");
    }

    detailsCommand.Parameters.AddWithValue("id", book.Id);

    int detailsRows = detailsCommand.ExecuteNonQuery();

    if (detailsRows == 0)
    {
        throw new InvalidOperationException(
            "Данные книги не найдены в базе данных.");
    }

    transaction.Commit();
}

}
