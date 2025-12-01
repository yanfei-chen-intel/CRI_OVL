namespace CALLBACK_ARR_GT
{
	using System;
    using System.Collections.Generic;
	using System.IO;
	using Prime.ConsoleService;
	using Prime.DatalogService;
	using Prime.DatalogService.DatalogSpec;
	using Prime.SharedStorageService;
    using Prime.SessionService;

	public class CLASS_ARR_GT
	{

		public string PostProcessGTRepair()
		{
			// list of EIDs in each category
			string[] MEDIA_AG = new string[] {"7825", "7826", "7827", "7828", "7829", "7830", "7831", "7832", "7833", "7834", "7835", "7836", "7837", "7838", "7839", "7840", "7841", "7842", "7843", "7844", "7845", "8081", "8082" };
			string[] MEDIA_SCMI0 = new string[] {"7680", "7681", "7682", "7683", "7684", "7685", "7687", "7688", "7689", "7690", "7691", "7692", "7693", "7694", "7695", "7696", "7697", "7698", "7699", "7700", "7701", "7702", "7703", "7704", "7705", "7706", "7707", "7708", "7709", "7710", "7711", "7712", "7713", "7714", "7715", "7716", "7717", "7718", "7719", "7720", "7721", "7722", "7723", "7724", "7725", "7726", "7727", "7728", "7729", "7730", "7731", "7732", "7733", "7734", "7735", "7736", "7737", "7738", "7739", "7740", "7741", "7742", "7743", "7744", "7745", "7746", "7747", "7748", "7749", "7750", "7751", "7752", "7753", "7754", "7755", "7756", "7757", "7758", "7759", "7760", "7761", "7762", "7763", "7764", "7765", "7766", "7767", "7768", "7769", "7770", "7771", "7772", "7773", "7774", "7775", "7776", "7777", "7778", "7779", "7780", "7781", "7782", "7783", "7784", "7785", "7786", "7787", "7788", "7789", "7790", "7791", "7792", "7793", "7794", "7795", "7796", "7797", "7798", "7799", "7800", "7801", "7802", "7803", "7804", "7805", "7806", "7807", "7808", "7809", "7810", "7811", "7812", "7813", "7814", "7815", "7816", "7817", "7818", "7819", "7820", "7821", "7822", "7823", "7824" };
			string[] MEDIA_SCMI1 = new string[] {"7936", "7937", "7938", "7939", "7940", "7941", "7943", "7944", "7945", "7946", "7947", "7948", "7949", "7950", "7951", "7952", "7953", "7954", "7955", "7956", "7957", "7958", "7959", "7960", "7961", "7962", "7963", "7964", "7965", "7966", "7967", "7968", "7969", "7970", "7971", "7972", "7973", "7974", "7975", "7976", "7977", "7978", "7979", "7980", "7981", "7982", "7983", "7984", "7985", "7986", "7987", "7988", "7989", "7990", "7991", "7992", "7993", "7994", "7995", "7996", "7997", "7998", "7999", "8000", "8001", "8002", "8003", "8004", "8005", "8006", "8007", "8008", "8009", "8010", "8011", "8012", "8013", "8014", "8015", "8016", "8017", "8018", "8019", "8020", "8021", "8022", "8023", "8024", "8025", "8026", "8027", "8028", "8029", "8030", "8031", "8032", "8033", "8034", "8035", "8036", "8037", "8038", "8039", "8040", "8041", "8042", "8043", "8044", "8045", "8046", "8047", "8048", "8049", "8050", "8051", "8052", "8053", "8054", "8055", "8056", "8057", "8058", "8059", "8060", "8061", "8062", "8063", "8064", "8065", "8066", "8067", "8068", "8069", "8070", "8071", "8072", "8073", "8074", "8075", "8076", "8077", "8078", "8079", "8080" };

			// global variables
			List<string> repairStringList = new List<string>();
			List<string> repairEidList = new List<string>();
			string MEDIA_AG_binary = "";
			string MEDIA_AG_hex = "";
			int MEDIA_AG_count = 0;
			string MEDIA_SCMI0_binary = "";
			string MEDIA_SCMI0_hex = "";
			int MEDIA_SCMI0_count = 0;
			string MEDIA_SCMI1_binary = "";
			string MEDIA_SCMI1_hex = "";
			int MEDIA_SCMI1_count = 0;
			string RENDER_binary = "";
			string RENDER_virtual = "";
			string RENDER_hex = "";
			string RENDER_virtual_hex = "";
			int RENDER_count = 0;
			int RENDER_virtual_count = 0;
            var sessionContext = Prime.Base.ServiceStore<ISessionService>.Service.GetCurrentThreadSessionContextContainer();

			// get repair string data from GSDS
			string repairStringFromGSDS = Prime.Services.SharedStorageService.GetRowFromTable<string>("GT_ARR_REPAIR", Context.DUT, sessionContext);
			int TotalUsedRepairCount = CountUsedRepairs(repairStringFromGSDS, 32);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] REPAIR STRING: GT_ARR_REPAIR", sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] VALUE: " + repairStringFromGSDS, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] COUNT: " + TotalUsedRepairCount, sessionContext);
			
			// chop up repair string to get eids
			ChopUpRepairString(ref repairStringFromGSDS, repairStringList, 32, 140);
			Prime.Services.SharedStorageService.InsertRowAtTable("GT_ARR_REPAIR", repairStringFromGSDS, Context.DUT, ResetPolicy.RESET_AT_DEVICE_START, sessionContext);
			GetEIDsFromRepairStrings(repairStringList, repairEidList);

			// look up category of eids and place eid's binary and hex value accordingly
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] --- FUSE / EID ---", sessionContext);
			for (int i=0; i < repairStringList.Count; i++)
            {
				Prime.Services.ConsoleService.PrintDebug(() => "[Debug] " + repairStringList[i] + " " + repairEidList[i], sessionContext);
				if (CheckCategory(MEDIA_AG, repairEidList[i]))
				{
					MEDIA_AG_count++;
					MEDIA_AG_binary += repairStringList[i];
					MEDIA_AG_hex += ConvertBinaryStringToHexString(repairStringList[i], 8);
				}
				else if (CheckCategory(MEDIA_SCMI0, repairEidList[i]))
				{
					MEDIA_SCMI0_count++;
					MEDIA_SCMI0_binary += repairStringList[i];
					MEDIA_SCMI0_hex += ConvertBinaryStringToHexString(repairStringList[i], 8);
				}
				else if (CheckCategory(MEDIA_SCMI1, repairEidList[i]))
                {
					MEDIA_SCMI1_count++;
					MEDIA_SCMI1_binary += repairStringList[i];
					MEDIA_SCMI1_hex += ConvertBinaryStringToHexString(repairStringList[i], 8);
				}
				else
                {
					RENDER_count++;
					RENDER_binary += repairStringList[i];
					RENDER_hex += ConvertBinaryStringToHexString(repairStringList[i], 8);
				}
			}
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] --- NOT PADDED OR TRUNCATED ---", sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] MEDIA_AG - 4 REPAIRS", sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] BINARY: " + MEDIA_AG_binary, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] HEX: " + MEDIA_AG_hex, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] COUNT: " + MEDIA_AG_count, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] MEDIA_SCMI0 - 8 REPAIRS", sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] BINARY: " + MEDIA_SCMI0_binary, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] HEX: " + MEDIA_SCMI0_hex, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] COUNT: " + MEDIA_SCMI0_count, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] MEDIA_SCMI1 - 8 REPAIRS", sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] BINARY: " + MEDIA_SCMI1_binary, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] HEX: " + MEDIA_SCMI1_hex, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] COUNT: " + MEDIA_SCMI1_count, sessionContext);			
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] RENDER - 80 REPAIRS", sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] BINARY: " + RENDER_binary, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] HEX: " + RENDER_hex, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] COUNT: " + RENDER_count, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] -------------------------------", sessionContext);

			// pad repair strings
			MEDIA_AG_binary = PadOrTruncateBits(MEDIA_AG_binary, 32 * 4, '0');
			MEDIA_AG_hex = PadOrTruncateBits(MEDIA_AG_hex, 8 * 4, '0');			
			MEDIA_AG_count = CountUsedRepairs(MEDIA_AG_binary, 32);
			MEDIA_SCMI0_binary = PadOrTruncateBits(MEDIA_SCMI0_binary, 32 * 8, '0');
			MEDIA_SCMI0_hex = PadOrTruncateBits(MEDIA_SCMI0_hex, 8 * 8, '0');
			MEDIA_SCMI0_count  = CountUsedRepairs(MEDIA_SCMI0_binary, 32);
			MEDIA_SCMI1_binary = PadOrTruncateBits(MEDIA_SCMI1_binary, 32 * 8, '0');			
			MEDIA_SCMI1_hex = PadOrTruncateBits(MEDIA_SCMI1_hex, 8 * 8, '0');
			MEDIA_SCMI1_count = CountUsedRepairs(MEDIA_SCMI1_binary, 32);
			
			// get virtual render repair string (padding and truncating done in the process)
			RENDER_virtual = FillVirtualRender(RENDER_binary, RENDER_virtual, 32 * 80, 32 * 40);
			RENDER_virtual_hex = FillVirtualRender(RENDER_hex, RENDER_virtual_hex, 8 * 80, 8 * 40);
			RENDER_binary = PadOrTruncateBits(RENDER_binary, 32 * 80, '0');
			RENDER_hex = PadOrTruncateBits(RENDER_hex, 8 * 80, '0');
			RENDER_count = CountUsedRepairs(RENDER_binary, 32);
			RENDER_virtual_count = CountUsedRepairs(RENDER_virtual, 32);
			
			// add virtual fuse pipe | delimiter
			RENDER_virtual_hex = AddVirtualFuseDelimiter(RENDER_virtual_hex);

			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] --- YES PADDED OR TRUNCATED ---", sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] MEDIA_AG - 4 REPAIRS", sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] BINARY: " + MEDIA_AG_binary, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] HEX: " + MEDIA_AG_hex, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] COUNT: " + MEDIA_AG_count, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] MEDIA_SCMI0 - 8 REPAIRS", sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] BINARY: " + MEDIA_SCMI0_binary, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] HEX: " + MEDIA_SCMI0_hex, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] COUNT: " + MEDIA_SCMI0_count, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] MEDIA_SCMI1 - 8 REPAIRS", sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] BINARY: " + MEDIA_SCMI1_binary, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] HEX: " + MEDIA_SCMI1_hex, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] COUNT: " + MEDIA_SCMI1_count, sessionContext);			
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] RENDER DIRECT - 80 REPAIRS", sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] BINARY: " + RENDER_binary, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] HEX: " + RENDER_hex, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] COUNT: " + RENDER_count, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] RENDER VIRTUAL - 40 REPAIRS", sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] BINARY: " + RENDER_virtual, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] HEX: " + RENDER_virtual_hex, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] COUNT: " + RENDER_virtual_count, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] -------------------------------", sessionContext);

			// store repair strings in GSDS for fuse application
			Prime.Services.SharedStorageService.InsertRowAtTable("GT_ARR_MEDIA_AG_DIRECT", MEDIA_AG_binary, Context.DUT, ResetPolicy.RESET_AT_DEVICE_START, sessionContext);
			Prime.Services.SharedStorageService.InsertRowAtTable("GT_ARR_MEDIA_SCMI0_DIRECT", MEDIA_SCMI0_binary, Context.DUT, ResetPolicy.RESET_AT_DEVICE_START, sessionContext);
			Prime.Services.SharedStorageService.InsertRowAtTable("GT_ARR_MEDIA_SCMI1_DIRECT", MEDIA_SCMI1_binary, Context.DUT, ResetPolicy.RESET_AT_DEVICE_START, sessionContext);
			Prime.Services.SharedStorageService.InsertRowAtTable("GT_ARR_RENDER_DIRECT", RENDER_binary, Context.DUT, ResetPolicy.RESET_AT_DEVICE_START, sessionContext);
			Prime.Services.SharedStorageService.InsertRowAtTable("GT_ARR_RENDER_VIRTUAL", RENDER_virtual, Context.DUT, ResetPolicy.RESET_AT_DEVICE_START, sessionContext);
			Prime.Services.SharedStorageService.InsertRowAtTable("DFF_GT_ARR_MEDIA_AG_DIRECT", MEDIA_AG_hex, Context.DUT, ResetPolicy.RESET_AT_DEVICE_START, sessionContext);
			Prime.Services.SharedStorageService.InsertRowAtTable("DFF_GT_ARR_MEDIA_SCMI0_DIRECT", MEDIA_SCMI0_hex, Context.DUT, ResetPolicy.RESET_AT_DEVICE_START, sessionContext);
			Prime.Services.SharedStorageService.InsertRowAtTable("DFF_GT_ARR_MEDIA_SCMI1_DIRECT", MEDIA_SCMI1_hex, Context.DUT, ResetPolicy.RESET_AT_DEVICE_START, sessionContext);
			Prime.Services.SharedStorageService.InsertRowAtTable("DFF_GT_ARR_RENDER_DIRECT", RENDER_hex, Context.DUT, ResetPolicy.RESET_AT_DEVICE_START, sessionContext);
			Prime.Services.SharedStorageService.InsertRowAtTable("DFF_GT_ARR_RENDER_VIRTUAL", RENDER_virtual_hex, Context.DUT, ResetPolicy.RESET_AT_DEVICE_START, sessionContext);			

			// print to ituff how many repairs are in each category
			PrintToItuff("_MEDIA_AG_REPAIRS", MEDIA_AG_count.ToString());
			PrintToItuff("_MEDIA_SCMI0_REPAIRS", MEDIA_SCMI0_count.ToString());
			PrintToItuff("_MEDIA_SCMI1_REPAIRS", MEDIA_SCMI1_count.ToString());
			PrintToItuff("_RENDER_DIRECT_REPAIRS", RENDER_count.ToString());
			PrintToItuff("_RENDER_VIRTUAL_REPAIRS", RENDER_virtual_count.ToString());
			PrintToItuff("_TOTAL_USED_REPAIRS", TotalUsedRepairCount.ToString());

			return "1";
		}

		public string PreProcessGTRepair()
		{
			var sessionContext = Prime.Base.ServiceStore<ISessionService>.Service.GetCurrentThreadSessionContextContainer();
            // get repair string data from GSDS
			string MEDIA_AG_hex = Prime.Services.SharedStorageService.GetRowFromTable<string>("DFF_GT_ARR_MEDIA_AG_DIRECT", Context.DUT, sessionContext);
			string MEDIA_SCMI0_hex = Prime.Services.SharedStorageService.GetRowFromTable<string>("DFF_GT_ARR_MEDIA_SCMI0_DIRECT", Context.DUT, sessionContext);
			string MEDIA_SCMI1_hex = Prime.Services.SharedStorageService.GetRowFromTable<string>("DFF_GT_ARR_MEDIA_SCMI1_DIRECT", Context.DUT, sessionContext);
			string RENDER_hex = Prime.Services.SharedStorageService.GetRowFromTable<string>("DFF_GT_ARR_RENDER_DIRECT", Context.DUT, sessionContext);
			string RENDER_virtual_hex = Prime.Services.SharedStorageService.GetRowFromTable<string>("DFF_GT_ARR_RENDER_VIRTUAL", Context.DUT, sessionContext);
			
			// remove pipe | from virtual fuses
			RENDER_virtual_hex= RENDER_virtual_hex.Replace("|", "");
			
			// count number of repairs
			int MEDIA_AG_count = CountUsedRepairs(MEDIA_AG_hex, 8);
			int MEDIA_SCMI0_count = CountUsedRepairs(MEDIA_SCMI0_hex, 8);
			int MEDIA_SCMI1_count = CountUsedRepairs(MEDIA_SCMI1_hex, 8);
			int RENDER_count = CountUsedRepairs(RENDER_hex, 8);
			int RENDER_virtual_count = CountUsedRepairs(RENDER_virtual_hex, 8);
			//int TotalUsedRepairCount = MEDIA_AG_count + MEDIA_SCMI0_count + MEDIA_SCMI1_count + RENDER_count;
			int TotalUsedRepairCount = MEDIA_AG_count + MEDIA_SCMI0_count + MEDIA_SCMI1_count + RENDER_count + RENDER_virtual_count;

			// convert hex to binary
			string MEDIA_AG_binary = ConvertHexStringToBinaryString(MEDIA_AG_hex);
			string MEDIA_SCMI0_binary = ConvertHexStringToBinaryString(MEDIA_SCMI0_hex);
			string MEDIA_SCMI1_binary = ConvertHexStringToBinaryString(MEDIA_SCMI1_hex);
			string RENDER_binary = ConvertHexStringToBinaryString(RENDER_hex);
			string RENDER_virtual = ConvertHexStringToBinaryString(RENDER_virtual_hex);

			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] --- NOT PADDED OR TRUNCATED ---", sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] MEDIA_AG - 4 REPAIRS", sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] BINARY: " + MEDIA_AG_binary, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] HEX: " + MEDIA_AG_hex, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] COUNT: " + MEDIA_AG_count, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] MEDIA_SCMI0 - 8 REPAIRS", sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] BINARY: " + MEDIA_SCMI0_binary, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] HEX: " + MEDIA_SCMI0_hex, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] COUNT: " + MEDIA_SCMI0_count, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] MEDIA_SCMI1 - 8 REPAIRS", sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] BINARY: " + MEDIA_SCMI1_binary, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] HEX: " + MEDIA_SCMI1_hex, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] COUNT: " + MEDIA_SCMI1_count, sessionContext);			
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] RENDER DIRECT - 80 REPAIRS", sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] BINARY: " + RENDER_binary, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] HEX: " + RENDER_hex, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] COUNT: " + RENDER_count, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] RENDER VIRTUAL - 40 REPAIRS", sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] BINARY: " + RENDER_virtual, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] HEX: " + RENDER_virtual_hex, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] COUNT: " + RENDER_virtual_count, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] -------------------------------", sessionContext);
			
			//store repair strings in GSDS for fuse application
			Prime.Services.SharedStorageService.InsertRowAtTable("GT_ARR_MEDIA_AG_DIRECT", MEDIA_AG_binary, Context.DUT, ResetPolicy.RESET_AT_DEVICE_START, sessionContext);
			Prime.Services.SharedStorageService.InsertRowAtTable("GT_ARR_MEDIA_SCMI0_DIRECT", MEDIA_SCMI0_binary, Context.DUT, ResetPolicy.RESET_AT_DEVICE_START, sessionContext);
			Prime.Services.SharedStorageService.InsertRowAtTable("GT_ARR_MEDIA_SCMI1_DIRECT", MEDIA_SCMI1_binary, Context.DUT, ResetPolicy.RESET_AT_DEVICE_START, sessionContext);
			Prime.Services.SharedStorageService.InsertRowAtTable("GT_ARR_RENDER_DIRECT", RENDER_binary, Context.DUT, ResetPolicy.RESET_AT_DEVICE_START, sessionContext);
			Prime.Services.SharedStorageService.InsertRowAtTable("GT_ARR_RENDER_VIRTUAL", RENDER_virtual, Context.DUT, ResetPolicy.RESET_AT_DEVICE_START, sessionContext);
			
			// truncate unused repairs
			MEDIA_AG_binary = PadOrTruncateBits(MEDIA_AG_binary, 32 * MEDIA_AG_count, '0');
			MEDIA_SCMI0_binary = PadOrTruncateBits(MEDIA_SCMI0_binary, 32 * MEDIA_SCMI0_count, '0');
			MEDIA_SCMI1_binary = PadOrTruncateBits(MEDIA_SCMI1_binary, 32 * MEDIA_SCMI1_count, '0');
			RENDER_binary = PadOrTruncateBits(RENDER_binary, 32 * RENDER_count, '0');
			RENDER_virtual = PadOrTruncateBits(RENDER_virtual, 32 * RENDER_virtual_count, '0');
			
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] --- YES PADDED OR TRUNCATED ---", sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] MEDIA_AG - 4 REPAIRS", sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] BINARY: " + MEDIA_AG_binary, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] HEX: " + MEDIA_AG_hex, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] COUNT: " + MEDIA_AG_count, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] MEDIA_SCMI0 - 8 REPAIRS", sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] BINARY: " + MEDIA_SCMI0_binary, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] HEX: " + MEDIA_SCMI0_hex, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] COUNT: " + MEDIA_SCMI0_count, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] MEDIA_SCMI1 - 8 REPAIRS", sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] BINARY: " + MEDIA_SCMI1_binary, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] HEX: " + MEDIA_SCMI1_hex, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] COUNT: " + MEDIA_SCMI1_count, sessionContext);			
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] RENDER DIRECT - 80 REPAIRS", sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] BINARY: " + RENDER_binary, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] HEX: " + RENDER_hex, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] COUNT: " + RENDER_count, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] RENDER VIRTUAL - 40 REPAIRS", sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] BINARY: " + RENDER_virtual, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] HEX: " + RENDER_virtual_hex, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] COUNT: " + RENDER_virtual_count, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] -------------------------------", sessionContext);
			
			//combine all repairs into one string
			//string repairStringForPacre = MEDIA_AG_binary + MEDIA_SCMI0_binary + MEDIA_SCMI1_binary + RENDER_binary;
			string repairStringForPacre = MEDIA_AG_binary + MEDIA_SCMI0_binary + MEDIA_SCMI1_binary + RENDER_binary + RENDER_virtual;
			
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] --- COMBINED REPAIR STRING ---", sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] VALUE: " + repairStringForPacre, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] COUNT: " + TotalUsedRepairCount, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] SIZE BITS: " + repairStringForPacre.Length, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] SIZE CHUNKS: " + repairStringForPacre.Length/32, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] -------------------------------", sessionContext);
			
			repairStringForPacre = PadOrTruncateBits(repairStringForPacre, 32 * 140, 'x');
			
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] --- PADDED REPAIR STRING ---", sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] VALUE: " + repairStringForPacre, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] SIZE BITS: " + repairStringForPacre.Length, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] SIZE CHUNKS: " + repairStringForPacre.Length/32, sessionContext);
			Prime.Services.ConsoleService.PrintDebug(() => "[Debug] -------------------------------", sessionContext);
			
			// store pacre repair strings in GSDS
			Prime.Services.SharedStorageService.InsertRowAtTable("GT_ARR_REPAIR", repairStringForPacre, Context.DUT, ResetPolicy.RESET_AT_DEVICE_START, sessionContext);

			// print to ituff how many repairs are in each category
			PrintToItuff("_MEDIA_AG_REPAIRS", MEDIA_AG_count.ToString());
			PrintToItuff("_MEDIA_SCMI0_REPAIRS", MEDIA_SCMI0_count.ToString());
			PrintToItuff("_MEDIA_SCMI1_REPAIRS", MEDIA_SCMI1_count.ToString());
			PrintToItuff("_RENDER_DIRECT_REPAIRS", RENDER_count.ToString());
			PrintToItuff("_RENDER_VIRTUAL_REPAIRS", RENDER_virtual_count.ToString());
			PrintToItuff("_TOTAL_USED_REPAIRS", TotalUsedRepairCount.ToString());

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

		string AddVirtualFuseDelimiter(string s)
		{
			string newString = "";
			int numChunks = s.Length / 8;
			for (int i=0; i < numChunks; i++)
			{
				newString += s.Substring(i*8, 8) + "|";
			}
			newString = newString.Substring(0,newString.Length - 1);
			return newString;
		}

		string ReverseString(string s)
		{
			char[] array = s.ToCharArray();
			Array.Reverse(array);
			return new string(array);
		}		

		string ReverseChunks(string s, int chunkLength)
		{
			string newString = "";
			int numChunks = s.Length / chunkLength;
			for (int i=0; i < numChunks; i++)
            {
				newString += ReverseString(s.Substring(i*chunkLength, chunkLength));
			}
			return newString;
		}	
		
		string ConvertBinaryStringToHexString(string binaryString, int size)
		{
			int decimalInt = Convert.ToInt32(binaryString, 2);
			string decimalString = decimalInt.ToString();			
			string hexString = decimalInt.ToString("X");
			// need to pad with zeros if value is zero, by default converts 0000 to 0
			if (hexString == "0")
			{
				hexString = new string('0', size);
			}
			return hexString;
		}

		void ChopUpRepairString(ref string repairString, List<string> repairStringList, int chunkLength, int totalChunks)
        {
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
			for (int i=0; i < numRepairStrings; i++)
            {
				// get chunk
				string chunk = repairString.Substring(i*chunkLength, chunkLength);
				// add to list if not unsed fuse
				if (chunk != "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx")
				{
					repairStringList.Add(chunk);
				}
			}
        }

		int CountUsedRepairs(string repairString, int chunkLength)
        {
			int UsedFuseCount = 0;
			string zeros = new string('0', chunkLength);
			string xs = new string('x', chunkLength);
			int numRepairStrings = repairString.Length / chunkLength;
			for (int i=0; i < numRepairStrings; i++)
            {
				// get chunk
				string chunk = repairString.Substring(i*chunkLength, chunkLength);
				// add to list if not unsed fuse
				if ((chunk != zeros) && (chunk != xs))
				{
					UsedFuseCount++;
				}
			}
			return UsedFuseCount;
        }
		
		void GetEIDsFromRepairStrings(List<string> repairStrings, List<string> eids)
        {
			foreach(string repairString in repairStrings)
            {
				string eid = RepairStringBinaryToEID(repairString);
				eids.Add(eid);
            }   
        }

		string RepairStringBinaryToEID(string binaryStr)
		{
			string eid = binaryStr.Substring(19);
			int decimalNumber = Convert.ToInt32(eid, 2);
			return decimalNumber.ToString();
		}

		bool CheckCategory(string[] category, string eid)
        {
			foreach(string item in category)
            {
				if (item == eid)
                {
					return true;
                }
            }
			return false;
        }

		string PadOrTruncateBits(string bits, int bitsRequired, char bitsChar)
        {
			if (bits.Length < bitsRequired)
            {
				int bitsToAdd = bitsRequired - bits.Length;
				for (int i=0; i < bitsToAdd; i++)
                {
					bits += bitsChar;
                }
            }
			else if (bits.Length > bitsRequired)
            {
				bits = bits.Substring(0, bitsRequired);
            }
			return bits;
        }

		string FillVirtualRender(string render, string virtualRender, int bitStart, int virtualRenderLength)
		{
			if (render.Length < bitStart)
			{
				string empty = new string('0', virtualRenderLength);
				return empty;
			}
			virtualRender = render.Substring(bitStart);
			if (virtualRender.Length > virtualRenderLength)
			{
				virtualRender = virtualRender.Substring(0, virtualRenderLength);
				return virtualRender;
			}
			else
			{
				int NeededToPad = virtualRenderLength - virtualRender.Length;
				for (int i=0; i < NeededToPad; i++)
                {
					virtualRender += '0';
                }
				return virtualRender;
			}
		}

		string ConvertHexStringToBinaryString(string hex)
		{
			string binary = "";
			foreach (char hexChar in hex)
			{
				binary += HexCharToBinary(hexChar);
			}
			return binary;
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