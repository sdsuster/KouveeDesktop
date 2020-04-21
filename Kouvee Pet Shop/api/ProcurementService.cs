using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Kouvee_Pet_Shop.models;

namespace Kouvee_Pet_Shop.api
{
    class ProcurementService : BaseService<Procurement, ProcurementRequest>
    {
        public override string path { get => "/kouvee/api/procurement"; set { } }

       
    }
}
