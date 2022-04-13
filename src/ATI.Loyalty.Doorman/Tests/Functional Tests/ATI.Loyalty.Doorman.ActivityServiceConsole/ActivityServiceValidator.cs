using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IdentityModel.Selectors;
using System.IdentityModel.Tokens;

namespace ActivityServiceConsole
{
    public class ActivityServiceValidator : UserNamePasswordValidator
    {
        public override void Validate(string userName, string password)
        {
            if (string.IsNullOrEmpty(userName) || string.IsNullOrEmpty(password))
            {
                Console.WriteLine(String.Format("Received credentials; username or password not supplied:  {0} {1}", userName, password));

                throw new SecurityTokenException("Username and password required");
            }

            Console.WriteLine(String.Format("Received credentials:  {0} {1}", userName, password));
        }
    }
}
