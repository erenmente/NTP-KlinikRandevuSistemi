namespace KlinikRandevu.WinForms.Formlar;

partial class HastaForm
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
        lblAciklama = new DevExpress.XtraEditors.LabelControl();
        lblTcKimlikNo = new DevExpress.XtraEditors.LabelControl();
        txtTcKimlikNo = new DevExpress.XtraEditors.TextEdit();
        lblAd = new DevExpress.XtraEditors.LabelControl();
        txtAd = new DevExpress.XtraEditors.TextEdit();
        lblSoyad = new DevExpress.XtraEditors.LabelControl();
        txtSoyad = new DevExpress.XtraEditors.TextEdit();
        lblogumTarihi = new DevExpress.XtraEditors.LabelControl();
        dtDogumTarihi = new DevExpress.XtraEditors.DateEdit();
        lblCinsiyet = new DevExpress.XtraEditors.LabelControl();
        rdoCinsiyet = new DevExpress.XtraEditors.RadioGroup();
        lblTelefon = new DevExpress.XtraEditors.LabelControl();
        txtTelefon = new DevExpress.XtraEditors.TextEdit();
        lblSifre = new DevExpress.XtraEditors.LabelControl();
        txtSifre = new DevExpress.XtraEditors.TextEdit();
        pnlButonlar = new FlowLayoutPanel();
        btnVazgec = new DevExpress.XtraEditors.SimpleButton();
        btnKaydet = new DevExpress.XtraEditors.SimpleButton();
        tablo.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)txtTcKimlikNo.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtAd.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtSoyad.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dtDogumTarihi.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dtDogumTarihi.Properties.CalendarTimeProperties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)rdoCinsiyet.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtTelefon.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtSifre.Properties).BeginInit();
        pnlButonlar.SuspendLayout();
        SuspendLayout();
        // 
        // tablo
        // 
        tablo.ColumnCount = 2;
        tablo.ColumnStyles.Add(new ColumnStyle());
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tablo.Controls.Add(lblAciklama, 0, 0);
        tablo.SetColumnSpan(lblAciklama, 2);
        tablo.Controls.Add(lblTcKimlikNo, 0, 1);
        tablo.Controls.Add(txtTcKimlikNo, 1, 1);
        tablo.Controls.Add(lblAd, 0, 2);
        tablo.Controls.Add(txtAd, 1, 2);
        tablo.Controls.Add(lblSoyad, 0, 3);
        tablo.Controls.Add(txtSoyad, 1, 3);
        tablo.Controls.Add(lblogumTarihi, 0, 4);
        tablo.Controls.Add(dtDogumTarihi, 1, 4);
        tablo.Controls.Add(lblCinsiyet, 0, 5);
        tablo.Controls.Add(rdoCinsiyet, 1, 5);
        tablo.Controls.Add(lblTelefon, 0, 6);
        tablo.Controls.Add(txtTelefon, 1, 6);
        tablo.Controls.Add(lblSifre, 0, 7);
        tablo.Controls.Add(txtSifre, 1, 7);
        tablo.Dock = DockStyle.Fill;
        tablo.Name = "tablo";
        tablo.Padding = new Padding(16, 14, 16, 4);
        tablo.RowCount = 9;
        tablo.RowStyles.Add(new RowStyle());
        tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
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
        // lblAciklama
        // 
        lblAciklama.Appearance.Options.UseTextOptions = true;
        lblAciklama.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
        lblAciklama.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
        lblAciklama.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        lblAciklama.Margin = new Padding(3, 4, 3, 4);
        lblAciklama.Name = "lblAciklama";
        // 
        // lblTcKimlikNo
        // 
        lblTcKimlikNo.Anchor = AnchorStyles.Left;
        lblTcKimlikNo.Margin = new Padding(3, 3, 12, 3);
        lblTcKimlikNo.Name = "lblTcKimlikNo";
        lblTcKimlikNo.Text = "TC kimlik no";
        // 
        // txtTcKimlikNo
        // 
        txtTcKimlikNo.Dock = DockStyle.Fill;
        txtTcKimlikNo.Margin = new Padding(3, 4, 3, 4);
        txtTcKimlikNo.Name = "txtTcKimlikNo";
        txtTcKimlikNo.Properties.MaxLength = 11;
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
        // lblogumTarihi
        // 
        lblogumTarihi.Anchor = AnchorStyles.Left;
        lblogumTarihi.Margin = new Padding(3, 3, 12, 3);
        lblogumTarihi.Name = "lblogumTarihi";
        lblogumTarihi.Text = "Doğum tarihi";
        // 
        // dtDogumTarihi
        // 
        dtDogumTarihi.Dock = DockStyle.Fill;
        dtDogumTarihi.Margin = new Padding(3, 4, 3, 4);
        dtDogumTarihi.Name = "dtDogumTarihi";
        dtDogumTarihi.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        // 
        // lblCinsiyet
        // 
        lblCinsiyet.Anchor = AnchorStyles.Left;
        lblCinsiyet.Margin = new Padding(3, 3, 12, 3);
        lblCinsiyet.Name = "lblCinsiyet";
        lblCinsiyet.Text = "Cinsiyet";
        // 
        // rdoCinsiyet
        // 
        rdoCinsiyet.Dock = DockStyle.Fill;
        rdoCinsiyet.Margin = new Padding(3, 4, 3, 4);
        rdoCinsiyet.Name = "rdoCinsiyet";
        rdoCinsiyet.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        rdoCinsiyet.Properties.Columns = 2;
        // 
        // lblTelefon
        // 
        lblTelefon.Anchor = AnchorStyles.Left;
        lblTelefon.Margin = new Padding(3, 3, 12, 3);
        lblTelefon.Name = "lblTelefon";
        lblTelefon.Text = "Telefon";
        // 
        // txtTelefon
        // 
        txtTelefon.Dock = DockStyle.Fill;
        txtTelefon.Margin = new Padding(3, 4, 3, 4);
        txtTelefon.Name = "txtTelefon";
        txtTelefon.Properties.MaxLength = 20;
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
        // HastaForm
        // 
        AcceptButton = btnKaydet;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        CancelButton = btnVazgec;
        ClientSize = new Size(480, 372);
        Controls.Add(tablo);
        Controls.Add(pnlButonlar);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "HastaForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Hasta";
        tablo.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)txtTcKimlikNo.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtAd.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtSoyad.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)dtDogumTarihi.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)dtDogumTarihi.Properties.CalendarTimeProperties).EndInit();
        ((System.ComponentModel.ISupportInitialize)rdoCinsiyet.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtTelefon.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtSifre.Properties).EndInit();
        pnlButonlar.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private TableLayoutPanel tablo;
    private DevExpress.XtraEditors.LabelControl lblAciklama;
    private DevExpress.XtraEditors.LabelControl lblTcKimlikNo;
    private DevExpress.XtraEditors.TextEdit txtTcKimlikNo;
    private DevExpress.XtraEditors.LabelControl lblAd;
    private DevExpress.XtraEditors.TextEdit txtAd;
    private DevExpress.XtraEditors.LabelControl lblSoyad;
    private DevExpress.XtraEditors.TextEdit txtSoyad;
    private DevExpress.XtraEditors.LabelControl lblogumTarihi;
    private DevExpress.XtraEditors.DateEdit dtDogumTarihi;
    private DevExpress.XtraEditors.LabelControl lblCinsiyet;
    private DevExpress.XtraEditors.RadioGroup rdoCinsiyet;
    private DevExpress.XtraEditors.LabelControl lblTelefon;
    private DevExpress.XtraEditors.TextEdit txtTelefon;
    private DevExpress.XtraEditors.LabelControl lblSifre;
    private DevExpress.XtraEditors.TextEdit txtSifre;
    private FlowLayoutPanel pnlButonlar;
    private DevExpress.XtraEditors.SimpleButton btnVazgec;
    private DevExpress.XtraEditors.SimpleButton btnKaydet;
}
