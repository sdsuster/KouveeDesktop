using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Kouvee_Pet_Shop.models;

namespace Kouvee_Pet_Shop.api
{
    class MemberService : BaseService<User, UserRequest>
    {
        public override string path { get => "/kouvee/api/user"; set { } }
        public async Task<BaseResponse<List<User>>> All()
        {
            BaseResponse<List<User>> res = null;

            HttpResponseMessage response = await httpClient.GetAsync(path + "/page/member?limit=99999");

            if (response.IsSuccessStatusCode)
            {
                res = await response.Content.ReadAsAsync<BaseResponse<List<User>>>();
            }
            else
            {
                Console.WriteLine(response.ToString());
            }
            return res;
        }
        public async Task<BaseResponse<List<User>>> All(string keyword)
        {
            BaseResponse<List<User>> res = null;

            HttpResponseMessage response = await httpClient.GetAsync(path + "/page/member?limit=99999&keyword="+keyword);

            if (response.IsSuccessStatusCode)
            {
                res = await response.Content.ReadAsAsync<BaseResponse<List<User>>>();
            }
            else
            {
                Console.WriteLine(response.ToString());
            }
            return res;
        }

        public async Task<BaseResponse<User>> SetRole(long id, String role)
        {
            BaseResponse<User> res = null;

            HttpResponseMessage response = await httpClient.PutAsJsonAsync<User>("/kouvee/api/admin/role/"+ id + "/"+ role, null);

            if (response.IsSuccessStatusCode)
            {
                res = await response.Content.ReadAsAsync<BaseResponse<User>>();
            }
            else
            {
                Console.WriteLine(response.ToString());
            }
            return res;
        }
    }
}
