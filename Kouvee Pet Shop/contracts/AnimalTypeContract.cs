using Kouvee_Pet_Shop.presenters;
using System;
using System.Threading.Tasks;
using Kouvee_Pet_Shop.models;

namespace Kouvee_Pet_Shop.contracts
{
    public class AnimalTypeContract
    {
        public interface View : IBaseView<AnimalTypePresenter>
        {

        }

        public interface Presenter : IMasterPresenter<AnimalType, AnimalTypeRequest>
        {
        }
    }

}
