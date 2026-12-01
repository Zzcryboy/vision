using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace vision
{
    class http_post
    {
        private static http_post _instance = null;
        public static http_post GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new http_post();
                }
                return _instance;
            }
        }

        public string s_post_received;

        public bool send_post(string scan_code)
        {
            bool results = true;

            try
            {
                s_post_received = "";
                JObject JSONParameter = new JObject();
                string url = SystemConfigure.GetInstance.system_global_settings.post_address;

                var request = (HttpWebRequest)WebRequest.Create(url);

                request.ContentType = "application/json";
                request.Method = "POST";
                using (var streamWriter = new StreamWriter(request.GetRequestStream()))
                {
                    JSONParameter.Add("SfcNo", SystemConfigure.GetInstance.system_global_settings.sfcNo);
                    JSONParameter.Add("ProductSn", scan_code);
                    JSONParameter.Add("DeviceCode", SystemConfigure.GetInstance.system_global_settings.device_code);

                    string json = JsonConvert.SerializeObject(JSONParameter, Formatting.Indented).ToString();

                    streamWriter.Write(json);
                    streamWriter.Flush();
                    streamWriter.Close();
                }

                var response = (HttpWebResponse)request.GetResponse();
                using (var streamReader = new StreamReader(response.GetResponseStream()))
                {
                    var result = streamReader.ReadToEnd();
                    s_post_received = result.ToString();
                }

                //解析反馈结果
                JObject JSONResult = JsonConvert.DeserializeObject<JObject>(s_post_received);

                if (JSONResult["Result"].ToString().Trim() == "True")
                {
                    //success
                }
                else
                {
                    //fail
                    results = false;
                }
            }
            catch (Exception ex)
            {
                results = false;
                MessageBox.Show(ex.Message);
            }

            return results;
        }
    }
}
