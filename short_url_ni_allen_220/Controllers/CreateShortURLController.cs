using Newtonsoft.Json.Linq;
using short_url_ni_allen_220.Functions;
using short_url_ni_allen_220.Modules;
using System;
using System.Data;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace short_url_ni_allen_220.Controllers
{
    public class CreateShortURLController : ApiController
    {
        public async Task<IHttpActionResult> Post([FromBody] JObject value)
        {
            MdlDBObject2 dbObjectInstance = new MdlDBObject2();
            ShortCodeFunction shortCodeFunction = new ShortCodeFunction(dbObjectInstance);

            string original_url = (string)value["original_url"];

            original_url = original_url.Trim().Replace("'", "!?1?!");

            if (!Uri.TryCreate(original_url, UriKind.Absolute, out var u) || (u.Scheme != Uri.UriSchemeHttp && u.Scheme != Uri.UriSchemeHttps))
                return BadRequest("Error: Only http/https URLs are allowed.");

            string select_original_url = $"SELECT OriginalUrl, ShortCode FROM shorturls WHERE OriginalUrl = '{original_url}' LIMIT 1";
            DataTable dt_original_url;

            try
            {
                DataSet ds_original_url = dbObjectInstance.GetDataSet(select_original_url);
                dt_original_url = ds_original_url.Tables[0];

            }
            catch
            {
                //return "Error: retrieving the original URL.";
                return ResponseMessage(new HttpResponseMessage(HttpStatusCode.InternalServerError)
                {
                    Content = new StringContent("Error: retrieving the original URL.")
                });
            }

            if (dt_original_url.Rows.Count > 0)
            {
                string existing_short_code = dt_original_url.Rows[0]["ShortCode"].ToString();
                return ResponseMessage(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent($"https://localhost:44344/api/GetShortURL?short_code={existing_short_code}", System.Text.Encoding.UTF8, "text/plain")
                });
            }
            else
            {
                string short_code = await shortCodeFunction.CreateShortCode(original_url);

                string insert_url = $"INSERT INTO shorturls (OriginalUrl, ShortCode, CreatedAt, ClickCount) VALUES ('{original_url}', '{short_code}', NOW(), 0)";

                if (!dbObjectInstance.Execute(insert_url))
                {
                    //return "Error: Cannot insert new url";

                    return ResponseMessage(new HttpResponseMessage(HttpStatusCode.BadGateway)
                    {
                        Content = new StringContent("Error: Cannot insert new url")
                    });
                }

                return ResponseMessage(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent($"https://localhost:44344/api/GetShortURL?short_code={short_code}", System.Text.Encoding.UTF8, "text/plain")
                });
            }
        }
    }
}
