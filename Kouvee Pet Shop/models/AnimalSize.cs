using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace Kouvee_Pet_Shop.models
{
    public class AnimalSize : BaseEntity, IDataErrorInfo
    {
        public String name { get; set; }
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

                // If there's no error, null gets returned
                return null;
            }
        }


        public string Error
        {
            get { return null; }
        }
    }
    public class AnimalSizeRequest
    {
        public String name { get; set; }
    }
}
