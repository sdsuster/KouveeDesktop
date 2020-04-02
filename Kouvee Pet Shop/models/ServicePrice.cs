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
       
    }
    public class ServicePriceRequest
    {
        public Double price { get; set; }
        public long type { get; set; }
        public long size { get; set; }
        public long service { get; set; }
    }
}
