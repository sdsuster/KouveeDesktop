using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kouvee_Pet_Shop.utils
{
    class Formatting
    {
        static string baseUrl = Properties.Settings.Default.baseURL;
        public static string getServerImage(String path)
        {
            return baseUrl + "/kouvee" + path;
        }
        public static string toDate(DateTime dateTime)
        {
            return dateTime.ToString("dd MMM yyyy");
        }
        public static string toTime(DateTime dateTime)
        {
            return dateTime.ToString("hh.mm");
        }
    }
}
