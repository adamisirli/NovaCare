using NovaCareDesk.Data;
using NovaCareDesk.Forms;

namespace NovaCareDesk;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        try
        {
            DatabaseHelper.InitializeDatabase();
            Application.Run(new LoginForm());
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Veritabani hazirlanirken beklenmeyen bir hata olustu.\n\n" + ex.Message,
                "NovaCare Desk",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
