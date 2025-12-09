// CakeBaseFileStandard 1.0
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace TRCRunner
{
    public class PorTP
    {
        private string _TPCONFIG = string.Empty;

        public string TPCONFIG { get { return _TPCONFIG; } set { _TPCONFIG = value; } }

        public PorTP(string TPCONFIG)
        {
            FileExists(ref _TPCONFIG, TPCONFIG);
        }

        private void FileExists(ref string ObjString, string FiletoCheck)
        {
            if (File.Exists(FiletoCheck))
            {
                ObjString = FiletoCheck;
            }
            else
            {
                ConsoleUtilities.LogError(string.Format("Unable to find POR_TP File - {0}", FiletoCheck), new System.Diagnostics.StackTrace(true).GetFrame(0).GetFileName(), new System.Diagnostics.StackTrace(true).GetFrame(0).GetFileLineNumber());
            }
        }
    }
}