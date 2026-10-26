// CakeBaseFileStandard 1.1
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
            List<string> CakeConsoleExe = Utilities.GetFilesMatching(SearchFolders, @"Cake.Console.exe", "", SearchOption.TopDirectoryOnly);

#if DEBUG
            Utilities.LogError("Warning - building DLLs with Debug mode", new StackTrace(true).GetFrame(0).GetFileName(), new StackTrace(true).GetFrame(0).GetFileLineNumber());
#endif

            if (CakeConsoleExe.Count <= 0)
            {
                //Log an Error message in Build for the user to fix
                Utilities.LogError("Unable to find Cake.Console.exe", new StackTrace(true).GetFrame(0).GetFileName(), new StackTrace(true).GetFrame(0).GetFileLineNumber());
                System.Environment.ExitCode = 1;
                return;
            }
            string CakeConsole = CakeConsoleExe[0];
            Console.WriteLine("Cake Console: " + CakeConsole);
            Environment.CurrentDirectory = currentFolder;

            foreach (string filesToDelete in new List<string>() { "CakeDuplicateExclude.log", "LastCakeSummary.log" })
            {
                string cakeFile = Path.Combine(currentFolder, "LOGS", filesToDelete);
                if (File.Exists(cakeFile))
                {
                    File.Delete(cakeFile);
                }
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
                    Console.WriteLine($"Skipping excluded POR_TP folder: {subFolder}");
                    continue;
                }

                foreach (var tpConfig in Utilities.GetFilesMatching(new List<string> { subFolder }, @"[.]tpconfig$", "", SearchOption.TopDirectoryOnly))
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
                    Arguments = $" -b -script \"{CakeScript}\" -g TPCONFIG {PORTP.TPCONFIG} -g EXPORT '0'",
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

            string logFile = Path.Combine(currentFolder, "LOGS", "LastCakeSummary.log");
            if (!File.Exists(logFile))
            {
                Utilities.LogError("LastCakeSummary.log file not found. Please check the Cake build output for errors.", "LastCakeSummary.log", 1);
                return;
            }

            //Exit for Visual Studio
            System.Environment.ExitCode = 0;
        }
    }
}
