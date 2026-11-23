using MySql.Data.MySqlClient;
using short_url_ni_allen_220.Modules;
using System;
using System.Data;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace short_url_ni_allen_220.Controllers
{
    public class GetShortURLController : ApiController
    {
        public async Task<IHttpActionResult> Get(string short_code)
        {
            MdlDBObject2 dbObjectInstance = new MdlDBObject2();

            // short_code is an 8-char GUID prefix: hex digits only
            if (!Regex.IsMatch(short_code ?? "", @"^[0-9a-fA-F\-]{1,20}$"))
                return BadRequest("Error: Invalid short code.");

            if (string.IsNullOrEmpty(short_code))
            {
                return ResponseMessage(new HttpResponseMessage(HttpStatusCode.BadRequest)
                {
                    Content = new StringContent("Error: Short code is required.")
                });
            }

            string query_url = $"SELECT Id, OriginalUrl FROM shorturls WHERE ShortCode = '{short_code}' LIMIT 1";
            DataTable dt_query;

            try
            {
                DataSet ds_query = dbObjectInstance.GetDataSet(query_url);
                dt_query = ds_query.Tables[0];
            }
            catch
            {
                //return "Error: retrieving the original URL.";

                return ResponseMessage(new HttpResponseMessage(HttpStatusCode.InternalServerError)
                {
                    Content = new StringContent("Error: retrieving the original URL.")
                });
            }
            
            if (dt_query.Rows.Count > 0)
            {
                int id = Convert.ToInt32(dt_query.Rows[0]["Id"]);
                string update_ClickCount = $"UPDATE shorturls SET ClickCount = ClickCount + 1 WHERE Id = {id};";

                string ip = HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];

                // IP: parse it, then use the normalized string
                if (!System.Net.IPAddress.TryParse(ip, out var parsed)) ip = "unknown";
                else ip = parsed.ToString();

                if (string.IsNullOrEmpty(ip))
                {
                    ip = HttpContext.Current.Request.UserHostAddress;
                }
                else
                {
                    // X-Forwarded-For can be a comma-separated list, take the first one
                    ip = ip.Split(',')[0].Trim();
                }
                string add_log = $"INSERT INTO url_used (url_id, ip, date_used) VALUES ({id}, '{ip}', NOW());";

                MySqlTransaction transaction = dbObjectInstance.BeginTransaction();

                if (!dbObjectInstance.ExecuteTransaction(update_ClickCount + add_log, transaction))
                {
                    dbObjectInstance.RollbackTransaction(transaction);
                    //return "Error updating click count and logging usage.";

                    return ResponseMessage(new HttpResponseMessage(HttpStatusCode.BadRequest)
                    {
                        Content = new StringContent("Error: updating click count and logging usage.")
                    });
                }

                dbObjectInstance.CommitTransaction(transaction);
                string originalUrl = (string)dt_query.Rows[0]["OriginalUrl"];

                originalUrl = originalUrl.Trim().Replace("!?1?!", "'");

                // Only redirect to http/https targets
                if (!Uri.TryCreate(originalUrl, UriKind.Absolute, out Uri target) ||
                    (target.Scheme != Uri.UriSchemeHttp && target.Scheme != Uri.UriSchemeHttps))
                {
                    return ResponseMessage(new HttpResponseMessage(HttpStatusCode.BadRequest)
                    {
                        Content = new StringContent("Error: Invalid destination URL.")
                    });
                }

                return Redirect(target);   // sends 302 + Location header
            }
            else
            {
                //return "Short code not found.";

                return ResponseMessage(new HttpResponseMessage(HttpStatusCode.BadRequest)
                {
                    Content = new StringContent("Error: Short code not found.")
                });
            }
        }
    }
}