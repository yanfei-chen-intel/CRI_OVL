// ///////////////////////////////////////////////////////////////////////////////////////////////////////////////
// INTEL CONFIDENTIAL
// Copyright (2019) (2021) Intel Corporation
//
// The source code contained or described herein and all documents related to the source code ("Material") are
// owned by Intel Corporation or its suppliers or licensors. Title to the Material remains with Intel Corporation
// or its suppliers and licensors. The Material contains trade secrets and proprietary and confidential
// information of Intel Corporation or its suppliers and licensors. The Material is protected by worldwide copyright
// and trade secret laws and treaty provisions. No part of the Material may be used, copied, reproduced, modified,
// published, uploaded, posted, transmitted, distributed, or disclosed in any way without Intel Corporation's prior express
// written permission.
//
// No license under any patent, copyright, trade secret or other intellectual property right is granted to or
// conferred upon you by disclosure or delivery of the Materials, either expressly, by implication, inducement,
// estoppel or otherwise. Any license under such intellectual property rights must be express and approved by
// Intel in writing.
// ///////////////////////////////////////////////////////////////////////////////////////////////////////////////

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
#pragma warning disable SA1600 // Elements should be documented
#pragma warning disable SA1649 // File name should match first type name
#pragma warning disable SA1027 // Use tabs and spaces correctly
#pragma warning disable SA1400 // Declare an access modifier
#pragma warning disable SA1302 // Interface names should begin with I

namespace CommonParametersExtensions
{
	/* Common Params reference: https://dev.azure.com/mit-us/PrimeWiki/_wiki/wikis/PrimeWiki.wiki/103851/Common-parameters-TOS4?anchor=adding-common-parameter-in-the-user-source-code
	 <Interface>
	     <Test Parameter>

	 IPatConfigSetPointsCommonParam
	     SetPointsPlistMode
	     SetPointsPlistParamName
	     SetPointsRegEx
	     SetPointsPreInstance
	     SetPointsPostInstance

	 FivrConditionCommonParam
	     FivrConditionName
	     FivrConditionPlistParamName

	 IFlowIndexCommonParam
	     FlowIndex
	     FlowIndexCallbackName

	 IPostInstanceCommonParam
	     PostInstance

	 IPreInstanceCommonParam
	     PreInstance

	 IPrePlistCommonParam
	     PrePlist

	 IRelayTestConditionCommonParam
	     RelayTestConditionName

	 ISoftwareTriggerCommonParam
	     SoftwareTriggerCallBack
	*/

	interface TestMethodBase : // AuxiliaryTC, SPEXSignalFile, PTHGetSetGsdsDffTC
		Prime.TestMethods.CommonParams.IPreInstanceCommonParam,
		Prime.TestMethods.CommonParams.IPostInstanceCommonParam,
        Prime.TestMethods.CommonParams.IApplyEndSequenceParameter
    {
	}

	interface PrimeFunctionalTestMethod : // DDGFunctionalTC
		Prime.TestMethods.CommonParams.IPatConfigSetPointsCommonParam
	{
	}

	interface PrimeGfxSsnScoreBoardTestMethod :
		Prime.TestMethods.CommonParams.IPatConfigSetPointsCommonParam,
		Prime.TestMethods.CommonParams.IPrePlistCommonParam
	{
	}

	interface PrimePauseTestMethod :
		Prime.TestMethods.CommonParams.IPatConfigSetPointsCommonParam
	{
	}

	interface PrimeScanSPOFITestMethod :
		Prime.TestMethods.CommonParams.IPatConfigSetPointsCommonParam
	{
	}

	interface PrimeShmooTestMethod : // DDGShmooTC
		Prime.TestMethods.CommonParams.IPatConfigSetPointsCommonParam
	{
	}

	interface VminTC :
		Prime.TestMethods.CommonParams.IPatConfigSetPointsCommonParam
	{
	}
}