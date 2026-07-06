using System.Data;
using System.Globalization;

namespace SportManager;

internal sealed class TableEditorForm : Form, ITableEditorView
{
    private readonly TableDefinition _definition;
    private readonly DataGridView _grid = new();
    private readonly TextBox _searchBox = new();
    private readonly Dictionary<string, Control> _editors = new();
    private readonly Label _modeLabel = new();
    private bool _suppressSelectionEvents;

    public event EventHandler? ViewReady;
    public event EventHandler? RefreshRequested;
    public event EventHandler? SearchChanged;
    public event EventHandler? SelectionChanged;
    public event EventHandler? NewRequested;
    public event EventHandler? SaveRequested;
    public event EventHandler? DeleteRequested;

    public string SearchText => _searchBox.Text;

    public int? SelectedRecordId
    {
        get
        {
            var value = _grid.CurrentRow?.Cells.Count > 0 ? _grid.CurrentRow.Cells[0].Value : null;
            return value is null or DBNull ? null : Convert.ToInt32(value);
        }
    }

    public TableEditorForm(TableDefinition definition)
    {
        _definition = definition;
        Text = $"{definition.Title} | Спортивная база";
        StartPosition = FormStartPosition.CenterParent;
        MinimumSize = new Size(980, 620);
        Size = new Size(1220, 760);
        BackColor = Theme.Canvas;
        Font = Theme.Font();
        BuildLayout();
        Shown += (_, _) => ViewReady?.Invoke(this, EventArgs.Empty);
    }

    private void BuildLayout()
    {
        var header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 92,
            BackColor = Theme.Surface,
            Padding = new Padding(24, 16, 24, 12)
        };
        header.Controls.AddRange(new Control[]
        {
            new Label
            {
                Text = _definition.Title,
                Font = Theme.Font(20, FontStyle.Bold),
                ForeColor = Theme.Ink,
                AutoSize = true,
                Location = new Point(24, 14)
            },
            new Label
            {
                Text = _definition.Description,
                Font = Theme.Font(9.5f),
                ForeColor = Theme.Muted,
                AutoSize = true,
                Location = new Point(26, 54)
            }
        });

        var split = new SplitContainer
        {
            Dock = DockStyle.Fill,
            SplitterDistance = 760,
            FixedPanel = FixedPanel.Panel2,
            BackColor = Theme.Border,
            Padding = new Padding(16)
        };
        split.Panel1.BackColor = Theme.Surface;
        split.Panel2.BackColor = Theme.Surface;
        split.Panel1.Padding = new Padding(12);
        split.Panel2.Padding = new Padding(20);
        BuildGridPane(split.Panel1);
        BuildEditorPane(split.Panel2);
        Controls.Add(split);
        Controls.Add(header);
        Shown += (_, _) => SizeEditorPanels(split);
        split.SizeChanged += (_, _) => SizeEditorPanels(split);
    }

    private static void SizeEditorPanels(SplitContainer split)
    {
        if (split.ClientSize.Width < 950)
        {
            return;
        }

        split.Panel1MinSize = 500;
        split.Panel2MinSize = 380;
        var distance = split.ClientSize.Width - 420;
        if (distance >= split.Panel1MinSize &&
            distance <= split.ClientSize.Width - split.Panel2MinSize - split.SplitterWidth)
        {
            split.SplitterDistance = distance;
        }
    }

    private void BuildGridPane(Control parent)
    {
        var searchPanel = new Panel { Dock = DockStyle.Top, Height = 54, BackColor = Theme.Surface };
        var searchLabel = new Label
        {
            Text = "Поиск",
            AutoSize = true,
            ForeColor = Theme.Muted,
            Location = new Point(4, 17)
        };
        _searchBox.PlaceholderText = "Введите часть названия или ФИО";
        _searchBox.Location = new Point(64, 11);
        _searchBox.Width = 320;
        _searchBox.Font = Theme.Font(10);
        _searchBox.TextChanged += (_, _) => SearchChanged?.Invoke(this, EventArgs.Empty);

        var refresh = Theme.Button("Обновить", Theme.Secondary);
        refresh.Size = new Size(110, 36);
        refresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        refresh.Location = new Point(parent.Width - 122, 8);
        refresh.Click += (_, _) => RefreshRequested?.Invoke(this, EventArgs.Empty);
        parent.Resize += (_, _) => refresh.Left = parent.Width - refresh.Width - 8;

        searchPanel.Controls.AddRange(new Control[] { searchLabel, _searchBox, refresh });
        Theme.StyleGrid(_grid);
        _grid.Dock = DockStyle.Fill;
        _grid.SelectionChanged += (_, _) => RaiseSelectionChanged();
        _grid.CellDoubleClick += (_, _) => RaiseSelectionChanged();
        parent.Controls.Add(_grid);
        parent.Controls.Add(searchPanel);
    }

    private void BuildEditorPane(Control parent)
    {
        var heading = new Label
        {
            Text = "Добавление и редактирование",
            Dock = DockStyle.Top,
            Height = 38,
            Font = Theme.Font(14, FontStyle.Bold),
            ForeColor = Theme.Ink
        };
        _modeLabel.Text = "Новая запись";
        _modeLabel.Dock = DockStyle.Top;
        _modeLabel.Height = 28;
        _modeLabel.ForeColor = Theme.Primary;
        _modeLabel.Font = Theme.Font(9.5f, FontStyle.Bold);

        var fields = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            ColumnCount = 1,
            Padding = new Padding(0, 6, 0, 10)
        };
        foreach (var field in _definition.Fields)
        {
            fields.Controls.Add(new Label
            {
                Text = field.Label + (field.Required ? " *" : string.Empty),
                AutoSize = true,
                Margin = new Padding(0, 8, 0, 4),
                ForeColor = Theme.Ink,
                Font = Theme.Font(9, FontStyle.Bold)
            });
            var editor = CreateEditor(field);
            editor.Margin = new Padding(0, 0, 0, 4);
            editor.Width = 340;
            editor.Height = 34;
            fields.Controls.Add(editor);
            _editors[field.Name] = editor;
        }

        var buttonPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 104,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            Padding = new Padding(0, 12, 0, 0)
        };
        var add = Theme.Button("Новая", Theme.Secondary);
        var save = Theme.Button("Сохранить");
        var delete = Theme.Button("Удалить", Theme.Danger);
        add.Size = save.Size = delete.Size = new Size(104, 40);
        add.Click += (_, _) => NewRequested?.Invoke(this, EventArgs.Empty);
        save.Click += (_, _) => SaveRequested?.Invoke(this, EventArgs.Empty);
        delete.Click += (_, _) => DeleteRequested?.Invoke(this, EventArgs.Empty);
        buttonPanel.Controls.AddRange(new Control[] { add, save, delete });

        var scroll = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
        scroll.Controls.Add(fields);
        parent.Controls.Add(scroll);
        parent.Controls.Add(buttonPanel);
        parent.Controls.Add(_modeLabel);
        parent.Controls.Add(heading);
    }

    private static Control CreateEditor(FieldDefinition field) => field.Kind switch
    {
        EditorKind.Boolean => new CheckBox { Text = "Да", AutoSize = true, ForeColor = Theme.Ink },
        EditorKind.Date => new DateTimePicker
        {
            Format = DateTimePickerFormat.Short,
            ShowCheckBox = !field.Required,
            Checked = field.Required
        },
        EditorKind.Lookup => new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            DisplayMember = "Название",
            ValueMember = "Код"
        },
        _ => new TextBox
        {
            PlaceholderText = field.Kind switch
            {
                EditorKind.Integer => "Целое число",
                EditorKind.Number => "Число",
                _ => string.Empty
            }
        }
    };

    public IReadOnlyDictionary<string, object?> ReadFieldValues()
    {
        var values = new Dictionary<string, object?>();
        foreach (var field in _definition.Fields)
        {
            var editor = _editors[field.Name];
            values[field.Name] = field.Kind switch
            {
                EditorKind.Text or EditorKind.Integer or EditorKind.Number => ((TextBox)editor).Text,
                EditorKind.Date => ReadDate((DateTimePicker)editor),
                EditorKind.Boolean => ((CheckBox)editor).Checked,
                EditorKind.Lookup => ((ComboBox)editor).SelectedValue,
                _ => throw new ArgumentOutOfRangeException()
            };
        }
        return values;
    }

    private static DateTime? ReadDate(DateTimePicker editor) =>
        editor.ShowCheckBox && !editor.Checked ? null : editor.Value.Date;

    public void BindLookup(string fieldName, DataTable values)
    {
        if (_editors[fieldName] is ComboBox combo)
        {
            combo.DataSource = values;
        }
    }

    public void ShowRows(DataView rows, int? selectedId = null)
    {
        _suppressSelectionEvents = true;
        try
        {
            _grid.DataSource = rows;
            if (_grid.Columns.Count > 0)
            {
                _grid.Columns[0].Visible = false;
            }

            if (selectedId.HasValue)
            {
                foreach (DataGridViewRow row in _grid.Rows)
                {
                    if (row.Cells[0].Value is not DBNull && Convert.ToInt32(row.Cells[0].Value) == selectedId.Value)
                    {
                        row.Selected = true;
                        _grid.CurrentCell = row.Cells.Cast<DataGridViewCell>().First(cell => cell.Visible);
                        break;
                    }
                }
            }
            else if (_grid.Rows.Count > 0)
            {
                _grid.Rows[0].Selected = true;
                _grid.CurrentCell = _grid.Rows[0].Cells.Cast<DataGridViewCell>().First(cell => cell.Visible);
            }
        }
        finally
        {
            _suppressSelectionEvents = false;
        }

        RaiseSelectionChanged();
    }

    public void ShowRecord(int id, IReadOnlyDictionary<string, object?> values)
    {
        _modeLabel.Text = $"Редактирование записи № {id}";
        foreach (var field in _definition.Fields)
        {
            SetEditorValue(field, values.TryGetValue(field.Name, out var value) ? value : null);
        }
    }

    public void ShowNewRecord()
    {
        _suppressSelectionEvents = true;
        _grid.ClearSelection();
        _suppressSelectionEvents = false;
        _modeLabel.Text = "Новая запись";
        foreach (var field in _definition.Fields)
        {
            SetEditorValue(field, null);
        }
    }

    private void SetEditorValue(FieldDefinition field, object? value)
    {
        var isNull = value is null or DBNull;
        var editor = _editors[field.Name];
        switch (field.Kind)
        {
            case EditorKind.Text:
            case EditorKind.Integer:
            case EditorKind.Number:
                ((TextBox)editor).Text = isNull
                    ? string.Empty
                    : Convert.ToString(value, CultureInfo.CurrentCulture) ?? string.Empty;
                break;
            case EditorKind.Date:
                var date = (DateTimePicker)editor;
                date.Checked = !isNull;
                if (!isNull)
                {
                    date.Value = Convert.ToDateTime(value, CultureInfo.CurrentCulture);
                }
                break;
            case EditorKind.Boolean:
                ((CheckBox)editor).Checked = !isNull && Convert.ToBoolean(value, CultureInfo.CurrentCulture);
                break;
            case EditorKind.Lookup:
                var combo = (ComboBox)editor;
                if (!isNull)
                {
                    combo.SelectedValue = Convert.ToInt32(value, CultureInfo.CurrentCulture);
                }
                else if (combo.Items.Count > 0)
                {
                    combo.SelectedIndex = 0;
                }
                break;
        }
    }

    public bool ConfirmDelete() => MessageBox.Show(
        this,
        "Удалить выбранную запись? Связанные данные защищены правилами целостности.",
        _definition.Title,
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Warning) == DialogResult.Yes;

    public void ShowInformation(string message) =>
        MessageBox.Show(this, message, _definition.Title, MessageBoxButtons.OK, MessageBoxIcon.Information);

    public void ShowError(string message) =>
        MessageBox.Show(this, message, "Ошибка данных", MessageBoxButtons.OK, MessageBoxIcon.Error);

    public void ShowModal() => ShowDialog(ActiveForm);

    public void Run() => Application.Run(this);

    private void RaiseSelectionChanged()
    {
        if (!_suppressSelectionEvents)
        {
            SelectionChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
