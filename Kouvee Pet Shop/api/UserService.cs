using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Kouvee_Pet_Shop.models;

namespace Kouvee_Pet_Shop.api
{
    class UserService : BaseService<User, UserRequest>
    {
        public override string path { get => "/kouvee/api/user"; set { } }

        public async Task<BaseResponse<Boolean>> ChangePassword(Password obj)
        {
            BaseResponse<Boolean> res = null;

            HttpResponseMessage response = await httpClient.PutAsJsonAsync($"{path}/password", obj);

            if (response.IsSuccessStatusCode)
            {
                res = await response.Content.ReadAsAsync<BaseResponse<Boolean>>();
            }
            else
            {
                Console.WriteLine(response.ToString());
            }
            return res;
        }
    }
}
