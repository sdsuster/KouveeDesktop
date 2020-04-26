using Kouvee_Pet_Shop.presenters;
using System;
using System.Threading.Tasks;
using Kouvee_Pet_Shop.models;
using System.Collections.Generic;

namespace Kouvee_Pet_Shop.contracts
{
    public class MemberContract
    {
        public interface View : IBaseView<MemberPresenter>
        {

        }

        public interface Presenter : IMasterPresenter<User, UserRequest>
        {
            Task<BaseResponse<List<Role>>> LoadRole(long id, String role);
        }


    }

}
