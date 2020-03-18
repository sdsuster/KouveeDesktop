using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Kouvee_Pet_Shop.models;

namespace Kouvee_Pet_Shop.contracts
{
    public interface IMasterPresenter<T, R> : IBasePresenter
    {
        Task<BaseResponse<List<T>>> LoadData(String keyword);
        Task<BaseResponse<T>> Get(long Id);
        Task<BaseResponse<T>> Delete(long Id);

        Task<BaseResponse<T>> Store(R req);

        Task<BaseResponse<T>> Update(long Id, R req);
    }
}
