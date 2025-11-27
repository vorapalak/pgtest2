using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
//using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading.Tasks;

namespace AdminIndicatorFactoryBusinessApi.Helpers
{
    public class BasicAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        private readonly IConfiguration _configuration;
        private readonly IHostingEnvironment _env;

        public BasicAuthenticationHandler(
            IOptionsMonitor<AuthenticationSchemeOptions> options,
            ILoggerFactory logger,
            UrlEncoder encoder,
            ISystemClock clock,
            IConfiguration configuration,
             IHostingEnvironment env)
            : base(options, logger, encoder, clock)
        {
            _configuration = configuration;
            _env = env;
        }

        protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            try
            {
                string passAuth = _configuration["Auth:IgnoreValidation"];
                if (_env.EnvironmentName.ToLower() == "local" && passAuth.ToLower().Equals("true"))
                {
                    // Test Ticket
                    AuthenticationTicket fTicket = getTestAuthenticationTicket(); if (fTicket == null)
                    {
                        return AuthenticateResult.Fail("Invalid token.");
                    }
                    return AuthenticateResult.Success(fTicket);
                }
                else
                {
                    // Prod Ticket
                    AuthenticationTicket fTicket = getProdAuthenticationTicket();
                    if (fTicket == null)
                    {
                        return AuthenticateResult.Fail("Invalid token.");
                    }
                    return AuthenticateResult.Success(fTicket);
                }
            }
            catch (Exception)
            {
                return AuthenticateResult.Fail("Invalid Authorization Header");
            }
        }

        private AuthenticationTicket getTestAuthenticationTicket()
        {
            string userAuthID = _configuration["Auth:AuthUserID"];
            DateTime centuryBegin = new DateTime(1970, 1, 1);
            var exp = new TimeSpan(DateTime.UtcNow.AddMinutes(20.0d).Ticks - centuryBegin.Ticks).TotalSeconds;
            ClaimsIdentity fIdentity = new ClaimsIdentity(new Claim[]
              {
                                new Claim("name", "zNDNQI"),
                                new Claim("role", "7"),
                                new Claim("userhospid", "2250"),
                                new Claim("authuserid", userAuthID),
                                new Claim("emailaddress", "ndnqisupport@pressganey.com"),
                                new Claim("nameidentifier", "ndnqisupport@pressganey.com"),
                                new Claim("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/exp", "exp"),
              }, "test");
            ClaimsPrincipal fPrincipal = new ClaimsPrincipal(fIdentity);
            AuthenticationTicket fTicket = new AuthenticationTicket(fPrincipal, Scheme.Name);
            return fTicket;
        }

        private AuthenticationTicket getProdAuthenticationTicket()
        {
            string tokenString = String.Empty;
            string appSettingsSection = _configuration["AppSettings:Secret"];

            string useCookies = _configuration["Auth:UseCookies"];
            Boolean cookiesEnabled = ((!string.IsNullOrEmpty(useCookies)) && (useCookies.ToLower().Equals("true")));
            if (cookiesEnabled)
            {
                tokenString = getTokenFromCookie();
            }
            else
            {
                tokenString = getTokenFromHeader();
            }

            JwtSecurityTokenHandler handler = new JwtSecurityTokenHandler();

            var key = Encoding.Default.GetBytes(appSettingsSection);

            var validations = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = false,
                ValidateAudience = false,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.FromMinutes(20)
            };

            AuthenticationTicket ticket = null;
            var vToken = handler.ValidateToken(tokenString, validations, out var tokenSecure);
            if (vToken != null)
            {
                var x = vToken.Identity.Name;
                var identity = new ClaimsIdentity(vToken.Claims, Scheme.Name);
                var principal = new ClaimsPrincipal(identity);
                ticket = new AuthenticationTicket(principal, Scheme.Name);
            }
            return ticket;
        }

        private string getTokenFromCookie()
        {
            string cookieName = _configuration["Auth:CookieName"];
            var cookie = Request.Cookies[cookieName];
            string tokenString = string.IsNullOrEmpty(cookie) ? "" : cookie;
            return tokenString;
        }

        private string getTokenFromHeader()
        {
            string tokenString = String.Empty;
            string auth = Request.Headers["Authorization"].ToString().Trim().Length.Equals(0) ? Request.Headers["HeaderAuthorization"].ToString() : Request.Headers["Authorization"].ToString();
            if (!string.IsNullOrEmpty(auth))
            {
                tokenString = auth.Replace("Bearer ", "");
            }
            return tokenString;
        }
    }
}