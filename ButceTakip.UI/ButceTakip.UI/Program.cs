using System.Globalization;
using ButceTakip.Data;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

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
            // Tarih ve para her bilgisayarda Türkçe biçimde yazılsın
            CultureInfo.CurrentCulture = new CultureInfo("tr-TR");
            Localizer.Active = new TurkceYazilar();
            UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);

            try
            {
                using var db = new ButceDbContext();
                db.Database.EnsureCreated();
                Application.Run(new AnaForm(db, new AnahtarDeposu()));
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
