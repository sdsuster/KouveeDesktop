using Kouvee_Pet_Shop.presenters;
using System;
using System.Threading.Tasks;
using Kouvee_Pet_Shop.models;

namespace Kouvee_Pet_Shop.contracts
{
    public class SupplierContract
    {
        public interface View : IBaseView<SupplierPresenter>
        {

        }

        public interface Presenter : IMasterPresenter<Supplier, SupplierRequest>
        {
        }
    }

}
