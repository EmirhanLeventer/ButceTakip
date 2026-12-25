using DevExpress.XtraEditors.Controls;

namespace ButceTakip.UI
{
    // DevExpress'in Türkçe paketi kurulu değil, ekranda görünen düğme yazılarını burada çeviriyoruz
    public class TurkceYazilar : Localizer
    {
        public override string GetLocalizedString(StringId id) => id switch
        {
            StringId.XtraMessageBoxYesButtonText => "Evet",
            StringId.XtraMessageBoxNoButtonText => "Hayır",
            StringId.XtraMessageBoxOkButtonText => "Tamam",
            StringId.XtraMessageBoxCancelButtonText => "İptal",
            StringId.DateEditToday => "Bugün",
            StringId.DateEditClear => "Temizle",
            _ => base.GetLocalizedString(id)
        };
    }
}
