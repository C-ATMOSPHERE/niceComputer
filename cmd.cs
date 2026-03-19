using System.Diagnostics;

namespace niceComputer
{
    public static class CMD
    {
        public static void Run(string command, string arguments = "")
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = command,
                Arguments = arguments,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            Process.Start(startInfo);
        }
    }
}
