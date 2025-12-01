namespace SCN_SOC
{
	using System;
	using Prime.ConsoleService;
	using Prime.DatalogService;
	using Prime.DatalogService.DatalogSpec;
	using Prime.SharedStorageService;
	using System.Collections.Generic;

	public class Callbacks
	{
		public void BuildGDDRRGString()
		{
			/* Sample GDDR RG String:
			 * allpass = "000000";
			 * 1) Read 18G Result
			 * 2) Read 16G Result
			 * 3) Read 14G Result
			 * 4) Encode RG bitstring result
			 * 5) Write outgoing shared storage
			 */

			// Define shared storage token names from which to fetch GDDR Result values.
			const string sGDDR18GTokenToRead = "STUCKAT_MCDDR_HRY_K_BEGIN_SSN_X_NOM_LFM_PPE_18G";
			const string sGDDR16GTokenToRead = "STUCKAT_MCDDR_HRY_K_BEGIN_SSN_X_NOM_LFM_PPE_16G";
			const string sGDDR14GTokenToRead = "STUCKAT_MCDDR_HRY_K_BEGIN_SSN_X_NOM_LFM_PPE_14G";
			
			// Define shared storage token names to store updated SREC results.
			const string sGDDRCombinedTokenToWrite = "SCNSOC_RGSTRING_GDDR";

			// Define token-value input strings.
			string sGDDR18GResultIn = null;
			string sGDDR16GResultIn = null;
			string sGDDR14GResultIn = null;
			
			// Define encode strings.
			string s18GEncode = null;
			string s16GEncode = null;
			string s14GEncode = null;
			
			// Define token-value output strings.
			string sGDDRCombinedResultOut = null;

			// Fetch GDDR results from storage.
			sGDDR18GResultIn = Prime.Services.SharedStorageService.GetStringRowFromTable(sGDDR18GTokenToRead, Context.DUT);
			sGDDR16GResultIn = Prime.Services.SharedStorageService.GetStringRowFromTable(sGDDR16GTokenToRead, Context.DUT);
			sGDDR14GResultIn = Prime.Services.SharedStorageService.GetStringRowFromTable(sGDDR14GTokenToRead, Context.DUT);
			if (sGDDR18GResultIn.Length != 6 || sGDDR16GResultIn.Length != 6 || sGDDR14GResultIn.Length != 6)
            {
				throw new Exception(ex);
            }

			// Process and encode GDDR results
			s18GEncode = EncodeResult(sGDDR18GResultIn);
			s16GEncode = EncodeResult(sGDDR16GResultIn);
			s14GEncode = EncodeResult(sGDDR14GResultIn);
			
			// Combine encoded results.
			sGDDRCombinedResultOut = s18GEncode + s16GEncode + s14GEncode;
			
			// Write combined result to shared storage.
			Prime.Services.SharedStorageService.InsertRowAtTable(sGDDRCombinedTokenToWrite, sGDDRCombinedResultOut, Context.DUT);

			return;
		}
		
		string EncodeResult(string input)
		{
			string retstring = null;
			
			string sCH01 = input.Substring(0,4);
			string sCH45 = input.Substring(4);
			
			if (sCH01.Contains("1"))
			{
				retstring = "11";
			}
			else if (sCH45.Contains("1"))
			{
				retstring = "01";
			}
			else
			{
				retstring = "00";
			}
			
			return retstring;
		}

		void PrintToituff(string testName = "CustomTname", string postName = "TnamePostfix", string data = "Data")
        {
			var ituffWriter = Prime.Services.DatalogService.GetItuffStrgvalWriter();
			ituffWriter.SetTnamePostfix(postName);
			ituffWriter.SetCustomTname(testName);
			ituffWriter.SetData(data);

			Prime.Services.DatalogService.WriteToItuff(ituffWriter);
		}
	}
}