using eNiwarn.Domain.Entities.Company;
using eNiwarn.Domain.Entities.PP;
using Microsoft.AspNetCore.Mvc;
using eNiwarn.Infrastructure.Data.DataAccess;
using eNiwarn.Infrastructure.Interface;
using eNiwarn.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Reflection.Emit;
using static eNiwarn.Areas.External.Controllers.AppBasicDetailsController;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Text;
using eNiwarn.Domain.Entities.Common;
using Newtonsoft.Json;
using Microsoft.Extensions.Options;
using Microsoft.Exchange.WebServices.Data;

namespace eNiwarn.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ICompanyCategoryRepository companyCategoryRepository;
        private readonly IWebHostEnvironment _environment;

        public HomeController(ILogger<HomeController> logger, ICompanyCategoryRepository companyCategoryRepository, IWebHostEnvironment environment)
        {
            _logger = logger;
            this.companyCategoryRepository = companyCategoryRepository;
            _environment = environment;
        }

        public async Task<IActionResult> Index()
        {
            var data = await companyCategoryRepository.GetAllAsync();
        // Assuming this returns a byte array
                                                   // Store the byte array in TempData (you may need to serialize it if it's too large)
          
            return View(data);
        }

        //Generate Invoice PDF using iText
        public IActionResult GenerateInvoicePDF()
        {
            
            // In Real-time you will get the data from the database
            var invoice = new Invoice
            {
               
                Items = new List<InvoiceItem>
                {
                    new InvoiceItem { DescriptionName = "Item 1 Central Ground Water Board, Western Region", TransactionDate =  DateTime.Now, Amount = 15.0m },
                    new InvoiceItem { DescriptionName = "Item 2", TransactionDate =  DateTime.Now, Amount = 10.0m },
                    new InvoiceItem { DescriptionName = "Item 3 Jamnagar House, Man Singh Road New Delhi-110011 Jamnagar House, Man Singh Road New Delhi-110011", TransactionDate =  DateTime.Now, Amount = 35.0m }
                }
            
            };

            invoice.OfficeName = "Central Ground Water Board, Western Region";
            invoice.Address = "18/11, Jamnagar House, Man Singh Road New Delhi-110011.";
            invoice.StateName = "Delhi";
            invoice.PinCode = "111111";
            invoice.ReceiptID = "DFHGD111STGSGSDFBD111";


            invoice.ApplicationNumber = "CGWA/NOC/REN/1/21345";
            invoice.ProjectName = "ABD Delhi";
            invoice.AppTypeDesc = "IND";
            invoice.AppPurposeDesc = "New";
            invoice.CompanyPANCardNo = "DQVPK5743D";
            invoice.CompanyGSTNo = "GST0000DQVPK5743D";
            string wwwPath = _environment.WebRootPath;
            invoice.wwwPathFile = wwwPath;
         
         

            //Set the Total Amount
            invoice.TotalAmount = invoice.Items.Sum(x => x.Amount);

            //Create an Instance of PDFService
            PDFService pdfService = new PDFService();

            //Call the GeneratePDF method passing the Invoice Data
            var pdfFile = pdfService.GeneratePDF(invoice);

            string StateCode = "10";
            long lng_AppCode = 101;

            using (MemoryStream ms = new MemoryStream())
            {
               
                byte[] pdfBytes = pdfFile.Item1.ToArray();

                var appSettings = HttpContext.RequestServices.GetRequiredService<IOptions<AppSettings>>();
                // Int64 UserId = Convert.ToInt64(HttpContext.Session.GetInt32("_UserID"));
                var UserId = 3;

                string filename = 101 + "_" + "Receipt.pdf"; // Change the filename if needed
                string folderpath = Path.Combine(appSettings.Value.DriveLocation, appSettings.Value.FolderLocation, StateCode, DateTime.Now.Year.ToString(), lng_AppCode.ToString(), "Receipt");

                if (!Directory.Exists(folderpath))
                {
                    Directory.CreateDirectory(folderpath);
                }

                string filePath = Path.Combine(folderpath, filename);
                string filePath1 = Path.Combine(appSettings.Value.FolderLocation, StateCode, DateTime.Now.Year.ToString(), lng_AppCode.ToString(), "Receipt", filename);
                string directory = Path.Combine(appSettings.Value.FolderLocation, StateCode, DateTime.Now.Year.ToString(), lng_AppCode.ToString(), "Receipt");

                // Save the PDF to the specified folder
                System.IO.File.WriteAllBytes(filePath, pdfBytes);

                UploadFile objModel = new UploadFile
                {
                    ApplicationCode = lng_AppCode,
                    FolderPath = filePath1,
                    FileDrive = appSettings.Value.DriveLocation,
                    FileType = "Receipt",
                    isActive = true,
                    IsDeleted = false,
                    ReceiptId = "dfff",
                    CreatedBy = Convert.ToInt64(UserId) // Assuming userId is a nullable int
                };

                // var result = await _ppUnitOfWork.uploadFileMaster.sp_UploadInvoiceFileMaster(objModel);
                //if (result.Item2 == 1)
                //{
                //    // Return the file as a FileResult
                //    return Json(new { success = true, message = "PDF saved successfully" });
                //}
                //else
                //{
                //    return Json(new { success = false, message = $"Error saving PDF: {result.Item3}" });
                //}
            }

           // TempData["FContent"] = pdfFile.ToArray();
           //TempData.Keep("FContent");
            //Return the PDF File
            return File(pdfFile.Item1, "application/pdf", "Receipt.pdf");
        }
        public IActionResult DownloadInvoiceOK()
        {

            if (TempData["InvoiceByteArray"] != null)
            {
                // Decode the byte array
                byte[] dataByte = Convert.FromBase64String(TempData["InvoiceByteArray"].ToString());

                // Set the file name and MIME type for the file
                string fileName = "Receipt.pdf";
                string mimeType = "application/pdf";

                // Return the file to the browser
                return File(dataByte, mimeType, fileName);
            }

            // Return an error or redirect if no byte array is found
            return NotFound();
        }

    
        public async Task<ActionResult> Website()
        {
            RandomNoGenrate();
            ShowMinistryDetails();

            //var jsonFilePath = Path.Combine(Environment.CurrentDirectory, "wwwroot", "MinistryJson", "ministry.json");

            //List<Comman_HeaderDetail> ministryDetails = new List<Comman_HeaderDetail>();

            //if (System.IO.File.Exists(jsonFilePath))
            //{
            //    var jsonContent = System.IO.File.ReadAllText(jsonFilePath);
            //    ministryDetails = JsonConvert.DeserializeObject<List<Comman_HeaderDetail>>(jsonContent);
            //}

            //ViewData["MinistryDetails"] = ministryDetails;

            return View();
        }
        public async void ShowMinistryDetails()
        {
            var jsonFilePath = Path.Combine(Environment.CurrentDirectory, "wwwroot", "MinistryJson", "ministry.json");

            List<Comman_HeaderDetail> ministryDetails = new List<Comman_HeaderDetail>();

            if (System.IO.File.Exists(jsonFilePath))
            {
                var jsonContent = System.IO.File.ReadAllText(jsonFilePath);
                ministryDetails = JsonConvert.DeserializeObject<List<Comman_HeaderDetail>>(jsonContent);
            }

            ViewData["MinistryDetails"] = ministryDetails;


            //var data = await _companyProfileRepository.GetMinistryDetails();
            //var ministryDetails = data.Item1;
            //ViewData["Ministry"] = ministryDetails.FirstOrDefault();
            //return View();
        }
        public IActionResult RandomNoGenrate()
        {
            string strCaptcha = "";
            Random random = new Random();
            string tempData = random.Next(100000, 999999).ToString(); //generate();
            TempData["Capture"] = tempData;
            TempData.Keep();
            return RedirectToAction("Website");
        }

        //public IActionResult ShowMinistryDetails()
        //{
        //    var data = companyCategoryRepository.GetMinistryDetails();
        //    ViewData["Ministry"] = data.Result.Item1.FirstOrDefault();
        //    return View();
        //}

        //public async Task<ActionResult> ShowMinistryDetails()
        //{
        //    var data = await companyCategoryRepository.GetMinistryDetails();
        //    var ministryDetails = data.Item1;
        //    ViewData["Ministry"] = ministryDetails.FirstOrDefault();
        //    return View();
        //}

        public async Task<IActionResult> Details(int id)
        {
            return View(await companyCategoryRepository.FindAsync(id));
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CompanyCategory companyCategory)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    companyCategory.isActive = true;
                    companyCategoryRepository.InsertAsync(companyCategory);
                    return RedirectToAction(nameof(Index));


                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Unable to save changes.");
            }
            return View(companyCategory);
        }

        public async Task<IActionResult> Edit(int id)
        {
            return View(await companyCategoryRepository.FindAsync(id));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CompanyCategory companyCategory)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var dbCompanyCategory = await companyCategoryRepository.FindAsync(id);
                    if (await TryUpdateModelAsync<CompanyCategory>(dbCompanyCategory))
                    {
                        companyCategoryRepository.UpdateAsync(dbCompanyCategory);
                        return RedirectToAction(nameof(Index));
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return View(companyCategory);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var dbProduct = await companyCategoryRepository.FindAsync(id);
                if (dbProduct != null)
                {
                    companyCategoryRepository.DeleteAsync(id);
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Unable to delete. ");
            }

            return RedirectToAction(nameof(Index));
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        public JsonResult ReturnJSONDataToAJax() //It will be fired from Jquery ajax call
        {
            //CSharpCornerEntities cshparpEntity = new CSharpCornerEntities();
            List<SelectListItem> mySkills = new List<SelectListItem>() {
        new SelectListItem {
            Text = "ASP.NET MVC", Value = "1"
        },
        new SelectListItem {
            Text = "ASP.NET WEB API", Value = "2"
        },
        new SelectListItem {
            Text = "ENTITY FRAMEWORK", Value = "3"
        },
        new SelectListItem {
            Text = "DOCUSIGN", Value = "4"
        },
        new SelectListItem {
            Text = "ORCHARD CMS", Value = "5"
        },
        new SelectListItem {
            Text = "JQUERY", Value = "6"
        },
        new SelectListItem {
            Text = "ZENDESK", Value = "7"
        },
        new SelectListItem {
            Text = "LINQ", Value = "8"
        },
        new SelectListItem {
            Text = "C#", Value = "9"
        },
        new SelectListItem {
            Text = "GOOGLE ANALYTICS", Value = "10"
        },
    };
            var jsonData = mySkills.ToList();
            return Json(jsonData, new System.Text.Json.JsonSerializerOptions());// new Newtonsoft.Json.JsonSerializerSettings());
        }

        public IActionResult TestApp()
        {
            //var userID = HttpContext.Session.GetInt32("_UserID");
            //ViewDataSample(Convert.ToInt32(3));



            List<SelectListItem> mySkills = new List<SelectListItem>() {
        new SelectListItem {
            Text = "ASP.NET MVC", Value = "1"
        },
        new SelectListItem {
            Text = "ASP.NET WEB API", Value = "2"
        },
        new SelectListItem {
            Text = "ENTITY FRAMEWORK", Value = "3"
        },
        new SelectListItem {
            Text = "DOCUSIGN", Value = "4"
        },
        new SelectListItem {
            Text = "ORCHARD CMS", Value = "5"
        },
        new SelectListItem {
            Text = "JQUERY", Value = "6"
        },
        new SelectListItem {
            Text = "ZENDESK", Value = "7"
        },
        new SelectListItem {
            Text = "LINQ", Value = "8"
        },
        new SelectListItem {
            Text = "C#", Value = "9"
        },
        new SelectListItem {
            Text = "GOOGLE ANALYTICS", Value = "10"
        },
    };
            ViewBag.MySkills = mySkills;

            ViewBag.Accounts = new SelectList(mySkills, "Value", "Text");

            var myskill12 = new List<ConvertEnum>();
            foreach (myskillenum lang in Enum.GetValues(typeof(myskillenum)))
                myskill12.Add(new ConvertEnum
                {
                    Value = (int)lang,
                    Text = lang.ToString()
                });
            ViewBag.MySkillEnum = myskill12;

            var model = new ApplicationBasicDetails();


            var myskill123 = new List<ApplicationBasicDetails>();



            foreach (var item in mySkills)
            {
                myskill123.Add(new ApplicationBasicDetails
                {
                    ID = Convert.ToInt32(item.Value),
                    Name = item.Text.ToString()
                });
            }
            var fromDatabaseEF = new SelectList(myskill123.ToList(), "ID", "Name");
            ViewData["DBMySkills"] = fromDatabaseEF;
            var dbData = myskill123.ToList();
            //  model.Skills = GetSelectListItems(dbData);

            TempData["myData"] = 100;
            return View();
        }

        public enum myskillenum
        {
            ASPNETMVC,
            ASPNETWEPAPI,
            CSHARP,
            DOCUSIGN,
            JQUERY
        }
        public struct ConvertEnum
        {
            public int Value
            {
                get;
                set;
            }
            public String Text
            {
                get;
                set;
            }
        }

        private IEnumerable<SelectListItem> GetSelectListItems(IEnumerable<ApplicationBasicDetails> elements)
        {
            var selectList = new List<SelectListItem>();
            foreach (var element in elements)
            {
                selectList.Add(new SelectListItem
                {
                    Value = element.ID.ToString(),
                    Text = element.Name
                });
            }
            return selectList;
        }


        [HttpPost]
        public IActionResult TestApp(long appCode)
        {
            if (appCode != 0)
            {
                return Json(new { result = "Redirect", url = Url.Action("TestGWStructure", "Home") });
            }
            else
            {
                return Json("So gya");
            }

        }
        [HttpGet]
        public IActionResult TestGWReq(string appCode)
        {




            int a = 0;

            if (TempData.ContainsKey("myData"))
                a = int.Parse(TempData["myData"].ToString());

            ViewBag.appCode = appCode;
            return View();
        }

        [HttpPost]
        public IActionResult TestGWReq(long appCode)
        {
            ViewBag.appCode = appCode;
            return Json("sUN");
        }
        [HttpGet]
        public IActionResult TestGWStructure()
        {

            return View();
        }
        [HttpPost]
        public IActionResult TestGWStructure(long appCode)
        {

            return Json("TestGWStructure");
        }
        [HttpGet]
        public IActionResult TestGWStructureExisting()
        {

            return View();
        }

        [HttpPost]
        public IActionResult TestGWStructureExisting(long appCode)
        {

            return Json("TestGWStructureExisting");
        }
        [HttpGet]
        public IActionResult TestAttachement()
        {

            return View();
        }

        [HttpPost]
        public IActionResult TestAttachement(long appCode)
        {

            return Json("TestAttachement");
        }
        [HttpGet]
        public IActionResult TestFinalSumission()
        {

            return View();
        }

        [HttpPost]
        public IActionResult TestFinalSumission(long appCode)
        {

            return Json("TestFinalSumission");
        }
        [HttpGet]
        public IActionResult TestNBC()
        {

            return View();
        }

        [HttpPost]
        public IActionResult TestNBC(long appCode)
        {

            return Json("TestNBC");
        }
        [HttpGet]
        public IActionResult TestDeWatering()
        {

            return View();
        }

        [HttpPost]
        public IActionResult TestDeWatering(long appCode)
        {

            return Json("TestDeWatering");
        }
        [HttpGet]
        public IActionResult TestDeWateringExisting()
        {
            return View();
        }

        [HttpPost]
        public IActionResult TestDeWateringExisting(long appCode)
        {
            return Json("TestDeWateringExisting");
        }
    }
}