using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Assignment_4.Interface
{
    internal class BasicAuthenticationService : IAuthenticationService
    {
        private string storedUsername = "Ahmed";
        private string storedPassword = "P@ssw0rd";
        private string storedRole = "Admin";

        public bool AuthenticateUser(string username, string password)
        {
            if (username == storedUsername && password == storedPassword)
            {
                return true; 
            }
            return false;
        }

        public bool AuthorizeUser(string username, string role)
        {
            if (username == storedUsername && role == storedRole)
            {
                return true; 
            }
            return false;
        }
    }
}
