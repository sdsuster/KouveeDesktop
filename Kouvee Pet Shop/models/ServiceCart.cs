using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using Newtonsoft.Json;

namespace Kouvee_Pet_Shop.models
{
    public class ServiceCart : BaseEntity
    {
        public long id { get; set; }

        public List<DetailServiceCart> serviceCarts { get; set; }

        public Animal animal { get; set; }

        public String address { get; set; }

        public String telephone { get; set; }

        public String name { get; set; }

        [JsonConverter(typeof(MicrosecondEpochConverter))]
        public Nullable<DateTime> birthDate { get; set; }
        public void CalcSubtotal()
        {
            foreach (DetailServiceCart detail in serviceCarts)
            {
                detail.subTotal = detail.totalItem * detail.servicePrice.price;
            }


        }
    }
    public class DetailServiceCart : BaseEntity
    {

        public long totalItem { get; set; }
        public double subTotal { get; set; }

        public ServicePrice servicePrice{ get; set; }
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
