<Cake OriginalMD5="01526609dc07560b453cd96006f0cb6a" CurrentMD5="30ec8c784dd1364d456bc8545d4e7b14" SaveUser="milesyou" LastSaveTime="6/27/2025 3:06:33 PM">
<Settings>
<ScriptOwner>Unknown</ScriptOwner>
</Settings>
<GlobalConfigs>
  <Config>
    <Key>Product</Key>
    <Value>Default</Value>
  </Config>
  <Config>
    <Key>Socket</Key>
    <Value>PatternLockMConfig</Value>
  </Config>
  <ScriptObject>
    <Order>-999</Order>
    <ScriptDisabled>1</ScriptDisabled>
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
            GlobalConfigs GlobalConfigDebug = new GlobalConfigs()  {{"Socket", "SDx"}, {"Product", "SKL"}};

            //Main is called during debug in visual studio as the entry point to the script, it is not required in the final Script
            ScriptReply reply = new GlobalConfigScript
            { }.ExecuteGlobalScript(ref GlobalConfigDebug, true); //Call Script Verify and then Execute via the .Run Extension Method
        }

        //When the Hosting script pulls the description this is what it is pulling. This is required by the Scripting Interface ScriptMethodBase
        public override string Description { get { return "GlobalConfigScript used as a starting point only"; } }

        //Get the Executing Folder from the Environment. This should be the Test Program Path and used in ExecuteScript and ExecuteVerify
        static string currentFolder = Environment.CurrentDirectory;

        public override Cake.Scripting.ScriptReply ExecuteGlobalUpdate(ScriptReply reply, ref GlobalConfigs GlobalConfig)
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
}</Script>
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
using System.Collections.Generic;

// CakeBaseFileStandard 1.0

namespace Scripting
{
    //Update the ClassName to your specific Script Name
    public class CheckPatternLockMconfig : ScriptMethodBase
    {

        [STAThread]
        static public void Main(string[] args)
        {
            //When Doing Debug Set to a location containing what you are debugging
            currentFolder = @"C:\Users\milesyou\Docs\TorchTPs\Eng\Base_C68\UserCode";

            //Main is called during debug in visual studio as the entry point to the script, it is not required in the final Script
            ScriptReply reply = new CheckPatternLockMconfig //Update this to Match Script Name above for debug in VS
            {
                //Define any GlobalConfigurations using collection initializer here when running the script from Visual Studio
                //These Globals can be accessed in Verify or execute by calling GlobalConfig.GetValuebyKey("KEY","DefaultValue");
                //WARNING: Do Not Edit the following line or add additional lines before the closing line (They will be removed), change the Global Variables and Edit the script again to update
                GlobalConfig = new GlobalConfigs() { { @"Product", @"Default" }, { @"Socket", @"PatternLockMConfig" } }
            }.Run(true); //Call Script Verify and then Execute via the .Run Extension Method
        }

        //When the Hosting script pulls the description this is what it is pulling. This is required by the Scripting Interface ScriptMethodBase
        public override string Description { get { return "CheckPatternLockMconfig used as a starting point only"; } }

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
                //Do some basic Checks and settings for dealing with a TORCH Test Program
                if (currentFolder.ToUpper().EndsWith("USERCODE"))
                { 
                    //Set the folder back 1 directory
                    currentFolder = Path.GetDirectoryName(currentFolder);
                    Environment.CurrentDirectory = currentFolder;
                }
                TpExportToolsConfig tpToolConfig = new TpExportToolsConfig();
                if (GlobalConfig.Configurations.ContainsKey("HideUI"))
                {
                    tpToolConfig.ShowCakeWindowOnError = false; // for runners
                }

                TpExportTools export = new TpExportTools(ref reply, tpToolConfig, currentFolder);
                export.CheckMConfigStatus();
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
</Cake>
