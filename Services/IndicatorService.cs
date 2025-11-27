using AdminIndicatorFactoryLibrary;
using AdminIndicatorFactoryLibrary.dto;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace AdminIndicatorFactoryBusinessApi.Services
{
    public interface IIndicatorService
    {
        Task<IndicatorCollection> GetIndicatorsList();

        Task<IndicatorLookUpCollection> GetIndicatorLookUps();

        Task<dtoIndicator> GetIndicator(int id);
    }

    public class IndicatorService : IIndicatorService
    {
        private readonly ILogService _logger;
        private readonly string _webApiBase;
        private readonly string _webApiIndicator;
        private readonly string _mediaGetIndicatorsList;
        private readonly string _mediaGetIndicatorLookUps;
        private readonly string _mediaGetIndicator;

        public IndicatorService(ILogService logger, IConfiguration configuration)
        {
            _logger = logger;
            _webApiBase = configuration["BaseUri:AdminIndicatorFactoryWebApi"];
            _webApiIndicator = configuration["AdminIndicatorFactoryWebApi:Indicators"];
            _mediaGetIndicatorsList = configuration["Media:GetIndicatorsList"];
            _mediaGetIndicatorLookUps = configuration["Media:GetIndicatorLookUps"];
            _mediaGetIndicator = configuration["Media:GetIndicator"];
        }

        private async Task<string> GetAsyncString(string endAddress, string defaultHeader, string strParameters)
        {
            string rValue = string.Empty;
            try
            {
                using (var client = new HttpClient())
                {
                    client.BaseAddress = new Uri(_webApiBase);
                    client.DefaultRequestHeaders.Accept.Clear();
                    if (defaultHeader.Trim().Length > 0) client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(defaultHeader));
                    endAddress += strParameters;

                    var response = await client.GetAsync(endAddress);
                    if ((response != null) && (response.IsSuccessStatusCode))
                    {
                        using (var content = response.Content)
                        {
                            rValue = await content.ReadAsStringAsync();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                string customMessage = "Error to get string value from DataAPI.";
                // LogInfo logInfo = new LogInfo("AdminIndicatorFactoryBusinessApi", "IndicatorService", "GetAsyncString", "error", "", null, customMessage, ex.Message);
                // _logger.WriteLogMessage(logInfo);
            }
            return rValue;
        }

        public async Task<IndicatorLookUpCollection> GetIndicatorLookUps()
        {
            IndicatorLookUpCollection indicatorLookUpCollection = new IndicatorLookUpCollection();
            try
            {
                string json = await GetAsyncString(_webApiIndicator, _mediaGetIndicatorLookUps, "");
                indicatorLookUpCollection = JsonConvert.DeserializeObject<IndicatorLookUpCollection>(json);
            }
            catch (Exception ex)
            {
                string customMessage = "Error to get list of indicator look-up values from DataAPI.";
                // LogInfo logInfo = new LogInfo("AdminIndicatorFactoryBusinessApi", "IndicatorService", "GetIndicatorLookUps", "error", "", null, customMessage, ex.Message);
                // _logger.WriteLogMessage(logInfo);
            }
            return indicatorLookUpCollection;
        }

        public async Task<IndicatorCollection> GetIndicatorsList()
        {
            IndicatorCollection indicatorsList = new IndicatorCollection();
            try
            {
                string json = await GetAsyncString(_webApiIndicator, _mediaGetIndicatorsList, "");
                indicatorsList = JsonConvert.DeserializeObject<IndicatorCollection>(json);
            }
            catch (Exception ex)
            {
                string customMessage = "Error to get list of indicators from DataAPI.";
                // LogInfo logInfo = new LogInfo("AdminIndicatorFactoryBusinessApi", "IndicatorService", "GetIndicatorsList", "error", "", null, customMessage, ex.Message);
                // _logger.WriteLogMessage(logInfo);
            }
            return indicatorsList;
        }

        public async Task<dtoIndicator> GetIndicator(int id)
        {
            dtoIndicator dtoInd = new dtoIndicator();
            try
            {
                string json = await GetAsyncString(_webApiIndicator, _mediaGetIndicator, $"?id={id}");
                dtoInd = JsonConvert.DeserializeObject<dtoIndicator>(json);
            }
            catch (Exception ex)
            {
                string customMessage = "Error to get list of indicators from DataAPI.";
                // LogInfo logInfo = new LogInfo("AdminIndicatorFactoryBusinessApi", "IndicatorService", "GetIndicator", "error", "", null, customMessage, ex.Message);
                // _logger.WriteLogMessage(logInfo);
            }
            return dtoInd;
        }
    }
}