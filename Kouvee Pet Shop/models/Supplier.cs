using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace Kouvee_Pet_Shop.models
{
    public class Supplier : BaseEntity, IDataErrorInfo
    {
        public String name { get; set; }
        public String telephone { get; set; }
        public String address { get; set; }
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
                else if (columnName == "telephone")
                {
                    // Validate property and return a string if there is an error
                    if (string.IsNullOrEmpty(telephone))
                        return "Nomor Telepon tidak boleh kosong";
                }
                else if (columnName == "address")
                {
                    // Validate property and return a string if there is an error
                    if (string.IsNullOrEmpty(address))
                        return "Alamat tidak boleh kosong";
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
    public class SupplierRequest
    {
        public String name { get; set; }
        public String telephone { get; set; }
        public String address { get; set; }
    }
}
