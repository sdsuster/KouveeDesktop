using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using Newtonsoft.Json;

namespace Kouvee_Pet_Shop.models
{
    public class TransactionService : BaseEntity
    {

        public double totalDiscount { get; set; }

        public double totalPayment { get; set; }

        public String no { get; set; }

        public String name { get; set; }

        public String address { get; set; }

        public String telp { get; set; }
        [JsonConverter(typeof(MicrosecondEpochConverter))]
        public Nullable<DateTime> birthDate { get; set; }

        public Animal animal { get; set; }

        public User member { get; set; }

        public User cashier { get; set; }

        public User customerService { get; set; }
        public double total { get; set; }

        public AnimalSize animalSize { get; set; }

        public bool? done { get; set; }
    }
    public class ServiceTransaction : TransactionService
    {

        public List<DetailServiceTransaction> detailServiceTransactionList { get; set; }
        public void CalcSubtotal()
        {
            foreach (DetailServiceTransaction detail in detailServiceTransactionList)
            {
                detail.subTotal = detail.totalItem * detail.servicePrice.price;
            }
        }

    }
    public class DetailServiceTransaction : BaseEntity
    {

        public long totalItem { get; set; }

        public double subTotal { get; set; }

        public ServiceTransaction serviceTransaction { get; set; }

        public ServicePrice servicePrice { get; set; }

        public AnimalType animalType { get; set; }

        public AnimalSize animalSize { get; set; }
    }
    public class TransactionServiceRequest
    {
        public String name { get; set; }
        public long supplier { get; set; }
        public Double price { get; set; }
        public String unit { get; set; }
        public int minimum { get; set; }
    }
}
