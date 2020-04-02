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
    public class AnimalPresenter : AnimalContract.Presenter
    {

        private AnimalService Service = new AnimalService();
        private AnimalTypeService AnimalTypeService = new AnimalTypeService();
        private AnimalSizeService AnimalSizeService = new AnimalSizeService();
        private UserService UserService = new UserService();
        private AnimalContract.View View;
        public AnimalPresenter(AnimalContract.View view)
        {
            this.View = view;
            view.SetPresenter(this);
        }

        public async Task<BaseResponse<Animal>> Delete(long Id)
        {
            return await Service.Delete(Id);
        }

        public async Task<BaseResponse<Animal>> Get(long Id)
        {
            return await Service.Get(Id);
        }

        public async Task<BaseResponse<List<AnimalType>>> LoadAnimalType()
        {
            return await AnimalTypeService.All();
        }

        public async Task<BaseResponse<List<AnimalSize>>> LoadAnimalSize()
        {
            return await AnimalSizeService.All();
        }

        public async Task<BaseResponse<List<User>>> LoadUser()
        {
            return await UserService.All();
        }

        public async Task<BaseResponse<List<Animal>>> LoadData(string keyword)
        {
            return (keyword != null && !keyword.Equals("")) ? await Service.Search(keyword) : await Service.All();
        }

        public void Start()
        {

        }

        public async Task<BaseResponse<Animal>> Store(AnimalRequest req)
        {
            return await Service.Post(req);
        }

        public async Task<BaseResponse<Animal>> Update(long Id, AnimalRequest req)
        {
            return await Service.Update(Id, req);
        }
    }
}
