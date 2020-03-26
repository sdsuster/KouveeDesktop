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
    public class StaffPresenter : StaffContract.Presenter
    {

        private StaffService Staff = new StaffService();
        private StaffContract.View View;
        public StaffPresenter(StaffContract.View view)
        {
            this.View = view;
            view.SetPresenter(this);
        }

        public async Task<BaseResponse<Staff>> Delete(long Id)
        {
            return await Staff.Delete(Id);
        }

        public async Task<BaseResponse<Staff>> Get(long Id)
        {
            return await Staff.Get(Id);
        }

        public async Task<BaseResponse<List<Staff>>> LoadData(string keyword)
        {
            return (keyword != null && !keyword.Equals("")) ? await Staff.Search(keyword) : await Staff.All();
        }

        public void Start()
        {

        }

        public async Task<BaseResponse<Staff>> Store(StaffRequest req)
        {
            return await Staff.Post(req);
        }

        public async Task<BaseResponse<Staff>> Update(long Id, StaffRequest req)
        {
            return await Staff.Update(Id, req);
        }
    }
}
