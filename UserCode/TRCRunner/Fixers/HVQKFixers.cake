<Cake OriginalMD5="da46a9d65276c18d105b1ebad42e168b" CurrentMD5="00baddb0ce1156ee5513f58e1a2f7781" SaveUser="dsyms" LastSaveTime="7/26/2022 3:31:56 PM">
<Settings>
<ScriptOwner>Unknown</ScriptOwner>
</Settings>
<GlobalConfigs>
  <Config>
    <Key>por_tps</Key>
    <Value>default</Value>
  </Config>
  <Config>
    <Key>TPLFILE</Key>
    <Value>default</Value>
  </Config>
  <Config>
    <Key>STPLFILE</Key>
    <Value>default</Value>
  </Config>
  <Config>
    <Key>ENVFILE</Key>
    <Value>default</Value>
  </Config>
  <Config>
    <Key>PLISTFILE</Key>
    <Value>default</Value>
  </Config>
  <Config>
    <Key>SOCKETFILE</Key>
    <Value>default</Value>
  </Config>
  <Config>
    <Key>TRCNAMINGXML</Key>
    <Value>default</Value>
  </Config>
  <Config>
    <Key>TRCFLOWORDER</Key>
    <Value>default</Value>
  </Config>
  <Config>
    <Key>MinVersion</Key>
    <Value>1.3.4.592</Value>
  </Config>
  <Config>
    <Key>Product</Key>
    <Value>xxx</Value>
  </Config>
  <Config>
    <Key>Socket</Key>
    <Value>trcrunner</Value>
  </Config>
  <ScriptObject>
    <Order>-999</Order>
    <ScriptDisabled>0</ScriptDisabled>
    <Script>//css_dir C:\Program Files ((x86))\Cake;  /* Added automatically (please do not modify) */
//css_dir C:\Program Files\Cake;  /* Added automatically (please do not modify) */
using System;
using System.ComponentModel;
using System.Data;
using System.Runtime.CompilerServices;
using System.Text;
using Cake.Scripting;
using Cake.Scripting.OTPL;
using System.Diagnostics;
using System.Windows.Forms;
using System.IO;
using System.Net;
using System.Threading;

namespace Scripting
{
    //DO NOT CHANGE SCRIPTNAME GlobalConfigScript
    public class GlobalConfigScript : ScriptGlobalsMethodBase
    {

        [STAThread]
        static public void Main(string[] args)
        {
            //When Doing Debug Set to a location containing what you are debugging
            currentFolder = @"";

                //WARNING: Do Not Edit the following line or add additional lines before the closing line (They will be removed), change the Global Variables and Edit the script again to update
                GlobalConfigs GlobalConfigDebug = new GlobalConfigs()  {{@"por_tps", @"default"}, {@"TPLFILE", @"default"}, {@"STPLFILE", @"default"}, {@"ENVFILE", @"default"}, {@"PLISTFILE", @"default"}, {@"SOCKETFILE", @"default"}, {@"TRCNAMINGXML", @"default"}, {@"TRCFLOWORDER", @"default"}, {@"MinVersion", @"1.3.4.573"}, {@"product", @"xxx"}, {@"socket", @"trcrunner"}};

            //Main is called during debug in visual studio as the entry point to the script, it is not required in the final Script
            ScriptReply reply = new GlobalConfigScript
            { }.ExecuteGlobalScript(ref GlobalConfigDebug, true); //Call Script Verify and then Execute via the .Run Extension Method
        }

        //When the Hosting script pulls the description this is what it is pulling. This is required by the Scripting Interface ScriptMethodBase
        public override string Description { get { return "GlobalConfigScript used as a starting point only"; } }

        //Get the Executing Folder from the Environment. This should be the Test Program Path and used in ExecuteScript and ExecuteVerify
        static string currentFolder = Environment.CurrentDirectory;

        private const string Owner = @"shawn.d.pierce@intel.com";
        private const string updateHTTP = @"http://cake.intel.com/installer/beta/Cake.msi";
        private const string updateGUID = "{6B9168C7-000C-466F-9161-231615846F3C}";
        private const string APP_NAME = "CAKE";
        private static readonly string TEMP_MSI_FOLDER = @"C:\Temp\" + APP_NAME + "Upgrade";
        private static readonly string UPGRADE_BATCH_FILE = Path.Combine(TEMP_MSI_FOLDER, "Upgrade.bat");
        private static readonly string BACKOUT_BATCH_FILE = Path.Combine(TEMP_MSI_FOLDER, "Backout.bat");

        public override Cake.Scripting.ScriptReply ExecuteGlobalUpdate(ScriptReply reply, ref GlobalConfigs GlobalConfig)
        {
            //The Try/Catch/Finally blocks wraps your content, while it's not required as CAKE will handle all errors, it's your opportunity 
            //to Catch and handle errors in your script
            /*try
            {
                //This can be an Info Message, it's warning by default for new scripts
                reply.LogMessage("This script does not implement ExecuteGlobalUpdate, however it is enabled in the Global Configs", LogLevel.Warn);

                //Use this script to Set Global Config Variables before the other scripts are called
                //GlobalConfig.Configurations.Add("NewKey", "WithNewValue");
                //GlobalConfig.Configurations["ExistingKey"] = "New Value";

                //Default type in USER UI - Feel free to create your own in this script that is smarter
                Cake.Scripting.Forms.GlobalVariablesEditor gve = new Cake.Scripting.Forms.GlobalVariablesEditor();
                if (gve.ShowForm(GlobalConfig, "Global Variables Editor") == System.Windows.Forms.DialogResult.OK)
                {
                    //User Selected OK
                    GlobalConfigs UpdatedConfigs = new GlobalConfigs();
                    foreach (var item in gve.Configurations)
                    {
                        if (UpdatedConfigs.Configurations.ContainsKey(item.Key))
                        {
                            UpdatedConfigs.Configurations[item.Key] = item.Value;
                        }
                        else
                        {
                            UpdatedConfigs.Add(item.Key, item.Value);
                        }
                    }
                    GlobalConfig = UpdatedConfigs;
                }
                else
                {
                    //User Selected Cancel abort scripting
                    reply.LogMessage("User Selected to Cancel the Globals update", LogLevel.Abort);
                }
            }
            catch (Exception verifyEX)
            {
                //Log any exceptions and Stop returning that log to the calling function Do not remove
                reply.LogException(verifyEX, new StackFrame(1).GetMethod().ReflectedType.Name);
            }*/

            Version assemblyVersion = typeof(ScriptReply).Assembly.GetName().Version;
            //The Try/Catch/Finally blocks wraps your content, while it's not required as CAKE will handle all errors, it's your opportunity 
            //to Catch and handle errors in your script
            try
            {
                reply.LogMessage("Checking CAKE version", LogLevel.Info);
                //Check if we meet the minimum version or force an Update to the Beta Version
                Cake.Scripting.ScriptingUtilities.ValidateMinimumVersion(GlobalConfig.GetValuebyKey("MinVersion"));
            }
            catch (Exception)
            {
                Console.WriteLine("A higher version of Cake is required to run this Script. Updating now...");

                //Force an Update to the Beta Version of CAKE
                reply.LogMessage("Aborting Script Run for a forced Beta Upgrade", LogLevel.Abort);
                Console.WriteLine("Aborting Script Run for a forced Beta Upgrade");
                Update(updateHTTP, "");
            }

            //Return Data to calling Script Engine Do not Remove
            return reply;
        }

        private static void Update(string msiPath, string executingScript)
        {
            string currentInstallDir = Path.GetDirectoryName(Application.ExecutablePath);
            string installPath = string.Empty;
            if (currentInstallDir.Length &gt; 0)
            {
                installPath = @" TARGETDIR=""" + currentInstallDir + @""" ";
            }

            //Log("Updating package with [" + msiPath + "] released on " + lastModifiedDateTime.ToString() + ".");
            string UpgradeDir = TEMP_MSI_FOLDER;
            if (!Directory.Exists(UpgradeDir))
            {
                Directory.CreateDirectory(UpgradeDir);
            }

            //Set the download path
            string newMsiPath = Path.Combine(UpgradeDir, Path.GetFileNameWithoutExtension(msiPath) + "_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".msi");

            //Check if this is a WEB Location or File Location
            if (msiPath.ToLower().Contains("http"))
            {
                try
                {
                    using (WebClient client = new WebClient())
                    {
                        client.DownloadFile(msiPath, newMsiPath);
                    }
                }
                catch (Exception)
                {
                    //Failed to get Data from Web
                    Cake.Scripting.ScriptingUtilities.Mail("smtp.intel.com", "Cake@intel.com", Owner, string.Format("Cake Web MSI Pull Failed: User: {0}, Assembly: [{1}], MSI: {2}", System.Security.Principal.WindowsIdentity.GetCurrent().Name, "Unknown", msiPath));

                    ShowMessageBox(string.Format("Failed to download MSI Package from {0}. You may need to update Manually, Contact {1} for help.", msiPath, Owner), "UPDATE FAILED", MessageBoxButtons.OK, MessageBoxIcon.Stop);

                    //Kill this Process as we do not continue on outdated version
                    Thread.Sleep(500);
                    Process.GetCurrentProcess().Kill();
                }

            }
            else
            {
                if (File.Exists(msiPath))
                {

                    File.Copy(msiPath, newMsiPath, true);
                    msiPath = newMsiPath;
                }
            }

            string batchContent = "rem @sleep 3" + Environment.NewLine;
            batchContent += "@msiexec /uninstall " + updateGUID + " REBOOT=ReallySuppress /qr /quiet /passive" + Environment.NewLine;
            batchContent += @"@START /WAIT msiexec /i """ + msiPath + @""" " + installPath
                + "REBOOT=ReallySuppress /qr /quiet /passive" + Environment.NewLine;
            if ((executingScript != string.Empty) || (executingScript.Length &gt; 0))
            {
                batchContent += "@\"" + currentInstallDir + "\\cake.host.exe\" " + executingScript + Environment.NewLine;
            }
            string batchFile = UPGRADE_BATCH_FILE;
            if (File.Exists(batchFile))
            {
                try
                {
                    FileCopy(batchFile, BACKOUT_BATCH_FILE, true);
                }
                catch { }
            }
            File.WriteAllText(batchFile, batchContent);
            RunApp(batchFile, "", false);
            Thread.Sleep(500);
            Process.GetCurrentProcess().Kill();
        }

        private static bool RunApp(string app, string arguments, bool waitForProcessToComplete)
        {
            if (app.Length == 0)
            {
                return false;
            }

            using (Process process = new Process())
            {
                ProcessStartInfo startInfo = new ProcessStartInfo();
                startInfo.CreateNoWindow = true;
                startInfo.FileName = app;
                startInfo.Arguments = arguments;
                startInfo.UseShellExecute = false;
                process.StartInfo = startInfo;

                process.Start();

                if (waitForProcessToComplete)
                {
                    process.WaitForExit();
                }
            }

            return true;
        }

        private static DialogResult ShowMessageBox(string message, string caption, MessageBoxButtons buttons, MessageBoxIcon icon)
        {
            return MessageBox.Show(message, caption, buttons, icon);
        }

        public static bool FileCopy(string sourceFile, string targetFile, bool overwrite)
        {
            try
            {
                if (overwrite &amp;&amp; File.Exists(targetFile))
                {
                    FileInfo fi = new FileInfo(targetFile);
                    if (fi.IsReadOnly)
                    {
                        fi.IsReadOnly = false;
                    }
                    File.Delete(targetFile);
                }
                File.Copy(sourceFile, targetFile, overwrite);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}

</Script>
  </ScriptObject>
</GlobalConfigs>
<ScriptObject>
  <Order>0</Order>
  <ScriptDisabled>0</ScriptDisabled>
  <Script>//css_dir C:\Program Files ((x86))\Cake;  /* Added automatically (please do not modify) */
//css_dir C:\Program Files\Cake;  /* Added automatically (please do not modify) */
using System;
using System.ComponentModel;
using System.Data;
using System.Runtime.CompilerServices;
using System.Text;
using Cake.Scripting;
using Cake.Scripting.OTPL;
using System.Diagnostics;
using System.IO;
using System.Collections.Concurrent;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Xml;
using System.Linq;

namespace Scripting
{
    //Update the ClassName to your specific Script Name
    public class HVQKFixer : ScriptMethodBase
    {

        [STAThread]
        static public void Main(string[] args)
        {
            //When Doing Debug Set to a location containing what you are debugging
            currentFolder = @"C:\Users\dsyms\source\Cake\HVQKTest\GNRC.1\UserCode\TRCRunner";

            //Main is called during debug in visual studio as the entry point to the script, it is not required in the final Script
            ScriptReply reply = new HVQKFixer //Update this to Match Script Name above for debug in VS
            {
                //Define any GlobalConfigurations using collection initializer here when running the script from Visual Studio
                //These Globals can be accessed in Veriy or execute by calling GlobalConfig.GetValuebyKey("KEY","DefaultValue");
                //WARNING: Do Not Edit the following line or add additional lines before the closing line (They will be removed), change the Global Variables and Edit the script again to update
                GlobalConfig = new GlobalConfigs() {{@"por_tps", @"default"}, {@"TPLFILE", @"default"}, {@"STPLFILE", @"default"}, {@"ENVFILE", @"default"}, {@"PLISTFILE", @"default"}, {@"SOCKETFILE", @"default"}, {@"TRCNAMINGXML", @"default"}, {@"TRCFLOWORDER", @"default"}, {@"MinVersion", @"1.3.4.592"}, {@"Product", @"xxx"}, {@"Socket", @"trcrunner"}}
            }.Run(true); //Call Script Verify and then Execute via the .Run Extension Method
        }

        //When the Hosting script pulls the description this is what it is pulling. This is required by the Scripting Interface ScriptMethodBase
        public override string Description { get { return "HVQKFixer used as a starting point only"; } }

        //Get the Executing Folder from the Environment. This should be the Test Program Path and used in ExecuteScript and ExecuteVerify
        static string currentFolder = Environment.CurrentDirectory;

        /// &lt;summary&gt;
        /// Verify is called first, for all scripts in the CAKE file. You should add all checks that you want this script to perform here
        /// take special care to catch errors and continue the checks so you return all of the errors here in verify.
        /// Logging of any Errors, Aborts, or Exceptions will cause the script host not to call the ExecuteScript Method
        /// This is required by the Scripting Interface ScriptMethodBase
        /// &lt;/summary&gt;
        /// &lt;param name="reply"&gt;ScriptHost will pass in a reply object containing information/logs about the script user,version, etc etc&lt;/param&gt;
        /// &lt;returns&gt;Standard Cake Script Reply, containing logs and other data to the script engine. This will be returned to the CAKE Host and added to the other Script Replies&lt;/returns&gt;
        public override ScriptReply ExecuteVerify(ScriptReply reply)
        {
            //The Try/Catch/Finally blocks wraps your content, while it's not required as CAKE will handle all errors, it's your opportunity 
            //to Catch and handle errors in your script
            try
            {
                //This can be an Info Message, it's warning by default for new scripts
                reply.LogMessage("This script does not implement Verify", LogLevel.Warn);
            }
            catch (Exception verifyEX)
            {
                //Log any exceptions and Stop returning that log to the calling function Do not remove
                reply.LogException(verifyEX, new StackFrame(1).GetMethod().ReflectedType.Name);
            }
            //Return Data to calling Script Engine Do not Remove
            return reply;
        }



        /// &lt;summary&gt;
        /// Execute is called for scripts after Verify has passed, here you should do actual modifications. 
        /// Only a log level of Abort will cause the remaining scripts not to be run.
        /// This is required by the Scripting Interface ScriptMethodBase.
        /// &lt;/summary&gt;
        /// &lt;param name="reply"&gt;ScriptHost will pass in a reply object containing information/logs about the script user,version, etc etc&lt;/param&gt;
        /// &lt;returns&gt;Standard Cake Script Reply, containing logs and other data to the script engine. This will be returned to the executing user.&lt;/returns&gt;
        public override ScriptReply ExecuteScript(ScriptReply reply)
        {
            //The Try/Catch/Finally blocks wraps your content, while it's not required as CAKE will handle all errors, it's your opportunity 
            //to Catch and handle errors in your script
            try
            {

                // Load the TP based on current folder
                // Since there is no LoadTPTRC have to go by file path :/ 
                reply.WriteConsoleError = true;
                string TPBASEDIRECTORY = Directory.GetParent(Directory.GetParent(Directory.GetParent(currentFolder).ToString()).ToString()).ToString();
                string TPL = Path.Combine(TPBASEDIRECTORY, @"BaseTestPlan.tpl");
                string STPL = Path.Combine(TPBASEDIRECTORY, @"POR_TP\SDS\SDS.stpl");
                string ENVFILE = Path.Combine(TPBASEDIRECTORY, @"POR_TP\SDS\EnvironmentFile_!ENG!.env");
                string PLISTFILE = Path.Combine(TPBASEDIRECTORY, @"POR_TP\SDS\PLIST_ALL.plist.xml");
                string SOCKETFILE = Path.Combine(TPBASEDIRECTORY, @"Shared\Common\SDX_BMG_G21_X1.soc");
                GlobalSuite.LoadTP(ref reply, TPL, STPL, ENVFILE, PLISTFILE, SOCKETFILE);

                Pantry.ParseMTPLS();

                foreach (string strpl in Pantry.getSTPL().tplList)
                {

                    // Get the TPL and a list of all the HVQKTests within that ITPL
                    // Any tpl's that don't have a HVQKTest do not matter and are passed.
                    TPL itpl = Pantry.getTPL(strpl);


                    // Get the TPL and a list of all the HVQKTests within that ITPL
                    // Any tpl's that don't have a HVQKTest do not matter and are passed.
                    List&lt;Test&gt; HVQKTests = itpl.m_tests.FindAll(test =&gt; test.template.Equals("iCHVQKTest"));
                    if (HVQKTests.Count() == 0)
                    {
                        reply.LogMessage(String.Format("{0} does not contain iCHVQKTest test template.", strpl), LogLevel.Info);
                        continue;
                    }


                    // Try to load the MConfig
                    string MConfigFile = string.Empty;
                    try { MConfigFile = Directory.GetFiles(Directory.GetParent(strpl).ToString(), "*.mconfig")[0]; }
                    catch
                    {
                        reply.LogMessage(String.Format("{0} does not contain an MConfig.", Directory.GetParent(strpl).ToString()), LogLevel.Info);
                        continue;
                    }

                    // Try to load the MConfig into XML document and idenfity the PList Directory.
                    XmlDocument doc = new XmlDocument();
                    doc.Load(MConfigFile);
                    XmlNode PORRootNode = doc.SelectSingleNode("//PORRoot");
                    string PListDirectory = String.Empty;
                    if (PORRootNode == null)
                    {
                        reply.LogMessage(String.Format("{0} does not contain PORRoot.", MConfigFile), LogLevel.Error);
                        continue;
                    }
                    try { PListDirectory = Path.Combine(currentFolder, PORRootNode.Attributes["Path"].Value, PORRootNode.Attributes["Rev"].Value, PORRootNode.Attributes["Patch"].Value); }
                    catch
                    {
                        reply.LogMessage(String.Format("{0} does not contain PORRoot.", MConfigFile), LogLevel.Error);
                        continue;
                    }

                    // Once directory is located identifies all PLists 
                    List&lt;XmlNode&gt; nodes = doc.GetElementsByTagName("PlistFile").ConvertToList&lt;XmlNode&gt;();
                    if (nodes.Count == 0)
                    {
                        reply.LogMessage(String.Format("{0} does not contain PLists.", MConfigFile), LogLevel.Error);
                        continue;
                    }

                    // Attempts to load PLists and creates an array of PLists
                    PLIST[] plists = new PLIST[nodes.Count];
                    for (int i = 0; i &lt; nodes.Count; i++)
                    {
                        try { plists[i] = new PLIST(ref reply, Path.Combine(PListDirectory, @"plb", nodes[i].InnerText.Trim())); }
                        catch
                        {
                            reply.LogMessage(String.Format("{0} was not found in expected location.", Path.Combine(PListDirectory, @"plb", nodes[i].InnerText)), LogLevel.Warn);
                            plists[i] = null;
                        }

                    }

                    // Time to handle each test instance
                    foreach (Test test in HVQKTests)
                    {
                        // Ignore bypassed tests.
                        if (test.GetCleanParameterValue("bypass_global", string.Empty) == "1") continue;
                        if (test.GetCleanParameterValue("BypassPort", string.Empty) == "1") continue;


                        // Pull patlist and ensure that it is not empty
                        string patlist = test.GetCleanParameterValue("patlist", string.Empty);
                        if (String.IsNullOrEmpty(patlist))
                        {
                            reply.LogMessage(String.Format("{0} patlist parameter is missing or empty.", test.name), LogLevel.Error);
                            continue;
                        }

                        string postinstance = String.Format("CPD_DEBUG!ExecPrimeCsCallback Call(CleanMask({0}|10x5TILEP123Masked)", patlist);
                        // Update postinstance if it does not exist or throw error if it does not match correctly
                        if (!test.ContainsParameter("postinstance"))
                        {
                            Console.WriteLine(String.Format("Adding postinstance parameter to {0}", test.name));
                            if (!test.AddorUpdateTestParameter(ref reply, "postinstance", postinstance))
                                reply.LogMessage(String.Format("Error in adding postinstance in {0}.", test.name), LogLevel.Error);
                            else
                                itpl.Save(ref reply);
                        }




                        // Locate where the patlist node is within the PLists in the MConfig
                        List&lt;PListNode&gt; patternNodes = new List&lt;PListNode&gt;();
                        foreach (PLIST plist in plists)
                        {
                            PListNode patternNode = plist.findNode(patlist);
                            if (String.IsNullOrEmpty(patternNode.name)) continue;
                            patternNodes.Add(patternNode);
                            break;
                        }
                        if (patternNodes.Count == 0)
                        {
                            reply.LogMessage(String.Format("{0} patlist does not appear in any of the PLIST files listed in module.config.", test.name), LogLevel.Error);
                            continue;
                        }


                        // Extract preburstPList
                        string preburstPList = string.Empty;
                        {
                            bool error = false; // used to identify differing preburst plists in child plists
                            bool found = false; // used to identify when to stop adding child nodes
                            while (patternNodes.Count &gt; 0) // Some prebursts are nestled
                            {
                                PListNode patternNode = patternNodes[0]; // Work on parent node
                                patternNodes.RemoveAt(0); // Remove it so it is not double parsed
                                // try to ID a preburstplist if it exists
                                string tempPreburstPList = patternNode.metrics.FirstOrDefault(metric =&gt; metric.StartsWith("PreBurstPList "));
                                if (!String.IsNullOrEmpty(tempPreburstPList)) // runs if preburstplist exists
                                {
                                    if (String.IsNullOrEmpty(preburstPList)) // Runs if this is the first preburstplist found
                                    {
                                        preburstPList = tempPreburstPList.Substring(14); // Update returned plistparameter
                                        found = true; // Sets found to true so children node are no longer added
                                    }
                                    tempPreburstPList = tempPreburstPList.Substring(14); // Sets the tempplist
                                    // The tempPreburstPlist and the preburstPlist should match. 
                                    // If this is the first time the preburstPlist is found it will match
                                    // every time. If there are multiple child nodes being parsed there is 
                                    // a chance for error when nested PList have different preburst PList listed
                                    // in that case this block will run and error will be set to true.
                                    if (tempPreburstPList != preburstPList)
                                    {
                                        error = true;
                                        break;
                                    }
                                }
                                // If the preburst Plist hasn't been found add the nested PList
                                if (!found) patternNodes.AddRange(patternNode.children);
                            }
                            if (error)
                            {
                                reply.LogMessage(String.Format("{0} Patlist PList did not have Preburst PList and nested PList had different plists. File: {1} Line: {2}", 
                                    test.GetCleanParameterValue("patlist", ""), test.LocationInfo_File, test.LocationInfo_LineNumber), LogLevel.Error, test.LocationInfo_File, test.LocationInfo_LineNumber);
                                continue;
                            }
                        }

                        // Checks to esnure that preburstPList was set.
                        if (String.IsNullOrEmpty(preburstPList))
                        {
                            reply.LogMessage(String.Format("{0} unable to identify preburst for patlist PList.", test.name), LogLevel.Error);
                            continue;
                        }

                        // Determine what the pre and post instance variables should be.
                        string testType = test.name.Split('_')[1];
                        string preinstance = !(testType == "CORE" || testType == "LLC" || itpl.ModuleName.Contains("CABIST")) ?
                            String.Format(
                                "CPD_DEBUG!ExecPrimeCsCallback Call(ApplySetPoint({0}|RST:IA:8,RST:CFC_CDIE:8,RST:DDR:12))",
                                preburstPList) :
                                String.Format(
                                "CPD_DEBUG!ExecPrimeCsCallback Call(ApplySetPoint({0}|RST:IA:8,RST:CFC_CDIE:8,RST:DDR:12)+ApplyMask({1}|10x5TILEP123Masked|{2}Tracking|NODISABLE))",
                                preburstPList, patlist, testType == "CORE" ? "CORE" : "LLC");
                        

                        // Update preinstance if it does not exist or throw error if it does not match correctly
                        if (!test.ContainsParameter("preinstance"))
                        {
                            Console.WriteLine(String.Format("Adding preinstance parameter to {0}", test.name));
                            if (!test.AddorUpdateTestParameter(ref reply, "preinstance", preinstance))
                                reply.LogMessage(String.Format("Error in adding preinstance in {0}.", test.name), LogLevel.Error);
                            else
                                itpl.Save(ref reply);
                        }


                    }

                }
            }
            catch (Exception verifyEX)
            {
                //Log any exceptions and Stop returning that log to the calling function Do not remove
                reply.LogException(verifyEX, new StackFrame(1).GetMethod().ReflectedType.Name);
            }
            //Return Data to calling Script Engine Do not Remove
            return reply;
        }
    }
}

</Script>
</ScriptObject>
</Cake>
