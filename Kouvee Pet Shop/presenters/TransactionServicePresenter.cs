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
    public class TransactionServicePresenter : TransactionServiceContract.Presenter
    {

        private TransactionServiceService Service = new TransactionServiceService(
            );
        private FileService FileService = new FileService();
        private ServiceCartService ServiceCartService= new ServiceCartService();
        private SupplierService SupplierService = new SupplierService();
        private AnimalService AnimalService = new AnimalService();
        private TransactionServiceContract.View View;
        public TransactionServicePresenter(TransactionServiceContract.View view)
        {
            this.View = view;
            if(this.View == null)
            {
                return;
            }
            view.SetPresenter(this);
        }

        public async Task<BaseResponse<ServiceTransaction>> Delete(long Id)
        {
            return await Service.Delete(Id);
        }

        public async Task<BaseResponse<ServiceTransaction>> Get(long Id)
        {
            return await Service.Get(Id);
        }
        public async Task<BaseResponse<ServiceCart>> GetCart()
        {
            return await ServiceCartService.GetCart();
        }


        public async Task<BaseResponse<List<Supplier>>> LoadSupplier()
        {
            return await SupplierService.All();
        }
        public async Task<BaseResponse<List<Animal>>> LoadAnimal()
        {
            return await AnimalService.All();
        }
        public async Task<BaseResponse<ServiceTransaction>> Confirm(long id)
        {
            return await Service.Confirm(id);
        }
        public async Task<BaseResponse<ServiceTransaction>> SetDone(long id)
        {
            return await Service.SetDone(id);
        }


        public async Task<BaseResponse<List<ServiceTransaction>>> LoadData(string keyword)
        {
            return (keyword != null && !keyword.Equals("")) ? await Service.Search(keyword) : await Service.All();
        }

        public void Start()
        {

        }

        public async Task<BaseResponse<ServiceTransaction>> Store(TransactionServiceRequest req)
        {
            return await Service.Post(req);
        }

        public async Task<BaseResponse<ServiceTransaction>> Update(long Id, TransactionServiceRequest req)
        {
            return await Service.Update(Id, req);
        }

        public async Task<BaseResponse<ServiceCart>> SaveAnimal(Animal animal)
        {
            return await ServiceCartService.SaveAnimal(animal.id);
        }

        public async Task<BaseResponse<ServiceCart>> SaveNonCustomer(User user)
        {
            return await ServiceCartService.SaveNonCustomer(user);
        }
        public async Task<BaseResponse<ServiceCart>> AddService(long id, long total)
        {
            return await ServiceCartService.AddService(id, total);
        }

        public async Task<BaseResponse<ServiceCart>> EditService(long id, long total)
        {
            return await ServiceCartService.EditService(id, total);
        }
        public async Task<BaseResponse<ServiceCart>> DeleteService(long id)
        {
            return await ServiceCartService.DeleteService(id);
        }
        public async Task<BaseResponse<ServiceTransaction>> Pay(long id,double totalPayment, double discount)
        {
            return await ServiceCartService.Pay(id, totalPayment, discount);
        }
        public async Task<String> Nota(long id)
        {
            return await ServiceCartService.Nota(id);
        }
        public async Task<BaseResponse<ServiceTransaction>> Confirm()
        {
            return await ServiceCartService.ToTransaction();
        }

    }
}
