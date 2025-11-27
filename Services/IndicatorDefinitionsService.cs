using System;
using System.Collections.Generic;
using Microsoft.Extensions.Configuration;
using System.Linq;
using System.Net.Http;
using AdminIndicatorFactoryLibrary.dto;
using System.Threading.Tasks;
using System.Net.Http.Headers;
using Newtonsoft.Json;
using AdminIndicatorFactoryLibrary.CustomExceptionMiddleware;
using AdminIndicatorFactoryLibrary;
using System.Net;

namespace AdminIndicatorFactoryBusinessApi.Services
{
    public interface IIndicatorDefinitionsService
    {
        Task<IndicatorDefinitionResult> GetIndicatorDefinitions();
    }
    public class IndicatorDefinitionsService : IIndicatorDefinitionsService
    {
        private readonly ILogService _logger;
        private readonly string _webApiBase;
        // private readonly string _webApiIndicatorDefinitions;
        private readonly string _mediaGetIndicatorDefinitions;
        private readonly string _appName;
        private readonly string _fileName;

        public IndicatorDefinitionsService(ILogService logger, IConfiguration configuration)
        {
            _appName = System.Reflection.Assembly.GetExecutingAssembly().GetName().Name;
            _fileName = System.Reflection.MethodBase.GetCurrentMethod().DeclaringType.Name;

            _logger = logger;
            _webApiBase = configuration["WebApi:AdminIndicatorFactoryWebApi"];
            // _webApiIndicatorDefinitions = configuration["AdminIndicatorFactoryWebApi:IndicatorDefinitions"];
            _mediaGetIndicatorDefinitions = configuration["Media:GetIndicatorDefinitions"];
        }

        public async Task<IndicatorDefinitionResult> GetIndicatorDefinitions()
        {
            IndicatorDefinitionResult indicatordefinitionResult = new IndicatorDefinitionResult();

            object json = await GetAsyncString(_webApiBase + "IndicatorDefinitions/GetIndicatorDefinitions", _mediaGetIndicatorDefinitions);
            indicatordefinitionResult = JsonConvert.DeserializeObject<IndicatorDefinitionResult>(json.ToString());

            return indicatordefinitionResult;
        }

        private async Task<object> GetAsyncString(string endAddress, string defaultHeader)
        {
            string rValue = string.Empty;
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(_webApiBase);
                client.DefaultRequestHeaders.Accept.Clear();
                if (defaultHeader.Trim().Length > 0) client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(defaultHeader));

                var response = await client.GetAsync(endAddress);
                // Check response
                if (response == null)
                {
                    ErrorDetails ed = new ErrorDetails(HttpStatusCode.NotFound, "", $"No response from DataApi for request:{endAddress}", "AdminIndicatorFactory", "IndicatorDefinitionsService.cs", "GetAsyncString");
                    throw new NoApiResponseException(ed);
                }

                // Read response content
                using (var content = response.Content)
                {
                    rValue = await content.ReadAsStringAsync();
                }

                // Let exception middleware handle errors
                if (!response.IsSuccessStatusCode)
                {
                    ErrorDetails ed = JsonConvert.DeserializeObject<ErrorDetails>(rValue);
                    ed.AppName = ed.AppName ?? _appName;
                    ed.AppFileName = ed.AppFileName ?? _fileName;
                    ed.AppMethod = ed.AppMethod ?? "GetAsyncString";
                    throw new ApiException(ed);
                }
            }
          
            return rValue;
        }
       


    }
}
