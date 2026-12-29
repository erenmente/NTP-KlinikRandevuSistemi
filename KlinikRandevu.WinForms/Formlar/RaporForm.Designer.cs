namespace KlinikRandevu.WinForms.Formlar;

partial class RaporForm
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
        pnlDugmeler = new FlowLayoutPanel();
        btnPdf = new DevExpress.XtraEditors.SimpleButton();
        btnYazdir = new DevExpress.XtraEditors.SimpleButton();
        btnKapat = new DevExpress.XtraEditors.SimpleButton();
        onizleme = new DevExpress.XtraPrinting.Preview.DocumentViewer();
        pnlDugmeler.SuspendLayout();
        SuspendLayout();
        // 
        // pnlDugmeler
        // 
        pnlDugmeler.AutoSize = true;
        pnlDugmeler.Controls.Add(btnPdf);
        pnlDugmeler.Controls.Add(btnYazdir);
        pnlDugmeler.Controls.Add(btnKapat);
        pnlDugmeler.Dock = DockStyle.Top;
        pnlDugmeler.Name = "pnlDugmeler";
        pnlDugmeler.Padding = new Padding(13, 8, 13, 8);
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
        // btnYazdir
        // 
        btnYazdir.AutoSize = true;
        btnYazdir.ImageOptions.ImageUri.Uri = "svgimages/icon%20builder/actions_print.svg";
        btnYazdir.ImageOptions.SvgImageSize = new Size(18, 18);
        btnYazdir.Margin = new Padding(3);
        btnYazdir.Name = "btnYazdir";
        btnYazdir.Padding = new Padding(8, 4, 8, 4);
        btnYazdir.Text = "Yazdır";
        btnYazdir.Click += btnYazdir_Click;
        // 
        // btnKapat
        // 
        btnKapat.AutoSize = true;
        btnKapat.ImageOptions.ImageUri.Uri = "svgimages/outlook%20inspired/close.svg";
        btnKapat.ImageOptions.SvgImageSize = new Size(18, 18);
        btnKapat.Margin = new Padding(3);
        btnKapat.Name = "btnKapat";
        btnKapat.Padding = new Padding(8, 4, 8, 4);
        btnKapat.Text = "Kapat";
        btnKapat.DialogResult = DialogResult.Cancel;
        // 
        // onizleme
        // 
        onizleme.Dock = DockStyle.Fill;
        onizleme.Name = "onizleme";
        // 
        // RaporForm
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        CancelButton = btnKapat;
        ClientSize = new Size(1000, 700);
        Controls.Add(onizleme);
        Controls.Add(pnlDugmeler);
        Name = "RaporForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Rapor";
        WindowState = FormWindowState.Maximized;
        pnlDugmeler.ResumeLayout(false);
        pnlDugmeler.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private FlowLayoutPanel pnlDugmeler;
    private DevExpress.XtraEditors.SimpleButton btnPdf;
    private DevExpress.XtraEditors.SimpleButton btnYazdir;
    private DevExpress.XtraEditors.SimpleButton btnKapat;
    private DevExpress.XtraPrinting.Preview.DocumentViewer onizleme;
}
