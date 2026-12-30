using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

internal static class Launcher
{
    [STAThread]
    private static void Main()
    {
        try
        {
            string directory = AppDomain.CurrentDomain.BaseDirectory;
            string page = Path.Combine(directory, "工作台预览.html");
            if (!File.Exists(page))
                throw new FileNotFoundException("请将工作台预览.html放在程序同一目录。");

            string executable = FindEdge();
            if (executable == null)
            {
                Process.Start(new ProcessStartInfo(page) { UseShellExecute = true });
                return;
            }

            string url = new Uri(page).AbsoluteUri;
            Process.Start(new ProcessStartInfo(executable, "--app=\"" + url + "\"")
            {
                UseShellExecute = false
            });
        }
        catch (Exception error)
        {
            MessageBox.Show(error.Message, "全流程漫剧工作台", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static string FindEdge()
    {
        Environment.SpecialFolder[] locations = {
            Environment.SpecialFolder.ProgramFilesX86,
            Environment.SpecialFolder.ProgramFiles,
            Environment.SpecialFolder.LocalApplicationData
        };

        foreach (Environment.SpecialFolder location in locations)
        {
            string root = Environment.GetFolderPath(location);
            if (String.IsNullOrEmpty(root)) continue;
            string candidate = Path.Combine(root, "Microsoft", "Edge", "Application", "msedge.exe");
            if (File.Exists(candidate)) return candidate;
        }
        return null;
    }
}
