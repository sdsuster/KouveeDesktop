using Kouvee_Pet_Shop.presenters;
using System;
using System.Threading.Tasks;
using Kouvee_Pet_Shop.models;

namespace Kouvee_Pet_Shop.contracts
{
    public class AnimalSizeContract
    {
        public interface View : IBaseView<AnimalSizePresenter>
        {

        }

        public interface Presenter : IMasterPresenter<AnimalSize, AnimalSizeRequest>
        {
        }
    }

}
