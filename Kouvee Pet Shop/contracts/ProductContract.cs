using Kouvee_Pet_Shop.presenters;
using System;
using System.Threading.Tasks;
using Kouvee_Pet_Shop.models;
using System.Collections.Generic;

namespace Kouvee_Pet_Shop.contracts
{
    public class ProductContract
    {
        public interface View : IBaseView<ProductPresenter>
        {

        }

        public interface Presenter : IMasterPresenter<Product, ProductRequest>
        {
            Task<BaseResponse<List<Supplier>>> LoadSupplier();
        }
    }

}
