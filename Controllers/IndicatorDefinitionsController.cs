using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdminIndicatorFactoryLibrary.dto;
using AdminIndicatorFactoryLibrary.Helpers;
using AdminIndicatorFactoryBusinessApi.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using AdminIndicatorFactoryLibrary;
using AdminIndicatorFactoryLibrary.CustomExceptionMiddleware;
using Microsoft.AspNetCore.Cors;

namespace AdminIndicatorFactoryBusinessApi.Controllers
{
    [ApiVersion("1.0")]
    [Route("api/v{v:apiVersion}/business/[controller]/[action]")]
    [ApiController]
    [EnableCors]
    public class IndicatorDefinitionsController : ControllerBase
    {

        private readonly ILogService _logger;
        private readonly IIndicatorDefinitionsService _indicatorDefinitionsService;

        public IndicatorDefinitionsController(ILogService logger, IIndicatorDefinitionsService indicatorDefinitionsService)
        {
            _logger = logger;
            _indicatorDefinitionsService = indicatorDefinitionsService;
        }
        [HttpGet(Name = "GetIndicatorDefinitions")]
        [RequestHeaderMatchesMediaType("Accept", new[] { "application/pg.adminindicatorfactorybusinessapi.getindicatorDefinitions+json" })]
        public async Task<ActionResult> GetIndicatorDefinitions()
        {
            IndicatorDefinitionResult indicatorDefinitions = await _indicatorDefinitionsService.GetIndicatorDefinitions();

            return StatusCode(StatusCodes.Status200OK, indicatorDefinitions);
        }
    }
}

