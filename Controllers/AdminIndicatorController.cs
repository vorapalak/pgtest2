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
using Microsoft.AspNetCore.Authorization;
using AdminIndicatorFactoryBusinessApi.Models;
using System.Security.Claims;
using Microsoft.AspNetCore.Cors;

namespace AdminIndicatorFactoryBusinessApi.Controllers
{

    [Authorize]
    [ApiVersion("1.0")]
    [Route("api/v{v:apiVersion}/business/[controller]/[action]")]
    [ApiController]
    [EnableCors]
    public class AdminIndicatorController : ControllerBase
    {
        private readonly IIndicatorinfoGetService _indicatorinfoGetService;
        private readonly IIndicatorSaveService _indicatorSaveService;
        private readonly IIndicatorsListService _indicatorsListService;
        private readonly IUserService _userService;
        private AppUser oUser;
        public AdminIndicatorController(IIndicatorinfoGetService indicatorinfoGetService, IIndicatorSaveService indicatorSaveService, IIndicatorsListService indicatorsListService,IUserService userService)
        {
            _indicatorinfoGetService = indicatorinfoGetService;
            _indicatorSaveService = indicatorSaveService;
            _indicatorsListService = indicatorsListService;
            _userService = userService;
        }

        //get indicator data by ID
        [HttpGet(Name = "GetIndicatorInfo")]
        [EnableCors("CorsPolicy")]
        [RequestHeaderMatchesMediaType("Accept", new[] { "application/pg.adminindicatorfactorybusinessapi.getindicatorinfo+json" })]
        public async Task<ActionResult> GetIndicatorInfo(int indID)
        {
            if (indID > 0)
            {
                AdminIndicator getindicatorinfo = await _indicatorinfoGetService.GetIndicatorInfo(indID);
                return StatusCode(StatusCodes.Status200OK, getindicatorinfo);
            }
            else
            {
                return StatusCode(StatusCodes.Status400BadRequest, "Invalid IndicatorID");
            }
        }

        //save indicator info
        [HttpPost]
        [ActionName("SaveIndicatorInfo")]
        [EnableCors("CorsPolicy")]
        [RequestHeaderMatchesMediaType("Accept", new[] { "application/pg.adminindicatorfactorybusinessapi.adminindicatorsave+json" })]
        public async Task<IActionResult> SaveIndicatorInfo(AdminIndicator saveAdminIndicator)
        {
            oUser = _userService.GetUserFromToken(HttpContext.User.Identity as ClaimsIdentity);
            int userID = oUser.authUserID;
            if (userID <= 0)
            {
                string customUserMessage = "Failed to authenticate the user";
                return await Task.FromResult(StatusCode(StatusCodes.Status400BadRequest, customUserMessage));
            }
            var result = await _indicatorSaveService.SaveIndicatorInfo(saveAdminIndicator, userID);
            string customMessage = $"Indicator data was saved successfully";
            LogInfo logInfo = new LogInfo("AdminIndicatorFactoryBusinessApi", "IndicatorInfoSaveController", "AdminIndicatorSave", "info", "", null, customMessage, "saved successfully");
            return await Task.FromResult(StatusCode(StatusCodes.Status200OK, result));
        }
      
        //update indicator info
        [HttpPut]
        [ActionName("UpdateIndicatorInfo")]
        [EnableCors("CorsPolicy")]
        [RequestHeaderMatchesMediaType("Accept", new[] { "application/pg.adminindicatorfactorybusinessapi.adminindicatorUpdate+json" })]
        public async Task<IActionResult> UpdateIndicatorInfo(AdminIndicator saveAdminIndicator)
        {

            oUser = _userService.GetUserFromToken(HttpContext.User.Identity as ClaimsIdentity);
            int userID = oUser.authUserID;
            if (userID <= 0)
            {
                string customUserMessage = "Failed to authenticate the user";
                return await Task.FromResult(StatusCode(StatusCodes.Status400BadRequest, customUserMessage));
            }
            var result = await _indicatorSaveService.SaveIndicatorInfo(saveAdminIndicator, userID);
            string customMessage = $"Indicator data was Updated successfully";
            LogInfo logInfo = new LogInfo("AdminIndicatorFactoryBusinessApi", "IndicatorInfoSaveController", "AdminIndicatorSave", "info", "", null, customMessage, "saved successfully");
            return await Task.FromResult(StatusCode(StatusCodes.Status200OK, result));

        }

        //gets all new indicators list
        [HttpGet(Name = "GetIndicatorList")]
        [EnableCors("CorsPolicy")]
        [RequestHeaderMatchesMediaType("Accept", new[] { "application/pg.adminindicatorfactorybusinessapi.getindicatorList+json" })]
        public async Task<ActionResult> GetIndicatorList()
        {
            Indicators indicatorsList = await _indicatorsListService.GetIndicatorList();
            return StatusCode(StatusCodes.Status200OK, indicatorsList);
        }

    }
}