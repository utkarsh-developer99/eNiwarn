using Microsoft.Reporting.WebForms;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace eNiwarn.ReportsDetail
{
    public partial class _Rpt_QuarterWiseApplicationSummary : Page
    {
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!IsPostBack)
			{
				DateTime fromDate = new DateTime(2024, 10, 1);
				DateTime toDate = DateTime.Now;

				txtFromDate.Text = fromDate.ToString("dd/MM/yyyy");
				txtToDate.Text = toDate.ToString("dd/MM/yyyy");

				ddlQueryType.SelectedValue = "Region_Wise";   

				LoadReport(fromDate, toDate, "Region_Wise");
			}
		}
		protected void btnView_Click(object sender, EventArgs e)
		{
			DateTime? fromDate = null;
			DateTime? toDate = null;

			if (!string.IsNullOrEmpty(txtFromDate.Text))
				fromDate = DateTime.ParseExact(txtFromDate.Text, "dd/MM/yyyy", null);

			if (!string.IsNullOrEmpty(txtToDate.Text))
				toDate = DateTime.ParseExact(txtToDate.Text, "dd/MM/yyyy", null);

			string queryType = ddlQueryType.SelectedValue;  

			LoadReport(fromDate, toDate, queryType);
		}
		private void LoadReport(DateTime? fromDate, DateTime? toDate, string queryType)
		{
			DataTable dt = GetReportData(fromDate, toDate, queryType);

			ReportViewer1.ProcessingMode = ProcessingMode.Local;
			ReportViewer1.LocalReport.ReportPath =
				Server.MapPath("~/Reports/Rpt_QuarterWiseApplicationSummary.rdlc");

			ReportViewer1.LocalReport.DataSources.Clear();
			ReportViewer1.LocalReport.DataSources.Add(
				new ReportDataSource("DataSet1", dt));

			ReportViewer1.LocalReport.Refresh();
		}
		private DataTable GetReportData(DateTime? fromDate, DateTime? toDate, string queryType)
		{
			DataTable dt = new DataTable();

			string connStr = ConfigurationManager
				.ConnectionStrings["eNiwarnServerConnectionString"]
				.ConnectionString;

			using (SqlConnection conn = new SqlConnection(connStr))
			using (SqlCommand cmd = new SqlCommand("Rpt_GetApplicationSummary_Universal", conn))
			{
				cmd.CommandType = CommandType.StoredProcedure;
				cmd.CommandTimeout = 180;

				cmd.Parameters.Add("@FromDate", SqlDbType.Date)
					.Value = (object)fromDate ?? DBNull.Value;

				cmd.Parameters.Add("@ToDate", SqlDbType.Date)
					.Value = (object)toDate ?? DBNull.Value;

				cmd.Parameters.Add("@QueryType", SqlDbType.VarChar, 50)
					.Value = queryType;

				using (SqlDataAdapter da = new SqlDataAdapter(cmd))
				{
					da.Fill(dt);
				}
			}

			return dt;
		}
		protected void btnClear_Click(object sender, EventArgs e)
		{
			DateTime fromDate = new DateTime(2024, 10, 1);
			DateTime toDate = DateTime.Now;

			txtFromDate.Text = fromDate.ToString("dd/MM/yyyy");
			txtToDate.Text = toDate.ToString("dd/MM/yyyy");

			ddlQueryType.SelectedValue = "Region_Wise";  

			LoadReport(fromDate, toDate, "Region_Wise");
		}

	}
}