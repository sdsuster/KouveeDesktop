using Kouvee_Pet_Shop.presenters;
using System;
using System.Threading.Tasks;
using Kouvee_Pet_Shop.models;
using System.Collections.Generic;

namespace Kouvee_Pet_Shop.contracts
{
    public class TransactionServiceContract
    {
        public interface View : IBaseView<TransactionServicePresenter>
        {

        }

        public interface Presenter : IMasterPresenter<ServiceTransaction, TransactionServiceRequest>
        {
            Task<BaseResponse<List<Supplier>>> LoadSupplier();
            Task<BaseResponse<List<Animal>>> LoadAnimal();

            Task<BaseResponse<ServiceCart>> SaveAnimal(Animal animal);
            Task<BaseResponse<ServiceCart>> SaveNonCustomer(User user);

        }
    }

}
