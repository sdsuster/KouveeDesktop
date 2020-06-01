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
        private ProductCartService ProductCartService= new ProductCartService();
        private SupplierService SupplierService = new SupplierService();
        private AnimalService AnimalService = new AnimalService();
        private TransactionProductContract.View View;
        public TransactionProductPresenter(TransactionProductContract.View view)
        {
            this.View = view;
            if(this.View == null)
            {
                return;
            }
            view.SetPresenter(this);
        }

        public async Task<BaseResponse<ProductTransaction>> Delete(long Id)
        {
            return await Service.Delete(Id);
        }

        public async Task<BaseResponse<ProductTransaction>> Get(long Id)
        {
            return await Service.Get(Id);
        }
        public async Task<BaseResponse<ProductCart>> GetCart()
        {
            return await ProductCartService.GetCart();
        }


        public async Task<BaseResponse<List<Supplier>>> LoadSupplier()
        {
            return await SupplierService.All();
        }
        public async Task<BaseResponse<List<Animal>>> LoadAnimal()
        {
            return await AnimalService.All();
        }


        public async Task<BaseResponse<List<ProductTransaction>>> LoadData(string keyword)
        {
            return (keyword != null && !keyword.Equals("")) ? await Service.Search(keyword) : await Service.All();
        }

        public void Start()
        {

        }

        public async Task<BaseResponse<ProductTransaction>> Store(TransactionProductRequest req)
        {
            return await Service.Post(req);
        }

        public async Task<BaseResponse<ProductTransaction>> Update(long Id, TransactionProductRequest req)
        {
            return await Service.Update(Id, req);
        }

        public async Task<BaseResponse<ProductCart>> SaveAnimal(Animal animal)
        {
            return await ProductCartService.SaveAnimal(animal.id);
        }

        public async Task<BaseResponse<ProductCart>> SaveNonCustomer(User user)
        {
            return await ProductCartService.SaveNonCustomer(user);
        }
        public async Task<BaseResponse<ProductCart>> AddProduct(long id, long total)
        {
            return await ProductCartService.AddProduct(id, total);
        }

        public async Task<BaseResponse<ProductCart>> ProductPayment(long id, long total)
        {
            return await ProductCartService.AddProduct(id, total);
        }

        public async Task<BaseResponse<ProductCart>> EditProduct(long id, long total)
        {
            return await ProductCartService.EditProduct(id, total);
        }
        
        public async Task<BaseResponse<ProductCart>> DeleteProduct(long id)
        {
            return await ProductCartService.DeleteProduct(id);
        }
        public async Task<BaseResponse<ProductTransaction>> EditPostProduct(long id, long total)
        {
            return await ProductCartService.EditPostProduct(id, total);
        }

        public async Task<BaseResponse<ProductTransaction>> DeletePostProduct(long id)
        {
            return await ProductCartService.DeletePostProduct(id);
        }
        public async Task<BaseResponse<ProductTransaction>> Pay(long id, double totalPayment, double discount)
        {
            return await ProductCartService.Pay(id, totalPayment, discount);
        }
        public async Task<String> Nota(long id)
        {
            return await ProductCartService.Nota(id);
        }
        public async Task<BaseResponse<ProductTransaction>> Confirm()
        {
            return await ProductCartService.ToTransaction();
        }

    }
}
