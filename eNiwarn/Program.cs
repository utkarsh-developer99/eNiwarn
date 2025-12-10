using eNiwarn.Areas.Internal.Controllers;
using eNiwarn.Domain.Entities.Common;
using eNiwarn.Domain.Entities.Company;
using eNiwarn.Domain.Entities.Internal;
using eNiwarn.Domain.Entities.Payment;
using eNiwarn.Domain.Entities.Security;
using eNiwarn.Domain.Interface;
using eNiwarn.Domain.Interface.IDataAccess;
using eNiwarn.Infrastructure.Data.DataAccess;
using eNiwarn.Infrastructure.Data.DataAccess.Admin;
using eNiwarn.Infrastructure.Data.DataAccess.Admin.Form;
using eNiwarn.Infrastructure.Data.DataAccess.ApiLayer;
using eNiwarn.Infrastructure.Data.DataAccess.ApplicationLife;
using eNiwarn.Infrastructure.Data.DataAccess.Common;
using eNiwarn.Infrastructure.Data.DataAccess.Company;
using eNiwarn.Infrastructure.Data.DataAccess.Help;
using eNiwarn.Infrastructure.Data.DataAccess.Internal;
using eNiwarn.Infrastructure.Data.DataAccess.Internal.EAC;
using eNiwarn.Infrastructure.Data.DataAccess.Internal.EvaluationProcess;
using eNiwarn.Infrastructure.Data.DataAccess.Internal.HOD_RD_Approval;
using eNiwarn.Infrastructure.Data.DataAccess.Internal.RaiseQuery;
using eNiwarn.Infrastructure.Data.DataAccess.Internal.ReccommendationStage;
using eNiwarn.Infrastructure.Data.DataAccess.Internal.SiteInspection;
using eNiwarn.Infrastructure.Data.DataAccess.Internal.UserAndRole;
using eNiwarn.Infrastructure.Data.DataAccess.PP;
using eNiwarn.Infrastructure.Data.DataAccess.PP.Renew;
using eNiwarn.Infrastructure.Data.DataAccess.PP.SelfCompliance;
using eNiwarn.Infrastructure.Data.DataAccess.Report;
using eNiwarn.Infrastructure.Data.DataAccess.Grievance;
using eNiwarn.Infrastructure.Data.DataAccess.WorkDelegation;
using eNiwarn.Infrastructure.Data.Services;
using eNiwarn.Infrastructure.Interface;
using eNiwarn.Infrastructure.Interface.Admin;
using eNiwarn.Infrastructure.Interface.Admin.Form;
using eNiwarn.Infrastructure.Interface.ApiLayer;
using eNiwarn.Infrastructure.Interface.Company;
using eNiwarn.Infrastructure.Interface.Grievance;
using eNiwarn.Infrastructure.Interface.Help;
using eNiwarn.Infrastructure.Interface.Internal;
using eNiwarn.Infrastructure.Interface.Internal.ApplicationLife;
using eNiwarn.Infrastructure.Interface.Internal.EACDetails;
using eNiwarn.Infrastructure.Interface.Internal.EvaluationProcess;
using eNiwarn.Infrastructure.Interface.Internal.HOD_RD_Approval;
using eNiwarn.Infrastructure.Interface.Internal.RaiseQuery;
using eNiwarn.Infrastructure.Interface.Internal.ReccommendationStage;
using eNiwarn.Infrastructure.Interface.Internal.SiteInspection;
using eNiwarn.Infrastructure.Interface.Internal.UaerAndRole;
using eNiwarn.Infrastructure.Interface.PP;
using eNiwarn.Infrastructure.Interface.PP.OnlinePayment;
using eNiwarn.Infrastructure.Interface.PP.Renew;
using eNiwarn.Infrastructure.Interface.PP.SelfCompliance;
using eNiwarn.Infrastructure.Interface.Report;
using eNiwarn.Infrastructure.Interface.Services;
using eNiwarn.Infrastructure.Interface.User;
using eNiwarn.Infrastructure.Interface.WorkDelegation;
using eNiwarn.Infrastructure.Utility.ConnectionFactory;
using eNiwarn.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Exchange.WebServices.Data;
using Microsoft.Extensions.FileProviders;
using System.Configuration;
using System.Globalization;
using eNiwarn.Infrastructure.Interface.PP.DirectPayment;
using eNiwarn.Infrastructure.Interface.ChargeRevision;
using eNiwarn.Infrastructure.Data.DataAccess.ChargeRevision;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

//builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

builder.Services.AddSingleton<UniqueCode>();
builder.Services.AddSingleton<CustomIDataProtection>();

//builder.Services.AddSingleton(typeof(IConverter), new SynchronizedConverter(new PdfTools()));
builder.Services.AddScoped<PDFService>();

// Other service registrations

#region  used for Connection
builder.Services.AddSingleton<DapperApplicationContext>();
#endregion
#region API
var configuration = new ConfigurationBuilder()
	.SetBasePath(builder.Environment.ContentRootPath)
	.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
	.AddEnvironmentVariables()
	.Build();

// Configure AppSettings
builder.Services.Configure<AppSettings>(configuration.GetSection("AppSettings"));
builder.Services.Configure<OnlinePaymentKeys>(configuration.GetSection("OnlinePaymentKeys"));
builder.Services.Configure<NOCAPAPI>(configuration.GetSection("NOCAPAPI"));


// Configure SMS Settings
builder.Services.Configure<SmsApiSettings>(configuration.GetSection("SmsApi"));
builder.Services.AddScoped<CheckSms>(); // Add this line if CheckSms needs to be injected somewhere
builder.Services.AddScoped<ISmsLogRepository, SmsService>();
builder.Services.AddScoped<SmsService>();
builder.Services.AddScoped<EvaluationProcessStageController>();
#endregion
#region session used this service
builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
#endregion

#region All Unit Of Work is unit call 
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddSingleton<IAdminUnitOfWork, AdminUnitOfWork>();
builder.Services.AddSingleton<IPpUnitOfWork, PpUnitOfWork>();
builder.Services.AddSingleton<IUnitOfinternal, UnitOfinternal>();
builder.Services.AddSingleton<IApiUnitOfWork, ApiUnitOfWork>();
#endregion

#region this call for External and login used service
builder.Services.AddScoped<ICommonReposotory, CommonRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ICompanyCategoryRepository, CompanyCategoryRepository>();
builder.Services.AddScoped<ICompanyProfileRepository, eNiwarn.Infrastructure.Data.DataAccess.Company.CompanyProfileRepository>();
builder.Services.AddScoped<IUserHelpDesk, UserHelpDesks>();
#endregion

#region Used For Admin Service
builder.Services.AddTransient<IFormApplicationBasicDetails, FormApplicationBasicDetails>();
builder.Services.AddTransient<IFormLocationDetails, FormLocationDetails>();
builder.Services.AddTransient<IFormBreakupOfWaterRequirement, FormBreakupOfWaterRequirement>();
builder.Services.AddTransient<IFormAttachments, FormAttachments>();
builder.Services.AddTransient<IFormGroundwaterAbstractionStructureExisting, FormGroundwaterAbstractionStructureExisting>();
builder.Services.AddTransient<IFormGroundwaterAbstractionStructureProposed, FormGroundwaterAbstractionStructureProposed>();
builder.Services.AddTransient<IFormWaterRequirementOfDetails, FormWaterRequirementOfDetails>();

builder.Services.AddTransient<IFormApplicantType, FormApplicantType>();
builder.Services.AddTransient<IFormApplicationPurpose, FormApplicationPurpose>();
builder.Services.AddTransient<IFormApplicationStatus, FormApplicationStatus>();
builder.Services.AddTransient<IFormApplicationType, FormApplicationType>();
builder.Services.AddTransient<IFormApplicationTypeCategory, FormApplicationTypeCategory>();
builder.Services.AddTransient<IFormAreaType, FormAreaType>();
builder.Services.AddTransient<IFormAreaTypeCategory, FormAreaTypeCategory>();
builder.Services.AddTransient<IFormFormDetail, FormFormsDetail>();
builder.Services.AddTransient<IFormGWRequirement, FormGWRequirement>();
builder.Services.AddTransient<IFormLiftingDevice, FormLiftingDevice>();
builder.Services.AddTransient<IFormMSMEType, FormMSMEType>();
builder.Services.AddTransient<IFormQuantum, FormQuantum>();
builder.Services.AddTransient<IFormTypeOfAbstractionStructure, FormTypeOfAbstractionStructure>();
builder.Services.AddTransient<IFormWaterAvailability, FormWaterAvailability>();
builder.Services.AddTransient<IFormWaterQuality, FormWaterQuality>();
builder.Services.AddTransient<IFormWaterRequirementActivity, FormWaterRequirementActivity>();
builder.Services.AddTransient<IFormWaterRequirementCategory, FormWaterRequirementCategory>();
builder.Services.AddTransient<IFormWaterRequirementOfDetails, FormWaterRequirementOfDetails>();
builder.Services.AddTransient<IFormOfficeType, FormOfficeType>();
builder.Services.AddTransient<IFormApplicationSubType, FormApplicationSubType>();

builder.Services.AddTransient<IFormOffice, FormOffice>();
builder.Services.AddTransient<IFormEvaluationStageValidate, FormEvaluationStageValidate>();
builder.Services.AddTransient<IFormRegionalOffice, FormRegionalOffice>();
builder.Services.AddTransient<IFormApplicationLink, FormApplicationLink>();
builder.Services.AddTransient<IFormMappingRoleApplicationLink, FormMappingRoleApplicationLink>();
builder.Services.AddTransient<IFormApplicationCharge, FormApplicationCharge>();
builder.Services.AddTransient<IFormInst_Governments, FormInst_Governments>();
builder.Services.AddTransient<IFormInst_Ministry, FormInst_Ministry>();
builder.Services.AddTransient<IFormInst_Departments, FormInst_Departments>();
builder.Services.AddTransient<IFormInst_Office_Organization, FormInst_Office_Organization>();
builder.Services.AddTransient<IFormEAC, FormEAC>();
builder.Services.AddTransient<IFormAquiferType, FormAquiferType>();
builder.Services.AddTransient<IFormMajorAquifer, FormMajorAquifer>();
builder.Services.AddTransient<IFormPrincipalAquifer, FormPrincipalAquifer>();
builder.Services.AddTransient<IFormMonitoringType, FormMonitoringType>();
builder.Services.AddTransient<IFormMonitoringStructureType, FormMonitoringStructureType>();
builder.Services.AddTransient<IFormM_Attachement, FormM_Attachment>();
builder.Services.AddTransient<IFormRenewal_Quantum_Conditions, FormRenewalQuantamCondition>();
builder.Services.AddTransient<IApplicationFinalSubmission_onError, FromApplicationFinalSubmission_onError>();
builder.Services.AddTransient<IPendingChargeVerification, FormPendingChargeVerification>();
builder.Services.AddTransient<IExternalUser, FormExternalUser>();
builder.Services.AddTransient<IApplicationAssign, FormApplicationAssign>();
builder.Services.AddTransient<IInvoiceGenerate_Automatic, FormInvoiceGenerate_Automatic>();
#endregion

#region Used For PP Service
builder.Services.AddTransient<IOnlinePayment, eNiwarn.Infrastructure.Data.DataAccess.PP.OnlinePayment.OnlinePaymentRepository>();
builder.Services.AddTransient<IDirectPayment, eNiwarn.Infrastructure.Data.DataAccess.PP.DirectPayment.DirectPaymentRepository>();
builder.Services.Configure<NOCAPAPI>(configuration.GetSection("NOCAPAPI"));
builder.Services.AddTransient<IDirectPaymentRequestAction, eNiwarn.Infrastructure.Data.DataAccess.PP.DirectPayment.DirectPaymentRequestActionRepository>();
builder.Services.AddTransient<IApplicationBasicDetails, ApplicationBasicDetailsPP>();
builder.Services.AddTransient<IApplicationsAttachment, ApplicationsAttachmentPP>();
builder.Services.AddTransient<IApplicationGroundAbstractionStructureProposed, ApplicationGroundAbstractionStructureProposedPP>();
builder.Services.AddTransient<IApplicationGroundAbstractionStructureExisting, ApplicationGroundAbstractionStructureExistingPP>();
builder.Services.AddTransient<IApplicationDewateringExistingStructure, ApplicationDewateringExistingStructurePP>();
builder.Services.AddTransient<IApplicationDewateringProposedStructure, ApplicationDewateringProposedStructurePP>();
builder.Services.AddTransient<IApplicationNBCDetail, ApplicationNBCDetail>();
builder.Services.AddTransient<IApplicationDeWateringDetailsExisting, ApplicationDeWateringDetailsExistingPP>();
builder.Services.AddTransient<IApplicationWaterRequirement, ApplicationWaterRequirementPP>();
builder.Services.AddTransient<IFinalSubmission, FinalSubmission>();
builder.Services.AddTransient<IApplicationChargeCalculation, ApplicationChargeCalculations>();
builder.Services.AddTransient<IApplicationEligibilityChecks, ApplicationEligibilityChecksPP>();
builder.Services.AddTransient<IRaiseQueryDetail, RaiseQueryDetails>();
builder.Services.AddTransient<IApplicationChargeCalculator, ApplicationChargeCalculator>();
builder.Services.AddTransient<IApplicationDocumentCheckList, ApplicationDocumentCheckList>();
builder.Services.AddTransient<IConstructionCompletionDetails, ConstructionCompletionDetailsDAL>();
builder.Services.AddTransient<IUserNWS, UserNWSDL>();
builder.Services.AddTransient<IProjectLocation, ProjectLocation>();
builder.Services.AddTransient<IAppBasicDetails, AppBasicDetails>();
builder.Services.AddTransient<ISelfComplianceDetail, SelfComplianceDetail>();
builder.Services.AddTransient<ISelfInspection, SelfInspection>();
builder.Services.AddTransient<IApplicationNOCAP, ApplicationAllData>();
builder.Services.AddTransient<IApplicationRenewChargeCalculator, RenewChargeCalculator>();
builder.Services.AddTransient<IInvoiceJournal, InvoiceJournal>();
builder.Services.AddTransient<IChargeRevisionRequest, ChargeRevisionRequest>();
#endregion

#region Used For Internal User And Role
builder.Services.AddTransient<IUser_internal, User_internal>();
builder.Services.AddSingleton<User_internal, User_internal>();
builder.Services.AddTransient<IEvaluationStageDetails, EvaluationStageDetails>();
builder.Services.AddTransient<IEvaluationStageDetailNew, EvaluationStageDetailNew>();
builder.Services.AddTransient<IRaiseQuery, RaiseQueryProcess>();
builder.Services.AddTransient<IHOD_RD_Approval, HOD_RD_Approval>();
builder.Services.AddTransient<IEACNew, EACNew>();
builder.Services.AddTransient<IReccommendationStage, ReccommendationStage>();
builder.Services.AddTransient<IUploadFileMaster, UploadFileMaster>();
builder.Services.AddTransient<IOrgDashboard, OrgDashBoard>();
builder.Services.AddTransient<IRenewableNOCAPPayment, RenewableNOCAPPayment>();
builder.Services.AddTransient<I_EO_illegal_Quantum, EO_illegal_Quantum>();
builder.Services.AddTransient<ISiteInspection, SiteInspection>();
builder.Services.AddTransient<INOCAPPendingCharge, NOCAPPendingChargeVerify>();
builder.Services.AddTransient<IWorkDelegation, WorkDelegation>();
builder.Services.AddTransient<IApplicationLife, ApplicationLife>();
builder.Services.AddTransient<IApplicationInvoiceAdjustAmount, FormApplicationInvoiceAdjustAmount>();
builder.Services.AddTransient<IRecommendationForQuantumChange, RecommendationForQuantumChange>();
#endregion

#region Common Mail & Logs

builder.Services.Configure<EmailSettings>(configuration.GetSection("EmailApiSettings"));
builder.Services.AddTransient<IMailLogRepository, MailLogRepository>();
#endregion

#region UsedForAPI
//builder.Services.AddTransient<FormNEWSUSER, FormNEWSUSER>();
builder.Services.AddTransient<IFormNsws, FormNEWSUSER>();
#endregion

#region Report
builder.Services.AddTransient<IMovementHistroyReport, MovementHistoryReport>();
#endregion

#region Help
builder.Services.AddTransient<ICommonHelp, CommonHelp>();
#endregion

#region Grievance 
builder.Services.AddTransient<IGrievance, GrievanceBusinessLogic>();
builder.Services.AddTransient<IGrievanceAction, GrievanceActionHistoryBLL>();
builder.Services.AddTransient<IGrievanceQuery, GrievanceQueryBusinessLogic>();
builder.Services.AddTransient<IGrievanseResponse, GrievanseResponse>();
#endregion
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
	.AddCookie(options =>
	{
		options.LoginPath = "/";
		options.AccessDeniedPath = "/";
		options.LogoutPath = "/";
		options.ExpireTimeSpan = TimeSpan.FromDays(1);
	});
builder.Services.AddRouting();
builder.Services.AddMemoryCache();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
	options.IdleTimeout = TimeSpan.FromMinutes(60);
	options.IOTimeout = TimeSpan.FromMinutes(60);

	options.Cookie.HttpOnly = true;
	options.Cookie.IsEssential = true;
	//	options.Cookie.Path = "/";
	//options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
});

builder.Services.ConfigureApplicationCookie(options =>
{
	options.LoginPath = "/Home/Website"; // Set the login path for redirection
	options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
	options.SlidingExpiration = true;
});
//builder.Services.AddSession(options =>
//{
//	options.IdleTimeout = TimeSpan.FromHours(20);//You can set Time   
//});
//builder.Services.AddSession();
builder.Services.AddMvc();


builder.Services.AddDbContext<eNiwarn.Infrastructure.Data.EntitiesConfig.ApplicationDBContext>(options =>
{
	options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultDatabase"));
});

var app = builder.Build();
//var uploadDirectory = @"D:\ENiwaranUploadFile";

//if (!Directory.Exists(uploadDirectory))
//{
//    Directory.CreateDirectory(uploadDirectory);
//}
var appConfiguration = app.Services.GetService(typeof(IConfiguration)) as IConfiguration;
var appSettings = appConfiguration.GetSection("AppSettings");

var driveLocation = appSettings["DriveLocation"];
var folderLocation = appSettings["FolderLocation"];

var uploadDirectory = System.IO.Path.Combine(driveLocation, folderLocation);

if (!Directory.Exists(uploadDirectory))
{
	Directory.CreateDirectory(uploadDirectory);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
	app.UseDeveloperExceptionPage();
	// The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
	app.UseHsts();
}
else
{
	app.UseDeveloperExceptionPage();
	//app.UseExceptionHandler("/Error/Error");    
	app.UseHsts();
}
//app.UseStatusCodePagesWithRedirects("/Error/MyStatusCode?code={0}");
//app.UseMiddleware<ExceptionHandlerMiddleware>();
app.UseSession();

app.UseHttpsRedirection();
app.UseStaticFiles();
var env = app.Environment;

app.UseStaticFiles(new StaticFileOptions
{
	FileProvider = new PhysicalFileProvider(uploadDirectory),
	RequestPath = "/ENiwaranUploadFile"
});

app.UseRouting();
app.MapRazorPages();

app.UseAuthentication(); // 👈 new code
app.UseAuthorization();
app.UseRequestLocalization("en-GB");
app.UseEndpoints(endpoints =>
{
	endpoints.MapAreaControllerRoute(
	 name: "Admin",
	 areaName: "Admin",
	 pattern: "Admin/{controller=OrgDashboard}/{action=NewDashboardData}/{id?}"
   );
    endpoints.MapAreaControllerRoute(
     name: "SuperAdmin",
     areaName: "Admin",
     pattern: "Admin/{controller=OrgDashboard}/{action=NewDashboardData}/{id?}"
   );
    endpoints.MapAreaControllerRoute(
	 name: "Masters",
	 areaName: "Master",
	 pattern: "Master/{controller=Master}/{action=Index}/{id?}"
   );
	endpoints.MapAreaControllerRoute(
	name: "External",
	areaName: "External",
	pattern: "External/{controller=PP}/{action=Index}/{id?}"
   );
	endpoints.MapAreaControllerRoute(
  name: "Internal",
  areaName: "Internal",
  pattern: "Internal/{controller=InternalDashboard}/{action=Index}/{id?}"
 );

	endpoints.MapControllerRoute(
	  name: "areaRoute",
	  pattern: "{area:exists}/{controller}/{action}/{id?}"
	);


	endpoints.MapControllerRoute(
	  name: "default",
	  pattern: "{controller=Home}/{action=Website}/{id?}"
	);
	//endpoints.MapControllerRoute(
	//  name: "default",
	//  pattern: "../../{controller=Home}/{action=Website}/{id?}"
	//);
	// endpoints.MapControllerRoute(
	//  name: "default",
	//  pattern: "{controller=Home}/{action=Index}"
	//);
});


//app.MapControllerRoute(
//    name: "default",
//    pattern: "{controller=Login}/{action=SignUp}/{id?}");

app.Run();

public class AppSettings
{
	public string ClientId { get; set; }
	public string ClientSecret { get; set; }
	public string GrantType { get; set; }
	public string Username { get; set; }
	public string Password { get; set; }
	public string LicenseIdIND { get; set; }
	public string LicenseIdINF { get; set; }
	public string LicenseIdMIN { get; set; }
	public string LicenseIdBWS { get; set; }
	public string redirectionUrl { get; set; }
	public string DepartmentId { get; set; }
	public string FolderLocation { get; set; }
	public string DriveLocation { get; set; }
	public string ministryId { get; set; }
	public AppSettings() // Add this constructor
	{
	}
}

