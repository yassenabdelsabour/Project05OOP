using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project05OOP.Question_02
{
    internal class BasicAuthenticationService : IAuthenticationService
    {
        // The AuthenticateUser method compares the provided username and password
        public bool AuthenticateUser(string username, string password)
        {
            // For demonstration purposes, we use hardcoded credentials
            return username == "admin" && password == "1234";
        }
        // The AuthorizeUser method checks if the user with the given username has the specified role
        public bool AuthorizeUser(string username, string role)
        {
            // For demonstration purposes, we assume that only "admin" has the "admin" role
            return username == "admin" && role == "admin";
        }
       

    }


}
