using Microsoft.AspNetCore.Mvc;
using QRCoder;
using System.Drawing;
using System.Web;

namespace eNiwarn.Controllers
{
    public class DownloadFileController : Controller
    {
        [System.Web.Mvc.AllowAnonymous]
        public IActionResult GenerateFile(string filepath)
        {
            try
            {

                string start = HttpContext.Request.QueryString.Value;
                start = start.Replace("?FilePath=", "");

                if (start != "" || start != null)
                {
                    string decryptedFileName = Models.CheckFile.Decrypt(start);
                    // Assuming decryptedFileName is the correct file path after decryption
                    if (System.IO.File.Exists(decryptedFileName))
                    {
                        return PhysicalFile(decryptedFileName, "application/pdf");
                    }
                    else
                    {
                        return NotFound();
                    }
                }
                else
                {
                    return NotFound();
                }
            }
            catch (Exception ex)
            {
                return NotFound();
            }
        }

    }
}
