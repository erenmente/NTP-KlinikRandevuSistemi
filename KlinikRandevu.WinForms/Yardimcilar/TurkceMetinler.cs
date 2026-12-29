using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Localization;

namespace KlinikRandevu.WinForms.Yardimcilar;

/// <summary>DevExpress'in İngilizce düğme yazılarını Türkçeye çevirir.</summary>
public class TurkceMetinler : Localizer
{
    public static void Uygula()
    {
        Active = new TurkceMetinler();
        GridLocalizer.Active = new TurkceTabloMetinleri();
    }

    public override string GetLocalizedString(StringId id)
    {
        return id switch
        {
            StringId.XtraMessageBoxOkButtonText => "Tamam",
            StringId.XtraMessageBoxCancelButtonText => "Vazgeç",
            StringId.XtraMessageBoxYesButtonText => "Evet",
            StringId.XtraMessageBoxNoButtonText => "Hayır",
            StringId.DateEditToday => "Bugün",
            StringId.DateEditClear => "Temizle",
            _ => base.GetLocalizedString(id)
        };
    }
}

/// <summary>Tabloların (GridControl) içindeki hazır yazıların Türkçesi.</summary>
public class TurkceTabloMetinleri : GridLocalizer
{
    public override string GetLocalizedString(GridStringId id)
    {
        return id switch
        {
            GridStringId.FindControlFindButton => "Ara",
            GridStringId.FindControlClearButton => "Temizle",
            _ => base.GetLocalizedString(id)
        };
    }
}
