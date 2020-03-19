using Kouvee_Pet_Shop.presenters;
using System;
using System.Threading.Tasks;
using Kouvee_Pet_Shop.models;

namespace Kouvee_Pet_Shop.contracts
{
    public class ServiceContract
    {
        public interface View : IBaseView<ServicePresenter>
        {

        }

        public interface Presenter : IMasterPresenter<Service, ServiceRequest>
        {
        }
    }

}
