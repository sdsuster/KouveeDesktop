using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Kouvee_Pet_Shop.utils
{
    class LocalStorage
    {
        static string tokenFile = "token.bin";
        public static String loadToken()
        {
            if (File.Exists(tokenFile))
            {
                // Read entire text file content in one string    
                byte[] text = File.ReadAllBytes(tokenFile);

                return Encoding.ASCII.GetString(text);
            }
            return "";
        }
        public static void setToken(String s)
        {
            File.WriteAllBytes(tokenFile, Encoding.ASCII.GetBytes(s));
        }
    }
}
