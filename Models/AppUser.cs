using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AdminIndicatorFactoryBusinessApi.Models
{
    public class AppUser
    {
        public int hospUserID { get; set; }
        public int authUserID { get; set; }
        public int userRole { get; set; }
        public string userEmail { get; set; }

        public AppUser()
        {
        }

        public AppUser(int _hospUserID, int _authUserID, int _userRole, string _userEmail)
        {
            hospUserID = _hospUserID;
            authUserID = _authUserID;
            userRole = _userRole;
            userEmail = _userEmail;
        }
    }
}
