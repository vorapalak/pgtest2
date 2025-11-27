using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdminIndicatorFactoryBusinessApi.Services;
using AdminIndicatorFactoryLibrary;
using AdminIndicatorFactoryLibrary.dto;
using AdminIndicatorFactoryLibrary.Helpers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace AdminIndicatorFactoryBusinessApi.Controllers
{
    [ApiVersion("1.0")]
    [Route("api/v{v:apiVersion}/business/[controller]")]
    [ApiController]
    public class LogController : ControllerBase
    {
        private readonly ILogService _logger;

        public LogController(ILogService logger)
        {
            _logger = logger;
        }

        [HttpPost]
        [Route("LogMessage")]
        [RequestHeaderMatchesMediaType("Accept", new[] { "application/pg.adminindicatorfactorybusinessapi.logmessage+json" })]
        public IActionResult LogMessage([FromBody] LogInfo logInfo)
        {
            try
            {
            //    JContainer jc = logdata as JContainer;
            //    JToken jcMessage = jc.First;
            //    JToken first = jcMessage.First;
                LogInfo logRecord = new LogInfo();
                logRecord = logInfo;
            //    LogInfo logRecord = JsonConvert.DeserializeObject<LogInfo>(first.ToString());
                //_logger.WriteLogMessage(logRecord);
                return StatusCode(StatusCodes.Status200OK);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
    }
}