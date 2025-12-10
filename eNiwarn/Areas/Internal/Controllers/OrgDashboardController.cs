using eNiwarn.Domain.Entities.User;
using eNiwarn.Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using eNiwarn.Domain.Entities.PP;
using eNiwarn.Infrastructure.Interface.Internal;
using eNiwarn.Domain.Entities.Common;
using Microsoft.Exchange.WebServices.Data;
using NuGet.Packaging.Signing;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using eNiwarn.Controllers;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using eNiwarn.Domain.Entities.Internal;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.ComponentModel;
using System.ComponentModel;
using System.Data;
using OfficeOpenXml;
using LicenseContext = OfficeOpenXml.LicenseContext;
namespace eNiwarn.Areas.Internal.Controllers
{
    public class OrgDashboardController : InternalBaseController
    {
        private readonly IUnitOfinternal _internal;
        private readonly IUnitOfWork _unitOfWork;

        const string SessionUserID = "_UserID";

        public OrgDashboardController(IUnitOfinternal iunternal, IUnitOfWork unitOfWork)
        {
            _internal = iunternal;
            _unitOfWork = unitOfWork;
        }

        public async Task<IActionResult> Index(int ApplicationPurposeCode, string FromDateOrgDashboard, string ToDateOrgDashboard, eNiwarn.Domain.Entities.Internal.OrgDashBoardCount office)
        {
            try
            {
                DateTime FromDate = DateTime.Now;
                DateTime ToDate = DateTime.Now;

                int year = DateTime.Now.Year;
                DateTime firstDay = new DateTime(2024, 10, 30); //new DateTime(year, 1, 1);
                FromDate = (FromDateOrgDashboard == null) ? firstDay : Convert.ToDateTime(FromDateOrgDashboard);
                ToDate = (ToDateOrgDashboard == null) ? DateTime.Now : Convert.ToDateTime(ToDateOrgDashboard);

                string FDate = FromDate.ToString("yyyy-MM-dd 00:00:00");
                string TDtae = ToDate.ToString("yyyy-MM-dd 23:59:59");

                ViewBag.FromDateData = FromDate.ToString("dd/MM/yyyy");
                ViewBag.ToDateData = ToDate.ToString("dd/MM/yyyy");
                await GetAllTypeOfOffice();
                await GetAllAppTypeName();
                await GetAllState();
                await GetAllDistrictForRegion(office.StateCode == null ? 0 : office.StateCode, "GWRE");
                await GetAllSubDistrictBlocksForRegion(office.StateCode == null ? 0 : office.StateCode, office.DistrictCode == null ? 0 : office.DistrictCode);
                //ValidateUser();
                Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
                var resultD = await _internal.orgDashboard.SP_IN_Org_Dashboard_Count(ApplicationPurposeCode, FDate, TDtae, office.OfficeID, office.ApplicationTypeCode, office.StateCode, office.DistrictCode, office.BlockCode);

                ViewBag.OrgDashboard_Count = resultD.Item1;
                return View();
            }
            catch (Exception ex)
            {
                return View();
            }

        }

        [HttpPost]
        //public async Task<IActionResult> Index(string FromDateOrgDashboard, string ToDateOrgDashboard, int OfficeId, string TotalApplication, string TotalUnderProcess, string TotalNOCIssued, string TotalExempted, string TotalRejected, string INDApplication, string INDUnderProcess, string INDNOCIssued, string INDExempted, string INDRejected, string INFApplication, string INFUnderProcess, string INFNOCIssued, string INFExempted, string INFRejected, string MINApplication, string MINUnderProcess, string MINNOCIssued, string MINExempted, string MINRejected, string BWSApplication, string BWSUnderProcess, string BWSNOCIssued, string BWSExempted, string BWSRejected

        public async Task<IActionResult> IndexDetail(string FromDateOrgDashboard, string ToDateOrgDashboard, eNiwarn.Domain.Entities.Internal.OrgDashBoardCount office, int ApplicationTypeCode, int appStatus, int appRebate)
        {
            try
            {
                // int ApplicationTypeCode = 0;

                // TempData["TotalApplication"] = TotalApplication;
                //Int32 officeiD = 0;
                //if (office.OfficeID == 0)
                //{
                //    officeiD = Convert.ToInt32(HttpContext.Session.GetString("InternalUserOfficeId"));
                //}
                //else
                //{
                //    officeiD = office.OfficeID;
                //}
                var dataAll = await _internal.orgDashboard.SP_IN_Org_Dashboard_AllData1(FromDateOrgDashboard, ToDateOrgDashboard, office.OfficeID, ApplicationTypeCode, appStatus, appRebate);
                ViewBag.ReportAllApplication = dataAll.Item1;

                dataAll.Item1.ToList().Where(x => x.NocFilePath != null).ToList().ForEach(x => x.NocFilePath = Models.CheckFile.Encrypt(x.NocFilePath));
                if (appStatus == 100)
                {
                    dataAll.Item1
                        .ToList()
                        .ForEach(x =>
                        {
                            if (x.SelfComplianceNOCAPFolderPath != null)
                            {
                                x.SelfComplianceNOCAPFolderPath = Models.CheckFile.Encrypt(x.SelfComplianceNOCAPFolderPath);
                            }
                            if (x.NOCAP_NOC_Path != null)
                            {
                                x.NOCAP_NOC_Path = Models.CheckFile.Encrypt(x.NOCAP_NOC_Path);
                            }
                        });


                    //dataAll.Item1.ToList().Where(x => x.SelfComplianceNOCAPFolderPath != null).ToList().ForEach(x => x.SelfComplianceNOCAPFolderPath = Models.CheckFile.Encrypt(x.NocFilePath));
                    //dataAll.Item1.ToList().Where(x => x.NOCAP_NOC_Path != null).ToList().ForEach(x => x.NOCAP_NOC_Path = Models.CheckFile.Encrypt(x.NOCAP_NOC_Path));
                }


                return Json(dataAll.Item1);

            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
            }
            return View();
        }

        public async Task<IActionResult> ExemptedAppView(long ApplicationCode)
        {
            var datas = await _internal.evaluationStageDetailNew.sp_IN_ApplicationFinalSubmissionDetailForm(ApplicationCode, 0, 0);
            datas.Item1.iN_EvaluationOfficerActionDetailsS.Where(x => x.FilePath != null).ToList().ForEach(x => x.FilePath = Models.CheckFile.Encrypt(x.FilePath));
            datas.Item1.EOAttachment.Where(x => x.FilePath != null).ToList().ForEach(x => x.FilePath = Models.CheckFile.Encrypt(x.FilePath));

            ViewData["FinalSubmissionViewModelList"] = datas.Item1;
            return View(datas.Item1);
        }

        private async Task<string> ReportData(string FromDate, string ToDate, int officeId, int ApplicationTypeCode, int ApplicationStatus)
        {
            var resultD = await _internal.orgDashboard.SP_IN_Org_Dashboard_AllData(FromDate, ToDate, officeId, ApplicationTypeCode, ApplicationStatus);

            return "";
        }

        //public ActionResult ValidateUser()
        //{
        //    var data = HttpContext.Session.GetString("SessionInternalUser");
        //    if (!string.IsNullOrEmpty(data))
        //    {
        //        Int32 UserId = Convert.ToInt32(HttpContext.Session.GetString("InternalUserId"));
        //        if (UserId == null)
        //        {
        //            return RedirectToAction("Login_InternalUser", "Login", new { Areas = "" });
        //        }
        //        return View();
        //    }
        //    else
        //    {
        //        return RedirectToAction("Login_InternalUser", "Login", new { Areas = "" });
        //    }
        //}

        public async Task<ActionResult> GetAllTypeOfOffice()
        {
            var data = await _internal.orgDashboard.GetAllTypeOfOffice();
            ViewBag.AllTypeOfOffice = data.Item1;
            return Json(data);
        }

        public async Task<ActionResult> GetAllAppTypeName()
        {
            var data = await _unitOfWork.CommonRepository.GetAllApplicationTypes();
            ViewBag.AllAppTypeName = data;
            return Json(data);
        }
        private async Task<ActionResult> GetAllState()
        {
            var data = await _unitOfWork.CommonRepository.GetAllStates("Full");

            ViewBag.State = data;
            ViewBag.Disticts = null;
            ViewBag.SubDisticts = null;
            return Json(data);
        }
        public async Task<ActionResult> GetAllDistrictForRegion(int? stateCode, string Query)
        {
            var data = await _unitOfWork.CommonRepository.GetAllDistricts((int)stateCode, "GWRE");

            ViewBag.Disticts = data;
            ViewBag.SubDisticts = null;
            return Json(data);
        }
        public async Task<ActionResult> GetAllSubDistrictBlocksForRegion(int? stateCode, int? districtCode)
        {
            var data = await _unitOfWork.CommonRepository.GetAllSubDistrictBlocks((int)stateCode, (int)districtCode);

            ViewBag.SubDisticts = data;
            return Json(data);
        }
        public IActionResult ViewFile(string fileName)
        {
            try
            {
                string decryptedFileName = Models.CheckFile.Decrypt(fileName);
                if (System.IO.File.Exists(decryptedFileName))
                {
                    string contentType;
                    string extension = Path.GetExtension(decryptedFileName).ToLower();

                    switch (extension)
                    {
                        case ".pdf":
                            contentType = "application/pdf";
                            break;
                        case ".jpg":
                        case ".jpeg":
                            contentType = "image/jpeg";
                            break;
                        case ".png":
                            contentType = "image/png";
                            break;
                        case ".gif":
                            contentType = "image/gif";
                            break;
                        case ".xls":
                            contentType = "application/vnd.ms-excel";
                            break;
                        case ".xlsx":
                            contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                            break;
                        case ".csv":
                            contentType = "text/csv";
                            break;
                        default:
                            // If the extension is not recognized, return UnsupportedMediaType
                            return new UnsupportedMediaTypeResult();
                    }

                    return PhysicalFile(decryptedFileName, contentType);
                }
            }
            catch (Exception ex)
            {

                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
            }


            return NotFound();
        }
        public void GetStatusFilterData()
        {
            List<Domain.Entities.Common.CommonChar> CommonChar = new List<Domain.Entities.Common.CommonChar>
                {

                    new Domain.Entities.Common.CommonChar { Name = "UNDER PROCESS", Value = "UNDER_PROCESS"},
                    new Domain.Entities.Common.CommonChar { Name = "NOC ISSUED", Value = "NOC_ISSUED"},
                    new Domain.Entities.Common.CommonChar { Name = "REJECTED", Value = "REJECTED"},
                    new Domain.Entities.Common.CommonChar { Name = "QUERY RAISED", Value = "QUERY_RAISED"},
                    new Domain.Entities.Common.CommonChar { Name = "CHARGE VERIFICATION UNDER PROCESS", Value = "CHARGE_VERIFICATION_UNDER_PROCESS"},
                    new Domain.Entities.Common.CommonChar { Name = "CHARGE VERIFICATION COMPLETED", Value = "CHARGE_VERIFICATION_COMPLETED"},
                };
            ViewBag.StatusFilterData = CommonChar;
        }

        public void GetQuntumFilterData()
        {
            List<Domain.Entities.Common.CommonChar> CommonChar = new List<Domain.Entities.Common.CommonChar>
                {

                    new Domain.Entities.Common.CommonChar { Name = "[0-10] KLD", Value = "[0-10]"},
                    new Domain.Entities.Common.CommonChar { Name = "[11-100] KLD", Value = "[11-100]"},
                    new Domain.Entities.Common.CommonChar { Name = "[101-500] KLD", Value = "[101-500]"},
                    new Domain.Entities.Common.CommonChar { Name = "[501-1000] KLD", Value = "[501-1000]"},
                    new Domain.Entities.Common.CommonChar { Name = "[>1000] KLD", Value = "[>1000]"},
                };
            ViewBag.QuantumFilterData = CommonChar;
        }

        [HttpGet]
        [HttpPost]
        public async Task<IActionResult> PeriodWiseSummary(string Status_Search, int ApplicationType, string Quntum_KLD)
        {
            List<PendancyReport> ListOfData = new List<PendancyReport>();
            GetStatusFilterData();
            await GetAllAppTypeName();
            GetQuntumFilterData();
            try
            {
                if (Status_Search == null || Status_Search == "")
                {
                    Status_Search = "UNDER_PROCESS";
                }
                List<Domain.Entities.Common.CommonChar> CommonChar = new List<Domain.Entities.Common.CommonChar>
                {

                    new Domain.Entities.Common.CommonChar { Name = "Status_Search", Value = Status_Search},
                    new Domain.Entities.Common.CommonChar { Name = "ApplicationType", Value = ApplicationType.ToString()},
                    new Domain.Entities.Common.CommonChar { Name = "Quntum_KLD", Value = Quntum_KLD},
                };
                ViewData["Search_Filed"] = CommonChar;


                //ValidateUser();;
                var resultD = await _internal.orgDashboard.PeriodWiseSummary(Status_Search, ApplicationType, Quntum_KLD);
                if (resultD.Item2 == 0)
                {
                    TempData["Return_Error"] = resultD.Item3;
                }
                resultD.Item1 = resultD.Item1.OrderBy(x => x.RowNo).ToList();
                return View(resultD.Item1);
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View(ListOfData);

            }
        }

        [HttpGet]
        public async Task<IActionResult> PeriodwiseDetails(int OfficeId, string Status_Search, string ApplicationType, string Quntum_KLD, string WorkingDays)
        {
            List<OrgDashBoardAllData> ListOfData = new List<OrgDashBoardAllData>();
            try
            {
                var MOffice = await _internal.orgDashboard.GetAllTypeOfOffice();
                string OfficeName = "";
                if (OfficeId > 0)
                {
                    OfficeName = MOffice.Item1.Where(x => x.OfficeID == OfficeId).FirstOrDefault().OfficeName;
                }
                string ApplicationName = "";
                if (Convert.ToInt32(ApplicationType) > 0)
                {
                    var data = await _unitOfWork.CommonRepository.GetAllApplicationTypes();
                    ApplicationName = data.Where(x => x.AppTypeCode == Convert.ToInt32(ApplicationType)).FirstOrDefault().AppTypeDesc;
                }

                List<Domain.Entities.Common.CommonChar> CommonChar = new List<Domain.Entities.Common.CommonChar>
                {

                    new Domain.Entities.Common.CommonChar { Name = "Status_Search", Value = Status_Search},
                    new Domain.Entities.Common.CommonChar { Name = "ApplicationType", Value = ApplicationName},
                    new Domain.Entities.Common.CommonChar { Name = "Quntum_KLD", Value = Quntum_KLD},
                    new Domain.Entities.Common.CommonChar { Name = "OFFICE_NAME", Value = OfficeName},
                    new Domain.Entities.Common.CommonChar { Name = "WORKING_DAYS", Value = WorkingDays},
                };
                ViewData["Details_Filed"] = CommonChar;

                //ValidateUser();;
                var resultD = await _internal.orgDashboard.PeriodWiseDetails(OfficeId, Status_Search, Convert.ToInt32(ApplicationType), Quntum_KLD, WorkingDays);
                if (resultD.Item2 == 0)
                {
                    TempData["Return_Error"] = resultD.Item3;
                }
                resultD.Item1 = resultD.Item1.OrderBy(x => x.RowNo).ToList();
                return View(resultD.Item1);
            }
            catch (Exception ex)
            {
                TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
                return View(ListOfData);

            }
        }


        public async Task<IActionResult> ExportToExcel(string FromDateOrgDashboard, string ToDateOrgDashboard, eNiwarn.Domain.Entities.Internal.OrgDashBoardCount office, int ApplicationTypeCode, int appStatus, int appRebate)
        {
            var dataAll = await _internal.orgDashboard.SP_IN_Org_Dashboard_AllData1(FromDateOrgDashboard, ToDateOrgDashboard, office.OfficeID, ApplicationTypeCode, appStatus, appRebate);
            ViewBag.ReportAllApplication = dataAll.Item1;

            dataAll.Item1.ToList().Where(x => x.NocFilePath != null).ToList().ForEach(x => x.NocFilePath = Models.CheckFile.Encrypt(x.NocFilePath));
            if (appStatus == 100)
            {
                dataAll.Item1
                    .ToList()
                    .ForEach(x =>
                    {
                        if (x.SelfComplianceNOCAPFolderPath != null)
                        {
                            x.SelfComplianceNOCAPFolderPath = Models.CheckFile.Encrypt(x.SelfComplianceNOCAPFolderPath);
                        }
                        if (x.NOCAP_NOC_Path != null)
                        {
                            x.NOCAP_NOC_Path = Models.CheckFile.Encrypt(x.NOCAP_NOC_Path);
                        }
                    });
            }

            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            ExcelPackage pck = new ExcelPackage();

            ExcelWorksheet ws = pck.Workbook.Worksheets.Add("Report");

            ws.Cells["A1:R1"].Merge = true;
            ws.Cells["A1"].Value = "ORGANIZATION DASHBOARD";
            ws.Cells["A1"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
            ws.Cells["A1:R1"].Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
            ws.Cells["A1:R1"].Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
            ws.Cells["A1:R1"].Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
            ws.Cells["A1:R1"].Style.Font.Bold = true;

            ws.Cells["A2:R2"].Merge = true;
            ws.Cells["A2"].Value = "";
            ws.Cells["A2"].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
            ws.Cells["A2:R2"].Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
            ws.Cells["A2:R2"].Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
            ws.Cells["A2:R2"].Style.Font.Bold = true;

            ws.Cells["A3"].Value = "SR. No.";
            ws.Cells["B3"].Value = "App Code";
            ws.Cells["C3"].Value = "Office Name";
            ws.Cells["D3"].Value = "App Number";
            ws.Cells["E3"].Value = "App Date";
            ws.Cells["F3"].Value = "App Type";
            ws.Cells["G3"].Value = "App Purpose";
            ws.Cells["H3"].Value = "Project Name";
            ws.Cells["I3"].Value = "Quantum";
            ws.Cells["J3"].Value = "Area Type Category";
            ws.Cells["K3"].Value = "Current Stage";
            ws.Cells["L3"].Value = "Current User";
            ws.Cells["M3"].Value = "Current Date";
            ws.Cells["N3"].Value = "District";
            ws.Cells["O3"].Value = "Block";
            ws.Cells["P3"].Value = "Email";
            ws.Cells["Q3"].Value = "Mobile";
            ws.Cells["R3"].Value = "KLY";
            ws.Cells["A3:R3"].Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
            ws.Cells["A3:R3"].Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
            ws.Cells["A3:R3"].Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
            ws.Cells["A3:R3"].Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
            ws.Cells["A3:R3"].Style.Font.Bold = true;

            int rowStart = 4;
            int srNo = 1;
            foreach (var item in dataAll.Item1)
            {
                ws.Cells[$"A{rowStart}"].Value = srNo;
                ws.Cells[$"B{rowStart}"].Value = item.ApplicationCode;
                ws.Cells[$"C{rowStart}"].Value = item.SortOfficeName;
                ws.Cells[$"D{rowStart}"].Value = item.ApplicationNumber;
                ws.Cells[$"E{rowStart}"].Value = item.SubmittedDate;
                ws.Cells[$"E{rowStart}"].Style.Numberformat.Format = "dd-MM-yyyy";
                ws.Cells[$"F{rowStart}"].Value = item.AppTypeDesc;
                ws.Cells[$"G{rowStart}"].Value = item.AppPurposeDesc;
                ws.Cells[$"H{rowStart}"].Value = item.ProjectName;
                ws.Cells[$"I{rowStart}"].Value = item.QuantumKLD;
                ws.Cells[$"J{rowStart}"].Value = item.AreaTypeCatDesc;
                ws.Cells[$"K{rowStart}"].Value = item.StageName;
                ws.Cells[$"L{rowStart}"].Value = item.InternalToUserName;
                ws.Cells[$"M{rowStart}"].Value = item.ActionDate;
                ws.Cells[$"M{rowStart}"].Style.Numberformat.Format = "dd-MM-yyyy";
                ws.Cells[$"N{rowStart}"].Value = item.DistrictName;
                ws.Cells[$"O{rowStart}"].Value = item.BlockName;
                ws.Cells[$"P{rowStart}"].Value = item.Email;
                ws.Cells[$"Q{rowStart}"].Value = item.Mobile;
                ws.Cells[$"R{rowStart}"].Value = item.QuantumKLY;
                ws.Cells[$"A{rowStart}:R{rowStart}"].Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                ws.Cells[$"A{rowStart}:R{rowStart}"].Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                ws.Cells[$"A{rowStart}:R{rowStart}"].Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                ws.Cells[$"A{rowStart}:R{rowStart}"].Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                rowStart++;
                srNo++;
            }

            ws.Cells["A:AZ"].AutoFitColumns();

            var fileName = "ExcelReport.xlsx";
            var fileBytes = pck.GetAsByteArray();
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        [HttpPost]
        [HttpGet]
        public async Task<IActionResult> ApplicationForInternal(int ApplicationTypeId, string ProjectName, string ApplicationNumber, string FromDate, string ToDate, long ApplicationCode)
        {
            List<ApplicationBasicDetails> ListOfData = new List<ApplicationBasicDetails>();
            try
            {
                await GetAllAppTypeName();
                DateTime FDtae = Convert.ToDateTime(FromDate);
                DateTime TDate = Convert.ToDateTime(ToDate);
                if (ApplicationNumber!=null || ProjectName !=null || ApplicationCode!=0)
                {
                var result = await _internal.orgDashboard.GetApplicationForAdmin(ApplicationTypeId, ApplicationNumber, FDtae, TDate, ProjectName, ApplicationCode);
                if (result.Item2 == 1)
                {
                    result.Item1.Where(w => w.ApplicationCode != 0).ToList().ForEach(i => i.DecodeId = _unitOfWork.customIDataProtection.Decode(i.ApplicationCode.ToString()));
                    return View(result.Item1);
                }
                else
                {
                    return View(result.Item1);
                }
            }
                else
                {
                    //return View(new List<ListOfData>());
                    return View(ListOfData);

                }
            }
            catch (Exception)
            {
                return View(ListOfData);
            }
        }



		public async Task<IActionResult> NewDashboardDataInt()
		{
			eNiwarn.Domain.Entities.Internal.DashBoardSearchData objData = new DashBoardSearchData();
			//DateTime startDate = new DateTime(DateTime.Now.Year, 1, 1);
            DateTime startDate = new DateTime(2024, 10, 30);
            DateTime endDate = DateTime.Today;
			objData.FromDateOrgDashboard = startDate;
			objData.ToDateOrgDashboard = endDate;
			objData.OfficeId = null;
			objData.ApplicationStatusType = "NOC_App_SeacheBy_Office_And_Date";
			objData.PageType = "NOC";
			try
			{
				await GetAllTypeOfOffice();
				var result = await _internal.orgDashboard.GetCountForDashboard(objData, objData.ApplicationStatusType);
				if (result.Item2 == 1)
				{
					objData = result.Item1;
				}
				return View(objData);
			}
			catch (Exception ex)
			{
				return View(objData);
			}

		}
		[HttpPost]
		public async Task<IActionResult> NewDashboardDataInt(eNiwarn.Domain.Entities.Internal.DashBoardSearchData objData)
		{
			try
			{
				await GetAllTypeOfOffice();
				var result = await _internal.orgDashboard.GetCountForDashboard(objData, objData.ApplicationStatusType);
				if (result.Item2 == 1)
				{
					objData = result.Item1;
				}
				return View(objData);


			}
			catch (Exception ex)
			{
				return View(objData);
			}
		}

		//[HttpPost]
		public async Task<IActionResult> DashboardNOCFilerDetailInt(int OfficeId, DateTime FromDateOrgDashboard, DateTime ToDateOrgDashboard, int AppTypeCode, string ApplicationStatusType, string Query)
		{
			eNiwarn.Domain.Entities.Internal.DashBoardSearchData objSD = new DashBoardSearchData();
			objSD.OfficeId = OfficeId;
			objSD.FromDateOrgDashboard = FromDateOrgDashboard;
			objSD.ToDateOrgDashboard = ToDateOrgDashboard;
			objSD.AppTypeCode = AppTypeCode;
			objSD.ApplicationStatusType = ApplicationStatusType;
			string QueryType = "NOC_App_Filert";
			if (Query == "NOC")
			{
				objSD.PageType = "NOC";
				QueryType = "NOC_App_Filert";
			}
			if (Query == "EXEMPTION")
			{
				objSD.PageType = "EXEMPTION";
				QueryType = "Exemption_App_Filert";
			}
			if (Query == "CHARGE_VERIFICATION")
			{
				objSD.PageType = "CHARGE_VERIFICATION";
				QueryType = "NOCAP_ChargeVerification_Filert";
			}
			try
			{
				await GetAllTypeOfOffice();
				await GetAllAppTypeName();
				var dataAll = await _internal.orgDashboard.GetDashboardFilerDetail(OfficeId, FromDateOrgDashboard, ToDateOrgDashboard, AppTypeCode, ApplicationStatusType, QueryType);
				if (dataAll.Item2 == 0)
				{
					TempData["Return_Error"] = dataAll.Item3;
				}
				objSD.ListOfFilterData = dataAll.Item1;
				return View(objSD);
			}
			catch (Exception ex)
			{
				TempData["Return_Error"] = ex.Message + " " + ex.InnerException?.ToString();
			}
			return View(objSD);
		}

	}
}
