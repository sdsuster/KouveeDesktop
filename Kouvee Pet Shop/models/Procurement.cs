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
        public int totalProduct { get; set; }
        public Double total { get; set; }
        public Boolean done { get; set; }
        public Supplier supplier { get; set; }
        [JsonConverter(typeof(MicrosecondEpochConverter))]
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
    }
    public class ProcurementRequest
    {
        public String noPO { get; set; }
        public String totalProduct { get; set; }
        public String total { get; set; }
        public long supplier { get; set; }
    }
}
