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
    public class ProcurementPresenter : ProcurementContract.Presenter
    {

        private ProcurementService Service = new ProcurementService();
        private SupplierService SupplierService = new SupplierService();
        private ProcurementContract.View View;
        public ProcurementPresenter(ProcurementContract.View view)
        {
            this.View = view;
            view.SetPresenter(this);
        }

        public async Task<BaseResponse<Procurement>> Delete(long Id)
        {
            return await Service.Delete(Id);
        }

        public async Task<BaseResponse<Procurement>> Get(long Id)
        {
            return await Service.Get(Id);
        }

        public async Task<BaseResponse<List<Supplier>>> LoadSupplier()
        {
            return await SupplierService.All();
        }

        public async Task<BaseResponse<List<Procurement>>> LoadData(string keyword)
        {
            return (keyword != null && !keyword.Equals("")) ? await Service.Search(keyword) : await Service.All();
        }

        public void Start()
        {

        }

        public async Task<BaseResponse<Procurement>> Store(ProcurementRequest req)
        {
            return await Service.Post(req);
        }

        public async Task<BaseResponse<Procurement>> Update(long Id, ProcurementRequest req)
        {
            return await Service.Update(Id, req);
        }
    }
}
