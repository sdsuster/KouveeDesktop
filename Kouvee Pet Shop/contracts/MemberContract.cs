using Kouvee_Pet_Shop.presenters;
using System;
using System.Threading.Tasks;
using Kouvee_Pet_Shop.models;

namespace Kouvee_Pet_Shop.contracts
{
    public class MemberContract
    {
        public interface View : IBaseView<MemberPresenter>
        {

        }

        public interface Presenter : IMasterPresenter<User, UserRequest>
        {
        }
    }

}
