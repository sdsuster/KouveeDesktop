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
    public class MemberPresenter : MemberContract.Presenter
    {

        private MemberService User = new MemberService();
       
        private MemberContract.View View;
        public MemberPresenter(MemberContract.View view)
        {
            this.View = view;
            view.SetPresenter(this);
        }

        public async Task<BaseResponse<User>> Delete(long Id)
        {
            return await User.Delete(Id);
        }

        public async Task<BaseResponse<User>> Get(long Id)
        {
            return await User.Get(Id);
        }

        public async Task<BaseResponse<List<Role>>> LoadRole(long id, String role)
        {
            return await User.All(id, role);
        }

        public async Task<BaseResponse<List<User>>> LoadMember()
        {
            return await User.All();
        }

        public async Task<BaseResponse<List<User>>> LoadData(string keyword)
        {
            return (keyword != null && !keyword.Equals("")) ? await User.Search(keyword) : await User.All();
        }

        public void Start()
        {

        }

        public async Task<BaseResponse<User>> Store(UserRequest req)
        {
            return await User.Post(req);
        }

        public async Task<BaseResponse<User>> Update(long Id, UserRequest req)
        {
            return await User.Update(Id, req);
        }

        
    }
}
