using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Kouvee_Pet_Shop.models;

namespace Kouvee_Pet_Shop.api
{
    class ProductService : BaseService<Product, ProductRequest>
    {
        public override string path { get => "/kouvee/api/product"; set { } }

    }
}
