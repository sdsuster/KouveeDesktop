using Kouvee_Pet_Shop.presenters;
using System;
using System.Threading.Tasks;
using Kouvee_Pet_Shop.models;

namespace Kouvee_Pet_Shop.contracts
{
    public class StaffContract
    {
        public interface View : IBaseView<StaffPresenter>
        {

        }

        public interface Presenter : IMasterPresenter<Staff, StaffRequest>
        {
        }
    }

}
