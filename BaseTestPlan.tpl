#----------------------------------------------------------------------------------------
#
# This .tpl file is designed to be used for several test programs in the solution.
# Any change to this file should be verified with all test programs.
#
#----------------------------------------------------------------------------------------

Version 1.0;

ProgramStyle = Modular;

TestPlan BASE;
Import "Common.imp";
Import "HDMT_DPSDefault.settings";

EndSequence
{
	#dps_off_basic_allps
	pwrdn_lvl_cat0
}

