using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Kouvee_Pet_Shop.api;
using Kouvee_Pet_Shop.contracts;
using Kouvee_Pet_Shop.models;
using System.Data.SQLite;
using Kouvee_Pet_Shop.utils;

namespace Kouvee_Pet_Shop.presenters
{
    public class AuthPresenter : AuthContract.Presenter
    {
        private AuthService AuthService = new AuthService();
        private AuthContract.View View;

        public AuthPresenter(AuthContract.View view)
        {
            this.View = view;

            View.SetPresenter(this);

            String s = LocalStorage.loadToken();
            if (!s.Equals(""))
            {
                BaseAPI.GetClient().DefaultRequestHeaders.Remove("Authorization");
                BaseAPI.GetClient().DefaultRequestHeaders.Add("Authorization", s);
                View.LoggedIn();
            }
        }

        public async Task<BaseResponse<List<User>>> LoadData()
        {
            BaseResponse<List< User >> res = await AuthService.All();
            return res;
        }

        public async Task<BaseResponse<User>> Login(UserRequest user)
        {
            BaseResponse<User>  res = await AuthService.Post(user);
            return res;
        }


        public async Task<BaseResponse<User>> Refresh()
        {
            BaseResponse<User> res = await AuthService.Refresh();
            return res;
        }
        public void Start()
        {
            throw new NotImplementedException();
        }
        public static void  Logout()
        {
            AuthService.Logout();
        }
    }
}
