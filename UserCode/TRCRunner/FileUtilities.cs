using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Text.RegularExpressions;

namespace TRCRunner
{
    class FileUtilities
    {
        /// <summary>
        /// Get's a List of all of the files matching 
        /// </summary>
        /// <param name="reply">Standard reply object with data back to the user</param>
        /// <param name="searchFolders">A List of Search Folders to look for the file in</param>
        /// <param name="searchPattern">A RegEx pattern to match Files</param>
        /// <param name="defaultFileName">The name of the default file if set and found forces the selectionof this file</param>
        /// <param name="Option">Search option to enable searching TOP folder only or TOP Folder and sub folders</param>
        /// <returns></returns>
        public static List<string> GetFilesMatching(List<string> searchFolders, string searchPattern, string defaultFileName, SearchOption Option)
        {
            bool IgnoreNotFound = true;
            List<string> files = new List<string>();
            foreach (var folder in searchFolders)
            {
                if (!Directory.Exists(folder)) continue;
                files.AddRange(FindFilesRegex(folder, searchPattern, Option));
            }

            if (!IgnoreNotFound)
            {
                //No File Found
                throw new Exception(string.Format("Unable to find and files matching Pattern {0} in {1}", searchPattern, String.Join(",", searchFolders)));
            }

            //Retuirn String.Empty
            return files;
        }

        /// <summary>
        /// Find files based on Regular Expression
        /// </summary>
        /// <param name="searchFolder">The Folder to Search</param>
        /// <param name="pattern">The Regex pattern to use</param>
        /// <param name="Option">The SearchOption for the Files to find</param>
        /// <returns></returns>
        private static List<string> FindFilesRegex(string searchFolder, string pattern, SearchOption Option)
        {
            return Directory.GetFiles(searchFolder, "*", Option).Where(path => Regex.Match(Path.GetFileName(path), pattern, RegexOptions.IgnoreCase).Success).ToList();
        }
    }
}
