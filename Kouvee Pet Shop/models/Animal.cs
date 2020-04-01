using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using Newtonsoft.Json;

namespace Kouvee_Pet_Shop.models
{
    public class Animal : BaseEntity, IDataErrorInfo
    {
        public String name { get; set; }
        public AnimalType type { get; set; }
        public AnimalSize size { get; set; }
        public User user { get; set; }
        [JsonConverter(typeof(MicrosecondEpochConverter))]
        public Nullable<DateTime> birthDate { get; set; }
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
                else if (columnName == "type")
                {
                    // Validate property and return a string if there is an error
                    if (type == null)
                        return "Jenis hewan tidak boleh kosong";
                }
                else if (columnName == "size")
                {
                    // Validate property and return a string if there is an error
                    if (size == null)
                        return "Ukuran hewan tidak boleh kosong";
                }
                else if (columnName == "user")
                {
                    // Validate property and return a string if there is an error
                    // Optional
                    //if (user == null)
                    //    return "Pemilik hewan tidak boleh kosong";
                }
                else if (columnName == "birthDate")
                {
                    // Validate property and return a string if there is an error
                    if (birthDate == null)
                        return "Jenis hewan tidak boleh kosong";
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
    public class AnimalRequest
    {
        public String name { get; set; }
        public long type { get; set; }
        public long size { get; set; }
        public long user { get; set; }
        public Nullable<DateTime> birthDate { get; set; }
    }
}
