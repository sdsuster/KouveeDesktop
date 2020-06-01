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
    public class ProductPresenter : ProductContract.Presenter
    {

        private ProductService Service = new ProductService();
        private FileService FileService = new FileService();
        private SupplierService SupplierService = new SupplierService();
        private ProductContract.View View;
        public ProductPresenter(ProductContract.View view)
        {
            this.View = view;
            view.SetPresenter(this);
        }

        public async Task<BaseResponse<Product>> Delete(long Id)
        {
            return await Service.Delete(Id);
        }

        public async Task<BaseResponse<Product>> Get(long Id)
        {
            return await Service.Get(Id);
        }

        public async Task<BaseResponse<List<Supplier>>> LoadSupplier()
        {
            return await SupplierService.All();
        }
        public async Task<BaseResponse<Product>> UploadImage(long id, Byte[] obj)
        {
            return await FileService.Product(id, obj);
        }

        public async Task<BaseResponse<List<Product>>> LoadData(string keyword)
        {
            return (keyword != null && !keyword.Equals("")) ? await Service.Search(keyword) : await Service.All();
        }
        public async Task<BaseResponse<List<Product>>> LoadMinimum(string keyword)
        {
            return (keyword != null && !keyword.Equals("")) ? await Service.SearchMinimum(keyword) : await Service.AllMinimum();
        }
        public async Task<BaseResponse<List<Product>>> LoadData(Supplier supplier)
        {
            return await Service.GetBySupplier(supplier);
        }

        public void Start()
        {

        }

        public async Task<BaseResponse<Product>> Store(ProductRequest req)
        {
            return await Service.Post(req);
        }

        public async Task<BaseResponse<Product>> Update(long Id, ProductRequest req)
        {
            return await Service.Update(Id, req);
        }
    }
}
