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
    public class TransactionProductPresenter : TransactionProductContract.Presenter
    {

        private TransactionProductService Service = new TransactionProductService(
            );
        private FileService FileService = new FileService();
        private SupplierService SupplierService = new SupplierService();
        private TransactionProductContract.View View;
        public TransactionProductPresenter(TransactionProductContract.View view)
        {
            this.View = view;
            view.SetPresenter(this);
        }

        public async Task<BaseResponse<TransactionProduct>> Delete(long Id)
        {
            return await Service.Delete(Id);
        }

        public async Task<BaseResponse<TransactionProduct>> Get(long Id)
        {
            return await Service.Get(Id);
        }

        public async Task<BaseResponse<List<Supplier>>> LoadSupplier()
        {
            return await SupplierService.All();
        }

        public async Task<BaseResponse<List<TransactionProduct>>> LoadData(string keyword)
        {
            return (keyword != null && !keyword.Equals("")) ? await Service.Search(keyword) : await Service.All();
        }

        public void Start()
        {

        }

        public async Task<BaseResponse<TransactionProduct>> Store(TransactionProductRequest req)
        {
            return await Service.Post(req);
        }

        public async Task<BaseResponse<TransactionProduct>> Update(long Id, TransactionProductRequest req)
        {
            return await Service.Update(Id, req);
        }
    }
}
