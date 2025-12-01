namespace CALLBACK_ARR_DE
{
	using System;
    using System.Collections.Generic;
	using System.IO;
	using Prime.ConsoleService;
	using Prime.DatalogService;
	using Prime.DatalogService.DatalogSpec;
	using Prime.SharedStorageService;
    using Prime.SessionService;

	public class CLASS_ARR_DE
	{

		public string PostProcessDERepair()
		{
			// global variables
			List<string> repairStringList = new List<string>();
			string DE_repair_string_binary = "";
			string DE_repair_string_hex = "";
			int UsedRepairCount = 0;
			string repairStringKey = "DE_ARR_REPAIR";
            var sessionContext = Prime.Base.ServiceStore<ISessionService>.Service.GetCurrentThreadSessionContextContainer();
            
			// get repair string data from GSDS
			string repairStringFromGSDS = Prime.Services.SharedStorageService.GetRowFromTable<string>(repairStringKey, Context.DUT, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] REPAIR STRING: " + repairStringKey, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] VALUE: " + repairStringFromGSDS, sessionContext);

			// chop up repair string into 32 bit chunks, replacing unused fuses with 0's
			UsedRepairCount = ChopUpRepairString(ref repairStringFromGSDS, repairStringList, 32, 20);
			Prime.Services.SharedStorageService.InsertRowAtTable("DE_ARR_REPAIR", repairStringFromGSDS, Context.DUT, ResetPolicy.RESET_AT_DEVICE_START, sessionContext);

			// fill DE_repair string and DE_repair_string_hex
			DE_repair_string_binary = FillRepairStringBinary(repairStringList, DE_repair_string_binary);
			DE_repair_string_hex = FillRepairStringHex(repairStringList, DE_repair_string_hex);

			// store repair strings in GSDS
			Prime.Services.SharedStorageService.InsertRowAtTable("DE_ARR_REPAIR_DIRECT", DE_repair_string_binary, Context.DUT, ResetPolicy.RESET_AT_DEVICE_START, sessionContext);
			Prime.Services.SharedStorageService.InsertRowAtTable("DFF_SDER", DE_repair_string_hex, Context.DUT, ResetPolicy.RESET_AT_DEVICE_START, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] DE_ARR_REPAIR_DIRECT: " + DE_repair_string_binary, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] DFF_SDER: " + DE_repair_string_hex, sessionContext);
			
			// print used repairs to ituff
			PrintToItuff("_USED_REPAIRS", UsedRepairCount.ToString());

			return "1";
		}

		public string PreProcessDERepair()
		{
			// global variables
			string repairDFFKey = "DFF_SDER";
			List<string> binaryChunks = new List<string>();
			string repairStringForPacre = "";
			int UsedRepairCount = 0;
            var sessionContext = Prime.Base.ServiceStore<ISessionService>.Service.GetCurrentThreadSessionContextContainer();
            
			// get repair string data from GSDS
			string DFF_hex = Prime.Services.SharedStorageService.GetRowFromTable<string>(repairDFFKey, Context.DUT, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] DFF: " + repairDFFKey, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] VALUE: " + DFF_hex, sessionContext);
			// convert DFF SDER to binary
			string DFF_binary = ConvertDFFtoBinary(DFF_hex);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] HEX2BIN: " + DFF_binary, sessionContext);
			// chop up repair string so we can check for unsed fuse
			ChopUpDFFstring(DFF_binary, binaryChunks, 32);

			// check for unused fuse and replace with x's
			foreach (string chunk in binaryChunks)
			{
				if (chunk == "00000000000000000000000000000000")
				{
					repairStringForPacre += "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx";
				}
				else
				{
					repairStringForPacre += chunk;
					UsedRepairCount++;
				}
			}

			// store repair strings in GSDS
			Prime.Services.SharedStorageService.InsertRowAtTable("DE_ARR_REPAIR_DIRECT", DFF_binary, Context.DUT, ResetPolicy.RESET_AT_DEVICE_START, sessionContext);
			Prime.Services.SharedStorageService.InsertRowAtTable("DE_ARR_REPAIR", repairStringForPacre, Context.DUT, ResetPolicy.RESET_AT_DEVICE_START, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] DE_ARR_REPAIR_DIRECT: " + DFF_binary, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] DE_ARR_REPAIR: " + repairStringForPacre, sessionContext);

			// print values to ituff (for now)
			PrintToItuff("_USED_REPAIRS", UsedRepairCount.ToString());

			return "1";
		}

		void PrintToItuff(string postName, string data)
		{
            var sessionContext = Prime.Base.ServiceStore<ISessionService>.Service.GetCurrentThreadSessionContextContainer();
			var ituffWriter = Prime.Services.DatalogService.GetItuffStrgvalWriter();
			ituffWriter.SetTnamePostfix(postName);
			ituffWriter.SetData(data);
			Prime.Services.DatalogService.WriteToItuff(ituffWriter,sessionContext);
		}

		string BinaryToDecimal(string binaryStr)
		{
			int decimalNumber = Convert.ToInt32(binaryStr, 2);
			return decimalNumber.ToString();
		}

		string ReverseString(string s)
		{
			// Convert to char array, then call Array.Reverse.
			// ... Finally use string constructor on array.
			char[] array = s.ToCharArray();
			Array.Reverse(array);
			return new string(array);
		}
		
		int ChopUpRepairString(ref string repairString, List<string> repairStringList, int chunkLength, int totalChunks)
		{
			int UsedFuseCount = 0;
            var sessionContext = Prime.Base.ServiceStore<ISessionService>.Service.GetCurrentThreadSessionContextContainer();            
			// account for NOFUSE scenario
			if (repairString == "NOFUSE")
			{
				repairString = new string('x', chunkLength * totalChunks);
			}
            var repairStringDebug = repairString;
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] Repair String Value: " + repairStringDebug, sessionContext);
			int numRepairStrings = repairString.Length / chunkLength;
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] Number of Fuses:" + numRepairStrings, sessionContext);
			for (int i = 0; i < numRepairStrings; i++)
			{
				// get 32 bit chunk
				string chunk = repairString.Substring(i * chunkLength, chunkLength);
				// add to list if not unsed fuse
				if (chunk != "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx")
				{
					repairStringList.Add(chunk);
					UsedFuseCount++;
				}
				// if unused fuse, change it to all 0's
				else
				{
					string zeros = new string('0', chunkLength);
					repairStringList.Add(zeros);
				}
			}
			return UsedFuseCount;
		}

		string FillRepairStringBinary(List<string> repairStringList, string repairStringBinary)
		{
			foreach (string chunk in repairStringList)
			{
				repairStringBinary += chunk;
			}
			return repairStringBinary;
		}

		string FillRepairStringHex(List<string> repairStringList, string repairStringHex)
		{
			foreach (string chunk in repairStringList)
			{
				// convert binary->dec->hex and put in hex string
				string chunkDec = BinaryToDecimal(chunk);
				int chunkDecInt = Int32.Parse(chunkDec);
				string chunkHex = chunkDecInt.ToString("X");
				// need to pad with zeros if value is zero, by default converts 0000 to 0
				if (chunkHex == "0")
				{
					chunkHex = "00000000";
				}
				repairStringHex += chunkHex;
			}
			return repairStringHex;
		}

		void ChopUpDFFstring(string repairString, List<string> repairStringList, int chunkLength)
		{
            var sessionContext = Prime.Base.ServiceStore<ISessionService>.Service.GetCurrentThreadSessionContextContainer();
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] Repair String Value: " + repairString, sessionContext);
			int numRepairStrings = repairString.Length / chunkLength;
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] Number of Fuses:" + numRepairStrings, sessionContext);
			for (int i = 0; i < numRepairStrings; i++)
			{
				// get chunk
				string chunk = repairString.Substring(i * chunkLength, chunkLength);
				repairStringList.Add(chunk);
			}
		}

		string ConvertDFFtoBinary(string dff_hex)
		{
			string dff_binary = "";

			foreach (char hexChar in dff_hex)
			{
				dff_binary += HexCharToBinary(hexChar);
			}

			return dff_binary;
		}

		string HexCharToBinary(char hex)
		{
			string binary = "";
			switch (hex)
			{
				case '0':
					binary = "0000";
					break;
				case '1':
					binary = "0001";
					break;
				case '2':
					binary = "0010";
					break;
				case '3':
					binary = "0011";
					break;
				case '4':
					binary = "0100";
					break;
				case '5':
					binary = "0101";
					break;
				case '6':
					binary = "0110";
					break;
				case '7':
					binary = "0111";
					break;
				case '8':
					binary = "1000";
					break;
				case '9':
					binary = "1001";
					break;
				case 'A':
					binary = "1010";
					break;
				case 'B':
					binary = "1011";
					break;
				case 'C':
					binary = "1100";
					break;
				case 'D':
					binary = "1101";
					break;
				case 'E':
					binary = "1110";
					break;
				case 'F':
					binary = "1111";
					break;
				default:
					binary = "0000";
					break;
			}
			return binary;
		}	
	}
}