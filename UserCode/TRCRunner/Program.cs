// CakeBaseFileStandard 1.0
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;

namespace TRCRunner
{
    class Program
    {
        static void Main(string[] args)
        {
            string currentFolder = Regex.Split(Environment.CurrentDirectory, @"UserCode", RegexOptions.IgnoreCase)[0];
            string localCake = Path.Combine(currentFolder, "UserCode", "Cake", "Cake");
            List<string> SearchFolders = new List<string>() { localCake, @"C:\PROGRA~1\cake\", @"C:\PROGRA~2\cake\" };
            List<string> CakeConsoleExe = FileUtilities.GetFilesMatching(SearchFolders, @"Cake.Console.exe", "", SearchOption.TopDirectoryOnly);

#if DEBUG
            ConsoleUtilities.LogError("Warning - building DLLs with Debug mode", new System.Diagnostics.StackTrace(true).GetFrame(0).GetFileName(), new System.Diagnostics.StackTrace(true).GetFrame(0).GetFileLineNumber());
#endif

            if (CakeConsoleExe.Count <= 0)
            {
                //Log an Error message in Build for the user to fix
                ConsoleUtilities.LogError("Unable to find Cake.Console.exe", new System.Diagnostics.StackTrace(true).GetFrame(0).GetFileName(), new System.Diagnostics.StackTrace(true).GetFrame(0).GetFileLineNumber());
                System.Environment.ExitCode = 1;
                return;
            }
            string CakeConsole = CakeConsoleExe[0];
            Console.WriteLine("Cake Console: " + CakeConsole);
            Environment.CurrentDirectory = currentFolder;

            string cakeDuplicateExclude = Path.Combine(currentFolder, "LOGS", "CakeDuplicateExclude.log");
            if (File.Exists(cakeDuplicateExclude))
            {
                File.Delete(cakeDuplicateExclude);
            }

            //Add POR_TP folders to this List to ignore
            List<string> excludeFolders = new List<string>() { "AIRSORT_COLD", "SDJ" };

            //Search for Existing TP's
            List<PorTP> myTPs = new List<PorTP>();
            foreach (var subFolder in Directory.GetDirectories(Path.Combine(currentFolder, "POR_TP")))
            {
                //Check if the folder is in the exclude list
                if (excludeFolders.Contains(Path.GetFileName(subFolder)))
                {
                    Console.WriteLine("Skipping excluded POR_TP folder: " + subFolder);
                    continue;
                }

                foreach (var tpConfig in FileUtilities.GetFilesMatching(new List<string> { subFolder }, @"[.]tpconfig$", "", SearchOption.TopDirectoryOnly))
                {
                    Console.WriteLine(tpConfig);
                    myTPs.Add(new PorTP(tpConfig));
                }
            }

            string CakeScript = Path.Combine(currentFolder, @"UserCode\TRCRunner\TORCH.Cake");

            //Loop through each POR TP
            foreach (PorTP PORTP in myTPs)
            {
                //Run Each TP
                ProcessStartInfo startInfo = new ProcessStartInfo
                {
                    FileName = CakeConsole,
                    Arguments = string.Format(" -b -script \"{0}\" -g TPCONFIG {1} -g EXPORT '0'", CakeScript, PORTP.TPCONFIG),
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true
                };
                Process x = Process.Start(startInfo);
                while (!x.StandardOutput.EndOfStream)
                {
                    string line = x.StandardOutput.ReadLine();
                    Console.WriteLine(line);
                }
                x.WaitForExit();
            }

            //Exit for Visual Studio
            System.Environment.ExitCode = 0;
        }
    }
}
