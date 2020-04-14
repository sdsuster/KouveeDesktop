using Kouvee_Pet_Shop.presenters;
using System;
using System.Threading.Tasks;
using Kouvee_Pet_Shop.models;
using System.Collections.Generic;

namespace Kouvee_Pet_Shop.contracts
{
    public class ServicePriceContract
    {
        public interface View : IBaseView<ServicePricePresenter>
        {

        }

        public interface Presenter : IMasterPresenter<ServicePrice, ServicePriceRequest>
        {
            Task<BaseResponse<List<Service>>> LoadService();
            Task<BaseResponse<List<AnimalSize>>> LoadAnimalSize(long id, long id_type);
            Task<BaseResponse<List<AnimalType>>> LoadAnimalType(long id);
        }
    }

}
