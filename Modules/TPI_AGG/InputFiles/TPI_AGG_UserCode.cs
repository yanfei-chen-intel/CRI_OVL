namespace TPI_AGG
{
    using System;
    using Prime.ConsoleService;
    using Prime.DatalogService;
    using Prime.DatalogService.DatalogSpec;
    using Prime.SessionService;
    using Prime.SharedStorageService;
    using System.Collections.Generic;
    using System.Runtime.Remoting;


    public class Callbacks
    {
        public string PrintEUCountToItuff()
        {
            var ituffWritersTR = Prime.Services.DatalogService.GetItuffStrgvalWriter();
            var ituffWriter = Prime.Services.DatalogService.GetItuffMrsltWriter();
            const string sEUCountTokenToRead = "EUCOUNT"; //512/448/384
            //const string sDECountTokenToRead = "DECOUNT";
            const string sLPDDR_CHTokenToRead = "LPDDR_CH"; //20/16A/16B/16C/12A
            const string sMEDIABOXTokenToRead = "MEDIABOX"; //4/3
            const string sL3TokenToRead = "L3"; //32/24
            const string sPCIE_CHTokenToRead = "PCIE_CH";//16/0
            //const string sDISP_PHYTokenToRead = "DISP_PHY";

            string sEUCount = Prime.Services.SharedStorageService.GetRowFromTable<string>(sEUCountTokenToRead, Prime.SharedStorageService.Context.DUT, Prime.Base.ServiceStore<ISessionService>.Service.GetCurrentThreadSessionContextContainer());
            int iEUCount = Convert.ToInt32(sEUCount);
            ituffWriter.SetCustomTname("GT_EUCOUNT");
            ituffWriter.SetPrecision(0);
            ituffWriter.SetData(iEUCount);
            Prime.Services.DatalogService.WriteToItuff(ituffWriter, Prime.Base.ServiceStore<ISessionService>.Service.GetCurrentThreadSessionContextContainer());

            //string sDECount = Prime.Services.SharedStorageService.GetRowFromTable<string>(sDECountTokenToRead, Prime.SharedStorageService.Context.DUT, Prime.Base.ServiceStore<ISessionService>.Service.GetCurrentThreadSessionContextContainer());
            //int iDECount = Convert.ToInt32(sDECount);
            //ituffWriter.SetCustomTname("DE_SKU");
            //ituffWriter.SetPrecision(0);
            //ituffWriter.SetData(iDECount);
            //Prime.Services.DatalogService.WriteToItuff(ituffWriter, Prime.Base.ServiceStore<ISessionService>.Service.GetCurrentThreadSessionContextContainer());

            string sLPDDR_CH = Prime.Services.SharedStorageService.GetRowFromTable<string>(sLPDDR_CHTokenToRead, Prime.SharedStorageService.Context.DUT, Prime.Base.ServiceStore<ISessionService>.Service.GetCurrentThreadSessionContextContainer());
            //int iLPDDR_CH = Convert.ToInt32(sLPDDR_CH);
            ituffWritersTR.SetCustomTname("LPDDR_CH");
            //ituffWriter.SetPrecision(0);
            ituffWritersTR.SetData(sLPDDR_CH);
            Prime.Services.DatalogService.WriteToItuff(ituffWritersTR, Prime.Base.ServiceStore<ISessionService>.Service.GetCurrentThreadSessionContextContainer());

            string sMEDIABOX = Prime.Services.SharedStorageService.GetRowFromTable<string>(sMEDIABOXTokenToRead, Prime.SharedStorageService.Context.DUT, Prime.Base.ServiceStore<ISessionService>.Service.GetCurrentThreadSessionContextContainer());
            int iMEDIABOX = Convert.ToInt32(sMEDIABOX);
            ituffWriter.SetCustomTname("MEDIABOX");
            ituffWriter.SetPrecision(0);
            ituffWriter.SetData(iMEDIABOX);
            Prime.Services.DatalogService.WriteToItuff(ituffWriter, Prime.Base.ServiceStore<ISessionService>.Service.GetCurrentThreadSessionContextContainer());

            string sL3 = Prime.Services.SharedStorageService.GetRowFromTable<string>(sL3TokenToRead, Prime.SharedStorageService.Context.DUT, Prime.Base.ServiceStore<ISessionService>.Service.GetCurrentThreadSessionContextContainer());
            int iL3 = Convert.ToInt32(sL3);
            ituffWriter.SetCustomTname("L3");
            ituffWriter.SetPrecision(0);
            ituffWriter.SetData(iL3);
            Prime.Services.DatalogService.WriteToItuff(ituffWriter, Prime.Base.ServiceStore<ISessionService>.Service.GetCurrentThreadSessionContextContainer());

            string sPCIE_CH = Prime.Services.SharedStorageService.GetRowFromTable<string>(sPCIE_CHTokenToRead, Prime.SharedStorageService.Context.DUT, Prime.Base.ServiceStore<ISessionService>.Service.GetCurrentThreadSessionContextContainer());
            int iPCIE_CH = Convert.ToInt32(sPCIE_CH);
            ituffWriter.SetCustomTname("PCIE_CH");
            ituffWriter.SetPrecision(0);
            ituffWriter.SetData(iPCIE_CH);
            Prime.Services.DatalogService.WriteToItuff(ituffWriter, Prime.Base.ServiceStore<ISessionService>.Service.GetCurrentThreadSessionContextContainer());

            //string sDISP_PHY = Prime.Services.SharedStorageService.GetRowFromTable<string>(sDISP_PHYTokenToRead, Prime.SharedStorageService.Context.DUT, Prime.Base.ServiceStore<ISessionService>.Service.GetCurrentThreadSessionContextContainer());
            //int iDISP_PHY = Convert.ToInt32(sDISP_PHY);
            //ituffWriter.SetCustomTname("DISP_PHY");
            //ituffWriter.SetPrecision(0);
            //ituffWriter.SetData(iDISP_PHY);
            //Prime.Services.DatalogService.WriteToItuff(ituffWriter, Prime.Base.ServiceStore<ISessionService>.Service.GetCurrentThreadSessionContextContainer());

            return "1";
        }
    }
}