using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kouvee_Pet_Shop.models
{
    public class BaseResponse<T>
    {
        public int code { get; set; }
        public String status { get; set; }
        public T data { get; set; }
        public Paging paging { get; set; }
        public Dictionary<String, List<String>> errors { get; set; }

    }
    public class Paging
    {
        public int page { get; set; }
        public int totalPage { get; set; }
        public int itemPerPage { get; set; }
        public int totalItem { get; set; }
        public List<SortBy> sortBy { get; set; }
    }

    public class SortBy
    {

        public String propertyName { get; set; }
        public String direction { get; set; }
    }
}
