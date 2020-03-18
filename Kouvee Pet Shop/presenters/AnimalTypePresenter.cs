using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Kouvee_Pet_Shop.contracts;
using Kouvee_Pet_Shop.models;
using Kouvee_Pet_Shop.api;

namespace Kouvee_Pet_Shop.presenters
{
    public class AnimalTypePresenter : AnimalTypeContract.Presenter
    {

        private AnimalTypeService Service = new AnimalTypeService();
        private AnimalTypeContract.View View;
        public AnimalTypePresenter(AnimalTypeContract.View view)
        {
            this.View = view;
            view.SetPresenter(this);
        }

        public async Task<BaseResponse<AnimalType>> Delete(long Id)
        {
            return await Service.Delete(Id);
        }

        public async Task<BaseResponse<AnimalType>> Get(long Id)
        {
            return await Service.Get(Id);
        }

        public async Task<BaseResponse<List<AnimalType>>> LoadData(string keyword)
        {
            return (keyword != null && !keyword.Equals("")) ? await Service.Search(keyword) : await Service.All();
        }

        public void Start()
        {

        }

        public async Task<BaseResponse<AnimalType>> Store(AnimalTypeRequest req)
        {
            return await Service.Post(req);
        }

        public async Task<BaseResponse<AnimalType>> Update(long Id, AnimalTypeRequest req)
        {
            return await Service.Update(Id, req);
        }
    }
}
