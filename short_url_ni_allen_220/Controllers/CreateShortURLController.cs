using Microsoft.AspNetCore.Mvc;
using short_url_ni_allen_220.Functions;
using short_url_ni_allen_220.Modules;
using System;
using System.Data;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace short_url_ni_allen_220.Controllers
{
    public class CreateShortUrlRequest
    {
        public string original_url { get; set; }
    }

    [ApiController]
    [Route("api/[controller]")]
    public class CreateShortURLController : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CreateShortUrlRequest value)
        {
            if (value == null || string.IsNullOrWhiteSpace(value.original_url))
            {
                return BadRequest("Error: original_url is required.");
            }

            MdlDBObject2 dbObjectInstance = new MdlDBObject2();
            ShortCodeFunction shortCodeFunction = new ShortCodeFunction(dbObjectInstance);

            string original_url = value.original_url.Trim().Replace("'", "!?1?!");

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
                return StatusCode((int)HttpStatusCode.InternalServerError, "Error: retrieving the original URL.");
            }

            if (dt_original_url.Rows.Count > 0)
            {
                string existing_short_code = dt_original_url.Rows[0]["ShortCode"].ToString();
                return Content($"{mdlVarConst.BaseShortUrl}{existing_short_code}", "text/plain", Encoding.UTF8);
            }
            else
            {
                string short_code = await shortCodeFunction.CreateShortCode(original_url);

                string insert_url = $"INSERT INTO shorturls (OriginalUrl, ShortCode, CreatedAt, ClickCount) VALUES ('{original_url}', '{short_code}', NOW(), 0)";

                if (!dbObjectInstance.Execute(insert_url))
                {
                    return StatusCode((int)HttpStatusCode.BadGateway, "Error: Cannot insert new url");
                }

                return Content($"{mdlVarConst.BaseShortUrl}{short_code}", "text/plain", Encoding.UTF8);
            }
        }
    }
}
