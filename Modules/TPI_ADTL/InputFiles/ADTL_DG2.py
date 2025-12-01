# -*- coding: utf-8 -*-
"""
Created on Wed Jul  10 13:12:026 2019

@author: schien2

"""

import evg

instanceName = evg.GetInstanceName()
module_name = instanceName.split("::")[0]
s_debug_mode = evg.GetTestParam(instanceName, "debug_mode")


def MainFlow():

    #############################
    ####### SETUP VARS ##########
    #############################
    # evg.PrintToConsole("s_debug_mode=" + str(s_debug_mode))

    IDV = evg.GetGSDSData("SMP_ULVT_OSC01_INVD04_NESTED","double","UNT",-98,0)
    if IDV==-999 or IDV==0:
        evg.PrintToItuff("2_tname_%s_%s\n2_strgval_%s\n" % (instanceName,IDV, "PD_FALSE"))
        evg.SetSitePort(0, 0)
    # Format of dictionary is GSDS token, slope, intercept _0, offset kill, GT/DE/SOC/FULLCHIP
    # Last field used to update 4302=GT vs 4302=DE vs 4303=SOC vs 4304=FULLCHIP
    # SD=G.U.D, MD=G.U.S
    # Dictionary keys ending in PRE are in HVQK Flow, everything else assumed to be in End Flow

    SDADTLlist = (
        ("RAM_MEDIA_VMIN_K_EXVF_TITO_GT_MIN_HFM_1100", "-4.2292e-5,1.017457,0,GT"),
        ("RAM_MEDIA_VMIN_K_EXVF_TITO_GT_MIN_TFM_1500", "-5.2781e-5,1.130620,0,GT"),
        ("RAM_RENDER_VMIN_K_EXVF_TITO_GT_MIN_HFM_1800", "-5.25411e-5,1.103636,0,GT"),
        ("RAM_RENDER_VMIN_K_EXVF_TITO_GT_MIN_TFM_2400", "-6.98433e-5,1.281033,0,GT"),
        ("ATSPEED_MEDIA_VMIN_K_EXVF_BIBO_GT_X_X_TK3_F2_1100_80FG", "-4.80537e-5,1.141226,0,GT"),
        ("ATSPEED_MEDIA_VMIN_K_EXVF_BIBO_GT_X_X_TK3_F3_1500_80FG", "-7.61682e-5,1.389047,0,GT"),
        ("ATSPEED_RENDER_VMIN_K_EXVF_BIBO_GT_X_X_TK3_F4_1800_80FG", "-5.98391e-5,1.221675,0,GT"),
        ("ATSPEED_RENDER_VMIN_K_EXVF_BIBO_GT_X_X_TK3_F5_2400_80FG", "-9.07522e-5,1.475934,0,GT"),
    )

    SDSigmaDict = {}

    GTFailFlag = 0
    DEFailFlag = 0
    SOCFailFlag = 0
    FULLCHIPFailFlag = 0

    GTFirstFail = "None"
    DEFirstFail = "None"
    SOCFirstFail = "None"
    FULLCHIPFirstFail = "None"

    MaxOffset = -555
    MaxOffsetSearch = "None"

    #############################
    ####### SDSigmacalc #########
    #############################

    for SDVMinGSDS in SDADTLlist:
        SDADTLParamList = SDVMinGSDS[1].split(",")
        # Get Max Pre/post or End
        if "_PRE" in SDVMinGSDS[0]:
            # _COPY by SCREEN tests as workaround
            # SDVmin=max(evg.GetGSDSData(SDVMinGSDS[0], "double","UNT",-98,0),evg.GetGSDSData(SDVMinGSDS[0].replace("_PRE","_POST"), "double","UNT",-98,0))
            # SDVmin=max(evg.GetGSDSData(SDVMinGSDS[0]+"_COPY", "double","UNT",-98,0),evg.GetGSDSData(SDVMinGSDS[0].replace("_PRE","_POST")+"_COPY", "double","UNT",-98,0))
            try:
                SDVmin = max(
                    evg.GetGSDSData(SDVMinGSDS[0], "double", "UNT", -98, 0),
                    evg.GetGSDSData(
                        SDVMinGSDS[0].replace("_PRE", "_POST"), "double", "UNT", -98, 0
                    ),
                )
                SDVMinGSDSEval = SDVMinGSDS[0].replace("_PRE", "")
            except:
                evg.PrintToItuff(
                    "2_tname_%s_%s\n2_strgval_%s\n"
                    % (instanceName, SDVMinGSDS[0], "GSDS_MISSING")
                )
                evg.SetSitePort(0, 0)
                return
        else:
            # _COPY by SCREEN tests as workaround
            # SDVmin=evg.GetGSDSData(SDVMinGSDS[0], "double","UNT",-98,0)
            try:
                SDVmin = evg.GetGSDSData(SDVMinGSDS[0], "double", "UNT", -98, 0)
                SDVMinGSDSEval = SDVMinGSDS[0].replace("_END", "")
            except:
                evg.PrintToItuff(
                    "2_tname_%s_%s\n2_strgval_%s\n"
                    % (instanceName, SDVMinGSDS[0], "GSDS_MISSING")
                )
                evg.SetSitePort(0, 0)
                return
        PrintToDebugConsole(
            "SDVMinGSDS = "
            + str(SDVMinGSDS[0])
            + "_"
            + str(SDVmin)
            + "_OffsetEval ="
            + str(OffsetEval(SDVmin, SDADTLParamList, IDV))
        )
        # Token creation for ITUFF print
        # TBD to confimr if PRE needs to be removed or not

        if SDVmin < 0:
            SDSigmaDict[SDVMinGSDSEval] = -555
        else:
            # Offset Calculate
            if OffsetEval(SDVmin, SDADTLParamList, IDV) < 0:
                SDSigmaDict[SDVMinGSDSEval] = 0
            else:
                SDSigmaDict[SDVMinGSDSEval] = OffsetEval(SDVmin, SDADTLParamList, IDV)
            # MaxOffset Evaluate
            if OffsetEval(SDVmin, SDADTLParamList, IDV) > MaxOffset:
                MaxOffset = OffsetEval(SDVmin, SDADTLParamList, IDV)
                MaxOffsetSearch = SDVMinGSDSEval
            # Update Flags for First Fail Print/Die Recovery
            if (
                SDSigmaDict[SDVMinGSDSEval] == 99
                and GTFailFlag == 0
                and SDADTLParamList[3] == "GT"
            ):
                GTFirstFail = SDVMinGSDSEval + ":" + str(SDVmin)
                PrintToDebugConsole(
                    "2_tname_"
                    + module_name
                    + "::CTRL_X_X_K_EXVF_X_X_X_X_GT_KILL_PYKILL"
                    + "\n"
                    + "2_strgval_"
                    + str(GTFirstFail)
                    + ","
                    + ADTLVMin(SDVmin, SDADTLParamList, IDV)
                )
                evg.PrintToItuff(
                    "2_tname_"
                    + module_name
                    + "::CTRL_X_X_K_EXVF_X_X_X_X_GT_KILL_PYKILL"
                    + "\n"
                    + "2_strgval_"
                    + str(GTFirstFail)
                    + ","
                    + ADTLVMin(SDVmin, SDADTLParamList, IDV)
                    + "\n",
                    "false",
                )
                GTFailFlag = 1
                PrintToDebugConsole("GTFirstFail = " + str(GTFirstFail))
            elif (
                SDSigmaDict[SDVMinGSDSEval] == 99
                and DEFailFlag == 0
                and SDADTLParamList[3] == "DE"
            ):
                DEFirstFail = SDVMinGSDSEval + ":" + str(SDVmin)
                PrintToDebugConsole(
                    "2_tname_"
                    + module_name
                    + "::CTRL_X_X_K_EXVF_X_X_X_X_GT_KILL_PYKILL"
                    + "\n"
                    + "2_strgval_"
                    + str(DEFirstFail)
                    + ","
                    + ADTLVMin(SDVmin, SDADTLParamList, IDV)
                )
                evg.PrintToItuff(
                    "2_tname_"
                    + module_name
                    + "::CTRL_X_X_K_EXVF_X_X_X_X_GT_KILL_PYKILL"
                    + "\n"
                    + "2_strgval_"
                    + str(DEFirstFail)
                    + ","
                    + ADTLVMin(SDVmin, SDADTLParamList, IDV)
                    + "\n",
                    "false",
                )
                DEFailFlag = 1
                PrintToDebugConsole("DEFirstFail = " + str(DEFirstFail))
            elif (
                SDSigmaDict[SDVMinGSDSEval] == 99
                and SOCFailFlag == 0
                and SDADTLParamList[3] == "SOC"
            ):
                SOCFirstFail = SDVMinGSDSEval + ":" + str(SDVmin)
                PrintToDebugConsole(
                    "2_tname_"
                    + module_name
                    + "::CTRL_X_X_K_EXVF_X_X_X_X_GT_KILL_PYKILL"
                    + "\n"
                    + "2_strgval_"
                    + str(SOCFirstFail)
                    + ","
                    + ADTLVMin(SDVmin, SDADTLParamList, IDV)
                )
                evg.PrintToItuff(
                    "2_tname_"
                    + module_name
                    + "::CTRL_X_X_K_EXVF_X_X_X_X_GT_KILL_PYKILL"
                    + "\n"
                    + "2_strgval_"
                    + str(SOCFirstFail)
                    + ","
                    + ADTLVMin(SDVmin, SDADTLParamList, IDV)
                    + "\n",
                    "false",
                )
                SOCFailFlag = 1
                PrintToDebugConsole("SOCFirstFail = " + str(SOCFirstFail))
                ###elif SDSigmaDict[SDVMinGSDSEval]==99 and IAFailFlag==0 and SDADTLParamList[3]=='IA':
            elif (
                SDSigmaDict[SDVMinGSDSEval] == 99
                and SOCFailFlag == 0
                and SDADTLParamList[3] == "FULLCHIP"
            ):
                FULLCHIPFirstFail = SDVMinGSDSEval + ":" + str(SDVmin)
                PrintToDebugConsole(
                    "2_tname_"
                    + module_name
                    + "::CTRL_X_X_K_EXVF_X_X_X_X_GT_KILL_PYKILL"
                    + "\n"
                    + "2_strgval_"
                    + str(FULLCHIPFirstFail)
                    + ","
                    + ADTLVMin(SDVmin, SDADTLParamList, IDV)
                )
                evg.PrintToItuff(
                    "2_tname_"
                    + module_name
                    + "::CTRL_X_X_K_EXVF_X_X_X_X_GT_KILL_PYKILL"
                    + "\n"
                    + "2_strgval_"
                    + str(FULLCHIPFirstFail)
                    + ","
                    + ADTLVMin(SDVmin, SDADTLParamList, IDV)
                    + "\n",
                    "false",
                )
                FULLCHIPFailFlag = 1
                PrintToDebugConsole("FULLCHIPFirstFail = " + str(FULLCHIPFirstFail))
        # Print Sigma/ADTL Params To ITuff
        evg.PrintToItuff(
            "2_tname_"
            + module_name
            + "::"
            + "OFFSET_"
            + str(SDVMinGSDSEval)
            + "\n"
            + "2_mrslt_"
            + str(SDSigmaDict[SDVMinGSDSEval])
            + "\n",
            "false",
        )
        evg.PrintToItuff(
            "2_tname_"
            + module_name
            + "::"
            + "PARAM_"
            + str(SDVMinGSDSEval)
            + "\n"
            + "2_strgval_"
            + str(SDVMinGSDS[1])
            + "\n",
            "false",
        )

    #############################
    ####### ITuffPrint ##########
    #############################

    # Max Sigma/Param Print
    evg.PrintToItuff(
        "2_tname_"
        + module_name
        + "::"
        + "MAXVALIDOFFSETPARAM"
        + "\n"
        + "2_strgval_"
        + str(MaxOffsetSearch)
        + "\n",
        "false",
    )
    evg.PrintToItuff(
        "2_tname_"
        + module_name
        + "::"
        + "MAXVALIDOFFSETRESULT"
        + "\n"
        + "2_mrslt_"
        + str(MaxOffset)
        + "\n",
        "false",
    )

    #############################
    ####### PortRouting #########
    #############################
    ###PrintToDebugConsole('Flags[MD,GT,IA,IPU]='+str(MDFailFlag)+','+str(GTFailFlag)+','+str(IAFailFlag)+','+str(IPUADTL))
    if GTFailFlag == 1:
        evg.SetSitePort(0, 2)
    elif DEFailFlag == 1:
        evg.SetSitePort(0, 2)
    elif SOCFailFlag == 1:
        evg.SetSitePort(0, 3)
    elif FULLCHIPFailFlag == 1:
        evg.SetSitePort(0, 4)


#############################
####### FunctionDef #########
#############################


def ADTLVMin(VMin, ADTLInputList, RawIDV):
    slope = float(ADTLInputList[0])
    intercept = float(ADTLInputList[1])
    offsetkill = float(ADTLInputList[2])
    ADTLVminstr = str(slope * RawIDV + intercept + offsetkill)
    # PrintToDebugConsole("slope = " + str(slope) + "_intercept =" + str(intercept) + "_offsetkill =" + str(offsetkill) + "_ADTLVminstr =" + str(ADTLVminstr))
    return ADTLVminstr


def OffsetEval(VMin, ADTLInputList, RawIDV):
    if VMin < 0:
        return -555
    else:
        slope = float(ADTLInputList[0])
        intercept = float(ADTLInputList[1])
        ADTLOffsetKill = float(ADTLInputList[2])
        ceilingoffset = float(VMin - (slope * RawIDV + intercept))
        # PrintToDebugConsole("ceilingoffset = " + str(ceilingoffset) + "VMIin =" + str(VMin) + "ADTLVminstr =" + str(slope*RawIDV+intercept))
        if ceilingoffset > ADTLOffsetKill:
            return 99
        elif ceilingoffset < 0:
            return 0
        else:
            return ceilingoffset


def PrintToDebugConsole(strtoprint):
    ### prints to Console if Debug Mode is set to Verbose or Obnoxious only ###
    ### valid debug_mode values = BRIEF, DISABLED, OBNOXIOUS, VERBOSE ###
    if s_debug_mode == "VERBOSE" or s_debug_mode == "OBNOXIOUS":
        evg.PrintToConsole(str(strtoprint))
