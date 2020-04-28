using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Kouvee_Pet_Shop.models;

namespace Kouvee_Pet_Shop.api
{
    class ProcurementService : BaseService<Procurement, ProcurementRequest>
    {
        public override string path { get => "/kouvee/api/procurement"; set { } }
        public async Task<BaseResponse<Procurement>> Confirm(long id)
        {
            BaseResponse<Procurement> res = null;

            HttpResponseMessage response = await httpClient.PutAsJsonAsync<Procurement>($"{path}/confirm/{id}", null);

            if (response.IsSuccessStatusCode)
            {
                res = await response.Content.ReadAsAsync<BaseResponse<Procurement>>();
            }
            else
            {
                Console.WriteLine(response.ToString());
            }
            return res;
        }
        public async Task<BaseResponse<Procurement>> SetDone(long id)
        {
            BaseResponse<Procurement> res = null;

            HttpResponseMessage response = await httpClient.PutAsJsonAsync<Procurement>($"{path}/done/{id}", null);

            if (response.IsSuccessStatusCode)
            {
                res = await response.Content.ReadAsAsync<BaseResponse<Procurement>>();
            }
            else
            {
                Console.WriteLine(response.ToString());
            }
            return res;
        }

    }
}
