namespace KlinikRandevu.WinForms.Sayfalar;

partial class ListeSayfasi
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Component Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        pnlDugmeler = new FlowLayoutPanel();
        btnYeni = new DevExpress.XtraEditors.SimpleButton();
        btnDuzenle = new DevExpress.XtraEditors.SimpleButton();
        btnSil = new DevExpress.XtraEditors.SimpleButton();
        btnPdf = new DevExpress.XtraEditors.SimpleButton();
        tablo = new DevExpress.XtraGrid.GridControl();
        gorunum = new DevExpress.XtraGrid.Views.Grid.GridView();
        pnlDugmeler.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)tablo).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gorunum).BeginInit();
        SuspendLayout();
        // 
        // pnlDugmeler
        // 
        pnlDugmeler.AutoSize = true;
        pnlDugmeler.Controls.Add(btnYeni);
        pnlDugmeler.Controls.Add(btnDuzenle);
        pnlDugmeler.Controls.Add(btnSil);
        pnlDugmeler.Controls.Add(btnPdf);
        pnlDugmeler.Dock = DockStyle.Top;
        pnlDugmeler.Name = "pnlDugmeler";
        pnlDugmeler.Padding = new Padding(13, 0, 13, 8);
        // 
        // btnYeni
        // 
        btnYeni.AutoSize = true;
        btnYeni.ImageOptions.ImageUri.Uri = "svgimages/icon%20builder/actions_addcircled.svg";
        btnYeni.ImageOptions.SvgImageSize = new Size(18, 18);
        btnYeni.Margin = new Padding(3);
        btnYeni.Name = "btnYeni";
        btnYeni.Padding = new Padding(8, 4, 8, 4);
        btnYeni.Text = "Yeni";
        btnYeni.Click += btnYeni_Click;
        // 
        // btnDuzenle
        // 
        btnDuzenle.AutoSize = true;
        btnDuzenle.ImageOptions.ImageUri.Uri = "svgimages/dashboards/edit.svg";
        btnDuzenle.ImageOptions.SvgImageSize = new Size(18, 18);
        btnDuzenle.Margin = new Padding(3);
        btnDuzenle.Name = "btnDuzenle";
        btnDuzenle.Padding = new Padding(8, 4, 8, 4);
        btnDuzenle.Text = "Düzenle";
        btnDuzenle.Click += btnDuzenle_Click;
        // 
        // btnSil
        // 
        btnSil.AutoSize = true;
        btnSil.ImageOptions.ImageUri.Uri = "svgimages/icon%20builder/actions_trash.svg";
        btnSil.ImageOptions.SvgImageSize = new Size(18, 18);
        btnSil.Margin = new Padding(3);
        btnSil.Name = "btnSil";
        btnSil.Padding = new Padding(8, 4, 8, 4);
        btnSil.Text = "Sil";
        btnSil.Click += btnSil_Click;
        // 
        // btnPdf
        // 
        btnPdf.AutoSize = true;
        btnPdf.ImageOptions.ImageUri.Uri = "svgimages/export/exporttopdf.svg";
        btnPdf.ImageOptions.SvgImageSize = new Size(18, 18);
        btnPdf.Margin = new Padding(3);
        btnPdf.Name = "btnPdf";
        btnPdf.Padding = new Padding(8, 4, 8, 4);
        btnPdf.Text = "PDF olarak kaydet";
        btnPdf.Click += btnPdf_Click;
        // 
        // tablo
        // 
        tablo.Dock = DockStyle.Fill;
        tablo.MainView = gorunum;
        tablo.Name = "tablo";
        tablo.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gorunum });
        // 
        // gorunum
        // 
        gorunum.GridControl = tablo;
        gorunum.Name = "gorunum";
        gorunum.OptionsBehavior.AutoPopulateColumns = false;
        gorunum.OptionsBehavior.Editable = false;
        gorunum.OptionsDetail.EnableMasterViewMode = false;
        gorunum.OptionsFind.AlwaysVisible = true;
        gorunum.OptionsFind.FindNullPrompt = "Tabloda ara...";
        gorunum.OptionsSelection.EnableAppearanceFocusedCell = false;
        gorunum.OptionsView.ShowGroupPanel = false;
        gorunum.OptionsView.ShowIndicator = false;
        gorunum.CustomColumnDisplayText += gorunum_CustomColumnDisplayText;
        gorunum.DoubleClick += gorunum_DoubleClick;
        // 
        // ListeSayfasi
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Controls.Add(tablo);
        Controls.Add(pnlDugmeler);
        Name = "ListeSayfasi";
        Size = new Size(900, 560);
        pnlDugmeler.ResumeLayout(false);
        pnlDugmeler.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)tablo).EndInit();
        ((System.ComponentModel.ISupportInitialize)gorunum).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private FlowLayoutPanel pnlDugmeler;
    protected DevExpress.XtraEditors.SimpleButton btnYeni;
    protected DevExpress.XtraEditors.SimpleButton btnDuzenle;
    protected DevExpress.XtraEditors.SimpleButton btnSil;
    protected DevExpress.XtraEditors.SimpleButton btnPdf;
    private DevExpress.XtraGrid.GridControl tablo;
    protected DevExpress.XtraGrid.Views.Grid.GridView gorunum;
}
