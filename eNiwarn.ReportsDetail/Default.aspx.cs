using Microsoft.Reporting.WebForms;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace eNiwarn.ReportsDetail
{
    public partial class _Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindDropdowns();
                LoadReport();
            }
        }
        private void BindDropdowns()
        {
            string connStr = ConfigurationManager.ConnectionStrings["eNiwarnServerConnectionString"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand("sp_GetMasterReportDropdowns", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    // === 1️ Application Type ===
                    if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                    {
                        ddlAppType.DataSource = ds.Tables[0];
                        ddlAppType.DataTextField = ds.Tables[0].Columns.Contains("AppTypeDesc") ? "AppTypeDesc" : ds.Tables[0].Columns[0].ColumnName;
                        ddlAppType.DataValueField = ddlAppType.DataTextField;
                        ddlAppType.DataBind();
                    }
                    ddlAppType.Items.Insert(0, new ListItem("--All--", ""));

                    // === 2️ Purpose ===
                    if (ds.Tables.Count > 1 && ds.Tables[1].Rows.Count > 0)
                    {
                        ddlPurpose.DataSource = ds.Tables[1];
                        ddlPurpose.DataTextField = ds.Tables[1].Columns.Contains("AppPurposeDesc") ? "AppPurposeDesc" : ds.Tables[1].Columns[0].ColumnName;
                        ddlPurpose.DataValueField = ddlPurpose.DataTextField;
                        ddlPurpose.DataBind();
                    }
                    ddlPurpose.Items.Insert(0, new ListItem("--All--", ""));

                    // === 3️ Status ===
                    if (ds.Tables.Count > 2 && ds.Tables[2].Rows.Count > 0)
                    {
                        ddlStatus.DataSource = ds.Tables[2];
                        ddlStatus.DataTextField = ds.Tables[2].Columns.Contains("AppStatusDesc") ? "AppStatusDesc" : ds.Tables[2].Columns[0].ColumnName;
                        ddlStatus.DataValueField = ddlStatus.DataTextField;
                        ddlStatus.DataBind();
                    }
                    ddlStatus.Items.Insert(0, new ListItem("--All--", ""));
                }
            }
        }
        private void LoadReport()
        {
            DataTable dt = GetReportData();

            ReportViewer1.ProcessingMode = ProcessingMode.Local;
            ReportViewer1.LocalReport.ReportPath = Server.MapPath("~/Reports/MasterReportView.rdlc");
            ReportViewer1.LocalReport.DataSources.Clear();
            ReportViewer1.LocalReport.DataSources.Add(new ReportDataSource("DataSet1", dt));
            ReportViewer1.LocalReport.Refresh();
        }
        private DataTable GetReportData()
        {
            DataTable dt = new DataTable();
            string connStr = ConfigurationManager.ConnectionStrings["eNiwarnServerConnectionString"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand("usp_GetMasterReportView_Filtered", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;               
                cmd.Parameters.AddWithValue("@ApplicationNumber", string.IsNullOrEmpty(txtAppNo.Text) ? (object)DBNull.Value : txtAppNo.Text);
                cmd.Parameters.AddWithValue("@AppTypeDesc", string.IsNullOrEmpty(ddlAppType.SelectedValue) ? (object)DBNull.Value : ddlAppType.SelectedValue);
                cmd.Parameters.AddWithValue("@AppPurposeDesc", string.IsNullOrEmpty(ddlPurpose.SelectedValue) ? (object)DBNull.Value : ddlPurpose.SelectedValue);
                cmd.Parameters.AddWithValue("@AppStatusDesc", string.IsNullOrEmpty(ddlStatus.SelectedValue) ? (object)DBNull.Value : ddlStatus.SelectedValue);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            LoadReport();
        }
        protected void btnClear_Click(object sender, EventArgs e)
        {
            txtAppNo.Text = "";
            ddlAppType.SelectedIndex = 0;
            ddlPurpose.SelectedIndex = 0;
            ddlStatus.SelectedIndex = 0;
            LoadReport();
        }
    }
}
