using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net.Http;
using System.Threading.Tasks;

using Kouvee_Pet_Shop.models;
using Kouvee_Pet_Shop.utils;

namespace Kouvee_Pet_Shop.api
{
    class AuthService : BaseService<User, UserRequest>
    {
        public override string path { get { return "kouvee/auth"; } set { } }

        public new async Task<BaseResponse<User>> Post(UserRequest obj)
        {
            BaseResponse<User> res = null;

            HttpResponseMessage response = await httpClient.PostAsJsonAsync(path, obj);

            if (response.IsSuccessStatusCode)
            {
                String token = response.Headers.GetValues("Token").FirstOrDefault();
                httpClient.DefaultRequestHeaders.Remove("Authorization");
                httpClient.DefaultRequestHeaders.Add("Authorization", token);
                LocalStorage.setToken(token);

                res = await response.Content.ReadAsAsync<BaseResponse<User>>();

                SharedUser.User = res.data;
            }
            else
            {
                Console.WriteLine(response.ToString());
            }
            return res;
        }
        public static void Logout()
        {
            httpClient.DefaultRequestHeaders.Remove("Authorization");
            LocalStorage.setToken("");

        }
        public async Task<BaseResponse<User>> Register(UserRequest obj)
        {
            BaseResponse<User> res = null;

            HttpResponseMessage response = await httpClient.PostAsJsonAsync(path, obj);

            if (response.IsSuccessStatusCode)
            {
                res = await response.Content.ReadAsAsync<BaseResponse<User>>();
            }
            return res;
        }
        public async Task<BaseResponse<User>> Refresh()
        {

            BaseResponse<User> res = null;

            HttpResponseMessage response = await httpClient.GetAsync(path);

            if (response.IsSuccessStatusCode)
            {
                String token = response.Headers.GetValues("Token").FirstOrDefault();
                httpClient.DefaultRequestHeaders.Remove("Authorization");
                httpClient.DefaultRequestHeaders.Add("Authorization", token);
                LocalStorage.setToken(token);

                try
                {

                    res = await response.Content.ReadAsAsync<BaseResponse<User>>();
                }
                catch(Exception e)
                {
                    Console.WriteLine(e.StackTrace);
                }

                SharedUser.User = res.data;
            }
            else
            {
                if(response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    LocalStorage.setToken("");
                }
                Console.WriteLine(response.ToString());
            }
            return res;
        }

    }
}
