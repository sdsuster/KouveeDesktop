using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;


namespace Kouvee_Pet_Shop.api{
    
    class BaseAPI
    {
        static string baseUrl = Properties.Settings.Default.baseURL;
        static HttpClient client = null;

        public static HttpClient GetClient()
        {
            if(client == null)
            {
                client = new HttpClient();
                client.BaseAddress = new Uri(baseUrl);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
            }
            return client;
        }
        private BaseAPI()
        {

        }
    }
}
