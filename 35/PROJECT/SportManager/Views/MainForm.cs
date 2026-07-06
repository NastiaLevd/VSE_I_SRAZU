namespace SportManager;

internal sealed class MainForm : Form, IMainView
{
    private readonly FlowLayoutPanel _statistics = new();
    private readonly Label _databaseStatus = new();

    public event EventHandler? ViewReady;
    public event EventHandler? ViewActivated;
    public event EventHandler<TableRequestedEventArgs>? OpenTableRequested;
    public event EventHandler? OpenReportsRequested;
    public event EventHandler? BackupRequested;
    public event EventHandler? OpenDatabaseFolderRequested;
    public event EventHandler? ResetDatabaseRequested;
    public event EventHandler? ExitRequested;

    public MainForm()
    {
        Text = "Спортивная база данных";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1020, 650);
        Size = new Size(1280, 780);
        BackColor = Theme.Canvas;
        Font = Theme.Font();
        BuildLayout();
        Shown += (_, _) => ViewReady?.Invoke(this, EventArgs.Empty);
        Activated += (_, _) => ViewActivated?.Invoke(this, EventArgs.Empty);
    }

    private void BuildLayout()
    {
        var navigation = new Panel
        {
            Dock = DockStyle.Left,
            Width = 270,
            BackColor = Theme.PrimaryDark,
            Padding = new Padding(18, 22, 18, 18)
        };
        navigation.Controls.Add(BuildNavigationButtons());
      
        navigation.Controls.Add(new Label
        {
            Text = "Sport Manager",
            Dock = DockStyle.Top,
            Height = 54,
            ForeColor = Color.White,
            Font = Theme.Font(20, FontStyle.Bold)
        });

        var header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 98,
            BackColor = Theme.Surface,
            Padding = new Padding(32, 18, 24, 12)
        };
        header.Controls.Add(new Label
        {
            Text = "Главная кнопочная форма",
            AutoSize = true,
            Location = new Point(32, 18),
            Font = Theme.Font(21, FontStyle.Bold),
            ForeColor = Theme.Ink
        });
        header.Controls.Add(new Label
        {
            Text = "Учет соревнований, спортсменов и результатов",
            AutoSize = true,
            Location = new Point(34, 58),
            ForeColor = Theme.Muted,
            Font = Theme.Font(10)
        });

        Controls.Add(BuildDashboard());
        Controls.Add(header);
        Controls.Add(navigation);
    }

    private Control BuildNavigationButtons()
    {
        var panel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Padding = new Padding(0, 20, 0, 0)
        };
        AddTableButton(panel, "Виды спорта", TableDefinitions.Sports);
        AddTableButton(panel, "Спортсмены", TableDefinitions.Athletes);
        AddTableButton(panel, "Соревнования", TableDefinitions.Competitions);
        AddTableButton(panel, "Результаты участия", TableDefinitions.Participation);

        var reports = NavigationButton("Запросы и отчеты");
        reports.BackColor = Theme.Primary;
        reports.ForeColor = Color.White;
        reports.Margin = new Padding(0, 18, 0, 6);
        reports.Click += (_, _) => OpenReportsRequested?.Invoke(this, EventArgs.Empty);
        panel.Controls.Add(reports);

        var exit = NavigationButton("Выход");
        exit.Margin = new Padding(0, 24, 0, 6);
        exit.Click += (_, _) => ExitRequested?.Invoke(this, EventArgs.Empty);
        panel.Controls.Add(exit);
        return panel;
    }

    private void AddTableButton(Control panel, string text, TableDefinition definition)
    {
        var button = NavigationButton(text);
        button.Click += (_, _) => OpenTableRequested?.Invoke(this, new TableRequestedEventArgs(definition));
        panel.Controls.Add(button);
    }

    private static Button NavigationButton(string text)
    {
        var button = new Button
        {
            Text = text,
            Width = 230,
            Height = 48,
            Margin = new Padding(0, 0, 0, 6),
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(16, 0, 8, 0),
            BackColor = Color.FromArgb(60, 66, 66),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = Theme.Font(10, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = Theme.Primary;
        return button;
    }

    private Control BuildDashboard()
    {
        var scroll = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(30, 26, 30, 24) };
        var body = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            ColumnCount = 1,
            RowCount = 5
        };
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        body.Controls.Add(SectionTitle("Состояние базы", "Количество записей в основных таблицах"));
        _statistics.AutoSize = true;
        _statistics.Dock = DockStyle.Top;
        _statistics.WrapContents = true;
        _statistics.Margin = new Padding(0, 14, 0, 28);
        body.Controls.Add(_statistics);

        body.Controls.Add(SectionTitle("Быстрые действия", "Обслуживание рабочей копии базы данных"));
        var actions = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Top, Margin = new Padding(0, 14, 0, 22) };
        var backup = Theme.Button("Создать резервную копию", Theme.Secondary);
        var folder = Theme.Button("Открыть папку базы", Theme.Secondary);
        var reset = Theme.Button("Восстановить исходные данные", Theme.Danger);
        backup.Size = new Size(210, 42);
        folder.Size = new Size(190, 42);
        reset.Size = new Size(235, 42);
        backup.Click += (_, _) => BackupRequested?.Invoke(this, EventArgs.Empty);
        folder.Click += (_, _) => OpenDatabaseFolderRequested?.Invoke(this, EventArgs.Empty);
        reset.Click += (_, _) => ResetDatabaseRequested?.Invoke(this, EventArgs.Empty);
        actions.Controls.AddRange(new Control[] { backup, folder, reset });
        body.Controls.Add(actions);

        _databaseStatus.AutoSize = true;
        _databaseStatus.MaximumSize = new Size(850, 0);
        _databaseStatus.ForeColor = Theme.Muted;
        _databaseStatus.Font = Theme.Font(9);
        body.Controls.Add(_databaseStatus);
        scroll.Controls.Add(body);
        return scroll;
    }

    private static Control SectionTitle(string title, string subtitle)
    {
        var panel = new Panel { Height = 58, Dock = DockStyle.Top };
        panel.Controls.Add(new Label
        {
            Text = title,
            AutoSize = true,
            Location = new Point(0, 0),
            Font = Theme.Font(15, FontStyle.Bold),
            ForeColor = Theme.Ink
        });
        panel.Controls.Add(new Label
        {
            Text = subtitle,
            AutoSize = true,
            Location = new Point(1, 32),
            ForeColor = Theme.Muted
        });
        return panel;
    }

    public void ShowStatistics(IReadOnlyList<DashboardStatistic> statistics)
    {
        _statistics.SuspendLayout();
        _statistics.Controls.Clear();
        foreach (var statistic in statistics)
        {
            _statistics.Controls.Add(Statistic(statistic));
        }
        _statistics.ResumeLayout();
    }

    private Control Statistic(DashboardStatistic statistic)
    {
        var panel = new Panel
        {
            Size = new Size(210, 126),
            Margin = new Padding(0, 0, 14, 14),
            BackColor = Theme.Surface,
            Cursor = Cursors.Hand
        };
        panel.Paint += (_, args) =>
        {
            using var pen = new Pen(Theme.Border);
            args.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
            using var brush = new SolidBrush(Theme.Primary);
            args.Graphics.FillRectangle(brush, 0, 0, 6, panel.Height);
        };
        var number = new Label
        {
            Text = statistic.Count.ToString(),
            AutoSize = true,
            Location = new Point(22, 18),
            Font = Theme.Font(25, FontStyle.Bold),
            ForeColor = Theme.Ink
        };
        var name = new Label
        {
            Text = statistic.Definition.Title,
            AutoSize = false,
            Size = new Size(170, 42),
            Location = new Point(24, 70),
            Font = Theme.Font(9.5f, FontStyle.Bold),
            ForeColor = Theme.Muted
        };
        panel.Controls.AddRange(new Control[] { number, name });
        void OpenTable(object? sender, EventArgs args) =>
            OpenTableRequested?.Invoke(this, new TableRequestedEventArgs(statistic.Definition));
        panel.Click += OpenTable;
        number.Click += OpenTable;
        name.Click += OpenTable;
        return panel;
    }

    public void ShowDatabaseStatus(string text) => _databaseStatus.Text = text;

    public string? RequestBackupPath(string suggestedFileName)
    {
        using var dialog = new SaveFileDialog
        {
            Title = "Резервная копия базы данных",
            Filter = "База Microsoft Access (*.accdb)|*.accdb",
            FileName = suggestedFileName
        };
        return dialog.ShowDialog(this) == DialogResult.OK ? dialog.FileName : null;
    }

    public bool ConfirmResetDatabase() => MessageBox.Show(
        "Заменить рабочую базу исходной? Все внесенные изменения будут потеряны. Сначала рекомендуется создать резервную копию.",
        "Восстановление данных",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Warning) == DialogResult.Yes;

    public void ShowInformation(string message, string title = "Спортивная база") =>
        MessageBox.Show(this, message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);

    public void ShowError(string message, string title) =>
        MessageBox.Show(this, message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);

    public void CloseView() => Close();

    public void Run() => Application.Run(this);
}
