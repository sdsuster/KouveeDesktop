using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Kouvee_Pet_Shop.contracts;
using Kouvee_Pet_Shop.models;
using Kouvee_Pet_Shop.api;

namespace Kouvee_Pet_Shop.presenters
{
    public class ServicePricePresenter : ServicePriceContract.Presenter
    {

        private ServicePriceService ServicePrice = new ServicePriceService();
        private ServiceService ServiceService = new ServiceService();
        private AnimalTypeService AnimalTypeService = new AnimalTypeService();
        private AnimalSizeService AnimalSizeService = new AnimalSizeService();
        private ServicePriceContract.View View;
        public ServicePricePresenter(ServicePriceContract.View view)
        {
            this.View = view;
            view.SetPresenter(this);
        }

        public async Task<BaseResponse<ServicePrice>> Delete(long Id)
        {
            return await ServicePrice.Delete(Id);
        }

        public async Task<BaseResponse<ServicePrice>> Get(long Id)
        {
            return await ServicePrice.Get(Id);
        }

        public async Task<BaseResponse<List<Service>>> LoadService()
        {
            return await ServiceService.All();
        }
        public async Task<BaseResponse<List<AnimalSize>>> LoadAnimalSize(long id, long id_type)
        {
            return await ServicePrice.AvailableAnimalSize(id, id_type);
        }
        public async Task<BaseResponse<List<AnimalType>>> LoadAnimalType(long id)
        {
            return await ServicePrice.AvailableAnimalType(id);
        }

        public async Task<BaseResponse<List<ServicePrice>>> LoadData(string keyword)
        {
            return (keyword != null && !keyword.Equals("")) ? await ServicePrice.Search(keyword) : await ServicePrice.All();
        }


        public async Task<BaseResponse<List<ServicePrice>>> LoadByAnimal(long id, string keyword)
        {
            return await ServicePrice.LoadByAnimalId(id, keyword);
        }
        public void Start()
        {

        }

        public async Task<BaseResponse<ServicePrice>> Store(ServicePriceRequest req)
        {
            return await ServicePrice.Post(req);
        }

        public async Task<BaseResponse<ServicePrice>> Update(long Id, ServicePriceRequest req)
        {
            return await ServicePrice.Update(Id, req);
        }
    }
}
