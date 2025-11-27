using AdminIndicatorFactoryBusinessApi.Models;
using AdminIndicatorFactoryLibrary;
using AdminIndicatorFactoryLibrary.dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;

namespace AdminIndicatorFactoryBusinessApi.Services
{
    public interface IUserService
    {
        AppUser GetUserFromToken(ClaimsIdentity claimsIdentity);
    }

    public class UserService : IUserService
    {
        private readonly ILogService _logger;
        private readonly string _appName;
        private readonly string _fileName;

        public UserService(ILogService logger)
        {
            _logger = logger;
            _appName = System.Reflection.Assembly.GetExecutingAssembly().GetName().Name;
            _fileName = System.Reflection.MethodBase.GetCurrentMethod().DeclaringType.Name;
        }

        public AppUser GetUserFromToken(ClaimsIdentity claimsIdentity)
        {
            int intHospUserID = -1;
            int intAuthUserID = -1;
            AppUser oUser = new AppUser(intHospUserID, intAuthUserID, -1, string.Empty);
            try
            {
                if (claimsIdentity != null)
                {
                    IEnumerable<Claim> claims = claimsIdentity.Claims;
                    var roleClaim = claims.FirstOrDefault(claim => claim.Type.Contains("role"));
                    oUser.authUserID = int.Parse(claims.FirstOrDefault(claim => claim.Type.Contains("authuserid")).Value);
                    oUser.hospUserID = int.Parse(claims.FirstOrDefault(claim => claim.Type.Contains("userhospid")).Value);
                    oUser.userRole = roleClaim != null ? int.Parse(roleClaim.Value) : -1;
                    oUser.userEmail = (claims.FirstOrDefault(claim => claim.Type == "emailaddress").Value);
                }
            }
            catch (Exception ex)
            {
                string customMessage = $"Error to get user info from token. HopUserID={oUser.hospUserID}, AuthUserID={oUser.authUserID}.";
                _logger.WriteLogInfo(_appName, "GetUserFromToken", customMessage, ex.Message, "Error", _fileName, "", -1, -1, -1, -1, -1);
            }
            return oUser;
        }
    }
}