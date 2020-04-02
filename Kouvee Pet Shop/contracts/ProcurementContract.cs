using Kouvee_Pet_Shop.presenters;
using System;
using System.Threading.Tasks;
using Kouvee_Pet_Shop.models;
using System.Collections.Generic;

namespace Kouvee_Pet_Shop.contracts
{
    public class ProcurementContract
    {
        public interface View : IBaseView<ProcurementPresenter>
        {

        }

        public interface Presenter : IMasterPresenter<Procurement, ProcurementRequest>
        {
            Task<BaseResponse<List<Supplier>>> LoadSupplier();
        }
    }

}
