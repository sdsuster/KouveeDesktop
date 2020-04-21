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
        public async Task<BaseResponse<List<User>>> LoadData()
        {
            BaseResponse<List<User>> res = null;

            HttpResponseMessage response = await httpClient.GetAsync(path + "/page/member");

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
    }
}
