using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Kouvee_Pet_Shop.models;

namespace Kouvee_Pet_Shop.api
{
    class ProductService : BaseService<Product, ProductRequest>
    {
        public override string path { get => "/kouvee/api/product"; set { } }
        public async Task<BaseResponse<List<Product>>> GetBySupplier(Supplier supplier)
        {
            BaseResponse<List<Product>> res = null;

            HttpResponseMessage response = await httpClient.GetAsync($"{path}/supplier/page?supplier={supplier.id}");

            try
            {
                if (response.IsSuccessStatusCode)
                {
                    res = await response.Content.ReadAsAsync<BaseResponse<List<Product>>>();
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
        public async Task<BaseResponse<List<Product>>> AllMinimum()
        {
            BaseResponse<List<Product>> res = null;

            HttpResponseMessage response = await httpClient.GetAsync($"{path}/minimum");

              if (response.IsSuccessStatusCode)
                {
                    res = await response.Content.ReadAsAsync<BaseResponse<List<Product>>>();
                }
                else
                {
                    Console.WriteLine(response.ToString());
                }
            
            return res;
        }

        public async Task<BaseResponse<List<Product>>> SearchMinimum(String Keyword)
        {
            BaseResponse<List<Product>> res = null;


            try
            {
                HttpResponseMessage response = await httpClient.GetAsync(path + "/search/" + Keyword);
                if (response.IsSuccessStatusCode)
                {
                    res = await response.Content.ReadAsAsync<BaseResponse<List<Product>>>();
                }
                else
                {
                    Console.WriteLine(response.ToString());
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.StackTrace);
            }
            return res;
        }


    }
}
