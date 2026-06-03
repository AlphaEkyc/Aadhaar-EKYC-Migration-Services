using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aadhaar.EKYC.Application.Common
{
    public static class Gaurd
    {
        public static void AgainstNull(object value, string name)
        {
            if (value == null)
            {
                throw new ArgumentNullException(name);
            }


        }


        public static void AgainstNUllorEmpty(string value, string name)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                 throw new ArgumentException($"{name} cannot be Empty");
            }

        }

        public static void AgainstInvalid(bool condition, string Message)
        {
            if (condition)
            {
                throw new InvalidProgramException(Message);
            }
        }




    }
}


