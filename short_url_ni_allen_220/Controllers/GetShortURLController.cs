using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using short_url_ni_allen_220.Modules;
using System;
using System.Data;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;

namespace short_url_ni_allen_220.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GetShortURLController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get([FromQuery] string short_code)
        {
            if (string.IsNullOrEmpty(short_code))
            {
                return BadRequest("Error: Short code is required.");
            }

            // short_code is an 8-char GUID prefix: hex digits only
            if (!Regex.IsMatch(short_code, @"^[0-9a-fA-F\-]{1,20}$"))
                return BadRequest("Error: Invalid short code.");

            MdlDBObject2 dbObjectInstance = new MdlDBObject2();

            string query_url = $"SELECT Id, OriginalUrl FROM shorturls WHERE ShortCode = '{short_code}' LIMIT 1";
            DataTable dt_query;

            try
            {
                DataSet ds_query = dbObjectInstance.GetDataSet(query_url);
                dt_query = ds_query.Tables[0];
            }
            catch
            {
                return StatusCode((int)HttpStatusCode.InternalServerError, "Error: retrieving the original URL.");
            }

            if (dt_query.Rows.Count > 0)
            {
                int id = Convert.ToInt32(dt_query.Rows[0]["Id"]);
                string update_ClickCount = $"UPDATE shorturls SET ClickCount = ClickCount + 1 WHERE Id = {id};";

                string forwardedFor = Request.Headers["X-Forwarded-For"].FirstOrDefault();
                string rawIp = !string.IsNullOrWhiteSpace(forwardedFor)
                    ? forwardedFor.Split(',')[0].Trim()
                    : HttpContext.Connection.RemoteIpAddress?.ToString();

                string ip = IPAddress.TryParse(rawIp, out var parsed) ? parsed.ToString() : "unknown";

                string add_log = $"INSERT INTO url_used (url_id, ip, date_used) VALUES ({id}, '{ip}', NOW());";

                MySqlTransaction transaction = dbObjectInstance.BeginTransaction();

                if (!dbObjectInstance.ExecuteTransaction(update_ClickCount + add_log, transaction))
                {
                    dbObjectInstance.RollbackTransaction(transaction);
                    return BadRequest("Error: updating click count and logging usage.");
                }

                dbObjectInstance.CommitTransaction(transaction);
                string originalUrl = (string)dt_query.Rows[0]["OriginalUrl"];

                originalUrl = originalUrl.Trim().Replace("!?1?!", "'");

                // Only redirect to http/https targets
                if (!Uri.TryCreate(originalUrl, UriKind.Absolute, out Uri target) ||
                    (target.Scheme != Uri.UriSchemeHttp && target.Scheme != Uri.UriSchemeHttps))
                {
                    return BadRequest("Error: Invalid destination URL.");
                }

                return Redirect(target.ToString());
            }
            else
            {
                return BadRequest("Error: Short code not found.");
            }
        }
    }
}
