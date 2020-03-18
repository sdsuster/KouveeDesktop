using Kouvee_Pet_Shop.presenters;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Kouvee_Pet_Shop.models;

namespace Kouvee_Pet_Shop.contracts
{
    public class AuthContract
    {
        public interface View : IBaseView<AuthPresenter>
        {
            void LoggedIn();
        }

        public interface Presenter : IBasePresenter
        {
            Task<BaseResponse<List<User>>> LoadData();
            Task<BaseResponse<User>> Login(UserRequest user);
            Task<BaseResponse<User>> Refresh();
        }
    }

}
