using AdminIndicatorFactoryLibrary;
using AdminIndicatorFactoryLibrary.dto;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace AdminIndicatorFactoryBusinessApi.Services
{


    public class LogService : ILogService
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(typeof(Program));
        private readonly string _logApiBase;
        private readonly string _logApiWriteLogInfo;
        private readonly string _mediaWriteLogInfo;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly string _appName = "AdminIndicatorFactoryBusinessApi";
        private readonly IWebHostEnvironment _env;

        public LogService(IConfiguration configuration, IWebHostEnvironment env, IHttpClientFactory httpClientFactory)
        {
            _logApiBase = configuration["WebApi:LogApi"];
            _logApiWriteLogInfo = configuration["LogApi:WriteLogInfo"];
            _mediaWriteLogInfo = configuration["Media:WriteLogInfo"];
            _env = env;
            _httpClientFactory = httpClientFactory;
        }

        public void WriteLogInfo(string appSource, string appMethod, string customMessage, string strException, string logLevel)
        {
            LoggingInfo logRecord = new LoggingInfo(Environment.MachineName, _appName, appSource, appMethod, customMessage, strException, logLevel, _env.EnvironmentName, "", "", 0, 0, 0, 0, 0);

            GetRequestAsync(_logApiBase, _logApiWriteLogInfo, _mediaWriteLogInfo, logRecord);
        }

        public void WriteLogInfo(string appSource, string appMethod, string customMessage, string strException, string logLevel, string appFileName, string userEmail, int userID, int authUserID, int hospID, int hospUnitID, int indID)
        {
            LoggingInfo logRecord = new LoggingInfo
            (Environment.MachineName, _appName, appSource, appMethod, customMessage, strException, logLevel, _env.EnvironmentName, appFileName, userEmail, userID, authUserID, hospID, hospUnitID, indID);

            GetRequestAsync(_logApiBase, _logApiWriteLogInfo, _mediaWriteLogInfo, logRecord);
        }

        public async void GetRequestAsync(string logApiBase, string endAddress, string strMedia, LoggingInfo logRecord)
        {
            try
            {
                using (var httpClient = new HttpClient())
                {
                    var stringLogRecord = JsonConvert.SerializeObject(logRecord);
                    var httpContent = new StringContent(stringLogRecord, Encoding.UTF8, "application/json");
                    string strUri = logApiBase + endAddress;

                    //System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
                    //Accept all server certificate
                    ServicePointManager.ServerCertificateValidationCallback =
                        delegate (object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
                        {
                            return true;
                        };

                    httpClient.DefaultRequestHeaders.Accept.Clear();
                    if (strMedia.Trim().Length > 0) httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(strMedia));

                    var httpResponse = await httpClient.PostAsync(strUri, httpContent);

                    if (httpResponse.Content != null)
                    {
                        var responseContent = await httpResponse.Content.ReadAsStringAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error($"LogService::GetRequestAsync: " + ex.Message);
            }
        }
    }
}