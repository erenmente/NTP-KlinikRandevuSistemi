namespace KlinikRandevu.WinForms.Formlar;

partial class MuayeneForm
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
        lblHastaBilgisi = new DevExpress.XtraEditors.LabelControl();
        lblSikayet = new DevExpress.XtraEditors.LabelControl();
        lblTani = new DevExpress.XtraEditors.LabelControl();
        txtTani = new DevExpress.XtraEditors.TextEdit();
        lblRecete = new DevExpress.XtraEditors.LabelControl();
        memRecete = new DevExpress.XtraEditors.MemoEdit();
        lblNotlar = new DevExpress.XtraEditors.LabelControl();
        memNotlar = new DevExpress.XtraEditors.MemoEdit();
        lblGecmis = new DevExpress.XtraEditors.LabelControl();
        grdGecmis = new DevExpress.XtraGrid.GridControl();
        viewGecmis = new DevExpress.XtraGrid.Views.Grid.GridView();
        pnlButonlar = new FlowLayoutPanel();
        btnVazgec = new DevExpress.XtraEditors.SimpleButton();
        btnKaydet = new DevExpress.XtraEditors.SimpleButton();
        tablo.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)txtTani.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)memRecete.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)memNotlar.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)grdGecmis).BeginInit();
        ((System.ComponentModel.ISupportInitialize)viewGecmis).BeginInit();
        pnlButonlar.SuspendLayout();
        SuspendLayout();
        // 
        // tablo
        // 
        tablo.ColumnCount = 2;
        tablo.ColumnStyles.Add(new ColumnStyle());
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tablo.Controls.Add(lblHastaBilgisi, 0, 0);
        tablo.SetColumnSpan(lblHastaBilgisi, 2);
        tablo.Controls.Add(lblSikayet, 0, 1);
        tablo.SetColumnSpan(lblSikayet, 2);
        tablo.Controls.Add(lblTani, 0, 2);
        tablo.Controls.Add(txtTani, 1, 2);
        tablo.Controls.Add(lblRecete, 0, 3);
        tablo.Controls.Add(memRecete, 1, 3);
        tablo.Controls.Add(lblNotlar, 0, 4);
        tablo.Controls.Add(memNotlar, 1, 4);
        tablo.Controls.Add(lblGecmis, 0, 5);
        tablo.Controls.Add(grdGecmis, 1, 5);
        tablo.Dock = DockStyle.Fill;
        tablo.Name = "tablo";
        tablo.Padding = new Padding(16, 14, 16, 4);
        tablo.RowCount = 6;
        tablo.RowStyles.Add(new RowStyle());
        tablo.RowStyles.Add(new RowStyle());
        tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 110F));
        tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 90F));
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
        // lblHastaBilgisi
        // 
        lblHastaBilgisi.Appearance.Options.UseTextOptions = true;
        lblHastaBilgisi.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
        lblHastaBilgisi.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
        lblHastaBilgisi.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        lblHastaBilgisi.Margin = new Padding(3, 4, 3, 4);
        lblHastaBilgisi.Name = "lblHastaBilgisi";
        lblHastaBilgisi.Appearance.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblHastaBilgisi.Appearance.Options.UseFont = true;
        // 
        // lblSikayet
        // 
        lblSikayet.Appearance.Options.UseTextOptions = true;
        lblSikayet.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
        lblSikayet.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
        lblSikayet.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        lblSikayet.Margin = new Padding(3, 4, 3, 4);
        lblSikayet.Name = "lblSikayet";
        // 
        // lblTani
        // 
        lblTani.Anchor = AnchorStyles.Left;
        lblTani.Margin = new Padding(3, 3, 12, 3);
        lblTani.Name = "lblTani";
        lblTani.Text = "Tanı";
        // 
        // txtTani
        // 
        txtTani.Dock = DockStyle.Fill;
        txtTani.Margin = new Padding(3, 4, 3, 4);
        txtTani.Name = "txtTani";
        txtTani.Properties.MaxLength = 500;
        // 
        // lblRecete
        // 
        lblRecete.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblRecete.Margin = new Padding(3, 8, 12, 3);
        lblRecete.Name = "lblRecete";
        lblRecete.Text = "Reçete";
        // 
        // memRecete
        // 
        memRecete.Dock = DockStyle.Fill;
        memRecete.Margin = new Padding(3, 4, 3, 4);
        memRecete.Name = "memRecete";
        memRecete.Properties.MaxLength = 2000;
        // 
        // lblNotlar
        // 
        lblNotlar.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblNotlar.Margin = new Padding(3, 8, 12, 3);
        lblNotlar.Name = "lblNotlar";
        lblNotlar.Text = "Notlar";
        // 
        // memNotlar
        // 
        memNotlar.Dock = DockStyle.Fill;
        memNotlar.Margin = new Padding(3, 4, 3, 4);
        memNotlar.Name = "memNotlar";
        memNotlar.Properties.MaxLength = 2000;
        // 
        // lblGecmis
        // 
        lblGecmis.Anchor = AnchorStyles.Left | AnchorStyles.Top;
        lblGecmis.Margin = new Padding(3, 8, 12, 3);
        lblGecmis.Name = "lblGecmis";
        lblGecmis.Text = "Önceki muayeneler";
        // 
        // viewGecmis
        // 
        viewGecmis.GridControl = grdGecmis;
        viewGecmis.Name = "viewGecmis";
        viewGecmis.OptionsView.ShowGroupPanel = false;
        viewGecmis.OptionsView.ShowIndicator = false;
        viewGecmis.OptionsBehavior.Editable = false;
        viewGecmis.OptionsDetail.EnableMasterViewMode = false;
        viewGecmis.OptionsSelection.EnableAppearanceFocusedCell = false;
        // 
        // grdGecmis
        // 
        grdGecmis.Dock = DockStyle.Fill;
        grdGecmis.Margin = new Padding(3, 4, 3, 4);
        grdGecmis.Name = "grdGecmis";
        grdGecmis.MainView = viewGecmis;
        grdGecmis.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { viewGecmis });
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
        btnKaydet.Size = new Size(156, 32);
        btnKaydet.Text = "Muayeneyi kaydet";
        btnKaydet.Click += btnKaydet_Click;
        // 
        // MuayeneForm
        // 
        // Çok satırlı kutularda Enter yeni satır açsın diye AcceptButton atanmadı.
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        CancelButton = btnVazgec;
        ClientSize = new Size(760, 570);
        Controls.Add(tablo);
        Controls.Add(pnlButonlar);
        MinimumSize = new Size(760, 560);
        MinimizeBox = false;
        Name = "MuayeneForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Muayene";
        tablo.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)txtTani.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)memRecete.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)memNotlar.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)grdGecmis).EndInit();
        ((System.ComponentModel.ISupportInitialize)viewGecmis).EndInit();
        pnlButonlar.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private TableLayoutPanel tablo;
    private DevExpress.XtraEditors.LabelControl lblHastaBilgisi;
    private DevExpress.XtraEditors.LabelControl lblSikayet;
    private DevExpress.XtraEditors.LabelControl lblTani;
    private DevExpress.XtraEditors.TextEdit txtTani;
    private DevExpress.XtraEditors.LabelControl lblRecete;
    private DevExpress.XtraEditors.MemoEdit memRecete;
    private DevExpress.XtraEditors.LabelControl lblNotlar;
    private DevExpress.XtraEditors.MemoEdit memNotlar;
    private DevExpress.XtraEditors.LabelControl lblGecmis;
    private DevExpress.XtraGrid.GridControl grdGecmis;
    private DevExpress.XtraGrid.Views.Grid.GridView viewGecmis;
    private FlowLayoutPanel pnlButonlar;
    private DevExpress.XtraEditors.SimpleButton btnVazgec;
    private DevExpress.XtraEditors.SimpleButton btnKaydet;
}
