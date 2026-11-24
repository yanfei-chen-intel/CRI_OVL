<Cake OriginalMD5="dec2b4e8fb0d280f17f675702f49ca60" CurrentMD5="3df693d0816956b58fe99d48d67761c4" SaveUser="qinsilin" LastSaveTime="7/15/2026 8:55:20 AM">
<Settings>
<ScriptOwner>Unknown</ScriptOwner>
</Settings>
<GlobalConfigs>
  <Config>
    <Key>MinVersion</Key>
    <Value>1.3.4.739</Value>
  </Config>
  <Config>
    <Key>Socket</Key>
    <Value>Default</Value>
  </Config>
  <Config>
    <Key>Product</Key>
    <Value>BMG</Value>
  </Config>
  <Config>
    <Key>STPLFILE</Key>
    <Value>Default</Value>
  </Config>
  <Config>
    <Key>TPLFILE</Key>
    <Value>Default</Value>
  </Config>
  <Config>
    <Key>ENVFILE</Key>
    <Value>Default</Value>
  </Config>
  <Config>
    <Key>TOSVERSION</Key>
    <Value>Default</Value>
  </Config>
  <Config>
    <Key>Subfamily</Key>
    <Value>Default</Value>
  </Config>
  <Config>
    <Key>BOMGROUP</Key>
    <Value>Default</Value>
  </Config>
  <Config>
    <Key>PROGRAMTYPE</Key>
    <Value>Default</Value>
  </Config>
  <Config>
    <Key>BASETPNAME</Key>
    <Value>Default</Value>
  </Config>
  <Config>
    <Key>DEVICE</Key>
    <Value>Default</Value>
  </Config>
  <Config>
    <Key>FuseRootDir</Key>
    <Value>Default</Value>
  </Config>
  <Config>
    <Key>PLISTFILE</Key>
    <Value>Default</Value>
  </Config>
  <Config>
    <Key>DEDC</Key>
    <Value>Default</Value>
  </Config>
  <Config>
    <Key>SOCKETFILE</Key>
    <Value>Default</Value>
  </Config>
  <Config>
    <Key>USRVFILE</Key>
    <Value>UservarDefinitions.usrv</Value>
  </Config>
  <Config>
    <Key>EXPORT</Key>
    <Value>1</Value>
  </Config>
  <Config>
    <Key>BdefFile</Key>
    <Value>BinDefinitions.bdefs</Value>
  </Config>
  <Config>
    <Key>TPCONFIG</Key>
    <Value>Default</Value>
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
                GlobalConfigs GlobalConfigDebug = new GlobalConfigs() { { @"MinVersion", @"1.3.4.739" }, { @"Socket", @"Default" }, { @"Product", @"BMG" }, { @"STPLFILE", @"Default" }, { @"TPLFILE", @"Default" }, { @"ENVFILE", @"Default" }, { @"TOSVERSION", @"Default" }, { @"Subfamily", @"Default" }, { @"BOMGROUP", @"Default" }, { @"PROGRAMTYPE", @"Default" }, { @"BASETPNAME", @"Default" }, { @"DEVICE", @"Default" }, { @"FuseRootDir", @"Default" }, { @"PLISTFILE", @"Default" }, { @"DEDC", @"Default" }, { @"SOCKETFILE", @"Default" }, { @"USRVFILE", @"UservarDefinitions.usrv" }, { @"EXPORT", @"1" }, { @"BdefFile", @"BinDefinitions.bdefs" }, { @"TPCONFIG", @"Default" } };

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
                reply.LogMessage("GlobalScript exception occured fix me now with message - " + ex.Message, LogLevel.Abort);
            }
            //Return Data to calling Script Engine Do not Remove
            return reply;
        }

        private string FindEnvFile(ref ScriptReply reply, string porFolder)
        {
            string envFile;
            if (File.Exists(Path.Combine(porFolder, "EnvironmentFile_!ENG!.env")))
            {
                envFile = Path.Combine(porFolder, "EnvironmentFile_!ENG!.env");
            }
            else if (File.Exists(Path.Combine(porFolder, "EnvironmentFile.env")))
            {
                envFile = Path.Combine(porFolder, "EnvironmentFile.env");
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
                GlobalConfig = new GlobalConfigs() { { @"MinVersion", @"1.3.4.739" }, { @"Socket", @"Default" }, { @"Product", @"BMG" }, { @"STPLFILE", @"Default" }, { @"TPLFILE", @"Default" }, { @"ENVFILE", @"Default" }, { @"TOSVERSION", @"Default" }, { @"Subfamily", @"Default" }, { @"BOMGROUP", @"Default" }, { @"PROGRAMTYPE", @"Default" }, { @"BASETPNAME", @"Default" }, { @"DEVICE", @"Default" }, { @"FuseRootDir", @"Default" }, { @"PLISTFILE", @"Default" }, { @"DEDC", @"Default" }, { @"SOCKETFILE", @"Default" }, { @"USRVFILE", @"UservarDefinitions.usrv" }, { @"EXPORT", @"1" }, { @"BdefFile", @"BinDefinitions.bdefs" }, { @"TPCONFIG", @"Default" } }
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
    //Update the ClassName to your specific Script Name
    public class TurnOffTRCCompliance : ScriptMethodBase
    {

        [STAThread]
        static public void Main(string[] args)
        {
            //When Doing Debug Set to a location containing what you are debugging
            currentFolder = @"";

            //Main is called during debug in visual studio as the entry point to the script, it is not required in the final Script
            ScriptReply reply = new TurnOffTRCCompliance //Update this to Match Script Name above for debug in VS
            {
                //Define any GlobalConfigurations using collection initializer here when running the script from Visual Studio
                //These Globals can be accessed in Verify or execute by calling GlobalConfig.GetValuebyKey("KEY","DefaultValue");
                //WARNING: Do Not Edit the following line or add additional lines before the closing line (They will be removed), change the Global Variables and Edit the script again to update
                GlobalConfig = new GlobalConfigs() { { @"por_tps", @"default" }, { @"MinVersion", @"1.3.4.938" }, { @"Product", @"FCL_PCD" }, { @"EXPORT", @"1" }, { @"Socket", @"PPP" }, { @"SOCKETSWITCH", @"default" }, { @"TPLFILE", @"Default" }, { @"STPLFILE", @"Default" }, { @"ENVFILE", @"Default" }, { @"PLISTFILE", @"Default" }, { @"SOCKETFILE", @"SDX_FCLPCD_X2_12.soc" }, { @"TRCFLOWORDER", @"TRC_Flow_SDM_Export.config" }, { @"USRVFILE", @"UservarDefinitions.usrv" }, { @"TRCNAMINGXML", @"default" }, { @"LVLFILE", @"default" }, { @"TCGFILE", @"default" } }
            }.Run(true); //Call Script Verify and then Execute via the .Run Extension Method
        }

        //When the Hosting script pulls the description this is what it is pulling. This is required by the Scripting Interface ScriptMethodBase
        public override string Description { get { return "This is an export script to Turn Off TRC Compliance check"; } }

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
                reply.TRCComplianceLogLevel = LogLevel.Warn;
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
                //This can be an Info Message, it's warning by default for new scripts
                //reply.LogMessage("This script does not implement Execute", LogLevel.Warn);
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
<ScriptObject>
  <Order>2</Order>
  <ScriptDisabled>0</ScriptDisabled>
  <ScriptLanguage>csharp</ScriptLanguage>
  <Script>//css_dir C:\Program Files ((x86))\Cake;  /* Added automatically (please do not modify) */
//css_dir C:\Program Files\Cake;  /* Added automatically (please do not modify) */

/*
 * Change log
 * v1.0 - Initial version
 * v1.1 - ww12'25 - Renamed standand and added RemoveUnusedLibFolders function
 * v1.2 - ww14'25 - Add RemoveUnusedFolders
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
using System.Collections.Generic;

namespace Scripting
{
    public class RemoveUnusedPaths : ScriptMethodBase
    {

        [STAThread]
        static public void Main(string[] args)
        {
            //When Doing Debug Set to a location containing what you are debugging
            currentFolder = @"";

            //Main is called during debug in visual studio as the entry point to the script, it is not required in the final Script
            ScriptReply reply = new RemoveUnusedPaths //Update this to Match Script Name above for debug in VS
            {
                //Define any GlobalConfigurations using collection initializer here when running the script from Visual Studio
                //These Globals can be accessed in Verify or execute by calling GlobalConfig.GetValuebyKey("KEY","DefaultValue");
                //WARNING: Do Not Edit the following line or add additional lines before the closing line (They will be removed), change the Global Variables and Edit the script again to update
                GlobalConfig = new GlobalConfigs() { { @"MinVersion", @"1.3.4.919" }, { @"TPLFILE", @"Default" }, { @"STPLFILE", @"Default" }, { @"ENVFILE", @"Default" }, { @"PLISTFILE", @"Default" }, { @"SOCKETFILE", @"Default" }, { @"USRVFILE", @"UservarDefinitions.usrv" }, { @"SOCKETSWITCH", @"default" }, { @"TOSVERSION", @"Default" }, { @"Subfamily", @"Default" }, { @"BOMGROUP", @"Default" }, { @"PROGRAMTYPE", @"Default" }, { @"BASETPNAME", @"Default" }, { @"DEVICE", @"Default" }, { @"FuseRootDir", @"Default" }, { @"DEDC", @"Default" }, { @"EXPORT", @"1" } }
            }.Run(true); //Call Script Verify and then Execute via the .Run Extension Method
        }

        //When the Hosting script pulls the description this is what it is pulling. This is required by the Scripting Interface ScriptMethodBase
        public override string Description { get { return "-:TorchTP:-Standard:1.2 Removes undesired pattern paths from ENV. https://wiki.ith.intel.com/pages/viewpage.action?pageId=2888076402#CakeTPExportScripts(TpExportTools)-CopyFilesForExport"; } }

        //Get the Executing Folder from the Environment. This should be the Test Program Path and used in ExecuteScript and ExecuteVerify
        static string currentFolder = Environment.CurrentDirectory;

        public override ScriptReply ExecuteVerify(ScriptReply reply)
        {
            try
            {
                TpExportTools export = new TpExportTools(ref reply, new TpExportToolsConfig(), currentFolder);

                //Example1 - removes hdmxpats, 1227, and 1274, does not save old env file (is optional)
                //export.RemovePatternPaths(GlobalConfig, new List&lt;string&gt;() { "1227", "1274" });

                //Example2 - removes hdmxpats only (is optional)
                export.RemovePatternPaths(GlobalConfig);

                //Example #3 - removes hdmxpats, saves env file backup
                //export.RemovePatternPaths(GlobalConfig, saveEnv: true);


                /***********************************************************/
                // Second fuction to remove unused lib folders

                // Cake reads TP and finds all lib folders and removes unused ones
                export.RemoveUnusedLibFolders(GlobalConfig, new List&lt;string&gt;() { });

                //If a bug exists and you need to force cake to keep a lib folder, you can pass in a list of folders to keep
                //export.RemoveUnusedLibFolders(tpConfig, new List&lt;string&gt;() { "net462" });

                /***********************************************************/
                // Third function to remove unused folders
                // Removes .git and VisualStudio bin or obj folders
                export.RemoveUnusedFolders();

            }
            catch (Exception verifyEX)
            {
                //Log any exceptions and Stop returning that log to the calling function Do not remove
                reply.LogException(verifyEX, new StackFrame(1).GetMethod().ReflectedType.Name);
            }
            //Return Data to calling Script Engine Do not Remove
            return reply;
        }

        public override ScriptReply ExecuteScript(ScriptReply reply)
        {
            try
            {
            }
            catch (Exception executeEx)
            {
                //Log any exceptions and Stop returning that log to the calling function Do not remove
                reply.LogException(executeEx, new StackFrame(1).GetMethod().ReflectedType.Name);
            }
            //Return Data to calling Script Engine Do not Remove
            return reply;
        }
    }
}</Script>
</ScriptObject>
<ScriptObject>
  <Order>3</Order>
  <ScriptDisabled>0</ScriptDisabled>
  <ScriptLanguage>csharp</ScriptLanguage>
  <Script>//css_dir C:\Program Files ((x86))\Cake;  /* Added automatically (please do not modify) */
//css_dir C:\Program Files\Cake;  /* Added automatically (please do not modify) */

/*
 * Change log
 * v1.0 - Initial version
 * v1.1 - Add bools for which function to use, add PATMODIFY remove ability
 * v1.2 - Add pretranslated section
 */

using System;
using System.Data;
using System.Runtime.CompilerServices;
using System.Text;
using Cake.Scripting;
using Cake.Scripting.OTPL;
using System.Diagnostics;
using System.Runtime.Serialization;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Security.Cryptography;
using System.Globalization;

namespace Scripting
{
    public class ENVReorder : ScriptMethodBase
    {
        [STAThread]
        static public void Main(string[] args)
        {
            //When Doing Debug Set to a location containing what you are debugging
            currentFolder = @"";

            //Main is called during debug in visual studio as the entry point to the script, it is not required in the final Script
            ScriptReply reply = new ENVReorder //Update this to Match Script Name above for debug in VS
            {
                //Define any GlobalConfigurations using collection initializer here when running the script from Visual Studio
                //These Globals can be accessed in Veriy or execute by calling GlobalConfig.GetValuebyKey("KEY","DefaultValue");
                //WARNING: Do Not Edit the following line or add additional lines before the closing line (They will be removed), change the Global Variables and Edit the script again to update
                GlobalConfig = new GlobalConfigs() { { @"MinVersion", @"1.3.4.739" }, { @"Socket", @"Default" }, { @"Product", @"BMG" }, { @"STPLFILE", @"Default" }, { @"TPLFILE", @"Default" }, { @"ENVFILE", @"Default" }, { @"TOSVERSION", @"Default" }, { @"Subfamily", @"Default" }, { @"BOMGROUP", @"Default" }, { @"PROGRAMTYPE", @"Default" }, { @"BASETPNAME", @"Default" }, { @"DEVICE", @"Default" }, { @"FuseRootDir", @"Default" }, { @"PLISTFILE", @"Default" }, { @"DEDC", @"Default" }, { @"SOCKETFILE", @"Default" }, { @"USRVFILE", @"UservarDefinitions.usrv" }, { @"EXPORT", @"1" }, { @"BdefFile", @"BinDefinitions.bdefs" }, { @"TPCONFIG", @"Default" } }
            }.Run(true); //Call Script Verify and then Execute via the .Run Extension Method
        }

        //When the Hosting script pulls the description this is what it is pulling. This is required by the Scripting Interface ScriptMethodBase
        public override string Description { get { return "-:TorchTP:-Standard:1.2 Fixes env files for export for central resets"; } }

        //Get the Executing Folder from the Environment. This should be the Test Program Path and used in ExecuteScript and ExecuteVerify
        static string currentFolder = Environment.CurrentDirectory;

        int moveCount = 0;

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
                if (Path.GetFileName(currentFolder).ToLower() == "usercode")
                {
                    currentFolder = Path.GetDirectoryName(currentFolder);
                }

                string envFile = Path.Combine(currentFolder, GlobalConfig.GetValuebyKey("ENVFILE"));
                //envFile = Path.Combine(currentFolder, "EnvironmentFile_!ENG!.env"); // for debug

                // get all patterns in the HDST_PAT_PATH variable in the ENV file for this TP
                ENVIRONMENTFILE_ORDERED env = new ENVIRONMENTFILE_ORDERED(ref reply, envFile);

                string supersedePath = @"~HDMT_TP_BASE_DIR\Shared\Common\Supersedes\patterns";
                bool reorderEnv = true;
                bool removeUnusedPATMODIFY = true;
                bool pretranslatedPaths = true;

                if (reorderEnv)
                {
                    List&lt;string&gt; patList = env.GetResolvedVariableValue("HDST_PAT_PATH", new List&lt;string&gt;());

                    // string split options
                    // used to remove the empty entries from the split for _0_, which is used to identify if there is a version
                    // https://docs.microsoft.com/en-us/dotnet/api/system.stringsplitoptions?view=net-6.0
                    var pinobjs = patList.FindAll(x =&gt; Path.GetFileName(x) == @"common_files") // get all paths from the HDST_PAT_PATH env var that end in the common_files directory
                        .Where(x =&gt; Directory.Exists(x)) // filter to entries where the directory exists
                        .SelectMany(x =&gt; Directory.GetFiles(x) // select a list of the files from each directory
                            .Where(y =&gt; y.EndsWith(".pinObj"))) // if they end in .pinObj, meaning they have the .pinObj extension
                                                                // since select is used the files are also grouped by directory in the list
                        .Select(x =&gt; new PinObj { pinobj_path = x, pinobj_subroutine_name = Path.GetFileNameWithoutExtension(x), pinobj_normal_ver = 0, pinobj_internal_ver = "" }).ToList();
                    // this creates a new tuple where the first item is the name of the subroutine and module and the second item is the subroutine version
                    // selectmany explodes the result into a flattened list of tuples containing the name and subroutine version //.SelectMany(x =&gt; x);

                    // get the version of each subroutine using bytes 40 and 41 of the internal header
                    foreach (var pinobj in pinobjs)
                    {
                        string pinobj_path = pinobj.pinobj_path;
                        byte day, month, year, hour, minute, second;
                        byte[] goalbyte = new byte[1];
                        using (var filehandle = File.OpenRead(pinobj_path))
                        {
                            filehandle.Seek(38, SeekOrigin.Begin);
                            filehandle.Read(goalbyte, 0, 1);
                            second = goalbyte[0];
                            filehandle.Read(goalbyte, 0, 1);
                            minute = goalbyte[0];
                            filehandle.Read(goalbyte, 0, 1);
                            hour = goalbyte[0];
                            filehandle.Read(goalbyte, 0, 1);
                            day = goalbyte[0];
                            filehandle.Read(goalbyte, 0, 1);
                            month = goalbyte[0];
                            filehandle.Read(goalbyte, 0, 1);
                            year = goalbyte[0];
                        }

                        pinobj.pinobj_internal_ver = (pinobj.pinobj_internal_datetime = new DateTime(year + 1900, month, day, hour, minute, second)).ToString();
                    }

                    // reorder the list of pinobjs created above and cast them as a list
                    List&lt;string&gt; reordered = ReorderPinobjs(pinobjs.Select(x =&gt; new Tuple&lt;string, long&gt;(x.pinobj_path, ToUnixTimestamp(x.pinobj_internal_datetime))), ref reply).ToList();
                    //List&lt;string&gt; reordered = new List&lt;string&gt;();

                    // cake evalutes HDMT_TP_BASE_DIR, so it can't be written back 1:1 without manually re-writing it
                    patList.RemoveAt(0); // remove evaluated HDMT_TP_BASE_DIR

                    // add the ordered pinobjs to the patlist, putting the ordered ones first and all the rest after
                    List&lt;string&gt; outputPats = reordered.Where(x =&gt; !string.IsNullOrWhiteSpace(x)).Concat(patList.Where(x =&gt; !reordered.Contains(x)).ToList()).ToList();

                    // add the non-evaluated HDMT_TP_BASE_DIR
                    outputPats.Insert(0, supersedePath);

                    // change the HDST_PAT_PATH variable to have the new ordered one we generated
                    env.ReplaceVariableValues("HDST_PAT_PATH", outputPats);

                    reply.LogAndConsoleMessage($"Moved {moveCount} env lines", LogLevel.Pass, ConsoleColor.Gray);
                }

                if (removeUnusedPATMODIFY)
                {
                    //only run if this is an eng TP
                    List&lt;string&gt; files = FileUtilities.FindFiles(ref GlobalSuite._reply, currentFolder, "^.*[.]tpproj$", SearchOption.TopDirectoryOnly);
                    if (files.Count == 1 &amp;&amp; files[0].EndsWith("DEBUG.tpproj") &amp;&amp; env.ContainsVariable("HDMT_TPL_INPUT_FILES"))
                    {
                        List&lt;string&gt; patListPlb = env.GetResolvedVariableValue("HDST_PLIST_PATH", new List&lt;string&gt;());
                        List&lt;string&gt; patList = new List&lt;string&gt;();
                        foreach (string plb in patListPlb)
                        {
                            if (plb.EndsWith("plb"))
                                patList.Add(Path.GetDirectoryName(plb));
                        }

                        List&lt;string&gt; variablesToCommentOut = new List&lt;string&gt;();
                        List&lt;string&gt; patmodifyEnvVars = env.GetListOfVariablenames(@"_PATMODIFY_PATH");
                        using (progressBar bar = new progressBar(patmodifyEnvVars.Count, "Checking PATMODIFY_PATH env variables"))
                        {
                            foreach (string envVar in patmodifyEnvVars)
                            {
                                bar.update(ref reply);
                                List&lt;string&gt; envResolvedVars = env.GetResolvedVariableValue(envVar, new List&lt;string&gt;());
                                if (envResolvedVars.Count &gt; 1)
                                {
                                    reply.LogMessage(envVar + " has more than 1 path - " + string.Join(" ; ", envResolvedVars), LogLevel.Caution);
                                }
                                foreach (string parsedEnvVar in envResolvedVars)
                                {
                                    if (parsedEnvVar.EndsWith("cfg"))
                                    {
                                        string path = Path.GetDirectoryName(parsedEnvVar);
                                        //check if it's a loaded plist path
                                        if (!patList.Contains(path))
                                        {
                                            variablesToCommentOut.Add($"{envVar} = {path}");
                                            env.DeleteVariable(envVar);
                                        }
                                    }
                                }
                            }
                        }
                        if (variablesToCommentOut.Count &gt; 0)
                        {
                            reply.LogAndConsoleMessage($"Commented out {variablesToCommentOut.Count} PATMODIFY paths", LogLevel.Pass, ConsoleColor.Gray);
                            env.AddVariableComments("HDMT_TPL_INPUT_FILES", variablesToCommentOut);
                        }
                    }
                }

                //use pretranslated paths for certain modules
                if (pretranslatedPaths)
                {
                    // !! if soc file changes (pins added/removed/swapped), new pattern revision required for hash !!
                    // (only comments can be changed)
                    // Also contact Shawn P. to enable for TPTorrent to copy pretranslated patterns for a product

                    List&lt;string&gt; paths = env.GetResolvedVariableValue("HDST_PAT_PATH", new List&lt;string&gt;());
                    List&lt;string&gt; foundPaths = new List&lt;string&gt;();
                    foreach (string path in paths)
                    {
                        foundPaths.Add(path);
                    }
                    //Get the path matching my search and replace the string with new data
                    int count = 0;
                    if (foundPaths.Count &gt; 0)
                    {
                        foreach (var path in foundPaths)
                        {
                            //only use pretranslated patterns, remove indv_bin (so TOS does not load if the pretranslated path is missing)
                            if (path.Contains("indv_bin"))
                            {
                                int location = paths.IndexOf(path);
                                paths.Remove(path);
                                paths.Insert(location, path.Replace(@"indv_bin", "5ff535d0")); //soc hash from product env in pattern path directory (after generation), ex. a1234567
                                count++;
                            }
                         	if (path.Contains("common_files"))
                           {
                               int location = paths.IndexOf(path);
                               paths.Remove(path);
                               count++;
                           }
                        }
                    }

                    //Update with the new paths
                    paths[0] = supersedePath; // fix the supersede HDMT_TP_BASE_DIR path
                    reply.LogAndConsoleMessage($"Updated {count} pretranslated pattern paths in env", LogLevel.Pass, ConsoleColor.Gray);
                    env.ReplaceVariableValues("HDST_PAT_PATH", paths);
                }

                if (reorderEnv || pretranslatedPaths)
                {
                    // "HDST_PAT_PATH" resolved removes TORCH_AUTO_PAT_PATH -&gt; remove as not needed
                    string torchPatPath = "TORCH_AUTO_PAT_PATH";
                    if (env.ContainsVariable(torchPatPath))
                    {
                        env.DeleteVariable(torchPatPath);
                    }
                }

                // Save, making a backup (true parameter = make a backup)
                env.Save(true);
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
                //This can be an Info Message, it's warning by default for new scripts
            }
            catch (Exception verifyEX)
            {
                //Log any exceptions and Stop returning that log to the calling function Do not remove
                reply.LogException(verifyEX, new StackFrame(1).GetMethod().ReflectedType.Name);
            }
            //Return Data to calling Script Engine Do not Remove
            return reply;
        }

        // check the ordering between subroutines, to determine if 2 modules need their positions in the ENV file swapped
        public Tuple&lt;string, string&gt; check_ordering(List&lt;List&lt;Tuple&lt;string, string, long&gt;&gt;&gt; check_group)
        {
            var checkit = check_group.SelectMany(x =&gt; x).GroupBy(x =&gt; x.Item2).Select(x =&gt; x.ToList()).ToList();

            foreach (var check in checkit)
            {
                for (int i = 0; i &lt; check.Count - 1; i++)
                {
                    if (check[i].Item3 &lt; check[i + 1].Item3) // if the next module in the list has a lower version than the previous, the order is wrong
                    {
                        return new Tuple&lt;string, string&gt;(check[i].Item1, check[i + 1].Item1); // return the module that should be lower, and the module below it for swapping
                    }
                }
            }

            return null;
        }

        public List&lt;string&gt; ReorderPinobjs(IEnumerable&lt;Tuple&lt;string, long&gt;&gt; pinobjs, ref ScriptReply reply)
        {
            // START MAIN ALGO

            // get a tri-tuple with the directory, subroutine name, and subroutine version
            // subroutine name is used later for circular dependency checking
            var module_sorted = pinobjs.Select(x =&gt; new Tuple&lt;string, string, long&gt;(Path.GetDirectoryName(x.Item1), Path.GetFileName(x.Item1), x.Item2));

            // order the list alphabetically to make reorder reproducable
            module_sorted = module_sorted.OrderBy(x =&gt; x.Item1);

            // order the list highest to lowest based on subroutine version
            module_sorted = module_sorted.OrderByDescending(x =&gt; x.Item3);

            // empty plist catch
            if (module_sorted.Count() == 0)
            {
                return new List&lt;string&gt;();
            }

            // group by modules, because modules can't have their subroutines in the common directory split out
            var grouped_module_sorted = module_sorted.GroupBy(x =&gt; x.Item1).Select(x =&gt; x.ToList()).ToList();

            int reorder_circular_catch = 0; // circular catch stops infinite swap loops, this will normally be a circular dependency cycle, but could be an algorithmic error
            // the idea here is:
            Tuple&lt;string, string&gt; result;
            while ((result = check_ordering(grouped_module_sorted)) != null &amp;&amp; ++reorder_circular_catch &lt; 10000) // stop after 10000 swaps
            { // check the subroutine ordering for correctness each loop iteration
                // if there's an issue, check_ordering will return the modules that need to be swapped
                var first_item_to_move = grouped_module_sorted.Where(x =&gt; x.First().Item1 == result.Item1).First();
                var second_item_to_move = grouped_module_sorted.Where(x =&gt; x.First().Item1 == result.Item2).First();

                var first_item_index = grouped_module_sorted.IndexOf(first_item_to_move);
                var second_item_index = grouped_module_sorted.IndexOf(second_item_to_move);

                // then those modules are swapped here, and the swapping continues until all of the subroutines are ordered
                grouped_module_sorted[first_item_index] = second_item_to_move;
                grouped_module_sorted[second_item_index] = first_item_to_move;
            }

            // compile it down into an easy to parse string list of module names
            List&lt;string&gt; distinct = grouped_module_sorted.SelectMany(x =&gt; x).Select(x =&gt; x.Item1).Distinct().ToList();

            // END MAIN ALGO

            // for logging, compare the distinct to the original ordering
            List&lt;string&gt; original_sorted = pinobjs.Select(x =&gt; Path.GetDirectoryName(x.Item1)).Distinct().ToList();

            // this was an easy way I came up with to figure out exactly what was re-ordered for logging
            // it just indicates which common subroutines were moved above whichever others, which can be useful for debug
            for (int i = 0; i &lt; distinct.Count; i++)
            {
                if (distinct[i] != original_sorted[i])
                {
                    reply.LogMessage(string.Format("{0} was moved above {1} for ENV reordering", distinct[i], original_sorted[i]), LogLevel.Info);
                    moveCount++; //is a global variable
                    original_sorted.Remove(distinct[i]);
                    original_sorted.Insert(i, distinct[i]);
                }
            }

            // START CIRCULAR DEPENDENCY CHECK -- always keep this, it has saved multiple bad reorders from happening

            // this gets the items from module_sorted in the order of distinct, and groups them by subroutine name
            // this is used for circulary dependency checking
            var grouped = distinct.Join(module_sorted, a =&gt; a, b =&gt; b.Item1, (a, b) =&gt; b).GroupBy(x =&gt; x.Item2);

            foreach (var grp in grouped)
            {
                // if, when the subroutine is reordered, the modules are in a different order than from the distinct
                var resort = grp.OrderByDescending(x =&gt; x.Item3);

                bool matching = resort.SequenceEqual(grp);

                if (!matching) // then there is a circular dependency since they should be in the proper order
                {
                    // new circular dependency logging method using the result from the actual ordering algorithm - should be more accurate
                    reply.LogMessage($"Failed to complete ENV Reorder -- Circular Subroutine Dependency on the following modules: {result.Item1} and {result.Item2}", LogLevel.Error);
                    throw new Exception("ENV Reorder Failed"); // bubble up exception to kill the remaining code and prevent ENV file writing
                }
            }
            // END CIRCULAR DEPENDENCY CHECK

            return distinct; // return a list of the sorted modules
        }

        internal class PinObj
        {
            public string pinobj_path { get; set; }
            public string pinobj_subroutine_name { get; set; }
            public int pinobj_normal_ver { get; set; }
            public string pinobj_internal_ver { get; set; }
            public DateTime pinobj_internal_datetime { get; set; }
        }

        //https://gist.github.com/liddellj/980566/edc7efcafcbe735838620de4418983722da32a1c
        public static long ToUnixTimestamp(DateTime d)
        {
            var epoch = d - new DateTime(1970, 1, 1, 0, 0, 0);
            return (long)epoch.TotalSeconds;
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
                GlobalConfig = new GlobalConfigs() { { @"MinVersion", @"1.3.4.739" }, { @"Socket", @"Default" }, { @"Product", @"BMG" }, { @"STPLFILE", @"Default" }, { @"TPLFILE", @"Default" }, { @"ENVFILE", @"Default" }, { @"TOSVERSION", @"Default" }, { @"Subfamily", @"Default" }, { @"BOMGROUP", @"Default" }, { @"PROGRAMTYPE", @"Default" }, { @"BASETPNAME", @"Default" }, { @"DEVICE", @"Default" }, { @"FuseRootDir", @"Default" }, { @"PLISTFILE", @"Default" }, { @"DEDC", @"Default" }, { @"SOCKETFILE", @"Default" }, { @"USRVFILE", @"UservarDefinitions.usrv" }, { @"EXPORT", @"1" }, { @"BdefFile", @"BinDefinitions.bdefs" } }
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
                    //Write Console Error will write the error to the console so that Visual Studio will pick up any messages and display them in the output window
                    reply.WriteConsoleError = true;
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
  <Order>5</Order>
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
                GlobalConfig = new GlobalConfigs() { { @"MinVersion", @"1.3.4.739" }, { @"Socket", @"Default" }, { @"Product", @"BMG" }, { @"STPLFILE", @"Default" }, { @"TPLFILE", @"Default" }, { @"ENVFILE", @"Default" }, { @"TOSVERSION", @"Default" }, { @"Subfamily", @"Default" }, { @"BOMGROUP", @"Default" }, { @"PROGRAMTYPE", @"Default" }, { @"BASETPNAME", @"Default" }, { @"DEVICE", @"Default" }, { @"FuseRootDir", @"Default" }, { @"PLISTFILE", @"Default" }, { @"DEDC", @"Default" }, { @"SOCKETFILE", @"Default" }, { @"USRVFILE", @"UservarDefinitions.usrv" }, { @"EXPORT", @"1" }, { @"BdefFile", @"BinDefinitions.bdefs" }, { @"TPCONFIG", @"Default" } }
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
  <Order>6</Order>
  <ScriptDisabled>1</ScriptDisabled>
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
    //Update the ClassName to your specific Script Name
    public class TRCPython : ScriptMethodBase
    {

        [STAThread]
        static public void Main(string[] args)
        {
            //When Doing Debug Set to a location containing what you are debugging
            currentFolder = @"";

            //Main is called during debug in visual studio as the entry point to the script, it is not required in the final Script
            ScriptReply reply = new TRCPython //Update this to Match Script Name above for debug in VS
            {
                //Define any GlobalConfigurations using collection initializer here when running the script from Visual Studio
                //These Globals can be accessed in Verify or execute by calling GlobalConfig.GetValuebyKey("KEY","DefaultValue");
                //WARNING: Do Not Edit the following line or add additional lines before the closing line (They will be removed), change the Global Variables and Edit the script again to update
                GlobalConfig = new GlobalConfigs() {{@"MinVersion", @"1.3.4.611"}, {@"Socket", @"Default"}, {@"Product", @"MTL"}, {@"STPLFILE", @"Default"}, {@"TPLFILE", @"Default"}, {@"ENVFILE", @"Default"}, {@"TOSVERSION", @"Default"}, {@"Subfamily", @"Default"}, {@"BOMGROUP", @"Default"}, {@"PROGRAMTYPE", @"Default"}, {@"BASETPNAME", @"Default"}, {@"DEVICE", @"Default"}, {@"FuseRootDir", @"Default"}, {@"PLISTFILE", @"Default"}, {@"DEDC", @"Default"}, {@"SOCKETFILE", @"Default"}, {@"USRVFILE", @"UservarDefinitions.usrv"}}
            }.Run(true); //Call Script Verify and then Execute via the .Run Extension Method
        }

        //When the Hosting script pulls the description this is what it is pulling. This is required by the Scripting Interface ScriptMethodBase
        public override string Description { get { return "TRCPython used as a starting point only"; } }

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
                TRCSuite.TRCPython(new TRCPythonConfig());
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
<ScriptObject>
  <Order>7</Order>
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
                GlobalConfig = new GlobalConfigs() { { @"por_tps", @"default" }, { @"TPLFILE", @"default" }, { @"STPLFILE", @"default" }, { @"ENVFILE", @"default" }, { @"PLISTFILE", @"default" }, { @"SOCKETFILE", @"default" }, { @"TRCNAMINGXML", @"default" }, { @"TRCFLOWORDER", @"default" }, { @"MinVersion", @"1.3.4.739" }, { @"Product", @"xxx" }, { @"Socket", @"trcrunner" }, { @"SOCKETSWITCH", @"default" }, { @"EXPORT", @"0" } }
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
                config.CheckAllCharacters = false; //False means check first 4 characters for VIPR name in Prime, default is true and checks all 6 to 10 characters in the regex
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
  <Order>8</Order>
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
                GlobalConfig = new GlobalConfigs() { { @"MinVersion", @"1.3.4.739" }, { @"Socket", @"Default" }, { @"Product", @"BMG" }, { @"STPLFILE", @"Default" }, { @"TPLFILE", @"Default" }, { @"ENVFILE", @"Default" }, { @"TOSVERSION", @"Default" }, { @"Subfamily", @"Default" }, { @"BOMGROUP", @"Default" }, { @"PROGRAMTYPE", @"Default" }, { @"BASETPNAME", @"Default" }, { @"DEVICE", @"Default" }, { @"FuseRootDir", @"Default" }, { @"PLISTFILE", @"Default" }, { @"DEDC", @"Default" }, { @"SOCKETFILE", @"Default" }, { @"USRVFILE", @"UservarDefinitions.usrv" }, { @"EXPORT", @"1" }, { @"BdefFile", @"BinDefinitions.bdefs" }, { @"TPCONFIG", @"Default" } }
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
  <Order>9</Order>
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
                GlobalConfig = new GlobalConfigs() { { @"MinVersion", @"1.3.4.739" }, { @"Socket", @"Default" }, { @"Product", @"BMG" }, { @"STPLFILE", @"Default" }, { @"TPLFILE", @"Default" }, { @"ENVFILE", @"Default" }, { @"TOSVERSION", @"Default" }, { @"Subfamily", @"Default" }, { @"BOMGROUP", @"Default" }, { @"PROGRAMTYPE", @"Default" }, { @"BASETPNAME", @"Default" }, { @"DEVICE", @"Default" }, { @"FuseRootDir", @"Default" }, { @"PLISTFILE", @"Default" }, { @"DEDC", @"Default" }, { @"SOCKETFILE", @"Default" }, { @"USRVFILE", @"UservarDefinitions.usrv" }, { @"EXPORT", @"1" }, { @"BdefFile", @"BinDefinitions.bdefs" } }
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
  <Order>10</Order>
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
                GlobalConfig = new GlobalConfigs() { { @"MinVersion", @"1.3.4.739" }, { @"Socket", @"Default" }, { @"Product", @"BMG" }, { @"STPLFILE", @"Default" }, { @"TPLFILE", @"Default" }, { @"ENVFILE", @"Default" }, { @"TOSVERSION", @"Default" }, { @"Subfamily", @"Default" }, { @"BOMGROUP", @"Default" }, { @"PROGRAMTYPE", @"Default" }, { @"BASETPNAME", @"Default" }, { @"DEVICE", @"Default" }, { @"FuseRootDir", @"Default" }, { @"PLISTFILE", @"Default" }, { @"DEDC", @"Default" }, { @"SOCKETFILE", @"Default" }, { @"USRVFILE", @"UservarDefinitions.usrv" }, { @"EXPORT", @"1" }, { @"BdefFile", @"BinDefinitions.bdefs" } }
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
  <Order>11</Order>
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
                GlobalConfig = new GlobalConfigs() { { @"MinVersion", @"1.3.4.739" }, { @"Socket", @"Default" }, { @"Product", @"BMG" }, { @"STPLFILE", @"Default" }, { @"TPLFILE", @"Default" }, { @"ENVFILE", @"Default" }, { @"TOSVERSION", @"Default" }, { @"Subfamily", @"Default" }, { @"BOMGROUP", @"Default" }, { @"PROGRAMTYPE", @"Default" }, { @"BASETPNAME", @"Default" }, { @"DEVICE", @"Default" }, { @"FuseRootDir", @"Default" }, { @"PLISTFILE", @"Default" }, { @"DEDC", @"Default" }, { @"SOCKETFILE", @"Default" }, { @"USRVFILE", @"UservarDefinitions.usrv" }, { @"EXPORT", @"1" }, { @"BdefFile", @"BinDefinitions.bdefs" } }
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
  <Order>12</Order>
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
    //Update the ClassName to your specific Script Name
    public class GFXTAGS : ScriptMethodBase
    {

        [STAThread]
        static public void Main(string[] args)
        {
            //When Doing Debug Set to a location containing what you are debugging
            currentFolder = @"";

            //Main is called during debug in visual studio as the entry point to the script, it is not required in the final Script
            ScriptReply reply = new GFXTAGS //Update this to Match Script Name above for debug in VS
            {
                //Define any GlobalConfigurations using collection initializer here when running the script from Visual Studio
                //These Globals can be accessed in Verify or execute by calling GlobalConfig.GetValuebyKey("KEY","DefaultValue");
                //WARNING: Do Not Edit the following line or add additional lines before the closing line (They will be removed), change the Global Variables and Edit the script again to update
                GlobalConfig = new GlobalConfigs() { { @"MinVersion", @"1.3.4.739" }, { @"Socket", @"Default" }, { @"Product", @"BMG" }, { @"STPLFILE", @"Default" }, { @"TPLFILE", @"Default" }, { @"ENVFILE", @"Default" }, { @"TOSVERSION", @"Default" }, { @"Subfamily", @"Default" }, { @"BOMGROUP", @"Default" }, { @"PROGRAMTYPE", @"Default" }, { @"BASETPNAME", @"Default" }, { @"DEVICE", @"Default" }, { @"FuseRootDir", @"Default" }, { @"PLISTFILE", @"Default" }, { @"DEDC", @"Default" }, { @"SOCKETFILE", @"Default" }, { @"USRVFILE", @"UservarDefinitions.usrv" }, { @"EXPORT", @"1" }, { @"BdefFile", @"BinDefinitions.bdefs" }, { @"TPCONFIG", @"Default" } }
            }.Run(true); //Call Script Verify and then Execute via the .Run Extension Method
        }

        //When the Hosting script pulls the description this is what it is pulling. This is required by the Scripting Interface ScriptMethodBase
        public override string Description { get { return "BlankScript used as a starting point only"; } }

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
                reply.LogMessage("Starting GFX Tags report", LogLevel.Info);
                currentFolder = Environment.CurrentDirectory;
                string program = currentFolder + "\\UserCode\\GFX_Tags\\GFX_Tags.exe";
                string argvs = @".\UserCode\GFX_Tags\modules.txt .\Modules\TPI_AGG\TPI_AGG.mtpl .\UserCode\GFX_Tags\ignore.txt";
                ProcessStartInfo startInfo = new ProcessStartInfo(program);
                startInfo.Arguments = argvs;
                //startInfo.CreateNoWindow = true;
                startInfo.RedirectStandardOutput = true;
                startInfo.UseShellExecute = false;
                var process = Process.Start(startInfo);
                process.WaitForExit();
                if (process.ExitCode != 0){
                	//reply.LogMessage("GFX Tags report generated with errors", LogLevel.Error);
                	reply.LogMessage("GFX Tags report generated with errors", LogLevel.Info);
                }
                else{
                	reply.LogMessage("GFX Tags report generated", LogLevel.Info);
            	}
            }
            catch (Exception executeEX)
            {
                //Log any exceptions and Stop returning that log to the calling function Do not remove
                reply.LogException(executeEX, new StackFrame(1).GetMethod().ReflectedType.Name);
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
 * Change Log
 * v1.0 - Initial Release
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
    public class DffMvTP : ScriptMethodBase
    {

        [STAThread]
        static public void Main(string[] args)
        {
            //When Doing Debug Set to a location containing what you are debugging
            currentFolder = @"";

            //Main is called during debug in visual studio as the entry point to the script, it is not required in the final Script
            ScriptReply reply = new DffMvTP //Update this to Match Script Name above for debug in VS
            {
                //Define any GlobalConfigurations using collection initializer here when running the script from Visual Studio
                //These Globals can be accessed in Verify or execute by calling GlobalConfig.GetValuebyKey("KEY","DefaultValue");
                //WARNING: Do Not Edit the following line or add additional lines before the closing line (They will be removed), change the Global Variables and Edit the script again to update
                GlobalConfig = new GlobalConfigs() { { @"MinVersion", @"1.3.4.739" }, { @"Socket", @"Default" }, { @"Product", @"BMG" }, { @"STPLFILE", @"Default" }, { @"TPLFILE", @"Default" }, { @"ENVFILE", @"Default" }, { @"TOSVERSION", @"Default" }, { @"Subfamily", @"Default" }, { @"BOMGROUP", @"Default" }, { @"PROGRAMTYPE", @"Default" }, { @"BASETPNAME", @"Default" }, { @"DEVICE", @"Default" }, { @"FuseRootDir", @"Default" }, { @"PLISTFILE", @"Default" }, { @"DEDC", @"Default" }, { @"SOCKETFILE", @"Default" }, { @"USRVFILE", @"UservarDefinitions.usrv" }, { @"EXPORT", @"1" }, { @"BdefFile", @"BinDefinitions.bdefs" }, { @"TPCONFIG", @"Default" } }
            }.Run(true); //Call Script Verify and then Execute via the .Run Extension Method
        }

        //When the Hosting script pulls the description this is what it is pulling. This is required by the Scripting Interface ScriptMethodBase
        public override string Description { get { return "-:TorchTP:-Standard:1.0 DffMvTP turn DFF KILL off for missing modules in MV TPs"; } }

        //Get the Executing Folder from the Environment. This should be the Test Program Path and used in ExecuteScript and ExecuteVerify
        static string currentFolder = Environment.CurrentDirectory;

        public override ScriptReply ExecuteVerify(ScriptReply reply)
        {
            try
            {
                string stplFile = GlobalConfig.GetValuebyKey(GlobalSuite.Globals.STPLFILE);
                TpExportToolsConfig config = new TpExportToolsConfig();
                config.ModulesToAlwaysIgnore = new List&lt;string&gt;() { "TPI_DFF" }; //optional config. Default is empty list.
                //config.PrintIgnoredModules = true; //default is true, prints out ignored modules to the console
                //config.ModuleCheck = new List&lt;string&gt;() { "ARR", "SCN" }; //overrides default list of modules where if 2+ match DFF will stay how it is setup. Default is ARR/FUN/SCN

                TpExportTools export = new TpExportTools(ref reply, config, currentFolder);
                export.DffMvTP(stplFile);
            }
            catch (Exception verifyEX)
            {
                //Log any exceptions and Stop returning that log to the calling function Do not remove
                reply.LogException(verifyEX, new StackFrame(1).GetMethod().ReflectedType.Name);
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
    public class ReportPAS : ScriptMethodBase
    {

        [STAThread]
        static public void Main(string[] args)
        {
            //When Doing Debug Set to a location containing what you are debugging
            currentFolder = @"";

            //Main is called during debug in visual studio as the entry point to the script, it is not required in the final Script
            ScriptReply reply = new ReportPAS //Update this to Match Script Name above for debug in VS
            {
                //Define any GlobalConfigurations using collection initializer here when running the script from Visual Studio
                //These Globals can be accessed in Verify or execute by calling GlobalConfig.GetValuebyKey("KEY","DefaultValue");
                //WARNING: Do Not Edit the following line or add additional lines before the closing line (They will be removed), change the Global Variables and Edit the script again to update
                GlobalConfig = new GlobalConfigs() { { @"por_tps", @"default" }, { @"TPCONFIG", @"default" }, { @"TPLFILE", @"default" }, { @"STPLFILE", @"default" }, { @"ENVFILE", @"default" }, { @"PLISTFILE", @"default" }, { @"SOCKETFILE", @"default" }, { @"TRCNAMINGXML", @"default" }, { @"TRCFLOWORDER", @"default" }, { @"MinVersion", @"1.3.4.919" }, { @"SOCKETSWITCH", @"default" }, { @"EXPORT", @"0" }, { @"USRVFILE", @"default" } }
            }.Run(true); //Call Script Verify and then Execute via the .Run Extension Method
        }

        //When the Hosting script pulls the description this is what it is pulling. This is required by the Scripting Interface ScriptMethodBase
        public override string Description { get { return "-:TorchTP:-Standard:1.0 ReportPAS creates reports consumed by external tools"; } }

        //Get the Executing Folder from the Environment. This should be the Test Program Path and used in ExecuteScript and ExecuteVerify
        static string currentFolder = Environment.CurrentDirectory;

        public override ScriptReply ExecuteVerify(ScriptReply reply)
        {
            try
            {
                ReportSuiteConfiguration config = new ReportSuiteConfiguration();
                ReportSuite.ReportPAS(config);
            }
            catch (Exception verifyEX)
            {
                //Log any exceptions and Stop returning that log to the calling function Do not remove
                reply.LogException(verifyEX, new StackFrame(1).GetMethod().ReflectedType.Name);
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

using System;
using System.Windows.Forms;
using System.Collections.Generic;
using Cake.Scripting;
using Cake.Scripting.OTPL;
using System.IO;
using System.Text.RegularExpressions;
using System.Linq;
using System.Threading;
using System.Xml;
using System.Xml.Linq;
using System.Diagnostics;

namespace Scripting
{
    public class BuildRenameUMV : ScriptMethodBase
    {

        [STAThread]
        public static void Main(string[] args)
        {
            //When Doing Debug Set to a location containing what you are debugging
            currentFolder = @"";

            //Main is called during debug in visual studio as the entry point to the script, it is not required in the final Script
            ScriptReply reply = new BuildRenameUMV //Update this to Match Script Name above for debug in VS
            {
                //Define any GlobalConfigurations using collection initializer here when running the script from Visual Studio
                //These Globals can be accessed in Verify or execute by calling GlobalConfig.GetValuebyKey("KEY","DefaultValue");
                //WARNING: Do Not Edit the following line or add additional lines before the closing line (They will be removed), change the Global Variables and Edit the script again to update
                GlobalConfig = new GlobalConfigs() { { @"MinVersion", @"1.3.4.739" }, { @"Socket", @"Default" }, { @"Product", @"BMG" }, { @"STPLFILE", @"Default" }, { @"TPLFILE", @"Default" }, { @"ENVFILE", @"Default" }, { @"TOSVERSION", @"Default" }, { @"Subfamily", @"Default" }, { @"BOMGROUP", @"Default" }, { @"PROGRAMTYPE", @"Default" }, { @"BASETPNAME", @"Default" }, { @"DEVICE", @"Default" }, { @"FuseRootDir", @"Default" }, { @"PLISTFILE", @"Default" }, { @"DEDC", @"Default" }, { @"SOCKETFILE", @"Default" }, { @"USRVFILE", @"UservarDefinitions.usrv" }, { @"EXPORT", @"1" }, { @"BdefFile", @"BinDefinitions.bdefs" } }
            }.Run(true); //Call Script Verify and then Execute via the .Run Extension Method
        }

        //When the Hosting script pulls the description this is what it is pulling
        public override string Description { get { return "-:TorchTP:-Standard:1.0 Renames TP to a unique name for Trace &amp; DB purposes"; } }

        //Get the Executing Folder from the Environment. This should be the Test Program Path and used in ExecuteScript and ExecuteVerify
        static string currentFolder = Environment.CurrentDirectory;

        public override ScriptReply ExecuteVerify(ScriptReply reply)
        {
            try
            {
                TpExportToolsConfig config = new TpExportToolsConfig();
                config.CreateLoadMyTp = true;
                // config.DefaultEvgInitString = "TPI_BASE::CTRL_X_INIT_K_INIT_X_X_X_X"; //for LoadMyTP script PGMemoryDump. TOS 3.10+ prints this at the end of load. Only needed if TP still uses EVG
                config.DefaultPrimeInitString = "TPI_BASE::CTRL_X_INIT_K_INIT_X_X_X_X_PRIME_VERIFY"; // Your Prime Instance init instance name goes here. Used by PGMemoryDump for 100% prime memory dumps
                config.UsePrimeInit = true;
                TpExportTools export = new TpExportTools(ref reply, config, currentFolder);
                export.BuildRename_UMV(GlobalConfig);
            }

            catch (Exception verifyEX)
            {
                //Log any exceptions and Stop returning that log to the calling function Do not remove
                reply.LogException(verifyEX, new StackFrame(1).GetMethod().ReflectedType.Name);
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
            }
            //Return Data to calling Script Engine Do not Remove
            return reply;
        }
    }
}</Script>
</ScriptObject>
</Cake>
