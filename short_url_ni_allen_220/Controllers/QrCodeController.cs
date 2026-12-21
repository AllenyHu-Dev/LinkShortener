using Microsoft.AspNetCore.Mvc;
using QRCoder;
using System;
using System.Text.RegularExpressions;

namespace short_url_ni_allen_220.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class QrCodeController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get([FromQuery] string url, [FromQuery] bool download = false, [FromQuery] string filename = null)
        {
            if (string.IsNullOrWhiteSpace(url) || url.Length > 2048)
            {
                return BadRequest("Error: A valid URL is required.");
            }

            if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) ||
                (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            {
                return BadRequest("Error: Only http/https URLs are allowed.");
            }

            using (var qrGenerator = new QRCodeGenerator())
            using (var qrCodeData = qrGenerator.CreateQrCode(uri.ToString(), QRCodeGenerator.ECCLevel.Q))
            using (var qrCode = new PngByteQRCode(qrCodeData))
            {
                byte[] pngBytes = qrCode.GetGraphic(20);

                if (download)
                {
                    string safeName = string.IsNullOrWhiteSpace(filename)
                        ? "short-url-qr"
                        : Regex.Replace(filename, @"[^a-zA-Z0-9_\-]", "");

                    if (string.IsNullOrEmpty(safeName))
                    {
                        safeName = "short-url-qr";
                    }

                    return File(pngBytes, "image/png", $"{safeName}.png");
                }

                return File(pngBytes, "image/png");
            }
        }
    }
}
