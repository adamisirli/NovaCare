using NovaCareDesk.Data;

namespace NovaCareDesk.Forms;

public sealed class LoginForm : Form
{
    private readonly TextBox _usernameTextBox = UiTheme.CreateTextBox();
    private readonly TextBox _passwordTextBox = UiTheme.CreateTextBox();

    public LoginForm()
    {
        Text = "NovaCare Desk - Giris";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(980, 620);
        Size = new Size(1100, 680);
        BackColor = UiTheme.Surface;
        Font = UiTheme.TextFont();

        BuildLayout();
    }

    private void BuildLayout()
    {
        TableLayoutPanel page = new()
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            Padding = new Padding(42)
        };
        page.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
        page.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));

        Panel brandPanel = BuildBrandPanel();
        Panel loginCard = BuildLoginCard();

        page.Controls.Add(brandPanel, 0, 0);
        page.Controls.Add(loginCard, 1, 0);
        Controls.Add(page);
    }

    private Panel BuildBrandPanel()
    {
        Panel panel = new()
        {
            Dock = DockStyle.Fill,
            BackColor = UiTheme.Navy,
            Padding = new Padding(44)
        };

        Label logo = new()
        {
            Text = "NC",
            BackColor = UiTheme.Accent,
            ForeColor = Color.White,
            Font = UiTheme.TitleFont(22),
            TextAlign = ContentAlignment.MiddleCenter,
            Size = new Size(76, 76),
            Location = new Point(44, 44)
        };

        Label company = new()
        {
            Text = "NovaCare Desk",
            ForeColor = Color.White,
            Font = UiTheme.TitleFont(30),
            AutoSize = true,
            Location = new Point(44, 145)
        };

        Label subtitle = new()
        {
            Text = "Akilli bakim, teknik servis ve musteri talepleri icin profesyonel masaustu yonetim paneli.",
            ForeColor = Color.FromArgb(207, 216, 228),
            Font = UiTheme.TextFont(12),
            MaximumSize = new Size(470, 0),
            AutoSize = true,
            Location = new Point(48, 200)
        };

        Label feature = new()
        {
            Text = "Dashboard  |  MSSQL Login  |  CRUD  |  Veri Dogrulama",
            ForeColor = Color.FromArgb(129, 230, 217),
            Font = UiTheme.BoldFont(11),
            AutoSize = true,
            Location = new Point(48, 305)
        };

        panel.Controls.AddRange(new Control[] { logo, company, subtitle, feature });
        return panel;
    }

    private Panel BuildLoginCard()
    {
        Panel card = UiTheme.CreateCard();
        card.Dock = DockStyle.Fill;
        card.Padding = new Padding(44, 70, 44, 70);
        card.Paint += UiTheme.PaintRoundedPanel;

        Label title = new()
        {
            Text = "Yonetim Paneli Girisi",
            Font = UiTheme.TitleFont(22),
            ForeColor = UiTheme.Ink,
            AutoSize = true,
            Location = new Point(44, 70)
        };

        Label hint = new()
        {
            Text = "Varsayilan kullanici: admin / 1234",
            Font = UiTheme.TextFont(10.5f),
            ForeColor = UiTheme.Muted,
            AutoSize = true,
            Location = new Point(48, 116)
        };

        FlowLayoutPanel form = new()
        {
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Location = new Point(48, 172),
            Width = 350,
            AutoSize = true
        };

        _passwordTextBox.PasswordChar = '*';
        _passwordTextBox.KeyPress += PasswordTextBox_KeyPress;
        _passwordTextBox.KeyDown += LoginOnEnter;
        _usernameTextBox.KeyDown += LoginOnEnter;

        Button loginButton = UiTheme.CreatePrimaryButton("Giris Yap");
        loginButton.Width = 350;
        loginButton.Click += LoginButton_Click;

        form.Controls.Add(UiTheme.CreateLabel("Kullanici adi", bold: true));
        form.Controls.Add(_usernameTextBox);
        form.Controls.Add(UiTheme.CreateLabel("Sifre - sadece sayisal giris", bold: true));
        form.Controls.Add(_passwordTextBox);
        form.Controls.Add(loginButton);

        card.Controls.AddRange(new Control[] { title, hint, form });
        return card;
    }

    private void LoginButton_Click(object? sender, EventArgs e)
    {
        TryLogin();
    }

    private void LoginOnEnter(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            TryLogin();
        }
    }

    private void PasswordTextBox_KeyPress(object? sender, KeyPressEventArgs e)
    {
        // Yönergede istenen sayısal giriş kontrolü login şifresinde uygulanır.
        if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
        {
            e.Handled = true;
        }
    }

    private void TryLogin()
    {
        if (string.IsNullOrWhiteSpace(_usernameTextBox.Text) || string.IsNullOrWhiteSpace(_passwordTextBox.Text))
        {
            MessageBox.Show("Lutfen kullanici adi ve sifre alanlarini doldurun.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            if (!DatabaseHelper.ValidateLogin(_usernameTextBox.Text, _passwordTextBox.Text))
            {
                MessageBox.Show("Kullanici adi veya sifre hatali.", "Giris Basarisiz", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Hide();
            using MainForm mainForm = new(_usernameTextBox.Text.Trim());
            mainForm.ShowDialog();
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Giris kontrolu sirasinda hata olustu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
