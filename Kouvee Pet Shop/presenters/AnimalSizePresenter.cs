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
    public class AnimalSizePresenter : AnimalSizeContract.Presenter
    {

        private AnimalSizeService Service = new AnimalSizeService();
        private AnimalSizeContract.View View;
        public AnimalSizePresenter(AnimalSizeContract.View view)
        {
            this.View = view;
            view.SetPresenter(this);
        }

        public async Task<BaseResponse<AnimalSize>> Delete(long Id)
        {
            return await Service.Delete(Id);
        }

        public async Task<BaseResponse<AnimalSize>> Get(long Id)
        {
            return await Service.Get(Id);
        }

        public async Task<BaseResponse<List<AnimalSize>>> LoadData(string keyword)
        {
            return (keyword != null && !keyword.Equals("")) ? await Service.Search(keyword) : await Service.All();
        }

        public void Start()
        {

        }

        public async Task<BaseResponse<AnimalSize>> Store(AnimalSizeRequest req)
        {
            return await Service.Post(req);
        }

        public async Task<BaseResponse<AnimalSize>> Update(long Id, AnimalSizeRequest req)
        {
            return await Service.Update(Id, req);
        }
    }
}
