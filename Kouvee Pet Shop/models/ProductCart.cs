using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using Newtonsoft.Json;

namespace Kouvee_Pet_Shop.models
{
    public class ProductCart : BaseEntity
    {
        public Nullable<long> id { get; set; }

        public List<DetailProductCart> productCarts { get; set; }

        public Animal animal { get; set; }

        public String address { get; set; }

        public String telephone { get; set; }

        public String name { get; set; }

        [JsonConverter(typeof(MicrosecondEpochConverter))]
        public Nullable<DateTime> birthDate { get; set; }
        public void CalcSubtotal()
        {
            foreach (DetailProductCart detail in productCarts)
            {
                detail.subTotal = detail.totalItem * detail.product.price;
            }


        }
    }
    public class DetailProductCart
    {
        public long? id { get; set; }

        public long totalItem { get; set; }
        public double subTotal { get; set; }

        public Product product { get; set; }
    }

    public class DetailProductCartRequest
    {
        public long totalItem { get; set; }
        public Product product { get; set; }
    }
    //public class ProductRequest
    //{
    //    public String name { get; set; }
    //    public long supplier { get; set; }
    //    public Double price { get; set; }
    //    public String unit { get; set; }
    //    public int minimum { get; set; }
    //}
}
