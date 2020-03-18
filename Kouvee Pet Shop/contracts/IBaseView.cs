using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kouvee_Pet_Shop.contracts
{
    public interface IBaseView<T>
    {
        void SetPresenter(T presenter);
    }
}
