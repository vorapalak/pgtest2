using AdminIndicatorFactoryBusinessApi.Services;
using AdminIndicatorFactoryLibrary;
using AdminIndicatorFactoryLibrary.dto;
using AdminIndicatorFactoryLibrary.Helpers;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace AdminIndicatorFactoryBusinessApi.Controllers
{
    [ApiVersion("1.0")]
    [Route("api/v{v:apiVersion}/business/[controller]/[action]")]
    [ApiController]
  
    public class IndicatorQuestionController : ControllerBase
    {

        private readonly ILogService _logger;
        private readonly IIndicatorQuestionService _indicatorQuestionService;

        public IndicatorQuestionController(ILogService logger, IIndicatorQuestionService indicatorQuestionService)
        {
            _logger = logger;
            _indicatorQuestionService = indicatorQuestionService;
        }


        [HttpGet(Name = "GetIndicatorQuestionList")]
        [EnableCors("CorsPolicy")]
        [RequestHeaderMatchesMediaType("Accept", new[] { "application/pg.adminindicatorfactorybusinessapi.getindicatorQuestions+json" })]
        public async Task<ActionResult> GetIndicatorQuestionList(int indicatorId)
        {
            try
            {
                IndicatorQuestionInfo indicatorQuestions = await _indicatorQuestionService.GetIndicatorQuestionList(indicatorId);
             
                 return StatusCode(StatusCodes.Status200OK, indicatorQuestions);
               
            }
            catch (System.Exception ex)
            {
                string customMessage = "Error to get list of indicators from DataAPI.";
                //LogInfo logInfo = new LogInfo("AdminIndicatorFactoryBusinessApi", "IndicatorQuestionController", "GetIndicatorQuestions", "error", "", null, customMessage, ex.Message);
                //_logger.WriteLogMessage(logInfo);
                return StatusCode(StatusCodes.Status500InternalServerError, customMessage);
            }
        }
    }
}
