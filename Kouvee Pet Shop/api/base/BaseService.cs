using Kouvee_Pet_Shop.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Newtonsoft.Json;
using System.Net.Http.Formatting;

namespace Kouvee_Pet_Shop.api
{
    abstract class BaseService<T, R>
        where T: BaseEntity
    {
        protected static HttpClient httpClient = BaseAPI.GetClient();

        abstract public string path { get; set; }


        public async Task<BaseResponse<List<T>>> All()
        {
            BaseResponse<List<T>> res = null;


            try
            {
                HttpResponseMessage response = await httpClient.GetAsync(path);
                if (response.IsSuccessStatusCode)
                {
                    res = await response.Content.ReadAsAsync<BaseResponse<List<T>>>();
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
        public async Task<BaseResponse<T>> Get(long id)
        {
            BaseResponse<T> res = null;

            HttpResponseMessage response = await httpClient.GetAsync($"{path}/{id}");

            try
            {
                if (response.IsSuccessStatusCode)
                {
                    res = await response.Content.ReadAsAsync<BaseResponse<T>>();
                }
                else
                {
                    Console.WriteLine(response.ToString());
                }
            }catch(Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return res;
        }
        public async Task<BaseResponse<T>> Post( R obj)
        {
           
            BaseResponse<T> res = null;

            HttpResponseMessage response = await httpClient.PostAsJsonAsync(path, obj);

            if (response.IsSuccessStatusCode)
            {
                res = await response.Content.ReadAsAsync<BaseResponse<T>>();
            }
            else
            {
                Console.WriteLine(response.ToString());
            }
            return res;
        }
        public async Task<BaseResponse<T>> Update(long id, R obj)
        {
            BaseResponse<T> res = null;

            HttpResponseMessage response = await httpClient.PutAsJsonAsync($"{path}/{id}", obj);

            if (response.IsSuccessStatusCode)
            {
                res = await response.Content.ReadAsAsync<BaseResponse<T>>();
            }
            else
            {
                Console.WriteLine(response.ToString());
            }
            return res;
        }
        public async Task<BaseResponse<T>> Delete(long id)
        {
            BaseResponse<T> res = null;

            HttpResponseMessage response = await httpClient.DeleteAsync($"{path}/{id}");

            if (response.IsSuccessStatusCode)
            {
                res = await response.Content.ReadAsAsync<BaseResponse<T>>();
            }
            else
            {
                Console.WriteLine(response.ToString());
            }
            return res;
        }

        public async Task<BaseResponse<List<T>>> Search(String Keyword)
        {
            BaseResponse<List<T>> res = null;


            try
            {
                HttpResponseMessage response = await httpClient.GetAsync(path + "/search/" + Keyword);
                if (response.IsSuccessStatusCode)
                {
                    res = await response.Content.ReadAsAsync<BaseResponse<List<T>>>();
                }
                else
                {
                    Console.WriteLine(response.ToString());
                }
            }catch(Exception e)
            {
                Console.WriteLine(e.StackTrace);
            }
            return res;
        }
    }
}
