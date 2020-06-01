using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Kouvee_Pet_Shop.models;

namespace Kouvee_Pet_Shop.api
{
    class ServicePriceService : BaseService<ServicePrice, ServicePriceRequest>
    {
        public override string path { get => "/kouvee/api/service-price"; set { } }
        public async Task<BaseResponse<List<AnimalType>>> AvailableAnimalType(long id)
        {
            BaseResponse<List<AnimalType>> res = null;

            HttpResponseMessage response = await httpClient.GetAsync(path + "/available/animal-type/" + id);

            if (response.IsSuccessStatusCode)
            {
                res = await response.Content.ReadAsAsync<BaseResponse<List<AnimalType>>>();
            }
            else
            {
                Console.WriteLine(response.ToString());
            }
            return res;
        }
        public async Task<BaseResponse<List<AnimalSize>>> AvailableAnimalSize(long id, long id_type)
        {
            BaseResponse<List<AnimalSize>> res = null;

            HttpResponseMessage response = await httpClient.GetAsync(path + "/available/animal-size/" + id + "/" + id_type);

            if (response.IsSuccessStatusCode)
            {
                res = await response.Content.ReadAsAsync<BaseResponse<List<AnimalSize>>>();
            }
            else
            {
                Console.WriteLine(response.ToString());
            }
            return res;
        }
        public async Task<BaseResponse<List<ServicePrice>>> LoadByAnimalId(long id, string search)
        {
            BaseResponse<List<ServicePrice>> res = null;

            HttpResponseMessage response = await httpClient.GetAsync(path + "/animal/" + id + "?keyword="+search);

            if (response.IsSuccessStatusCode)
            {
                res = await response.Content.ReadAsAsync<BaseResponse<List<ServicePrice>>>();
            }
            else
            {
                Console.WriteLine(response.ToString());
            }
            return res;
        }
    }
}
