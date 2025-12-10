using eNiwarn.Controllers;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Infrastructure.Interface;
using eNiwarn.Infrastructure.Interface.Internal;
using eNiwarn.Infrastructure.Interface.PP;
using eNiwarn.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Text;
using System.Xml;
namespace eNiwarn.Areas.External.Controllers
{
	public class PaymentController : BaseController
    {
		private readonly IOptions<OnlinePaymentKeys> _onlinePaymentKeys;


		private readonly IUnitOfWork _unitOfWork;
		private readonly IPpUnitOfWork _ppUnitOfWork;

		public PaymentController(IUnitOfWork unitOfWork, IPpUnitOfWork ppUnitOfWork, IOptions<OnlinePaymentKeys> onlinePaymentKeys)
		{
			_unitOfWork = unitOfWork;
			_ppUnitOfWork = ppUnitOfWork;


			_onlinePaymentKeys = onlinePaymentKeys;

		}
		[HttpGet]
		public async Task<IActionResult> Index(string ApplicationCode, long InvoiceId, string PaymentDetail, bool PaymentMode)
		{
			try
			{

				decimal dec_totalAmount = 0m; bool amountFlage = true; int int_Transactions = 0;
				ApplicationInvoiceMaster entity = new ApplicationInvoiceMaster();

				var userID = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(HttpContext.Session.GetString("_UserID")));

				entity.PartialPayments = JsonConvert.DeserializeObject<List<PartialPayment>>(PaymentDetail);
				long lng_AppCode = Convert.ToInt64(_unitOfWork.customIDataProtection.Encode(ApplicationCode));

				var getDataAppBasic = await _ppUnitOfWork.applicationBasicDetails.GetApplicationBasicDetails(lng_AppCode, Convert.ToInt64(userID));
				eNiwarn.Domain.Entities.Payment.OnlinePayment obj_OnlinePayment = new Domain.Entities.Payment.OnlinePayment();
				obj_OnlinePayment.ApplicationCode = lng_AppCode;
				obj_OnlinePayment.InvoiceId = Convert.ToInt64(InvoiceId);
				if (PaymentMode == false)
				{
					obj_OnlinePayment.PaymentMethodMode = EnumComman.PaymentMethodMode.OnLine;
				}
				else
				{
					obj_OnlinePayment.PaymentMethodMode = EnumComman.PaymentMethodMode.OffLine;
				}
				// obj_OnlinePayment.Transactions = entity.PartialPayments.Where(x => x.IsPaymentComplete == true).Count();
				//obj_OnlinePayment.TotalAmount = Convert.ToDecimal(entity.PartialPayments.Where(x => x.IsPaymentComplete == true).Sum(x => x.Amount));
				obj_OnlinePayment.PaidAmount = Utility.Round(Convert.ToDecimal(entity.PartialPayments.Where(x => x.IsPaymentComplete == true).Sum(x => x.Amount)));
				obj_OnlinePayment.CreatedBy = Convert.ToInt64(userID);
				eNiwarn.Domain.Entities.Payment.OnlinePaymentDetails obj_OnlinePaymentDetails = null;
				List<eNiwarn.Domain.Entities.Payment.OnlinePaymentDetails> list_OnlinePaymentDetails = new List<Domain.Entities.Payment.OnlinePaymentDetails>();
				foreach (var item in entity.PartialPayments)
				{
					if (item.IsPaymentComplete)
					{
						if (item.Amount > 0)
						{
							// amountFlage = false;
							//break;

							obj_OnlinePaymentDetails = new Domain.Entities.Payment.OnlinePaymentDetails();
							obj_OnlinePaymentDetails.Amount = Convert.ToDecimal(item.Amount);
							obj_OnlinePaymentDetails.PaymentTypeCode = Convert.ToInt32(item.PaymentHeadCode);
							list_OnlinePaymentDetails.Add(obj_OnlinePaymentDetails);
							dec_totalAmount += Convert.ToDecimal(item.Amount);
							int_Transactions++;
						}
					}
				}
				obj_OnlinePayment.Transactions = int_Transactions;

				if (amountFlage)
				{
					obj_OnlinePayment.TotalAmount = dec_totalAmount;
					var data = await _ppUnitOfWork.onlinePayment.Add(obj_OnlinePayment, list_OnlinePaymentDetails);//ADD PAYMENT

					if (data.Item2 != "")
					{
						obj_OnlinePayment.MerchantBatchCode = data.Item2;
						var PaymentHeads = await _unitOfWork.CommonRepository.GetAllPaymentHeads("SELECT_LIST_DATA");
						string xml = Utility.CreateXMLForApplication(getDataAppBasic.Item1, obj_OnlinePayment, list_OnlinePaymentDetails, PaymentHeads.ToList(), _onlinePaymentKeys);

						// obj_OnlinePayment.OnlinePaymentXMLSent = xml;
						// data = await _ppUnitOfWork.onlinePayment.SetSentXML(obj_OnlinePayment);

						//var data2 = await _ppUnitOfWork.onlinePayment.Populate(data.Item2);
						XmlDocument xmlDoc = new XmlDocument();
						xmlDoc.LoadXml(xml);
						foreach (XmlNode node in xmlDoc)
						{
							if (node.NodeType == XmlNodeType.XmlDeclaration)
							{
								xmlDoc.RemoveChild(node);
							}
						}

						xmlDoc = Utility.SignedXml(xmlDoc, _onlinePaymentKeys);
						obj_OnlinePayment.OnlinePaymentXMLSent = xmlDoc.OuterXml;
						data = await _ppUnitOfWork.onlinePayment.SetSentXML(obj_OnlinePayment);

						StringBuilder htmlContent = Utility.ReadyToSendXml(xmlDoc, _onlinePaymentKeys);

						if (!string.IsNullOrEmpty(htmlContent.ToString()))
						{
							return Content(htmlContent.ToString(), "text/html");
						}
					}
					else
					{
						return BadRequest("Failed to Add Payment.");
					}
				}
				else
				{
					return BadRequest("Amount should be greater than -1.");
				}
				return BadRequest("Failed to generate the HTML content.");
				// return View();
			}
			catch (Exception ex)
			{
				return BadRequest(ex.Message);
			}
		}

		// GET: PaymentController/Details/5
		public ActionResult Details(int id)
		{
			return View();
		}

		// GET: PaymentController/Create
		public ActionResult Create()
		{
			return View();
		}

		// POST: PaymentController/Create
		[HttpPost]
		[ValidateAntiForgeryToken]
		public ActionResult Create(IFormCollection collection)
		{
			try
			{
				return RedirectToAction(nameof(Index));
			}
			catch
			{
				return View();
			}
		}

		// GET: PaymentController/Edit/5
		public ActionResult Edit(int id)
		{
			return View();
		}

		// POST: PaymentController/Edit/5
		[HttpPost]
		[ValidateAntiForgeryToken]
		public ActionResult Edit(int id, IFormCollection collection)
		{
			try
			{
				return RedirectToAction(nameof(Index));
			}
			catch
			{
				return View();
			}
		}

		// GET: PaymentController/Delete/5
		public ActionResult Delete(int id)
		{
			return View();
		}

		// POST: PaymentController/Delete/5
		[HttpPost]
		[ValidateAntiForgeryToken]
		public ActionResult Delete(int id, IFormCollection collection)
		{
			try
			{
				return RedirectToAction(nameof(Index));
			}
			catch
			{
				return View();
			}
		}
	}
}
