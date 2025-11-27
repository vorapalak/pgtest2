using AdminIndicatorFactoryBusinessApi.Models;
using AdminIndicatorFactoryBusinessApi.Services;
using AdminIndicatorFactoryLibrary;
using AdminIndicatorFactoryLibrary.dto;
using AdminIndicatorFactoryLibrary.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;

namespace AdminIndicatorFactoryBusinessApi.Controllers
{
    [Authorize]    
    [ApiVersion("1.0")]
    [Route("api/v{v:apiVersion}/business/[controller]")]
    [ApiController]
   
    public class IndicatorController : ControllerBase
    {
        private readonly ILogService _logger;
        private readonly IIndicatorService _indicatorService;
        private readonly IUserService _userService;

        private AppUser oUser;

        public IndicatorController(ILogService logger, IIndicatorService indicatorService, IUserService userService)
        {
            _logger = logger;
            _indicatorService = indicatorService;
            _userService = userService;
        }

        [HttpGet(Name = "GetIndicatorsList")]
        [EnableCors("CorsPolicy")]
        [RequestHeaderMatchesMediaType("Accept", new[] { "application/pg.adminindicatorfactorybusinessapi.getindicatorslist+json" })]
        public async Task<ActionResult> GetIndicatorsList()
        {
            try
            {
                oUser = _userService.GetUserFromToken(HttpContext.User.Identity as ClaimsIdentity);
                IndicatorCollection indicatorsList = new IndicatorCollection();
                indicatorsList = await _indicatorService.GetIndicatorsList();
                if (indicatorsList.indicators.Count > 0)
                {
                    return StatusCode(StatusCodes.Status200OK, indicatorsList);
                }
                else
                {
                    return StatusCode(StatusCodes.Status200OK, "There are no indicators.");
                }
            }
            catch (System.Exception ex)
            {
                string customMessage = "Error to get list of indicators from DataAPI.";
                LogInfo logInfo = new LogInfo("AdminIndicatorFactoryBusinessApi", "IndicatorController", "GetIndicators", "error", "", null, customMessage, ex.Message);
                // _logger.WriteLogMessage(logInfo);
                return StatusCode(StatusCodes.Status500InternalServerError, customMessage);
            }
        }

        [HttpGet(Name = "GetIndicatorLookUp")]
        [EnableCors("CorsPolicy")]
        [RequestHeaderMatchesMediaType("Accept", new[] { "application/pg.adminindicatorfactorybusinessapi.getindicatorlookup+json" })]
        public async Task<ActionResult> GetIndicatorLookUp()
        {
            try
            {
                IndicatorLookUpCollection indicatorLookUpCollection = new IndicatorLookUpCollection();
                indicatorLookUpCollection = await _indicatorService.GetIndicatorLookUps();
                return StatusCode(StatusCodes.Status200OK, indicatorLookUpCollection);
            }
            catch (System.Exception ex)
            {
                string customMessage = "Error to get list of indicator look-up values from DataAPI.";
                // LogInfo logInfo = new LogInfo("AdminIndicatorFactoryBusinessApi", "IndicatorController", "GetIndicatorLookUp", "error", "", null, customMessage, ex.Message);
                // _logger.WriteLogMessage(logInfo);
                return StatusCode(StatusCodes.Status500InternalServerError, customMessage);
            }
        }

        [HttpGet(Name = "GetIndicator")]
        [EnableCors("CorsPolicy")]
        [RequestHeaderMatchesMediaType("Accept", new[] { "application/pg.adminindicatorfactorybusinessapi.getindicator+json" })]
        public async Task<ActionResult> GetIndicator(int id)
        {
            try
            {
                dtoIndicator dtoIndicator = new dtoIndicator();
                if (id > 0)
                {
                    dtoIndicator = await _indicatorService.GetIndicator(id);
                }
                return StatusCode(StatusCodes.Status200OK, dtoIndicator);
            }
            catch (System.Exception ex)
            {
                string customMessage = "Error to get indicator from DataAPI.";
                // LogInfo logInfo = new LogInfo("AdminIndicatorFactoryBusinessApi", "IndicatorController", "GetIndicator", "error", "", null, customMessage, ex.Message);
                // _logger.WriteLogMessage(logInfo);
                return StatusCode(StatusCodes.Status500InternalServerError, customMessage);
            }
        }
    }
}