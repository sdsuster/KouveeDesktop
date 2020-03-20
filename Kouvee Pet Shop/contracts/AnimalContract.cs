using Kouvee_Pet_Shop.presenters;
using System;
using System.Threading.Tasks;
using Kouvee_Pet_Shop.models;

namespace Kouvee_Pet_Shop.contracts
{
    public class AnimalContract
    {
        public interface View : IBaseView<AnimalPresenter>
        {

        }

        public interface Presenter : IMasterPresenter<Animal, AnimalRequest>
        {
        }
    }

}
