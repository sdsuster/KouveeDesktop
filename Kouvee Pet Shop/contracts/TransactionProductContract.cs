using Kouvee_Pet_Shop.presenters;
using System;
using System.Threading.Tasks;
using Kouvee_Pet_Shop.models;
using System.Collections.Generic;

namespace Kouvee_Pet_Shop.contracts
{
    public class TransactionProductContract
    {
        public interface View : IBaseView<TransactionProductPresenter>
        {

        }

        public interface Presenter : IMasterPresenter<TransactionProduct, TransactionProductRequest>
        {
            Task<BaseResponse<List<Supplier>>> LoadSupplier();
        }
    }

}
