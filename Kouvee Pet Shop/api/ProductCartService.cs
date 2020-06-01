using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Kouvee_Pet_Shop.models;

namespace Kouvee_Pet_Shop.api
{
    class ProductCartService : BaseService<ProductCart, ProductCart>
    {
        public override string path { get => "/kouvee/api/cart/product"; set { } }
        public string path2 { get => "/kouvee/api/transaction/product"; set { } }
        public async Task<BaseResponse<ProductCart>> GetCart()
        {
            BaseResponse<ProductCart> res = null;


            try
            {
                HttpResponseMessage response = await httpClient.GetAsync(path);
                if (response.IsSuccessStatusCode)
                {
                    res = await response.Content.ReadAsAsync<BaseResponse<ProductCart>>();
                }
                else
                {
                    Console.WriteLine(response.ToString());
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return res;
        }
        public async Task<BaseResponse<ProductCart>> SaveAnimal(long id)
        {
            BaseResponse<ProductCart> res = null;


            try
            {
                HttpResponseMessage response = await httpClient.PostAsJsonAsync<Animal>(path+"/animal?id="+id, null );
                if (response.IsSuccessStatusCode)
                {
                    res = await response.Content.ReadAsAsync<BaseResponse<ProductCart>>();
                }
                else
                {
                    Console.WriteLine(response.ToString());
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return res;
        }
        public async Task<BaseResponse<ProductCart>> AddProduct(long id, long total)
        {
            BaseResponse<ProductCart> res = null;


            try
            {
                HttpResponseMessage response = await httpClient.PostAsJsonAsync<Animal>(path + "?id=" + id+"&total="+total, null);
                if (response.IsSuccessStatusCode)
                {
                    res = await response.Content.ReadAsAsync<BaseResponse<ProductCart>>();
                }
                else
                {
                    Console.WriteLine(response.ToString());
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return res;
        }
        public async Task<BaseResponse<ProductCart>> EditProduct(long id, long total)
        {
            BaseResponse<ProductCart> res = null;


            try
            {
                HttpResponseMessage response = await httpClient.PutAsJsonAsync<Animal>(path + "?id=" + id + "&total=" + total, null);
                if (response.IsSuccessStatusCode)
                {
                    res = await response.Content.ReadAsAsync<BaseResponse<ProductCart>>();
                }
                else
                {
                    Console.WriteLine(response.ToString());
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return res;
        }
        public async Task<BaseResponse<ProductCart>> DeleteProduct(long id)
        {
            BaseResponse<ProductCart> res = null;


            try
            {
                HttpResponseMessage response = await httpClient.DeleteAsync(path + "?id=" + id);
                if (response.IsSuccessStatusCode)
                {
                    res = await response.Content.ReadAsAsync<BaseResponse<ProductCart>>();
                }
                else
                {
                    Console.WriteLine(response.ToString());
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return res;
        }
        public async Task<BaseResponse<ProductTransaction>> EditPostProduct(long id, long total)
        {
            BaseResponse<ProductTransaction> res = null;


            try
            {
                HttpResponseMessage response = await httpClient.PutAsJsonAsync<ProductTransaction>(path2 + "/detail/" + id + "?to=" + total, null);
                if (response.IsSuccessStatusCode)
                {
                    res = await response.Content.ReadAsAsync<BaseResponse<ProductTransaction>>();
                }
                else
                {
                    Console.WriteLine(response.ToString());
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return res;
        }
        public async Task<BaseResponse<ProductTransaction>> DeletePostProduct(long id)
        {
            BaseResponse<ProductTransaction> res = null;


            try
            {
                HttpResponseMessage response = await httpClient.DeleteAsync(path2 + "/detail/" + id);
                if (response.IsSuccessStatusCode)
                {
                    res = await response.Content.ReadAsAsync<BaseResponse<ProductTransaction>>();
                }
                else
                {
                    Console.WriteLine(response.ToString());
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return res;
        }
        public async Task<BaseResponse<ProductCart>> SaveNonCustomer(User user)
        {
            BaseResponse<ProductCart> res = null;


            try
            {
                HttpResponseMessage response = await httpClient.PostAsJsonAsync(path + "/non-member", user);
                if (response.IsSuccessStatusCode)
                {
                    res = await response.Content.ReadAsAsync<BaseResponse<ProductCart>>();
                }
                else
                {
                    Console.WriteLine(response.ToString());
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return res;
        }
        public async Task<BaseResponse<ProductTransaction>> ToTransaction()
        {
            BaseResponse<ProductTransaction> res = null;


            try
            {
                HttpResponseMessage response = await httpClient.PostAsJsonAsync<ProductCart>(path + "/to-transaction", null);
                if (response.IsSuccessStatusCode)
                {
                    res = await response.Content.ReadAsAsync<BaseResponse<ProductTransaction>>();
                }
                else
                {
                    Console.WriteLine(response.ToString());
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return res;
        }


        public async Task<BaseResponse<ProductTransaction>> Pay(long id, double totalPayment, double discount)
        {
            BaseResponse<ProductTransaction> res = null;


            try
            {
                HttpResponseMessage response = await httpClient.PostAsJsonAsync<ServiceCart>(path2 + "/payment/" + id + "?totalPayment=" + totalPayment + "&discount=" + discount, null);
                if (response.IsSuccessStatusCode)
                {
                    res = await response.Content.ReadAsAsync<BaseResponse<ProductTransaction>>();
                }
                else
                {
                    Console.WriteLine(response.ToString());
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return res;
        }

        public async Task<String> Nota(long id)
        {

            try
            {
                byte[] response = await httpClient.GetByteArrayAsync($"{path2}/nota/{id}");
                System.IO.Directory.CreateDirectory("Reports");
                String f = DateTime.Now.ToString("MM dd yyyy HH-mm-ss");
                if (response != null)
                {
                    File.WriteAllBytes($"Reports/Nota-Layanan {f}.pdf", response);
                    return $"{System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetEntryAssembly().Location)}\\Reports\\Nota-Layanan {f}.pdf";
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
