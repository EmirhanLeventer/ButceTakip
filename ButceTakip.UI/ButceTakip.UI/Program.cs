using ButceTakip.Data;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;

namespace ButceTakip.UI
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);

            try
            {
                using var db = new ButceDbContext();
                db.Database.EnsureCreated();
                Application.Run(new AnaForm(db));
            }
            catch (Exception hata)
            {
                XtraMessageBox.Show(
                    "Program açılamadı: " + hata.Message,
                    "Bütçe Takip", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
