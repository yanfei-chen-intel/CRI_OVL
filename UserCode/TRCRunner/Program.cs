// CakeBaseFileStandard 1.0
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace TRCRunner
{
    class Program
    {
        static void Main(string[] args)
        {
            #if DEBUG
            //If building nuget/C# packages, make sure Release mode is used instead of debug
            ConsoleUtilities.LogError("Warning - building DLLs with Debug mode, change to Release mode instead: https://wiki.ith.intel.com/x/XYTZuw", new System.Diagnostics.StackTrace(true).GetFrame(0).GetFileName(), new System.Diagnostics.StackTrace(true).GetFrame(0).GetFileLineNumber());
            #endif
            List<string> SearchFolders = new List<string>() { @"C:\PROGRA~1\cake\", @"C:\PROGRA~2\cake\"};
            List<string> CakeConsoleExe = FileUtilities.GetFilesMatching(SearchFolders, @"Cake.Console.exe", "", SearchOption.TopDirectoryOnly);

            if (CakeConsoleExe.Count <= 0)
            {
                //Log an Error message in Build for the user to fix
                ConsoleUtilities.LogError("Unable to find Cake.Console.exe", new System.Diagnostics.StackTrace(true).GetFrame(0).GetFileName(), new System.Diagnostics.StackTrace(true).GetFrame(0).GetFileLineNumber());
                System.Environment.ExitCode = 1;
                return;
            }

            Environment.CurrentDirectory = Path.Combine(Environment.CurrentDirectory, @"..\..\..\..");
            string currentFolder = Environment.CurrentDirectory;

            //Configure Existing TP's
            List<PorTP> myTPs = new List<PorTP>();
            foreach (var subFolder in Directory.GetDirectories(Path.Combine(currentFolder, "POR_TP")))
            {
                if (subFolder.Trim().EndsWith("SDS"))
                {
                    foreach (var tpConfig in FileUtilities.GetFilesMatching(new List<string> { subFolder }, @"[.]tpconfig", "", SearchOption.TopDirectoryOnly))
                    {
                        Console.WriteLine(tpConfig);
                        myTPs.Add(new PorTP(tpConfig));
                    }
                }
                
            }

            string CakeScript = Path.Combine(currentFolder, @"UserCode\TRCRunner\torch.cake");
            
            var deleteoldbdefs = true;

            if (deleteoldbdefs)
            {
                DirectoryInfo bdefdirectory = new DirectoryInfo(Path.Combine(currentFolder, @"Shared\Common"));
                FileInfo[] files = bdefdirectory.GetFiles("*.bdefsold*");
                foreach (FileInfo file in files)
                {
                    try
                    {
                        file.Attributes = FileAttributes.Normal;
                        File.Delete(file.FullName);
                        string line = "Delete " + file;
                        Console.WriteLine(line);
                    }
                    catch
                    {
                        string line = "Unable to delete " + file;
                        Console.WriteLine(line);
                    }
                }
            }

            //Loop through each POR TP
            foreach (PorTP PORTP in myTPs)
            {
                //Run Each TP
                ProcessStartInfo startInfo = new ProcessStartInfo
                {
                    //startInfo.FileName = @"cake: -b -s -script C:\temp\Joe.cake";
                    FileName = CakeConsoleExe[0],
                    //startInfo.WorkingDirectory = Path.GetDirectoryName(fullpath);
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