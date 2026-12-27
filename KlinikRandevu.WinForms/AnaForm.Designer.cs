namespace KlinikRandevu.WinForms;

partial class AnaForm
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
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
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        lblDurum = new Label();
        SuspendLayout();
        // 
        // lblDurum
        // 
        lblDurum.Dock = DockStyle.Fill;
        lblDurum.Name = "lblDurum";
        lblDurum.Text = "Veritabanına bağlanılıyor...";
        lblDurum.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // AnaForm
        // 
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 450);
        Controls.Add(lblDurum);
        Name = "AnaForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Klinik Randevu Sistemi";
        Shown += AnaForm_Shown;
        ResumeLayout(false);
    }

    #endregion

    private Label lblDurum;
}
