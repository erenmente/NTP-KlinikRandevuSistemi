namespace KlinikRandevu.WinForms.Formlar;

partial class RandevuForm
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
        lblHasta = new DevExpress.XtraEditors.LabelControl();
        slkHasta = new DevExpress.XtraEditors.SearchLookUpEdit();
        slkHastaGorunum = new DevExpress.XtraGrid.Views.Grid.GridView();
        lblBolum = new DevExpress.XtraEditors.LabelControl();
        lkpBolum = new DevExpress.XtraEditors.LookUpEdit();
        lblDoktor = new DevExpress.XtraEditors.LabelControl();
        lkpDoktor = new DevExpress.XtraEditors.LookUpEdit();
        lblun = new DevExpress.XtraEditors.LabelControl();
        dtGun = new DevExpress.XtraEditors.DateEdit();
        lblSaat = new DevExpress.XtraEditors.LabelControl();
        cmbSaat = new DevExpress.XtraEditors.ComboBoxEdit();
        lblBilgi = new DevExpress.XtraEditors.LabelControl();
        pnlButonlar = new FlowLayoutPanel();
        btnVazgec = new DevExpress.XtraEditors.SimpleButton();
        btnKaydet = new DevExpress.XtraEditors.SimpleButton();
        tablo.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)slkHasta.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)slkHastaGorunum).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lkpBolum.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lkpDoktor.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dtGun.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dtGun.Properties.CalendarTimeProperties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)cmbSaat.Properties).BeginInit();
        pnlButonlar.SuspendLayout();
        SuspendLayout();
        // 
        // tablo
        // 
        tablo.ColumnCount = 2;
        tablo.ColumnStyles.Add(new ColumnStyle());
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tablo.Controls.Add(lblHasta, 0, 0);
        tablo.Controls.Add(slkHasta, 1, 0);
        tablo.Controls.Add(lblBolum, 0, 1);
        tablo.Controls.Add(lkpBolum, 1, 1);
        tablo.Controls.Add(lblDoktor, 0, 2);
        tablo.Controls.Add(lkpDoktor, 1, 2);
        tablo.Controls.Add(lblun, 0, 3);
        tablo.Controls.Add(dtGun, 1, 3);
        tablo.Controls.Add(lblSaat, 0, 4);
        tablo.Controls.Add(cmbSaat, 1, 4);
        tablo.Controls.Add(lblBilgi, 0, 5);
        tablo.SetColumnSpan(lblBilgi, 2);
        tablo.Dock = DockStyle.Fill;
        tablo.Name = "tablo";
        tablo.Padding = new Padding(16, 14, 16, 4);
        tablo.RowCount = 7;
        tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        tablo.RowStyles.Add(new RowStyle());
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
        // lblHasta
        // 
        lblHasta.Anchor = AnchorStyles.Left;
        lblHasta.Margin = new Padding(3, 3, 12, 3);
        lblHasta.Name = "lblHasta";
        lblHasta.Text = "Hasta";
        // 
        // slkHastaGorunum
        // 
        slkHastaGorunum.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
        slkHastaGorunum.Name = "slkHastaGorunum";
        slkHastaGorunum.OptionsSelection.EnableAppearanceFocusedCell = false;
        slkHastaGorunum.OptionsView.ShowGroupPanel = false;
        // 
        // slkHasta
        // 
        slkHasta.Dock = DockStyle.Fill;
        slkHasta.Margin = new Padding(3, 4, 3, 4);
        slkHasta.Name = "slkHasta";
        slkHasta.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        slkHasta.Properties.NullText = "Seçiniz";
        slkHasta.Properties.PopupView = slkHastaGorunum;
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
        lkpBolum.EditValueChanged += lkpBolum_EditValueChanged;
        // 
        // lblDoktor
        // 
        lblDoktor.Anchor = AnchorStyles.Left;
        lblDoktor.Margin = new Padding(3, 3, 12, 3);
        lblDoktor.Name = "lblDoktor";
        lblDoktor.Text = "Doktor";
        // 
        // lkpDoktor
        // 
        lkpDoktor.Dock = DockStyle.Fill;
        lkpDoktor.Margin = new Padding(3, 4, 3, 4);
        lkpDoktor.Name = "lkpDoktor";
        lkpDoktor.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        lkpDoktor.Properties.NullText = "Seçiniz";
        lkpDoktor.EditValueChanged += lkpDoktor_EditValueChanged;
        // 
        // lblun
        // 
        lblun.Anchor = AnchorStyles.Left;
        lblun.Margin = new Padding(3, 3, 12, 3);
        lblun.Name = "lblun";
        lblun.Text = "Gün";
        // 
        // dtGun
        // 
        dtGun.Dock = DockStyle.Fill;
        dtGun.Margin = new Padding(3, 4, 3, 4);
        dtGun.Name = "dtGun";
        dtGun.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        dtGun.EditValueChanged += dtGun_EditValueChanged;
        // 
        // lblSaat
        // 
        lblSaat.Anchor = AnchorStyles.Left;
        lblSaat.Margin = new Padding(3, 3, 12, 3);
        lblSaat.Name = "lblSaat";
        lblSaat.Text = "Saat";
        // 
        // cmbSaat
        // 
        cmbSaat.Dock = DockStyle.Fill;
        cmbSaat.Margin = new Padding(3, 4, 3, 4);
        cmbSaat.Name = "cmbSaat";
        cmbSaat.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
        cmbSaat.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
        // 
        // lblBilgi
        // 
        lblBilgi.Appearance.Options.UseTextOptions = true;
        lblBilgi.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
        lblBilgi.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
        lblBilgi.Dock = DockStyle.Fill;
        lblBilgi.Margin = new Padding(3, 4, 3, 4);
        lblBilgi.Name = "lblBilgi";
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
        btnKaydet.Size = new Size(108, 32);
        btnKaydet.Text = "Randevu al";
        btnKaydet.Click += btnKaydet_Click;
        // 
        // RandevuForm
        // 
        AcceptButton = btnKaydet;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        CancelButton = btnVazgec;
        ClientSize = new Size(500, 296);
        Controls.Add(tablo);
        Controls.Add(pnlButonlar);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "RandevuForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Yeni randevu";
        tablo.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)slkHasta.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)slkHastaGorunum).EndInit();
        ((System.ComponentModel.ISupportInitialize)lkpBolum.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)lkpDoktor.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)dtGun.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)dtGun.Properties.CalendarTimeProperties).EndInit();
        ((System.ComponentModel.ISupportInitialize)cmbSaat.Properties).EndInit();
        pnlButonlar.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private TableLayoutPanel tablo;
    private DevExpress.XtraEditors.LabelControl lblHasta;
    private DevExpress.XtraEditors.SearchLookUpEdit slkHasta;
    private DevExpress.XtraGrid.Views.Grid.GridView slkHastaGorunum;
    private DevExpress.XtraEditors.LabelControl lblBolum;
    private DevExpress.XtraEditors.LookUpEdit lkpBolum;
    private DevExpress.XtraEditors.LabelControl lblDoktor;
    private DevExpress.XtraEditors.LookUpEdit lkpDoktor;
    private DevExpress.XtraEditors.LabelControl lblun;
    private DevExpress.XtraEditors.DateEdit dtGun;
    private DevExpress.XtraEditors.LabelControl lblSaat;
    private DevExpress.XtraEditors.ComboBoxEdit cmbSaat;
    private DevExpress.XtraEditors.LabelControl lblBilgi;
    private FlowLayoutPanel pnlButonlar;
    private DevExpress.XtraEditors.SimpleButton btnVazgec;
    private DevExpress.XtraEditors.SimpleButton btnKaydet;
}
