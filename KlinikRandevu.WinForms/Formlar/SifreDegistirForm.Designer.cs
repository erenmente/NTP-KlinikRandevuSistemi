namespace KlinikRandevu.WinForms.Formlar;

partial class SifreDegistirForm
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
        lblMevcutSifre = new DevExpress.XtraEditors.LabelControl();
        txtMevcutSifre = new DevExpress.XtraEditors.TextEdit();
        lblYeniSifre = new DevExpress.XtraEditors.LabelControl();
        txtYeniSifre = new DevExpress.XtraEditors.TextEdit();
        lblYeniSifreTekrar = new DevExpress.XtraEditors.LabelControl();
        txtYeniSifreTekrar = new DevExpress.XtraEditors.TextEdit();
        pnlButonlar = new FlowLayoutPanel();
        btnVazgec = new DevExpress.XtraEditors.SimpleButton();
        btnKaydet = new DevExpress.XtraEditors.SimpleButton();
        tablo.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)txtMevcutSifre.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtYeniSifre.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtYeniSifreTekrar.Properties).BeginInit();
        pnlButonlar.SuspendLayout();
        SuspendLayout();
        // 
        // tablo
        // 
        tablo.ColumnCount = 2;
        tablo.ColumnStyles.Add(new ColumnStyle());
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tablo.Controls.Add(lblMevcutSifre, 0, 0);
        tablo.Controls.Add(txtMevcutSifre, 1, 0);
        tablo.Controls.Add(lblYeniSifre, 0, 1);
        tablo.Controls.Add(txtYeniSifre, 1, 1);
        tablo.Controls.Add(lblYeniSifreTekrar, 0, 2);
        tablo.Controls.Add(txtYeniSifreTekrar, 1, 2);
        tablo.Dock = DockStyle.Fill;
        tablo.Name = "tablo";
        tablo.Padding = new Padding(16, 14, 16, 4);
        tablo.RowCount = 4;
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
        // lblMevcutSifre
        // 
        lblMevcutSifre.Anchor = AnchorStyles.Left;
        lblMevcutSifre.Margin = new Padding(3, 3, 12, 3);
        lblMevcutSifre.Name = "lblMevcutSifre";
        lblMevcutSifre.Text = "Mevcut şifre";
        // 
        // txtMevcutSifre
        // 
        txtMevcutSifre.Dock = DockStyle.Fill;
        txtMevcutSifre.Margin = new Padding(3, 4, 3, 4);
        txtMevcutSifre.Name = "txtMevcutSifre";
        txtMevcutSifre.Properties.UseSystemPasswordChar = true;
        // 
        // lblYeniSifre
        // 
        lblYeniSifre.Anchor = AnchorStyles.Left;
        lblYeniSifre.Margin = new Padding(3, 3, 12, 3);
        lblYeniSifre.Name = "lblYeniSifre";
        lblYeniSifre.Text = "Yeni şifre";
        // 
        // txtYeniSifre
        // 
        txtYeniSifre.Dock = DockStyle.Fill;
        txtYeniSifre.Margin = new Padding(3, 4, 3, 4);
        txtYeniSifre.Name = "txtYeniSifre";
        txtYeniSifre.Properties.UseSystemPasswordChar = true;
        // 
        // lblYeniSifreTekrar
        // 
        lblYeniSifreTekrar.Anchor = AnchorStyles.Left;
        lblYeniSifreTekrar.Margin = new Padding(3, 3, 12, 3);
        lblYeniSifreTekrar.Name = "lblYeniSifreTekrar";
        lblYeniSifreTekrar.Text = "Yeni şifre (tekrar)";
        // 
        // txtYeniSifreTekrar
        // 
        txtYeniSifreTekrar.Dock = DockStyle.Fill;
        txtYeniSifreTekrar.Margin = new Padding(3, 4, 3, 4);
        txtYeniSifreTekrar.Name = "txtYeniSifreTekrar";
        txtYeniSifreTekrar.Properties.UseSystemPasswordChar = true;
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
        // SifreDegistirForm
        // 
        AcceptButton = btnKaydet;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        CancelButton = btnVazgec;
        ClientSize = new Size(440, 184);
        Controls.Add(tablo);
        Controls.Add(pnlButonlar);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "SifreDegistirForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Şifre değiştir";
        tablo.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)txtMevcutSifre.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtYeniSifre.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtYeniSifreTekrar.Properties).EndInit();
        pnlButonlar.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private TableLayoutPanel tablo;
    private DevExpress.XtraEditors.LabelControl lblMevcutSifre;
    private DevExpress.XtraEditors.TextEdit txtMevcutSifre;
    private DevExpress.XtraEditors.LabelControl lblYeniSifre;
    private DevExpress.XtraEditors.TextEdit txtYeniSifre;
    private DevExpress.XtraEditors.LabelControl lblYeniSifreTekrar;
    private DevExpress.XtraEditors.TextEdit txtYeniSifreTekrar;
    private FlowLayoutPanel pnlButonlar;
    private DevExpress.XtraEditors.SimpleButton btnVazgec;
    private DevExpress.XtraEditors.SimpleButton btnKaydet;
}
