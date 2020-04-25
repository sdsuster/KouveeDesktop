using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using Newtonsoft.Json;

namespace Kouvee_Pet_Shop.models
{
    public class Procurement : BaseEntity, IDataErrorInfo
    {
        public String noPO { get; set; }
        public long totalProduct { get; set; }
        public double total { get; set; }
        public Boolean done { get; set; }
        public Supplier supplier { get; set; }



        public List<DetailProcurement> detailProcurementList{get; set;}

        [JsonConverter(typeof(MicrosecondEpochConverter))]
        public Nullable<DateTime> confirmationDate { get; set; }
        
        public string this[string columnName]
        {
            get
            {
               if (columnName == "supplier")
                {
                    // Validate property and return a string if there is an error
                    //if (supplier == null)
                    //    return "Jenis hewan tidak boleh kosong";
                }

                // If there's no error, null gets returned
                return null;
            }
        }


        public string Error
        {
            get { return null; }
        }

        public void CalcSubtotal()
        {
            foreach(DetailProcurement detailProcurement in detailProcurementList)
            {
                if(detailProcurement.priceAtTime == null)
                {
                    detailProcurement.subTotal = detailProcurement.totalItem * detailProcurement.product.price;
                }
                else
                {
                    detailProcurement.subTotal = detailProcurement.totalItem * detailProcurement.priceAtTime.GetValueOrDefault();
                }
            }
        }
    }
    public class ProcurementRequest
    {
        public String noPO { get; set; }
        public int totalProduct { get; set; }
        public Double total { get; set; }
        public long supplier { get; set; }
    }
}
