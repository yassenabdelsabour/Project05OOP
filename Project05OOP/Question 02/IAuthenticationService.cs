using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project05OOP.Question_02
{
    internal interface IAuthenticationService
    {
        //the AuthenticateUser method compares the provided username and password
        public bool AuthenticateUser(string username, string password);
        //The AuthorizeUser method checks if the user with the given username has the specified role
        public bool AuthorizeUser(string username, string role);
    }
}
