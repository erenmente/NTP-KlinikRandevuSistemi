namespace KlinikRandevu.WinForms.Formlar;

partial class DoktorForm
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

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        tablo = new TableLayoutPanel();
        lblAd = new DevExpress.XtraEditors.LabelControl();
        txtAd = new DevExpress.XtraEditors.TextEdit();
        lblSoyad = new DevExpress.XtraEditors.LabelControl();
        txtSoyad = new DevExpress.XtraEditors.TextEdit();
        lblBolum = new DevExpress.XtraEditors.LabelControl();
        lkpBolum = new DevExpress.XtraEditors.LookUpEdit();
        lblKullaniciAdi = new DevExpress.XtraEditors.LabelControl();
        txtKullaniciAdi = new DevExpress.XtraEditors.TextEdit();
        lblSifre = new DevExpress.XtraEditors.LabelControl();
        txtSifre = new DevExpress.XtraEditors.TextEdit();
        lblAciklama = new DevExpress.XtraEditors.LabelControl();
        lblSaatler = new DevExpress.XtraEditors.LabelControl();
        grdSaatler = new DevExpress.XtraGrid.GridControl();
        viewSaatler = new DevExpress.XtraGrid.Views.Grid.GridView();
        pnlButonlar = new FlowLayoutPanel();
        btnVazgec = new DevExpress.XtraEditors.SimpleButton();
        btnKaydet = new DevExpress.XtraEditors.SimpleButton();
        tablo.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)txtAd.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtSoyad.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lkpBolum.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtKullaniciAdi.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtSifre.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)grdSaatler).BeginInit();
        ((System.ComponentModel.ISupportInitialize)viewSaatler).BeginInit();
        pnlButonlar.SuspendLayout();
        SuspendLayout();
        // 
        // tablo
        // 
        tablo.ColumnCount = 2;
        tablo.ColumnStyles.Add(new ColumnStyle());
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tablo.Controls.Add(lblAd, 0, 0);
        tablo.Controls.Add(txtAd, 1, 0);
        tablo.Controls.Add(lblSoyad, 0, 1);
        tablo.Controls.Add(txtSoyad, 1, 1);
        tablo.Controls.Add(lblBolum, 0, 2);
        tablo.Controls.Add(lkpBolum, 1, 2);
        tablo.Controls.Add(lblKullaniciAdi, 0, 3);
        tablo.Controls.Add(txtKullaniciAdi, 1, 3);
        tablo.Controls.Add(lblSifre, 0, 4);
        tablo.Controls.Add(txtSifre, 1, 4);
        tablo.Controls.Add(lblAciklama, 0, 5);
        tablo.SetColumnSpan(lblAciklama, 2);
        tablo.Controls.Add(lblSaatler, 0, 6);
        tablo.Controls.Add(grdSaatler, 1, 6);
        tablo.Dock = DockStyle.Fill;
        tablo.Name = "tablo";
        tablo.Padding = new Padding(16, 14, 16, 4);
        tablo.RowCount = 8;
        tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        tablo.RowStyles.Add(new RowStyle());
        tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 272F));
        tablo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        // 
        // pnlButonlar
        // 
        pnlButonlar.Controls.Add(btnVazgec);
        pnlButonlar.Controls.Add(btnKaydet);
        pnlButonlar.AutoSize = true;
        pnlButonlar.Dock = DockStyle.Bottom;
        pnlButonlar.FlowDirection = FlowDirection.RightToLeft;
        pnlButonlar.Name = "pnlButonlar";
        pnlButonlar.Padding = new Padding(13, 6, 13, 12);
        // 
        // lblAd
        // 
        lblAd.Anchor = AnchorStyles.Left;
        lblAd.Margin = new Padding(3, 3, 12, 3);
        lblAd.Name = "lblAd";
        lblAd.Text = "Ad";
        // 
        // txtAd
        // 
        txtAd.Dock = DockStyle.Fill;
        txtAd.Margin = new Padding(3, 4, 3, 4);
        txtAd.Name = "txtAd";
        txtAd.Properties.MaxLength = 50;
        // 
        // lblSoyad
        // 
        lblSoyad.Anchor = AnchorStyles.Left;
        lblSoyad.Margin = new Padding(3, 3, 12, 3);
        lblSoyad.Name = "lblSoyad";
        lblSoyad.Text = "Soyad";
        // 
        // txtSoyad
        // 
        txtSoyad.Dock = DockStyle.Fill;
        txtSoyad.Margin = new Padding(3, 4, 3, 4);
        txtSoyad.Name = "txtSoyad";
        txtSoyad.Properties.MaxLength = 50;
        // 
        // lblBolum
        // 
        lblBolum.Anchor = AnchorStyles.Left;
        lblBolum.Margin = new Padding(3, 3, 12, 3);
        lblBolum.Name = "lblBolum";
        lblBolum.Text = "Bölüm";
        // 
        // lkpBolum
        // 
        lkpBolum.Dock = DockStyle.Fill;
        lkpBolum.Margin = new Padding(3, 4, 3, 4);
        lkpBolum.Name = "lkpBolum";
        lkpBolum.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        lkpBolum.Properties.NullText = "Seçiniz";
        // 
        // lblKullaniciAdi
        // 
        lblKullaniciAdi.Anchor = AnchorStyles.Left;
        lblKullaniciAdi.Margin = new Padding(3, 3, 12, 3);
        lblKullaniciAdi.Name = "lblKullaniciAdi";
        lblKullaniciAdi.Text = "Kullanıcı adı";
        // 
        // txtKullaniciAdi
        // 
        txtKullaniciAdi.Dock = DockStyle.Fill;
        txtKullaniciAdi.Margin = new Padding(3, 4, 3, 4);
        txtKullaniciAdi.Name = "txtKullaniciAdi";
        txtKullaniciAdi.Properties.MaxLength = 50;
        // 
        // lblSifre
        // 
        lblSifre.Anchor = AnchorStyles.Left;
        lblSifre.Margin = new Padding(3, 3, 12, 3);
        lblSifre.Name = "lblSifre";
        lblSifre.Text = "Şifre";
        // 
        // txtSifre
        // 
        txtSifre.Dock = DockStyle.Fill;
        txtSifre.Margin = new Padding(3, 4, 3, 4);
        txtSifre.Name = "txtSifre";
        txtSifre.Properties.UseSystemPasswordChar = true;
        // 
        // lblAciklama
        // 
        lblAciklama.Appearance.Options.UseTextOptions = true;
        lblAciklama.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
        lblAciklama.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
        lblAciklama.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        lblAciklama.Margin = new Padding(3, 4, 3, 4);
        lblAciklama.Name = "lblAciklama";
        // 
        // lblSaatler
        // 
        lblSaatler.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblSaatler.Margin = new Padding(3, 8, 12, 3);
        lblSaatler.Name = "lblSaatler";
        lblSaatler.Text = "Çalışma saatleri";
        // 
        // viewSaatler
        // 
        viewSaatler.GridControl = grdSaatler;
        viewSaatler.Name = "viewSaatler";
        viewSaatler.OptionsView.ShowGroupPanel = false;
        viewSaatler.OptionsView.ShowIndicator = false;
        // 
        // grdSaatler
        // 
        grdSaatler.Dock = DockStyle.Fill;
        grdSaatler.Margin = new Padding(3, 4, 3, 4);
        grdSaatler.Name = "grdSaatler";
        grdSaatler.MainView = viewSaatler;
        grdSaatler.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { viewSaatler });
        // 
        // btnVazgec
        // 
        btnVazgec.Margin = new Padding(3);
        btnVazgec.Name = "btnVazgec";
        btnVazgec.Size = new Size(100, 32);
        btnVazgec.Text = "Vazgeç";
        btnVazgec.DialogResult = DialogResult.Cancel;
        // 
        // btnKaydet
        // 
        btnKaydet.Margin = new Padding(3);
        btnKaydet.Name = "btnKaydet";
        btnKaydet.Size = new Size(100, 32);
        btnKaydet.Text = "Kaydet";
        btnKaydet.Click += btnKaydet_Click;
        // 
        // DoktorForm
        // 
        AcceptButton = btnKaydet;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        CancelButton = btnVazgec;
        ClientSize = new Size(600, 568);
        Controls.Add(tablo);
        Controls.Add(pnlButonlar);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "DoktorForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Doktor";
        tablo.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)txtAd.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtSoyad.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)lkpBolum.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtKullaniciAdi.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtSifre.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)grdSaatler).EndInit();
        ((System.ComponentModel.ISupportInitialize)viewSaatler).EndInit();
        pnlButonlar.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private TableLayoutPanel tablo;
    private DevExpress.XtraEditors.LabelControl lblAd;
    private DevExpress.XtraEditors.TextEdit txtAd;
    private DevExpress.XtraEditors.LabelControl lblSoyad;
    private DevExpress.XtraEditors.TextEdit txtSoyad;
    private DevExpress.XtraEditors.LabelControl lblBolum;
    private DevExpress.XtraEditors.LookUpEdit lkpBolum;
    private DevExpress.XtraEditors.LabelControl lblKullaniciAdi;
    private DevExpress.XtraEditors.TextEdit txtKullaniciAdi;
    private DevExpress.XtraEditors.LabelControl lblSifre;
    private DevExpress.XtraEditors.TextEdit txtSifre;
    private DevExpress.XtraEditors.LabelControl lblAciklama;
    private DevExpress.XtraEditors.LabelControl lblSaatler;
    private DevExpress.XtraGrid.GridControl grdSaatler;
    private DevExpress.XtraGrid.Views.Grid.GridView viewSaatler;
    private FlowLayoutPanel pnlButonlar;
    private DevExpress.XtraEditors.SimpleButton btnVazgec;
    private DevExpress.XtraEditors.SimpleButton btnKaydet;
}
