using Kouvee_Pet_Shop.models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Kouvee_Pet_Shop.api
{
    class ReportService
    {
        public string path { get => "/kouvee/api/report"; set { } }
        HttpClient httpClient = BaseAPI.GetClient();

        public async Task<String> ProcurementDetail(long id)
        {

            try
            {
                byte[] response = await httpClient.GetByteArrayAsync($"{path}/procurement/detail/{id}");
                System.IO.Directory.CreateDirectory("Reports");
                String f = DateTime.Now.ToString("MM dd yyyy HH-mm-ss");
                if (response != null)
                {
                    File.WriteAllBytes($"Reports/Procurement {f}.pdf", response);
                    return $"{System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetEntryAssembly().Location)}\\Reports\\Procurement {f}.pdf";
                }
                else
                {
                    return null;
                }
            }catch(Exception e)
            {
                Console.WriteLine(e.Message);
                return null;
            }

        }

    }
}
