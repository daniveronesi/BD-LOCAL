using System;
using System.IO;
using System.Windows.Forms;

namespace BancoDeDadosLocal
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Define o caminho absoluto da pasta Data junto do .exe
            string dataFolder = Path.Combine(Application.StartupPath, "Data");

            if (!Directory.Exists(dataFolder))
                Directory.CreateDirectory(dataFolder);

            // Define o DataDirectory do .NET para buscar o MDF
            AppDomain.CurrentDomain.SetData("DataDirectory", dataFolder);

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}
