using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Kouvee_Pet_Shop.models;

namespace Kouvee_Pet_Shop.api
{
    class ServiceCartService : BaseService<ServiceCart, ServiceCart>
    {
        public override string path { get => "/kouvee/api/cart/service"; set { } }
        public async Task<BaseResponse<ServiceCart>> GetCart()
        {
            BaseResponse<ServiceCart> res = null;


            try
            {
                HttpResponseMessage response = await httpClient.GetAsync(path);
                if (response.IsSuccessStatusCode)
                {
                    res = await response.Content.ReadAsAsync<BaseResponse<ServiceCart>>();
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
        public async Task<BaseResponse<ServiceCart>> SaveAnimal(long id)
        {
            BaseResponse<ServiceCart> res = null;


            try
            {
                HttpResponseMessage response = await httpClient.PostAsJsonAsync<Animal>(path+"/animal?id="+id, null );
                if (response.IsSuccessStatusCode)
                {
                    res = await response.Content.ReadAsAsync<BaseResponse<ServiceCart>>();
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
        public async Task<BaseResponse<ServiceCart>> AddService(long id, long total)
        {
            BaseResponse<ServiceCart> res = null;


            try
            {
                HttpResponseMessage response = await httpClient.PostAsJsonAsync<Animal>(path + "?id=" + id+"&total="+total, null);
                if (response.IsSuccessStatusCode)
                {
                    res = await response.Content.ReadAsAsync<BaseResponse<ServiceCart>>();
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
        public async Task<BaseResponse<ServiceCart>> EditService(long id, long total)
        {
            BaseResponse<ServiceCart> res = null;


            try
            {
                HttpResponseMessage response = await httpClient.PutAsJsonAsync<Animal>(path + "?id=" + id + "&total=" + total, null);
                if (response.IsSuccessStatusCode)
                {
                    res = await response.Content.ReadAsAsync<BaseResponse<ServiceCart>>();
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
        public async Task<BaseResponse<ServiceCart>> DeleteService(long id)
        {
            BaseResponse<ServiceCart> res = null;


            try
            {
                HttpResponseMessage response = await httpClient.DeleteAsync(path + "?id=" + id);
                if (response.IsSuccessStatusCode)
                {
                    res = await response.Content.ReadAsAsync<BaseResponse<ServiceCart>>();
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
        public async Task<BaseResponse<ServiceCart>> SaveNonCustomer(User user)
        {
            BaseResponse<ServiceCart> res = null;


            try
            {
                HttpResponseMessage response = await httpClient.PostAsJsonAsync(path + "/non-member", user);
                if (response.IsSuccessStatusCode)
                {
                    res = await response.Content.ReadAsAsync<BaseResponse<ServiceCart>>();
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
        public async Task<BaseResponse<ServiceTransaction>> ToTransaction()
        {
            BaseResponse<ServiceTransaction> res = null;


            try
            {
                HttpResponseMessage response = await httpClient.PostAsJsonAsync<ServiceCart>(path + "/to-transaction", null);
                if (response.IsSuccessStatusCode)
                {
                    res = await response.Content.ReadAsAsync<BaseResponse<ServiceTransaction>>();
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
        
    }
}
