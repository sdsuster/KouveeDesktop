using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using Newtonsoft.Json;

namespace Kouvee_Pet_Shop.models
{
    public class ServicePrice : BaseEntity
    {
        public Double price { get; set; }
        public AnimalType type { get; set; }
        public AnimalSize size { get; set; }
        public Service service { get; set; }
        [JsonConverter(typeof(MicrosecondEpochConverter))]
        public string this[string columnName]
        {
            get
            {
                if (columnName == "price")
                {
                    // Validate property and return a string if there is an error
                    //if (string.IsNullOrEmpty(name))
                     //   return "Name tidak boleh kosong";
                }
               
                else if (columnName == "type")
                {
                    // Validate property and return a string if there is an error
                    //if (size == null)
                    //    return "Ukuran hewan tidak boleh kosong";
                }
                else if (columnName == "size")
                {
                    // Validate property and return a string if there is an error
                    // Optional
                  
                }
                else if (columnName == "service")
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
    public class ServicePriceRequest
    {
        public Double price { get; set; }
        public long type { get; set; }
        public long size { get; set; }
        public long service { get; set; }
    }
}
