using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Kouvee_Pet_Shop.models;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Kouvee_Pet_Shop.models
{
    public class User: BaseEntity
    {
        public String name { get; set; }
        //public DateTime birthDate { get; set; }
        public String username { get; set; }

        public String email { get; set; }

        public String photoUrl { get; set; }

        public Role role { get; set; }

        public String address { get; set; }

        public String telephone { get; set; }

        public Boolean verified { get; set; }
        [JsonConverter(typeof(MicrosecondEpochConverter))]
        public Nullable<DateTime> birthDate { get; set; }

        [JsonConverter(typeof(MicrosecondEpochConverter))]
        public Nullable<DateTime> deletedAt { get; set; }
    }
    public class UserRequest
    {
        public String name { get; set; }
        
        public String username { get; set; }

        public String password { get; set; }

        public String email { get; set; }

        public String telephone { get; set; }

        public String address { get; set; }
        public long role { get;  set; }
    }

    public class SharedUser {
        public static User User { get; set; }
    }
}
