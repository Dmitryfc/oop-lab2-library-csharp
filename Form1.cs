namespace LibraryApp;

public partial class Form1 : Form
{
    private LibraryDatabase? database;
    private DataGridView bookList = new DataGridView();
    private List<Book> books = new List<Book>();
    private Button changeButton = new Button();
    private Button deleteButton = new Button();
    private Button damageButton = new Button();
    private Button compareButton = new Button();
    private Button selectFirstButton = new Button();
    private Button infoButton = new Button();
    private Button cloneButton = new Button();
    private Button reloadButton = new Button();
    private Book? firstBookForComparison;
    private Button repairButton = new Button();
    private Button restoreButton = new Button();
    private TextBox titleTextBox = new TextBox();
    private TextBox valueTextBox = new TextBox();
    private Label valueLabel = new Label();
    private Label titleLabel = new Label();
    private Button editButton = new Button();
    private TextBox authorTextBox = new TextBox();
    private Label authorLabel = new Label();
    private ComboBox bookTypeComboBox = new ComboBox();
    private Button addButton = new Button();
    private TextBox compressionTextBox = new TextBox();
    private Label compressionLabel = new Label();
    private Button compressButton = new Button();
    private TextBox pagesToTearTextBox = new TextBox();
    private Button tearPagesButton = new Button();
    private Label pagesToTearLabel = new Label();
    private Label coAuthorLabel = new Label();
    private TextBox coAuthorTextBox = new TextBox();
    private Button addCoAuthorButton = new Button();

    private CheckBox hardcoverCheckBox = new CheckBox();
    private TextBox formatTextBox = new TextBox();
    private Label formatLabel = new Label();
    private int SelectedBookIndex
    {
        get
        {
            if (bookList.SelectedRows.Count == 0)
            {
                return -1;
            }

            return bookList.SelectedRows[0].Index;
        }
        set
        {
            if (value < 0 || value >= bookList.Rows.Count)
            {
                bookList.CurrentCell = null;
                bookList.ClearSelection();
                return;
            }

            bookList.CurrentCell = bookList.Rows[value].Cells[0];
            bookList.Rows[value].Selected = true;
        }
    }
    public Form1()
    {
        InitializeComponent();

     string? password = Environment.GetEnvironmentVariable("LIBRARY_DB_PASSWORD");

    if (string.IsNullOrEmpty(password))
    {
        MessageBox.Show("Не задан пароль PostgreSQL.");
    }
    else
    {
        try
        {
            database = new LibraryDatabase(password);
            database.CheckConnection();
            books = database.GetBooks();

            MessageBox.Show("Подключение к PostgreSQL успешно");
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ошибка подключения: " + ex.Message);
        }
    }   

        Text = "Библиотека";
        ClientSize = new Size(1050, 580);
        bookList.SetBounds(20, 20, 650, 200);
        bookList.ReadOnly = true;
        bookList.AllowUserToAddRows = false;
        bookList.AllowUserToDeleteRows = false;
        bookList.MultiSelect = false;
        bookList.RowHeadersVisible = false;
        bookList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        bookList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

        bookList.Columns.Add("Id", "ID");
        bookList.Columns.Add("Title", "Название");
        bookList.Columns.Add("Author", "Автор");
        bookList.Columns.Add("BookType", "Вид книги");

        foreach (DataGridViewColumn column in bookList.Columns)
        {
            column.SortMode = DataGridViewColumnSortMode.NotSortable;
        }

        Controls.Add(bookList);
        bookList.SelectionChanged += BookList_SelectedIndexChanged;
        damageButton.Text = "Отметить повреждение";
        damageButton.Left = 700;
        damageButton.Top = 20;
        damageButton.Width = 200;
        Controls.Add(damageButton);
        damageButton.Click += DamageButton_Click;
        repairButton.Text = "Отремонтировать";
        repairButton.Left = 700;
        repairButton.Top = 60;
        repairButton.Width = 200;
        Controls.Add(repairButton);
        repairButton.Click += RepairButton_Click;
        compressionLabel.Text = "Уменьшить размер на МБ:";
        compressionLabel.Left = 700;
        compressionLabel.Top = 110;
        compressionLabel.AutoSize = true;
        Controls.Add(compressionLabel);

        compressionTextBox.Left = 700;
        compressionTextBox.Top = 140;
        compressionTextBox.Width = 100;
        Controls.Add(compressionTextBox);

        compressButton.Text = "Сжать файл";
        compressButton.Left = 700;
        compressButton.Top = 175;
        compressButton.Width = 200;
        Controls.Add(compressButton);
        compressButton.Click += CompressButton_Click;
        pagesToTearLabel.Text = "Сколько страниц вырвать:";
        pagesToTearLabel.SetBounds(450, 375, 200, 20);
        Controls.Add(pagesToTearLabel);
        pagesToTearTextBox.SetBounds(450, 400, 100, 25);
        Controls.Add(pagesToTearTextBox);
        tearPagesButton.Text = "Вырвать страницы";
        tearPagesButton.SetBounds(450, 440, 180, 28);
        Controls.Add(tearPagesButton);
        tearPagesButton.Click += TearPagesButton_Click;
        coAuthorLabel.Text = "Имя соавтора:";
        coAuthorLabel.SetBounds(450, 280, 180, 20);
        Controls.Add(coAuthorLabel);
        coAuthorTextBox.SetBounds(450, 305, 180, 25);
        Controls.Add(coAuthorTextBox);
        addCoAuthorButton.Text = "Добавить соавтора";
        addCoAuthorButton.SetBounds(450, 335, 180, 28);
        Controls.Add(addCoAuthorButton);
        addCoAuthorButton.Click += AddCoAuthorButton_Click;
        changeButton.Text = "Изменить свойство";
        changeButton.Left = 20;
        changeButton.Top = 240;
        changeButton.Width = 160;
        Controls.Add(changeButton);
        changeButton.Click += ChangeButton_Click;
        deleteButton.Text = "Удалить книгу";
        deleteButton.Left = 200;
        deleteButton.Top = 240;
        deleteButton.Width = 160;
        Controls.Add(deleteButton);
        infoButton.Text = "Информация о книге";
        infoButton.Left = 380;
        infoButton.Top = 240;
        infoButton.Width = 180;

        Controls.Add(infoButton);
        infoButton.Click += InfoButton_Click;
        cloneButton.Text = "Клонировать";
        cloneButton.SetBounds(700, 365, 220, 28);
        Controls.Add(cloneButton);
        cloneButton.Click += CloneButton_Click;

        reloadButton.Text = "Обновить из БД";
        reloadButton.SetBounds(700, 405, 220, 28);
        Controls.Add(reloadButton);
        reloadButton.Click += ReloadButton_Click;
        restoreButton.Text = "Восстановить книгу";
        restoreButton.SetBounds(700, 445, 220, 28);
        Controls.Add(restoreButton);
        restoreButton.Click += RestoreButton_Click;
        editButton.Text = "Редактировать";
        editButton.Left = 700;
        editButton.Top = 240;
        editButton.Width = 220;
        Controls.Add(editButton);
        editButton.Click += EditButton_Click;
        compareButton.Text = "Сравнить авторов";
        compareButton.Left = 700;
        compareButton.Top = 285;
        compareButton.Width = 220;

        Controls.Add(compareButton);
        compareButton.Click += CompareButton_Click;
        selectFirstButton.Text = "Выбрать первую книгу";
        selectFirstButton.Left = 700;
        selectFirstButton.Top = 325;
        selectFirstButton.Width = 220;

        Controls.Add(selectFirstButton);
        selectFirstButton.Click += SelectFirstButton_Click;
        deleteButton.Click += DeleteButton_Click;
        titleTextBox.Left = 20;
        titleTextBox.Top = 290;
        titleTextBox.Width = 200;
        Controls.Add(titleTextBox);
        titleLabel.Text = "Название:";
        titleLabel.Left = 230;
        titleLabel.Top = 293;
        titleLabel.AutoSize = true;
        Controls.Add(titleLabel);
        authorTextBox.Left = 20;
        authorTextBox.Top = 325;
        authorTextBox.Width = 200;
        Controls.Add(authorTextBox);

        authorLabel.Text = "Автор:";
        authorLabel.Left = 230;
        authorLabel.Top = 328;
        authorLabel.AutoSize = true;
        Controls.Add(authorLabel);
        bookTypeComboBox.Left = 20;
        bookTypeComboBox.Top = 360;
        bookTypeComboBox.Width = 200;
        bookTypeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        bookTypeComboBox.Items.Add("Печатная книга");
        bookTypeComboBox.Items.Add("Электронная книга");
        bookTypeComboBox.SelectedIndex = 0;
        Controls.Add(bookTypeComboBox);
        bookTypeComboBox.SelectedIndexChanged +=
        BookTypeComboBox_SelectedIndexChanged;
        valueTextBox.Left = 20;
        valueTextBox.Top = 400;
        valueTextBox.Width = 200;
        Controls.Add(valueTextBox);

        valueLabel.Text = "Страницы / размеры в МБ:";
        valueLabel.Left = 230;
        valueLabel.Top = 403;
        valueLabel.AutoSize = true;
        Controls.Add(valueLabel);
        hardcoverCheckBox.Text = "Твёрдый переплёт";
        hardcoverCheckBox.Left = 20;
        hardcoverCheckBox.Top = 440;
        hardcoverCheckBox.AutoSize = true;
        Controls.Add(hardcoverCheckBox);
        formatTextBox.Left = 20;
        formatTextBox.Top = 480;
        formatTextBox.Width = 200;
        Controls.Add(formatTextBox);
        formatLabel.Text = "Формат(PDF/EPUB):";
        formatLabel.Left = 230;
        formatLabel.Top = 483;
        formatLabel.AutoSize = true;
        Controls.Add(formatLabel);
        addButton.Text = "Добавить книгу";
        addButton.Left = 20;
        addButton.Top = 520;
        addButton.Width = 160;
        Controls.Add(addButton);
        addButton.Click += AddButton_Click;

        RefreshBookList();
        UpdateBookTypeFields();
    }


    private void CloneButton_Click(object? sender, EventArgs e)
    {
        if (SelectedBookIndex < 0)
        {
            MessageBox.Show("Сначала выберите книгу.");
            return;
        }
        if (database == null)
        {
            MessageBox.Show("Нет подключения к базе данных.");
            return;
        }

        Book original = books[SelectedBookIndex];
        Book copy;
        try
        {
            copy = original switch
            {
                PrintedBook printed => new PrintedBook(printed),
                EBook electronic => new EBook(electronic),
                _ => throw new InvalidOperationException("Неизвестный тип книги.")
            };
            database.AddBook(copy);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось создать копию: " + ex.Message);
            return;
        }

        books.Add(copy);
        RefreshBookList();
        SelectedBookIndex = books.Count - 1;
    }

    private void ReloadButton_Click(object? sender, EventArgs e)
    {
        if (database == null)
        {
            MessageBox.Show("Нет подключения к базе данных.");
            return;
        }

        long? selectedId = SelectedBookIndex >= 0 ? books[SelectedBookIndex].Id : null;
        long? comparisonId = firstBookForComparison?.Id;
        try
        {
            books = database.GetBooks();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось обновить список: " + ex.Message);
            return;
        }

        firstBookForComparison = books.Find(book => book.Id == comparisonId);
        RefreshBookList();
        SelectedBookIndex = books.FindIndex(book => book.Id == selectedId);
        if (selectedId.HasValue && SelectedBookIndex < 0)
        {
            titleTextBox.Clear();
            authorTextBox.Clear();
            valueTextBox.Clear();
            formatTextBox.Clear();
            hardcoverCheckBox.Checked = false;
            compressionTextBox.Clear();
        }
    }

        private void InfoButton_Click(object? sender, EventArgs e)
        {
            int selectedIndex = SelectedBookIndex;

            if (selectedIndex == -1)
            {
                MessageBox.Show("Сначала выберите книгу");
                return;
            }

            Book selectedBook = books[selectedIndex];

            string info =
                "Тип: " + selectedBook.Type() + "\n" +
                "Краткая информация: " + selectedBook.ShortInfo() + "\n" +
                "Описание: " + selectedBook.Description() + "\n" +
                "Особенность: " + selectedBook.Feature();

            if (selectedBook is PrintedBook printedBook)
            {
                string longBook = printedBook.IsLong() ? "Да" : "Нет";

                info += "\nБолее 300 страниц: " + longBook;
                info += "\nПереплёт: " + printedBook.BindingName();
            }
            else if (selectedBook is EBook electronicBook)
            {
                string compact = electronicBook.IsCompact() ? "Да" : "Нет";
                string pdf = electronicBook.IsPdf() ? "Да" : "Нет";

                info += "\nКомпактная: " + compact;
                info += "\nФормат PDF: " + pdf;
            }

            MessageBox.Show(info, "Информация о книге");
        }
        private void BookList_SelectedIndexChanged(object? sender, EventArgs e)
        {
            int selectedIndex = SelectedBookIndex;

            if (selectedIndex == -1)
            {
                return;
            }

            Book selectedBook = books[selectedIndex];

            titleTextBox.Text = selectedBook.Title;
            authorTextBox.Text = selectedBook.Author;

            if (selectedBook is PrintedBook printedBook)
            {
                bookTypeComboBox.SelectedIndex = 0;
                valueTextBox.Text = printedBook.Pages.ToString();
                hardcoverCheckBox.Checked = printedBook.Hardcover;
                formatTextBox.Clear();
            }
            else if (selectedBook is EBook electronicBook)
            {
                bookTypeComboBox.SelectedIndex = 1;
                valueTextBox.Text = electronicBook.SizeMb.ToString();
                formatTextBox.Text = electronicBook.Format;
                hardcoverCheckBox.Checked = false;
            }
        }
        private void SelectFirstButton_Click(object? sender, EventArgs e)
        {
            int selectedIndex = SelectedBookIndex;

            if (selectedIndex == -1)
            {
                MessageBox.Show("Сначала выберите первую книгу в списке");
                return;
            }

            firstBookForComparison = books[selectedIndex];

            MessageBox.Show(
                "Первая книга выбрана:\n" +
                firstBookForComparison.ShortInfo()
            );
        }
        private void CompareButton_Click(object? sender, EventArgs e)
        {
            if (firstBookForComparison == null ||
                !books.Contains(firstBookForComparison))
            {
                firstBookForComparison = null;
                MessageBox.Show("Сначала выберите первую книгу для сравнения");
                return;
            }

            int selectedIndex = SelectedBookIndex;

            if (selectedIndex == -1)
            {
                MessageBox.Show("Теперь выберите вторую книгу в списке");
                return;
            }

            Book secondBook = books[selectedIndex];

            if (ReferenceEquals(firstBookForComparison, secondBook))
            {
                MessageBox.Show("Выберите другую книгу для сравнения");
                return;
            }

            string result;

            if (firstBookForComparison.IsSameAuthor(secondBook))
            {
                result = "Один автор";
            }
            else
            {
                result = "Разные авторы";
            }

            MessageBox.Show(
                firstBookForComparison.ShortInfo() + "\n" +
                secondBook.ShortInfo() + "\n\n" +
                result
            );
        }

        private void EditButton_Click(object? sender, EventArgs e)
        {
            int selectedIndex = SelectedBookIndex;

            if (selectedIndex == -1)
            {
                MessageBox.Show("Сначала выберите книгу");
                return;
            }

            if (database == null)
            {
                MessageBox.Show("Нет подключения к базе данных.");
                return;
            }

            string title = titleTextBox.Text;
            string author = authorTextBox.Text;

            if (string.IsNullOrWhiteSpace(title) ||
                string.IsNullOrWhiteSpace(author))
            {
                MessageBox.Show("Введите название и автора");
                return;
            }

            Book selectedBook = books[selectedIndex];
            Book changedBook;

            if (selectedBook is PrintedBook printedBook)
            {
                if (bookTypeComboBox.SelectedIndex != 0)
                {
                    MessageBox.Show("Для редактирования выберите печатный тип книги");
                    return;
                }

                if (!int.TryParse(valueTextBox.Text, out int pages) || pages <= 0)
                {
                    MessageBox.Show("Введите положительное количество страниц");
                    return;
                }

                PrintedBook changedPrintedBook = new PrintedBook(printedBook);
                changedPrintedBook.Rename(title);
                changedPrintedBook.ChangeAuthor(author);
                changedPrintedBook.Pages = pages;
                changedPrintedBook.Hardcover = hardcoverCheckBox.Checked;

                changedBook = changedPrintedBook;
            }
            else if (selectedBook is EBook electronicBook)
            {
                if (bookTypeComboBox.SelectedIndex != 1)
                {
                    MessageBox.Show("выберите электронный тип книги");
                    return;
                }

                if (!double.TryParse(valueTextBox.Text, out double sizeMb) ||
                    !double.IsFinite(sizeMb) || sizeMb <= 0)
                {
                    MessageBox.Show("Введите положительный размер файла");
                    return;
                }

                string format = formatTextBox.Text.Trim();

                if (string.IsNullOrWhiteSpace(format))
                {
                    MessageBox.Show("Введите формат электронной книги");
                    return;
                }

                EBook changedEBook = new EBook(electronicBook);
                changedEBook.Rename(title);
                changedEBook.ChangeAuthor(author);
                changedEBook.SizeMb = sizeMb;
                changedEBook.Format = format;

                changedBook = changedEBook;
            }
            else
            {
                MessageBox.Show("Неизвестный тип книги.");
                return;
            }

            changedBook.Id = selectedBook.Id;

            try
            {
                database.UpdateBook(changedBook);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось изменить книгу: " + ex.Message);
                return;
            }

            selectedBook.Title = changedBook.Title;
            selectedBook.Author = changedBook.Author;

            if (selectedBook is PrintedBook originalPrinted &&
                changedBook is PrintedBook updatedPrinted)
            {
                originalPrinted.Pages = updatedPrinted.Pages;
                originalPrinted.Hardcover = updatedPrinted.Hardcover;
            }
            else if (selectedBook is EBook originalEBook &&
                    changedBook is EBook updatedEBook)
            {
                originalEBook.SizeMb = updatedEBook.SizeMb;
                originalEBook.Format = updatedEBook.Format;
            }

            RefreshBookList();
            SelectedBookIndex = selectedIndex;
        }
        private void BookTypeComboBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            UpdateBookTypeFields();
        }

        private void AddCoAuthorButton_Click(object? sender, EventArgs e)
        {
            int selectedIndex = SelectedBookIndex;
            if (selectedIndex < 0)
            {
                MessageBox.Show("Сначала выберите книгу.");
                return;
            }

            if (database == null)
            {
                MessageBox.Show("Нет подключения к базе данных.");
                return;
            }

            string coAuthor = coAuthorTextBox.Text;
            if (string.IsNullOrWhiteSpace(coAuthor))
            {
                MessageBox.Show("Введите имя соавтора.");
                return;
            }

            Book selectedBook = books[selectedIndex];
            Book changedBook = selectedBook switch
            {
                PrintedBook printed => new PrintedBook(printed),
                EBook electronic => new EBook(electronic),
                _ => throw new InvalidOperationException("Неизвестный тип книги.")
            };
            changedBook.AddCoAuthor(coAuthor);

            try
            {
                changedBook.Author = database.AddCoAuthor(selectedBook.Id, coAuthor);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось добавить соавтора: " + ex.Message);
                return;
            }

            selectedBook.Author = changedBook.Author;
            RefreshBookList();
            SelectedBookIndex = selectedIndex;
            coAuthorTextBox.Clear();
        }

        private void RestoreButton_Click(object? sender, EventArgs e)
        {
            int selectedIndex = SelectedBookIndex;
            if (selectedIndex < 0)
            {
                MessageBox.Show("Сначала выберите книгу.");
                return;
            }

            if (database == null)
            {
                MessageBox.Show("Нет подключения к базе данных.");
                return;
            }

            Book selectedBook = books[selectedIndex];
            Book changedBook = selectedBook switch
            {
                PrintedBook printed => new PrintedBook(printed),
                EBook electronic => new EBook(electronic),
                _ => throw new InvalidOperationException("Неизвестный тип книги.")
            };
            changedBook.Restore();

            try
            {
                database.UpdateBook(changedBook);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось восстановить книгу: " + ex.Message);
                return;
            }

            selectedBook.Restore();
            RefreshBookList();
            SelectedBookIndex = selectedIndex;
        }

        private void TearPagesButton_Click(object? sender, EventArgs e)
        {
            int selectedIndex = SelectedBookIndex;
            if (selectedIndex < 0 || books[selectedIndex] is not PrintedBook printedBook)
            {
                MessageBox.Show("Выберите печатную книгу.");
                return;
            }

            if (database == null)
            {
                MessageBox.Show("Нет подключения к базе данных.");
                return;
            }

            if (!int.TryParse(pagesToTearTextBox.Text, out int count) ||
                count <= 0 || count >= printedBook.Pages)
            {
                MessageBox.Show("Введите число страниц больше нуля и меньше количества страниц в книге.");
                return;
            }

            PrintedBook changedBook = new PrintedBook(printedBook);
            changedBook.DeletePages(count);

            try
            {
                changedBook.Pages = database.DeletePages(printedBook.Id, count);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось изменить количество страниц: " + ex.Message);
                return;
            }

            printedBook.Pages = changedBook.Pages;
            RefreshBookList();
            SelectedBookIndex = selectedIndex;
            pagesToTearTextBox.Clear();
        }

        private void CompressButton_Click(object? sender, EventArgs e)
        {
            int selectedIndex = SelectedBookIndex;

            if (selectedIndex == -1)
            {
                MessageBox.Show("Сначала выберите книгу");
                return;
            }

            if (database == null)
            {
                MessageBox.Show("Нет подключения к базе данных.");
                return;
            }

            if (books[selectedIndex] is not EBook electronicBook)
            {
                MessageBox.Show("Выберите электронную книгу");
                return;
            }

            if (!double.TryParse(compressionTextBox.Text, out double reductionMb) ||
                !double.IsFinite(reductionMb) ||
                reductionMb <= 0 ||
                reductionMb >= electronicBook.SizeMb)
            {
                MessageBox.Show(
                    "Введите величину сжатия больше нуля и меньше размера книги");

                return;
            }

            EBook changedBook = new EBook(electronicBook);
            changedBook.Id = electronicBook.Id;
            changedBook.Compress(reductionMb);

            try
            {
                changedBook.SizeMb = database.CompressBook(electronicBook.Id, reductionMb);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сжать книгу: " + ex.Message);
                return;
            }

            electronicBook.SizeMb = changedBook.SizeMb;

            RefreshBookList();
            SelectedBookIndex = selectedIndex;
            compressionTextBox.Clear();
        }
        private void UpdateBookTypeFields()
    {
        bool isPrinted = bookTypeComboBox.SelectedIndex == 0;

        hardcoverCheckBox.Enabled = isPrinted;
        formatTextBox.Enabled = !isPrinted;
        formatLabel.Enabled = !isPrinted;
    }
        private void AddButton_Click(object? sender, EventArgs e)
        {
            string title = titleTextBox.Text;
            string author = authorTextBox.Text;

            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(author))
            {
                MessageBox.Show("Введите название и автора");
                return;
            }

            Book newBook;

            if (bookTypeComboBox.SelectedIndex == 0)
            {
                if (!int.TryParse(valueTextBox.Text, out int pages) || pages <= 0)
            {
                MessageBox.Show("Введите положительное количество страниц");
                return;
            }
                newBook = new PrintedBook(title, author, pages, hardcoverCheckBox.Checked);
            }
            else
            {
                if (!double.TryParse(valueTextBox.Text, out double sizeMb) || !double.IsFinite(sizeMb) || sizeMb <= 0)
            {
                MessageBox.Show("Введите положительный размер файла");
                return;
            }
                string format = formatTextBox.Text.Trim();
                if (string.IsNullOrWhiteSpace(format))
            {
                MessageBox.Show("Введите формат электронной книги");
                return;
            }
                newBook = new EBook(title, author, sizeMb, format);
            }

            if (database == null)
            {
                MessageBox.Show("Нет подключения к базе данных.");
                return;
            }

            try
            {
                database.AddBook(newBook);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить книгу: " + ex.Message);
                return;
            }



            books.Add(newBook);
            RefreshBookList();
            titleTextBox.Clear();
            authorTextBox.Clear();
        }
        private void ChangeButton_Click(object? sender, EventArgs e)
        {
            int selectedIndex = SelectedBookIndex;

            if (selectedIndex == -1)
            {
                MessageBox.Show("Сначала выберите книгу");
                return;
            }

            if (database == null)
            {
                MessageBox.Show("Нет подключения к базе данных.");
                return;
            }

            Book selectedBook = books[selectedIndex];
            Book changedBook;

            if (selectedBook is PrintedBook printedBook)
            {
                changedBook = new PrintedBook(printedBook);
            }
            else if (selectedBook is EBook electronicBook)
            {
                changedBook = new EBook(electronicBook);
            }
            else
            {
                MessageBox.Show("Неизвестный тип книги.");
                return;
            }

            changedBook.Id = selectedBook.Id;
            changedBook.ChangeProperty();

            try
            {
                database.UpdateBook(changedBook);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось изменить книгу: " + ex.Message);
                return;
            }

            selectedBook.ChangeProperty();

            RefreshBookList();
            SelectedBookIndex = selectedIndex;
        }

        private void DamageButton_Click(object? sender, EventArgs e)
        {
            ChangeBookCondition(true);
        }

        private void RepairButton_Click(object? sender, EventArgs e)
        {
            ChangeBookCondition(false);
        }

        private void ChangeBookCondition(bool damage)
        {
            int selectedIndex = SelectedBookIndex;

            if (selectedIndex == -1)
            {
                MessageBox.Show("Сначала выберите книгу");
                return;
            }

            if (database == null)
            {
                MessageBox.Show("Нет подключения к базе данных.");
                return;
            }

            if (books[selectedIndex] is not PrintedBook printedBook)
            {
                MessageBox.Show("Выберите печатную книгу");
                return;
            }

            PrintedBook changedBook = new PrintedBook(printedBook);
            changedBook.Id = printedBook.Id;

            if (damage)
            {
                changedBook.Damage();
            }
            else
            {
                changedBook.Repair();
            }

            try
            {
                database.UpdateBook(changedBook);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось изменить состояние: " + ex.Message);
                return;
            }

            printedBook.Damaged = changedBook.Damaged;

            RefreshBookList();
            SelectedBookIndex = selectedIndex;
        }
        private void DeleteButton_Click(object? sender, EventArgs e)
        {
            int selectedIndex = SelectedBookIndex;

            if (selectedIndex == -1)
            {
                MessageBox.Show("Сначала выберите книгу");
                return;
            }

            if (database == null)
            {
                MessageBox.Show("Нет подключения к базе данных.");
                return;
            }

            Book selectedBook = books[selectedIndex];

            try
            {
                database.DeleteBook(selectedBook.Id);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось удалить книгу: " + ex.Message);
                return;
            }

            books.RemoveAt(selectedIndex);
            RefreshBookList();
        }
        private void RefreshBookList()
        {
            bookList.SelectionChanged -= BookList_SelectedIndexChanged;

            try
            {
                bookList.Rows.Clear();

                foreach (Book book in books)
                {
                    bookList.Rows.Add(book.Id, book.Title, book.Author, book.Type());
                }

                SelectedBookIndex = -1;
            }
            finally
            {
                bookList.SelectionChanged += BookList_SelectedIndexChanged;
            }
        }
}



