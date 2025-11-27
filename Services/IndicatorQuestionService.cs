using AdminIndicatorFactoryLibrary;
using AdminIndicatorFactoryLibrary.dto;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace AdminIndicatorFactoryBusinessApi.Services
{
    public interface IIndicatorQuestionService
    {
        Task<IndicatorQuestionInfo> GetIndicatorQuestionList(int indicatorId);
    }
    public class IndicatorQuestionService : IIndicatorQuestionService
    {
        private readonly ILogService _logger;
        private readonly string _webApiBase;
        private readonly string _webApiIndicatorQuestion;
        private readonly string _mediaGetIndicatorQuestionList;
        private readonly string _mediaGtDBTableTypes;
        private readonly string _mediaGetQuestionTypes;

        public IndicatorQuestionService(ILogService logger, IConfiguration configuration)
        {
            _logger = logger;
            _webApiBase = configuration["WebApi:AdminIndicatorFactoryWebApi"];
            _webApiIndicatorQuestion = configuration["AdminIndicatorFactoryWebApi:IndicatorQuestion"];
            _mediaGetIndicatorQuestionList = configuration["Media:GetIndicatorQuestions"];
            _mediaGtDBTableTypes = configuration["Media:GetDBTableTypes"];
            _mediaGetQuestionTypes = configuration["Media:GetQuestionTypes"];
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
                //LogInfo logInfo = new LogInfo("AdminIndicatorFactoryBusinessApi", "IndicatorService", "GetAsyncString", "error", "", null, customMessage, ex.Message);
                //_logger.WriteLogMessage(logInfo);
            }
            return rValue;
        }


        public async Task<IndicatorQuestionInfo> GetIndicatorQuestionList(int indicatorId)
        {
            IndicatorQuestionInfo indicatorQuestionInfo = new IndicatorQuestionInfo();
            try
            {
                dtoIndicatorQuestionInfo questionInfo = await GetQuestions(indicatorId);
                List<LuQuestionType> questionTypeList = await GetQuestionTypes();
                List<LuDBTableType> dbTableTypeList = await GetDBTableTypes();

                indicatorQuestionInfo.indicatorQuestion = questionInfo;
                indicatorQuestionInfo.questionTypeList = questionTypeList;
                indicatorQuestionInfo.dbTableTypeList = dbTableTypeList;
            }
            catch (Exception ex)
            {
                string customMessage = "Error to get list of Question Type look-up values from DataAPI.";
                //LogInfo logInfo = new LogInfo("AdminIndicatorFactoryBusinessApi", "Indicator Question Service", "GetQuestionType", "error", "", null, customMessage, ex.Message);
                //_logger.WriteLogMessage(logInfo);
            }
            return indicatorQuestionInfo;


        }

        private async Task<dtoIndicatorQuestionInfo> GetQuestions(int indicatorId)
        {
            dtoIndicatorQuestionInfo indicatorQuestionInfo = new dtoIndicatorQuestionInfo();
            try
            {
                string json = await GetAsyncString(_webApiIndicatorQuestion + "/GetIndicatorQuestions?", _mediaGetIndicatorQuestionList, "indicatorId=" + indicatorId.ToString());
                indicatorQuestionInfo = JsonConvert.DeserializeObject<dtoIndicatorQuestionInfo>(json);
            }
            catch (Exception ex)
            {
                string customMessage = "Error to get list of indicator questions values from DataAPI.";
                //LogInfo logInfo = new LogInfo("AdminIndicatorFactoryBusinessApi", "Indicator Question Service", "Get Indicator Question List", "error", "", null, customMessage, ex.Message);
                //_logger.WriteLogMessage(logInfo);
            }
            return indicatorQuestionInfo;
        }

        private async Task<List<LuDBTableType>> GetDBTableTypes()
        {
            List<LuDBTableType> luDBTableTypeList = new List<LuDBTableType>();
            try
            {
                string json = await GetAsyncString(_webApiIndicatorQuestion+ "/GetDBTableTypes", _mediaGtDBTableTypes, "");
                luDBTableTypeList = JsonConvert.DeserializeObject<List<LuDBTableType>>(json);
            }
            catch (Exception ex)
            {
                string customMessage = "Error to get list of DBTabletype look-up values from DataAPI.";
                // LogInfo logInfo = new LogInfo("AdminIndicatorFactoryBusinessApi", "Indicator Question Service", "GetDBtableTypes", "error", "", null, customMessage, ex.Message);
                // _logger.WriteLogMessage(logInfo);
            }
            return luDBTableTypeList;
        }
        private async Task<List<LuQuestionType>> GetQuestionTypes()
        {
            List<LuQuestionType> luQuestionTypeList = new List<LuQuestionType>();
            try
            {
                string json = await GetAsyncString(_webApiIndicatorQuestion+ "/GetQuestionTypes", _mediaGetQuestionTypes, "");
                luQuestionTypeList = JsonConvert.DeserializeObject<List<LuQuestionType>>(json);
            }
            catch (Exception ex)
            {
                string customMessage = "Error to get list of Question Type look-up values from DataAPI.";
                //LogInfo logInfo = new LogInfo("AdminIndicatorFactoryBusinessApi", "Indicator Question Service", "GetQuestionType", "error", "", null, customMessage, ex.Message);
                //_logger.WriteLogMessage(logInfo);
            }
            return luQuestionTypeList;
        }
    }
}
