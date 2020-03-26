using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using Newtonsoft.Json;

namespace Kouvee_Pet_Shop.models
{
    public class Product : BaseEntity, IDataErrorInfo
    {
        public String name { get; set; }
        public Double price { get; set; }
        public int totalSold { get; set; }
        public int stock{ get; set; }
        public String unit { get; set; }
        public int minimum { get; set; }
        public String photoUrl{ get; set; }
        public Supplier supplier { get; set; }
        [JsonConverter(typeof(MicrosecondEpochConverter))]
        public string this[string columnName]
        {
            get
            {
                if (columnName == "name")
                {
                    // Validate property and return a string if there is an error
                    if (string.IsNullOrEmpty(name))
                        return "Name tidak boleh kosong";
                }
                else if (columnName == "price")
                {
                    // Validate property and return a string if there is an error
                    //if (type == null)
                    //    return "Jenis hewan tidak boleh kosong";
                }
                else if (columnName == "stock")
                {
                    // Validate property and return a string if there is an error
                    //if (size == null)
                    //    return "Ukuran hewan tidak boleh kosong";
                }
                else if (columnName == "unit")
                {
                    // Validate property and return a string if there is an error
                    // Optional
                    if (unit == null)
                        return "Pemilik hewan tidak boleh kosong";
                }
                else if (columnName == "supplier")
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
    public class ProductRequest
    {
        public String name { get; set; }
        public long supplier { get; set; }
        public Double price { get; set; }
        public String unit { get; set; }
        public int minimum { get; set; }
    }
}
