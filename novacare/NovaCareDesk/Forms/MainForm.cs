using System.Data;
using NovaCareDesk.Data;
using NovaCareDesk.Models;

namespace NovaCareDesk.Forms;

public sealed class MainForm : Form
{
    private readonly string _username;
    private readonly DataGridView _grid = new();
    private readonly Label _totalLabel = new();
    private readonly Label _openLabel = new();
    private readonly Label _criticalLabel = new();
    private readonly Label _revenueLabel = new();
    private readonly List<Button> _menuButtons = new();

    private readonly TextBox _customerTextBox = UiTheme.CreateTextBox();
    private readonly TextBox _deviceTextBox = UiTheme.CreateTextBox();
    private readonly TextBox _technicianTextBox = UiTheme.CreateTextBox();
    private readonly TextBox _costTextBox = UiTheme.CreateTextBox();
    private readonly TextBox _notesTextBox = UiTheme.CreateTextBox();
    private readonly ComboBox _categoryComboBox = UiTheme.CreateComboBox("IoT Guvenlik", "Saglik Teknolojisi", "Perakende Sensor", "Filo Takip", "Enerji Yonetimi", "Ozel Servis");
    private readonly ComboBox _priorityComboBox = UiTheme.CreateComboBox("Dusuk", "Orta", "Yuksek", "Kritik");
    private readonly ComboBox _statusComboBox = UiTheme.CreateComboBox("Planlandi", "Inceleniyor", "Tamamlandi");
    private readonly DateTimePicker _requestDatePicker = new();

    private int _selectedId;

    public MainForm(string username)
    {
        _username = username;
        Text = "NovaCare Desk - Servis Yonetim Paneli";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1050, 720);
        Size = new Size(1360, 820);
        BackColor = UiTheme.Surface;
        Font = UiTheme.TextFont();

        BuildLayout();
        LoadDashboard();
    }

    private void BuildLayout()
    {
        TableLayoutPanel page = new()
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1
        };
        page.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 250));
        page.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        page.Controls.Add(BuildSideBar(), 0, 0);
        page.Controls.Add(BuildMainArea(), 1, 0);
        Controls.Add(page);
    }

    private Panel BuildSideBar()
    {
        Panel sideBar = new()
        {
            Dock = DockStyle.Fill,
            BackColor = UiTheme.Navy,
            Padding = new Padding(24)
        };

        Label logo = new()
        {
            Text = "NC",
            BackColor = UiTheme.Accent,
            ForeColor = Color.White,
            Font = UiTheme.TitleFont(18),
            TextAlign = ContentAlignment.MiddleCenter,
            Size = new Size(58, 58),
            Location = new Point(24, 26)
        };

        Label company = new()
        {
            Text = "NovaCare\nDesk",
            ForeColor = Color.White,
            Font = UiTheme.TitleFont(18),
            AutoSize = true,
            Location = new Point(92, 28)
        };

        string[] menuItems =
        {
            "Genel Bakis",
            "Servis Talepleri",
            "Musteriler",
            "Teknisyen Takibi",
            "Raporlama"
        };

        FlowLayoutPanel menu = new()
        {
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Location = new Point(24, 142),
            Width = 202,
            Height = 300
        };

        foreach (string item in menuItems)
        {
            Button menuButton = new()
            {
                Text = item,
                ForeColor = item == "Servis Talepleri" ? Color.White : Color.FromArgb(180, 190, 205),
                BackColor = item == "Servis Talepleri" ? UiTheme.AccentDark : UiTheme.Navy,
                FlatStyle = FlatStyle.Flat,
                Font = UiTheme.BoldFont(10.5f),
                TextAlign = ContentAlignment.MiddleLeft,
                Width = 198,
                Height = 42,
                Padding = new Padding(14, 0, 0, 0),
                Margin = new Padding(0, 0, 0, 10),
                Cursor = Cursors.Hand,
                Tag = item
            };

            menuButton.FlatAppearance.BorderSize = 0;
            menuButton.FlatAppearance.MouseOverBackColor = UiTheme.Accent;
            menuButton.Click += SidebarButton_Click;
            _menuButtons.Add(menuButton);
            menu.Controls.Add(menuButton);
        }

        Label footer = new()
        {
            Text = "MSSQL veritabani aktif\nLogin + CRUD + dogrulama",
            ForeColor = Color.FromArgb(129, 230, 217),
            Font = UiTheme.TextFont(9.5f),
            AutoSize = true,
            Location = new Point(28, 650)
        };

        sideBar.Controls.AddRange(new Control[] { logo, company, menu, footer });
        return sideBar;
    }

    private Panel BuildMainArea()
    {
        Panel main = new()
        {
            Dock = DockStyle.Fill,
            BackColor = UiTheme.Surface,
            Padding = new Padding(26),
            AutoScroll = true
        };

        main.Controls.Add(BuildHeader());
        main.Controls.Add(BuildContent());
        return main;
    }

    private Panel BuildHeader()
    {
        Panel header = new()
        {
            Dock = DockStyle.Top,
            Height = 96,
            BackColor = UiTheme.Surface
        };

        Label title = new()
        {
            Text = "Teknik Servis Operasyon Paneli",
            Font = UiTheme.TitleFont(24),
            ForeColor = UiTheme.Ink,
            AutoSize = true,
            Location = new Point(0, 10)
        };

        Label subtitle = new()
        {
            Text = "Akilli cihaz servis talepleri, teknisyen planlamasi ve maliyet takibi",
            Font = UiTheme.TextFont(10.5f),
            ForeColor = UiTheme.Muted,
            AutoSize = true,
            Location = new Point(2, 54)
        };

        Label user = new()
        {
            Text = "Aktif kullanici: " + _username,
            Font = UiTheme.BoldFont(10),
            ForeColor = UiTheme.Ink,
            AutoSize = true,
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            Location = new Point(810, 22)
        };

        Button refreshButton = UiTheme.CreateSecondaryButton("Yenile");
        refreshButton.Width = 108;
        refreshButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        refreshButton.Location = new Point(930, 48);
        refreshButton.Click += (_, _) => LoadDashboard();

        header.Controls.AddRange(new Control[] { title, subtitle, user, refreshButton });
        header.Resize += (_, _) =>
        {
            user.Left = Math.Max(620, header.Width - user.Width - 10);
            refreshButton.Left = Math.Max(620, header.Width - refreshButton.Width - 10);
        };

        return header;
    }

    private TableLayoutPanel BuildContent()
    {
        TableLayoutPanel content = new()
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(0, 96, 0, 0)
        };
        content.RowStyles.Add(new RowStyle(SizeType.Absolute, 132));
        content.RowStyles.Add(new RowStyle(SizeType.Absolute, 274));
        content.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        content.Controls.Add(BuildStats(), 0, 0);
        content.Controls.Add(BuildEditor(), 0, 1);
        content.Controls.Add(BuildGridCard(), 0, 2);
        return content;
    }

    private TableLayoutPanel BuildStats()
    {
        TableLayoutPanel stats = new()
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4
        };

        for (int i = 0; i < 4; i++)
        {
            stats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        }

        stats.Controls.Add(BuildStatCard("Toplam Talep", _totalLabel, "Tum servis kayitlari"), 0, 0);
        stats.Controls.Add(BuildStatCard("Acik Is", _openLabel, "Planlanan ve incelenen"), 1, 0);
        stats.Controls.Add(BuildStatCard("Kritik", _criticalLabel, "Oncelikli mudahale"), 2, 0);
        stats.Controls.Add(BuildStatCard("Aylik Tutar", _revenueLabel, "Tahmini gelir"), 3, 0);
        return stats;
    }

    private Panel BuildStatCard(string title, Label valueLabel, string caption)
    {
        Panel card = UiTheme.CreateCard();
        card.Dock = DockStyle.Fill;
        card.Paint += UiTheme.PaintRoundedPanel;

        Label titleLabel = UiTheme.CreateLabel(title, 10, true);
        titleLabel.Location = new Point(18, 18);

        valueLabel.Text = "0";
        valueLabel.Font = UiTheme.TitleFont(23);
        valueLabel.ForeColor = UiTheme.Ink;
        valueLabel.AutoSize = true;
        valueLabel.Location = new Point(18, 45);

        Label captionLabel = UiTheme.CreateLabel(caption, 9.2f);
        captionLabel.Location = new Point(20, 92);

        card.Controls.AddRange(new Control[] { titleLabel, valueLabel, captionLabel });
        return card;
    }

    private Panel BuildEditor()
    {
        Panel card = UiTheme.CreateCard();
        card.Dock = DockStyle.Fill;
        card.Paint += UiTheme.PaintRoundedPanel;

        Label title = new()
        {
            Text = "Servis Talebi Formu",
            Font = UiTheme.TitleFont(16),
            ForeColor = UiTheme.Ink,
            AutoSize = true,
            Location = new Point(18, 16)
        };

        TableLayoutPanel form = new()
        {
            ColumnCount = 4,
            RowCount = 4,
            Location = new Point(18, 58),
            Width = 1000,
            Height = 154
        };

        for (int i = 0; i < 4; i++)
        {
            form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        }

        ConfigureFormControl(_customerTextBox, true);
        ConfigureFormControl(_deviceTextBox, false);
        ConfigureFormControl(_technicianTextBox, true);
        _costTextBox.KeyPress += CostTextBox_KeyPress;
        _notesTextBox.Width = 230;

        _requestDatePicker.Format = DateTimePickerFormat.Short;
        _requestDatePicker.Font = UiTheme.TextFont(10.5f);
        _requestDatePicker.Height = 34;

        AddFormField(form, "Musteri adi - sadece metin", _customerTextBox, 0, 0);
        AddFormField(form, "Cihaz / urun", _deviceTextBox, 1, 0);
        AddFormField(form, "Kategori", _categoryComboBox, 2, 0);
        AddFormField(form, "Oncelik", _priorityComboBox, 3, 0);
        AddFormField(form, "Durum", _statusComboBox, 0, 2);
        AddFormField(form, "Teknisyen - sadece metin", _technicianTextBox, 1, 2);
        AddFormField(form, "Tahmini tutar - sayisal", _costTextBox, 2, 2);
        AddFormField(form, "Kayit tarihi", _requestDatePicker, 3, 2);

        FlowLayoutPanel buttons = new()
        {
            FlowDirection = FlowDirection.LeftToRight,
            Location = new Point(18, 218),
            Width = 520,
            Height = 48
        };

        Button addButton = UiTheme.CreatePrimaryButton("Ekle");
        Button updateButton = UiTheme.CreateSecondaryButton("Guncelle");
        Button deleteButton = UiTheme.CreateDangerButton("Sil");
        Button clearButton = UiTheme.CreateSecondaryButton("Temizle");

        addButton.Width = updateButton.Width = deleteButton.Width = clearButton.Width = 120;
        addButton.Click += AddButton_Click;
        updateButton.Click += UpdateButton_Click;
        deleteButton.Click += DeleteButton_Click;
        clearButton.Click += (_, _) => ClearForm();

        buttons.Controls.AddRange(new Control[] { addButton, updateButton, deleteButton, clearButton });

        Label notesLabel = UiTheme.CreateLabel("Operasyon notu", 9.2f, true);
        notesLabel.Location = new Point(570, 210);
        _notesTextBox.Location = new Point(570, 232);
        _notesTextBox.Width = 430;

        card.Controls.AddRange(new Control[] { title, form, buttons, notesLabel, _notesTextBox });
        card.Resize += (_, _) =>
        {
            form.Width = Math.Max(720, card.Width - 42);
            int noteLeft = Math.Max(570, card.Width - 470);
            notesLabel.Left = noteLeft;
            _notesTextBox.Left = noteLeft;
            _notesTextBox.Width = Math.Max(300, card.Width - noteLeft - 24);
        };
        return card;
    }

    private Panel BuildGridCard()
    {
        Panel card = UiTheme.CreateCard();
        card.Dock = DockStyle.Fill;
        card.Paint += UiTheme.PaintRoundedPanel;

        Label title = new()
        {
            Text = "Servis Kayitlari",
            Font = UiTheme.TitleFont(16),
            ForeColor = UiTheme.Ink,
            AutoSize = true,
            Location = new Point(18, 16)
        };

        ConfigureGrid();
        _grid.Location = new Point(18, 56);
        _grid.Size = new Size(1000, 250);
        _grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _grid.SelectionChanged += Grid_SelectionChanged;

        card.Controls.AddRange(new Control[] { title, _grid });
        card.Resize += (_, _) =>
        {
            _grid.Width = Math.Max(720, card.Width - 42);
            _grid.Height = Math.Max(220, card.Height - 78);
        };

        return card;
    }

    private void ConfigureGrid()
    {
        _grid.AllowUserToAddRows = false;
        _grid.AllowUserToDeleteRows = false;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.BackgroundColor = Color.White;
        _grid.BorderStyle = BorderStyle.None;
        _grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        _grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        _grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(234, 242, 246);
        _grid.ColumnHeadersDefaultCellStyle.ForeColor = UiTheme.Ink;
        _grid.ColumnHeadersDefaultCellStyle.Font = UiTheme.BoldFont(9.5f);
        _grid.ColumnHeadersHeight = 42;
        _grid.DefaultCellStyle.Font = UiTheme.TextFont(9.3f);
        _grid.DefaultCellStyle.ForeColor = UiTheme.Ink;
        _grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(204, 251, 241);
        _grid.DefaultCellStyle.SelectionForeColor = UiTheme.Ink;
        _grid.EnableHeadersVisualStyles = false;
        _grid.MultiSelect = false;
        _grid.ReadOnly = true;
        _grid.RowHeadersVisible = false;
        _grid.RowTemplate.Height = 34;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
    }

    private void SidebarButton_Click(object? sender, EventArgs e)
    {
        if (sender is not Button clickedButton || clickedButton.Tag is not string section)
        {
            return;
        }

        foreach (Button button in _menuButtons)
        {
            bool selected = ReferenceEquals(button, clickedButton);
            button.BackColor = selected ? UiTheme.AccentDark : UiTheme.Navy;
            button.ForeColor = selected ? Color.White : Color.FromArgb(180, 190, 205);
        }

        switch (section)
        {
            case "Genel Bakis":
                LoadDashboard();
                MessageBox.Show("Dashboard kartlari ve servis listesi yenilendi.", "Genel Bakis", MessageBoxButtons.OK, MessageBoxIcon.Information);
                break;
            case "Servis Talepleri":
                _customerTextBox.Focus();
                break;
            case "Musteriler":
                MessageBox.Show("Musteri bilgileri servis kayitlari uzerinden yonetiliyor. Bir kayit secerek musteri, cihaz ve operasyon notunu guncelleyebilirsiniz.", "Musteriler", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _grid.Focus();
                break;
            case "Teknisyen Takibi":
                MessageBox.Show("Teknisyen atamasi servis talebi formundaki Teknisyen alanindan yapilir. Liste uzerinden kayit secip atamayi guncelleyebilirsiniz.", "Teknisyen Takibi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _technicianTextBox.Focus();
                break;
            case "Raporlama":
                MessageBox.Show(
                    $"Toplam talep: {_totalLabel.Text}\nAcik is: {_openLabel.Text}\nKritik talep: {_criticalLabel.Text}\nAylik tahmini tutar: {_revenueLabel.Text}",
                    "Raporlama Ozeti",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                break;
        }
    }

    private void LoadDashboard()
    {
        try
        {
            DashboardStats stats = DatabaseHelper.GetDashboardStats();
            _totalLabel.Text = stats.TotalRequests.ToString();
            _openLabel.Text = stats.OpenRequests.ToString();
            _criticalLabel.Text = stats.CriticalRequests.ToString();
            _revenueLabel.Text = stats.MonthlyRevenue.ToString("C0");

            _grid.DataSource = DatabaseHelper.GetServiceRequests();
            if (_grid.Columns.Contains("Id"))
            {
                _grid.Columns["Id"].Visible = false;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Veriler yuklenirken hata olustu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void AddButton_Click(object? sender, EventArgs e)
    {
        if (!TryBuildRequest(out ServiceRequest request))
        {
            return;
        }

        try
        {
            DatabaseHelper.AddServiceRequest(request);
            MessageBox.Show("Servis talebi basariyla eklendi.", "Kayit Eklendi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearForm();
            LoadDashboard();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Kayit eklenirken hata olustu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void UpdateButton_Click(object? sender, EventArgs e)
    {
        if (_selectedId <= 0)
        {
            MessageBox.Show("Guncellemek icin listeden bir kayit secin.", "Secim Gerekli", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!TryBuildRequest(out ServiceRequest request))
        {
            return;
        }

        request.Id = _selectedId;

        try
        {
            DatabaseHelper.UpdateServiceRequest(request);
            MessageBox.Show("Servis talebi guncellendi.", "Kayit Guncellendi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearForm();
            LoadDashboard();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Kayit guncellenirken hata olustu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DeleteButton_Click(object? sender, EventArgs e)
    {
        if (_selectedId <= 0)
        {
            MessageBox.Show("Silmek icin listeden bir kayit secin.", "Secim Gerekli", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DialogResult answer = MessageBox.Show("Secili servis talebini silmek istiyor musunuz?", "Silme Onayi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (answer != DialogResult.Yes)
        {
            return;
        }

        try
        {
            DatabaseHelper.DeleteServiceRequest(_selectedId);
            MessageBox.Show("Servis talebi silindi.", "Kayit Silindi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearForm();
            LoadDashboard();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Kayit silinirken hata olustu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private bool TryBuildRequest(out ServiceRequest request)
    {
        request = new ServiceRequest();

        if (string.IsNullOrWhiteSpace(_customerTextBox.Text) ||
            string.IsNullOrWhiteSpace(_deviceTextBox.Text) ||
            string.IsNullOrWhiteSpace(_technicianTextBox.Text) ||
            string.IsNullOrWhiteSpace(_costTextBox.Text))
        {
            MessageBox.Show("Musteri, cihaz, teknisyen ve tutar alanlari zorunludur.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        if (!decimal.TryParse(_costTextBox.Text, out decimal cost) || cost <= 0)
        {
            MessageBox.Show("Tahmini tutar alanina 0'dan buyuk sayisal bir deger girin.", "Gecersiz Tutar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        request = new ServiceRequest
        {
            CustomerName = _customerTextBox.Text,
            DeviceName = _deviceTextBox.Text,
            Category = _categoryComboBox.Text,
            Priority = _priorityComboBox.Text,
            Status = _statusComboBox.Text,
            Technician = _technicianTextBox.Text,
            EstimatedCost = cost,
            RequestDate = _requestDatePicker.Value.Date,
            Notes = _notesTextBox.Text
        };
        return true;
    }

    private void Grid_SelectionChanged(object? sender, EventArgs e)
    {
        if (_grid.CurrentRow?.DataBoundItem is not DataRowView row)
        {
            return;
        }

        _selectedId = Convert.ToInt32(row["Id"]);
        _customerTextBox.Text = row["Musteri"].ToString();
        _deviceTextBox.Text = row["Cihaz"].ToString();
        _categoryComboBox.Text = row["Kategori"].ToString();
        _priorityComboBox.Text = row["Oncelik"].ToString();
        _statusComboBox.Text = row["Durum"].ToString();
        _technicianTextBox.Text = row["Teknisyen"].ToString();
        _costTextBox.Text = Convert.ToDecimal(row["Tahmini Tutar"]).ToString("0.##");
        _requestDatePicker.Value = Convert.ToDateTime(row["Kayit Tarihi"]);
        _notesTextBox.Text = row["Notlar"].ToString();
    }

    private void ClearForm()
    {
        _selectedId = 0;
        _customerTextBox.Clear();
        _deviceTextBox.Clear();
        _technicianTextBox.Clear();
        _costTextBox.Clear();
        _notesTextBox.Clear();
        _categoryComboBox.SelectedIndex = 0;
        _priorityComboBox.SelectedIndex = 0;
        _statusComboBox.SelectedIndex = 0;
        _requestDatePicker.Value = DateTime.Today;
        _grid.ClearSelection();
    }

    private static void AddFormField(TableLayoutPanel table, string labelText, Control input, int column, int row)
    {
        Panel host = new()
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(0, 0, 14, 4)
        };

        Label label = UiTheme.CreateLabel(labelText, 9.2f, true);
        label.Dock = DockStyle.Top;
        input.Dock = DockStyle.Top;
        input.Width = 210;

        host.Controls.Add(input);
        host.Controls.Add(label);
        table.Controls.Add(host, column, row);
        table.SetRowSpan(host, 2);
    }

    private static void ConfigureFormControl(TextBox textBox, bool textOnly)
    {
        textBox.Width = 220;
        if (textOnly)
        {
            textBox.KeyPress += TextOnly_KeyPress;
        }
    }

    private static void TextOnly_KeyPress(object? sender, KeyPressEventArgs e)
    {
        // Yönergede istenen metinsel giriş kontrolü müşteri ve teknisyen alanlarında uygulanır.
        if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
        {
            e.Handled = true;
        }
    }

    private static void CostTextBox_KeyPress(object? sender, KeyPressEventArgs e)
    {
        TextBox textBox = (TextBox)sender!;
        bool separatorAlreadyExists = textBox.Text.Contains(',') || textBox.Text.Contains('.');
        bool isSeparator = e.KeyChar is ',' or '.';

        if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && !(isSeparator && !separatorAlreadyExists))
        {
            e.Handled = true;
        }

        if (e.KeyChar == '.')
        {
            e.KeyChar = ',';
        }
    }
}
