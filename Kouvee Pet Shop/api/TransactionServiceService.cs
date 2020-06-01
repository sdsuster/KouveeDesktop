using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Kouvee_Pet_Shop.models;

namespace Kouvee_Pet_Shop.api
{
    class TransactionServiceService : BaseService<ServiceTransaction, TransactionServiceRequest>
    {
        public override string path { get => "/kouvee/api/transaction/service"; set { } }
        public async Task<BaseResponse<ServiceTransaction>> Confirm(long id)
        {
            BaseResponse<ServiceTransaction> res = null;

            HttpResponseMessage response = await httpClient.PutAsJsonAsync<ServiceTransaction>($"{path}/confirm/{id}", null);

            if (response.IsSuccessStatusCode)
            {
                res = await response.Content.ReadAsAsync<BaseResponse<ServiceTransaction>>();
            }
            else
            {
                Console.WriteLine(response.ToString());
            }
            return res;
        }
        public async Task<BaseResponse<ServiceTransaction>> SetDone(long id)
        {
            BaseResponse<ServiceTransaction> res = null;

            HttpResponseMessage response = await httpClient.PutAsJsonAsync<ServiceTransaction>($"{path}/done/{id}", null);

            if (response.IsSuccessStatusCode)
            {
                res = await response.Content.ReadAsAsync<BaseResponse<ServiceTransaction>>();
            }
            else
            {
                Console.WriteLine(response.ToString());
            }
            return res;
        }
    }
}
