using System.Data;

namespace SportManager;

internal sealed class QueryReportsForm : Form, IQueryReportsView
{
    private readonly ListBox _list = new();
    private readonly DataGridView _grid = new();
    private readonly Label _description = new();
    private readonly Label _status = new();
    private readonly Panel _parameters = new();
    private readonly TextBox _surname = new() { PlaceholderText = "Фамилия", Width = 210 };
    private readonly TextBox _rank = new() { PlaceholderText = "Новый спортивный разряд", Width = 240 };
    private readonly Button _wordReport = Theme.Button("Отчет Word", Theme.Secondary);
    private readonly Button _excelReport = Theme.Button("Отчет Excel", Theme.Secondary);

    public event EventHandler? ViewReady;
    public event EventHandler? SelectedQueryChanged;
    public event EventHandler? RunRequested;
    public event EventHandler? ExportWordRequested;
    public event EventHandler? ExportExcelRequested;

    public QueryDefinition? SelectedQuery => _list.SelectedItem as QueryDefinition;
    public string Surname => _surname.Text;
    public string Rank => _rank.Text;

    public QueryReportsForm()
    {
        Text = "Запросы и отчеты | Спортивная база";
        StartPosition = FormStartPosition.CenterParent;
        MinimumSize = new Size(1050, 660);
        Size = new Size(1320, 800);
        BackColor = Theme.Canvas;
        Font = Theme.Font();
        BuildLayout();
        _list.SelectedIndexChanged += (_, _) => SelectedQueryChanged?.Invoke(this, EventArgs.Empty);
        Shown += (_, _) => ViewReady?.Invoke(this, EventArgs.Empty);
    }

    private void BuildLayout()
    {
        var header = new Panel { Dock = DockStyle.Top, Height = 84, BackColor = Theme.Surface };
        header.Controls.Add(new Label
        {
            Text = "Запросы и отчеты",
            Location = new Point(24, 13),
            AutoSize = true,
            Font = Theme.Font(20, FontStyle.Bold),
            ForeColor = Theme.Ink
        });
        header.Controls.Add(new Label
        {
            Text = "Запросы варианта 11, изменение данных и сохранение результатов",
            Location = new Point(26, 52),
            AutoSize = true,
            ForeColor = Theme.Muted
        });

        var split = new SplitContainer
        {
            Dock = DockStyle.Fill,
            SplitterDistance = 300,
            FixedPanel = FixedPanel.Panel1,
            Padding = new Padding(16),
            BackColor = Theme.Border
        };
        split.Panel1.Padding = new Padding(12);
        split.Panel1.BackColor = Theme.Surface;
        split.Panel2.Padding = new Padding(16);
        split.Panel2.BackColor = Theme.Surface;

        _list.Dock = DockStyle.Fill;
        _list.BorderStyle = BorderStyle.None;
        _list.Font = Theme.Font(10);
        _list.ItemHeight = 34;
        _list.IntegralHeight = false;
        split.Panel1.Controls.Add(_list);
        split.Panel1.Controls.Add(new Label
        {
            Text = "Доступные запросы",
            Dock = DockStyle.Top,
            Height = 42,
            Font = Theme.Font(12, FontStyle.Bold),
            ForeColor = Theme.Ink
        });

        var toolbar = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 54,
            WrapContents = false,
            Padding = new Padding(0, 4, 0, 6)
        };
        var run = Theme.Button("Выполнить");
        run.Size = new Size(125, 40);
        _wordReport.Size = new Size(135, 40);
        _excelReport.Size = new Size(135, 40);
        run.Click += (_, _) => RunRequested?.Invoke(this, EventArgs.Empty);
        _wordReport.Click += (_, _) => ExportWordRequested?.Invoke(this, EventArgs.Empty);
        _excelReport.Click += (_, _) => ExportExcelRequested?.Invoke(this, EventArgs.Empty);
        toolbar.Controls.AddRange(new Control[] { run, _wordReport, _excelReport });

        _description.Dock = DockStyle.Top;
        _description.Height = 44;
        _description.ForeColor = Theme.Muted;
        _status.Dock = DockStyle.Bottom;
        _status.Height = 30;
        _status.ForeColor = Theme.Muted;
        BuildParameterPanel();
        Theme.StyleGrid(_grid);
        _grid.Dock = DockStyle.Fill;

        split.Panel2.Controls.Add(_grid);
        split.Panel2.Controls.Add(_parameters);
        split.Panel2.Controls.Add(_description);
        split.Panel2.Controls.Add(toolbar);
        split.Panel2.Controls.Add(_status);
        Controls.Add(split);
        Controls.Add(header);
        Shown += (_, _) => SizeQueryPanels(split);
    }

    private static void SizeQueryPanels(SplitContainer split)
    {
        if (split.ClientSize.Width < 900)
        {
            return;
        }

        split.Panel1MinSize = 280;
        split.Panel2MinSize = 600;
        split.SplitterDistance = 300;
    }

    private void BuildParameterPanel()
    {
        _parameters.Dock = DockStyle.Top;
        _parameters.Height = 60;
        _parameters.BackColor = Color.FromArgb(236, 244, 239);
        _surname.Location = new Point(12, 14);
        _rank.Location = new Point(234, 14);
        _parameters.Controls.AddRange(new Control[] { _surname, _rank });
    }

    public void SetQueries(IReadOnlyList<QueryDefinition> queries)
    {
        _list.DataSource = queries.ToArray();
        _list.DisplayMember = nameof(QueryDefinition.Title);
    }

    public void ShowQueryDescription(QueryDefinition query)
    {
        _description.Text = query.Description;
        _parameters.Visible = query.Kind is QueryKind.Surname or QueryKind.UpdateRank;
        _rank.Visible = query.Kind == QueryKind.UpdateRank;
    }

    public void ClearResult() => _grid.DataSource = null;

    public void ShowResult(DataTable table) => _grid.DataSource = table;

    public void ShowStatus(string text) => _status.Text = text;

    public void EnableExport(bool enabled)
    {
        _wordReport.Enabled = enabled;
        _excelReport.Enabled = enabled;
    }

    public bool Confirm(string message, string title, bool warning = false) => MessageBox.Show(
        this,
        message,
        title,
        MessageBoxButtons.YesNo,
        warning ? MessageBoxIcon.Warning : MessageBoxIcon.Question) == DialogResult.Yes;

    public string? RequestExportPath(string title, bool word)
    {
        using var dialog = new SaveFileDialog
        {
            Title = "Сохранить отчет",
            Filter = word ? "Документ Word (*.docx)|*.docx" : "Книга Excel (*.xlsx)|*.xlsx",
            FileName = SafeName(title) + (word ? ".docx" : ".xlsx")
        };
        return dialog.ShowDialog(this) == DialogResult.OK ? dialog.FileName : null;
    }

    public bool ConfirmOpenExport() => MessageBox.Show(
        this,
        "Отчет сохранен. Открыть его?",
        "Отчет",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Information) == DialogResult.Yes;

    public void ShowInformation(string message, string title) =>
        MessageBox.Show(this, message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);

    public void ShowError(string message, string title = "Ошибка выполнения запроса") =>
        MessageBox.Show(this, message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);

    public void ShowModal() => ShowDialog(ActiveForm);

    public void Run() => Application.Run(this);

    private static string SafeName(string name) =>
        string.Concat(name.Select(character => Path.GetInvalidFileNameChars().Contains(character) ? '_' : character));
}
