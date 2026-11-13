
using Inventec.Common.Logging;
using System;
namespace SAR.MANAGER.Base
{
    class ApiConsumerStore
    {
        static string uriMrs = System.Configuration.ConfigurationManager.AppSettings["MANAGER.Base.ApiConsumerStore.Mrs"];

        private static Inventec.Common.WebApiClient.ApiConsumer sdaConsumer;
        internal static Inventec.Common.WebApiClient.ApiConsumer SdaConsumer
        {
            get
            {
                if (sdaConsumer == null)
                {
                    sdaConsumer = new Inventec.Common.WebApiClient.ApiConsumer(System.Configuration.ConfigurationManager.AppSettings["MANAGER.Base.ApiConsumerStore.Sda"], ApplicationConfig.APPLICATION_CODE);
                }
                return sdaConsumer;
            }
        }

        internal static Inventec.Common.WebApiClient.ApiConsumer MrsConsumer
        {
            get
            {
                return new Inventec.Common.WebApiClient.ApiConsumer(uriMrs, ApplicationConfig.APPLICATION_CODE);
            }
        }

        /// <summary>
        /// Tao moi moi lan goi de luon mang token cua request hien tai.
        /// Dung chung dia chi ACS voi phan kiem tra token (khoa co san tren moi may chu SAR), khong khai bao khoa rieng
        /// </summary>
        internal static Inventec.Common.WebApiClient.ApiConsumer AcsConsumer
        {
            get
            {
                string tokenCode = Inventec.Token.ResourceSystem.ResourceTokenManager.GetTokenCode();
                return new Inventec.Common.WebApiClient.ApiConsumer(System.Configuration.ConfigurationManager.AppSettings["Inventec.Token.ResourceSystem.AcsTokenGet.Uri.Base"], tokenCode, ApplicationConfig.APPLICATION_CODE);
            }
        }
    }
}
