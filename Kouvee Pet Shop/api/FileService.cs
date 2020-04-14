using Kouvee_Pet_Shop.models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Kouvee_Pet_Shop.api
{
    class FileService
    {
        public string path { get => "/kouvee/file"; set { } }
        HttpClient httpClient = BaseAPI.GetClient();

        public async Task<BaseResponse<Product>> Product(long id , Byte[] obj)
        {

            BaseResponse<Product> res = null;

            using (var content =
             new MultipartFormDataContent("Upload----" + DateTime.Now.ToString(CultureInfo.InvariantCulture)))
            {
                content.Add(new StreamContent(new MemoryStream(obj)), "file", "upload.jpg");

                using (
                    HttpResponseMessage response = await httpClient.PostAsync($"{path}/upload/image/product/{id}", content))
                {
                    if (response.IsSuccessStatusCode)
                    {
                        res = await response.Content.ReadAsAsync<BaseResponse<Product>>();
                    }
                    else
                    {
                        Console.WriteLine(response.ToString());
                    }
                    return res;
                }
            }

            
        }

    }
}
