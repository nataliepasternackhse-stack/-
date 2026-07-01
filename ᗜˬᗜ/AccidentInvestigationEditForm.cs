using System.Drawing;
using System.Windows.Forms;

namespace ᗜˬᗜ;

internal sealed class AccidentInvestigationEditForm : Form
{
    private readonly AccidentInvestigationRecord? _existing;
    private readonly List<AccidentInvestigationRecord> _allRecords;
    private readonly List<WorkplaceAccidentRecord> _accidents;
    private readonly IReadOnlyList<string> _organizations;
    private readonly ComboBox _organization = new();
    private readonly TextBox _department = new();
    private readonly TextBox _number = new();
    private readonly DateTimePicker _docDate = new()
    {
        Format = DateTimePickerFormat.Custom,
        CustomFormat = "dd.MM.yyyy",
        ShowCheckBox = false
    };
    private readonly ComboBox _linkedAccident = new();
    private readonly DateTimePicker _accidentDate = new()
    {
        Format = DateTimePickerFormat.Custom,
        CustomFormat = "dd.MM.yyyy HH:mm:ss",
        ShowCheckBox = true
    };
    private readonly TextBox _victims = new() { Multiline = true, Height = 56 };
    private readonly TextBox _circumstances = new() { Multiline = true, Height = 80, ScrollBars = ScrollBars.Vertical };
    private readonly TextBox _conclusion = new() { Multiline = true, Height = 64, ScrollBars = ScrollBars.Vertical };

    public AccidentInvestigationRecord? Result { get; private set; }

    public AccidentInvestigationEditForm(
        AccidentInvestigationRecord? existing,
        List<AccidentInvestigationRecord> allRecords,
        List<WorkplaceAccidentRecord> accidents,
        IReadOnlyList<string> organizations,
        string? defaultOrganization)
    {
        _existing = existing;
        _allRecords = allRecords;
        _accidents = accidents;
        _organizations = organizations;

        TrainingModuleFormChrome.ApplyShellFormBase(this);
        var headerTitle = existing is null
            ? "Расследование несчастного случая. Новое"
            : $"Расследование несчастного случая. {existing.Number}";
        Text = headerTitle;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(920, 620);
        MinimumSize = new Size(760, 520);

        var body = TrainingModuleFormChrome.CreateBodyWithCard();
        var inner = TrainingModuleFormChrome.GetCardInner(body);
        inner.Padding = new Padding(16, 14, 16, 14);
        BuildUi(inner);
        Controls.Add(body);
        TrainingModuleFormChrome.AttachHeader(this, headerTitle, "Расследования несчастных случаев");

        if (!string.IsNullOrWhiteSpace(defaultOrganization))
        {
            _organization.Text = defaultOrganization;
        }

        LoadData();
        TrainingModuleFormChrome.FitDialogMediumSize(this, 920, 620);
    }

    private void BuildUi(Panel inner)
    {
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 9,
            AutoSize = true
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        _organization.DropDownStyle = ComboBoxStyle.DropDown;
        foreach (var o in _organizations) _organization.Items.Add(o);

        _linkedAccident.DropDownStyle = ComboBoxStyle.DropDownList;
        _linkedAccident.Items.Add("(не выбран)");
        foreach (var a in _accidents.OrderByDescending(x => x.DocumentDate))
        {
            _linkedAccident.Items.Add($"{a.Number} — {a.Victims}");
        }

        _linkedAccident.SelectedIndexChanged += (_, _) => ApplyLinkedAccident();

        void Row(int row, string label, Control control)
        {
            layout.Controls.Add(MkLabel(label), 0, row);
            control.Dock = DockStyle.Top;
            layout.Controls.Add(control, 1, row);
        }

        Row(0, "Номер:", _number);
        Row(1, "Дата документа:", _docDate);
        Row(2, "Организация:", _organization);
        Row(3, "Подразделение:", _department);
        Row(4, "Несчастный случай:", _linkedAccident);
        Row(5, "Дата случая:", _accidentDate);
        Row(6, "Пострадавшие:", _victims);
        Row(7, "Обстоятельства:", _circumstances);
        Row(8, "Выводы комиссии:", _conclusion);

        var bottom = new Panel { Dock = DockStyle.Bottom, Height = 52, Padding = new Padding(0, 8, 0, 0) };
        var btnOk = new Button
        {
            Text = "Записать и закрыть",
            Size = new Size(160, 32),
            Location = new Point(0, 8),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(255, 236, 160)
        };
        btnOk.FlatAppearance.BorderColor = Color.FromArgb(210, 180, 90);
        btnOk.Click += (_, _) =>
        {
            if (!SaveRecord())
            {
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        };

        var btnCancel = new Button
        {
            Text = "Закрыть",
            DialogResult = DialogResult.Cancel,
            Size = new Size(100, 32),
            Location = new Point(170, 8),
            FlatStyle = FlatStyle.Flat
        };
        bottom.Controls.AddRange([btnOk, btnCancel]);

        inner.Controls.Add(layout);
        inner.Controls.Add(bottom);
    }

    private static Label MkLabel(string text) =>
        new()
        {
            Text = text,
            AutoSize = true,
            ForeColor = Color.FromArgb(70, 80, 95),
            Padding = new Padding(0, 6, 8, 0)
        };

    private void LoadData()
    {
        if (_existing is null)
        {
            _number.Text = AccidentInvestigationStore.NextNumber(_allRecords);
            _docDate.Value = DateTime.Now;
            return;
        }

        _number.Text = _existing.Number;
        _docDate.Value = _existing.DocumentDate;
        _organization.Text = _existing.Organization;
        _department.Text = _existing.Department;
        _victims.Text = _existing.Victims;
        _circumstances.Text = _existing.Circumstances;
        _conclusion.Text = _existing.Conclusion;
        if (_existing.AccidentDateTime is { } dt)
        {
            _accidentDate.Value = dt;
            _accidentDate.Checked = true;
        }

        SelectLinkedAccident(_existing.SourceAccidentId);
    }

    private void SelectLinkedAccident(string? accidentId)
    {
        if (string.IsNullOrWhiteSpace(accidentId))
        {
            _linkedAccident.SelectedIndex = 0;
            return;
        }

        for (var i = 1; i < _linkedAccident.Items.Count; i++)
        {
            var text = _linkedAccident.Items[i]?.ToString() ?? string.Empty;
            var acc = _accidents.FirstOrDefault(a => text.StartsWith(a.Number, StringComparison.OrdinalIgnoreCase));
            if (acc is not null && acc.Id == accidentId)
            {
                _linkedAccident.SelectedIndex = i;
                return;
            }
        }

        _linkedAccident.SelectedIndex = 0;
    }

    private void ApplyLinkedAccident()
    {
        if (_linkedAccident.SelectedIndex <= 0)
        {
            return;
        }

        var text = _linkedAccident.SelectedItem?.ToString() ?? string.Empty;
        var acc = _accidents.FirstOrDefault(a => text.StartsWith(a.Number, StringComparison.OrdinalIgnoreCase));
        if (acc is null)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(_organization.Text))
        {
            _organization.Text = acc.Organization;
        }

        if (string.IsNullOrWhiteSpace(_department.Text))
        {
            _department.Text = acc.Department;
        }

        if (string.IsNullOrWhiteSpace(_victims.Text))
        {
            _victims.Text = acc.Victims;
        }

        if (acc.IncidentDateTime is { } dt)
        {
            _accidentDate.Value = dt;
            _accidentDate.Checked = true;
        }
    }

    private bool SaveRecord()
    {
        var org = _organization.Text.Trim();
        if (string.IsNullOrWhiteSpace(org))
        {
            StyledMessageBox.ShowInfo(this, "Укажите организацию.", Text);
            return false;
        }

        WorkplaceAccidentRecord? linked = null;
        if (_linkedAccident.SelectedIndex > 0)
        {
            var text = _linkedAccident.SelectedItem?.ToString() ?? string.Empty;
            linked = _accidents.FirstOrDefault(a => text.StartsWith(a.Number, StringComparison.OrdinalIgnoreCase));
        }

        if (_existing is not null)
        {
            Result = _existing;
        }
        else
        {
            Result = new AccidentInvestigationRecord
            {
                Id = Guid.NewGuid().ToString("N"),
                Number = _number.Text.Trim(),
                CreatedAt = DateTime.Now
            };
            _allRecords.Add(Result);
        }

        var r = Result!;
        r.Number = string.IsNullOrWhiteSpace(_number.Text) ? AccidentInvestigationStore.NextNumber(_allRecords) : _number.Text.Trim();
        r.DocumentDate = _docDate.Value.Date;
        r.Organization = org;
        r.Department = _department.Text.Trim();
        r.Victims = _victims.Text.Trim();
        r.Circumstances = _circumstances.Text.Trim();
        r.Conclusion = _conclusion.Text.Trim();
        r.AccidentDateTime = _accidentDate.Checked ? _accidentDate.Value : null;
        r.SourceAccidentId = linked?.Id;
        r.SourceAccidentNumber = linked?.Number ?? r.SourceAccidentNumber;
        r.ModifiedAt = DateTime.Now;
        AccidentInvestigationStore.RecordHistory(r, _existing is null ? "Создание" : "Запись", r.Number);
        return true;
    }
}
