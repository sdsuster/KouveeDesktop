using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kouvee_Pet_Shop.models
{
    public class Role: BaseEntity
    {

        public String name { get; set; }

        public Boolean cashier { get; set; }

        public Boolean customer { get; set; }

        public Boolean customerService { get; set; }

        public Boolean owner { get; set; }
    
    }
    public class RoleRequest
    {
        public String name { get; set; }

        public Boolean cashier { get; set; }

        public Boolean customer { get; set; }

        public Boolean customerService { get; set; }

        public Boolean owner { get; set; }
    }
}
