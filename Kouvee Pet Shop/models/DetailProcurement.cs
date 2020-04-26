using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kouvee_Pet_Shop.models
{
    public class DetailProcurement: BaseEntity
    {
        public long totalItem { get; set; }
        public double subTotal{ get; set; }
        public Nullable<Double> priceAtTime { get; set; }

        public Product product { get; set; }

    }

    public class DetailProcurementRequest
    {
        public long procurement { get; set; }
        public long totalItem { get; set; }

        public long product { get; set; }

    }
}
