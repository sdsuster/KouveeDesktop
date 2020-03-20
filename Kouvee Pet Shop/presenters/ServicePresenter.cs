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
    public class ServicePresenter : ServiceContract.Presenter
    {

        private ServiceService Service = new ServiceService();
        private ServiceContract.View View;
        public ServicePresenter(ServiceContract.View view)
        {
            this.View = view;
            view.SetPresenter(this);
        }

        public async Task<BaseResponse<Service>> Delete(long Id)
        {
            return await Service.Delete(Id);
        }

        public async Task<BaseResponse<Service>> Get(long Id)
        {
            return await Service.Get(Id);
        }

        public async Task<BaseResponse<List<Service>>> LoadData(string keyword)
        {
            return (keyword != null && !keyword.Equals("")) ? await Service.Search(keyword) : await Service.All();
        }

        public void Start()
        {

        }

        public async Task<BaseResponse<Service>> Store(ServiceRequest req)
        {
            return await Service.Post(req);
        }

        public async Task<BaseResponse<Service>> Update(long Id, ServiceRequest req)
        {
            return await Service.Update(Id, req);
        }
    }
}
