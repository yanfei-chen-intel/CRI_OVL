from pymtpl.por_methods import VminTC,RunCallback,FmaxTC,PrimeHvqkTestMethod, AuxiliaryTC, MbistRasterRepairTC, ScreenTC,PrimeVirtualFuseExportToSharedStorageTestMethod,PrimePatConfigTestMethod,PrimeSampleRateTestMethod,PrimeArrayHryTestMethod,PrimeLSARasterTestMethod,PrimeCapturePacketsTestMethod,PrimeCaptureVectorsTestMethod,PrimeRepairToFuseTestMethod,NVLRasterExtension,NVLLsaRasterExtension,PrimePauseTestMethod
from pymtpl.core import Flow, Fitem, pPass, pFail, Initialize, MultiTrial, AUTO, MTLdefault, InitializeNVLSort, Import, TrialParamSpec, Spec, MtplComment
from pymtpl.binctr import Sort8dig, CtrSort8dig
from pymtpl.por_methods import BaseMethod, required, optional

SSA_BINRANGE = (6090,6090)
LSA_BINRANGE = (2090,2090)

basenum = (2000,2249)

InitializeNVLSort('ARR_COMMON', 'ARR_COMMON', nonmttbinstrategy=Sort8dig, nonmttctrstrategy=CtrSort8dig, binrange=[SSA_BINRANGE,LSA_BINRANGE], defaultrm1bin = -60, defaultrm2bin = -60, basenumrange = basenum ) 

subflow = ""
corner = ""
freq = ""

def create_screen_test(testname,file,screentestname):#f"ALL_ATOM_SCREEN_E_"+subflow+f"_X_X_X_X_{input_dict["testname"]}",
         sample_test=ScreenTC(name = f'ALL_X_SCREEN_E_{subflow}_X_X_X_X_{testname}',
	                                    ScreenTestSet = screentestname,
                                        ScreenTestsFile = Spec('GetEnvironmentVariable("~HDMT_TP_BASE_DIR") + "/Modules/ARR_COMMON/InputFiles/'+f"{file}"+'\"')                            
                                        )
         return sample_test

def create_PATMOD_test(testname,setpoint,patconfigfile):
        regex = "g.......C........_.._......._............._...C............._...................._longreset_fuseoverride_MC*(arr|fun|fun.*|scn)"
        if subflow == "BEGIN": regex = ""
        sample_test=PrimePatConfigTestMethod(name = f"ALL_X_FUSECONFIG_E_"+subflow+f"_X_X_X_X_X_"+f"{testname}",
                                    ConfigurationFile = f'~HDMT_TPL_DIR/Modules/FUS_FUSECFG/InputFiles/{patconfigfile}.PatConfigSetpoints.json',
	                                SetPoint = setpoint,
                                    #Regex = "",
	                                RegEx = regex,
                                    BypassPort=1,
                                    )
        return sample_test

def create_VFDM_test(testname):
         sample_test=PrimeVirtualFuseExportToSharedStorageTestMethod(name =f"ALL_X_VFDM_E_"+subflow+f"_X_X_X_X_X_{testname}",
                                        Namespace = "CPU0",
	                                    Tags = "",
	                                    HcsSharedStorageKey = "FUSE_EMB_VFDM_HCS_BINARY",
	                                    FdsSharedStorageKey = "FUSE_EMB_VFDM_FDS_BINARY",
	                                    FuseDataGap = "CPU0.VF_Heap_Data_Gap.VF_Heap_Data_Gap",
	                                    FuseDescriptorGap = "CPU0.VF_Heap_Descriptor_Gap.VF_Heap_Descriptor_Gap", 
                                        BypassPort = 1,        
                                        )
         return sample_test


def create_mbistrasterrepair():
    sample_test=MbistRasterRepairTC(name = f'ALL_X_RASTER_K_BEGIN_X_X_X_X_X_X_F1_RASTER_INIT',

	BypassPort = 1,
	Patlist = "arr_cdie_begin_mbist_uncore_unc_dmu_ssa_vnnaon_bhry_x_sds_tap_lis",#arr_mbist_all_f1_tito_hub_hry_xsa_all_list",
	LevelsTc = "BASE::SBF_nom_lvl",
	TimingsTc = "BASE::cpu_fun_timing_mts800_tstprtclk400_tck100",
	CtvCapturePins = "CPU_TDO",
	EnableRepair = "TRUE",
	FailuresToCapturePerPattern = 0,
	FailuresToCaptureTotal = 0,
	FuseFunctionality = "initialize,reset",
	MaxFailuresPerPatternToItuff = 0,
	MaxFailuresToItuff = 0,
	RasterInputFile = Spec('GetEnvironmentVariable("~HDMT_TP_BASE_DIR") + "/Modules/ARR_COMMON/InputFiles/MBIST_RASTER_sar.json"'),#Spec('GetEnvironmentVariable("~HDMT_TP_BASE_DIR") + "/Modules/ARR_COMMON/InputFiles/MBIST_RASTER_sar.json";
	RepairInputFile = Spec('GetEnvironmentVariable("~HDMT_TP_BASE_DIR") + "/Modules/ARR_COMMON/InputFiles/MBIST_REPAIR_CONFIG.json"')#GetEnvironmentVariable("~HDMT_TP_BASE_DIR") + "/Modules/ARR_COMMON/InputFiles/MBIST_REPAIR_CONFIG.json";
    )
    return sample_test

def get_aux_test(storage,token,tokenvalue,name1,name2,extra):#SSA_X_REPAIR_K_END_X_X_X_X_FINAL_COMBINE_UF_REPAIRDFFAUX
    if extra == "":
        testname = f'ALL_X_AUX_E_{subflow}_X_X_X_X_{name1}_{name2}'
        if name2 == "": testname = f'ALL_X_AUX_E_{subflow}_X_X_X_X_{name1}'
    else: testname = f'All_X_AUX_E_{subflow}_X_X_X_X_{name1}_{name2}_{extra}'

    return AuxiliaryTC (
        name = testname, #f'{arraytype}_ATOM_AUX_E_{subflow}_X_VATOM_VNOM_X_{name1}_{name2}_FLAG{extra}',
        BypassPort = 1,
        DataType = "String",
        Expression = tokenvalue,
        Storage = storage,
        ResultToken = token,

    )   

############################BEGIN subflow########################################################################################################################

subflow = "BEGIN"
DFFscreentest = create_screen_test("F1_WRITE_DFF","ResetATOMDFFTest.txt","ResetRepairATOMDFF")
patconfigatom = create_PATMOD_test("DFF_TO_PATCONFIG","ATOM_PER_DIE_RWA","APPLY_ATOM_RWA")
resetgsdstest = create_screen_test("F1_RESET_GSDS","ResetATOMDFFTest.txt","SetGSDS2DFFATOMREPAIR")
mbist = create_mbistrasterrepair()

Flow("ARR_COMMON_BEGIN",
        Fitem("SAME",DFFscreentest,edc=True, r0=pFail(setbin=-6090,goto = "NEXT"), r1 = pPass(goto = "NEXT"),r2=pFail(setbin=-6090,goto = "NEXT")),
        Fitem("SAME",mbist,edc=True, r0=pFail(setbin=-6090,goto = "NEXT"), r1 = pPass(goto = "NEXT"),r2=pFail(setbin=-6090,goto = "NEXT")),
        Fitem("SAME",patconfigatom,edc=True, r0=pFail(setbin=-6090,goto = "NEXT"), r1 = pPass(goto = "NEXT"),r2=pFail(setbin=-6090,goto = "NEXT")),
        Fitem("SAME",resetgsdstest,edc=True, r0=pFail(setbin=-6090,goto = "NEXT"), r1 = pPass(goto = "NEXT"),r2=pFail(setbin=-6090,ret=1)),
        )

############################PREHVQK subflow########################################################################################################################

subflow = "PREHVQK"
VFDMSDTtest = create_VFDM_test("VFDM_REBUILD")
patconfigatomSDT = create_PATMOD_test("APPLY_TO_FUSE","CPU0_APPLY_VFDM","array_repair_perunit")
#resetgsdstestSDT = create_screen_test("WRITE_FDS_HCS","ResetATOMDFFTest.txt","ResetRepairATOMSDTDFF")

Flow("ARR_COMMON_PREHVQK",
        Fitem("SAME",VFDMSDTtest,edc=True, r0=pFail(setbin=-6090,goto = "NEXT"), r1 = pPass(goto = "NEXT"),r2=pFail(setbin=-6090,goto = "NEXT")),
        Fitem("SAME",patconfigatomSDT,edc=True, r0=pFail(setbin=-6090,goto = "NEXT"), r1 = pPass(goto = "NEXT"),r2=pFail(setbin=-6090,ret=1)),
        #Fitem("SAME",resetgsdstestSDT,edc=True, r0=pFail(goto = "NEXT"), r1 = pPass(goto = "NEXT")),
        )


############################VMAX subflow########################################################################################################################
subflow = "VMAX"
VFDMSDTtest = create_VFDM_test("VFDM_REBUILD")
patconfigatomSDT = create_PATMOD_test("APPLY_TO_FUSE","CPU0_APPLY_VFDM","array_repair_perunit")
#resetgsdstestSDT = create_screen_test("WRITE_FDS_HCS","ResetATOMDFFTest.txt","ResetRepairATOMSDTDFF")

Flow("ARR_COMMON_VMAX",
        Fitem("SAME",VFDMSDTtest,edc=True, r0=pFail(setbin=-6090,ret=1), r1 = pPass(setbin=-6090,goto = "NEXT"),r2=pFail(setbin=-6090,goto = "NEXT")),
        Fitem("SAME",patconfigatomSDT,edc=True, r0=pFail(setbin=-6090,ret=1), r1 = pPass(goto = "NEXT"),r2=pFail(setbin=-6090,ret=1)),
        #Fitem("SAME",resetgsdstestSDT,edc=True, r0=pFail(goto = "NEXT"), r1 = pPass(goto = "NEXT")),
        )

############################END subflow########################################################################################################################
subflow = "END"

aux_HCS = get_aux_test("DFF","SVHCS","(BinToHex(G.U.S.FUSE_EMB_VFDM_HCS_BINARY))[2:]","COMBINE","REPAIRDFF","SVHCS")#storage,token,tokenvalue,name1,name2,extra)
aux_FCS1 = get_aux_test("DFF","SVFDS1","Substring(Bin2Hex([G.U.S.FUSE_EMB_VFDM_FDS_BINARY]),0,3800)","COMBINE","REPAIRDFF","SVFDS1")
aux_FCS2 = get_aux_test("DFF","SVFDS2","Substring(Bin2Hex([G.U.S.FUSE_EMB_VFDM_FDS_BINARY]),3801,4408)","COMBINE","REPAIRDFF","SVFDS2")

Flow("ARR_COMMON_END",
        Fitem("SAME",aux_HCS,edc=True, r0=pFail(setbin=-6090,goto = "NEXT"), r1 = pPass(goto = "NEXT"),r2=pFail(setbin=-6090,goto = "NEXT")),
        Fitem("SAME",aux_FCS1,edc=True, r0=pFail(setbin=-6090,goto = "NEXT"), r1 = pPass(goto = "NEXT"),r2=pFail(setbin=-6090,goto = "NEXT")),
        Fitem("SAME",aux_FCS2,edc=True, r0=pFail(setbin=-6090,goto = "NEXT"), r1 = pPass(goto = "NEXT"),r2=pFail(setbin=-6090,ret=1)),
        #Fitem("SAME",resetgsdstestSDT,edc=True, r0=pFail(goto = "NEXT"), r1 = pPass(goto = "NEXT")),
        )


############################SDTEND subflow########################################################################################################################
subflow = "SDTEND"
VFDMSDTtest = create_VFDM_test("VFDM_REBUILD")
patconfigatomSDT = create_PATMOD_test("APPLY_TO_FUSE","CPU0_APPLY_VFDM","array_repair_perunit")
#resetgsdstestSDT = create_screen_test("WRITE_FDS_HCS","ResetATOMDFFTest.txt","ResetRepairATOMSDTDFF")

Flow("ARR_COMMON_SDTEND",
        Fitem("SAME",VFDMSDTtest,edc=True, r0=pFail(setbin=-6090,goto = "NEXT"), r1 = pPass(goto = "NEXT"),r2=pFail(setbin=-6090,goto = "NEXT")),
        Fitem("SAME",patconfigatomSDT,edc=True, r0=pFail(setbin=-6090,goto = "NEXT"), r1 = pPass(goto = "NEXT"),r2=pFail(setbin=-6090,ret=1)),
        #Fitem("SAME",resetgsdstestSDT,edc=True, r0=pFail(ret=0), r1 = pPass(goto = "NEXT")),
        )
