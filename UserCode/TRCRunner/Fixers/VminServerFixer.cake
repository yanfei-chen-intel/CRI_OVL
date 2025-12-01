<Cake OriginalMD5="76c41357651ce8cf2d4d10789af50aa4" CurrentMD5="fb57dc6d7ed67846c42880ecef15ae15" SaveUser="dsyms" LastSaveTime="7/29/2022 3:10:25 PM">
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
    public class VminServerFixer : ScriptMethodBase
    {

        [STAThread]
        static public void Main(string[] args)
        {
            //When Doing Debug Set to a location containing what you are debugging
            currentFolder = @"C:\Users\dsyms\source\Cake\VMinServerTRC\GNRC\UserCode\TRCRunner\Fixers";

            //Main is called during debug in visual studio as the entry point to the script, it is not required in the final Script
            ScriptReply reply = new VminServerFixer //Update this to Match Script Name above for debug in VS
            {
                //Define any GlobalConfigurations using collection initializer here when running the script from Visual Studio
                //These Globals can be accessed in Veriy or execute by calling GlobalConfig.GetValuebyKey("KEY","DefaultValue");
                //WARNING: Do Not Edit the following line or add additional lines before the closing line (They will be removed), change the Global Variables and Edit the script again to update
                GlobalConfig = new GlobalConfigs() {{@"por_tps", @"default"}, {@"TPLFILE", @"default"}, {@"STPLFILE", @"default"}, {@"ENVFILE", @"default"}, {@"PLISTFILE", @"default"}, {@"SOCKETFILE", @"default"}, {@"TRCNAMINGXML", @"default"}, {@"TRCFLOWORDER", @"default"}, {@"MinVersion", @"1.3.4.592"}, {@"Product", @"xxx"}, {@"Socket", @"trcrunner"}}
            }.Run(true); //Call Script Verify and then Execute via the .Run Extension Method
        }

        //When the Hosting script pulls the description this is what it is pulling. This is required by the Scripting Interface ScriptMethodBase
        public override string Description { get { return "VminServerFixer used as a starting point only"; } }

        //Get the Executing Folder from the Environment. This should be the Test Program Path and used in ExecuteScript and ExecuteVerify
        static string currentFolder = Environment.CurrentDirectory;


        // Setup Macros
        private readonly string SEARCH = "SEARCH";
        private readonly string FUNCTIONAL = "FUNCTIONAL";
        private readonly string PREHVQK = "PREHVQK";
        private readonly string POSTHVQK = "POSTHVQK";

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


        private int UpdatePatternTriggerMapAndTestCondition(ref ScriptReply reply, Test currentTest, string testType, string subflowType)
        {
            if (!(testType == SEARCH))
            {
                int parametersDeleted = 0;
                if (currentTest.ContainsParameter("PatternTriggerMap"))
                {
                    currentTest.DeleteTestParamter(ref reply, "PatternTriggerMap");
                    parametersDeleted++;
                }
                if (currentTest.ContainsParameter("TestCondition"))
                {
                    currentTest.DeleteTestParamter(ref reply, "TestCondition");
                    parametersDeleted++;
                }
                return parametersDeleted;
            }

            else
            {
                string voltageTarget = currentTest.GetCleanParameterValue("VoltageTargets", "");
                if (voltageTarget == string.Empty) return 0;

                string patternTriggerMap = string.Empty;
                string testCondition = string.Empty;

                switch (voltageTarget)
                {
                    case "VminVars.VCORE":
                        patternTriggerMap = "VBUMP_VMIN_CORE_TriggerMap";
                        testCondition = "trg_vbump_core_search_nom";
                        break;
                    case "VminVars.VCFC_ONLY_COMP":
                    case "VminVars.VCFC_HDC_COMP":
                        patternTriggerMap = "VBUMP_VMIN_CFC_HDC_TriggerMap";
                        testCondition = "trg_vbump_cfc_hdc_search_nom";
                        break;

                    case "VminVars.VDDRD":
                        patternTriggerMap = "VBUMP_VMIN_DDRD_TriggerMap";
                        testCondition = "trg_vbump_ddrd_search_nom";
                        break;

                    case "VminVars.VINF":
                        patternTriggerMap = "VBUMP_VMIN_INF_TriggerMap";
                        testCondition = "trg_vbump_inf_search_nom";
                        break;

                }

                int parametersAdded = 0;

                if (!currentTest.ContainsParameter("PatternTriggerMap") &amp;&amp; patternTriggerMap != string.Empty)
                {
                    if (!currentTest.AddorUpdateTestParameter(ref reply, "PatternTriggerMap", patternTriggerMap))
                    {
                        reply.LogAndConsoleMessage(String.Format("Error in adding PatternTriggerMap in {0}.", currentTest.name), LogLevel.Error, ConsoleColor.White);
                    }
                    else
                    {
                        reply.LogAndConsoleMessage(String.Format("Added PatternTriggerMap to {0}", currentTest.name), LogLevel.Info, ConsoleColor.White);
                        parametersAdded++;
                    }
                }

                if (!currentTest.ContainsParameter("TestCondition") &amp;&amp; testCondition != string.Empty)
                {
                    if (!currentTest.AddorUpdateTestParameter(ref reply, "TestCondition", testCondition))
                    {
                        reply.LogMessage(String.Format("Error in adding TestCondition in {0}.", currentTest.name), LogLevel.Error);
                    }
                    else
                    {
                        reply.LogMessage(String.Format("Added TestCondition to {0}", currentTest.name), LogLevel.Info);
                        parametersAdded++;
                    }
                }
                return parametersAdded;
            } 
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
                // itpl.Save(ref reply);

                // Load the TP based on current folder
                // Since there is no LoadTPTRC have to go by file path :/ 
                reply.WriteConsoleError = true;
                string TPBASEDIRECTORY = Directory.GetParent(Directory.GetParent(Directory.GetParent(currentFolder).ToString()).ToString()).ToString();
                string TPL = Path.Combine(TPBASEDIRECTORY, @"BaseTestPlan.tpl");
                string STPL = Path.Combine(TPBASEDIRECTORY, @"POR_TP\SDS\SDS.stpl");
                string ENVFILE = Path.Combine(TPBASEDIRECTORY, @"POR_TP\SDS\EnvironmentFile_!ENG!.env");
                string PLISTFILE = Path.Combine(TPBASEDIRECTORY, @"POR_TP\SDS\PLIST_ALL.plist.xml");
                string SOCKETFILE = Path.Combine(TPBASEDIRECTORY, @"Shared\Common\SDX_BMG_G21_X1.soc");
                GlobalSuite.LoadTP(TPL, STPL, ENVFILE, PLISTFILE, SOCKETFILE);

                Pantry.ParseMTPLS();
                int parameterChanged = 0;
                foreach (string strpl in Pantry.getSTPL().tplList)
                {

                    // Get the TPL and a list of all the HVQKTests within that ITPL
                    // Any tpl's that don't have a HVQKTest do not matter and are passed.
                    TPL tpl = Pantry.getTPL(strpl);


                    // Get the TPL and a list of all the HVQKTests within that ITPL
                    // Any tpl's that don't have a HVQKTest do not matter and are passed.
                    HashSet&lt;Test&gt; vminTests = null;
                    // Have seperate values for mbist and regular vminsearch tests in case it makes a difference later
                    // define it in a confined scope so until that functionality is needed the memory can be cleared
                    {
                        HashSet&lt;Test&gt; vminSearchServerTests = new HashSet&lt;Test&gt;(tpl.m_tests.FindAll(test =&gt; test.template.Equals("VminSearchServer")));
                        HashSet&lt;Test&gt; mbistVminSearchTests = new HashSet&lt;Test&gt;(tpl.m_tests.FindAll(test =&gt; test.template.Equals("MbistVminSearch")));

                        // Update out-of-scope vminTests
                        vminTests = new HashSet&lt;Test&gt;(vminSearchServerTests);
                        vminTests.UnionWith(mbistVminSearchTests);
                    }
                    if (vminTests.Count == 0) continue; // Ignore tpl's without a vminsearch test

                    
                    // Time to handle each test instance
                    foreach (Test currentTest in vminTests)
                    {
                        string testType = string.Empty;
                        string featureSwitchSettingsString = currentTest.GetCleanParameterValue("FeatureSwitchSettings", string.Empty);
                        if (!String.IsNullOrEmpty(featureSwitchSettingsString))
                            testType = featureSwitchSettingsString.Contains("func_mode_on") ? FUNCTIONAL : SEARCH;

                        else
                            reply.LogMessage(String.Format("{0} does not have FeatureSwitchSettings defined.", currentTest.name),
                                LogLevel.Error, currentTest.LocationInfo_File, currentTest.LocationInfo_LineNumber);

                        string subflowType = string.Empty;

                        { //determine subflow, test name length already validated.
                            List&lt;string&gt; validSubFlows = new List&lt;string&gt;() {PREHVQK, POSTHVQK,};
                            string[] splitTestName = currentTest.name.Split('_');
                            if (splitTestName.Length &gt; 5)
                                subflowType = validSubFlows.FirstOrDefault(subflow =&gt; splitTestName[4].Contains(subflow)) ?? "";

                        }


                        parameterChanged += UpdatePatternTriggerMapAndTestCondition(ref reply, currentTest, testType, subflowType);
                    }

                    tpl.Save(ref reply);
                }

                Console.WriteLine(String.Format("Changed {0} parameters.", parameterChanged));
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
