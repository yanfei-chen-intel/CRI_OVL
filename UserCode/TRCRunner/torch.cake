<Cake OriginalMD5="19a459cad9caf753f4214e8c795d68ce" CurrentMD5="19a459cad9caf753f4214e8c795d68ce" SaveUser="qinsilin" LastSaveTime="9/17/2026 5:34:55 AM">
<Settings>
<ScriptOwner>Unknown</ScriptOwner>
</Settings>
<GlobalConfigs>
  <Config>
    <Key>MinVersion</Key>
    <Value>1.3.4.966</Value>
  </Config>
  <Config>
    <Key>TPCONFIG</Key>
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
    <Key>SOCKETSWITCH</Key>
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
    <Key>EXPORT</Key>
    <Value>0</Value>
  </Config>
  <Config>
    <Key>Product</Key>
    <Value>defa</Value>
  </Config>
  <Config>
    <Key>Socket</Key>
    <Value>trcrunner</Value>
  </Config>
  <Config>
    <Key>por_tps</Key>
    <Value>default</Value>
  </Config>
  <ScriptObject>
    <Order>-999</Order>
    <ScriptDisabled>0</ScriptDisabled>
    <ScriptLanguage>csharp</ScriptLanguage>
    <Script>//css_dir C:\Program Files ((x86))\Cake;  /* Added automatically (please do not modify) */
//css_dir C:\Program Files\Cake;  /* Added automatically (please do not modify) */

/*
 * Change log
 * v1.0 - Initial Version
 * v1.1 - ww11'25 - Updating TRCFlowOrder Global Var to be different for Exported or Build TP. Requires new params in the tpconfig
 * v1.2 - ww12'25 - Enabled write console function so GlobalConfig script issues are passed to VS. Turned off at end of script. LoadTP will still determine if it should write to console for main body of script.
 * v1.3 - Update to accomodate TP config TPCustomAttributes/SOCPathAlt containing comma seperated lists of additional SOC files to keep, very handy for HOP programs that by default generally have &gt; x1 testing
 *      - Add in require TPConfig variables in TPCustomAttributes for NetworkDriveLetter and NetworkDriveMap
 *      - Remove setting validSOC with an initial value. It breaks for a SOC count of 1.
 * v1.4 - fix finding SOC files in POR_TP
 * v1.5 - Changing NetworkDriveLetter/Map check to also look at new config format allowing multiple drive mappings
	- Make minor changes that allow the torch.cake script to be run either via the TRCRunner in torch or by double clicking on the script to run outside torch
 * v1.6 - Fix reply.WriteConsoleError = false; to be set to true only when running in Export
 * v1.7 - Changing TPConfig parsing from XML read to using Cake scripting object
 * v1.8 - Add GlobalConfig variable check
 * v1.9 - add ability for TPConfig to contain the cake version
*/

using System;
using System.IO;
using Cake.Scripting;
using Cake.Scripting.OTPL;
using System.Xml;
using System.Xml.Linq;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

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

            //Needed for debugging the GlobalScript in Visual Studio
            GlobalSuite.SetupReply();

                //WARNING: Do Not Edit the following line or add additional lines before the closing line (They will be removed), change the Global Variables and Edit the script again to update
                GlobalConfigs GlobalConfigDebug = new GlobalConfigs() { { @"por_tps", @"default" }, { @"TPLFILE", @"default" }, { @"STPLFILE", @"default" }, { @"ENVFILE", @"default" }, { @"PLISTFILE", @"default" }, { @"SOCKETFILE", @"default" }, { @"TRCNAMINGXML", @"default" }, { @"TRCFLOWORDER", @"default" }, { @"MinVersion", @"1.3.4.966" }, { @"Socket", @"trcrunner" }, { @"SOCKETSWITCH", @"default" }, { @"EXPORT", @"0" } };

            //Main is called during debug in visual studio as the entry point to the script, it is not required in the final Script
            ScriptReply reply = new GlobalConfigScript
            { }.ExecuteGlobalScript(ref GlobalConfigDebug, true); //Call Script Verify and then Execute via the .Run Extension Method
        }

        //When the Hosting script pulls the description this is what it is pulling. This is required by the Scripting Interface ScriptMethodBase
        public override string Description { get { return "-:TorchTP:-Standard:1.9 A Global script standard for Torch TP loading Globals from tpconfig works for torch.cake and post_torch.cake scripts"; } }

        //Get the Executing Folder from the Environment. This should be the Test Program Path and used in ExecuteScript and ExecuteVerify
        //static string currentFolder = @""; // Use this line when debugging
        static string currentFolder = Environment.CurrentDirectory;
        string tpConfigFilePath;

        private bool stopScript = false;
        public override ScriptReply ExecuteGlobalUpdate(ScriptReply reply, ref GlobalConfigs GlobalConfig)
        {
            //The Try/Catch/Finally blocks wraps your content, while it's not required as CAKE will handle all errors, it's your opportunity 
            //to Catch and handle errors in your script
            try
            {
                //Make sure to Log any messages here to the console for Visual Studio but, only if called by the Console Application in Visual Studio
                if (System.AppDomain.CurrentDomain.FriendlyName == "Cake.Console.exe")
                    reply.WriteConsoleError = true;

                //Check cake variables
                GlobalConfig.CheckCakeStandardKeys(reply);

                //Split the currentFolder by \UserCode\ keep anything in the path on the left side of UserCode this should work in VS or as an exported script
                currentFolder = Regex.Split(currentFolder, @"UserCode", RegexOptions.IgnoreCase)[0];
                if (!Directory.Exists(Path.Combine(currentFolder, "Modules")))
                {
                    //I expect to be at the top level of a Torch TP and POR_TP should exist
                    reply.LogMessage(string.Format("Aborting run folder {0} does not contain Modules", currentFolder), LogLevel.Abort);
                    return reply;
                }
                Environment.CurrentDirectory = currentFolder; //Set the system Directory to the current folder which should be the top of the Test Program

                reply.LogMessage("Starting directory: " + Environment.CurrentDirectory, LogLevel.Info);
                Pantry.SetTpType(currentFolder); //Set the TP Type for the current folder test program
                string exportedTPFiles = Pantry.GetSharedFolder(currentFolder); //Run standard method that supports HOP/SDX/SDH programs

                //This scripts checks if EXPORT is set to 1, and can then change directories (blankie export calls the script a different way)
                if (GlobalConfig.GetValuebyKey("EXPORT") == "1")
                {
                    //Move back to the top level folder for this project, the default initial Path will be UserCode\TRCRunner\
                    reply.LogMessage("Exported TP detected", LogLevel.Info);
                    exportedTPFiles = ""; //is blank for export as TP files are in the top level folder
                }

                //Read the default config file from the GlobalConfig this will allow running the script by double clicking the .cake file
                tpConfigFilePath = Path.Combine(currentFolder, GlobalConfig.GetValuebyKey("TPCONFIG"));

                if (GlobalConfig.GetValuebyKey("TPCONFIG") == "default" || GlobalConfig.GetValuebyKey("EXPORT") == "1")
                {
                    if (GlobalConfig.GetValuebyKey("EXPORT") == "1")
                        tpConfigFilePath = FileUtilities.AskUserAboutFiles(ref reply, Path.Combine(currentFolder), @"[.]tpconfig$", "", SearchOption.AllDirectories);
                    else
                        tpConfigFilePath = FileUtilities.AskUserAboutFiles(ref reply, Path.Combine(currentFolder, "POR_TP"), @"[.]tpconfig$", "", SearchOption.AllDirectories);
                }

                //A project might contain multiple POR_TP programs, read this setup from the referenced POR_TP
                string porFolder = Path.GetDirectoryName(tpConfigFilePath);
                string usercodeFolder = Path.Combine(currentFolder, "UserCode");
                TPCONFIG tpConfigFile;
                try
                {
                    reply.LogMessage("Reading TPCONFIG: " + tpConfigFilePath, LogLevel.Info); //load values from file
                    tpConfigFile = new TPCONFIG(ref reply, tpConfigFilePath, false);
                }
                catch (Exception tpErr)
                {
                    reply.LogMessage($"Unable to load the tpconfig {tpConfigFilePath} file with error - {tpErr.Message}", LogLevel.Error);
                    return reply;
                }

                GlobalConfig.UpdateOrAdd("TPCONFIG", tpConfigFilePath); //torch.cake script needs this

                //Update to the Min Version if Required
                reply.LogMessage("Checking CAKE version", LogLevel.Info);
                if (!string.IsNullOrEmpty(tpConfigFile.MinVersion))
                    Updater.Update(tpConfigFile.MinVersion);
                else
                    Updater.Update(GlobalConfig.GetValuebyKey("MinVersion")); //Check if we meet the minimum version or force an Update to the Beta Version

                //Set The Product/Socket from the TP Config
                GlobalConfig.UpdateOrAdd("Product", tpConfigFile.ProductCodeName); //Product is Unique product indicator like ABC_XXX
                GlobalConfig.UpdateOrAdd("Socket", tpConfigFile.CakeSOCKETSWITCH); //Socket is location of TP run like ABC_XXX_SDJ
                GlobalConfig.UpdateOrAdd("SOCKETSWITCH", GlobalConfig.GetValuebyKey("Socket")); //This defines the TPRules name used in the test program

                if (string.IsNullOrEmpty(GlobalConfig.Configurations["SOCKETSWITCH"]))
                {
                    reply.LogMessage("ERROR - SOCKETSWITCH is empty", LogLevel.Abort);
                    stopScript = true;
                }

                string tplFile = Path.Combine(currentFolder, tpConfigFile.CakeTPLFile);
                string stplFile = Path.Combine(porFolder, tpConfigFile.CakeSTPLFile);
                string envFile = FindEnvFile(ref reply, porFolder);
                string plistFile = Path.Combine(porFolder, tpConfigFile.CakePLISTFile);
                List&lt;string&gt; socFileList = tpConfigFile.CakeSOCFile.Split(new char[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries).ToList();
                string socFile = Path.Combine(currentFolder, exportedTPFiles, socFileList.First());
                string uservar = Path.Combine(currentFolder, exportedTPFiles, "UservarDefinitions.usrv");

                //Check if the SOC File Exists in the POR TP Location
                if (!File.Exists(socFile))
                {
                    if (File.Exists(Path.Combine(porFolder, socFileList.First())))
                    {
                        socFile = Path.Combine(porFolder, socFileList.First());
                    }
                    else
                    {
                        reply.LogMessage(string.Format("Unable to find the SOC File Defined as - {0}", socFile), LogLevel.Error);
                    }
                }

                //make sure file exists - TPL/STPL check is at end
                CheckIfFileExists(reply, tplFile, "TPL");
                CheckIfFileExists(reply, plistFile, "PLIST");
                CheckIfFileExists(reply, socFile, "SOC");
                CheckIfFileExists(reply, uservar, "USRV");
                CheckIfFileExists(reply, stplFile, "STPL");

                //Update the Globals so that we pass the TPConfig to the next scripts
                GlobalConfig.UpdateOrAdd(GlobalSuite.Globals.TPLFILE, tplFile);
                GlobalConfig.UpdateOrAdd(GlobalSuite.Globals.STPLFILE, stplFile);
                GlobalConfig.UpdateOrAdd(GlobalSuite.Globals.PLISTFILE, plistFile);
                GlobalConfig.UpdateOrAdd(GlobalSuite.Globals.SOCKETFILE, socFile);
                GlobalConfig.UpdateOrAdd(GlobalSuite.Globals.ENVFILE, envFile);
                GlobalConfig.UpdateOrAdd(GlobalSuite.Globals.USRVFILE, uservar);
                GlobalConfig.UpdateOrAdd("TRCNAMINGXML", Path.Combine(usercodeFolder, tpConfigFile.CakeTRCNaming));
                GlobalConfig.UpdateOrAdd("SOCFILES", string.Join(",", socFileList));
                GlobalConfig.UpdateOrAdd(GlobalSuite.Globals.Subfamily, GlobalConfig.GetValuebyKey("Socket"));
                GlobalConfig.UpdateOrAdd(GlobalSuite.Globals.Bomgroup, GlobalConfig.GetValuebyKey("Socket"));

                // Check for config using single network drive (NetworkDriveLetter and NetworkDriveMap elements) or multi (MapDrive element with attributes).
                // If more than one mapping exists, default to NetworkDriveLetter. If only MapDrive items exist, use first mapping.
                if (!tpConfigFile.NetworkDriveLetter.IsNullOrEmpty())
                {
                    GlobalConfig.UpdateOrAdd("NetworkDriveLetter", tpConfigFile.NetworkDriveLetter);
                    GlobalConfig.UpdateOrAdd("NetworkDriveMap", tpConfigFile.NetworkDriveMap);
                }
                else if (!tpConfigFile.MapDrive.IsNullOrEmpty())
                {
                    // First mapping only
                    string firstMapLetter = tpConfigFile.MapDrive.Keys.First();

                    GlobalConfig.UpdateOrAdd("NetworkDriveLetter", firstMapLetter);
                    GlobalConfig.UpdateOrAdd("NetworkDriveMap", tpConfigFile.MapDrive[firstMapLetter]);
                }

                // Get flow order file for export or build
                if (GlobalConfig.GetValuebyKey("EXPORT") == "1")
                {
                    GlobalConfig.UpdateOrAdd("TRCFLOWORDER", Path.Combine(usercodeFolder, tpConfigFile.CakeTRCFlowOrderExport));
                }
                else
                {
                    GlobalConfig.UpdateOrAdd("TRCFLOWORDER", Path.Combine(usercodeFolder, tpConfigFile.CakeTRCFlowOrderBuild));
                }


                if (GlobalConfig.GetValuebyKey("EXPORT") == "1")
                {
                    //Check for required variables in the ENV File used for Exported TP on rename, this just gets an error now in the beginning for required ENV Variables
                    using (ENVIRONMENTFILE_ORDERED env = new ENVIRONMENTFILE_ORDERED(ref reply, envFile))
                    {
                        if (!env.ContainsVariable("TP_NAME"))
                            reply.LogMessage("The ENV File does not have the Variable TP_NAME, this is the BASE TP Name for the Program and must exist", LogLevel.Error);

                        if (!env.ContainsVariable("TP_TOS"))
                            reply.LogMessage("The ENV File does not have the Variable TP_TOS, this is Required to be set in the BASE TP", LogLevel.Error);

                        if (!env.ContainsVariable("TP_PLIST"))
                            reply.LogMessage("The ENV File does not have the Variable TP_PLIST, this is the BASE TP Name for the Program", LogLevel.Error);
                    }

                    //Set the CAKE_Socket_Decision in the UservarsFile but only when this is an Exported TP
                    string uservarsFile = FileUtilities.AskUserAboutFiles(ref reply, Path.Combine(currentFolder), @"UservarDefinitions[.]usrv", "", SearchOption.TopDirectoryOnly, false, false);
                    USERVARS usrv = new USERVARS(ref reply, uservarsFile);
                    usrv.SetOrCreateVariable("SocketSwitch.CAKE_Socket_Decision", GlobalConfig.GetValuebyKey("Socket"));
                    usrv.Save(false);
                    usrv = new USERVARS(ref reply, uservarsFile); //need to reload uservar file to get Cake to see the new socket switch

                    //Remove other SOC files that don't match this POR_TP (Removes confusion if supporting multiple soc files for debug)
                    List&lt;string&gt; validSOCFiles = new List&lt;string&gt; { };

                    //Add any other SOC files that are valid as defined in the tpconfig comma seperated list
                    validSOCFiles.AddRange(socFileList);

                    List&lt;string&gt; invalidFiles = new List&lt;string&gt;();
                    invalidFiles = invalidFiles.Concat(FileUtilities.FindFiles(ref reply, Path.Combine(currentFolder), @".*[.]soc$", SearchOption.TopDirectoryOnly)).ToList();
                    foreach (var validSOC in validSOCFiles)
                    {
                        int index = invalidFiles.FindIndex(a =&gt; Regex.IsMatch(a, Path.GetFileName(validSOC), RegexOptions.IgnoreCase));
                        invalidFiles.RemoveAt(index);
                    }

                    //Rename any Extra files not needed as defined in the Product setup above
                    foreach (var badFile in invalidFiles)
                    {
                        try
                        {
                            File.Move(Path.Combine(currentFolder, badFile), Path.Combine(currentFolder, badFile + "DONOTUSE"));
                            //File.Delete(Path.Combine(currentFolder, badFile)); //either move or delete SOC files
                            reply.LogMessage("Moving file " + badFile + " to " + badFile + "DONOTUSE", LogLevel.Info);
                        }
                        catch (Exception exD)
                        {
                            reply.LogMessage(string.Format("Unable to Remove Unused File - {0} with message - {1}", badFile, exD.Message), LogLevel.Error);
                        }
                    }
                    //Turn off Console Error writing and enable it again in TP Load when running in Visual Studio verses Export
                    reply.WriteConsoleError = false; //Set to True to write to the Console
                    //reply.HideInfoOnLaunch = true; //hides info messages on script reply form, click hide info to show it
                }

                //Log to console for easier viewing
                ConsoleUtilities.ConsoleWriteLineColor(ConsoleColor.White, "TP Path:  " + currentFolder);
                ConsoleUtilities.ConsoleWriteLineColor(ConsoleColor.White, "Using tpl file:   " + GlobalConfig.Configurations[GlobalSuite.Globals.TPLFILE].Replace(currentFolder, ""));
                ConsoleUtilities.ConsoleWriteLineColor(ConsoleColor.White, "Using stpl file:  " + GlobalConfig.Configurations[GlobalSuite.Globals.STPLFILE].Replace(currentFolder, ""));
                ConsoleUtilities.ConsoleWriteLineColor(ConsoleColor.White, "Using env file:   " + GlobalConfig.Configurations[GlobalSuite.Globals.ENVFILE].Replace(currentFolder, ""));
                ConsoleUtilities.ConsoleWriteLineColor(ConsoleColor.White, "Using plist file: " + GlobalConfig.Configurations[GlobalSuite.Globals.PLISTFILE].Replace(currentFolder, ""));
                ConsoleUtilities.ConsoleWriteLineColor(ConsoleColor.White, "Using soc file:   " + GlobalConfig.Configurations[GlobalSuite.Globals.SOCKETFILE].Replace(currentFolder, ""));
            }
            catch (Exception ex)
            {
                reply.LogMessage("GlobalScript exception occurred fix me now with message - " + ex.Message, LogLevel.Abort);
            }
            //Return Data to calling Script Engine Do not Remove
            return reply;
        }

        private string FindEnvFile(ref ScriptReply reply, string porFolder)
        {
            string envFile;
            string engEnv = Path.Combine(porFolder, "EnvironmentFile_!ENG!.env");
            string prodEnv = Path.Combine(porFolder, "EnvironmentFile.env");
            if (File.Exists(engEnv))
            {
                envFile = engEnv;
            }
            else if (File.Exists(prodEnv))
            {
                envFile = prodEnv;
            }
            else
            {
                reply.LogMessage(string.Format("Unable to find any env files using the standard naming"), LogLevel.Abort);
                return string.Empty;
            }
            return envFile;
        }

        public void CheckIfFileExists(ScriptReply reply, string file, string fileType)
        {
            if (!File.Exists(file))
            {
                reply.LogMessage("Unable to find the " + fileType + " file this is required - " + file + ". Check your TPConfig setup.", LogLevel.Abort);
                stopScript = true; //just in case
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
  <ScriptLanguage>csharp</ScriptLanguage>
  <Script>//css_dir C:\Program Files ((x86))\Cake;  /* Added automatically (please do not modify) */
//css_dir C:\Program Files\Cake;  /* Added automatically (please do not modify) */

/*
 * Change log
 * v1.0 - initial release
 * v1.1 - ww12'25 - Fixed command to find current directory to use new split by UC folder method
 * v1.2 - ww40'25 - Change bin addition from LogLevel Pass to Info
 */

using System;
using System.ComponentModel;
using System.Data;
using System.Runtime.CompilerServices;
using System.Text;
using Cake.Scripting;
using Cake.Scripting.OTPL;
using System.Diagnostics;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using Cake.ScriptRunner;

namespace Scripting
{
    public class BDEFSFixer : ScriptMethodBase
    {

        [STAThread]
        static public void Main(string[] args)
        {
            //When Doing Debug Set to a location containing what you are debugging
            currentFolder = @"";

            //Main is called during debug in visual studio as the entry point to the script, it is not required in the final Script
            ScriptReply reply = new BDEFSFixer //Update this to Match Script Name above for debug in VS
            {
                //Define any GlobalConfigurations using collection initializer here when running the script from Visual Studio
                //These Globals can be accessed in Verify or execute by calling GlobalConfig.GetValuebyKey("KEY","DefaultValue");
                //WARNING: Do Not Edit the following line or add additional lines before the closing line (They will be removed), change the Global Variables and Edit the script again to update
                GlobalConfig = new GlobalConfigs() { { @"por_tps", @"default" }, { @"TPLFILE", @"default" }, { @"STPLFILE", @"default" }, { @"ENVFILE", @"default" }, { @"PLISTFILE", @"default" }, { @"SOCKETFILE", @"default" }, { @"TRCNAMINGXML", @"default" }, { @"TRCFLOWORDER", @"default" }, { @"MinVersion", @"1.3.4.966" }, { @"Socket", @"trcrunner" }, { @"SOCKETSWITCH", @"default" }, { @"EXPORT", @"0" } }
            }.Run(true); //Call Script Verify and then Execute via the .Run Extension Method
        }

        //When the Hosting script pulls the description this is what it is pulling. This is required by the Scripting Interface ScriptMethodBase
        public override string Description { get { return "-:8digitBinningTorchTP:-Standard:1.2 BDEFSFixer for parsing out and creating the BDEFS File for this test program this is documented at https://wiki.ith.intel.com/x/JBEZlg"; } }

        //Get the Executing Folder from the Environment. This should be the Test Program Path and used in ExecuteScript and ExecuteVerify
        static string currentFolder = Environment.CurrentDirectory;

        public override ScriptReply ExecuteVerify(ScriptReply reply)
        {
            try
            {
                currentFolder = Regex.Split(currentFolder, @"UserCode", RegexOptions.IgnoreCase)[0];
                
                //Find all BDEFS Files may be located at the top folder or in Shared\Common
                List&lt;string&gt; bdefsFileList;
                bdefsFileList = FileUtilities.FindFiles(ref reply, currentFolder, @"[.]bdefs$", SearchOption.TopDirectoryOnly);

                if (bdefsFileList.Count == 0)
                {
                    currentFolder = Path.Combine(currentFolder, "Shared", "Common");
                    bdefsFileList = FileUtilities.FindFiles(ref reply, currentFolder, @"[.]bdefs$", SearchOption.TopDirectoryOnly);
                }

                //Find the installed and default BDEFS Editor Script from the Cake install folder
                string bdefsEditorScript = @"C:\Program Files (x86)\Cake\PreBuiltScripts\BDEFS\Bdefs_Editor.cake";
                List&lt;string&gt; sprinkles = new List&lt;string&gt;() { bdefsEditorScript };

                foreach (string bdefsFile in bdefsFileList)
                {
                    //Configuration for the BDEFS Editor Script is handeled through Globals
                    GlobalConfig.UpdateOrAdd("BdefFile", bdefsFile); //Required for the BDEFS Editor Script
                    GlobalConfig.UpdateOrAdd("PrintBinsAsInfo", "True"); //Don't print bin add/remove

                    if (File.Exists(bdefsEditorScript))
                    {
                        //Load the Scripts into the Engine and Do basic Verify for all Scripts 
                        using (Cake.ScriptRunner.Sprinkles sprinklesObject = new Cake.ScriptRunner.Sprinkles(ref reply, sprinkles, GlobalConfig))
                        {
                            ScriptReplyResult eResult = sprinklesObject.Run();
                        }
                    }
                    else
                    {
                        reply.LogMessage("Could not find " + bdefsEditorScript, LogLevel.ScriptIssue);
                    }
                }
            }
            catch (Exception verifyEX)
            {
                //Log any exceptions and Stop returning that log to the calling function Do not remove
                reply.LogException(verifyEX, new StackFrame(1).GetMethod().ReflectedType.Name);
                Console.WriteLine(string.Format("TORCH.Cake(0,0): error: Exception Caught - " + verifyEX));
            }
            //Return Data to calling Script Engine Do not Remove
            return reply;
        }

        public override ScriptReply ExecuteScript(ScriptReply reply)
        {
            try
            {
            }
            catch (Exception executeEX)
            {
                //Log any exceptions and Stop returning that log to the calling function Do not remove
                reply.LogException(executeEX, new StackFrame(1).GetMethod().ReflectedType.Name);
                Console.WriteLine(string.Format("TORCH.Cake(0,0): error: Exception Caught - " + executeEX));
            }
            //Return Data to calling Script Engine Do not Remove
            return reply;
        }
    }
}</Script>
</ScriptObject>
<ScriptObject>
  <Order>1</Order>
  <ScriptDisabled>0</ScriptDisabled>
  <ScriptLanguage>csharp</ScriptLanguage>
  <Script>//css_dir C:\Program Files ((x86))\Cake;  /* Added automatically (please do not modify) */
//css_dir C:\Program Files\Cake;  /* Added automatically (please do not modify) */

/*
 * Change log
 * v1.0 Initial Version
 * v1.1 Fix setting reply.WriteConsoleError no need to set in this script should be handeled in the Global Script
 */

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Runtime.CompilerServices;
using System.Text;
using Cake.Scripting;
using Cake.Scripting.OTPL;
using Cake.Scripting.TRC;
using System.Diagnostics;
using System.IO;
using System.Xml;
using System.Xml.Linq;

namespace Scripting
{
    public class LoadTP : ScriptMethodBase
    {

        [STAThread]
        static public void Main(string[] args)
        {
            //When Doing Debug Set to a location containing what you are debugging
            currentFolder = @"";

            //Main is called during debug in visual studio as the entry point to the script, it is not required in the final Script
            ScriptReply reply = new LoadTP //Update this to Match Script Name above for debug in VS
            {
                //Define any GlobalConfigurations using collection initializer here when running the script from Visual Studio
                //These Globals can be accessed in Verify or execute by calling GlobalConfig.GetValuebyKey("KEY","DefaultValue");
                //WARNING: Do Not Edit the following line or add additional lines before the closing line (They will be removed), change the Global Variables and Edit the script again to update
                GlobalConfig = new GlobalConfigs() { { @"por_tps", @"default" }, { @"TPLFILE", @"default" }, { @"STPLFILE", @"default" }, { @"ENVFILE", @"default" }, { @"PLISTFILE", @"default" }, { @"SOCKETFILE", @"default" }, { @"TRCNAMINGXML", @"default" }, { @"TRCFLOWORDER", @"default" }, { @"MinVersion", @"1.3.4.966" }, { @"Socket", @"trcrunner" }, { @"SOCKETSWITCH", @"default" }, { @"EXPORT", @"0" } }
            }.Run(true); //Call Script Verify and then Execute via the .Run Extension Method
        }

        //When the Hosting script pulls the description this is what it is pulling. This is required by the Scripting Interface ScriptMethodBase
        public override string Description { get { return "-:TorchTP:-Standard:1.1 First script in the flow that takes the TP File inputs from the GlobalScript and loads the TP to the Pantry"; } }

        //Get the Executing Folder from the Environment. This should be the Test Program Path and used in ExecuteScript and ExecuteVerify
        static string currentFolder = Environment.CurrentDirectory;

        public override ScriptReply ExecuteVerify(ScriptReply reply)
        {
            try
            {
                reply.LogMessage("Starting directory: " + Environment.CurrentDirectory, LogLevel.Info);
                string exportedTPFiles = Path.Combine("Shared", "Common"); //files moved on flatten

                //Check that the file indicated from the GlobalConfigurations exist
                CheckIfFileExists(reply, GlobalConfig.GetValuebyKey(GlobalSuite.Globals.TPLFILE), "TPL");
                CheckIfFileExists(reply, GlobalConfig.GetValuebyKey(GlobalSuite.Globals.STPLFILE), "STPL");
                CheckIfFileExists(reply, GlobalConfig.GetValuebyKey(GlobalSuite.Globals.ENVFILE), "ENV");
                CheckIfFileExists(reply, GlobalConfig.GetValuebyKey(GlobalSuite.Globals.PLISTFILE), "PLIST");
                CheckIfFileExists(reply, GlobalConfig.GetValuebyKey(GlobalSuite.Globals.SOCKETFILE), "SOC");
                CheckIfFileExists(reply, GlobalConfig.GetValuebyKey(GlobalSuite.Globals.USRVFILE), "USRV");
                CheckIfFileExists(reply, GlobalConfig.Configurations["TRCNAMINGXML"], "TRCNAMINGXML");
                CheckIfFileExists(reply, GlobalConfig.Configurations["TRCFLOWORDER"], "TRCFLOWORDER");

                //Only do these steps if we are not an Exported TP
                if (GlobalConfig.GetValuebyKey("EXPORT") != "1")
                {
                    //Create a Summary Log File for the TP, that will then be picked up by blankie release and the information will be added to the Pull Request in GIT
                    reply.CreateSummaryLogFile = true;

                    /*
                    // If multiple sockets within the same repo, need to add the below code to the program.cs file in the TRCRunner
                    // The program.cs should also have code to remove the file before running any cake scripts(before PorTP is setup)
                    
                    //string cakeDuplicateExclude = Path.Combine(currentFolder, "LOGS", "CakeDuplicateExclude.log");
                    //if (File.Exists(cakeDuplicateExclude))
                    //{
                    //    File.Delete(cakeDuplicateExclude);
                    //}

                    //Then enable this line to remove the duplicate error
                    reply.DuplicateErrorExcludeSetup();
                    */

                    //Set the SocketSwitch in Memory if we are forcing the Uservar update
                    if (!string.IsNullOrEmpty(GlobalConfig.GetValuebyKey("SOCKETSWITCH")) &amp;&amp; (GlobalConfig.GetValuebyKey("SOCKETSWITCH").ToLower() != "default"))
                        Pantry.UservarOverrideValues = new Dictionary&lt;string, string&gt;() { { "SocketSwitch.CAKE_Socket_Decision", GlobalConfig.GetValuebyKey("SOCKETSWITCH") } };

                    //Force loading of the TPL here to get them into memory
                    GlobalSuite.LoadTP(GlobalConfig.GetValuebyKey(GlobalSuite.Globals.TPLFILE), GlobalConfig.GetValuebyKey(GlobalSuite.Globals.STPLFILE), GlobalConfig.GetValuebyKey(GlobalSuite.Globals.ENVFILE), GlobalConfig.GetValuebyKey(GlobalSuite.Globals.PLISTFILE), GlobalConfig.GetValuebyKey(GlobalSuite.Globals.SOCKETFILE));

                    //Parse all of the mtpls now so that we can use them in the future scripts
                    Pantry.ParseMTPLS();
                }
                else
                {
                    ConsoleUtilities.ConsoleWriteLineColor(ConsoleColor.Gray, "*** Started TP load ***");
                    GlobalSuite.LoadTP(GlobalConfig.GetValuebyKey(GlobalSuite.Globals.TPLFILE), GlobalConfig.GetValuebyKey(GlobalSuite.Globals.STPLFILE), GlobalConfig.GetValuebyKey(GlobalSuite.Globals.ENVFILE), GlobalConfig.GetValuebyKey(GlobalSuite.Globals.PLISTFILE), GlobalConfig.GetValuebyKey(GlobalSuite.Globals.SOCKETFILE));
                    Pantry.ParseMTPLS(); //PreLoad all of the MTPLS for the future scripts now
                    if ((GlobalConfig.GetValuebyKey("EXPORT") == "1") &amp;&amp; currentFolder.ToUpper().Contains("TRCRUNNER"))
                    {
                        Environment.CurrentDirectory = Path.Combine(Environment.CurrentDirectory, "..", "..");
                        currentFolder = Environment.CurrentDirectory;
                    }
                }
                reply.LogMessage("Current directory: " + currentFolder, LogLevel.Info);
            }
            catch (Exception verifyEX)
            {
                //Log any exceptions and Stop returning that log to the calling function Do not remove
                reply.LogException(verifyEX, new StackFrame(1).GetMethod().ReflectedType.Name);
                Console.WriteLine(string.Format("TORCH.Cake(0,0): error: Exception Caught - " + verifyEX));
            }

            //Return Data to calling Script Engine Do not Remove
            return reply;
        }
        public void CheckIfFileExists(ScriptReply reply, string file, string fileType)
        {
            if (!File.Exists(file))
            {
                reply.LogMessage("Unable to find the " + fileType + " file this is required - " + file, LogLevel.Abort);
            }
        }

        public override ScriptReply ExecuteScript(ScriptReply reply)
        {
            try
            {

            }
            catch (Exception executeEX)
            {
                //Log any exceptions and Stop returning that log to the calling function Do not remove
                reply.LogException(executeEX, new StackFrame(1).GetMethod().ReflectedType.Name);
                Console.WriteLine(string.Format("TORCH.Cake(0,0): error: Exception Caught - " + executeEX));
            }
            //Return Data to calling Script Engine Do not Remove
            return reply;
        }
    }
}</Script>
</ScriptObject>
<ScriptObject>
  <Order>2</Order>
  <ScriptDisabled>0</ScriptDisabled>
  <ScriptLanguage>csharp</ScriptLanguage>
  <Script>//css_dir C:\Program Files ((x86))\Cake;  /* Added automatically (please do not modify) */
//css_dir C:\Program Files\Cake;  /* Added automatically (please do not modify) */

/*
 * Change Log
 * v1.0 - Initial release
 * v1.1 - ww12'25 - changed method to always start at the top level so it can always look for the naming convention file in the same place
 * v1.2 - Add Invalid_X_InTestNameLogLevel (can't have X in Fields 1, 3-5)
 * v1.3 - turn on fixing flow files
 * v1.4 - Adding new config settings - minimum test length, required rules exist
 */

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Runtime.CompilerServices;
using System.Text;
using Cake.Scripting;
using Cake.Scripting.OTPL;
using System.Diagnostics;
using System.IO;
using Cake.Scripting.TRC;
using System.Text.RegularExpressions;


namespace Scripting
{
    public class TRCNaming : ScriptMethodBase
    {

        [STAThread]
        static public void Main(string[] args)
        {
            //When Doing Debug Set to a location containing what you are debugging
            currentFolder = @"";

            //Main is called during debug in visual studio as the entry point to the script, it is not required in the final Script
            ScriptReply reply = new TRCNaming //Update this to Match Script Name above for debug in VS
            {
                //Define any GlobalConfigurations using collection initializer here when running the script from Visual Studio
                //These Globals can be accessed in Verify or execute by calling GlobalConfig.GetValuebyKey("KEY","DefaultValue");
                //WARNING: Do Not Edit the following line or add additional lines before the closing line (They will be removed), change the Global Variables and Edit the script again to update
                GlobalConfig = new GlobalConfigs() { { @"por_tps", @"default" }, { @"TPLFILE", @"default" }, { @"STPLFILE", @"default" }, { @"ENVFILE", @"default" }, { @"PLISTFILE", @"default" }, { @"SOCKETFILE", @"default" }, { @"TRCNAMINGXML", @"default" }, { @"TRCFLOWORDER", @"default" }, { @"MinVersion", @"1.3.4.966" }, { @"Socket", @"trcrunner" }, { @"SOCKETSWITCH", @"default" }, { @"EXPORT", @"0" } }
            }.Run(true); //Call Script Verify and then Execute via the .Run Extension Method
        }

        //When the Hosting script pulls the description this is what it is pulling. This is required by the Scripting Interface ScriptMethodBase
        public override string Description { get { return "-:TorchTP:-Standard:1.4 TRCNaming is used to enforce instance naming conventions in a quick &amp; efficient way"; } }

        //Get the Executing Folder from the Environment. This should be the Test Program Path and used in ExecuteScript and ExecuteVerify
        static string currentFolder = Path.Combine(Environment.CurrentDirectory, @"");
        private string testvalue;

        public override ScriptReply ExecuteVerify(ScriptReply reply)
        {
            try
            {
                // Set the script to top level if it's not already there
                currentFolder = Regex.Split(currentFolder, @"UserCode", RegexOptions.IgnoreCase)[0];
                
                // setup
                TRCNamingConfig config = new TRCNamingConfig();
                config.RunFLWFixers = false;
                config.TRCNamingLogLevel = LogLevel.Error; //Checks instances allowed from the xml file
                config.SubflowMatch = LogLevel.Error; //Verify all instances match the subflow that they're contained within
                config.LowercaseError = LogLevel.Error; //if lowercase or __ is used for any test name
                config.InstanceFieldCountLogLevel = LogLevel.Error; //Check all required fields exist in test names
                config.MissingRequiredNamingConfigLogLevel = LogLevel.Warn; //Check that rules exist for all required naming fields
                config.XmlFile = Path.Combine(currentFolder, "UserCode", GlobalConfig.GetValuebyKey("TRCNAMINGXML")); // always combine with UserCode because we set the currentFolder to the top level at the start of execution
                config.Invalid_X_InTestNameLogLevel = LogLevel.Error; // No 'X' allowed in fields 1 (Content), 3 (TestType), 4 (K|E), 5 (Flow)
                // run the TRC
                TRCSuite.TRCNaming(config);

            }
            catch (Exception verifyEX)
            {
                //Log any exceptions and Stop returning that log to the calling function Do not remove
                reply.LogException(verifyEX, new StackFrame(1).GetMethod().ReflectedType.Name);
                Console.WriteLine(string.Format("TORCH.Cake(0,0): error: Exception Caught - " + verifyEX));
            }

            //Return Data to calling Script Engine Do not Remove
            return reply;
        }

        public override ScriptReply ExecuteScript(ScriptReply reply)
        {
            //The Try/Catch/Finally blocks wraps your content, while it's not required as CAKE will handle all errors, it's your opportunity 
            //to Catch and handle errors in your script
            try
            {
            }
            catch (Exception executeEX)
            {
                //Log any exceptions and Stop returning that log to the calling function Do not remove
                reply.LogException(executeEX, new StackFrame(1).GetMethod().ReflectedType.Name);
                Console.WriteLine(string.Format("TORCH.Cake(0,0): error: Exception Caught - " + executeEX));
            }
            //Return Data to calling Script Engine Do not Remove
            return reply;
        }
    }
}
</Script>
</ScriptObject>
<ScriptObject>
  <Order>3</Order>
  <ScriptDisabled>0</ScriptDisabled>
  <ScriptLanguage>csharp</ScriptLanguage>
  <Script>//css_dir C:\Program Files ((x86))\Cake;  /* Added automatically (please do not modify) */
//css_dir C:\Program Files\Cake;  /* Added automatically (please do not modify) */

/*
 * Change Log
 * v1.0 - Initial Version
 * v1.1 - Add an error in case anyone tries to skip setting up base numbers
 * v1.2 - Enable LYA tests
 */

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Runtime.CompilerServices;
using System.Text;
using Cake.Scripting;
using Cake.Scripting.OTPL;
using System.Diagnostics;
using System.IO;
using Cake.Scripting.TRC;


namespace Scripting
{
    public class TRCScoreboard : ScriptMethodBase
    {

        [STAThread]
        static public void Main(string[] args)
        {
            //When Doing Debug Set to a location containing what you are debugging
            currentFolder = @"";

            //Main is called during debug in visual studio as the entry point to the script, it is not required in the final Script
            ScriptReply reply = new TRCScoreboard //Update this to Match Script Name above for debug in VS
            {
                //Define any GlobalConfigurations using collection initializer here when running the script from Visual Studio
                //These Globals can be accessed in Verify or execute by calling GlobalConfig.GetValuebyKey("KEY","DefaultValue");
                //WARNING: Do Not Edit the following line or add additional lines before the closing line (They will be removed), change the Global Variables and Edit the script again to update
                GlobalConfig = new GlobalConfigs() { { @"por_tps", @"default" }, { @"TPLFILE", @"default" }, { @"STPLFILE", @"default" }, { @"ENVFILE", @"default" }, { @"PLISTFILE", @"default" }, { @"SOCKETFILE", @"default" }, { @"TRCNAMINGXML", @"default" }, { @"TRCFLOWORDER", @"default" }, { @"MinVersion", @"1.3.4.966" }, { @"Socket", @"trcrunner" }, { @"SOCKETSWITCH", @"default" }, { @"EXPORT", @"0" } }
            }.Run(true); //Call Script Verify and then Execute via the .Run Extension Method
        }

        //When the Hosting script pulls the description this is what it is pulling. This is required by the Scripting Interface ScriptMethodBase
        public override string Description { get { return "-:TorchTP:-Standard:1.2 TRCScoreboard works to ensure that teams are only using SB numbers that are assigned to them."; } }

        //Get the Executing Folder from the Environment. This should be the Test Program Path and used in ExecuteScript and ExecuteVerify
        static string currentFolder = Environment.CurrentDirectory;

        public override ScriptReply ExecuteVerify(ScriptReply reply)
        {
            //The Try/Catch/Finally blocks wraps your content, while it's not required as CAKE will handle all errors, it's your opportunity 
            //to Catch and handle errors in your script
            try
            {
                ScoreBoardLimitConfig SBConfig = new ScoreBoardLimitConfig();
				SBConfig.addLimitConfig("ARR_(SOC)", new List&lt;int[]&gt; { new int[] { 1000, 2999 } });
                SBConfig.addLimitConfig("SCN_(SOC)", new List&lt;int[]&gt; { new int[] { 3000, 4999 } });
                SBConfig.addLimitConfig("FUN_.*", new List&lt;int[]&gt; { new int[] { 5000, 5999 } });
                SBConfig.addLimitConfig("(EIO|MIO|SIO|CLK|PTH)_.*", new List&lt;int[]&gt; { new int[] { 6000, 6999 } });
                SBConfig.addLimitConfig("SCN_(DE|GT)", new List&lt;int[]&gt; { new int[] { 7000, 7399 } });
                SBConfig.addLimitConfig("ARR_(DE|GT)", new List&lt;int[]&gt; { new int[] { 7800, 7999 } });
                SBConfig.addLimitConfig("DRT_.*", new List&lt;int[]&gt; { new int[] { 8000, 8999 } });
                SBConfig.addScoreboardTestClass("VminSearchServer");
                SBConfig.addScoreboardTestClass("MbistVminSearch");
                SBConfig.addParamsExecutionMode("TestMode");

                // Encourage setup of TRCScoreboard with the appropriate base numbers
                if (SBConfig.getLimitConfigCount() == 0)
                    reply.LogMessage("No Scoreboard Base Numbers have been setup for this test program. Please setup TRCScoreboard with the appropriate base numbers.", LogLevel.Error);

                //Execute the TRC using the above configurations
                TRCSuite.TRCScoreboard(SBConfig);


                //Used to verify that BNs only setup for tests executing in Scoreboard mode
                using(progressBar progressBar = new progressBar(ref reply, Pantry.getSTPL().tplList.Count, "Scoreboard TestMode=Functional Check"))
                {
                    foreach (string tplFile in Pantry.getSTPL().tplList)
                    {
                        TPL tpl = Pantry.getTPL(tplFile);

                        //Used to setup the templates that need to be parsed
                        List&lt;Test&gt; vminTCTests = tpl.GetAllTestFromTemplate(ref reply, "VminTC");
                        //vminTCTests.AddRange(tpl.GetAllTestFromTemplate(ref reply, "VminSearchServer"));
                        //vminTCTests.AddRange(tpl.GetAllTestFromTemplate(ref reply, "MBistVminTC"));
                        if (vminTCTests.Count &gt; 0)
                        {
                            foreach (Test test in vminTCTests)
                            {
                                if (test.IsBypassed())
                                    continue;

                                if (test.ContainsParameter("TestMode"))
                                {
                                    string testMode = test.GetCleanParameterValue("TestMode", "NA");
                                    string sbBaseNum = test.GetCleanParameterValue("ScoreboardBaseNumber", "NA");

                                    if (sbBaseNum.Length &gt; 2 &amp;&amp; testMode.ToLower() == "functional")
                                    {
                                        LogLevel logLevel = LogLevel.Warn;
                                        if (test.Comments.SearchLineComment("CAKE_EXCLUDE_SBFUNCTIONAL"))
                                        {
                                            logLevel = LogLevel.Info;
                                        }
                                        reply.LogMessage("Test " + test.Id + " with scoreboard base number " + sbBaseNum + " is in functional mode - need to change to SearchWithScoreboard or let Wei know and bypass with # CAKE_EXCLUDE_SBFUNCTIONAL", 
                                            logLevel, test.LocationInfo_File, test.LocationInfo_LineNumber);
                                    }
                                }
                            }
                        }
                        progressBar.update(ref reply);
                    }
                }
            }
            catch (Exception verifyEX)
            {
                //Log any exceptions and Stop returning that log to the calling function Do not remove
                reply.LogException(verifyEX, new StackFrame(1).GetMethod().ReflectedType.Name);
                Console.WriteLine(string.Format("TORCH.Cake(0,0): error: Exception Caught - " + verifyEX));
            }

            //Return Data to calling Script Engine Do not Remove
            return reply;
        }

        public override ScriptReply ExecuteScript(ScriptReply reply)
        {
            //The Try/Catch/Finally blocks wraps your content, while it's not required as CAKE will handle all errors, it's your opportunity 
            //to Catch and handle errors in your script
            try
            {
                
            }
            catch (Exception executeEX)
            {
                //Log any exceptions and Stop returning that log to the calling function Do not remove
                reply.LogException(executeEX, new StackFrame(1).GetMethod().ReflectedType.Name);
                Console.WriteLine(string.Format("TORCH.Cake(0,0): error: Exception Caught - " + executeEX));
            }
            //Return Data to calling Script Engine Do not Remove
            return reply;
        }
    }
}
</Script>
</ScriptObject>
<ScriptObject>
  <Order>4</Order>
  <ScriptDisabled>0</ScriptDisabled>
  <ScriptLanguage>csharp</ScriptLanguage>
  <Script>//css_dir C:\Program Files ((x86))\Cake;  /* Added automatically (please do not modify) */
//css_dir C:\Program Files\Cake;  /* Added automatically (please do not modify) */

/*
 * Change Log
 * v1.0 - Initial Release
 * v1.1 - Changing default ignored EDM port to port2. The alarm port is p2 when MIT owns the EDM template
 * v1.2 - TRCPortChecks_MissingPortsLoglevel change to Caution
 */

using System;
using System.ComponentModel;
using System.Data;
using System.Runtime.CompilerServices;
using System.Text;
using Cake.Scripting;
using Cake.Scripting.OTPL;
using System.Diagnostics;
using System.Collections.Generic;
using Cake.Scripting.TRC;

namespace Scripting
{
    public class TRCPortChecks : ScriptMethodBase
    {

        [STAThread]
        static public void Main(string[] args)
        {
            //When Doing Debug Set to a location containing what you are debugging
            currentFolder = @"";

            //Main is called during debug in visual studio as the entry point to the script, it is not required in the final Script
            ScriptReply reply = new TRCPortChecks //Update this to Match Script Name above for debug in VS
            {
                //Define any GlobalConfigurations using collection initializer here when running the script from Visual Studio
                //These Globals can be accessed in Verify or execute by calling GlobalConfig.GetValuebyKey("KEY","DefaultValue");
                //WARNING: Do Not Edit the following line or add additional lines before the closing line (They will be removed), change the Global Variables and Edit the script again to update
                GlobalConfig = new GlobalConfigs() { { @"MinVersion", @"1.3.4.966" }, { @"TPCONFIG", @"default" }, { @"TPLFILE", @"default" }, { @"STPLFILE", @"default" }, { @"ENVFILE", @"default" }, { @"PLISTFILE", @"default" }, { @"SOCKETFILE", @"default" }, { @"SOCKETSWITCH", @"default" }, { @"TRCNAMINGXML", @"default" }, { @"TRCFLOWORDER", @"default" }, { @"EXPORT", @"0" }, { @"Product", @"defa" }, { @"Socket", @"trcrunner" }, { @"por_tps", @"default" } }
            }.Run(true); //Call Script Verify and then Execute via the .Run Extension Method
        }

        //When the Hosting script pulls the description this is what it is pulling. This is required by the Scripting Interface ScriptMethodBase
        public override string Description { get { return "-:TorchTP:-Standard:1.2 TRCPortChecks  is used to flag any hanging or missing ports"; } }

        //Get the Executing Folder from the Environment. This should be the Test Program Path and used in ExecuteScript and ExecuteVerify
        static string currentFolder = Environment.CurrentDirectory;

        public override ScriptReply ExecuteVerify(ScriptReply reply)
        {
            //The Try/Catch/Finally blocks wraps your content, while it's not required as CAKE will handle all errors, it's your opportunity 
            //to Catch and handle errors in your script
            try
            {
                TRCPortChecksConfig config = new TRCPortChecksConfig();
                config.TRCPortChecks_SkipPorts = new List&lt;int&gt;() { -1, -2 };
                config.TRCPortChecks_IgnoreTests = new List&lt;string&gt;() { "" };
                //checks tests to make sure all required ports are setup (to avoid quality events in prod)
                config.TRCPortChecks_CheckPreheaders = true;
                //config.TRCPortChecks_MissingPortsLoglevel = LogLevel.Caution; //missing ports log level

                //This sections allows the test instance to set a b98/99 on a non-negative port #
                //Add cases to skip bin 98/99 checks, format of list of skip ports, Regex of test instance name, Regex of module name
                config.TRCPortChecks_SkipTestsAndPorts.Add(new IgnoreTestsBinning98and99(new List&lt;int&gt; { 3 }, "EDM", "TPI_EDM")); //If you have SPEX you need this line
                //config.TRCPortChecks_SkipTestsAndPorts.Add(new IgnoreTestsBinning98and99(new List&lt;int&gt; { 2 }, "EDM", "TPI_EDM")); //If you are on Prime 13.2+ then you need this line this is the future state, do not enable for legacy products
        
                //This section allows the specified ports to not exist. The usage is when a test instance cannot exit a specific failport and adding it is unnecessary
                //Add cases where ports are not required, has format of "TestClassName", "parameter_name", "Parameter value Regex input", List of ports to ignore
                //config.TRCPortChecks_SkipTestClass.Add(newTestSkipPort("iCUltraBinnerTest", "binner_mode", "(READ_CONFIG_FILE|SET_INITIAL_VALUE)", new List&lt;int&gt;() { 2, 3, 4, 5, 6 }));
                //config.TRCPortChecks_SkipTestClass.Add(new TestSkipPort("iCScanFITest", "enable_scanFI", "(ENABLED|DISABLED)", new List&lt;int&gt;() { 4 }));
        
                //Add cases of templates to skip
                //config.TRCPortChecks_TemplatesToSkip.Add("iCPowerDownTest"); //defaults to allow IB99 bining on port 2 of iCPowerDownTest
                TRCSuite.TRCPortChecks(config);
            }
            catch (Exception verifyEX)
            {
                //Log any exceptions and Stop returning that log to the calling function Do not remove
                reply.LogException(verifyEX, new StackFrame(1).GetMethod().ReflectedType.Name);
                Console.WriteLine(string.Format("TORCH.Cake(0,0): error: Exception Caught - " + verifyEX));
            }
            //Return Data to calling Script Engine Do not Remove
            return reply;
        }

        public override ScriptReply ExecuteScript(ScriptReply reply)
        {
            //The Try/Catch/Finally blocks wraps your content, while it's not required as CAKE will handle all errors, it's your opportunity 
            //to Catch and handle errors in your script
            try
            {   
            }
            catch (Exception executeEX)
            {
                //Log any exceptions and Stop returning that log to the calling function Do not remove
                reply.LogException(executeEX, new StackFrame(1).GetMethod().ReflectedType.Name);
                Console.WriteLine(string.Format("TORCH.Cake(0,0): error: Exception Caught - " + executeEX));
            }
            //Return Data to calling Script Engine Do not Remove
            return reply;
        }
    }
}
</Script>
</ScriptObject>
<ScriptObject>
  <Order>5</Order>
  <ScriptDisabled>0</ScriptDisabled>
  <ScriptLanguage>csharp</ScriptLanguage>
  <Script>//css_dir C:\Program Files ((x86))\Cake;  /* Added automatically (please do not modify) */
//css_dir C:\Program Files\Cake;  /* Added automatically (please do not modify) */

/*
 * Change log
 * v1.0 - initial release
 * v1.1 - ww12'25 - Created die type specific binning sections. Added most IBs. Some might need to move or be added to since not totally confident on the setup
 *      - ww12'25 - Split Thermal &amp; Power binning sections to help with bin management. Added b14 to POWER section. Will error if any sample rate port is missing a counter.
 *      - ww12'25 - Split BIN &amp; DFF sections to help with bin management. Allowed 9017 in HVQK modules. Removed b19 from FUS section. Added 9915 to VIPR/EDM section. Changed RECOVERY standard bin from 94 to 49.
 *      - ww12'25 - Removing all the *s from the regex filters. They are too wild
 * v1.2 - ww20'25 - Add CounterMatchSoftBin log level
 *      - ww21'25 - Removed b78 from SIO_HPTP. Updated comment that b78 can be added for TOS3 if needed for alarm binning.
 * v1.3 - ww12'25 - Added BinHierarchy
*/

using System;
using System.ComponentModel;
using System.Data;
using System.Runtime.CompilerServices;
using System.Text;
using Cake.Scripting;
using Cake.Scripting.OTPL;
using System.Diagnostics;
using System.Collections.Generic;

namespace Scripting
{
    public class TRCSoftBinCounterChecks : ScriptMethodBase
    {

        [STAThread]
        static public void Main(string[] args)
        {
            //When Doing Debug Set to a location containing what you are debugging
            currentFolder = @"";

            //Main is called during debug in visual studio as the entry point to the script, it is not required in the final Script
            ScriptReply reply = new TRCSoftBinCounterChecks //Update this to Match Script Name above for debug in VS
            {
                //Define any GlobalConfigurations using collection initializer here when running the script from Visual Studio
                //These Globals can be accessed in Verify or execute by calling GlobalConfig.GetValuebyKey("KEY","DefaultValue");
                //WARNING: Do Not Edit the following line or add additional lines before the closing line (They will be removed), change the Global Variables and Edit the script again to update
                GlobalConfig = new GlobalConfigs() { { @"por_tps", @"default" }, { @"TPLFILE", @"default" }, { @"STPLFILE", @"default" }, { @"ENVFILE", @"default" }, { @"PLISTFILE", @"default" }, { @"SOCKETFILE", @"default" }, { @"TRCNAMINGXML", @"default" }, { @"TRCFLOWORDER", @"default" }, { @"MinVersion", @"1.3.4.966" }, { @"Socket", @"trcrunner" }, { @"SOCKETSWITCH", @"default" }, { @"EXPORT", @"0" } }
            }.Run(true); //Call Script Verify and then Execute via the .Run Extension Method
        }

        //When the Hosting script pulls the description this is what it is pulling. This is required by the Scripting Interface ScriptMethodBase
        public override string Description { get { return "-:TorchTP:-Standard:1.3 TRCSoftBinCounterChecks verifies all things binning &amp; counter related. See https://wiki.ith.intel.com/x/m_tngw for the full description."; } }

        //Get the Executing Folder from the Environment. This should be the Test Program Path and used in ExecuteScript and ExecuteVerify
        static string currentFolder = Environment.CurrentDirectory;

        public override ScriptReply ExecuteVerify(ScriptReply reply)
        {
            try
            {
                TRCSoftBinCounterChecksConfig sbcConfig = new TRCSoftBinCounterChecksConfig(ref reply);
                sbcConfig.TRCCounterCheck_AllowBin90xx = true; //Adds IB90 as an allowed bin but requires modules to use their allowed IBs as the bin chars 3 &amp; 4
                sbcConfig.TRCCounterCheck_AllowBin26xx = true; //Adds IB26 as an allowed bin but requires modules to use their allowed IBs as the bin chars 3 &amp; 4
                sbcConfig.TRCCounterCheck_AllowBin98xx_99xx = true; //Adds IB99/98 as an allowed bin for negative ports but requires modules to use their allowed IBs as the bin chars 3 &amp; 4. Enabled true 8 digit unique binning.
                sbcConfig.TRCCounterCheck_EDCTestsHaveCounter = LogLevel.Error;
                sbcConfig.TRCCounterCheck_InstanceNameMatchCounterOrSoftBin = LogLevel.Error;
                sbcConfig.TRCCounterCheck_CounterMatchSoftBin = LogLevel.Info;
                sbcConfig.TRCCounterCheck_E_withoutEDC = LogLevel.Error;
                sbcConfig.TRCCounterCheck_SampleRatePort = LogLevel.Error;

                sbcConfig.TRCCounterCheck_ModuleValidBins = LogLevel.Error; // Sets the error level for the below binning configurations

                sbcConfig.TRCCounterCheck_CheckUltraBinBins = true; //Quality. Ensure that any bins existing in the exclude section of the binner are purposefully there
                sbcConfig.TRCCounterCheck_UltraBinExcludeBins = LogLevel.Warn; //Sets the Loglevel for TRCCounterCheck_CheckUltraBinBins

                // bins exist in bdef file check, only enabled by default on exported TPs
                //sbcConfig.TRCCounterCheck_CheckBDefFBins = true;
                //sbcConfig.TRCCounterCheck_CheckBDefDBins = true;

                // Bin hierarchy from https://wiki.ith.intel.com/pages/viewpage.action?pageId=751928210#BinningAssignment-BadDieBinningHierarchy
                // Binning hierarchy is integral to TP flow and binning management.
                // Any deviations from the standard should be thoroughly reviewed and impacts to the bin management understood by a binning expert and the Sort WG chair
                // Client BinHierarchy:
                sbcConfig.BinHierarchy = "8,87,88,90,98,99,53,10,15,30,35,19,31,26,28,52,23,33,60,62,65,20,22,81,82,41,42,47,12,44,61,63,21,24,66,43,27,64,39,32,25,11,13,9,51,16,54,18,14,17,38,97,34,36,37,40,45,46,48,49,50,55,56,57,58,59,67,68,70,71,72,73,74,75,76,77,78,79,83,84,85,86,80,89,91,92,93,94,95,96,69,29,7";
                // other hierarcies are WIP (PCH/Server)
				sbcConfig.TRCCounterCheck_ModuleValidCounters = false;
				//sbcConfig.TRCCounterCheck_CounterMatchSoftBin = LogLevel.Caution;
                /******************************************************************************/
                // Negative ports IB [-1,-2] are not included in this list so generally do not include 99,98
                // It is recommended that no regex filter contains more than 5 allowed IBs if it can be helped. This is to ensure correct binning is used in all modules
                // A module cannot match more than one top level regex filter. Multiple subflow regex matches are still allowed.
                /******************************************************************************/

                // IO binning setup
                
                sbcConfig.addLimitConfig("MIO_", new List&lt;string&gt;() { "16", "32", "36", "51", "68" });
                sbcConfig.addLimitConfig("SIO_", new List&lt;string&gt;() { "68", "25", "75", "54", "09", "11", "13", "9" });
                

                
                sbcConfig.addLimitConfig("ARR_", new List&lt;string&gt;() { "20", "21", "33", "60", "61", "62", "63", "65" });
                sbcConfig.addLimitConfig("FUN_", new List&lt;string&gt;() { "23", "44", "45", "70", "85" });
                sbcConfig.addLimitConfig("SCN_", new List&lt;string&gt;() { "41", "42", "47", "76", "77", "78", "81", "82", "87" });
                

                // BASE TP binning setup
                sbcConfig.addLimitConfig("CLK_", new List&lt;string&gt;() { "28" });
                sbcConfig.addLimitConfig("DRT_", new List&lt;string&gt;() { "19", "35", "52", "88" });
                sbcConfig.addLimitConfig("(FUS_|TPI_FUSE)", new List&lt;string&gt;() { "31" });
                sbcConfig.addLimitConfig("PTH_", new List&lt;string&gt;() { "14", "18", "24", "27", "64", "97"});
                sbcConfig.addLimitConfig("TPI_ADTL", new List&lt;string&gt;() { "43", "94" });
                sbcConfig.addLimitConfig("TPI_BASE", new List&lt;string&gt;() { "5390", "69", "94","31"});
	            sbcConfig.addLimitConfig("TPI_BIN", new List&lt;string&gt;() { "26","49", "69", "94" });
	            sbcConfig.addLimitConfig("TPI_DFF", new List&lt;string&gt;() { "53" });
                sbcConfig.addLimitConfig("TPI_(EDM|VIPR)", new List&lt;string&gt;() { "10", "15", "30", "9915" });
                sbcConfig.addLimitConfig("TPI_HVQK", new List&lt;string&gt;() { "43","49","69", "9017", "94", "17" });
	            sbcConfig.addLimitConfig("TPI_(IDV|SMP|UPM|PROMISE)", new List&lt;string&gt;() { "7", "38", "07" });
                sbcConfig.addLimitConfig("TPI_(SIU|POWER)", new List&lt;string&gt;() { "19", "88" });
                sbcConfig.addLimitConfig("TPI_RECOVERY", new List&lt;string&gt;() { "49" });
                sbcConfig.addLimitConfig("TPI_VCC", new List&lt;string&gt;() { "8", "80", "87", "89", "08" });
	            sbcConfig.addLimitConfig("TPI_VCC", "(START|SDTSTART)", new List&lt;string&gt;() { "8","08", "87" });
	            sbcConfig.addLimitConfig("TPI_VCC", "(FINAL|SDTFINAL)", new List&lt;string&gt;() { "80", "89" });
				sbcConfig.addLimitConfig("TPI_AGG", new List&lt;string&gt;() { "86" });
                // Running the above setups
                TRCSuite.TRCSoftBinCounterChecks(sbcConfig);
            }
            catch (Exception verifyEX)
            {
                //Log any exceptions and Stop returning that log to the calling function Do not remove
                reply.LogException(verifyEX, new StackFrame(1).GetMethod().ReflectedType.Name);
                Console.WriteLine(string.Format("TORCH.Cake(0,0): error: Exception Caught - " + verifyEX));
            }
            //Return Data to calling Script Engine Do not Remove
            return reply;
        }

        public override ScriptReply ExecuteScript(ScriptReply reply)
        {
            //The Try/Catch/Finally blocks wraps your content, while it's not required as CAKE will handle all errors, it's your opportunity 
            //to Catch and handle errors in your script
            try
            {
                
            }
            catch (Exception executeEX)
            {
                //Log any exceptions and Stop returning that log to the calling function Do not remove
                reply.LogException(executeEX, new StackFrame(1).GetMethod().ReflectedType.Name);
                Console.WriteLine(string.Format("TORCH.Cake(0,0): error: Exception Caught - " + executeEX));
            }
            //Return Data to calling Script Engine Do not Remove
            return reply;
        }
    }
}
</Script>
</ScriptObject>
<ScriptObject>
  <Order>6</Order>
  <ScriptDisabled>0</ScriptDisabled>
  <ScriptLanguage>csharp</ScriptLanguage>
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

namespace Scripting
{
    public class TRCPortScreenFuseFile : ScriptMethodBase
    {

        [STAThread]
        static public void Main(string[] args)
        {
            //When Doing Debug Set to a location containing what you are debugging
            currentFolder = @"";

            //Main is called during debug in visual studio as the entry point to the script, it is not required in the final Script
            ScriptReply reply = new TRCPortScreenFuseFile //Update this to Match Script Name above for debug in VS
            {
                //Define any GlobalConfigurations using collection initializer here when running the script from Visual Studio
                //These Globals can be accessed in Verify or execute by calling GlobalConfig.GetValuebyKey("KEY","DefaultValue");
                //WARNING: Do Not Edit the following line or add additional lines before the closing line (They will be removed), change the Global Variables and Edit the script again to update
                GlobalConfig = new GlobalConfigs() { { @"por_tps", @"default" }, { @"TPCONFIG", @"default" }, { @"TPLFILE", @"default" }, { @"STPLFILE", @"default" }, { @"ENVFILE", @"default" }, { @"PLISTFILE", @"default" }, { @"SOCKETFILE", @"default" }, { @"TRCNAMINGXML", @"default" }, { @"TRCFLOWORDER", @"default" }, { @"MinVersion", @"1.3.4.919" }, { @"SOCKETSWITCH", @"default" }, { @"EXPORT", @"0" }, { @"USRVFILE", @"default" } }
            }.Run(true); //Call Script Verify and then Execute via the .Run Extension Method
        }

        //When the Hosting script pulls the description this is what it is pulling. This is required by the Scripting Interface ScriptMethodBase
        public override string Description { get { return "-:TorchTP:-Standard:1.0 TRCPortScreenFuseFile is used to verify that all defined exit ports exist on the test instance and no circular logic has been created"; } }

        //Get the Executing Folder from the Environment. This should be the Test Program Path and used in ExecuteScript and ExecuteVerify
        static string currentFolder = Environment.CurrentDirectory;

        public override ScriptReply ExecuteVerify(ScriptReply reply)
        {
            try
            {
                TRCScreenAndFuseFileConfig ScreenFuseConfig = new TRCScreenAndFuseFileConfig();
                ScreenFuseConfig.ShouldCheckFuseFile = true;
        
                TRCSuite.TRCPortScreenFuseFile(ScreenFuseConfig);
            }
            catch (Exception verifyEX)
            {
                //Log any exceptions and Stop returning that log to the calling function Do not remove
                reply.LogException(verifyEX, new StackFrame(1).GetMethod().ReflectedType.Name);
                Console.WriteLine(string.Format("TORCH.Cake(0,0): error: Exception Caught - " + verifyEX));
            }
            //Return Data to calling Script Engine Do not Remove
            return reply;
        }

        public override ScriptReply ExecuteScript(ScriptReply reply)
        {
            //The Try/Catch/Finally blocks wraps your content, while it's not required as CAKE will handle all errors, it's your opportunity 
            //to Catch and handle errors in your script
            try
            {
            }
            catch (Exception executeEX)
            {
                //Log any exceptions and Stop returning that log to the calling function Do not remove
                reply.LogException(executeEX, new StackFrame(1).GetMethod().ReflectedType.Name);
                Console.WriteLine(string.Format("TORCH.Cake(0,0): error: Exception Caught - " + executeEX));
            }
            //Return Data to calling Script Engine Do not Remove
            return reply;
        }
    }
}
</Script>
</ScriptObject>
<ScriptObject>
  <Order>7</Order>
  <ScriptDisabled>0</ScriptDisabled>
  <ScriptLanguage>csharp</ScriptLanguage>
  <Script>//css_dir C:\Program Files ((x86))\Cake;  /* Added automatically (please do not modify) */
//css_dir C:\Program Files\Cake;  /* Added automatically (please do not modify) */

/*
 * Change log
 * v1.0 - Initial version
 * v1.1 - Adding some additional, optional configurations &amp; added aleph check to make sure it's called in the ENV
 * v1.2 - Add PatternPatchLimitOverrides config
 */

using System;
using System.ComponentModel;
using System.Data;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using Cake.Scripting;
using Cake.Scripting.OTPL;
using System.Diagnostics;

namespace Scripting
{
    public class TRCFindLoadAllPLIST : ScriptMethodBase
    {

        [STAThread]
        static public void Main(string[] args)
        {
            //When Doing Debug Set to a location containing what you are debugging
            currentFolder = @"";

            //Main is called during debug in visual studio as the entry point to the script, it is not required in the final Script
            ScriptReply reply = new TRCFindLoadAllPLIST //Update this to Match Script Name above for debug in VS
            {
                //Define any GlobalConfigurations using collection initializer here when running the script from Visual Studio
                //These Globals can be accessed in Verify or execute by calling GlobalConfig.GetValuebyKey("KEY","DefaultValue");
                //WARNING: Do Not Edit the following line or add additional lines before the closing line (They will be removed), change the Global Variables and Edit the script again to update
                GlobalConfig = new GlobalConfigs() { { @"por_tps", @"default" }, { @"TPLFILE", @"default" }, { @"STPLFILE", @"default" }, { @"ENVFILE", @"default" }, { @"PLISTFILE", @"default" }, { @"SOCKETFILE", @"default" }, { @"TRCNAMINGXML", @"default" }, { @"TRCFLOWORDER", @"default" }, { @"MinVersion", @"1.3.4.966" }, { @"Socket", @"trcrunner" }, { @"SOCKETSWITCH", @"default" }, { @"EXPORT", @"0" } }
            }.Run(true); //Call Script Verify and then Execute via the .Run Extension Method
        }

        //When the Hosting script pulls the description this is what it is pulling. This is required by the Scripting Interface ScriptMethodBase
        public override string Description { get { return "-:TorchTP:-Standard:1.2 TRCFindLoadAllPLISTs is used to verify all plists called within the TP exist and are accessable"; } }

        //Get the Executing Folder from the Environment. This should be the Test Program Path and used in ExecuteScript and ExecuteVerify
        static string currentFolder = Environment.CurrentDirectory;

        public override ScriptReply ExecuteVerify(ScriptReply reply)
        {
            try
            {
                TRCFindLoadAllPLISTConfig config = new TRCFindLoadAllPLISTConfig();

                // Filter unnecessary paths from the plist looks search. Ex. class patterns, separate products, etc. If this feature is enabled, must also enable the RemovePatternPaths function on TPExport. https://wiki.ith.intel.com/x/XYTZuw
                //config.PathFilter = new Regex(@"(hdmxpats|lnl|1227)", RegexOptions.Compiled); 

                //ErrorIfPatternIsNotLockedLogLevel - errors if the pattern is not locked, warn by default, error if it's a torch exported TP
                //config.ErrorIfPatternIsNotLockedLogLevel = LogLevel.Caution;

                //MConfigRevNotInEnvFile - Checks if the mconfig specified does not exist in HDST_PAT_PATH. Also checks that the mconfig pattern paths match the case specified in the ENV file (info for TRCRunner, Error otherwise)
                config.MConfigRevNotInEnvFile = LogLevel.Error;

                //MConfigAlephFile - Checks that the mconfig aleph files exist in the folder
                config.MConfigAlephFile = LogLevel.Error;

                //CheckPlistPrePostRef - Checks that plists in the mtpl file are being loaded, and that(PreBurstPList | PostBurstPList | PrePList | PostPList) calls in the plist are being called
                //config.CheckPlistPrePostRef = true;

                //NumberofPliststoLoadSerially - sets the default number of patterns to load serially before attempting to parallel load the remaining plists default is 5
                //config.NumberofPliststoLoadSerially = 5;

                //CheckPatModify - checks to make sure only 1 path is specified for *_PATMODIFY_PATH vars - Default is true
                //config.CheckPatModify = false;

                // adds (caution, error) limits for all patterns (or override the limit for a specific module) default limits are 30(Caution), 99(error) this limit is the more agressive limit we hope to achieve for most products 
                //config.PatternPatchLimitOverrides[TRCFindLoadAllPLISTConfig.PatternPatchDefault] = new Tuple&lt;int, int&gt;(30, 99); //Do not uncomment unless you want to change the defaults for all contents
                //Module limits override global limits so they can be set to align a special module need
                //config.PatternPatchLimitOverrides.Add("MmioDdr", new Tuple&lt;int, int&gt;(50, 99));

                TRCSuite.TRCFindLoadAllPLISTs(config);
            }
            catch (Exception verifyEX)
            {
                //Log any exceptions and Stop returning that log to the calling function Do not remove
                reply.LogException(verifyEX, new StackFrame(1).GetMethod().ReflectedType.Name);
                Console.WriteLine(string.Format("TORCH.Cake(0,0): error: Exception Caught - " + verifyEX));
            }
            //Return Data to calling Script Engine Do not Remove
            return reply;
        }

        public override ScriptReply ExecuteScript(ScriptReply reply)
        {
            //The Try/Catch/Finally blocks wraps your content, while it's not required as CAKE will handle all errors, it's your opportunity 
            //to Catch and handle errors in your script
            try
            {
            }
            catch (Exception executeEX)
            {
                //Log any exceptions and Stop returning that log to the calling function Do not remove
                reply.LogException(executeEX, new StackFrame(1).GetMethod().ReflectedType.Name);
                Console.WriteLine(string.Format("TORCH.Cake(0,0): error: Exception Caught - " + executeEX));
            }
            //Return Data to calling Script Engine Do not Remove
            return reply;
        }
    }
}

</Script>
</ScriptObject>
<ScriptObject>
  <Order>8</Order>
  <ScriptDisabled>0</ScriptDisabled>
  <ScriptLanguage>csharp</ScriptLanguage>
  <Script>//css_dir C:\Program Files ((x86))\Cake;  /* Added automatically (please do not modify) */
//css_dir C:\Program Files\Cake;  /* Added automatically (please do not modify) */

/*
 * Change log
 * v1.0 - Initial Version
 * v1.1 - Add Bin69 should use Prime Binning methods (not screentest)
 */

using System;
using System.ComponentModel;
using System.Data;
using System.Runtime.CompilerServices;
using System.Text;
using Cake.Scripting;
using Cake.Scripting.OTPL;
using System.Diagnostics;
using System.IO;

namespace Scripting
{
    public class TRCFlowOrder : ScriptMethodBase
    {

        [STAThread]
        static public void Main(string[] args)
        {
            //When Doing Debug Set to a location containing what you are debugging
            currentFolder = @"";

            //Main is called during debug in visual studio as the entry point to the script, it is not required in the final Script
            ScriptReply reply = new TRCFlowOrder //Update this to Match Script Name above for debug in VS
            {
                //Define any GlobalConfigurations using collection initializer here when running the script from Visual Studio
                //These Globals can be accessed in Verify or execute by calling GlobalConfig.GetValuebyKey("KEY","DefaultValue");
                //WARNING: Do Not Edit the following line or add additional lines before the closing line (They will be removed), change the Global Variables and Edit the script again to update
                GlobalConfig = new GlobalConfigs() { { @"por_tps", @"default" }, { @"TPLFILE", @"default" }, { @"STPLFILE", @"default" }, { @"ENVFILE", @"default" }, { @"PLISTFILE", @"default" }, { @"SOCKETFILE", @"default" }, { @"TRCNAMINGXML", @"default" }, { @"TRCFLOWORDER", @"default" }, { @"MinVersion", @"1.3.4.966" }, { @"Socket", @"trcrunner" }, { @"SOCKETSWITCH", @"default" }, { @"EXPORT", @"0" } }
            }.Run(true); //Call Script Verify and then Execute via the .Run Extension Method
        }

        //When the Hosting script pulls the description this is what it is pulling. This is required by the Scripting Interface ScriptMethodBase
        public override string Description { get { return "-:TorchTP:-Standard:1.1 TRCFlowOrder is used to verify the TP has all necessary modules &amp; subflows in the correct order"; } }

        //Get the Executing Folder from the Environment. This should be the Test Program Path and used in ExecuteScript and ExecuteVerify
        static string currentFolder = Environment.CurrentDirectory;

        public override ScriptReply ExecuteVerify(ScriptReply reply)
        {
            try
            {
                TRCFlowOrderConfig config = new TRCFlowOrderConfig();
                config.TRCFlowFile = Path.Combine(currentFolder, GlobalConfig.GetValuebyKey("TRCFLOWORDER"));
                config.TRCFlowOrder_Bin69_ScreenTest = false; //True only for legacy products, false means cannot use ScreenTest for the BEGIN flow b69. Default is True checkproducts pre QS should move use SortCheckPoint
                TRCSuite.TRCFlowOrder(config);
            }
            catch (Exception verifyEX)
            {
                //Log any exceptions and Stop returning that log to the calling function Do not remove
                reply.LogException(verifyEX, new StackFrame(1).GetMethod().ReflectedType.Name);
                Console.WriteLine(string.Format("TORCH.Cake(0,0): error: Exception Caught - " + verifyEX));
            }
            //Return Data to calling Script Engine Do not Remove
            return reply;
        }

        public override ScriptReply ExecuteScript(ScriptReply reply)
        {
            //The Try/Catch/Finally blocks wraps your content, while it's not required as CAKE will handle all errors, it's your opportunity 
            //to Catch and handle errors in your script
            try
            {
            }
            catch (Exception executeEX)
            {
                //Log any exceptions and Stop returning that log to the calling function Do not remove
                reply.LogException(executeEX, new StackFrame(1).GetMethod().ReflectedType.Name);
                Console.WriteLine(string.Format("TORCH.Cake(0,0): error: Exception Caught - " + executeEX));
            }
            //Return Data to calling Script Engine Do not Remove
            return reply;
        }
    }
}
</Script>
</ScriptObject>
<ScriptObject>
  <Order>9</Order>
  <ScriptDisabled>0</ScriptDisabled>
  <ScriptLanguage>csharp</ScriptLanguage>
  <Script>//css_dir C:\Program Files ((x86))\Cake;  /* Added automatically (please do not modify) */
//css_dir C:\Program Files\Cake;  /* Added automatically (please do not modify) */

/*
 * Change Log
 * v1.0 - Initial Release
 * v1.1 - add InitGSDSHVQKScreenTest input
 */

using System;
using System.ComponentModel;
using System.Data;
using System.Runtime.CompilerServices;
using System.Text;
using Cake.Scripting;
using Cake.Scripting.OTPL;
using System.Diagnostics;
using System.IO;

namespace Scripting
{
    public class TRCHVQK : ScriptMethodBase
    {

        [STAThread]
        static public void Main(string[] args)
        {
            //When Doing Debug Set to a location containing what you are debugging
            currentFolder = @"";

            //Main is called during debug in visual studio as the entry point to the script, it is not required in the final Script
            ScriptReply reply = new TRCHVQK //Update this to Match Script Name above for debug in VS
            {
                //Define any GlobalConfigurations using collection initializer here when running the script from Visual Studio
                //These Globals can be accessed in Verify or execute by calling GlobalConfig.GetValuebyKey("KEY","DefaultValue");
                //WARNING: Do Not Edit the following line or add additional lines before the closing line (They will be removed), change the Global Variables and Edit the script again to update
                GlobalConfig = new GlobalConfigs() { { @"MinVersion", @"1.3.4.966" }, { @"TPCONFIG", @"default" }, { @"TPLFILE", @"default" }, { @"STPLFILE", @"default" }, { @"ENVFILE", @"default" }, { @"PLISTFILE", @"default" }, { @"SOCKETFILE", @"default" }, { @"SOCKETSWITCH", @"default" }, { @"TRCNAMINGXML", @"default" }, { @"TRCFLOWORDER", @"default" }, { @"EXPORT", @"0" }, { @"Product", @"defa" }, { @"Socket", @"trcrunner" }, { @"por_tps", @"default" } }
            }.Run(true); //Call Script Verify and then Execute via the .Run Extension Method
        }

        //When the Hosting script pulls the description this is what it is pulling. This is required by the Scripting Interface ScriptMethodBase
        public override string Description { get { return "-:TorchTP:-Standard:1.1 TRCHVQK used to verify b26 binning, Pre/Post equivalency setup, no recovery in POST, etc."; } }

        //Get the Executing Folder from the Environment. This should be the Test Program Path and used in ExecuteScript and ExecuteVerify
        static string currentFolder = Environment.CurrentDirectory;

        public override ScriptReply ExecuteVerify(ScriptReply reply)
        {
            try
            {
                TRCHVQKConfig HVQKconfig = new TRCHVQKConfig();

                //The test that is checking recovery strings after POSTHVQK runs (to make sure no downSKUs happen during POSTHVQK)
                //Can also set for SDT TPs, check is skipped if no POSTHVQK flow exists
                //HVQKconfig.TRCHVQK_PostHVQKRecoveryScreenTest = "TPI_RECOVERY::CTRL_X_SCREEN_K_POSTHVQK_X_X_X_X_MATCH_SKU"; 
                
                //If no recovery use the below line and comment out the line above
                //HVQKconfig.TRCHVQK_PostHVQKRecoveryScreenTest = TRCHVQKConfig.TRCHVQK_PostHVQKRecoveryOverride; // sets CAKE_EXCLUDE_NORECOVERYTEST
                
                //Test instances that don't have an equivalent PRE test get added here (with scrutiny)
                //HVQKconfig.TRCHVQK_IgnoreTestEquivilance.Add("ARR_ATOM_CXX::CTRL_X_UF_E_POSTHVQK_X_X_X_X_SETVMINGB");
                        
                //Infra tests that set a b90 if they fail go here. These tests are allowed because a failure does not mean the unit failed after STRESS but that the SW failed:
                //HVQKconfig.TRCHVQK_IgnorePostB26CheckTests.Add("CTRL_X_DIERECOVERY_K_POSTHVQK_X_X_X_X_TRACKERTOCORE");
                //HVQKconfig.TRCHVQK_IgnorePostB26CheckTests.Add("CTRL_X_DIERECOVERY_K_POSTHVQK_X_X_X_X_TRACKERTOSLICE");
                HVQKconfig.TRCHVQK_IgnorePostB26CheckTests.Add("CTRL_X_UB_K_FINAL_X_X_X_X_HVQKFAILURE");
                HVQKconfig.TRCHVQK_IgnorePostB26CheckTests.Add("CTRL_X_UB_K_FINAL_X_X_X_X_STRESSINDUCEDFAILURE");
                HVQKconfig.TRCHVQK_IgnorePostB26CheckTests.Add("CTRL_X_BINTRACE_K_POSTHVQK_X_X_X_X_START");
                HVQKconfig.TRCHVQK_IgnorePostB26CheckTests.Add("CTRL_X_BINTRACE_K_POSTHVQK_X_X_X_X_STOP");
                HVQKconfig.TRCHVQK_IgnorePostB26CheckTests.Add("CTRL_X_UB_K_FINAL_X_X_X_X_GOODBIN1");
                HVQKconfig.TRCHVQK_IgnorePostB26CheckTests.Add("CTRL_X_UB_K_FINAL_X_X_X_X_GOODBIN2");
                HVQKconfig.TRCHVQK_IgnorePostB26CheckTests.Add("CTRL_X_UB_K_FINAL_X_X_X_X_GOODBIN3");
                HVQKconfig.TRCHVQK_IgnorePostB26CheckTests.Add("CTRL_X_UB_K_FINAL_X_X_X_X_GOODBIN4");
                HVQKconfig.TRCHVQK_IgnorePostB26CheckTests.Add("CTRL_X_UB_K_FINAL_X_X_X_X_GOODBIN5");
                HVQKconfig.TRCHVQK_IgnorePostB26CheckTests.Add("CTRL_X_UB_K_FINAL_X_X_X_X_GOODBIN6");
				HVQKconfig.TRCHVQK_IgnorePostB26CheckTests.Add("CTRL_X_UB_K_FAILFLOW_X_X_X_X_PRINT_BIN");				
                HVQKconfig.TRCHVQK_IgnorePostB26CheckTests.Add("CTRL_X_SCREEN_K_BIN_X_X_X_X_BIN26KILL_SPLIT") ;
                HVQKconfig.TRCHVQK_IgnoreTestEquivilance.Add("STUCKAT_RENDER_GFXSB_K_POSTHVQK_BIBO_GT_NOM_LFM_TK3") ;
                HVQKconfig.TRCHVQK_IgnoreTestEquivilance.Add("CTRL_X_GFXAGG_K_POSTHVQK_X_X_X_X_EVALUATE") ;
                HVQKconfig.TRCHVQK_IgnoreTestEquivilance.Add("SSA_ALL_GFXSB_K_POSTHVQK_TITO_SA_NOM_LFM") ;
                HVQKconfig.TRCHVQK_IgnoreTestEquivilance.Add("LSA_ALL_GFXSB_K_POSTHVQK_TITO_SA_NOM_LFM") ;
                HVQKconfig.TRCHVQK_IgnoreTestEquivilance.Add("RAM_RENDER_GFXSB_K_POSTHVQK_TITO_GT_NOM_LFM") ;
                HVQKconfig.TRCHVQK_IgnoreTestEquivilance.Add("RAM_MEDIA_GFXSB_K_POSTHVQK_TITO_GT_NOM_LFM") ;
                HVQKconfig.TRCHVQK_IgnoreTestEquivilance.Add("CTRL_X_GFXAGG_K_POSTHVQK_X_X_X_X_DE_EVALUATE") ;
                HVQKconfig.TRCHVQK_IgnoreTestEquivilance.Add("STUCKAT_ALL_GFXSB_K_POSTHVQK_BIBO_SA_NOM_LFM_TK3_80FG") ;
                HVQKconfig.TRCHVQK_IgnoreTestEquivilance.Add("CTRL_X_GFXAGG_K_POSTHVQK_X_X_X_X_GT_EVALUATE") ;
                HVQKconfig.TRCHVQK_IgnoreTestEquivilance.Add("STUCKAT_MEDIA_GFXSB_K_POSTHVQK_BIBO_GT_NOM_LFM_TK3") ;
                HVQKconfig.TRCHVQK_PostHVQKRecoveryScreenTest = "TPI_AGG::CTRL_X_SCREEN_K_POSTHVQK_X_X_X_X_MATCH_SKU";
				//HVQKconfig.TRCHVQK_InitGSDSHVQKScreenTest = "TPI_HVQK::CTRL_X_SCREEN_K_START_X_X_X_X_HVQKGSDSINIT";
                TRCSuite.TRCHVQK(HVQKconfig);
            }
            catch (Exception verifyEX)
            {
                //Log any exceptions and Stop returning that log to the calling function Do not remove
                reply.LogException(verifyEX, new StackFrame(1).GetMethod().ReflectedType.Name);
                Console.WriteLine(string.Format("TORCH.Cake(0,0): error: Exception Caught - " + verifyEX));
            }
            //Return Data to calling Script Engine Do not Remove
            return reply;
        }

        public override ScriptReply ExecuteScript(ScriptReply reply)
        {
            //The Try/Catch/Finally blocks wraps your content, while it's not required as CAKE will handle all errors, it's your opportunity 
            //to Catch and handle errors in your script
            try
            {
            }
            catch (Exception executeEX)
            {
                //Log any exceptions and Stop returning that log to the calling function Do not remove
                reply.LogException(executeEX, new StackFrame(1).GetMethod().ReflectedType.Name);
                Console.WriteLine(string.Format("TORCH.Cake(0,0): error: Exception Caught - " + executeEX));
            }
            //Return Data to calling Script Engine Do not Remove
            return reply;
        }
    }
}
</Script>
</ScriptObject>
<ScriptObject>
  <Order>10</Order>
  <ScriptDisabled>0</ScriptDisabled>
  <ScriptLanguage>csharp</ScriptLanguage>
  <Script>//css_dir C:\Program Files ((x86))\Cake;  /* Added automatically (please do not modify) */
//css_dir C:\Program Files\Cake;  /* Added automatically (please do not modify) */

/*
 * Change Log
 * v1.0 - Initial Release
 * v1.1 - Add CAKE_EXCLUDE requires a reason LogLevel
 * v1.2 - add TRCGeneral_PinCaseLogLevel
 */

using System;
using System.ComponentModel;
using System.Data;
using System.Runtime.CompilerServices;
using System.Text;
using Cake.Scripting;
using Cake.Scripting.OTPL;
using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;

namespace Scripting
{
    public class TRCGeneral : ScriptMethodBase
    {

        [STAThread]
        static public void Main(string[] args)
        {
            //When Doing Debug Set to a location containing what you are debugging
            currentFolder = @"";

            //Main is called during debug in visual studio as the entry point to the script, it is not required in the final Script
            ScriptReply reply = new TRCGeneral //Update this to Match Script Name above for debug in VS
            {
                //Define any GlobalConfigurations using collection initializer here when running the script from Visual Studio
                //These Globals can be accessed in Verify or execute by calling GlobalConfig.GetValuebyKey("KEY","DefaultValue");
                //WARNING: Do Not Edit the following line or add additional lines before the closing line (They will be removed), change the Global Variables and Edit the script again to update
                GlobalConfig = new GlobalConfigs() { { @"por_tps", @"default" }, { @"TPLFILE", @"default" }, { @"STPLFILE", @"default" }, { @"ENVFILE", @"default" }, { @"PLISTFILE", @"default" }, { @"SOCKETFILE", @"default" }, { @"TRCNAMINGXML", @"default" }, { @"TRCFLOWORDER", @"default" }, { @"MinVersion", @"1.3.4.966" }, { @"Socket", @"trcrunner" }, { @"SOCKETSWITCH", @"default" }, { @"EXPORT", @"0" } }
            }.Run(true); //Call Script Verify and then Execute via the .Run Extension Method
        }

        //When the Hosting script pulls the description this is what it is pulling. This is required by the Scripting Interface ScriptMethodBase
        public override string Description { get { return "-:TorchTP:-Standard:1.2 TRCGeneral performs various general checks within the TP. See https://wiki.ith.intel.com/x/yA2YZ"; } }

        //Get the Executing Folder from the Environment. This should be the Test Program Path and used in ExecuteScript and ExecuteVerify
        static string currentFolder = Environment.CurrentDirectory;

        public override ScriptReply ExecuteVerify(ScriptReply reply)
        {
            try
            {
                TRCGeneralConfig generalConfig = new TRCGeneralConfig();
                generalConfig.TRCGeneral_DebugMode = LogLevel.Error;
                generalConfig.TRCGeneral_IgnoreAlarm = LogLevel.Caution; //LogLevel.Warn;
                generalConfig.TRCGeneral_Resolution = LogLevel.Caution; //LogLevel.Warn;
                //generalConfig.TRCGeneral_Profile = LogLevel.Error;
                //generalConfig.TRCGeneral_DatalogMode = LogLevel.Error;
                generalConfig.TRCGeneral_CakeExcludeLogLevel = LogLevel.Caution; // should have a reason for CAKE_EXCLUDES
                //checks pin case log level, BKM is to have pin groups be lowercase, pin names be uppercase
                generalConfig.TRCGeneral_PinCaseLogLevel = LogLevel.Caution;

                // Skip tests that might have an abnormal search resolution. Don't skip things that are expected to follow the standard!
                //generalConfig.TRCGeneral_ResolutionSkip.Add(new Regex(@"^PTH_\w*::\w+DLVR\w*", RegexOptions.Compiled));
				generalConfig.TRCGeneral_DebugModeSkip.Add(new Regex(@"TPI_ADTL::CTRL_X_UF_[EK]_[A-Z]+_X_X_X_X_[A-Z_]+$", RegexOptions.Compiled));
				generalConfig.TRCGeneral_DebugModeSkip.Add(new Regex(@"TPI_BASE::(CTRL|DFFX)_X_(UF|ITUFF|BKGND)_[EK]_[A-Z]+_X_X_X_X_[A-Z_0-9]+$", RegexOptions.Compiled));
				generalConfig.TRCGeneral_DebugModeSkip.Add(new Regex(@"TPI_VCC::CONT_VCC[A-Z0-9]+_DC_E_START_X_X_X_X_CHAR_[A-Z]+$", RegexOptions.Compiled));
				generalConfig.TRCGeneral_DebugModeSkip.Add(new Regex(@"TPI_HVQK::CTRL_X_UF_K_(START|END)_X_X_X_X_HVQKTOKENS(LOG|INIT)_SPEX$", RegexOptions.Compiled));
				generalConfig.TRCGeneral_DebugModeSkip.Add(new Regex(@"TPI_BIN::CTRL_X_SAMPLE_E_INIT_X_X_X_X_[A-Z]+$", RegexOptions.Compiled));
                generalConfig.TRCGeneral_DebugModeSkip.Add(new Regex(@"TPI_VCC\w*::CONT\w+(SDT)?START\w+CHARACTERIZATION\w*", RegexOptions.Compiled));
                generalConfig.TRCGeneral_DebugModeSkip.Add(new Regex(@"TPI_BASE\w*::CTRL_XIU_X_K_INIT\w+TDR\w*", RegexOptions.Compiled));

                generalConfig.TRCGeneral_IgnoreAlarmSkip.Add(new Regex(@"TPI_BIN\w*::CTRL_\w+_X_K_(SDT)?FINAL_X_X_X_X_(STOP|PWRDWN)", RegexOptions.Compiled));
                generalConfig.TRCGeneral_IgnoreAlarmSkip.Add(new Regex(@"TPI_VCC\w*::SURGE_LCHC_DC\w*", RegexOptions.Compiled));
                generalConfig.TRCGeneral_IgnoreAlarmSkip.Add(new Regex(@"TPI_VCC\w*::CONT\w+(SDT)?START\w+CHARACTERIZATION\w*", RegexOptions.Compiled));
                generalConfig.TRCGeneral_IgnoreAlarmSkip.Add(new Regex(@"TPI_VCC\w*::CONT_X_PWRDWN\w*", RegexOptions.Compiled));
                generalConfig.TRCGeneral_IgnoreAlarmSkip.Add(new Regex(@"TPI_SIUP\w*::CTRL_X_PWRDWN\w*", RegexOptions.Compiled));
                generalConfig.TRCGeneral_IgnoreAlarmSkip.Add(new Regex(@"PTH_POWER\w*::CTRL_X_PWRDWN\w*", RegexOptions.Compiled));
                generalConfig.TRCGeneral_IgnoreAlarmSkip.Add(new Regex(@"TPI_POWERSEQ\w*::CTRL_X_PWRDWN\w*", RegexOptions.Compiled));
                generalConfig.TRCGeneral_IgnoreAlarmSkip.Add(new Regex(@"PTH_ODI\w*::CTRL_X_PWRDWN\w*", RegexOptions.Compiled));

                TRCSuite.TRCGeneral(generalConfig);

                //Verifies the blankie MV config files are setup correctly else blankie falls over. https://wiki.ith.intel.com/x/cowkr 
                TpExportTools export = new TpExportTools(ref reply, new TpExportToolsConfig(), currentFolder);
                export.CheckBlankieMVTemplates();
            }
            catch (Exception verifyEX)
            {
                //Log any exceptions and Stop returning that log to the calling function Do not remove
                reply.LogException(verifyEX, new StackFrame(1).GetMethod().ReflectedType.Name);
                Console.WriteLine(string.Format("TORCH.Cake(0,0): error: Exception Caught - " + verifyEX));
            }
            //Return Data to calling Script Engine Do not Remove
            return reply;
        }

        public override ScriptReply ExecuteScript(ScriptReply reply)
        {
            //The Try/Catch/Finally blocks wraps your content, while it's not required as CAKE will handle all errors, it's your opportunity 
            //to Catch and handle errors in your script
            try
            {
            }
            catch (Exception executeEX)
            {
                //Log any exceptions and Stop returning that log to the calling function Do not remove
                reply.LogException(executeEX, new StackFrame(1).GetMethod().ReflectedType.Name);
                Console.WriteLine(string.Format("TORCH.Cake(0,0): error: Exception Caught - " + executeEX));
            }
            //Return Data to calling Script Engine Do not Remove
            return reply;
        }
    }
}
</Script>
</ScriptObject>
<ScriptObject>
  <Order>11</Order>
  <ScriptDisabled>0</ScriptDisabled>
  <ScriptLanguage>csharp</ScriptLanguage>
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

namespace Scripting
{
    public class TRCVipr : ScriptMethodBase
    {

        [STAThread]
        static public void Main(string[] args)
        {
            //When Doing Debug Set to a location containing what you are debugging
            currentFolder = @"";

            //Main is called during debug in visual studio as the entry point to the script, it is not required in the final Script
            ScriptReply reply = new TRCVipr //Update this to Match Script Name above for debug in VS
            {
                //Define any GlobalConfigurations using collection initializer here when running the script from Visual Studio
                //These Globals can be accessed in Verify or execute by calling GlobalConfig.GetValuebyKey("KEY","DefaultValue");
                //WARNING: Do Not Edit the following line or add additional lines before the closing line (They will be removed), change the Global Variables and Edit the script again to update
                GlobalConfig = new GlobalConfigs() { { @"por_tps", @"default" }, { @"TPCONFIG", @"default" }, { @"TPLFILE", @"default" }, { @"STPLFILE", @"default" }, { @"ENVFILE", @"default" }, { @"PLISTFILE", @"default" }, { @"SOCKETFILE", @"default" }, { @"TRCNAMINGXML", @"default" }, { @"TRCFLOWORDER", @"default" }, { @"MinVersion", @"1.3.4.919" }, { @"SOCKETSWITCH", @"default" }, { @"EXPORT", @"0" }, { @"USRVFILE", @"default" } }
            }.Run(true); //Call Script Verify and then Execute via the .Run Extension Method
        }

        //When the Hosting script pulls the description this is what it is pulling. This is required by the Scripting Interface ScriptMethodBase
        public override string Description { get { return "-:TorchTP:-Standard:1.0 TRCVipr checks the naming convention for the SIU referenced in the test program"; } }

        //Get the Executing Folder from the Environment. This should be the Test Program Path and used in ExecuteScript and ExecuteVerify
        static string currentFolder = Environment.CurrentDirectory;

        public override ScriptReply ExecuteVerify(ScriptReply reply)
        {
            try
            {
                TRCViperConfig config = new TRCViperConfig();
                config.ViprFile = @"Modules\TPI_VIPR\InputFiles\vipr.json";
                config.CheckAllCharacters = true; //False means check first 4 characters for VIPR name in Prime, default is true and checks all 6 to 10 characters in the regex
                //config.ViprLogLevel = LogLevel.Error; //Changes the TRC log level. Default is error
                TRCSuite.TRCVipr(config);
            }
            catch (Exception verifyEX)
            {
                //Log any exceptions and Stop returning that log to the calling function Do not remove
                reply.LogException(verifyEX, new StackFrame(1).GetMethod().ReflectedType.Name);
                Console.WriteLine(string.Format("TORCH.Cake(0,0): error: Exception Caught - " + verifyEX));
            }
            //Return Data to calling Script Engine Do not Remove
            return reply;
        }

        public override ScriptReply ExecuteScript(ScriptReply reply)
        {
            try
            {
            }
            catch (Exception executeEX)
            {
                //Log any exceptions and Stop returning that log to the calling function Do not remove
                reply.LogException(executeEX, new StackFrame(1).GetMethod().ReflectedType.Name);
                Console.WriteLine(string.Format("TORCH.Cake(0,0): error: Exception Caught - " + executeEX));
            }
            //Return Data to calling Script Engine Do not Remove
            return reply;
        }
    }
}
</Script>
</ScriptObject>
<ScriptObject>
  <Order>12</Order>
  <ScriptDisabled>0</ScriptDisabled>
  <ScriptLanguage>csharp</ScriptLanguage>
  <Script>//css_dir C:\Program Files ((x86))\Cake;  /* Added automatically (please do not modify) */
//css_dir C:\Program Files\Cake;  /* Added automatically (please do not modify) */

/*
 * Change log
 * v1.0 - Initial Version
 * v1.1 - ww15'25 - removed RequiredDffTokens, use AddRequiredToken or RemoveRequiredToken
 */

using System;
using System.ComponentModel;
using System.Data;
using System.Runtime.CompilerServices;
using System.Text;
using Cake.Scripting;
using Cake.Scripting.OTPL;
using System.Diagnostics;
using System.Collections.Generic;

namespace Scripting
{
    public class TRCDFF : ScriptMethodBase
    {

        [STAThread]
        static public void Main(string[] args)
        {
            //When Doing Debug Set to a location containing what you are debugging
            currentFolder = @"";

            //Main is called during debug in visual studio as the entry point to the script, it is not required in the final Script
            ScriptReply reply = new TRCDFF //Update this to Match Script Name above for debug in VS
            {
                //Define any GlobalConfigurations using collection initializer here when running the script from Visual Studio
                //These Globals can be accessed in Verify or execute by calling GlobalConfig.GetValuebyKey("KEY","DefaultValue");
                //WARNING: Do Not Edit the following line or add additional lines before the closing line (They will be removed), change the Global Variables and Edit the script again to update
                GlobalConfig = new GlobalConfigs() { { @"por_tps", @"default" }, { @"TPCONFIG", @"default" }, { @"TPLFILE", @"default" }, { @"STPLFILE", @"default" }, { @"ENVFILE", @"default" }, { @"PLISTFILE", @"default" }, { @"SOCKETFILE", @"default" }, { @"TRCNAMINGXML", @"default" }, { @"TRCFLOWORDER", @"default" }, { @"MinVersion", @"1.3.4.919" }, { @"SOCKETSWITCH", @"default" }, { @"EXPORT", @"0" }, { @"USRVFILE", @"default" } }
            }.Run(true); //Call Script Verify and then Execute via the .Run Extension Method
        }

        //When the Hosting script pulls the description this is what it is pulling. This is required by the Scripting Interface ScriptMethodBase
        public override string Description { get { return "-:TorchTP:-Standard:1.1 TRCDFF is to make sure MTL DFF inputs are not invalid and cause issues for test programs later in the flow"; } }

        //Get the Executing Folder from the Environment. This should be the Test Program Path and used in ExecuteScript and ExecuteVerify
        static string currentFolder = Environment.CurrentDirectory;

        public override ScriptReply ExecuteVerify(ScriptReply reply)
        {
            try
            {
                TRCDFFConfig dffConfig = new TRCDFFConfig();
                //Optional - do not add unless the sort spec for minimum tokens changes
                //dffConfig.RequiredDffTokens - "ULT", "TPREV", "SORTK"
                //dffConfig.AddRequiredToken(new List&lt;string&gt;() { "ABC" }); //add a product specific token
                //dffConfig.RemoveRequiredToken(new List&lt;string&gt;() { "ABC", "DEF" }); //remove a required token
                TRCSuite.TRCDFF(dffConfig);
            }
            catch (Exception verifyEX)
            {
                //Log any exceptions and Stop returning that log to the calling function Do not remove
                reply.LogException(verifyEX, new StackFrame(1).GetMethod().ReflectedType.Name);
                Console.WriteLine(string.Format("TORCH.Cake(0,0): error: Exception Caught - " + verifyEX));
            }
            //Return Data to calling Script Engine Do not Remove
            return reply;
        }

        public override ScriptReply ExecuteScript(ScriptReply reply)
        {
            //The Try/Catch/Finally blocks wraps your content, while it's not required as CAKE will handle all errors, it's your opportunity 
            //to Catch and handle errors in your script
            try
            {
            }
            catch (Exception executeEX)
            {
                //Log any exceptions and Stop returning that log to the calling function Do not remove
                reply.LogException(executeEX, new StackFrame(1).GetMethod().ReflectedType.Name);
                Console.WriteLine(string.Format("TORCH.Cake(0,0): error: Exception Caught - " + executeEX));
            }
            //Return Data to calling Script Engine Do not Remove
            return reply;
        }
    }
}
</Script>
</ScriptObject>
<ScriptObject>
  <Order>13</Order>
  <ScriptDisabled>0</ScriptDisabled>
  <ScriptLanguage>csharp</ScriptLanguage>
  <Script>//css_dir C:\Program Files ((x86))\Cake;  /* Added automatically (please do not modify) */
//css_dir C:\Program Files\Cake;  /* Added automatically (please do not modify) */

/*
 * Change log
 * v1.0 - Initial Version
 * v1.1 - ww13'25 - disable VerifyGsdsFromXmlAreDefinedInTpl_LogLevel
 */

using System;
using System.ComponentModel;
using System.Data;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using Cake.Scripting;
using Cake.Scripting.OTPL;
using System.Diagnostics;

namespace Scripting
{
    public class TRCVADTL : ScriptMethodBase
    {

        [STAThread]
        static public void Main(string[] args)
        {
            //When Doing Debug Set to a location containing what you are debugging
            currentFolder = @"";

            //Main is called during debug in visual studio as the entry point to the script, it is not required in the final Script
            ScriptReply reply = new TRCVADTL //Update this to Match Script Name above for debug in VS
            {
                //Define any GlobalConfigurations using collection initializer here when running the script from Visual Studio
                //These Globals can be accessed in Verify or execute by calling GlobalConfig.GetValuebyKey("KEY","DefaultValue");
                //WARNING: Do Not Edit the following line or add additional lines before the closing line (They will be removed), change the Global Variables and Edit the script again to update
                GlobalConfig = new GlobalConfigs() { { @"por_tps", @"default" }, { @"TPLFILE", @"default" }, { @"STPLFILE", @"default" }, { @"ENVFILE", @"default" }, { @"PLISTFILE", @"default" }, { @"SOCKETFILE", @"default" }, { @"TRCNAMINGXML", @"default" }, { @"TRCFLOWORDER", @"default" }, { @"MinVersion", @"1.3.4.966" }, { @"Socket", @"trcrunner" }, { @"SOCKETSWITCH", @"default" }, { @"EXPORT", @"0" } }
            }.Run(true); //Call Script Verify and then Execute via the .Run Extension Method
        }

        //When the Hosting script pulls the description this is what it is pulling. This is required by the Scripting Interface ScriptMethodBase
        public override string Description { get { return "-:TorchTP:-Standard:1.1 TRCVADTL checks all things VADTL"; } }

        //Get the Executing Folder from the Environment. This should be the Test Program Path and used in ExecuteScript and ExecuteVerify
        static string currentFolder = Environment.CurrentDirectory;

        public override ScriptReply ExecuteVerify(ScriptReply reply)
        {
            try
            {
                TRCVADTLConfig VADTLConfig = new TRCVADTLConfig();
                //add new vmin search template "NVminSearchServer" with vmin result parameter "VminResult"
                //vadtlcfg.TestInputConfig.Add("NVminSearchServer", new List&lt;string&gt; { "VminResult" });
                //for prime tests, add to
                //VADTLConfig.TestInputsWithoutGSDSHeader.Add("NVminSearchServer");

                //By default his should be error
                VADTLConfig.TRCVADTL_GSDSNameMatchTestName = LogLevel.Info;

                //For the following REMOVE from TRC as Default Level for Cake is info for MV Test Programs, Warn for Full PO/ES1 Programs, Error for Full TP ES2+ Programs
                //VADTLConfig.VerifyGsdsFromXmlAreDefinedInTpl_LogLevel = LogLevel.Info; 
                //VADTLConfig.gsdsStandard = new Regex(@".*(vmin)_(core|atom|ccf|nonccf|gt)_(cache|func|scan).*_(pre|post)$", RegexOptions.Compiled | RegexOptions.IgnoreCase);

                //The following allows you to ignore values in ScreenTest/JSON that do not exist in the MTPL THIS IS A VERY SPECIAL CASE and should not be used normally
                //VADTLConfig.TRCVADTL_IgnoreXMLToGSDSCheck.Add("G.U.S.VINFRA_PREHVQK_INF_LFM_IO_VMIN_VMINRESULT"); //A Very special Case for CWF where there are only ever used in screentests
                VADTLConfig.TRCVADTL_IgnoreXMLToGSDSCheck.Add("ALL_MEDIA_VMIN_K_PREHVQK_TITO_GT_MIN_LFM");
                VADTLConfig.TRCVADTL_IgnoreXMLToGSDSCheck.Add("ALL_MEDIA_VMIN_K_POSTHVQK_TITO_GT_MIN_LFM");
                VADTLConfig.TRCVADTL_IgnoreXMLToGSDSCheck.Add("ALL_RENDER_VMIN_K_PREHVQK_TITO_GT_MIN_LFM");
                VADTLConfig.TRCVADTL_IgnoreXMLToGSDSCheck.Add("ALL_RENDER_VMIN_K_POSTHVQK_TITO_GT_MIN_LFM");
                VADTLConfig.TRCVADTL_IgnoreXMLToGSDSCheck.Add("SOC_ALL_VMIN_K_PREHVQK_TAP_SA_MIN_LFM");
                VADTLConfig.TRCVADTL_IgnoreXMLToGSDSCheck.Add("SOC_ALL_VMIN_K_POSTHVQK_TAP_SA_MIN_LFM");
                VADTLConfig.TRCVADTL_IgnoreXMLToGSDSCheck.Add("STUCKAT_X_VMIN_K_PREHVQK_SSN_GT_X_LFM");
                VADTLConfig.TRCVADTL_IgnoreXMLToGSDSCheck.Add("STUCKAT_X_VMIN_K_POSTHVQK_SSN_GT_X_LFM");
                VADTLConfig.TRCVADTL_IgnoreXMLToGSDSCheck.Add("STUCKAT_X_VMIN_K_PREHVQK_SSN_SA_X_LFM_LPDDR20");
                VADTLConfig.TRCVADTL_IgnoreXMLToGSDSCheck.Add("STUCKAT_X_VMIN_K_POSTHVQK_SSN_SA_X_LFM_LPDDR20");
                VADTLConfig.TRCVADTL_IgnoreXMLToGSDSCheck.Add("STUCKAT_RENDER_VMIN_K_PREHVQK_SNI_GT_X_X_LFM_REC");
                VADTLConfig.TRCVADTL_IgnoreXMLToGSDSCheck.Add("STUCKAT_RENDER_VMIN_K_POSTHVQK_SNI_GT_X_X_LFM_REC");
                VADTLConfig.TRCVADTL_IgnoreXMLToGSDSCheck.Add("STUCKAT_RENDER_VMIN_K_PREHVQK_SNI_GT_X_X_LFM_COM");
                VADTLConfig.TRCVADTL_IgnoreXMLToGSDSCheck.Add("STUCKAT_RENDER_VMIN_K_POSTHVQK_SNI_GT_X_X_LFM_COM");
                VADTLConfig.TRCVADTL_IgnoreXMLToGSDSCheck.Add("STUCKAT_MEDIA_VMIN_K_PREHVQK_SNI_GT_X_X_LFM_REC");
                VADTLConfig.TRCVADTL_IgnoreXMLToGSDSCheck.Add("STUCKAT_MEDIA_VMIN_K_POSTHVQK_SNI_GT_X_X_LFM_REC");
                VADTLConfig.TRCVADTL_IgnoreXMLToGSDSCheck.Add("STUCKAT_MEDIA_VMIN_K_PREHVQK_SNI_GT_X_X_LFM_COM");
                VADTLConfig.TRCVADTL_IgnoreXMLToGSDSCheck.Add("STUCKAT_MEDIA_VMIN_K_POSTHVQK_SNI_GT_X_X_LFM_COM");
                VADTLConfig.TRCVADTL_IgnoreXMLToGSDSCheck.Add("STUCKAT_RENDER_VMIN_K_PREHVQK_SNI_SA_X_X_LFM");
                VADTLConfig.TRCVADTL_IgnoreXMLToGSDSCheck.Add("STUCKAT_RENDER_VMIN_K_POSTHVQK_SNI_SA_X_X_LFM");
                VADTLConfig.TRCVADTL_IgnoreXMLToGSDSCheck.Add("STUCKAT_MEDIA_VMIN_K_PREHVQK_SNI_SA_X_X_LFM");
                VADTLConfig.TRCVADTL_IgnoreXMLToGSDSCheck.Add("STUCKAT_MEDIA_VMIN_K_POSTHVQK_SNI_SA_X_X_LFM");

                TRCSuite.TRCVADTL(VADTLConfig);
            }
            catch (Exception verifyEX)
            {
                //Log any exceptions and Stop returning that log to the calling function Do not remove
                reply.LogException(verifyEX, new StackFrame(1).GetMethod().ReflectedType.Name);
                Console.WriteLine(string.Format("TORCH.Cake(0,0): error: Exception Caught - " + verifyEX));
            }
            //Return Data to calling Script Engine Do not Remove
            return reply;
        }

        public override ScriptReply ExecuteScript(ScriptReply reply)
        {
            //The Try/Catch/Finally blocks wraps your content, while it's not required as CAKE will handle all errors, it's your opportunity 
            //to Catch and handle errors in your script
            try
            {
            }
            catch (Exception executeEX)
            {
                //Log any exceptions and Stop returning that log to the calling function Do not remove
                reply.LogException(executeEX, new StackFrame(1).GetMethod().ReflectedType.Name);
                Console.WriteLine(string.Format("TORCH.Cake(0,0): error: Exception Caught - " + executeEX));
            }
            //Return Data to calling Script Engine Do not Remove
            return reply;
        }
    }
}
</Script>
</ScriptObject>
<ScriptObject>
  <Order>14</Order>
  <ScriptDisabled>0</ScriptDisabled>
  <ScriptLanguage>csharp</ScriptLanguage>
  <Script>//css_dir C:\Program Files ((x86))\Cake;  /* Added automatically (please do not modify) */
//css_dir C:\Program Files\Cake;  /* Added automatically (please do not modify) */

/*
 * Change Log
 * v1.0 - Initial Release
 * v1.1 - Enforce Supersede Check to make sure the reason why a superseded DLL is known
 */

using System;
using System.ComponentModel;
using System.Data;
using System.Runtime.CompilerServices;
using System.Text;
using Cake.Scripting;
using Cake.Scripting.OTPL;
using System.Diagnostics;
using System.Collections.Generic;
using System.Net.NetworkInformation;

namespace Scripting
{
    public class TRCBaseFileChecks : ScriptMethodBase
    {

        [STAThread]
        static public void Main(string[] args)
        {
            //When Doing Debug Set to a location containing what you are debugging
            currentFolder = @"";

            //Main is called during debug in visual studio as the entry point to the script, it is not required in the final Script
            ScriptReply reply = new TRCBaseFileChecks //Update this to Match Script Name above for debug in VS
            {
                //Define any GlobalConfigurations using collection initializer here when running the script from Visual Studio
                //These Globals can be accessed in Verify or execute by calling GlobalConfig.GetValuebyKey("KEY","DefaultValue");
                //WARNING: Do Not Edit the following line or add additional lines before the closing line (They will be removed), change the Global Variables and Edit the script again to update
                GlobalConfig = new GlobalConfigs() { { @"por_tps", @"default" }, { @"TPLFILE", @"default" }, { @"STPLFILE", @"default" }, { @"ENVFILE", @"default" }, { @"PLISTFILE", @"default" }, { @"SOCKETFILE", @"default" }, { @"TRCNAMINGXML", @"default" }, { @"TRCFLOWORDER", @"default" }, { @"MinVersion", @"1.3.4.966" }, { @"Socket", @"trcrunner" }, { @"SOCKETSWITCH", @"default" }, { @"EXPORT", @"0" } }
            }.Run(true); //Call Script Verify and then Execute via the .Run Extension Method
        }

        //When the Hosting script pulls the description this is what it is pulling. This is required by the Scripting Interface ScriptMethodBase
        public override string Description { get { return "-:TorchTP:-Standard:1.1 TRCBaseFileChecks is to check the environment file and uservar file for common issues"; } }

        //Get the Executing Folder from the Environment. This should be the Test Program Path and used in ExecuteScript and ExecuteVerify
        static string currentFolder = Environment.CurrentDirectory;

        public override ScriptReply ExecuteVerify(ScriptReply reply)
        {
            try
            {
                TRCBaseFileChecksConfig config = new TRCBaseFileChecksConfig();
                //(any add could also take a list/ hashset being set, like config.var.AddRange(new List&lt;string&gt;() { "var1", "var2" });, hashset use UnionWith )
                config.requiredUservars.Add("SCVars.SC_LOCN"); //optional, variable that needs to be set
                //config.emptyUservars.Add("EmptyUsrv"); //optional variable that needs to be empty
                //config.IgnoreDllVersion.AddRange(new List&lt;string&gt;() { "OASIS_Example.dll", "PVSiupBase.dll", "Prime.Services.FuseManagerService.dll", "Prime.Services.TesterService.dll","Prime.TestMethods.Hvqk.dll" , "Prime.TestMethods.Hvqk.dll" , "Prime.Tos4PhAttributes.dll" , "Prime.TestMethods.Vadtl.dll" , "Prime.PhAttributes.dll" , "Prime.TestMethods.Array.dll" , "Prime.TestMethods.Vadtl.dll" , "Prime.Tos4PhAttributes.dll" , "Prime.TestMethods.Array.dll" , "Prime.PhAttributes.dll", "Prime.Services.DatalogService.dll" }); //optional, if needing to skip checking a supersede DLL
                //config.PrimeUsercodeString.Add("OtherPrime"); //string to look in the ProductName, default is Prime
                config.ShouldCheckFuseFile = true; //defaults to true, TPTorrent looks for this value so if product is a passive die a dummy file is required
                config.SkipCheckingPrimeServices = true;
		config.SupersedeDllLevel = LogLevel.Caution; //Log level for missing DLL's in _SupersedeLog.txt
                config.IgnoreDllVersion.Add("Prime.Services.PlistService.dll");
                config.IgnoreDllVersion.Add("Prime.Services.SessionContextMessageIds.dll");
                config.IgnoreDllVersion.Add("Prime.Services.TestProgramService.dll");
                config.IgnoreDllVersion.Add("Prime.Services.ThreadAlignmentService.dll");
                config.IgnoreDllVersion.Add("Prime.Services.SessionService.dll");
                config.IgnoreDllVersion.Add("Prime.Services.PowerPremonitionResponseService.dll");
                config.IgnoreDllVersion.Add("Prime.Services.ConsoleService.dll");
                config.IgnoreDllVersion.Add("Prime.Services.FileService.dll");
                config.IgnoreDllVersion.Add("Prime.Base.PrimeAttributes.dll");
                config.IgnoreDllVersion.Add("Prime.Services.BinCounterService.dll");
                config.IgnoreDllVersion.Add("Prime.Services.IGatewayService.dll");
                config.IgnoreDllVersion.Add("Prime.Services.UserVarService.dll");
                config.IgnoreDllVersion.Add("Prime.TestMethods.Dc.dll");
                config.IgnoreDllVersion.Add("Prime.Services.PatConfigService.dll");
                config.IgnoreDllVersion.Add("Prime.Services.PinMonitorService.dll");
                config.IgnoreDllVersion.Add("Prime.Services.DcService.dll");
                config.IgnoreDllVersion.Add("Prime.Services.PerformanceCounterService.dll");
                config.IgnoreDllVersion.Add("Prime.Services.BinTraceService.dll");
                config.IgnoreDllVersion.Add("Prime.Services.TestConditionService.dll");
                config.IgnoreDllVersion.Add("Prime.Services.TelemetryService.dll");
                config.IgnoreDllVersion.Add("Prime.Services.ThermalService.dll");
                config.IgnoreDllVersion.Add("Prime.Services.DieIdBinningService.dll");
                config.IgnoreDllVersion.Add("Prime.Services.SimbaService.dll");
                config.IgnoreDllVersion.Add("Prime.Services.TimeUnderStressService.dll");
                config.IgnoreDllVersion.Add("Prime.Services.DffService.dll");
                config.IgnoreDllVersion.Add("Prime.Services.VoltageService.dll");
                config.IgnoreDllVersion.Add("Prime.Services.DatalogService.dll");
                config.IgnoreDllVersion.Add("Prime.Services.SharedStorageService.dll");
                config.IgnoreDllVersion.Add("Prime.Services.TpSettingsService.dll");
                config.IgnoreDllVersion.Add("Prime.Services.FunctionalService.dll");
                config.IgnoreDllVersion.Add("Prime.Services.PupService.dll");
                config.IgnoreDllVersion.Add("Prime.Services.PerformanceService.dll");
                config.IgnoreDllVersion.Add("Prime.Services.FuseDBService.dll");
                config.IgnoreDllVersion.Add("Prime.Services.CallbacksService.dll");
                config.IgnoreDllVersion.Add("Prime.Services.PinService.dll");
                config.IgnoreDllVersion.Add("Prime.Services.PlatformService.dll");
                config.IgnoreDllVersion.Add("Prime.Services.PatternService.dll");
                config.IgnoreDllVersion.Add("SPEXScreenTC.dll");
                config.IgnoreDllVersion.Add("PrimeSortAdtlTestMethod.dll");
                config.IgnoreDllVersion.Add("PrimeSortVminPredictTestMethod.dll");
                TRCSuite.TRCBaseFileChecks(config);
            }
            catch (Exception verifyEX)
            {
                //Log any exceptions and Stop returning that log to the calling function Do not remove
                reply.LogException(verifyEX, new StackFrame(1).GetMethod().ReflectedType.Name);
                Console.WriteLine(string.Format("TORCH.Cake(0,0): error: Exception Caught - " + verifyEX));
            }
            //Return Data to calling Script Engine Do not Remove
            return reply;
        }

        public override ScriptReply ExecuteScript(ScriptReply reply)
        {
            try
            {
            }
            catch (Exception executeEX)
            {
                //Log any exceptions and Stop returning that log to the calling function Do not remove
                reply.LogException(executeEX, new StackFrame(1).GetMethod().ReflectedType.Name);
                Console.WriteLine(string.Format("TORCH.Cake(0,0): error: Exception Caught - " + executeEX));
            }
            //Return Data to calling Script Engine Do not Remove
            return reply;
        }
    }
}
</Script>
</ScriptObject>
<ScriptObject>
  <Order>15</Order>
  <ScriptDisabled>0</ScriptDisabled>
  <ScriptLanguage>csharp</ScriptLanguage>
  <Script>//css_dir C:\Program Files ((x86))\Cake;  /* Added automatically (please do not modify) */
//css_dir C:\Program Files\Cake;  /* Added automatically (please do not modify) */

/*
 * Change Log
 * v1.0 - Initial Release
 * v1.1 - ww12'25 - Updated the method that will know if the TP is exported or not but allows a single line to define the path to the pin def file. Changed the path to the ThermalCont file to use pantry and be compatible with all sockets
 */

using System;
using System.ComponentModel;
using System.Data;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using Cake.Scripting;
using Cake.Scripting.OTPL;
using System.Diagnostics;
using System.IO;

namespace Scripting
{
    public class TRCPowerThermal : ScriptMethodBase
    {

        [STAThread]
        static public void Main(string[] args)
        {
            //When Doing Debug Set to a location containing what you are debugging
            currentFolder = @"";

            //Main is called during debug in visual studio as the entry point to the script, it is not required in the final Script
            ScriptReply reply = new TRCPowerThermal//Update this to Match Script Name above for debug in VS
            {
                //Define any GlobalConfigurations using collection initializer here when running the script from Visual Studio
                //These Globals can be accessed in Verify or execute by calling GlobalConfig.GetValuebyKey("KEY","DefaultValue");
                //WARNING: Do Not Edit the following line or add additional lines before the closing line (They will be removed), change the Global Variables and Edit the script again to update
                GlobalConfig = new GlobalConfigs() { { @"por_tps", @"default" }, { @"TPCONFIG", @"default" }, { @"TPLFILE", @"default" }, { @"STPLFILE", @"default" }, { @"ENVFILE", @"default" }, { @"PLISTFILE", @"default" }, { @"SOCKETFILE", @"default" }, { @"TRCNAMINGXML", @"default" }, { @"TRCFLOWORDER", @"default" }, { @"MinVersion", @"1.3.4.919" }, { @"SOCKETSWITCH", @"default" }, { @"EXPORT", @"0" }, { @"USRVFILE", @"default" } }
            }.Run(true); //Call Script Verify and then Execute via the .Run Extension Method
        }

        //When the Hosting script pulls the description this is what it is pulling. This is required by the Scripting Interface ScriptMethodBase
        public override string Description { get { return "-:TorchTP:-Standard:1.1 TRCPowerThermal is to ensure all HC, LC, and HV supplies defined and used in the Soc file are defined in the ThermalControl.thc file for proper power management "; } }

        //Get the Executing Folder from the Environment. This should be the Test Program Path and used in ExecuteScript and ExecuteVerify
        static string currentFolder = Environment.CurrentDirectory;

        public override ScriptReply ExecuteVerify(ScriptReply reply)
        {
            try
            {
                currentFolder = Regex.Split(currentFolder, @"UserCode", RegexOptions.IgnoreCase)[0];
                string exportedTPFiles = Pantry.GetSharedFolder(currentFolder); //Run standard method that supports HOP/SDX/SDH programs
                if (GlobalConfig.GetValuebyKey("EXPORT") == "1")
                {
                    exportedTPFiles = ""; //is blank for export as TP files are in the top level folder
                }

                TRCPowerThermalConfig ptConfig = new TRCPowerThermalConfig();
                ptConfig.ThermalContFile = Path.Combine(currentFolder, Pantry.GetSharedFolder(currentFolder), "ThermalCont.thc"); //this file stays in the Shared folder for flattened Torch TPs
                
                //PinDefinitionsFile is **optional**, add file only if pingroup is used instead of VCC pins
                ptConfig.PinDefinitionsFile = Path.Combine(currentFolder, exportedTPFiles, "PinDefinitions.pin"); //this file moves up to the top level for flattened TPs
                
                TRCSuite.TRCPowerThermal(ptConfig);
            }
            catch (Exception verifyEX)
            {
                //Log any exceptions and Stop returning that log to the calling function Do not remove
                reply.LogException(verifyEX, new StackFrame(1).GetMethod().ReflectedType.Name);
                Console.WriteLine(string.Format("TORCH.Cake(0,0): error: Exception Caught - " + verifyEX));
            }
            //Return Data to calling Script Engine Do not Remove
            return reply;
        }

        public override ScriptReply ExecuteScript(ScriptReply reply)
        {
            //The Try/Catch/Finally blocks wraps your content, while it's not required as CAKE will handle all errors, it's your opportunity 
            //to Catch and handle errors in your script
            try
            {
                
            }
            catch (Exception executeEX)
            {
                //Log any exceptions and Stop returning that log to the calling function Do not remove
                reply.LogException(executeEX, new StackFrame(1).GetMethod().ReflectedType.Name);
                Console.WriteLine(string.Format("TORCH.Cake(0,0): error: Exception Caught - " + executeEX));
            }
            //Return Data to calling Script Engine Do not Remove
            return reply;
        }
    }
}
</Script>
</ScriptObject>
<ScriptObject>
  <Order>16</Order>
  <ScriptDisabled>0</ScriptDisabled>
  <ScriptLanguage>csharp</ScriptLanguage>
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

namespace Scripting
{
    public class TRCSmartTC : ScriptMethodBase
    {

        [STAThread]
        static public void Main(string[] args)
        {
            //When Doing Debug Set to a location containing what you are debugging
            currentFolder = @"";

            //Main is called during debug in visual studio as the entry point to the script, it is not required in the final Script
            ScriptReply reply = new TRCSmartTC //Update this to Match Script Name above for debug in VS
            {
                //Define any GlobalConfigurations using collection initializer here when running the script from Visual Studio
                //These Globals can be accessed in Verify or execute by calling GlobalConfig.GetValuebyKey("KEY","DefaultValue");
                //WARNING: Do Not Edit the following line or add additional lines before the closing line (They will be removed), change the Global Variables and Edit the script again to update
                GlobalConfig = new GlobalConfigs() { { @"por_tps", @"default" }, { @"TPLFILE", @"default" }, { @"STPLFILE", @"default" }, { @"ENVFILE", @"default" }, { @"PLISTFILE", @"default" }, { @"SOCKETFILE", @"default" }, { @"TRCNAMINGXML", @"default" }, { @"TRCFLOWORDER", @"default" }, { @"MinVersion", @"1.3.4.862" }, { @"Product", @"xxx" }, { @"Socket", @"trcrunner" }, { @"SOCKETSWITCH", @"default" }, { @"EXPORT", @"0" } }
            }.Run(true); //Call Script Verify and then Execute via the .Run Extension Method
        }

        //When the Hosting script pulls the description this is what it is pulling. This is required by the Scripting Interface ScriptMethodBase
        public override string Description { get { return "-:TorchTP:-Standard:1.0 TRCSmartTC ensure proper TP setup to minimize TT cost for levels application"; } }

        //Get the Executing Folder from the Environment. This should be the Test Program Path and used in ExecuteScript and ExecuteVerify
        static string currentFolder = Environment.CurrentDirectory;

        public override ScriptReply ExecuteVerify(ScriptReply reply)
        {
            try
            {
                TRCSmartTCConfig config = new TRCSmartTCConfig(); 
                //config.VccTestClassesToIgnore.Add("VCCTestClassToIgnore");
                TRCSuite.TRCSmartTC(config);
            }
            catch (Exception verifyEX)
            {
                //Log any exceptions and Stop returning that log to the calling function Do not remove
                reply.LogException(verifyEX, new StackFrame(1).GetMethod().ReflectedType.Name);
                Console.WriteLine(string.Format("TORCH.Cake(0,0): error: Exception Caught - " + verifyEX));
            }
            //Return Data to calling Script Engine Do not Remove
            return reply;
        }

        public override ScriptReply ExecuteScript(ScriptReply reply)
        {
            //The Try/Catch/Finally blocks wraps your content, while it's not required as CAKE will handle all errors, it's your opportunity 
            //to Catch and handle errors in your script
            try
            {
            }
            catch (Exception executeEX)
            {
                //Log any exceptions and Stop returning that log to the calling function Do not remove
                reply.LogException(executeEX, new StackFrame(1).GetMethod().ReflectedType.Name);
                Console.WriteLine(string.Format("TORCH.Cake(0,0): error: Exception Caught - " + executeEX));
            }
            //Return Data to calling Script Engine Do not Remove
            return reply;
        }
    }
}
</Script>
</ScriptObject>
<ScriptObject>
  <Order>17</Order>
  <ScriptDisabled>0</ScriptDisabled>
  <ScriptLanguage>csharp</ScriptLanguage>
  <Script>//css_dir C:\Program Files ((x86))\Cake;  /* Added automatically (please do not modify) */
//css_dir C:\Program Files\Cake;  /* Added automatically (please do not modify) */

/*
 * Change log
 * v1.0 - Initial Version
 */

using System;
using System.ComponentModel;
using System.Data;
using System.Runtime.CompilerServices;
using System.Text;
using Cake.Scripting;
using Cake.Scripting.OTPL;
using System.Diagnostics;
using System.Collections.Generic;

namespace Scripting
{
    public class TRCBin69Checks : ScriptMethodBase
    {

        [STAThread]
        static public void Main(string[] args)
        {
            //When Doing Debug Set to a location containing what you are debugging
            currentFolder = @"";

            //Main is called during debug in visual studio as the entry point to the script, it is not required in the final Script
            ScriptReply reply = new TRCBin69Checks //Update this to Match Script Name above for debug in VS
            {
                //Define any GlobalConfigurations using collection initializer here when running the script from Visual Studio
                //These Globals can be accessed in Verify or execute by calling GlobalConfig.GetValuebyKey("KEY","DefaultValue");
                //WARNING: Do Not Edit the following line or add additional lines before the closing line (They will be removed), change the Global Variables and Edit the script again to update
                GlobalConfig = new GlobalConfigs() { { @"por_tps", @"default" }, { @"TPLFILE", @"default" }, { @"STPLFILE", @"default" }, { @"ENVFILE", @"default" }, { @"PLISTFILE", @"default" }, { @"SOCKETFILE", @"default" }, { @"TRCNAMINGXML", @"default" }, { @"TRCFLOWORDER", @"default" }, { @"MinVersion", @"1.3.4.966" }, { @"Socket", @"trcrunner" }, { @"SOCKETSWITCH", @"default" }, { @"EXPORT", @"0" } }
            }.Run(true); //Call Script Verify and then Execute via the .Run Extension Method
        }

        //When the Hosting script pulls the description this is what it is pulling. This is required by the Scripting Interface ScriptMethodBase
        public override string Description { get { return "-:TorchTP:-Standard:1.0 TRCBin69Checks is to validate flows to make sure good dice don't exit the flow early"; } }

        //Get the Executing Folder from the Environment. This should be the Test Program Path and used in ExecuteScript and ExecuteVerify
        static string currentFolder = Environment.CurrentDirectory;

        public override ScriptReply ExecuteVerify(ScriptReply reply)
        {
            try
            {
                TRCBin69ChecksConfig b69Config = new TRCBin69ChecksConfig();
                //log level for tests that didn't set a bin before exiting, BKM is to use CAKE_EXCLUDE_B69_VALID_EXIT only on valid modules (TPI only)
                //b69Config.TestDidntSetBinOnEarlyExit = LogLevel.Caution;
                //Start flow validation for continuing to test without exiting the flow
                //b69Config.StartFlowValidation = LogLevel.Caution;
                TRCSuite.SetConfigValue(b69Config, "StartFlowValidation", LogLevel.Warn);
                TRCSuite.TRCBin69Checks(b69Config);
            }
            catch (Exception verifyEX)
            {
                //Log any exceptions and Stop returning that log to the calling function Do not remove
                reply.LogException(verifyEX, new StackFrame(1).GetMethod().ReflectedType.Name);
                Console.WriteLine(string.Format("TORCH.Cake(0,0): error: Exception Caught - " + verifyEX));
            }
            //Return Data to calling Script Engine Do not Remove
            return reply;
        }

        public override ScriptReply ExecuteScript(ScriptReply reply)
        {
            //The Try/Catch/Finally blocks wraps your content, while it's not required as CAKE will handle all errors, it's your opportunity 
            //to Catch and handle errors in your script
            try
            {
            }
            catch (Exception executeEX)
            {
                //Log any exceptions and Stop returning that log to the calling function Do not remove
                reply.LogException(executeEX, new StackFrame(1).GetMethod().ReflectedType.Name);
                Console.WriteLine(string.Format("TORCH.Cake(0,0): error: Exception Caught - " + executeEX));
            }
            //Return Data to calling Script Engine Do not Remove
            return reply;
        }
    }
}
</Script>
</ScriptObject>
<ScriptObject>
  <Order>18</Order>
  <ScriptDisabled>0</ScriptDisabled>
  <ScriptLanguage>csharp</ScriptLanguage>
  <Script>//css_dir C:\Program Files ((x86))\Cake;  /* Added automatically (please do not modify) */
//css_dir C:\Program Files\Cake;  /* Added automatically (please do not modify) */

/*
 * Change log
 * v1.0 - Initial Version
 */

using System;
using System.ComponentModel;
using System.Data;
using System.Runtime.CompilerServices;
using System.Text;
using Cake.Scripting;
using Cake.Scripting.OTPL;
using System.Diagnostics;
using System.Collections.Generic;

namespace Scripting
{
    public class TRCSortArchitecture : ScriptMethodBase
    {

        [STAThread]
        static public void Main(string[] args)
        {
            //When Doing Debug Set to a location containing what you are debugging
            currentFolder = @"";

            //Main is called during debug in visual studio as the entry point to the script, it is not required in the final Script
            ScriptReply reply = new TRCSortArchitecture //Update this to Match Script Name above for debug in VS
            {
                //Define any GlobalConfigurations using collection initializer here when running the script from Visual Studio
                //These Globals can be accessed in Verify or execute by calling GlobalConfig.GetValuebyKey("KEY","DefaultValue");
                //WARNING: Do Not Edit the following line or add additional lines before the closing line (They will be removed), change the Global Variables and Edit the script again to update
                GlobalConfig = new GlobalConfigs() { { @"por_tps", @"default" }, { @"TPCONFIG", @"default" }, { @"TPLFILE", @"default" }, { @"STPLFILE", @"default" }, { @"ENVFILE", @"default" }, { @"PLISTFILE", @"default" }, { @"SOCKETFILE", @"default" }, { @"TRCNAMINGXML", @"default" }, { @"TRCFLOWORDER", @"default" }, { @"MinVersion", @"1.3.4.919" }, { @"SOCKETSWITCH", @"default" }, { @"EXPORT", @"0" }, { @"USRVFILE", @"default" } }
            }.Run(true); //Call Script Verify and then Execute via the .Run Extension Method
        }

        //When the Hosting script pulls the description this is what it is pulling. This is required by the Scripting Interface ScriptMethodBase
        public override string Description { get { return "-:TorchTP:-Standard:1.0 TRCModuleOwner checks owner.txt files"; } }

        //Get the Executing Folder from the Environment. This should be the Test Program Path and used in ExecuteScript and ExecuteVerify
        static string currentFolder = Environment.CurrentDirectory;

        public override ScriptReply ExecuteVerify(ScriptReply reply)
        {
            try
            {
                TRCSortArchitectureConfig archConfig = new TRCSortArchitectureConfig();
                TRCSuite.TRCSortArchitecture(archConfig);
            }
            catch (Exception verifyEX)
            {
                //Log any exceptions and Stop returning that log to the calling function Do not remove
                reply.LogException(verifyEX, new StackFrame(1).GetMethod().ReflectedType.Name);
                Console.WriteLine(string.Format("TORCH.Cake(0,0): error: Exception Caught - " + verifyEX));
            }
            //Return Data to calling Script Engine Do not Remove
            return reply;
        }

        public override ScriptReply ExecuteScript(ScriptReply reply)
        {
            try
            {
            }
            catch (Exception executeEX)
            {
                //Log any exceptions and Stop returning that log to the calling function Do not remove
                reply.LogException(executeEX, new StackFrame(1).GetMethod().ReflectedType.Name);
                Console.WriteLine(string.Format("TORCH.Cake(0,0): error: Exception Caught - " + executeEX));
            }
            //Return Data to calling Script Engine Do not Remove
            return reply;
        }
    }
}
</Script>
</ScriptObject>
<ScriptObject>
  <Order>19</Order>
  <ScriptDisabled>0</ScriptDisabled>
  <ScriptLanguage>csharp</ScriptLanguage>
  <Script>//css_dir C:\Program Files ((x86))\Cake;  /* Added automatically (please do not modify) */
//css_dir C:\Program Files\Cake;  /* Added automatically (please do not modify) */

/*
 * Change log
 * v1.0 - Initial Version
 */

using System;
using System.ComponentModel;
using System.Data;
using System.Runtime.CompilerServices;
using System.Text;
using Cake.Scripting;
using Cake.Scripting.OTPL;
using System.Diagnostics;
using System.Collections.Generic;

namespace Scripting
{
    public class TRCUserVars : ScriptMethodBase
    {

        [STAThread]
        static public void Main(string[] args)
        {
            //When Doing Debug Set to a location containing what you are debugging
            currentFolder = @"";

            //Main is called during debug in visual studio as the entry point to the script, it is not required in the final Script
            ScriptReply reply = new TRCUserVars //Update this to Match Script Name above for debug in VS
            {
                //Define any GlobalConfigurations using collection initializer here when running the script from Visual Studio
                //These Globals can be accessed in Verify or execute by calling GlobalConfig.GetValuebyKey("KEY","DefaultValue");
                //WARNING: Do Not Edit the following line or add additional lines before the closing line (They will be removed), change the Global Variables and Edit the script again to update
                GlobalConfig = new GlobalConfigs() { { @"por_tps", @"default" }, { @"TPCONFIG", @"default" }, { @"TPLFILE", @"default" }, { @"STPLFILE", @"default" }, { @"ENVFILE", @"default" }, { @"PLISTFILE", @"default" }, { @"SOCKETFILE", @"default" }, { @"TRCNAMINGXML", @"default" }, { @"TRCFLOWORDER", @"default" }, { @"MinVersion", @"1.3.4.919" }, { @"SOCKETSWITCH", @"default" }, { @"EXPORT", @"0" }, { @"USRVFILE", @"default" } }
            }.Run(true); //Call Script Verify and then Execute via the .Run Extension Method
        }

        //When the Hosting script pulls the description this is what it is pulling. This is required by the Scripting Interface ScriptMethodBase
        public override string Description { get { return "-:TorchTP:-Standard:1.0 TRCUserVars checks for required uservars, and default uservar values"; } }

        //Get the Executing Folder from the Environment. This should be the Test Program Path and used in ExecuteScript and ExecuteVerify
        static string currentFolder = Environment.CurrentDirectory;

        public override ScriptReply ExecuteVerify(ScriptReply reply)
        {
            try
            {
                TRCUserVarsConfig uservarsConfig = new TRCUserVarsConfig();
                //DateTime errorDate = new DateTime(2024, 1, 1); //optional, allows up to 6 weeks past PRQ for sample rates to not be set to the required values
                //uservarsConfig.EOL_Sample_Rate_Ignore = errorDate;
                //uservarsConfig.MaxUservarsPerModule = 100;
                TRCSuite.TRCUserVars(uservarsConfig);
            }
            catch (Exception verifyEX)
            {
                //Log any exceptions and Stop returning that log to the calling function Do not remove
                reply.LogException(verifyEX, new StackFrame(1).GetMethod().ReflectedType.Name);
                Console.WriteLine(string.Format("TORCH.Cake(0,0): error: Exception Caught - " + verifyEX));
            }
            //Return Data to calling Script Engine Do not Remove
            return reply;
        }

        public override ScriptReply ExecuteScript(ScriptReply reply)
        {
            //The Try/Catch/Finally blocks wraps your content, while it's not required as CAKE will handle all errors, it's your opportunity 
            //to Catch and handle errors in your script
            try
            {
            }
            catch (Exception executeEX)
            {
                //Log any exceptions and Stop returning that log to the calling function Do not remove
                reply.LogException(executeEX, new StackFrame(1).GetMethod().ReflectedType.Name);
                Console.WriteLine(string.Format("TORCH.Cake(0,0): error: Exception Caught - " + executeEX));
            }
            //Return Data to calling Script Engine Do not Remove
            return reply;
        }
    }
}
</Script>
</ScriptObject>
<ScriptObject>
  <Order>20</Order>
  <ScriptDisabled>0</ScriptDisabled>
  <ScriptLanguage>csharp</ScriptLanguage>
  <Script>//css_dir C:\Program Files ((x86))\Cake;  /* Added automatically (please do not modify) */
//css_dir C:\Program Files\Cake;  /* Added automatically (please do not modify) */

/*
 * Change log
 * v1.0 - Initial Version
 */

using System;
using System.ComponentModel;
using System.Data;
using System.Runtime.CompilerServices;
using System.Text;
using Cake.Scripting;
using Cake.Scripting.OTPL;
using System.Diagnostics;
using System.Collections.Generic;

namespace Scripting
{
    public class TRCRecovery : ScriptMethodBase
    {

        [STAThread]
        static public void Main(string[] args)
        {
            //When Doing Debug Set to a location containing what you are debugging
            currentFolder = @"";

            //Main is called during debug in visual studio as the entry point to the script, it is not required in the final Script
            ScriptReply reply = new TRCRecovery //Update this to Match Script Name above for debug in VS
            {
                //Define any GlobalConfigurations using collection initializer here when running the script from Visual Studio
                //These Globals can be accessed in Verify or execute by calling GlobalConfig.GetValuebyKey("KEY","DefaultValue");
                //WARNING: Do Not Edit the following line or add additional lines before the closing line (They will be removed), change the Global Variables and Edit the script again to update
                GlobalConfig = new GlobalConfigs() { { @"por_tps", @"default" }, { @"TPCONFIG", @"default" }, { @"TPLFILE", @"default" }, { @"STPLFILE", @"default" }, { @"ENVFILE", @"default" }, { @"PLISTFILE", @"default" }, { @"SOCKETFILE", @"default" }, { @"TRCNAMINGXML", @"default" }, { @"TRCFLOWORDER", @"default" }, { @"MinVersion", @"1.3.4.974" }, { @"Product", @"default" }, { @"Socket", @"trcrunner" }, { @"SOCKETSWITCH", @"default" }, { @"EXPORT", @"0" } }
            }.Run(true); //Call Script Verify and then Execute via the .Run Extension Method
        }

        //When the Hosting script pulls the description this is what it is pulling. This is required by the Scripting Interface ScriptMethodBase
        public override string Description { get { return "-:TorchTP:-Standard:1.0 TRCRecovery checks recovery setup (core/GFX recovery, EDC, POSTHVQK)"; } }

        //Get the Executing Folder from the Environment. This should be the Test Program Path and used in ExecuteScript and ExecuteVerify
        static string currentFolder = Environment.CurrentDirectory;

        public override ScriptReply ExecuteVerify(ScriptReply reply)
        {
            try
            {
                TRCRecoveryConfig recoveryConfig = new TRCRecoveryConfig();
                //recoveryConfig.CoreRecoveryEDC = LogLevel.Warn; //Optional, override default log levels if needed
                TRCSuite.TRCRecovery(recoveryConfig);
            }
            catch (Exception verifyEX)
            {
                //Log any exceptions and Stop returning that log to the calling function Do not remove
                reply.LogException(verifyEX, new StackFrame(1).GetMethod().ReflectedType.Name);
                Console.WriteLine(string.Format("TORCH.Cake(0,0): error: Exception Caught - " + verifyEX));
            }
            //Return Data to calling Script Engine Do not Remove
            return reply;
        }

        public override ScriptReply ExecuteScript(ScriptReply reply)
        {
            try
            {
            }
            catch (Exception executeEX)
            {
                //Log any exceptions and Stop returning that log to the calling function Do not remove
                reply.LogException(executeEX, new StackFrame(1).GetMethod().ReflectedType.Name);
                Console.WriteLine(string.Format("TORCH.Cake(0,0): error: Exception Caught - " + executeEX));
            }
            //Return Data to calling Script Engine Do not Remove
            return reply;
        }
    }
}
</Script>
</ScriptObject>
</Cake>
