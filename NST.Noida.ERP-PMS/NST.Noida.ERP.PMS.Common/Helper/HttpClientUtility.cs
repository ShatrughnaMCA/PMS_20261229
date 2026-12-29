using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace NST.Noida.ERP.PMS.Common
{
    public class HttpClientUtility
    {
        public static object ConvertJsonToObject(string json)
        {
            return JsonConvert.DeserializeObject<object>(json);
        }
       
        public static string ConvertObjectToJson(object obj)
        {
            return JsonConvert.SerializeObject(obj);
        }
        
        public static JObject ConvertStringToJson(string InputObj)
        {
            JObject result = null;
            if (InputObj != null)
            {
                result = JObject.Parse(InputObj);
            }

            return result;
        }
        
        public async Task<T> GetRequest<T>(string baseUrl, string requestUri)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl);
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                HttpResponseMessage Res = await client.GetAsync(requestUri);
                if (Res.IsSuccessStatusCode)
                {
                    var _result = Res.Content.ReadAsStringAsync().Result;
                    return JsonConvert.DeserializeObject<T>(_result);
                }
                return default(T);

            }
        }

        public async Task<T> PostRequest<T>(string baseUrl, string requestUri, T data)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(baseUrl);
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                var json = JsonConvert.SerializeObject(data);
                var sdata = new StringContent(json, Encoding.UTF8, "application/json");

                //HttpResponseMessage Res = await client.GetAsync(requestUri);

                //var response = await client.PostAsync(url, data);
                var response = await client.PostAsync(requestUri, sdata);
                var result = await response.Content.ReadAsStringAsync();

                //if (Res.IsSuccessStatusCode)
                //{
                //    var GetResponse = Res.Content.ReadAsStringAsync().Result;
                //    return JsonConvert.DeserializeObject<T>(GetResponse);
                //}
                return default(T);

            }
        }
    }
}
