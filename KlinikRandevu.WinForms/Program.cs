namespace KlinikRandevu.WinForms;

static class Program
{
    /// <summary>
    /// Programın başladığı yer: ana ekranı açar.
    /// </summary>
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new AnaForm());
    }
}
