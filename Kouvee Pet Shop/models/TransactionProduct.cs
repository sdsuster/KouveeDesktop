using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using Newtonsoft.Json;

namespace Kouvee_Pet_Shop.models
{
    public class Transaction : BaseEntity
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


    }
    public class ProductTransaction : Transaction
    {

        public List<DetailProductTransaction> detailProductTransactionList { get; set; }
        public void CalcSubtotal()
        {
            foreach (DetailProductTransaction detail in detailProductTransactionList)
            {
                detail.subTotal = detail.totalItem * detail.product.price;
            }
        }

    }

    public class ProductPayment: Transaction
    {
        public List<DetailProductTransaction> detailProductTransactionList { get; set; }
        public void CalcSubtotal()
        {
            foreach (DetailProductTransaction detail in detailProductTransactionList)
            {
                totalPayment = detail.subTotal - totalDiscount;
            }
        }
    }
    public class DetailProductTransaction : BaseEntity
    {

        public long totalItem { get; set; }

        public double subTotal { get; set; }

        public ProductTransaction productTransaction { get; set; }

        public Product product { get; set; }

    }
    public class TransactionProductRequest
    {
        
        
        public String name { get; set; }
        public long supplier { get; set; }
        public Double price { get; set; }
        public String unit { get; set; }
        public int minimum { get; set; }
    }
}
