using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Kouvee_Pet_Shop.models;

namespace Kouvee_Pet_Shop.api
{
    class StaffService : BaseService<Staff, StaffRequest>
    {
        public override string path { get => "/kouvee/api/user"; set { } }
        public async Task<BaseResponse<List<Staff>>> All()
        {
            BaseResponse<List<Staff>> res = null;

            HttpResponseMessage response = await httpClient.GetAsync(path + "/page/staff?limit=99999");

            if (response.IsSuccessStatusCode)
            {
                res = await response.Content.ReadAsAsync<BaseResponse<List<Staff>>>();
            }
            else
            {
                Console.WriteLine(response.ToString());
            }
            return res;
        }
        public async Task<BaseResponse<List<Staff>>> All(string keyword)
        {
            BaseResponse<List<Staff>> res = null;

            HttpResponseMessage response = await httpClient.GetAsync(path + "/page/staff?limit=99999&keyword=" + keyword);

            if (response.IsSuccessStatusCode)
            {
                res = await response.Content.ReadAsAsync<BaseResponse<List<Staff>>>();
            }
            else
            {
                Console.WriteLine(response.ToString());
            }
            return res;
        }
    }
}
