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

        public interface Presenter : IMasterPresenter<ProductTransaction, TransactionProductRequest>
        {
            Task<BaseResponse<List<Supplier>>> LoadSupplier();
            Task<BaseResponse<List<Animal>>> LoadAnimal();

            Task<BaseResponse<ProductCart>> SaveAnimal(Animal animal);
            Task<BaseResponse<ProductCart>> SaveNonCustomer(User user);

        }
    }

}
