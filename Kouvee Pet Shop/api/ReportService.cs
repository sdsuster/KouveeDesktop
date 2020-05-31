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

        public async Task<String> PopularService(DateTime? date)
        {

            String d = DateTime.Now.ToString("yyyy");
            try
            {
                byte[] response = await httpClient.GetByteArrayAsync($"{path}/transaction/service/popular?year={d}");
                System.IO.Directory.CreateDirectory("Reports");
                String f = DateTime.Today.ToString("MM dd yyyy HH-mm-ss");
                if (response != null)
                {
                    File.WriteAllBytes($"Reports/PopularService {f}.pdf", response);
                    return $"{System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetEntryAssembly().Location)}\\Reports\\PopularService {f}.pdf";
                }
                else
                {
                    return null;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return null;
            }

        }

        public async Task<String> PopularProduct(DateTime? date)
        {

            String d = DateTime.Now.ToString("yyyy");
            try
            {
                byte[] response = await httpClient.GetByteArrayAsync($"{path}/transaction/product/popular?year={d}");
                System.IO.Directory.CreateDirectory("Reports");
                String f = DateTime.Today.ToString("MM dd yyyy HH-mm-ss");
                if (response != null)
                {
                    File.WriteAllBytes($"Reports/PopularProduct {f}.pdf", response);
                    return $"{System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetEntryAssembly().Location)}\\Reports\\PopularProduct {f}.pdf";
                }
                else
                {
                    return null;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return null;
            }

        }

        public async Task<String> YearIncome(DateTime? date)
        {

            String d = DateTime.Now.ToString("yyyy");
            try
            {
                byte[] response = await httpClient.GetByteArrayAsync($"{path}/transaction/yearly?year={d}");
                System.IO.Directory.CreateDirectory("Reports");
                String f = DateTime.Now.ToString("MM dd yyyy HH-mm-ss");
                if (response != null)
                {
                    File.WriteAllBytes($"Reports/YearIncome {f}.pdf", response);
                    return $"{System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetEntryAssembly().Location)}\\Reports\\YearIncome {f}.pdf";
                }
                else
                {
                    return null;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return null;
            }

        }

        public async Task<String> MonthlyIncome(DateTime? date)
        {

            String d = DateTime.Now.ToString("yyyy-MM-dd");
            try
            {
                byte[] response = await httpClient.GetByteArrayAsync($"{path}/transaction/monthly?date={d}");
                System.IO.Directory.CreateDirectory("Reports");
                String f = DateTime.Now.ToString("yyyy-MM-dd");
                if (response != null)
                {
                    File.WriteAllBytes($"Reports/MonthlyIncome {f}.pdf", response);
                    return $"{System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetEntryAssembly().Location)}\\Reports\\MonthlyIncome {f}.pdf";
                }
                else
                {
                    return null;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return null;
            }

        }

        public async Task<String> ProcurementYearIncome(DateTime? date)
        {

            String d = DateTime.Now.ToString("yyyy");
            try
            {
                byte[] response = await httpClient.GetByteArrayAsync($"{path}/procurement/yearly?year={d}");
                System.IO.Directory.CreateDirectory("Reports");
                String f = DateTime.Now.ToString("MM dd yyyy HH-mm-ss");
                if (response != null)
                {
                    File.WriteAllBytes($"Reports/ProcurementYearIncome {f}.pdf", response);
                    return $"{System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetEntryAssembly().Location)}\\Reports\\ProcurementYearIncome {f}.pdf";
                }
                else
                {
                    return null;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return null;
            }

        }

        public async Task<String> ProcurementMonthIncome(DateTime? date)
        {

            String d = DateTime.Now.ToString("yyyy-MM-dd");
            try
            {
                byte[] response = await httpClient.GetByteArrayAsync($"{path}/procurement/monthly?date={d}");
                System.IO.Directory.CreateDirectory("Reports");
                String f = DateTime.Now.ToString("MM dd yyyy HH-mm-ss");
                if (response != null)
                {
                    File.WriteAllBytes($"Reports/ProcurementMonthIncome {f}.pdf", response);
                    return $"{System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetEntryAssembly().Location)}\\Reports\\ProcurementMonthIncome {f}.pdf";
                }
                else
                {
                    return null;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return null;
            }

        }

    }
}
