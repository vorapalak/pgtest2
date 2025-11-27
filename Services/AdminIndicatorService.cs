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
using System.Net;
using System.Text;

namespace AdminIndicatorFactoryBusinessApi.Services
{

    public interface IIndicatorinfoGetService
    {
        Task<AdminIndicator> GetIndicatorInfo(int indID);
    }
    public interface IIndicatorSaveService
    {
        Task<AdminIndicator> SaveIndicatorInfo(AdminIndicator saveAdminIndicator, int userID);
    }
    public interface IIndicatorsListService
    {
        Task<Indicators> GetIndicatorList();
    }

    public class AdminIndicatorService : IIndicatorinfoGetService, IIndicatorSaveService, IIndicatorsListService
    {
        private readonly string _webApiBase;
        private readonly string _mediaGetIndicatorInfo;
        private readonly string _appName;
        private readonly string _fileName;
        private readonly string _mediaSaveIndicatorInfo;
        private readonly string _mediaGetIndicatorList;
        public AdminIndicatorService(IConfiguration configuration)
        {
            _appName = System.Reflection.Assembly.GetExecutingAssembly().GetName().Name;
            _fileName = System.Reflection.MethodBase.GetCurrentMethod().DeclaringType.Name;
            _webApiBase = configuration["WebApi:AdminIndicatorFactoryWebApi"];
            _mediaGetIndicatorInfo = configuration["Media:GetIndicatorInfo"];
            _mediaSaveIndicatorInfo = configuration["Media:SaveIndicatorInfo"];
            _mediaGetIndicatorList = configuration["Media:GetIndicatorList"];
        }

        //routing for getting indicators list
        private async Task<object> GetAsyncString(string endAddress, string defaultHeader)
        {
            string rValue = string.Empty;
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(_webApiBase);
                client.DefaultRequestHeaders.Accept.Clear();
                if (defaultHeader.Trim().Length > 0) client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(defaultHeader));
                var response = await client.GetAsync(endAddress);
                if (response == null)
                {
                    ErrorDetails ed = new ErrorDetails(HttpStatusCode.NotFound, "", $"No response from DataApi for request:{endAddress}", "AdminIndicatorFactory", "AdminIndicatorService.cs", "GetAsyncString");
                    throw new NoApiResponseException(ed);
                }

                // Read response content
                using (var content = response.Content)
                {
                    rValue = await content.ReadAsStringAsync();
                }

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

        //routing to get indicators list by ID
        private async Task<object> GetAsyncString(string endAddress, string defaultHeader, string strParameters)
        {
            string rValue = string.Empty;
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(_webApiBase);
                client.DefaultRequestHeaders.Accept.Clear();
                if (defaultHeader.Trim().Length > 0) client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(defaultHeader));
                endAddress += strParameters;
                var response = await client.GetAsync(endAddress);
                if (response == null)
                {
                    ErrorDetails ed = new ErrorDetails(HttpStatusCode.NotFound, "", $"No response from DataApi for request:{endAddress}", "AdminIndicatorFactory", "AdminIndicatorService.cs", "GetAsyncString");
                    throw new NoApiResponseException(ed);
                }

                // Read response content
                using (var content = response.Content)
                {
                    rValue = await content.ReadAsStringAsync();
                }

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
        public async Task<AdminIndicator> GetIndicatorInfo(int indID)
        {
            AdminIndicator getindicatorinfo = new AdminIndicator();
            string strParameters = $"?indID={indID}";
            object json = await GetAsyncString(_webApiBase + "AdminIndicator/GetIndicatorInfo", _mediaGetIndicatorInfo, strParameters);
            getindicatorinfo = JsonConvert.DeserializeObject<AdminIndicator>(json.ToString());
            return getindicatorinfo;
        }

        //routing to save/update indicator info
        public async Task<AdminIndicator> SaveIndicatorInfo(AdminIndicator saveAdminIndicator, int userID)
        {
            AdminIndicator resultAdminIndicator = new AdminIndicator();
            HttpClient httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.Accept.Clear();
            httpClient.BaseAddress = new Uri(_webApiBase);
            httpClient.DefaultRequestHeaders.Accept.Clear();
            var route = "AdminIndicator/SaveIndicatorInfo";
            httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(_mediaSaveIndicatorInfo));
            httpClient.DefaultRequestHeaders.Add("userID", userID.ToString());
            HttpRequestMessage requestMessage = new HttpRequestMessage(new HttpMethod("POST"), $"{httpClient.BaseAddress}{route}");
            // var response = await httpClient.PostAsJsonAsync(route, saveAdminIndicator);

            var saveAdminContent = JsonConvert.SerializeObject(saveAdminIndicator);
            var httpContent = new StringContent(saveAdminContent, Encoding.UTF8, "application/json");
            var response = await httpClient.PostAsync(route, httpContent);
            string content = string.Empty;
            if (response == null)
            {
                ErrorDetails ed = new ErrorDetails(HttpStatusCode.NotFound, "", $"No response from DataApi for request:{route}", "AdminIndicatorFactory", "AdminIndicatorService.cs", "SaveIndicatorInfo");
                throw new NoApiResponseException(ed);
            }
            if (response.IsSuccessStatusCode)
            {
                resultAdminIndicator = JsonConvert.DeserializeObject<AdminIndicator>(response.Content.ReadAsStringAsync().Result);
            }
            if (!response.IsSuccessStatusCode)
            {
                content = Convert.ToString(response.Content.ReadAsStringAsync().Result);

                ErrorDetails ed = JsonConvert.DeserializeObject<ErrorDetails>(content);
                ed.AppName = ed.AppName ?? _appName;
                ed.AppFileName = ed.AppFileName ?? _fileName;
                ed.AppMethod = ed.AppMethod ?? "SaveIndicatorInfo";
                throw new ApiException(ed);
            }
            return resultAdminIndicator;
        }
        private void appendUserData(HttpClient httpClient, string userID)
        {
            httpClient.DefaultRequestHeaders.Add("user", userID);
        }

        public async Task<Indicators> GetIndicatorList()
        {
            Indicators indicatorsList = new Indicators();
            object json = await GetAsyncString(_webApiBase + "AdminIndicator/GetIndicatorList", _mediaGetIndicatorList);
            indicatorsList = JsonConvert.DeserializeObject<Indicators>(json.ToString());
            return indicatorsList;
        }

    }
}
