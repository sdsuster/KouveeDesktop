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
        public Double priceAtTime { get; set; }

        public Product product { get; set; }

    }
}
