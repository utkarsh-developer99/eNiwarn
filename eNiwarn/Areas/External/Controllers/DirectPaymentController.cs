using eNiwarn.Infrastructure.Interface.PP;
using eNiwarn.Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using eNiwarn.Domain.Entities.Payment;
using Microsoft.Extensions.Options;
using System.Text.RegularExpressions;
using System.Text;
using iText.Layout;
using System.Net.Http.Headers;
using System.Text.Json;
using eNiwarn.Models;
//using static System.Runtime.InteropServices.JavaScript.JSType;

namespace eNiwarn.Areas.External.Controllers
{
	public class DirectPaymentController : eNiwarn.Controllers.BaseController
	{
		private readonly IOptions<NOCAPAPI> _NOCAPAPIKeys;

		private readonly IPpUnitOfWork _ppUnitOfWork;

		private readonly IUnitOfWork _unitOfWork;
		public DirectPaymentController(IUnitOfWork unitOfWork, IPpUnitOfWork ppUnitOfWork, IOptions<NOCAPAPI> NOCAPAPIKeys)
		{

			_ppUnitOfWork = ppUnitOfWork;
			_unitOfWork = unitOfWork;
			_NOCAPAPIKeys = NOCAPAPIKeys;

		}
		public async Task<IActionResult> Index()
		{

			//var obj_TransactionDetails = await Utility.GetDuplicateTransactionByNumber(_NOCAPAPIKeys, "1711220015621");// "2201250027543");
			//if (obj_TransactionDetails.Item2==1)
			//{
			//    int a = 90;
			//}

			var AppNoList = await _ppUnitOfWork.applicationBasicDetails.GetApplicationNumberListByUserID(Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID"))));
			ViewBag.AllApplicationNumber = AppNoList.Item1;
			ViewBag.SuccessMessage = "";
			ViewBag.ErrorMessage = "";
			eNiwarn.Domain.Entities.Payment.DirectPaymentViewModel DirectPaymentViewModel = await GetDirectPaymentViewModel();

			return View("DirectPayment", DirectPaymentViewModel);
		}

		public IActionResult DownloadFile(string fileName)
		{
			string[] arr = fileName.Split(",");
			var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
			var folderpath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, "DirectPaymentAttachment");
			string filePath = Path.Combine(folderpath, arr[0]);

			if (System.IO.File.Exists(filePath))
			{
				var fileBytes = System.IO.File.ReadAllBytes(filePath);
				var fileExtension = Path.GetExtension(filePath);
				var mimeType = "application/pdf"; // Default MIME type, you can change this based on the file extension
												  // Use arr[1] as the downloaded file name
				var downloadFileName = arr[1];
				return File(fileBytes, mimeType, downloadFileName);
			}
			else
			{
				return NotFound(); // Return 404 if file doesn't exist
			}
		}
		[HttpPost]
		public async Task<ActionResult> Add(DirectPaymentViewModel model)
		{
			try
			{
				var obj_TransactionDetails = await Utility.GetDuplicateTransactionByNumber(_NOCAPAPIKeys, model.DirectPayment.TransactionRefNo);
				if (obj_TransactionDetails.Item2 == 1 && obj_TransactionDetails.Item1.TransactionDate == null)
				{
					var userID = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));
					model.DirectPayment.CreatedBy = userID;

					if (ModelState.IsValid)
					{
						if (model.DirectPayment.ExternalFile == null || model.DirectPayment.ExternalFile.Length == 0)
						{
							ModelState.AddModelError("ExternalFile", "Please upload a file.");
							return View(model);
						}
						var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
						string filename;
						string filePath1;
						string encryptedPath;
						Boolean isFileType = false;
						isFileType = IsPdfFile(model.DirectPayment);
						if (isFileType == true)
						{
							if (model.DirectPayment.ExternalFile.FileName != "" && model.DirectPayment.ExternalFile.FileName != null && model.DirectPayment.ExternalFile.Length > 0)
							{
								var folderpath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, "DirectPaymentAttachment");
								if (!Directory.Exists(folderpath))
								{
									Directory.CreateDirectory(folderpath);
								}
								filename = Regex.Replace(model.DirectPayment.TransactionRefNo.ToString(), "[^a-zA-Z0-9]", "");
								model.DirectPayment.InternalFileName = filename;
								filePath1 = Path.Combine(folderpath, filename);
								encryptedPath = Models.CheckFile.Encrypt(filePath1);
								if (System.IO.File.Exists(filePath1))
								{

									System.IO.File.Delete(filePath1);
								}
								using (var stream = new FileStream(filePath1, FileMode.Create))
								{
									model.DirectPayment.ExternalFile.CopyTo(stream);
								}
								var (result, message) = await _ppUnitOfWork.directPayment.Add(model.DirectPayment);

								if (result > 0)
								{
									@TempData["ReturnValue"] = result;
									// Success - maybe you want to clear model?
									ModelState.Clear();
									//  model = new DirectPaymentExt(); // Reset model if needed
									ViewBag.SuccessMessage = "Payment added successfully.";
								}
								else
								{
									ViewBag.ErrorMessage = "Payment added not successfully.";
								}

							}
						}
						else
						{
							ModelState.AddModelError("ExternalFile", "Only PDF files with .pdf extension are allowed.");
							return View("DirectPayment");
						}
					}
				}
				else
					ViewBag.ErrorMessage = "API Failed.";
				return View("DirectPayment", await GetDirectPaymentViewModel());
			}
			catch (Exception ex)
			{
				return View("DirectPayment");
			}
			finally
			{
				var AppNoList = await _ppUnitOfWork.applicationBasicDetails.GetApplicationNumberListByUserID(Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID"))));
				ViewBag.AllApplicationNumber = AppNoList.Item1;
			}
		}
		private async Task<DirectPaymentViewModel> GetDirectPaymentViewModel()
		{
			var directPaymentReqlist = await _ppUnitOfWork.directPayment.GetListForToUserID(Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID"))));
			var viewModel = new DirectPaymentViewModel
			{
				DirectPayment = new DirectPayment(), // empty object if you need form
				DirectPaymentList = directPaymentReqlist.Item1
			};
			return viewModel;
		}
		private bool IsPdfFile(eNiwarn.Domain.Entities.Payment.DirectPayment filePath)
		{
			try
			{
				if (filePath.ExternalFile.FileName != "" && filePath.ExternalFile.FileName != null)
				{
					//  String fileExtension = System.IO.Path.GetExtension(filePath.ExternalFile.FileName).ToLower();
					System.IO.BinaryReader br = new System.IO.BinaryReader(filePath.ExternalFile.OpenReadStream());
					string fileclass = "";
					byte[] buffer;
					buffer = br.ReadBytes(5);
					var enc = new ASCIIEncoding();
					var header = enc.GetString(buffer);
					if (header.Trim() == "%PDF" || header.Trim() == "%PDF-")
					{
						return true;
					}
					return false;
				}
				return false;
			}
			catch (Exception)
			{
				return false;
			}
		}
		public IActionResult ViewFile(string fileName, string externalFileName)
		{

			fileName = Models.CheckFile.Decrypt(fileName);
			if (System.IO.File.Exists(fileName))
			{
				return PhysicalFile(fileName, "application/pdf", externalFileName);
			}
			return NotFound();
		}

	}
}
