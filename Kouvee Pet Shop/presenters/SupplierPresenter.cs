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
    public class SupplierPresenter : SupplierContract.Presenter
    {

        private SupplierService Service = new SupplierService();
        private SupplierContract.View View;
        public SupplierPresenter(SupplierContract.View view)
        {
            this.View = view;
            view.SetPresenter(this);
        }

        public async Task<BaseResponse<Supplier>> Delete(long Id)
        {
            return await Service.Delete(Id);
        }

        public async Task<BaseResponse<Supplier>> Get(long Id)
        {
            return await Service.Get(Id);
        }

        public async Task<BaseResponse<List<Supplier>>> LoadData(string keyword)
        {
            return (keyword != null && !keyword.Equals("")) ? await Service.Search(keyword) : await Service.All();
        }

        public void Start()
        {

        }

        public async Task<BaseResponse<Supplier>> Store(SupplierRequest req)
        {
            return await Service.Post(req);
        }

        public async Task<BaseResponse<Supplier>> Update(long Id, SupplierRequest req)
        {
            return await Service.Update(Id, req);
        }
    }
}
